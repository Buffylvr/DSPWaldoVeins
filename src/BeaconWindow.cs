using System;
using System.Collections.Generic;
using UnityEngine;

namespace WaldoVeins
{
    /// <summary>
    /// The WaldoVeins window (the Place hotkey): every ore on the current planet with its unmined patches, a tick box
    /// per ore, and buttons to place beacons on the ticked ores or remove this mod's beacons. The ticks are remembered
    /// (config "SkippedOres"). Drawn with the shared game-style skin.
    /// </summary>
    internal static class BeaconWindow
    {
        private const int WindowId = 0x5EB3AC;
        private const float Width = 560;

        private static bool open;
        private static Rect rect = new Rect(0, 140, Width, 300);
        private static bool placed;
        private static int planetId;
        private static List<Beacons.OreRow> rows = new List<Beacons.OreRow>();
        private static int ourBeacons, beaconsInPack, substationsInPack;
        private static float nextRefresh;
        private static string lastResult = "";
        private static Vector2 scroll;
        private static GUIStyle dim, right, result;

        private static float Scale => Mathf.Max(0.5f, Plugin.UiScale);

        public static bool Open => open;

        /// <summary>Shows a result line in the window (used when the Remove hotkey is pressed with the window open).</summary>
        public static void SetResult(string text) => lastResult = text ?? "";

        /// <summary>Height of the wrapped result text. Counted word by word: GUIStyle.CalcHeight under-measures
        /// wrapped text in the game font.</summary>
        private static float ResultHeight()
        {
            if (result == null || lastResult.Length == 0) return 0f;
            float width = Mathf.Min(Width, rect.width > 0 ? rect.width : Width) - 30f;
            int lines = 1;
            float x = 0f, space = result.CalcSize(new GUIContent(" ")).x;
            foreach (string word in lastResult.Split(' '))
            {
                float w = result.CalcSize(new GUIContent(word)).x;
                if (x > 0f && x + space + w > width) { lines++; x = w; }
                else x += (x > 0f ? space : 0f) + w;
            }
            return lines * result.lineHeight + 6f;
        }

        public static void Toggle()
        {
            if (open)
            {
                open = false;
                return;
            }
            PlanetFactory f = GameMain.localPlanet?.factory;
            if (f == null) return;
            open = true;
            lastResult = "";
            Refresh(f);
            if (!placed)
            {
                rect.x = Mathf.Max(20, (Screen.width / Scale - Width) / 2);
                placed = true;
            }
        }

        /// <summary>Called every frame from Plugin.Update: closes the window off-planet, refreshes the counts.</summary>
        public static void Tick()
        {
            if (!open) return;
            PlanetFactory f = GameMain.localPlanet?.factory;
            if (f == null || f.planetId != planetId)
            {
                open = false;
                return;
            }
            if (Time.unscaledTime >= nextRefresh) Refresh(f);
        }

        private static void Refresh(PlanetFactory f)
        {
            planetId = f.planetId;
            rows = Beacons.Survey(f, out ourBeacons);
            beaconsInPack = GameMain.mainPlayer?.package?.GetItemCount(Plugin.BeaconItem) ?? 0;
            substationsInPack = GameMain.mainPlayer?.package?.GetItemCount(Plugin.SubstationItem) ?? 0;
            nextRefresh = Time.unscaledTime + 2f;
        }

        public static List<Rect> ActiveRects()
        {
            var list = new List<Rect>();
            if (open && Visible()) list.Add(rect);
            return list;
        }

        private static bool Visible() =>
            GameMain.data != null && GameMain.isRunning && UIRoot.instance != null && UIRoot.instance.uiGame.active;

        public static void Draw()
        {
            if (!open || !Visible()) return;
            GUISkin oldSkin = GUI.skin;
            GUI.skin = GameSkin.Skin;
            Matrix4x4 old = GUI.matrix;
            float s = Scale;
            GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(s, s, 1));
            try
            {
                if (dim == null)
                {
                    dim = new GUIStyle(GameSkin.DimLabel) { wordWrap = true };
                    right = new GUIStyle(GameSkin.DimLabel) { alignment = TextAnchor.MiddleRight };
                    result = new GUIStyle(GameSkin.DimLabel) { wordWrap = true };
                    result.normal.textColor = new Color(1f, 0.85f, 0.45f, 1f);   // stands out from the dim text
                }
                float sw = Screen.width / s, sh = Screen.height / s;
                // fixed size from the row count (no resizing flicker); the list scrolls when it doesn't fit
                rect.width = Mathf.Min(Width, sw - 20);
                rect.height = Mathf.Min(sh - 40, 205 + Mathf.Max(1, rows.Count) * 30 + (lastResult.Length > 0 ? ResultHeight() + 8 : 0)
                                                 + (L.Note.Length > 0 ? 24 : 0));
                rect.x = Mathf.Clamp(rect.x, 0, Mathf.Max(0, sw - rect.width));
                rect.y = Mathf.Clamp(rect.y, 0, Mathf.Max(0, sh - rect.height));
                rect = GUI.Window(WindowId, rect, DrawWindow, L.T("WaldoVeins", "WaldoVeins（矿脉信标）"));
            }
            finally
            {
                GUI.matrix = old;
                GUI.skin = oldSkin;
            }
        }

