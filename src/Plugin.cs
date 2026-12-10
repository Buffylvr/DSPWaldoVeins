using System;
using System.Collections.Generic;
using BepInEx;
using HarmonyLib;
using BepInEx.Configuration;
using BepInEx.Logging;
using UnityEngine;

namespace WaldoVeins
{
    /// <summary>
    /// Marks ore patches nobody mines yet with Holo Beacons, on the player's request.
    ///
    /// Ctrl+Shift+V on a planet opens a window listing every ore on it: unmined patches (vein groups with no miner on
    /// any node and at least one node not buried by foundation), patches already marked, all buried, or mined.
    /// Tick the ores wanted (remembered) and press Place: each unmined patch of a ticked ore gets one Holo Beacon next
    /// to it, showing the ore's icon and "Unmined: Coal, 12 nodes". Nodes buried by foundation are left out (often buried
    /// on purpose). Beacons are placed like a blueprint paste: an unpaid construction ghost, which the construction
    /// drones (or CheatEnabler's instant build) pay with a Holo Beacon from the inventory, like any pasted ghost.
    /// Beacons only show while powered, so each gets a Satellite Substation 6-12 m away (same kind of ghost); it links
    /// to a grid in reach, otherwise both wait dark for one. Spots pass the game's own collision test. Remove (or
    /// Ctrl+Shift+Alt+V) removes only what this mod placed (beacons tagged "WaldoVeins", substations at their exact
    /// spots beside them), built or not, and gives the items back.
    /// </summary>
    [BepInPlugin(Guid, Name, Version)]
    [BepInProcess("DSPGAME.exe")]
    public class Plugin : BaseUnityPlugin
    {
        public const string Guid = "buffylvr.dsp.waldoveins";
        public const string Name = "WaldoVeins";
        public const string Version = "1.0.1";
        private const string ZhNote = "\n（中文由 AI 语言模型生成，作者不懂中文。）";

        internal const int BeaconItem = 2401;
        internal const int SubstationItem = 2212;   // Satellite Substation: placed beside each beacon to bring power
        internal const string Tag = "WaldoVeins";

        internal static ManualLogSource Log;
        internal static float UiScale = 1f;
        private ConfigEntry<KeyboardShortcut> openKey, removeKey;
        private ConfigEntry<float> uiScale;
        private static ConfigEntry<string> skippedOres;
        private static readonly HashSet<int> skipped = new HashSet<int>();

        private void Awake()
        {
            Log = Logger;
            openKey = Config.Bind("Keys", "OpenWindow", new KeyboardShortcut(KeyCode.V, KeyCode.LeftControl, KeyCode.LeftShift),
                "Opens (or closes) the WaldoVeins window for the planet you are on: pick the ores, then place or remove beacons.\n"
                + "打开（或关闭）当前星球的WaldoVeins 窗口：选择矿物，然后放置或移除信标。" + ZhNote);
            removeKey = Config.Bind("Keys", "Remove", new KeyboardShortcut(KeyCode.V, KeyCode.LeftControl, KeyCode.LeftShift, KeyCode.LeftAlt),
                "Removes the Holo Beacons and Satellite Substations this mod placed on this planet (yours are never touched) and gives them back.\n"
                + "移除本模组在本星球放置的全息信标和卫星配电站（不会动你自己的），并退还物品。" + ZhNote);
            uiScale = Config.Bind("UI", "Scale", 1f, "Size of the window (0.5 - 3).\n窗口大小（0.5 - 3）。" + ZhNote);
            skippedOres = Config.Bind("UI", "SkippedOres", "",
                "Ores left unticked in the window (item ids, comma separated). Set from the window.\n"
                + "窗口中未勾选的矿物（物品 ID，以逗号分隔）。由窗口设置。" + ZhNote);
            UiScale = Mathf.Clamp(uiScale.Value, 0.5f, 3f);
            uiScale.SettingChanged += (s, e) => UiScale = Mathf.Clamp(uiScale.Value, 0.5f, 3f);
            foreach (string p in skippedOres.Value.Split(','))
                if (int.TryParse(p.Trim(), out int id)) skipped.Add(id);
            harmony = new Harmony(Guid);
            harmony.PatchAll(typeof(EscapeClose));
        }

