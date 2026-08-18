# Korean UI

All player-facing gameplay text in the demo is Korean.

Examples:

- `투구`
- `스윙`
- `캐릭터 변경`
- `볼`
- `스트라이크`
- `아웃`
- `파울`
- `헛스윙`
- `1루타 / 2루타 / 3루타`
- `홈런`
- `1회 초 / 1회 말`
- `원정 / 홈`

Strings are centralized in:

```text
Assets/BaseballGame/Runtime/UI/GameTextKo.cs
```

## Korean TMP font handling

The demo adds `KoreanTmpFontBootstrap`.

At runtime it attempts to create a dynamic TMP font asset from Korean-capable fonts installed
on the operating system. This avoids bundling a separate font file in the source portfolio.

Preferred system font names include common Korean fonts across Android, Windows, macOS/iOS.

If no compatible OS font is found, the project logs a warning and leaves the existing TMP
font in place.
