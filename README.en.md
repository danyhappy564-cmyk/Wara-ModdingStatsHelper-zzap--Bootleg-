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

The full changelog (2 entries) is in the [`changelog/`](changelog/) folder, 10 per file (higher number = newer, latest: [`CHANGELOG-001.md`](changelog/CHANGELOG-001.md)). Per-release summaries: [Releases](../../releases).

# Modding Stats Helper

Hover a part in the weapon modding screen to see **its stats** in the tooltip and **compare** it with the part you have installed. Better and worse values use different colors.

**Current target: SPT 5.0**

On SPT 4.1, use the [previous release (4.1)](https://github.com/danyhappy564-cmyk/Wara-ModdingStatsHelper-zzap--Bootleg-/releases/tag/4.1). Its source is on the [`4.1` branch](https://github.com/danyhappy564-cmyk/Wara-ModdingStatsHelper-zzap--Bootleg-/tree/refs/heads/4.1).

Original: ChooChoo (wara)

## How to use

Open a part slot in the weapon modding or preset editing screen and hover a part.

| Action | Shows |
|---|---|
| Hover | Difference to the installed part (`COMPARISON`) |
| Hover while holding **Left Ctrl** | Stats of that part (`STATS`) |

Parts for an empty slot and the installed part itself have nothing to compare, so they show their stats right away. If nothing differs it shows `SAME STATS`. There are no settings.

## Install

Extract `Wara-ModdingStatsHelper-2.0.0.zip` into the SPT folder. It is a single client plugin.

`BepInEx/plugins/Wara-ModdingStatsHelper.dll`

## Build

```
dotnet build Wara-ModdingStatsHelper.sln -c Release
```

Creates `release/Wara-ModdingStatsHelper-<version>.zip`. No game install needed.

## License

See [LICENSE.txt](LICENSE.txt).