        private Harmony harmony;

        private void OnDestroy() => harmony?.UnpatchSelf();

        internal static bool IsSkipped(int ore) => skipped.Contains(ore);

        internal static void SetSkipped(int ore, bool skip)
        {
            if (skip ? !skipped.Add(ore) : !skipped.Remove(ore)) return;
            var ids = new List<int>(skipped);
            ids.Sort();
            skippedOres.Value = string.Join(",", ids.ConvertAll(i => i.ToString()).ToArray());
        }

        private void Update()
        {
            try
            {
                InputBlocker.Sync(BeaconWindow.ActiveRects(), UiScale);
                if (!GameMain.isRunning || GameMain.isPaused || GameMain.mainPlayer == null) return;
                BeaconWindow.Tick();
                PlanetFactory f = GameMain.localPlanet?.factory;
                if (f == null) return;
                if (removeKey.Value.IsDown())
                {
                    // the game's popup draws behind the window, so with the window open the result goes in it instead
                    string t = Run(() => Beacons.Remove(f, GameMain.mainPlayer), popup: !BeaconWindow.Open);
                    if (BeaconWindow.Open) BeaconWindow.SetResult(t);
                }
                else if (openKey.Value.IsDown()) BeaconWindow.Toggle();
            }
            catch (Exception e)
            {
                Log.LogError(e);
            }
        }

        private void OnGUI()
        {
            try
            {
                BeaconWindow.Draw();
            }
            catch (Exception e)
            {
                Log.LogError("WaldoVeins window failed: " + e);
            }
        }

        /// <summary>Runs an action, shows its result as a popup, and returns the result for the window.</summary>
        internal static string Run(Func<string> action, bool popup = true)
        {
            string text;
            try
            {
                text = action();
            }
            catch (Exception e)
            {
                Log.LogError(e);
                text = L.T("WaldoVeins: error, see the BepInEx log.", "WaldoVeins：出错，请查看 BepInEx 日志。");
            }
            Report(text, popup);
            return text;
        }

        private static bool noteShown;

        private static void Report(string text, bool popup)
        {
            Log.LogInfo(text);
            if (!popup) return;
            // The "AI translation, best effort" note rides along on the first message of a session (not on every one).
            if (!noteShown && L.Note.Length > 0)
            {
                text += "\n" + L.Note;
                noteShown = true;
            }
            UIRealtimeTip.Popup(text, false);
        }
    }

    internal static class Beacons
    {
        private const float Clearance = 3f;     // from any vein node
        private const float EntityClearance = 4f;
        private const float SubVeinClearance = 4.5f;       // substation centre from any vein node
        private const float SubEntityClearance = 5f;       // substation centre from any building or ghost centre
        // the substation sits at one of 8 headings around its beacon at one of these distances. Remove recognises this
        // mod's substations by that exact spot, so a substation the player built is never taken.
        private static readonly float[] SubDistances = { 6f, 9f, 12f };
        private static readonly Collider[] Hits = new Collider[64];

        /// <summary>One ore's patches on a planet, for the window.</summary>
        internal sealed class OreRow
        {
            public int Ore;
            public string Name;
            public int ToMark, Marked, Covered, Mined;
        }

        private enum PatchState { ToMark, Marked, Covered, Mined }

        /// <summary>One vein patch (vein group): its nodes, the uncovered ones, and where a beacon would go.</summary>
        private sealed class Patch
        {
            public int Ore;
            public EVeinType Type;
            public List<int> Nodes = new List<int>();
            public List<int> Open = new List<int>();
            public Vector3 Center;
            public float Reach;
            public PatchState State;
        }

