# 예제 패키지 확인

[English](guide.en-US.md) · [日本語](guide.ja-JP.md) · **한국어** · [简体中文](guide.zh-CN.md) · [繁體中文](guide.zh-TW.md)

Unity 2022.3 이상에서 저장소 루트를 엽니다. 컴파일이 끝나면 **Tools → VRCLearn → Package Example**을 선택합니다. 대화 상자에 현재 Unity 버전이 표시되는지 확인하세요.

메뉴가 없으면 Console에서 컴파일 오류를 확인하고 Package Manager의 **In Project**에 **VRCLearn Package Example**이 있는지 확인하세요.

## 개발 프로젝트의 VPM 의존성

[프로젝트 매니페스트](../Packages/vpm-manifest.json)의 초기 의존성 목록은 비어 있습니다. 예제에는 VRChat SDK, Bootstrap, Resolver가 포함되지 않습니다. VPM 의존성을 추가했다면 Unity를 열기 전에 ALCOMD 또는 VCC로 복원하세요.

## 수정할 파일

- [메뉴 명령](../Packages/com.vrclearn.example/Editor/PackageExample.cs)에서 대화 상자 내용을 바꿉니다. 저장하고 다시 컴파일한 후 명령을 실행하세요.
- [매니페스트](../Packages/com.vrclearn.example/package.json)에서 패키지 이름, 표시 이름, 버전을 설정합니다. 폴더 이름을 패키지 ID와 일치시키세요.
- 패키지 이름을 변경하면 [`Packages/.gitignore`](../Packages/.gitignore)와 [`.github/workflows/release-package.yml`](../.github/workflows/release-package.yml)의 `package` 입력에 있는 `com.vrclearn.example`도 바꾸세요. 전자는 Git에 포함할 소스를, 후자는 배포할 패키지를 지정합니다.
- [source.json](../source.json)에 카탈로그 URL과 GitHub 저장소를 지정합니다. 카탈로그는 `githubRepos`에 있는 저장소에서 공개 릴리스를 가져옵니다.
- 배포할 버전에 맞춰 [변경 기록](../CHANGELOG.md)을 업데이트합니다.

저장소의 가이드와 이미지는 `docs/`에 둡니다. ZIP에 포함할 문서는 임베디드 패키지의 `Documentation~/`에 둡니다. 수동 설치용 UnityPackage에서는 이름이 `~`로 끝나는 폴더가 제외됩니다.

[패키지 배포 가이드](https://github.com/VRCLearn/VPM-Template-Docs/blob/main/ko-KR/package.md)
