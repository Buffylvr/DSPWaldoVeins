# WaldoVeins

Where are the ore patches nobody is mining yet? WaldoVeins marks every **unmined ore patch** on the planet you're on
with a **Holo Beacon** showing the ore's icon, so you can spot them from orbit. One click puts them up, one click
takes them all down again.

**Shortcut: Left Ctrl + Left Shift + V** opens and closes the WaldoVeins window. **Left Ctrl + Left Shift + Left Alt
+ V** removes this mod's beacons on the current planet without opening it. Both can be changed in the config
(`Keys.OpenWindow`, `Keys.Remove`).

**中文：** 支持游戏的全部语言（跟随游戏语言自动切换，缺省为英文），见下方 [中文说明](#中文说明)。中文由 AI 语言模型生成，作者不懂中文。

## Features

- **Finds unmined patches** on the current planet: patches with no miner on any node, where at least one node is not
  buried. A node counts as buried only when foundation hid it (the game's "bury veins" option); nodes that sit on
  foundation but are still visible can be mined, so they count as open. Patches you buried on purpose are left
  alone.
- **Pick the ores** you care about in the window; your choice is remembered.
- **Marks each patch with a Holo Beacon** showing the ore's icon. Select a beacon to read "Unmined: Coal" and the
  node count (and how many nodes are buried).
- **Powers the beacons:** each beacon gets a Satellite Substation beside it (see [Power](#power)).
- **Builds like a blueprint paste:** everything goes down as construction ghosts paid from your inventory, so your
  drones build them, or CheatEnabler's instant build if you use it.
- **Removes only its own buildings,** never yours, and gives the items back.
- **Every language the game offers** (English, Simplified Chinese, French, German, Japanese, Korean, Spanish,
  Russian), following the game's language, with English as the fallback. Everything but English was written by an
  AI language model, best effort (a small note says so); corrections are very welcome.

## Install

Install from Thunderstore with **r2modman** (or the Thunderstore app). BepInEx is installed with it automatically.

To install by hand, copy `WaldoVeins.dll` to `BepInEx/plugins/WaldoVeins/`. You also need BepInEx 5.

## The window (Ctrl+Shift+V)

It lists every ore on the planet you're on, with how many patches are **to mark**, already **marked**, all **buried**, or
**mined**. Tick the ores you want (only ores with patches to mark can be ticked), then:

- **Place beacons (N):** one beacon, plus a substation, per unmined patch of the ticked ores.
- **Remove beacons (N):** takes down every beacon and substation this mod placed on this planet.
- The window shows how many Holo Beacons and Satellite Substations you carry. Each patch needs one of each.

It acts on the current planet only, and closes when you leave it.

## Where things go

For each unmined patch:

1. **The beacon** goes just outside the patch: 3 m beyond its outermost node, trying 8 directions around it, then
   moving out in 4 m steps up to 12 m further.
2. **The substation** goes 6 m from the beacon, trying 8 directions around it, then 9 m and 12 m. That keeps the
   beacon well inside the substation's power area.

A spot is used only if it is:

- on dry land (not under water);
- clear of ore nodes (3 m for a beacon, 4.5 m for a substation);
- clear of every building and ghost: it must pass the **game's own collision test**, the one that turns a ghost
  red, plus a minimum distance between centres (4 m for a beacon, 5 m for a substation).

If two patches are close together (within 15 m of a patch's edge), one beacon marks both. A patch that already has
one of this mod's beacons nearby counts as marked and is skipped.

**If there's no room:** a patch with no free beacon spot is skipped. A beacon with no free substation spot is still
placed, without a substation. The result line in the window (in amber, under the buttons) tells you how many of each, so you can place those by hand.

## Power

A Holo Beacon only shows its icon while it has power: the game hides an unpowered beacon unless you're within about
30 m of it. So each beacon gets a **Satellite Substation** beside it, which:

- covers the beacon with power;
- **links to a power grid in reach** (its normal connection range), like any substation you build yourself.

A substation only carries power, it doesn't make any. On a planet, or a part of one, **with no grid in reach**, the
beacon and substation stay dark until a grid arrives: once you build power within reach, they link up and the beacon
lights. Its power use is tiny.

## Paying for it

Beacons and substations are placed as **unpaid ghosts**, just like a blueprint paste:

- your construction drones take a Holo Beacon / Satellite Substation from your inventory when they build each one;
- with **CheatEnabler**'s instant build, they're built at once, paid from your inventory;
- if you run out, the rest wait as ghosts until you have more.

**Remove** takes down built ones (the items go back to your inventory) and deletes ghosts (an item is refunded only
if it was already paid for).

## What Remove takes

Only what this mod placed:

- **beacons** tagged "WaldoVeins" (you can see the tag on the beacon);
- **substations** standing at the exact spot this mod puts one beside one of its beacons.

Beacons and substations you built yourself are never touched. If you've connected your own buildings to one of this
mod's substations, removing it may cut their power, as removing any substation would.

## Config

`BepInEx/config/buffylvr.dsp.waldoveins.cfg`:

- `Keys.OpenWindow` (Left Ctrl + Left Shift + V), `Keys.Remove` (Left Ctrl + Left Shift + Left Alt + V)
- `UI.Scale`: window size, 0.5 to 3
- `UI.SkippedOres`: the ores you unticked (set from the window)

## 中文说明

WaldoVeins 用 **全息信标** 标出当前星球上 **所有未开采的矿脉**（没有采矿机，且至少有一个矿点未被地基掩埋；铺了地基但仍然可见的矿点仍可开采，算作未掩埋），信标显示矿物图标。

- **快捷键：左 Ctrl + 左 Shift + V** 打开或关闭窗口；**左 Ctrl + 左 Shift + 左 Alt + V** 直接移除本模组在当前星球放置的信标。
- 在窗口中勾选需要的矿物（会被记住），按 **放置信标**。
- **供电：** 全息信标只在有电时显示，所以每个信标旁都会放一座 **卫星配电站**（距信标 6–12 米），它会连接到范围内的电网。没有电网的地方，信标会保持暗着，直到附近建起电网。
- **位置：** 信标放在矿脉外 3 米起（8 个方向，向外最多再 12 米），配电站放在信标周围 6、9、12 米处。只使用陆地上、远离矿点、并通过游戏自身碰撞检测的位置；放不下时会在消息中说明。
- **付费：** 以未付费的虚影放置（和粘贴蓝图一样），由建造无人机或 CheatEnabler 的即时建造从背包中扣除物品。
- **移除** 只会移除本模组放置的信标和配电站，并退还物品。