        private static List<Patch> Patches(PlanetFactory f)
        {
            var groups = new Dictionary<int, Patch>();
            for (int i = 1; i < f.veinCursor; i++)
            {
                ref VeinData v = ref f.veinPool[i];
                if (v.id != i || v.type == EVeinType.None) continue;
                if (!groups.TryGetValue(v.groupIndex, out Patch p))
                {
                    groups[v.groupIndex] = p = new Patch { Type = v.type, Ore = LDB.veins.Select((int)v.type)?.MiningItem ?? 0 };
                }
                p.Nodes.Add(i);
            }
            List<Vector3> ours = OurBeaconPositions(f);
            var list = new List<Patch>(groups.Values);
            foreach (Patch p in list)
            {
                bool anyMiner = false;
                foreach (int i in p.Nodes)
                {
                    if (f.veinPool[i].minerCount > 0) anyMiner = true;
                    if (!Buried(f, f.veinPool[i].pos)) p.Open.Add(i);
                }
                if (anyMiner) { p.State = PatchState.Mined; continue; }
                if (p.Open.Count == 0) { p.State = PatchState.Covered; continue; }
                Vector3 c = Vector3.zero;
                foreach (int i in p.Open) c += f.veinPool[i].pos;
                p.Center = c / p.Open.Count;
                foreach (int i in p.Nodes) p.Reach = Mathf.Max(p.Reach, (f.veinPool[i].pos - p.Center).magnitude);
                p.State = PatchState.ToMark;
                foreach (Vector3 b in ours)
                {
                    if ((b - p.Center).magnitude < p.Reach + 15f) { p.State = PatchState.Marked; break; }
                }
            }
            return list;
        }

        /// <summary>Every ore on the planet with its patch counts (by the game's item order), and how many beacons of
        /// this mod are on it.</summary>
        public static List<OreRow> Survey(PlanetFactory f, out int ourBeacons)
        {
            ourBeacons = OurBeaconPositions(f).Count;
            var rows = new Dictionary<int, OreRow>();
            foreach (Patch p in Patches(f))
            {
                if (!rows.TryGetValue(p.Ore, out OreRow r))
                {
                    rows[p.Ore] = r = new OreRow { Ore = p.Ore, Name = LDB.items.Select(p.Ore)?.name ?? p.Type.ToString() };
                }
                switch (p.State)
                {
                    case PatchState.ToMark: r.ToMark++; break;
                    case PatchState.Marked: r.Marked++; break;
                    case PatchState.Covered: r.Covered++; break;
                    default: r.Mined++; break;
                }
            }
            var list = new List<OreRow>(rows.Values);
            list.Sort((a, b) => a.Ore.CompareTo(b.Ore));
            return list;
        }