        private static void DrawWindow(int id)
        {
            PlanetFactory f = GameMain.localPlanet?.factory;
            string planet = f?.planet?.displayName ?? "";
            GUILayout.Label(L.T($"Unmined ore patches on {planet} (no miner, not all buried by foundation):",
                                $"{planet} 上未开采的矿脉（没有采矿机，未全部被地基覆盖）："), GameSkin.Header);

            int toMark = 0;
            scroll = GUILayout.BeginScrollView(scroll, false, false, GUIStyle.none, GUI.skin.verticalScrollbar, GUILayout.ExpandHeight(true));
            if (rows.Count == 0)
            {
                GUILayout.Label(L.T("This planet has no ore veins.", "这个星球没有矿脉。"), dim);
            }
            foreach (Beacons.OreRow r in rows)
            {
                bool want = !Plugin.IsSkipped(r.Ore);
                if (want) toMark += r.ToMark;
                GUILayout.BeginHorizontal();
                bool now = r.ToMark > 0
                    ? GameSkin.Toggle(want, r.Name, GUILayout.Width(220))
                    : Label(r.Name, 220);
                if (now != want) Plugin.SetSkipped(r.Ore, !now);
                GUILayout.Label(Counts(r), right, GUILayout.ExpandWidth(true));
                GUILayout.EndHorizontal();
            }
            GUILayout.EndScrollView();

            GUILayout.Space(4);
            GUILayout.BeginHorizontal();
            if (GUILayout.Button(L.T("All", "全选"), GUILayout.Width(70)))
            {
                foreach (Beacons.OreRow r in rows) Plugin.SetSkipped(r.Ore, false);
            }
            if (GUILayout.Button(L.T("None", "全不选"), GUILayout.Width(70)))
            {
                foreach (Beacons.OreRow r in rows) Plugin.SetSkipped(r.Ore, true);
            }
            GUILayout.FlexibleSpace();
            GUILayout.Label(L.T($"In inventory: {beaconsInPack} Holo Beacons, {substationsInPack} Satellite Substations (one of each per patch)",
                                $"背包中：全息信标 {beaconsInPack} 个，卫星配电站 {substationsInPack} 座（每处矿脉各一个）"), dim);
            GUILayout.EndHorizontal();

            GUILayout.Space(4);
            GUILayout.BeginHorizontal();
            GUI.enabled = toMark > 0;
            if (GUILayout.Button(L.T($"Place beacons ({toMark})", $"放置信标（{toMark}）")) && f != null)
            {
                lastResult = Plugin.Run(() => Beacons.Place(f, GameMain.mainPlayer, ore => !Plugin.IsSkipped(ore)), popup: false);
                Refresh(f);
            }
            GUI.enabled = ourBeacons > 0;
            if (GUILayout.Button(L.T($"Remove beacons ({ourBeacons})", $"移除信标（{ourBeacons}）")) && f != null)
            {
                lastResult = Plugin.Run(() => Beacons.Remove(f, GameMain.mainPlayer), popup: false);
                Refresh(f);
            }
            GUI.enabled = true;
            if (GUILayout.Button(L.T("Close", "关闭"), GUILayout.Width(90))) open = false;
            GUILayout.EndHorizontal();

            if (lastResult.Length > 0) GUILayout.Label(lastResult, result, GUILayout.Height(ResultHeight()));
            L.DrawNote();
            GUI.DragWindow();
        }

        private static bool Label(string text, float width)
        {
            GUILayout.Label("      " + text, dim, GUILayout.Width(width));
            return false;
        }

        private static string Counts(Beacons.OreRow r)
        {
            var parts = new List<string>();
            if (r.ToMark > 0) parts.Add(L.T($"{r.ToMark} to mark", $"{r.ToMark} 处待标记"));
            if (r.Marked > 0) parts.Add(L.T($"{r.Marked} marked", $"{r.Marked} 处已标记"));
            if (r.Covered > 0) parts.Add(L.T($"{r.Covered} buried", $"{r.Covered} 处被地基掩埋"));
            if (r.Mined > 0) parts.Add(L.T($"{r.Mined} mined", $"{r.Mined} 处已开采"));
            return string.Join(L.T(" · ", " · "), parts.ToArray());
        }
    }
}
