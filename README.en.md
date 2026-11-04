<p align="center">
  <a href="README.md"><img alt="한국어" src="https://img.shields.io/badge/%ED%95%9C%EA%B5%AD%EC%96%B4-%ED%95%9C%EA%B5%AD%EC%96%B4%EB%A1%9C%20%EB%B3%B4%EA%B8%B0-6e7681?style=for-the-badge"></a>
  <a href="README.en.md"><img alt="English (this page)" src="https://img.shields.io/badge/English-This%20page-1f6feb?style=for-the-badge"></a>
</p>

### ⚠️ IMPORTANT NOTICE / DISCLAIMER

**Original Works:**

1. **warawanaidene** — Modding Stats Helper (original)
   - Repository: [warawanaidene/ModdingStatsHelper](https://github.com/warawanaidene/ModdingStatsHelper)
2. **Soulztorm** — Wara-ModdingStatsHelper (fork this port descends from)
   - Repository: [Soulztorm/Wara-ModdingStatsHelper](https://github.com/Soulztorm/Wara-ModdingStatsHelper)

- **License:** See upstream repository
- **This Port By:** R_F (danyhappy564-cmyk) — unofficial, AI-assisted port. Not affiliated with or endorsed by the original author.

1. **Reflection & Take-Downs:** I deeply reflect on the ECOT incident. As an AI-assisted "vibe coder," I will immediately delete files if the original authors ask.
2. **No Re-Distribution:** These ported builds are unverified, temporary fixes. Please do NOT re-upload or share them anywhere else.
3. **Do Not Pester Original Authors:** Never report bugs or pester original modders regarding issues from my unofficial ports.
4. **Full Credit & Respect:** I will always credit original creators on GitHub and prioritize their decisions above all else.
5. **Support Original Creators:** Instead of using my ports, please visit the original authors' Forge pages to leave kind words or tips.

---

## Changelog

The full changelog (1 entry) is in the [`changelog/`](changelog/) folder, 10 per file (higher number = newer, latest: [`CHANGELOG-001.md`](changelog/CHANGELOG-001.md)). Per-release summaries: [Releases](../../releases).

# Modding Stats Helper (fork)

> **Original author · Original repository**
> **wara** / ChooChoo — original project of https://github.com/danyhappy564-cmyk/Wara-ModdingStatsHelper
>
> This is a **fork** of the original above. Features are unchanged;
> it was only **ported to build and run on SPT 4.1**.

Hover over a part in the weapon-modding screen to see its stats in a tooltip,
with colored increases/decreases **compared** to the installed part. `CTRL` toggles stats ↔ comparison view.

Currently targets **SPT 4.1**.

---

## Changes in the 4.1 port

**One type name:** `ItemAttributeClass` → `EFT.InventoryLogic.ItemAttribute`

Renamed during 4.1 client deobfuscation. Cross-checked with two independent sources:

| Source | Result |
|---|---|
| SPT 4.1 wiki `Class_Name_Mappings.md` | `` `ItemAttributeClass` `` → `` `EFT.InventoryLogic.ItemAttribute` `` |
| assembly-tool `GClass-Mappings.json5` | `GClass3375` → `ItemAttribute` (namespace `EFT.InventoryLogic`) |

Other types (`SimpleTooltip`, `GridItemView`, `DropDownMenu`, `ModdingScreenSlotView`,
`EditBuildScreen`, `MenuTaskBar`, `EEftScreenType`, `EItemAttributeId`,
`EItemAttributeLabelVariations`) already had real names, so are absent from the rename table and unchanged.

**The `slot_0` field is unchanged.** assembly-tool's `ObfuscatedFieldRenamer` only renames
fields starting with obfuscation prefixes (`Class`, `GClass`, `GStruct`, `method` …);
`slot` is absent. That is a **tool property**, not a BSG promise, so lookup is now
defensive: tries `slot_0`, then falls back to the unique instance field of type `Slot`
in `ModdingScreenSlotView`, with a log. Previously a missing field only triggered
a `null` check and silent return, leaving no log when comparison stopped working.

**Build configuration was also rebuilt:**

- Legacy csproj → SDK style; `net471` → `netstandard2.1`
- Removed all `..\..\..\` relative paths, which only worked with the repository **exactly
  three levels inside** SPT. Clones elsewhere silently left every reference unresolved
- Removed `spt-core`: no `SPT.Core` types are used, and the assembly is absent
  from 4.1 installations
- Removed `Properties/AssemblyInfo.cs`, moving values into csproj (version `1.1.1` preserved)

---

## Build

```
dotnet build Wara-ModdingStatsHelper.sln
```

Paths use `SptRoot`, default `E:\SPT 4.1`, overridable with `-p:SptRoot=...` or
the same-named environment variable. Wrong paths explain the cause instead of flooding reference errors:

```
error : SptRoot 'D:\wrong' does not look like an SPT install
        (missing EscapeFromTarkov_Data\Managed\Assembly-CSharp.dll).
```

Builds copy directly to `$(SptRoot)\BepInEx\plugins\` and create a distribution zip in `Release\`.

## Installation

Put `Wara-ModdingStatsHelper.dll` in `BepInEx\plugins\`.
No server component.