        public static string Place(PlanetFactory f, Player player, Func<int, bool> wanted)
        {
            PlanetData planet = f.planet;
            ItemProto item = LDB.items.Select(Plugin.BeaconItem);
            PrefabDesc desc = item?.prefabDesc;
            if (desc == null) return L.T("WaldoVeins: Holo Beacon not found.", "WaldoVeins：找不到全息信标。");

            PrefabDesc subDesc = LDB.items.Select(Plugin.SubstationItem)?.prefabDesc;
            if (subDesc != null && !subDesc.isPowerNode) subDesc = null;

            var ours = new List<Vector3>();
            int placed = 0, paid = 0, mined = 0, covered = 0, already = 0, noSpot = 0;
            int subs = 0, subsPaid = 0, noSubSpot = 0;
            int inStock = player.package.GetItemCount(Plugin.BeaconItem);
            int subStock = player.package.GetItemCount(Plugin.SubstationItem);
            foreach (Patch p in Patches(f))
            {
                if (p.State == PatchState.Mined) { mined++; continue; }
                if (p.State == PatchState.Covered) { covered++; continue; }
                if (p.State == PatchState.Marked) { already++; continue; }
                if (!wanted(p.Ore)) continue;

                // two patches close together: the beacon just placed for one also marks the other
                bool near = false;
                foreach (Vector3 b in ours) if ((b - p.Center).magnitude < p.Reach + 15f) { near = true; break; }
                if (near) { already++; continue; }

                if (!FindSpot(f, desc, p.Center, p.Reach, out Vector3 pos)) { noSpot++; continue; }

                string oreName = LDB.items.Select(p.Ore)?.name ?? p.Type.ToString();
                bool partCovered = p.Open.Count < p.Nodes.Count;
                string title = L.T($"Unmined: {oreName}", $"未开采：{oreName}");
                string detail = partCovered
                    ? L.T($"{p.Open.Count} nodes open, {p.Nodes.Count - p.Open.Count} buried", $"{p.Open.Count} 个矿点未掩埋，{p.Nodes.Count - p.Open.Count} 个被掩埋")
                    : L.T($"{p.Open.Count} nodes", $"{p.Open.Count} 个矿点");

                AddGhost(f, desc, pos, p.Ore, title, detail);
                if (inStock > 0) { inStock--; paid++; }
                ours.Add(pos);
                placed++;

                // a Satellite Substation beside it: links to a grid in reach and powers the beacon (unpowered beacons
                // are hidden). On a planet with no grid in reach it stays dark until one arrives.
                if (subDesc != null)
                {
                    if (FindSubstationSpot(f, subDesc, pos, out Vector3 sp))
                    {
                        AddPlainGhost(f, subDesc, Plugin.SubstationItem, sp);
                        subs++;
                        if (subStock > 0) { subStock--; subsPaid++; }
                    }
                    else noSubSpot++;
                }
            }

            if (placed == 0)
            {
                string n = L.T($"WaldoVeins: nothing to mark on {planet.displayName} ({mined} patches mined, {covered} buried",
                               $"WaldoVeins：{planet.displayName} 没有需要标记的矿脉（{mined} 处已开采，{covered} 处被地基掩埋");
                if (already > 0) n += L.T($", {already} already marked", $"，{already} 处已标记");
                if (noSpot > 0) n += L.T($", {noSpot} with no free spot", $"，{noSpot} 处没有空位");
                return n + L.T(").", "）。");
            }
            string s = L.T($"WaldoVeins: {placed} unmined patches marked on {planet.displayName}", $"WaldoVeins：已在 {planet.displayName} 标记 {placed} 处未开采矿脉");
            if (subs > 0) s += L.T($", each with a Satellite Substation ({subs})", $"，各配一座卫星配电站（{subs}）");
            if (paid < placed) s += L.T($"; {placed - paid} ghosts wait for Holo Beacons", $"；{placed - paid} 个虚影等待全息信标");
            if (subsPaid < subs) s += L.T($"; {subs - subsPaid} ghosts wait for Satellite Substations", $"；{subs - subsPaid} 个虚影等待卫星配电站");
            if (noSubSpot > 0) s += L.T($"; {noSubSpot} beacons had no room for a substation", $"；{noSubSpot} 个信标旁没有放配电站的空位");
            if (noSpot > 0) s += L.T($"; {noSpot} patches had no free spot", $"；{noSpot} 处没有空位");
            return s + L.T(".", "。");
        }

