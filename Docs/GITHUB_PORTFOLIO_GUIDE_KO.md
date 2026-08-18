# GitHub 포트폴리오 구성 안내

저장소의 첫 화면에서는 `README.md`를 중심으로 프로젝트를 소개합니다.

## 권장 구성

```text
/
├─ README.md
├─ PORTFOLIO_KO.md
├─ Docs/
│  ├─ ARCHITECTURE.md
│  ├─ KOREAN_UI.md
│  ├─ OPTIMIZATION.md
│  ├─ GITHUB_PORTFOLIO_GUIDE_KO.md
│  └─ Images/
│     └─ gameplay_main.png
├─ Assets/
├─ Packages/
└─ ProjectSettings/
```

## 문서 역할

- `README.md` — 채용 담당자가 처음 보는 프로젝트 소개
- `PORTFOLIO_KO.md` — 구현 내용과 면접 설명 포인트 요약
- `ARCHITECTURE.md` — 주요 게임플레이 코드 구조
- `KOREAN_UI.md` — 현재 게임 UI와 조작 방식
- `OPTIMIZATION.md` — 런타임 구조 및 최적화 관점
- `Images/gameplay_main.png` — 실제 게임 플레이 화면

## 업로드 전 확인

`Library`, `Temp`, `Logs`, `Obj` 등 Unity가 자동 생성하는 폴더는 저장소에 포함하지 않습니다.

`Assets`, `Packages`, `ProjectSettings`와 포트폴리오 문서는 포함합니다.

README의 게임 화면은 `Docs/Images/gameplay_main.png` 상대 경로를 사용하므로 GitHub에서도 바로 표시됩니다.
