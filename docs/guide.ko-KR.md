# 사용 가이드

[English](guide.en-US.md) · [日本語](guide.ja-JP.md) · **한국어** · [简体中文](guide.zh-CN.md) · [繁體中文](guide.zh-TW.md)

Unity 2022.3 이상에서 저장소 루트를 엽니다. 다른 프로젝트에서는 VPM으로 설치한 후 **Tools → VRCLearn → Package Maker** 를 엽니다. 기본 언어는 시스템 설정을 따릅니다. 창에서 다른 언어를 선택하면 선택이 저장됩니다.

## Create package

패키지 ID, 표시 이름, 버전, 작성자 및 공개 이메일을 입력합니다. Editor와 Runtime 중 하나 또는 둘 다 선택합니다. 어셈블리 정의 생성은 선택 사항입니다.

`package.json`, 변경 기록의 날짜가 있는 제목, Git 태그에 같은 버전을 사용하세요. 정식 버전은 `1.0.0`, 사전 릴리스는 `1.0.0-beta.1`처럼 입력하고 `v` 접두사와 빌드 메타데이터는 생략하세요. 사전 릴리스는 GitHub의 Latest를 변경하지 않습니다. VPM 인덱스에 정식 버전만 포함하려면 `source.json`에 `"stableOnly": true`를 설정하세요.

## Convert assets

`Assets/` 아래 폴더를 선택합니다. 파일과 `.meta`를 함께 이동하고 Editor 폴더를 분리합니다. 고정 경로와 참조를 확인하고 기존 어셈블리 정의가 있으면 생성을 끄세요.

## Initialize repository

초기화할 때 회사 이름과 제품 이름의 기본값을 작성자와 표시 이름으로 바꿉니다. Windows 패키지 이름과 설명에는 패키지 ID와 설명을 사용합니다. 미리 보기에서 새 값을 확인할 수 있습니다. 이미 변경한 값은 유지됩니다.

템플릿 사본에서 GitHub 소유자/저장소와 테마 색상을 입력합니다. 배포 워크플로, Git 제외 규칙, 배포 목록, 변경 기록, 5개 언어의 README와 가이드를 검토합니다. 목록에 표시된 파일만 교체됩니다.

**Theme scheme** 에서 9가지 색 구성표 중 하나를 선택하세요. 기본값은 **Tonal Spot** 입니다. 5개 언어의 README에 버전 배지와 VPM, UnityPackage, Git 버튼이 추가됩니다. 배포 사이트와 같은 색상의 SVG는 `docs/assets/buttons/`에 저장되며 도구를 삭제해도 유지됩니다. 배지와 다운로드 링크는 릴리스 공개 후 작동합니다.

저장소를 초기화할 때 **README 레이아웃**을 선택하세요. 기본값인 **제목과 배너**는 배너 위에 패키지 이름을 표시합니다. 배너를 숨기려면 **제목만**, 이미지에 이름이 포함되어 있으면 **배너만**을 선택하세요.

초기화 전에 원하는 이미지를 추가하세요. 공통 84px 아이콘은 `docs/assets/icon.svg` 또는 `docs/assets/icon.png`, 전체 너비 배너는 `docs/assets/banners/<locale>.svg` 또는 `docs/assets/banners/<locale>.png`에 저장하세요. 두 형식이 모두 있으면 SVG를 우선 사용합니다. 사용 예시는 `docs/assets/demos/<locale>/demo.svg`에 저장하세요. `<locale>` 자리에 `ko-KR` 같은 언어 코드를 넣으세요. 배너가 없는 언어에는 패키지 이름이 표시되며 아이콘과 사용 예시는 파일이 있을 때만 표시됩니다.

적용 전에 변경 사항을 확인하세요. 백업이나 실행 취소는 지원하지 않습니다. 컴파일 후 제거 버튼을 누르면 로컬 변경 사항을 포함한 도구 폴더가 영구 삭제됩니다. 유지하려면 선택을 해제하거나 창을 닫으세요. 배포는 별도로 진행합니다.

[Package Maker](README.ko-KR.md) · [VPM Template Docs](https://github.com/VRCLearn/VPM-Template-Docs/blob/main/ko-KR/package.md)