        public static string Remove(PlanetFactory f, Player player)
        {
            int subs = RemoveSubstations(f, player, OurBeaconPositions(f));
            int ghosts = 0, built = 0;
            for (int i = 1; i < f.prebuildCursor; i++)
            {
                ref PrebuildData pb = ref f.prebuildPool[i];
                if (pb.id != i || pb.protoId != Plugin.BeaconItem || !IsOurs(pb.content)) continue;
                bool wasPaid = pb.itemRequired == 0;
                f.RemovePrebuildWithComponents(i);
                if (wasPaid) player.TryAddItemToPackage(Plugin.BeaconItem, 1, 0, true);
                ghosts++;
            }
            var markers = f.digitalSystem.markers;
            var entities = new List<int>();
            for (int m = 1; m < markers.cursor; m++)
            {
                MarkerComponent mk = markers.buffer[m];
                if (mk == null || mk.id != m || mk.entityId <= 0) continue;
                if (f.ReadMarkerTags(m) == Plugin.Tag) entities.Add(mk.entityId);
            }
            foreach (int e in entities)
            {
                int proto = 0;
                f.DismantleFinally(player, e, ref proto);
                if (proto > 0) player.TryAddItemToPackage(proto, 1, 0, true);
                built++;
            }
            if (ghosts + built == 0 && subs == 0)
                return L.T($"WaldoVeins: none of this mod's beacons on {f.planet.displayName}.", $"WaldoVeins：{f.planet.displayName} 上没有本模组的信标。");
            return L.T($"WaldoVeins: removed {built + ghosts} beacons and {subs} substations on {f.planet.displayName}.",
                       $"WaldoVeins：已移除 {f.planet.displayName} 上的 {built + ghosts} 个信标和 {subs} 座配电站。");
        }

        /// <summary>Removes the substations this mod placed (ghost or built) beside the given beacons; their items come back.</summary>
        private static int RemoveSubstations(PlanetFactory f, Player player, List<Vector3> beacons)
        {
            if (beacons.Count == 0) return 0;
            int n = 0;
            for (int i = 1; i < f.prebuildCursor; i++)
            {
                ref PrebuildData pb = ref f.prebuildPool[i];
                if (pb.id != i || pb.protoId != Plugin.SubstationItem || !IsOurSubstation(f, pb.pos, beacons)) continue;
                bool wasPaid = pb.itemRequired == 0;
                f.RemovePrebuildWithComponents(i);
                if (wasPaid) player.TryAddItemToPackage(Plugin.SubstationItem, 1, 0, true);
                n++;
            }
            var entities = new List<int>();
            for (int e = 1; e < f.entityCursor; e++)
                if (f.entityPool[e].id == e && f.entityPool[e].protoId == Plugin.SubstationItem && IsOurSubstation(f, f.entityPool[e].pos, beacons))
                    entities.Add(e);
            foreach (int e in entities)
            {
                int proto = 0;
                f.DismantleFinally(player, e, ref proto);
                if (proto > 0) player.TryAddItemToPackage(proto, 1, 0, true);
                n++;
            }
            return n;
        }

        /// <summary>True when the spot is exactly one of the spots this mod puts a substation at around one of the beacons.</summary>
        private static bool IsOurSubstation(PlanetFactory f, Vector3 pos, List<Vector3> beacons)
        {
            float r = f.planet.realRadius;
            Vector3 dir = pos.normalized;
            foreach (Vector3 b in beacons)
            {
                if ((b - pos).magnitude > SubDistances[SubDistances.Length - 1] + 3f) continue;
                foreach (float dist in SubDistances)
                    for (int k = 0; k < 8; k++)
                        if ((Around(b, r, k * Mathf.PI / 4f, dist) - dir).magnitude * r < 0.3f) return true;
            }
            return false;
        }

        private static bool IsOurs(string content)
        {
            if (string.IsNullOrEmpty(content)) return false;
            string[] parts = content.Split('\n');
            return parts.Length > 1 && parts[1] == Plugin.Tag;
        }

        private static List<Vector3> OurBeaconPositions(PlanetFactory f)
        {
            var list = new List<Vector3>();
            for (int i = 1; i < f.prebuildCursor; i++)
            {
                ref PrebuildData pb = ref f.prebuildPool[i];
                if (pb.id == i && pb.protoId == Plugin.BeaconItem && IsOurs(pb.content)) list.Add(pb.pos);
            }
            var markers = f.digitalSystem.markers;
            for (int m = 1; m < markers.cursor; m++)
            {
                MarkerComponent mk = markers.buffer[m];
                if (mk == null || mk.id != m || mk.entityId <= 0) continue;
                if (f.ReadMarkerTags(m) == Plugin.Tag) list.Add(f.entityPool[mk.entityId].pos);
            }
            return list;
        }

