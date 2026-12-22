<p align="center">
  <a href="README.md"><img alt="한국어 (현재 문서)" src="https://img.shields.io/badge/%ED%95%9C%EA%B5%AD%EC%96%B4-%ED%98%84%EC%9E%AC%20%EB%AC%B8%EC%84%9C-1f6feb?style=for-the-badge"></a>
  <a href="README.en.md"><img alt="English" src="https://img.shields.io/badge/English-Read%20in%20English-6e7681?style=for-the-badge"></a>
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

## 변경 이력

전체 변경 이력 2개는 [`changelog/`](changelog/) 폴더에 10개씩 나눠 있습니다 (번호가 클수록 최신, 최신 파일: [`CHANGELOG-001.md`](changelog/CHANGELOG-001.md)). 릴리즈별 요약은 [Releases](../../releases).

# Modding Stats Helper

무기 개조 화면에서 부품에 마우스를 올리면 **그 부품의 능력치**를 툴팁에 보여 주고, 지금 달린 부품과 **비교**해 주는 모드입니다. 좋아지는 값과 나빠지는 값을 색으로 나눕니다.

**현재 기준 SPT 5.0**

SPT 4.1을 쓰시면 [이전 판(4.1)](https://github.com/danyhappy564-cmyk/Wara-ModdingStatsHelper-zzap--Bootleg-/releases/tag/4.1)을 받으십시오. 소스는 [`4.1` 브랜치](https://github.com/danyhappy564-cmyk/Wara-ModdingStatsHelper-zzap--Bootleg-/tree/refs/heads/4.1)에 있습니다.

원작: ChooChoo (wara)

## 쓰는 법

무기 개조 화면이나 프리셋 편집 화면에서 부품 칸을 열고 부품에 마우스를 올립니다.

| 동작 | 보이는 것 |
|---|---|
| 그냥 올리기 | 지금 달린 부품과의 차이 (`COMPARISON`) |
| **왼쪽 Ctrl**을 누른 채 | 그 부품의 능력치 (`STATS`) |

빈 칸에 달 부품이나 이미 달린 부품은 비교할 것이 없으므로 바로 능력치를 보여 줍니다. 차이가 없으면 `SAME STATS`로 나옵니다. 설정 항목은 없습니다.

## 설치

`Wara-ModdingStatsHelper-2.0.0.zip`을 SPT 폴더에 풉니다. 클라 모드 하나뿐입니다.

`BepInEx/plugins/Wara-ModdingStatsHelper.dll`

## 빌드

```
dotnet build Wara-ModdingStatsHelper.sln -c Release
```

`release/Wara-ModdingStatsHelper-<버전>.zip`이 만들어집니다. 게임 설치 없이 빌드됩니다.

## 라이선스

[LICENSE.txt](LICENSE.txt) 참고.
