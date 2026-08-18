# GitHub 포트폴리오 구성 안내

이 저장소는 그대로 GitHub에 업로드했을 때 `README.md`가 포트폴리오 첫 화면으로 보이도록 구성되어 있습니다.

## 권장 저장소 구성

```text
/
├─ README.md
├─ PORTFOLIO_KO.md
├─ Docs/
│  ├─ Images/
│  │  └─ gameplay_main.png
│  └─ GITHUB_PORTFOLIO_GUIDE_KO.md
├─ Assets/
├─ Packages/
└─ ProjectSettings/
```

## GitHub에서 보여주는 순서

1. `README.md` 상단의 실제 게임 플레이 이미지
2. 프로젝트 소개
3. 핵심 구현 시스템
4. 대표 문제 해결 사례
5. 주요 코드 구조
6. 실행 방법

## 업로드 전 확인

- `Library/`, `Temp/`, `Logs/`, `Obj/` 폴더는 Git에 올리지 않습니다.
- `Assets/`, `Packages/`, `ProjectSettings/`는 반드시 포함합니다.
- README의 이미지는 `Docs/Images/gameplay_main.png` 상대 경로를 사용하므로 별도 URL 없이 GitHub에서 바로 표시됩니다.