        /// <summary>True when foundation buried the node: the game moves a buried node 50 m down (PlanetFactory
        /// FlattenTerrainReform, VEIN_BURIED_OFS). Foundation laid without burying leaves the node at the surface,
        /// visible and minable, so it still counts as open.</summary>
        private static bool Buried(PlanetFactory f, Vector3 pos) => pos.magnitude < f.planet.realRadius - 25f;

        /// <summary>A dry, free spot just outside the patch: tried at 8 headings, then farther out.</summary>
        private static bool FindSpot(PlanetFactory f, PrefabDesc desc, Vector3 center, float reach, out Vector3 pos)
        {
            float r = f.planet.realRadius;
            for (float dist = reach + Clearance; dist <= reach + Clearance + 12f; dist += 4f)
            {
                for (int k = 0; k < 8; k++)
                {
                    if (!Ground(f, Around(center, r, k * Mathf.PI / 4f, dist), out Vector3 p)) continue;
                    if (Clear(f, p, Clearance, EntityClearance) && !Overlaps(f, desc, p)) { pos = p; return true; }
                }
            }
            pos = default;
            return false;
        }

        /// <summary>A free spot for the substation within its power reach of the beacon (closest first).</summary>
        private static bool FindSubstationSpot(PlanetFactory f, PrefabDesc desc, Vector3 beacon, out Vector3 pos)
        {
            float r = f.planet.realRadius;
            foreach (float dist in SubDistances)
            {
                if (desc.powerCoverRadius > 0f && dist > desc.powerCoverRadius - 2f) break;
                for (int k = 0; k < 8; k++)
                {
                    if (!Ground(f, Around(beacon, r, k * Mathf.PI / 4f, dist), out Vector3 p)) continue;
                    if (Clear(f, p, SubVeinClearance, SubEntityClearance) && !Overlaps(f, desc, p)) { pos = p; return true; }
                }
            }
            pos = default;
            return false;
        }

        /// <summary>The direction (unit vector) at heading a, dist metres along the ground from center.</summary>
        private static Vector3 Around(Vector3 center, float r, float a, float dist)
        {
            Vector3 up = center.normalized;
            Vector3 east = Vector3.Cross(Vector3.up, up);
            if (east.sqrMagnitude < 1e-4f) east = Vector3.Cross(Vector3.forward, up);
            east.Normalize();
            Vector3 north = Vector3.Cross(up, east);
            return (up * r + (east * Mathf.Cos(a) + north * Mathf.Sin(a)) * dist).normalized;
        }

        /// <summary>The ground point in that direction; false under water.</summary>
        private static bool Ground(PlanetFactory f, Vector3 dir, out Vector3 p)
        {
            PlanetData planet = f.planet;
            float h = planet.data.QueryModifiedHeight(dir);
            p = dir * h;
            return !(planet.waterItemId != 0 && h < planet.realRadius - 0.1f);
        }

        /// <summary>The game's own placement test: would the building's colliders hit a building, ghost or vein
        /// (what turns a ghost red)? Only works on the loaded (local) planet, which is the only one this mod acts on.</summary>
        private static bool Overlaps(PlanetFactory f, PrefabDesc desc, Vector3 pos)
        {
            PlanetPhysics physics = f.planet.physics;
            if (physics == null || desc.buildColliders == null) return false;
            Quaternion rot = Maths.SphericalRotation(pos, 0f);
            foreach (ColliderData c0 in desc.buildColliders)
            {
                Vector3 cpos = pos + rot * c0.pos;
                Quaternion cq = rot * c0.q;
                int n = Physics.OverlapBoxNonAlloc(cpos, c0.ext, Hits, cq, 395264, QueryTriggerInteraction.Collide);
                for (int i = 0; i < n; i++)
                    if (physics.GetColliderData(Hits[i], out ColliderData cd) && cd.isForBuild) return true;
            }
            return false;
        }

        private static bool Clear(PlanetFactory f, Vector3 p, float veinClearance, float entityClearance)
        {
            float v2 = veinClearance * veinClearance, e2 = entityClearance * entityClearance;
            for (int i = 1; i < f.veinCursor; i++)
                if (f.veinPool[i].id == i && (f.veinPool[i].pos - p).sqrMagnitude < v2) return false;
            for (int i = 1; i < f.entityCursor; i++)
                if (f.entityPool[i].id == i && (f.entityPool[i].pos - p).sqrMagnitude < e2) return false;
            for (int i = 1; i < f.prebuildCursor; i++)
                if (f.prebuildPool[i].id == i && (f.prebuildPool[i].pos - p).sqrMagnitude < e2) return false;
            return true;
        }

        /// <summary>An unpaid ghost of a building with no settings (the substation).</summary>
        private static void AddPlainGhost(PlanetFactory f, PrefabDesc desc, int itemId, Vector3 pos)
        {
            Quaternion rot = Maths.SphericalRotation(pos, 0f);
            PrebuildData pb = default;
            pb.isDestroyed = false;
            pb.protoId = (short)itemId;
            pb.modelIndex = (short)desc.modelIndex;
            pb.pos = pos;
            pb.pos2 = pos;
            pb.rot = rot;
            pb.rot2 = rot;
            pb.itemRequired = 1;
            f.AddPrebuildDataWithComponents(pb);
        }

        /// <summary>Adds the ghost as a blueprint paste does: unpaid (itemRequired 1). Paying up front would hide it from
        /// CheatEnabler's instant build, which only builds ghosts it pays for itself; the game's drones pay it either way.</summary>
        private static void AddGhost(PlanetFactory f, PrefabDesc desc, Vector3 pos, int icon, string title, string detail)
        {
            Quaternion rot = Maths.SphericalRotation(pos, 0f);
            PrebuildData pb = default;
            pb.isDestroyed = false;
            pb.protoId = Plugin.BeaconItem;
            pb.modelIndex = (short)desc.modelIndex;
            pb.pos = pos;
            pb.pos2 = pos;
            pb.rot = rot;
            pb.rot2 = rot;
            pb.InitParametersArray(2048);
            pb.parameters[0] = 83;                                                    // default colour
            pb.parameters[1] = (int)(desc.markerPointDefaultHeight * 100f + 0.5f);
            pb.parameters[2] = (int)(desc.markerPointDefaultRadius * 100f + 0.5f);
            pb.parameters[3] = 2;                                                     // visibility, as a new beacon
            pb.parameters[4] = 2;                                                     // detail level, as a new beacon
            pb.parameters[5] = icon;
            // the comment's per-letter colours, as a blueprint stores them: [47] = comment length, then one colour index
            // per letter (0 = default). Without them the built beacon has a comment but no colour array, and anything
            // that copies it later (blueprint copy, BlueprintTweaks' dismantle undo) crashes on the missing array.
            pb.parameters[47] = detail.Length;
            // word, tags, name, comment (BuildingParameters marker content). The word is the beacon's floating label:
            // the game's marker renderer has room for 2 characters only (MarkerUIRenderer.PopulateMinimal, a 2-quad
            // buffer; longer throws every frame), so it stays empty and the ore icon does the showing.
            pb.content = "" + "\n" + Plugin.Tag + "\n"
                         + BuildingParameters.ContentEscape(title) + "\n" + BuildingParameters.ContentEscape(detail);
            pb.itemRequired = 1;
            f.AddPrebuildDataWithComponents(pb);
        }
    }

}
