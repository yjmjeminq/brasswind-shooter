# 아침에 할 일

- [ ] **이번 전투 수정판은 Windows x64용이다.** 이 PC에서는 `Builds/Brasswind-Arcade-PC/Brasswind.exe`를 실행한다. 다른 PC에서는 [Windows 전투 수정판 ZIP](https://github.com/yjmjeminq/brasswind-shooter/releases/download/windows-arcade-20261210/Brasswind-Arcade-Windows-x64.zip)의 압축을 모두 풀고 같은 이름의 실행 파일을 연다.
- [ ] 1 또는 2로 비행사를 고르고 Enter로 출격한다. WASD/방향키로 이동, Z로 연사, X를 눌렀다 떼어 차지샷, C로 폭탄을 쓴다. X를 짧게 누르면 단발, 충전 45%부터 약차지, 완충음을 듣고 떼면 해린은 관통탄, 미나는 다섯 갈래 확산탄을 쏜다.
- [ ] P 또는 B 표식이 달린 적을 격추한 뒤 보급품 가까이 날아간다. P는 화력 3단계까지, B는 출격 때의 폭탄 수까지 보충한다. 최대치에서 획득하면 750점이다. 피격되면 화력 한 단계가 내려간다.
- [ ] **알려진 검증 한계** — 이 회차의 Editor batchmode는 라이선스 확인에서 종료 코드 198로 중단됐다. 전체 EditMode·PlayMode 스위트와 스피커 청취는 검증 안 됨. 아래 IPA와 Safari판에는 이번 전투 변경이 포함되지 않았다.

### 전투 수정판 검증

| 항목 | 결과 |
|---|---|
| 명중·피격 | 명중점 불꽃과 선체 점멸, 차지 명중의 카메라 충격, 아군 피격의 가장자리 경고·충격음·무적 구현. Windows 장면에서 비치명 명중, 목숨·화력 감소, 카메라 변위, 연속 피격 방지 검사 통과 |
| 차지샷 | 두 비행사의 단발·약차지·완충 발사 수, 피해량, 관통 속성 검사 통과 |
| 보급품 | 운반기 격추, 표식별 드롭, 접근 회수, 화력 증가, 폭탄 보충, 초과 점수와 재시작 검사 통과 |
| 보스전 | 두 비행사 모두 Windows 확인용 플레이어에서 3스테이지 클리어. 아래는 같은 자동 조작 정책과 1/60초 간격에서 잰 시뮬레이션 시간 |
| 플레이어 실행 | 배포용 Windows 게임에서 키 입력으로 출격·폭탄·일시정지·재개 확인. 일시정지 1.1초 동안 관측 영역 변화 0픽셀, 재개 후 73,440픽셀 변화 |

| 비행사 | 한강 전후(초) | 부산 전후(초) | 주조소 전후(초) |
|---|---:|---:|---:|
| 윤해린 | 3.77 → 12.13 | 11.32 → 22.55 | 10.68 → 22.78 |
| 서미나 | 4.13 → 9.15 | 5.15 → 15.20 | 5.98 → 18.33 |

**검증 방법.** 전투 기능과 테스트를 묶어서 수정한 뒤 Unity 6000.3.27f1의 C# 컴파일러로 게임 어셈블리를 만들었다. 첫 Windows 실행에서 기존 씬의 직렬화 형식과 새 인스펙터 슬롯이 충돌했다. 기존 패키지를 쓸 때만 추가 슬롯을 메모리 기본값으로 읽도록 고치고 다시 실행했다. 새 빌드는 같은 프로젝트의 기존 Windows 플레이어·씬·아트를 사용한다. 일반 Unity 프로젝트에서 다시 빌드할 때는 새 인스펙터 슬롯을 직렬화한다. 자동 캠페인은 Windows 테스트 플레이어의 실제 씬과 전투 입력 경로를 사용했다. 보급·피격 단독 검사는 적과 탄을 지정 위치에 생성했다. 캠페인 종료 시 해린은 잔기 3, 미나는 잔기 2였다. [전투 캡처](qa/previews/Arcade-Combat-Windows.jpg) · [측정값 및 ZIP 해시](qa/Arcade-Combat-Windows.json)

### 기존 배포판과 에디터 실행

- [ ] 아이폰에 설치하려면 PC에서 [Brasswind IPA 파일](https://github.com/yjmjeminq/brasswind-shooter/releases/download/ios-1.0-b1/Brasswind-iPhone-unsigned.ipa)을 받는다. iLoader에서 본인 Apple 계정으로 로그인하고 USB로 연결한 아이폰을 선택한다. **IPA 가져오기**로 `Brasswind-iPhone-unsigned.ipa`를 고르면 iLoader가 서명하고 설치한다. [iLoader 공식 안내](https://github.com/nab138/iloader#how-to-use)

[부산 보스 크기 전후 비교](qa/previews/BossScale-Busan-compare.jpg) · [한강 파수기관](qa/previews/BossScale-HanRiver.png) · [부산 청동 이무기](qa/previews/BossScale-Busan.png) · [일식 천문기](qa/previews/BossScale-Foundry.png)

1280×720에서 보스가 차지하는 가로 폭은 한강 30.0%, 부산 34.5%, 주조소 35.6%다. 부산 사진은 일반 Windows 실행 파일에서 미나로 세 번째 패턴을 상대한 장면이다. 한강·주조소 사진과 부산 전후 비교는 Windows 테스트 플레이어에서 해린으로 두 번째 패턴을 촬영했다.

- [ ] 설치한 **Brasswind**를 연다. iOS 15.0 이상, 가로 화면용이다. 비행사를 탭해 출격하면 자동 사격한다. 왼쪽 드래그로 이동하고 오른쪽에서 차지를 길게 눌렀다 떼거나 폭탄을 탭한다. iLoader를 통한 실기기 설치·조작감·스피커 출력은 검증 안 됨.
- [ ] GitHub에서 받으려면 [Windows x64 ZIP](https://github.com/yjmjeminq/brasswind-shooter/releases/download/windows-113bbbe/Brasswind-Windows-x64-113bbbe.zip)의 압축을 풀고 `Brasswind.exe`를 연다. 개발 PC에서는 [로컬 실행 파일](Builds/Windows/Brasswind.exe)을 바로 열 수 있다. `1` / `2` 또는 좌우 방향키로 파일럿을 고른 뒤 `Enter`로 출격한다.
- [ ] 방향키 / WASD로 이동, `Z`를 누르면 기본탄과 부채꼴 보조탄 발사, `X`를 끝까지 충전한 뒤 떼면 차지 공격, `C`로 폭탄. `Esc`는 일시정지 또는 재개, 결과 화면에서는 `R` / `Enter`로 재시작한다. 일시정지·결과 화면에서 `Tab`을 누르면 파일럿을 다시 고를 수 있다.
- [ ] Unity에서 편집하려면 이 폴더를 Unity 6000.3.27f1로 열고 **Tools > Shooter > Build Prototype Scene**을 클릭한 뒤 Play를 누른다. 씬은 `Assets/Scenes/Brasswind.unity`다.
- [ ] 특정 스테이지를 시험하려면 Play 전에 Hierarchy의 **Shooter Session**에서 **Editor Start Stage**를 1~3으로 지정한다. Windows 실행 파일의 새 게임은 항상 1스테이지에서 시작한다.
- [ ] 한글 글꼴이 있는 PC에서는 비행사 선택·출격, 구역명, 보스명, 잔기·폭탄·차지 등 전투 안내가 한국어로 표시된다. 한글 글꼴이 없으면 영문으로 표시한다. 일시정지와 결과 화면은 영문이다. 스테이지 음악 슬롯은 비어 있으며 효과음은 연결되어 있다. 물리 키보드 조작감과 스피커 청취는 검증 안 됨.
- [ ] 보스의 주황·적색·보라 고리가 조여들 때 다음 탄의 발사 위치를 확인한다. 2단계에는 상하 두 곳에 고리가 뜬다.

## 단계별 완료 현황

| 단계 | 구현 | Unity 검증 | 커밋 또는 검증 기록 |
|---|---|---|---|
| 00 | 설치된 2D 템플릿 설정과 별도 Git 초기화 | batchmode 컴파일 통과 | `547c46f` |
| 01 | 화면 제한 이동과 기본 샷 | 컴파일, EditMode 2개 통과 | `576b89b` |
| 02 | 부채꼴 보조탄, 차지, 폭탄 | 컴파일, EditMode 3개 통과 | `2e49913` |
| 03 | 3개 패럴랙스 레이어 | 컴파일, EditMode 4개 통과 | `4437e70` |
| 04 | 적 이동 3종과 조준탄 | 컴파일, EditMode 7개 통과 | `47079a9` |
| 05 | 탄·적·이펙트 풀링 | 컴파일, EditMode 8개 통과 | `122a2ce` |
| 06 | 충돌·피격·무적시간·목숨 | 컴파일, EditMode 10개 통과 | `0d0b994` |
| 07 | 시간·장소 기반 웨이브 에셋 | 컴파일, EditMode 11개 통과 | `cf1bfe1` |
| 08 | 3단계 보스 탄막과 데이터 | 컴파일, EditMode 12개 통과 | `868c9fe` |
| 09 | 3스테이지 진행과 난이도 상승 | 컴파일, EditMode 13개 통과 | `7f26e99` |
| 10 | 파일럿 2종과 피격 이미지 교체 | 컴파일, EditMode 14개 통과 | `c155c52` |
| 11 | HUD·결과 화면·씬 생성 메뉴 | 컴파일, EditMode 16개 통과 | `555dec6` |
| 전투 화면 개편 | 새 전장 세 곳, 기계 적·보스, 발사 예고와 한국어 계기판 | 컴파일·씬 생성, EditMode 39개, PlayMode 11개, Windows 플레이어 11개 통과 | [실제 화면 및 검증 기록](#12월-3일-전투-화면-개편) |
| 보스 크기 조정 | 세 보스의 크기·진입 위치·피격 범위·발사구 조정 | 컴파일·씬 생성, EditMode 43개, PlayMode 12개, Windows 플레이어 12개 통과 | [크기 실측과 검증](#12월-3일-보스-크기-조정) |
| GitHub 공개 | 소스와 Windows ZIP을 공개하고 로그인 없이 받을 수 있게 함 | batchmode 컴파일·EditMode 43개 재통과, 게임 커밋 `113bbbe` 원격 대조, ZIP 안의 141개 파일 확인. 공개 전환 후 비로그인 Git 접근과 Windows ZIP 전체 다운로드·SHA-256 일치 확인 | [공개 저장소](https://github.com/yjmjeminq/brasswind-shooter) · [Windows 릴리스](https://github.com/yjmjeminq/brasswind-shooter/releases/tag/windows-113bbbe) |
| iPhone | 가로 화면, 안전 영역, 멀티터치, 개인 서명용 IPA 공개 | Unity 컴파일, EditMode 47개·PlayMode 13개 통과. Xcode 기기용 ARM64 빌드 성공. 공개 파일을 로그인 없이 다시 받아 SHA-256 대조 | [iPhone 릴리스](https://github.com/yjmjeminq/brasswind-shooter/releases/tag/ios-1.0-b1) · [iPhone 빌드 기록](#12월-4일-iphone-빌드) |
| 웹 브라우저 | GitHub Pages에서 설치 없이 터치·키보드 플레이 | Unity 웹 빌드와 모바일 Chromium 공개 주소 테스트 통과 | [지금 플레이](https://yjmjeminq.github.io/brasswind-shooter/) · [검증 기록](#12월-4일-safari-웹-버전) |

## 12월 4일 Safari 웹 버전

- **한 일** — 기존 Unity 씬과 두 비행사·세 전장을 WebAssembly로 빌드했다. 터치 기기는 왼쪽 드래그·자동 사격·차지·폭탄을 쓰고 PC 브라우저는 키보드를 사용한다. 세로로 돌리면 전투를 일시정지한다. 브라우저용 도현체와 배포용 라이선스를 묶었다. [글꼴 출처](Assets/ThirdParty/DoHyeon/LICENSE_SOURCE.txt)
- **검증 결과** — Unity batchmode 컴파일, EditMode 47개와 PlayMode 13개를 통과했다. 로컬 HTTP로 실제 웹 빌드를 열고 Chromium 터치 에뮬레이션에서 비행사 변경·출격·충전·폭탄·일시정지·재개·회전 일시정지를 확인했다.
- **화면 수정** — 가로·세로 캡처를 보고 세로 안내에서 비행사의 얼굴이 보이도록 배경 위치를 옮겼다. 글꼴에 없던 구분점은 슬래시로 바꿨다.
- **직접 빌드할 때** — Unity 6000.3.27f1의 Web Build Support를 설치한 환경에서 **Tools > Shooter > Build Browser Game**을 실행하면 `Builds/Web`에 정적 호스팅용 결과가 생긴다.
- **실기기** — 실제 아이폰의 성능·스피커 출력은 검증 안 됨.

## 12월 4일 iPhone 빌드

- **한 일** — iPhone에서는 자동 사격한다. 왼쪽을 누른 자리에서 드래그해 이동하고 오른쪽 차지를 길게 눌렀다 떼거나 폭탄을 탭한다. 오른쪽 위 일시정지 버튼으로 전투를 멈춘다. 비행사 선택·출격·재시작·재개도 터치할 수 있다. 가로 양방향을 지원하며 카메라와 터치 조작은 같은 안전 영역을 사용한다.
- **Unity 검증** — Unity 6000.3.27f1에서 컴파일했다. 좌표 변환, 손가락별 이동·차지·폭탄, 취소와 메뉴 탭을 포함한 EditMode 47개를 통과했다. 두 비행사의 터치 입력을 게임 세션에 넣어 무기와 일시정지를 확인하는 검사를 포함해 PlayMode 13개를 통과했다. 별도 사본에서 ARM64 기기용 Xcode 프로젝트, 게임 씬, 한강 출격 원화에서 만든 앱 아이콘과 가로 방향 설정을 확인했다. 공개 시점에 batchmode 컴파일과 EditMode 47개를 다시 통과했다. [IPA 검사와 테스트 기록](qa/iPhone-1.0-b1.json)
- **IPA 검증** — 게임 커밋 `44a6f40`을 macOS의 Xcode로 빌드했다. 공개 파일은 37,110,388바이트다. 로그인 없이 다시 내려받아 SHA-256이 로컬 IPA와 일치하는지 확인했다. ZIP 항목 전체의 CRC, 앱과 UnityFramework의 ARM64 기기용 Mach-O, iPhone 전용·양방향 가로·최소 iOS 15.0 설정, 첫 게임 씬과 IL2CPP 메타데이터, 아이콘을 검사했다. SHA-256은 `282f315cb4d57c16b903e973d63e7d7206d01217447a24a1c0a7ebee44a982a9`이다. [Mac 빌드 기록](https://github.com/yjmjeminq/brasswind-shooter/actions/runs/47291722529) · [GitHub 릴리스](https://github.com/yjmjeminq/brasswind-shooter/releases/tag/ios-1.0-b1)
- **터치 화면 검수** — Windows 테스트 플레이어에 가로 1400×650과 모의 안전 영역을 적용했다. 터치 좌표로 두 번째 비행사를 골라 출격하고 이동·충전 뒤 일시정지와 재개까지 확인했다. [전투 화면](qa/previews/iPhone-Hud-DesktopPreview.jpg)
- **실패·보류** — 개인 서명용으로 빌드했다. 실제 설치에는 기기에 유효한 Apple 서명과 프로비저닝 프로파일이 필요하다. iPhone 실기기 설치와 터치 감각, 스피커 출력은 검증 안 됨.
- **직접 빌드할 때** — Unity에서 **Tools > Shooter > Export iPhone Xcode Project**를 실행한다. 출력은 `Builds/iOS/Xcode`이며 번들 ID는 `com.yjmjeminq.brasswindshooter`다.

## 12월 3일 보스 크기 조정

| 스테이지와 보스 | 변경 전 가로 폭 | 변경 후 가로 폭 | 화면 점유율 |
|---|---:|---:|---:|
| 한강 철도 · 분기선 파수기관 | 207px | 384px | 30.0% |
| 부산 항만 · 청동 이무기 | 210px | 441px | 34.5% |
| 일식 주조소 · 일식 천문기 | 203px | 456px | 35.6% |

- **한 일** — 세 보스가 오른쪽 화면 밖에서 들어와 꼬리까지 보이는 위치에 머문다. 기관차의 전조등, 이무기의 입, 천문기의 포신에 사격 위치를 맞췄다. 이중 사격의 두 경고 고리는 실제 탄의 출발점과 같은 좌표를 쓴다. 탄과 파일럿의 충돌은 차체·마디·포신을 따라 배치한 캡슐로 계산한다.
- **크기와 구도 검증** — 이전 커밋 `0483232`와 이번 버전을 각각 Windows 테스트 플레이어로 실행했다. 1280×720, 해린, 같은 카메라와 입력으로 웨이브를 건너뛰고 보스 체력을 약 60%로 맞춘 뒤 60Hz로 293틱을 진행했다. 같은 순간에 선체만 숨긴 프레임을 한 장 더 찍어 RGB 채널 차이가 8을 넘는 픽셀의 좌우 끝을 쟀다. 진입 후 세 선체의 오른쪽 여백은 각각 34·35·46px였다. [부산 전후 비교](qa/previews/BossScale-Busan-compare.jpg) · [세 구역 측정값과 원본 해시](Logs/BossScale/measurements.json)
- **게임 검증** — Unity 6000.3.27f1 batchmode 컴파일, 씬 생성과 Windows 빌드에 성공했다. EditMode 43개, PlayMode 12개, Windows 플레이어 테스트 12개를 통과했다. 두 파일럿은 별도의 전 구역 자동 플레이에서 일반 이동·무기로 엔딩에 도달했다. Windows 테스트의 남은 목숨은 해린 1개, 미나 2개였다. 새 씬을 만든 사본에서 세 보스의 여섯 자세·크기·충돌 캡슐·발사구·스테이지 연결과 기관차 증기구 위치를 확인했다. [컴파일](Logs/BossScale/Compile.log) · [Windows 빌드](Logs/BossScale/Build.log) · [EditMode](Logs/BossScale/EditMode.xml) · [PlayMode](Logs/BossScale/PlayMode.xml) · [Windows 테스트](Logs/BossScale/WindowsTests.xml) · [새 씬 비교](Logs/BossScale/FreshWithArt/boss-data.json)
- **Windows 일반판** — 별도의 게임 창에서 숫자키와 Enter로 출격해 사격·회피·폭탄 키를 보냈다. 미나가 한강과 부산 보스를 처치하고 주조소에 진입한 출격에서 부산 보스의 세 번째 패턴을 캡처했다. 공개한 사진과 원본 캡처, 실행 폴더의 파일 141개를 해시로 대조했다. [부산 일반판 원본](qa/previews/BossScale-Busan.png) · [출격 기록](Logs/ReleaseInput/BossSize-Seo-140831/run.json) · [빌드와 사진 대조](Logs/BossScale/delivery.json)
- **실패·보류** — 처음 만든 검수용 사본에는 선택 사항인 연기 텍스처가 빠져 증기구 좌표 검사를 통과하지 못했다. 프로젝트에 있는 텍스처를 포함한 새 사본에서 다시 생성해 통과했다. 일반판 자동 키 입력 네 번은 1구역에서 한 번, 2구역에서 두 번, 3구역에서 한 번 게임오버였다. 두 파일럿의 엔딩은 위 Windows 테스트에서 확인했다. 사람이 직접 키보드를 쥐고 느끼는 회피 난이도는 검증 안 됨.
- **아침에 직접 확인할 일** — 부산 보스를 바로 보려면 Unity의 **Shooter Session → Editor Start Stage**를 2로 두고 출격한다. 크기는 `Assets/ScriptableObjects/Boss_01~03.asset`의 **Visual Scale**로 조절할 수 있다.

## 12월 3일 전투 화면 개편

[당시 한강 교전](qa/previews/Combat-HanRiver.png) · [당시 부산 보스전](qa/previews/Combat-Busan.png) · [당시 주조소 보스전](qa/previews/Combat-Foundry.png) · [당시 세 구역 영상 12초](qa/previews/Combat-patrol.mp4)

- **한 일** — 한강 철교와 강 건너 송신탑, 부산항의 컨테이너선과 하역 크레인, 일식이 비치는 주조동을 각각 한 장의 연속된 원경으로 구성했다. 중경의 안개와 하단의 철교 난간·계선주·배관은 다른 속도로 지나간다. 에디터에서 스테이지별 **Horizon Start**로 첫 화면의 구도를 조정한다.
- **적과 전투 정보** — 기계 제비·나방·압력 포대와 기관차·이무기·천문기를 투명 원화에서 분리했다. 보스는 각각 여섯 자세, 나방은 아홉 자세를 사용한다. 적탄은 어두운 테두리의 원형, 아군탄은 진행 방향이 보이는 가는 화살촉이다. 보스는 발사하기 0.30초 전부터 발사 위치를 표시한다. 상단에 구역·목숨·폭탄·차지·점수를 모으고 진입 안내는 왼쪽 아래에 뒀다. [원화와 교체 위치](Assets/Editor/CombatMasters/SOURCE.md)
- **Unity 검증** — Unity 6000.3.27f1 batchmode 컴파일과 씬 생성, EditMode 39개, PlayMode 11개, Windows 플레이어 테스트 11개가 모두 통과했다. 씬·프리팹·스테이지 데이터·게임용 그림이 없는 별도 프로젝트 사본에서 메뉴와 같은 메서드를 호출해 세 전장을 생성했다. 생성된 전투 그림 41장의 해시가 출고본과 일치했다. Windows 테스트의 전 구역 자동 플레이에서 해린은 목숨 2개·19,595점, 미나는 목숨 3개·19,725점으로 클리어했다. [컴파일](Logs/CombatRefresh/Compile.log) · [새 씬 검증](Logs/CombatRefresh/FinalMenu/Fresh.log) · [EditMode](Logs/CombatRefresh/EditMode.xml) · [PlayMode](Logs/CombatRefresh/PlayMode.xml) · [Windows 테스트](Logs/CombatRefresh/WindowsTests.xml)
- **실제 화면 검증** — 일반 Windows 실행 파일의 1280×720 창에서 숫자키로 파일럿을 선택하고 Enter로 출격한 뒤 사격·회피·차지 입력으로 진행했다. 일반판에서 해린의 1구역 웨이브와 미나의 2구역 보스를 촬영했다. 3구역 보스 장면은 Windows 테스트 플레이어가 해린으로 전 구역을 진행하는 동안 실제 프레임을 저장했다. 이 사본의 런타임 코드·씬·프리팹·스테이지 데이터·게임용 스프라이트가 일반판 프로젝트와 바이트 단위로 일치하는지 확인했다. 영상은 각 구역에서 4초씩 담은 무음 12초이며, 인코딩 후 180프레임을 디코딩했다. 정지 화면은 원래 창에서 저장한 RGB 픽셀 그대로다. 별도 1024×768 창에서 출격·사격·일시정지·복귀를 포함한 11개 화면과 위아래의 검은 여백도 확인했다. [주조소 촬영 테스트](Logs/CombatRefresh/ReferenceFlight/StandaloneWindows64.xml) · [4:3 창 검증](Logs/CombatRefresh/native/1024x768/verification.json) · [출고본과 캡처 대조](Logs/CombatRefresh/delivery.json) · [두 파일럿의 조작 기록](Logs/CombatRefresh/native)
- **수정한 문제와 보류** — 기계 그림을 같은 폭으로 나누면 기관차와 이무기의 꼬리 일부가 다음 칸에 들어갔다. 실제 투명 여백에 맞춰 경계를 조정하고 여섯 개체를 검사했다. 천문기의 고리가 여섯 장에서 세 자세로 반복되는 문제도 수정해 최종 프레임별 픽셀 차이를 확인했다. 일반판 화면만 읽는 자동 조작은 철교 배경을 비행사로 오인하는 경우가 있었다. 판별 기준을 바로잡은 뒤에도 2구역에서 게임오버가 발생해 3구역의 기록에는 테스트 플레이어를 사용했다. 원화 캐시 사용은 이 네 장에 대해 승인받았다. 사람이 직접 한 키보드 조작감 평가와 스피커 청취는 검증 안 됨. [원화 분리 검사](Logs/CombatRefresh/masters.json) · [프레임 검사](Logs/CombatRefresh/PaintFinal/sprites.json)
- **아침에 직접 확인할 일** — 위 Windows 게임을 열고 한강 철교에서 적탄 고리가 밝은 하늘과 짙은 산 아래에서 모두 잘 보이는지 확인한다. 다른 구역부터 확인하려면 Unity에서 **Editor Start Stage**를 바꾼 뒤 Play를 누른다. 해당 구역의 웨이브가 끝나면 보스가 등장한다.

## 12월 3일 출격 선택 화면의 카메라와 구도

- **한 일** — 해린은 열차 옆 철길 높이에서 올려다보는 새벽 장면으로, 미나는 케이블을 잡은 인물 너머로 항만을 내려다보는 저녁 장면으로 그렸다. 각 1672×941 원화에는 선택한 비행사가 전경에, 동료는 중경에 있다. 이름과 장비는 해린의 왼쪽 여백과 미나의 오른쪽 여백에 표시한다. [한강 철교](qa/previews/Departure-Yun.png) · [부산항](qa/previews/Departure-Seo.png) · [장면 원화 기록](Assets/DepartureArt/SOURCE.md)
- **Unity 검증** — Unity 6000.3.27f1 batchmode 컴파일, EditMode 38개, PlayMode 11개 및 Windows 플레이어 테스트 11개가 통과했다. 두 선택 상태에서 실제 화면 픽셀을 원화와 대조했다. 원화 슬롯을 비운 뒤 양쪽 구도에서 초상화·동료 비행 스프라이트도 Unity의 SpriteRenderer와 대조했다. 새 프로젝트 사본에서 메뉴로 씬을 생성해 연결을 확인하고, 사용자가 바꾼 그림과 비워 둔 슬롯이 메뉴 재실행 후에도 보존되는 것을 확인했다. [컴파일](Logs/DepartureSequence/Compile.log) · [EditMode](Logs/DepartureSequence/EditMode.xml) · [PlayMode](Logs/DepartureSequence/PlayMode.xml) · [Windows 테스트](Logs/DepartureSequence/WindowsTests.xml) · [씬 생성](Logs/DepartureSequence/Fresh.log)
- **Windows 화면 검수** — 일반 실행 파일을 1280×720과 1024×768에서 각각 열었다. 창마다 방향키·숫자키 선택, 마우스 선택과 출격, 일시정지·선택 복귀, Enter 출격 등 10개 지점의 화면을 저장했다. 4:3 창은 16:9 그림 위아래의 검은 여백을 확인했다. 위 두 예시 이미지는 1280×720 Windows 창에서 저장한 원본이다. [1280×720 기록](Logs/DepartureSequence/native/1280x720/verification.json) · [1024×768 기록](Logs/DepartureSequence/native/1024x768/verification.json) · [출고 파일·화면 대조](Logs/DepartureSequence/delivery.json)
- **판단과 보류** — 승인받은 두 장면에만 이미지 생성 캐시를 사용하고 원화를 프로젝트 안에 보관했다. 물리 키보드 조작감과 다른 모니터에서의 색감은 검증 안 됨.
- **아침에 직접 확인할 일** — Windows 게임을 열고 1번 해린과 2번 미나를 번갈아 고른다. 아래 이름을 클릭해서 선택하고 오른쪽 아래 출격을 클릭해도 된다. 장면을 교체할 때는 해당 Pilot 에셋의 **Departure Art**와 **Info On Right**를 사용한다.

## 12월 3일 반실사 비행사 원화

- **한 일** — 해린의 긴 땋은 머리와 옥색 댕기가 비행 방향 뒤로 흐른다. 겹깃의 짙은 남색 비행복과 비취 장갑을 맞췄다. 미나는 짧은 적갈색 머리 위에 황동 고글을 얹고, 주홍색 구조 재킷과 두 손의 공명기로 실루엣을 구분했다. 초상화 6장과 전신 18장은 같은 인물과 복장을 유지한다. 피격될수록 천과 금속 장비에 그을음과 긁힌 자국이 쌓인다. [원화와 제작 기록](Assets/Editor/PilotMasters/SOURCE.md) · [이전·현재 나란히 보기](qa/previews/Painted-comparison.png)
- **게임 적용** — 머리끈·옷자락·뒷다리는 바람에 흔들리고 허리 버클은 피격 중심에 고정된다. 해린의 기본탄은 앞 장갑에서, 미나의 기본탄 두 줄은 높이와 전후 위치가 서로 다른 양쪽 장갑에서 출발한다. 전신 18장에서 계산한 발사 좌표와 실제 발광 픽셀 사이의 최대 거리는 0.427픽셀이다. [자세·발사구 측정](Logs/PaintedCrew/pose-geometry.json)
- **Unity 검증** — Unity 6000.3.27f1 batchmode 컴파일, EditMode 38개, PlayMode 11개, Windows 플레이어 테스트 11개를 통과했다. 완성 씬·프리팹·게임용 그림을 비운 사본에서 메뉴로 생성한 24개 PNG는 출고본과 바이트 단위로 일치했다. 두 캐릭터 에셋의 24개 스프라이트 연결과 임포트 설정을 확인했다. 47×49 전투 HUD에서 장비 손상 단계가 바뀔 때 채널 밝기 차이가 6을 넘는 픽셀은 해린 16·15개, 미나 13·15개였다. [HUD 실측](Logs/PaintedCrew/hud-portraits.json) [컴파일](Logs/PaintedCrew/Compile.log) · [EditMode](Logs/PaintedCrew/EditMode.xml) · [PlayMode](Logs/PaintedCrew/PlayMode.xml) · [Windows 테스트](Logs/PaintedCrew/WindowsTests.xml) · [신규 씬](Logs/PaintedCrew/FreshScene.log) · [Unity 에셋 연결](Logs/PaintedCrew/asset-references.json)
- **Windows 출격** — 일반 실행 파일에서 키보드 입력으로 두 비행사가 각각 1~3스테이지 보스를 돌파하고 클리어 화면에서 재시작했다. 자동 출격 3회 중 클리어 2회, 게임오버 1회였다. 선택과 보스전 이미지는 1280×720 게임 창에서 캡처했다. 영상은 같은 씬의 촬영용 빌드에서 차지와 폭탄을 30fps, 48kHz 스테레오로 기록한 8.4초 분량이다. [출격 기록과 보스전 캡처](Logs/PaintedCrew/delivery.json) · [영상 검증](Logs/PaintedCrew/final-film/verified.json)
- **판단과 보류** — 이번 원화 3장에 대해 허용받은 ImageGen 캐시를 사용하고 원본을 프로젝트 안에 보관했다. 선택·HUD·전투에서 얼굴과 실루엣을 확인했다. 물리 키보드 조작감과 스피커 청취는 검증 안 됨. 스테이지 음악 슬롯은 비어 있다.
- **아침에 직접 확인할 일** — 실행 파일의 1번이 해린, 2번이 미나다. 선택 화면에서 얼굴을 비교하고, 출격 후 Z를 누르면 전신 자세와 장갑 발사구를 확인할 수 있다.

## 이전 웹툰풍 캐릭터 빌드

[당시 캐릭터 원화](qa/previews/Studio-pilots.png) · [당시 Windows 선택 화면](qa/previews/Studio-pilot-selection.png)

- **한 일** — 해린(29)은 높은 포니테일, 청록색 머리핀과 진주빛 겹깃 재킷을 입은 시험비행사로 그렸다. 미나(32)는 짧은 허쉬컷, 일체형 바이저와 살구색 후드 바람막이를 착용한 항만 구조기사로 그렸다. 얼굴 비율, 눈매, 미소와 자세에 맞춰 초상화 6장과 전신 비행 스프라이트 18장을 새로 렌더링했다.
- **화면 검수** — 첫 렌더를 보고 두 사람의 볼 음영을 옅게 하고 눈의 세로 폭과 앞머리 낱가닥을 조정했다. 에디터는 가는 선을 최종 픽셀의 3배 해상도로 그린 뒤 축소한다. 실제 Windows 파일럿 선택과 보스전 창을 1280×720으로 캡처했다. [캐릭터 선택](qa/previews/Studio-pilot-selection.png) · [서울 보스전](qa/previews/Studio-Yun-railway.png) · [부산 보스전](qa/previews/Studio-Seo-harbor.png)
- **검증 결과** — Unity batchmode 컴파일, EditMode 36개, PlayMode 11개, Windows 플레이어 테스트 11개를 통과했다. 새 프로젝트 사본에서 씬을 다시 생성해 캐릭터 24장의 픽셀 파일을 출고본과 해시로 대조했다. 인스펙터의 캐릭터 에셋이 가리키는 24개 그림의 GUID와 임포트 설정을 대조했다. 18개 전신 자세의 중앙 피격 표식과 발사구를 점검했다. [인스펙터 연결](Logs/StudioRefresh/asset-references.json) · [원화별 변경 기록](Logs/StudioRefresh/redraw.json) · [컴파일](Logs/StudioRefresh/Compile.log) · [EditMode](Logs/StudioRefresh/EditMode.xml) · [PlayMode](Logs/StudioRefresh/PlayMode.xml) · [Windows 테스트](Logs/StudioRefresh/WindowsTests.xml) · [신규 씬](Logs/StudioRefresh/FreshScene.log) · [발사구 검사](Logs/StudioRefresh/pose-geometry.json)
- **Windows 출격** — 일반 Windows 실행 파일로 4회 출격해 클리어 2회와 게임오버 2회를 기록했다. 두 캐릭터 모두 3스테이지를 클리어하고 재시작했다. 두 캐릭터의 차지와 폭탄은 같은 씬의 촬영용 빌드에서 48 kHz 스테레오로 녹화했다. [일반 게임 출격과 캡처](Logs/StudioRefresh/delivery.json) · [영상 검증](Logs/StudioRefresh/final-film/verified.json)
- **아침에 직접 확인할 일** — 실행 파일을 연 뒤 1번 해린과 2번 미나를 고르면 새 초상화와 전신을 볼 수 있다. 물리 키보드 조작감과 스피커 재생은 검증 안 됨. 스테이지 음악 슬롯은 비어 있다.

## 12월 3일 첫 번째 한국 비행 캐릭터 빌드

[이전 원화](qa/previews/Modern-pilot-equipment.png) · [이전 선택 화면](qa/previews/Modern-pilot-selection.png)

| 항목 | 한 일 | 검증 결과 |
|---|---|---|
| 두 비행사 | 해린은 저고리의 겹깃을 응용한 비취색 제복, 한강 표찰, 옥 노리개와 손목 광창을 갖췄다. 미나는 주황 구조 재킷, 구조 표찰, 무전기와 두 손의 공명기를 갖췄다. | 선택 화면의 한국어 이름·나이·소개, 전투 HUD 초상화, 손상 단계별 전신을 확인했다. |
| 비행과 피격 | 머리카락·옷자락·다리를 세 자세로 그렸다. 기본 → 상승 자세 → 기본 → 하강 자세를 초당 7프레임으로 재생한다. 피격 순간엔 손상 단계의 첫 자세부터 재생한다. | 18개 전신 모두 중앙 피격 표식이 고정되어 있고, 그림의 발사구와 실제 발사 위치의 오차는 원본 기준 3픽셀 미만이다. |
| 세 지역 | 도심 철도에는 전망 송신탑·아파트·전동차, 항만에는 2주탑 사장교, 주조소에는 냉각 설비·변전소를 그렸다. | 일반 Windows 게임을 두 사람으로 각각 실행했다. 두 캐릭터 모두 키 입력으로 1~3스테이지 보스를 돌파하고 클리어 화면에서 재시작했다. |
| 씬 생성과 빌드 | 인스펙터에서 초상화·기본 자세·애니메이션을 교체할 수 있다. 빈 프로젝트 사본에서 메뉴의 생성 함수를 실행했다. | 새 씬에서 양쪽 캐릭터의 장비 단계 6세트가 연결됐고, 다시 만든 그림 28장의 SHA-256이 출고본과 모두 일치했다. |

- **자동 검증** — Unity 6000.3.27f1 batchmode 컴파일, EditMode 36개, PlayMode 11개, Windows 플레이어 테스트 11개가 통과했다. 촬영한 일반 Windows 실행본의 구성 파일 전체를 빌드 직후 SHA-256과 대조했다. [컴파일](Logs/ModernFlight/Compile.log) · [EditMode](Logs/ModernFlight/EditMode.xml) · [PlayMode](Logs/ModernFlight/PlayMode.xml) · [Windows 테스트](Logs/ModernFlight/WindowsTests.xml) · [새 씬](Logs/ModernFlight/FreshScene.log) · [완주·캡처 기록](Logs/ModernFlight/delivery.json)
- **수정한 실패** — 첫 PlayMode 실행에서 피격 직후 이전 비행 자세의 재생 시간이 이어져 손상 상태 테스트 2개가 실패했다. 피격할 때 자세 타이머를 초기화하고 동일 테스트와 Windows 테스트를 다시 통과했다. [수정 전 XML](Logs/ModernFlight/first-pass/PlayMode.xml) · [자세·발사구 실측](Logs/ModernFlight/pose-geometry.json)
- **일반 게임 출격** — 총 3회 중 클리어 2회, 게임오버 1회였다. 게임오버 후에도 1스테이지 재시작을 확인했다. [해린 첫 출격의 게임오버와 재시작](Logs/ModernFlight/attempts/Yun-1/native/run.json)
- **촬영 방법** — 선택과 보스전 PNG는 일반 Windows 실행 파일의 1280×720 창 원본이다. 영상은 같은 씬의 촬영용 사본에서 두 비행사의 차지와 폭탄을 실제 Unity 화면과 48 kHz 스테레오로 녹화했다. 인코딩 뒤 252프레임과 두 채널을 다시 확인했다. [영상 검증 기록](Logs/ModernFlight/final-film/verified.json)
- **아침에 확인할 일** — 게임을 열어 두 비행사의 비행 자세와 탄막 속 피격 표식이 편하게 보이는지 비교한다. 캐릭터를 교체할 때 쓸 크기와 슬롯은 아래 교체용 에셋 표에 있다.

## 이전 빌드의 12월 2일 야간 검수 결과

- 12월 02일 07:00 한국 시각까지 다섯 창 크기에서 141회차를 통과했다. Windows 테스트 1,263건, 게임 화면 캡처 2,670회, 고정 UI 영역 대조 4,445건이다. 중단했던 27회차도 수정 후 다시 통과했다. [야간 결과와 실패 기록](Logs/Overnight/20261201-165427/REVIEW.md) · [원기록 대조](Logs/Overnight/20261201-165427/audit-final.json)
- 일반 Windows 빌드 `6c86b425` 한 프로세스에서 두 파일럿을 번갈아 320회 출격했다. 최종 보스 클리어 296회, 게임오버 24회이며 모든 결과 화면에서 재시작했다. [연속 출격과 메모리](Logs/CampaignSoak/20261201-225300-6c86b425/REVIEW.md) · [화면과 프로세스 검증](Logs/CampaignSoak/20261201-225300-6c86b425/verified.json)
- 새 일반 Windows 프로세스에서 출격 36회, 클리어 35회, 게임오버 1회를 확인했다. 모두 1스테이지로 재시작했다. 선택·전투·결과 화면 360장의 고정 영역 468곳을 대조했다. 출격 검수를 마쳤다. [출격별 화면](Logs/NightRelease/20261202-0052/REVIEW.md) · [검증 시각과 빌드](Logs/NightRelease/20261202-0052/verified.json) · [상태](Logs/NightRelease/20261202-0052/status.json)
- 출고 파일과 일치하는 소스는 `13f6e567`이다. 마지막 검수 커밋 `b21b6a19`의 새 사본에서 Unity batchmode 컴파일과 EditMode 35개를 아침에 다시 통과했다. [원본 파일 대조](Logs/Overnight/20261201-165427/morning-sources.json) · [컴파일](Logs/Morning-Compile.log) · [EditMode](Logs/Morning-EditMode.xml)
- 129~141회차의 테스트 플레이어 종료 여부를 확인했다. 마지막 회차에서는 테스트 11개가 통과한 뒤 남은 플레이어 1개를 종료 처리했다. 07:01에 남아 있는 야간 테스트 플레이어는 0개였다. [회차별 종료 기록](Logs/ReviewProcess-Evidence/observed-rounds.jsonl) · [마감 확인](Logs/ReviewProcess-Evidence/terminal.json)

<details>
<summary>추가 구현과 검수 기록</summary>

| 검수 항목 | 한 일 | 실제 검증 | 근거 |
|---|---|---|---|
| 초기 통합 | 효과음·폭발 에셋, 적과 결과 연출 보정 | EditMode 16개, PlayMode 2개, Windows Player 테스트 2개 통과 | `880c638` |
| 이동 재검수 | 두 파일럿의 기체 전체를 화면 안으로 제한 | 컴파일, EditMode 18개 통과 | `567b213` |
| 손상 표시 재검수 | 전투 HUD 초상화, 손상·재시작·시작 스테이지 확인 | 컴파일, EditMode 18개, PlayMode 3개, Windows Player 2개 통과 | `e89065e` |
| 추가 에셋 및 최종 확인 | 황동 기계 나비 적, 씬 신규 생성, Windows x64 실행 | 컴파일, EditMode 19개, PlayMode 3개, Windows Player 2개 통과 | 아래 최종 확인 기록 |
| 아트 재제작 | 원본 도형 29장, 보스 3종과 장소별 배경 재제작 | 신규 씬 생성, 컴파일, EditMode 19개, PlayMode 3개, Windows Player 2개, x64 빌드 통과 | 아래 아트 검수 기록 |
| 파노라마·HUD 재검수 | 천체 중복 및 키 안내 겹침 수정 | 신규 씬 생성, EditMode 22개, PlayMode 3개, Windows Player 2개, x64 빌드 통과 | 아래 배경 검수 기록 |
| 장시간 검수 준비 | 실제 Windows 창 크기 변경, 검은 여백 픽셀 검사, 반복 검수 도구 | 컴파일, EditMode 22개, PlayMode 3개, 1024×768 Windows 테스트 2개 통과 | 아래 장시간 검수 기록 |
| 보스 동작 | 비행 기관차의 추진기·연결봉, 잉어 꼬리와 지느러미, 천문 고리 회전 | 신규 씬 생성, 컴파일, EditMode 25개, PlayMode 3개, Windows Player 2개, x64 빌드 통과 | 아래 보스 동작 기록 |
| 무기 연출 | 실제 포구에서 샷·충전 표시, 파일럿별 보호막·충격파 | 신규 씬 생성, 컴파일, EditMode 27개, PlayMode 3개, Windows Player 2개, x64 빌드 통과 | 아래 무기·키 입력 기록 |
| 장소별 배경 보강 | 철도역·급수탑·열차, 항만 수리 도크·작업선, 주조소 용광로 | 960×540 실루엣 대조, 신규 씬 생성, 컴파일, EditMode 27개, PlayMode 3개, Windows Player 2개, x64 빌드 통과 | 아래 축소 화면 기록 |
| 초상화 재검수 | 얼굴·제복 구분, 손상 표지와 윤곽선 정리 | 신규 씬 생성 시 6장 재생성 확인, 컴파일, EditMode 27개, PlayMode 3개, Windows Player 2개, x64 빌드 통과 | 아래 초상화 기록 |
| 증기 입자 | 기관차 굴뚝과 손상 기체의 배기구, CC0 이미지 1장 연결 | 신규 씬 생성, 수정 후 컴파일, EditMode 28개, PlayMode 3개, Windows Player 2개, x64 빌드 통과 | 아래 증기 검수 기록 |
| 전투 표시와 효과음 | 피격 중심 리벳·충전 완료 표시·보스 패턴 경계·키보드 복귀 | EditMode 29개, PlayMode 4개, Windows 테스트 3개 통과 | 아래 전투 표시 검수 기록 |
| 보스 비행 | 체력 경계에서 한 프레임에 수직으로 튀던 현상 수정 | 수정 전 재현, 컴파일, EditMode 30개, PlayMode 4개, Windows 3개, x64 빌드 통과 | 아래 보스 비행 기록 |
| 탄 색상 | 미나의 쌍포·부채꼴·차지탄과 적 황동탄의 색 구분 | 캡처 픽셀 실측, 신규 생성, 컴파일, EditMode 30개, PlayMode 4개, Windows 3개 및 일반 게임 두 파일럿 완주 | 아래 탄 색상 기록 |
| 일시정지 연출 | 폭발 섬광과 배기 증기가 게임 시간에 맞춰 멈추고 재개 | 수정 전 두 현상 재현, EditMode 30개, PlayMode 6개, Windows 5개, 일반 실행 파일 픽셀 대조 | 아래 일시정지 기록 |
| 화면 크기별 UI 검수 | 같은 커밋에서 캡처한 초상화·HUD·버튼과 Windows 실측 화면 비교 | 5개 창 크기 13회, 455영역 대조, 결함 예시 4종 검출 | 아래 화면 대조 기록 |
| 반복 출격 | 한 게임 세션에서 두 조종사를 번갈아 12회 선택·출격·중단 | 컴파일, EditMode 30개, PlayMode 7개, Windows 6개 통과 | 아래 반복 출격 기록 |
| 교체 및 메뉴 재실행 | 이미지·음원 슬롯과 추가 빌드 씬을 보존 | 메뉴 2회, 교체 사본 Windows 실행, 원본 컴파일·EditMode 30개·씬 생성·빌드 통과 | 아래 교체 검수 기록 |
| 현대식 조종사 | 시험비행 헬멧·하네스와 항공구조 재킷·무전기, 두 기체의 현대식 도장 | 신규 씬 생성, 컴파일, EditMode 30개, PlayMode 7개, Windows 6개, x64 빌드 통과 | 아래 현대식 조종사 기록 |
| HUD 손상 표시 | 두 조종사가 실제로 피격될 때 HUD 초상화의 변화를 측정 | 컴파일, EditMode 30개, PlayMode 7개, Windows 6개 통과 | 아래 HUD 초상화 기록 |
| 야간 결과표 | 회차별 Unity XML 대조, 해상도별 보스전·선택 화면과 피격 측정값 | 첫 20회차의 69개 테스트 결과 대조, 링크 22개 확인, 컴파일·EditMode 30개 통과 | 아래 결과표 기록 |
| 스프라이트 아틀라스 교체 | 초상화의 상하 반전, 기체 바깥에 나타나는 이웃 그림 조각과 크기 보정 | 원본 Windows 7개, 아틀라스 Windows 8개씩 두 해상도 통과 | 아래 아틀라스 기록 |
| 교체 기체 경계 | 출격 첫 프레임과 손상 그림으로 바뀌는 순간에 새 피벗을 반영 | 컴파일, EditMode 32개, PlayMode 7개, Windows 7개, 교체 전용 Windows 1개 통과 | 아래 기체 경계 기록 |
| 1280×600 축소 표시 | 개별 PNG와 아틀라스의 카드 그림을 같은 스프라이트 메시로 렌더링 | 야간 27회차 실패 재현, 같은 창 크기에서 수정 후 Windows 7개 통과 | 아래 축소 표시 기록 |
| 마지막 피격 | 마지막 폭발을 재생하고 파괴된 기체의 충전·배기 증기를 해제 | 수정 전 현상 재현, EditMode 32개, PlayMode 8개, Windows 8개 통과 | 아래 게임오버 기록 |
| 폭발 프레임 | 8장의 PNG를 각각 한 스프라이트로 가져와 중심과 크기를 통일 | 실제 Windows 8프레임과 원본 윤곽 대조, 새 프로젝트에서 씬 생성 및 EditMode 33개 통과 | 아래 폭발 기록 |
| 교체용 배경 | 9개 배경의 투명 여백·피벗·아틀라스 패킹 확인 | Windows의 진입·스크롤 화면 36쌍 대조 | 아래 배경 교체 기록 |
| 연속 출격 | 한 번 실행한 Windows 게임에서 두 파일럿으로 번갈아 16회 플레이 | 최종 클리어 14회, 게임오버 2회, 결과 화면에서 재시작 16회 | [출격별 실제 창](Logs/CampaignSoak/20261201-203524-b4407b26/REVIEW.md) |
| 보스 처치와 동시 피격 | 스테이지 전환·최종 클리어에서도 피격 점멸과 무적 시간이 끝나도록 수정 | 수정 전 증상 재현, EditMode 33개·PlayMode 9개·Windows 9개 통과 | [기체 밝기 전후 비교](Logs/BossRecovery-Evidence/ship-comparison.png) |
| 외부 에셋 없는 생성 | C# 소스와 프로젝트 설정에서 실제 메뉴로 씬·프리팹·도형을 생성 | 도형 48장 일치, 빈 사운드 12칸과 기본 파티클 확인, 두 파일럿 Windows 완주 | [실행 기록](Logs/ShapeOnly-Evidence/REVIEW.md) |
| 일반 빌드의 창 크기 | 다섯 창 크기에서 두 파일럿을 각각 실제 키로 조작 | 출격 10회, 최종 클리어 9회, 게임오버 1회, 재시작 10회 | [크기별 원본 창](Logs/NativeViewport-f576fb5f/REVIEW.md) |
| 기계 나비 조준탄 | 날개가 접힐 때 허공에서 나타나던 탄을 몸통 코어에 연결 | 나비 70발과 다른 적 72발 확인, 세 날개 자세의 첫 표시 간격 0픽셀 | [수정 전후 Windows 프레임](qa/previews/Windows-butterfly-volley.png) |
| 동시 폭발음 | 적 여러 기가 함께 터질 때의 중복 재생과 겹친 무기의 최대 출력을 조정 | Windows 디지털 피크 2.7631 → 0.9200 이하, 양쪽 채널 48개 상황 측정 | [효과음별 Windows 측정](Logs/BattleMix-Evidence/REVIEW.md) |
| 교체용 스테이지 음악 | 서로 다른 음원, 빈 중간 슬롯, 연속 스테이지에서 같은 음원 사용 | 메뉴 재실행 뒤 Windows 3회에서 채널별 측정 78개 통과 | [음악 교체 실측](Logs/MusicSwap-Evidence/REVIEW.md) |
| 패럴랙스 이음새 | 9개 레이어의 반복 경계를 같은 그림의 연속 텍스처와 비교 | 두 해상도 144쌍에서 색 차이 20/255 초과 픽셀 0개, 의도적으로 만든 4픽셀 틈 검출 | [경계 실측](Logs/ParallaxSeam-Evidence/REVIEW.md) |
| 파일럿별 국악풍 폭탄음 | 윤해린 보호막에 방울, 서미나 충격파에 북 연결 | EditMode 35개, PlayMode 10개, Windows 10개, 일반 게임 두 파일럿 완주와 재시작 | [효과음과 영상 검수](Logs/JoseonSound-Evidence/REVIEW.md) |
| 일시정지와 효과음 | 전투 소리를 멈춘 위치에서 재개하고, 선택 화면에서 이전 소리를 종료 | 두 조종사 키 입력 녹화, EditMode 35개, PlayMode 11개, Windows 11개, 두 파일럿 완주 | [전환별 소리와 실제 창](Logs/PauseCue-Evidence/REVIEW.md) |
| Windows 비행 프레임 시간 | 두 조종사의 웨이브와 세 보스전에서 메인 스레드 프레임 간격 측정 | 1280×720 무음 검수 빌드 7,990프레임, p95 17.85·18.24밀리초 | [구간별 결과와 측정 조건](Logs/FramePacing-Evidence/REVIEW.md) |
| 새 프로젝트의 최초 실행 | 출고 커밋 파일 354개를 새 폴더에 복원해 첫 임포트와 씬 메뉴 확인 | EditMode 35개 통과, 검사 후 Assets·Packages·ProjectSettings의 파일과 내용 일치 | [최초 실행 대조](Logs/PauseCue-Evidence/fresh-checkout/verified.json) |
| 큰 PC 창 | 네 해상도에서 파일럿, HUD, 탄막, 결과 화면과 여백 비교 | Windows 테스트 44개, 화면 76장, UI 영역 140곳 통과. 일반 실행 창 14장 추가 확인 | [창 크기별 결과](Logs/PauseCue-Evidence/large-windows/verified.json) |
| 적탄의 가시성과 스침 | 밝은 배경·그늘에서 탄 이미지와 충돌 원의 위치 대조 | 탄 1,736개 위치의 중심 오차 최대 0.78픽셀. 경계 1픽셀 안팎의 피격·회피 384회 일치 | [실제 화면과 판정](Logs/ProjectileVisibility-Evidence/REVIEW.md) |

</details>

## 세 스테이지의 배경 반복

실제 Windows 테스트 플레이어에서 각 스테이지의 원경·중경·근경을 따로 촬영했다. 두 해상도에서 화면 중앙에 타일 경계가 보이는 순간과 반복 직전·직후 등 90장을 기준 그림과 대조한 결과, RGB가 다른 픽셀은 48,522,240개 중 0개였다. 대조용으로 타일 사이에 8픽셀 틈을 넣은 18개 조건에서는 모두 틈이 검출됐다. 스크롤 속도는 원경 0.28, 중경 1.12, 근경 3.15 월드 단위/초였다. [실제 프레임과 측정표](Logs/BackdropWrap-Evidence/REVIEW.md) · [Unity 컴파일](Logs/BackdropWrap-Compile.log) · [EditMode 35개](Logs/BackdropWrap-EditMode.xml)

## 야간 검사 종료 시 남은 플레이어

34회차에서 Windows 테스트 8개가 끝난 뒤 해당 회차의 테스트 플레이어가 계속 실행 중이었다. 에디터의 빌드 로그에 기록된 임시 실행 경로, 부모 프로세스, 생성 시각을 대조해 해당 플레이어를 종료했다. 연결된 Unity 오류 보고 프로세스도 종료됐다. 기존 테스트 XML과 화면 대조 JSON의 SHA-256은 처리 전후에 일치했다. [종료 전후와 세 가지 제외 조건](Logs/ReviewProcess-Evidence/historical.json)

이후 야간 검사기는 에디터 종료 직후 같은 조건으로 남은 자식 플레이어를 확인한다. 별도 사본에서 Windows 테스트 11개, 화면 19장과 UI 영역 35곳을 다시 검사했고, 해당 회차의 테스트 플레이어도 종료됐다. 프로젝트의 Unity batchmode 컴파일과 EditMode 35개도 통과했다. [실제 Windows 회차](Logs/ReviewProcess-Evidence/standalone/status.json) · [컴파일](Logs/ReviewProcess-Compile.log) · [EditMode](Logs/ReviewProcess-EditMode.xml)

320회 연속 출격을 마친 뒤 작업 폴더의 용량을 줄이기 위해 이전 검사 사본 28개의 Unity `Library` 캐시 약 2.91GiB를 정리했다. 사본마다 씬·패키지·프로젝트 버전·커밋 표식 해시를 다시 확인했다. 당시 136회차의 결과 XML, 화면 대조 기록, Windows 출고 파일 141개를 확인했다. [정리 범위와 파일 대조](Logs/Overnight/20261201-165427/retired-import-caches-verified.json)

## 새로 열었을 때와 실제 창에서의 에셋

- **한 일** — 출고 게임 소스 `13f6e567`을 빈 작업 폴더에서 열어 씬 메뉴를 실행했다. 일반 Windows 창에서는 네 가지 큰 해상도로 바꾸며 파일럿 선택과 일시정지를 확인했다. 같은 소스의 Windows 테스트 플레이어에서는 일반탄과 보스 탄 세 색을 세 스테이지의 밝고 어두운 배경에 배치했다.
- **검증 결과** — 첫 임포트와 메뉴 실행 뒤 EditMode 35개가 통과했다. 2240×960 광폭 창을 포함한 네 해상도에서 Windows 테스트 44개가 통과했다. 충돌 경계 1픽셀 안쪽을 지난 탄 192발은 모두 피격됐고, 1픽셀 바깥을 지난 192발은 모두 회피됐다. [첫 임포트와 메뉴](Logs/PauseCue-Evidence/fresh-checkout/FirstImportAndMenu.log) · [큰 창에서의 실제 조작](Logs/ReleaseInput/LargeWindow-13f6e567/resize.json) · [적탄 비교 화면](Logs/ProjectileVisibility-Evidence/lowest-contrast.png) · [출고 프로젝트 컴파일](Logs/ProjectileVisibility-Evidence/Root-Compile.log) · [EditMode 35개](Logs/ProjectileVisibility-Evidence/Root-EditMode.xml)
- **실패·보류** — 여백을 전부 검정과 비교한 첫 검사가 Unity 개발 빌드 표식의 577픽셀을 오류로 잡았다. 다른 해상도에서 얻은 표식 문자와 대조해 검수기를 고쳤다. 일반 실행 파일에서 조사한 여백 2,964,312픽셀이 모두 검정이었다. 모니터별 색감과 사람의 체감 난이도는 검증 안 됨. [표식 대조 실험](Logs/PauseCue-Evidence/large-windows/border-controls.json)
- **내가 아침에 직접 해야 할 일** — 바로 플레이하려면 맨 위 실행 파일을 열면 된다. 에디터로 살펴보려면 씬 메뉴를 누른 뒤 Game 뷰에서 Play한다. [새 Windows 프로세스별 출격과 재시작](Logs/NightRelease/20261202-0052/REVIEW.md)

## 일시정지할 때의 효과음

- **한 일** — `Esc`로 전투 효과음을 일시정지하고 이어 듣게 했다. `Tab`으로 파일럿 선택에 돌아가거나 다음 스테이지를 시작하면 앞선 전투의 잔향을 종료한다. 마지막 피격음과 보스 폭발음은 결과 화면에서 끝까지 재생한다.
- **검증 결과** — 수정 전 선택 화면에서 방울·북의 최대 출력은 0.5344·0.1876이었다. 수정 후 둘 다 0이며, 재개한 효과음과 멈추지 않고 재생한 원본의 시간 차이는 0샘플이었다. 일반 Windows 출고 파일에서 두 파일럿 모두 최종 보스를 클리어하고 재시작했다. 다섯 창 크기의 Windows 검사 55개와 고정 UI 영역 175개도 통과했다. [키 입력과 실제 소리](Logs/PauseCue-Evidence/keys/verified.json) · [전체 검증](Logs/PauseCue-Evidence/REVIEW.md) · [출고 파일 완주](Logs/PauseCue-Evidence/native.json) · [창 크기별 결과](Logs/PauseCue-Evidence/viewports/verified.json)
- **실패·보류** — 처음 만든 검사는 리스너를 처음 읽은 시점의 0을 기록했다. 여러 출력 버퍼를 읽어 정상 신호를 확인한 뒤, 수정 전 일시정지 중 0.1414가 남는 문제를 재현했다. 실제 스피커 청취는 검증 안 됨. [수정 전 회귀 검사](Logs/PauseCue-Evidence/red-calibrated/Windows.xml) · [수정 후 Windows 검사](Logs/PauseCue-Evidence/revised/Windows.xml)
- **내가 아침에 직접 해야 할 일** — 폭탄 직후 `Esc`를 눌러 멈췄다가 다시 누르면 남은 소리와 보호막이 함께 이어진다.

## 방울 보호막과 북 충격파

- **한 일** — 윤해린의 1.65초 보호막에 방울 소리를, 서미나의 강한 충격파에 첫 박이 뚜렷한 북소리를 연결했다. [음원 사용 기록](Assets/ThirdParty/GurumJoseon/LICENSE_SOURCE.txt)
- **검증 결과** — 실제 Windows에서 폭탄음이 각 원본과 채널별 상관계수 0.995 이상으로 일치했다. 동시 사격과 폭탄 연타를 포함한 48개 채널별 상황의 최대 출력은 0.9200이었다. 일반 실행 파일에서 윤해린은 79.70초, 서미나는 69.53초 만에 마지막 보스를 클리어하고 재시작했다. [검증 결과](Logs/JoseonSound-Evidence/REVIEW.md) · [일반 게임 기록](Logs/JoseonSound-Evidence/native.json)
- **실패·보류** — 첫 영상 녹화는 오디오 엔진의 블록 크기 때문에 장면 끝의 출력이 18.7밀리초 짧았다. 게임을 한 프레임 더 녹화하고 영상 길이에 맞는 실제 샘플을 가져왔다. 최종 영상은 8.4초, 252프레임이고 음원과 폭탄 입력의 차이는 13.4밀리초 이하다. 물리 스피커 청취는 검증 안 됨. [프레임과 오디오 대조](Logs/JoseonSound-Evidence/film/verified.json)
- **내가 아침에 직접 해야 할 일** — 두 파일럿으로 `C`를 눌러 소리 차이를 들어볼 수 있다. 소리를 바꾸려면 각 Pilot 에셋의 **Bomb Sound**를 지정한다. [소리 포함 게임 영상](qa/previews/Windows-pilot-bombs.mp4)

## 적 여러 기가 함께 터질 때의 효과음

- **한 일** — 같은 시뮬레이션 틱에 처치한 적은 폭발음을 한 번 재생한다. 각 적의 불꽃과 점수는 개별로 처리한다. 동시에 차지 공격과 폭탄을 쓰거나 폭탄을 연속 사용해도 두 채널의 균형을 유지하도록 카메라의 오디오 리스너에 피크 리미터를 연결했다.
- **검증 결과** — 실제 스테이지의 적 5·7·8기를 폭탄 하나로 처치해 수정 전후 점수 730·1,360·1,545점을 대조했다. Windows 출력의 최대 피크는 2.7631에서 0.9200으로 줄었다. 기본탄·차지·피격·폭탄을 따로 사용했을 때와 적 한 기의 폭발음은 개별 피크가 그대로였다. [수정 전후와 연속 입력](Logs/BattleMix-Evidence/REVIEW.md) · [컴파일](Logs/CombatMix-Compile.log) · [EditMode 34개](Logs/CombatMix-EditMode.xml) · [PlayMode 10개](Logs/CombatMix-PlayMode.xml) · [Windows 10개](Logs/CombatMix-PlayerTests.xml) · [Windows 빌드](Logs/CombatMix-Build.log)
- **실패·보류** — 폭발음만 하나로 합친 첫 수정에서도 미나의 폭탄과 적 폭발이 겹치면 1.0535였다. 최종 수정 후 실측한 좌우 채널 48개 상황에서 1.0을 넘는 샘플은 0개였다. 물리 스피커 청취는 검증 안 됨. [중간 재현](Logs/BattleMix-Evidence/adjusted/pcm/mix.csv) · [최종 측정](Logs/BattleMix-Evidence/verified.json)
- **일반 Windows 실행 파일** — 최종 빌드에서 윤해린은 77.36초, 서미나는 72.97초에 세 번째 보스를 격파하고 R로 재시작했다. [출격 기록](Logs/BattleMix-Evidence/native.json) · [윤해린 클리어](Logs/ReleaseInput/CombatMix-Pilot1-Yun/09-clear.png) · [서미나 클리어](Logs/ReleaseInput/CombatMix-Pilot2-Seo/09-clear.png)
- **내가 아침에 직접 해야 할 일** — 스피커로 확인하려면 미나를 선택하고 여러 적이 모였을 때 C를 누른다. 외부 음원이 없는 프로젝트에서도 메뉴로 생성한 씬이 열리며 빈 슬롯은 무음으로 동작했다. [빈 슬롯 확인](Logs/BattleMix-Evidence/fresh/Windows.xml)

## 기계 나비가 발사하는 첫 프레임

- **한 일** — 적 데이터에 인스펙터에서 바꿀 수 있는 발사 위치를 추가했다. 기계 나비는 몸통의 황동 코어를 사용하고, 전투기와 포대는 기체 왼쪽의 포구를 사용한다.
- **검증 결과** — 세 웨이브의 등장 37건을 Windows에서 실행하고 적 조준탄 142발을 추적했다. 나비가 쏜 70발 모두 발사 원점이 몸통 그림과 겹쳤다. 실제 첫 표시 프레임에서 세 날개 자세의 탄과 몸체 사이 간격은 각각 11.0·5.8·1.0픽셀에서 0픽셀이 됐다. 화면 안에 들어온 적의 위치와 애니메이션 자세 14,692건도 대조했다. [Windows 전후 비교](qa/previews/Windows-butterfly-volley.png) · [원본 측정](Logs/EnemyRendering-Evidence/original/measurements.json) · [수정 후 측정](Logs/EnemyRendering-Evidence/verified.json)
- **실패·보류** — 수정 전에는 나비의 발사 원점이 코어에서 0.45 월드 단위 떨어져 회귀 검사에 실패했다. 수정 후 batchmode 컴파일, EditMode 34개, PlayMode 9개, Windows 테스트 9개 및 x64 빌드가 통과했다. 새 프로젝트의 생성 메뉴가 나비의 코어를 연결하고, 재실행 시 사용자가 바꾼 발사 위치도 보존하는지 확인했다. [수정 전 실패](Logs/ButterflyHubRed-EditMode.xml) · [EditMode](Logs/ButterflyHub-EditMode.xml) · [PlayMode](Logs/ButterflyHub-PlayMode.xml) · [Windows](Logs/ButterflyHub-PlayerTests.xml) · [새 씬 메뉴](Logs/EnemyRendering-Evidence/fresh/menu.log) · [빌드](Logs/ButterflyHub-Build.log)
- **일반 Windows 실행 파일** — 실제 키 입력으로 윤해린은 77.27초, 서미나는 73.44초에 최종 보스를 격파하고 각각 R로 1스테이지를 재시작했다. [출격 결과](Logs/EnemyRendering-Evidence/native.json) · [윤해린 클리어](Logs/ReleaseInput/ButterflyHub-Pilot1-Yun/09-clear.png) · [서미나 클리어](Logs/ReleaseInput/ButterflyHub-Pilot2-Seo/09-clear.png)
- **내가 아침에 직접 해야 할 일** — 적 그림을 교체할 때 포구도 옮기려면 `Enemy_*.asset`의 **Muzzle Offset In Radii**를 조절한다. (0, 0)은 기체 중심이고 (−1, 0)은 왼쪽으로 충돌 반경 하나만큼 떨어진 지점이다.
- 세 보스의 여섯 비행 자세와 세 체력 구간을 별도 Windows 플레이어에서 확인했다. 위·아래 발사구를 포함한 72개 탄군이 첫 프레임에 기체와 닿아 있다. [보스 발사 화면](Logs/BossRendering-Evidence/original-full/first-volleys.png) · [측정과 첫 시도의 한계](Logs/BossRendering-Evidence/REVIEW.md)

## 다섯 가지 크기의 실제 게임 창

- **한 일** — 검수 당시 Windows 빌드 `f576fb5`와 파일 141개가 일치하는 사본을 실행해 1280×720, 1024×768, 1280×600, 960×540, 900×900에서 두 파일럿으로 각각 출격했다. 원래 창 크기의 캡처를 보존했다. [실제 창 비교](Logs/NativeViewport-f576fb5f/windows.png) · [빌드 파일 대조](Logs/NativeViewport-f576fb5f/build.json)
- **검증 결과** — 10회 모두 3스테이지에 도달하고 결과 화면에서 R로 재시작했다. 9회는 마지막 보스를 격파했고 1024×768에서 윤해린으로 진행한 1회는 게임오버였다. 실제 창 109장의 UI 영역 158개를 대조했다. 화면에 검은 여백이 생긴 65장은 여백의 밝기도 확인했다. [회차별 결과와 화면](Logs/NativeViewport-f576fb5f/REVIEW.md) · [정량 기록](Logs/NativeViewport-f576fb5f/verified.json)
- **실패·보류** — 일반 빌드 출격은 무음으로 진행했다. 본 프로젝트에서 batchmode 컴파일과 EditMode 33개를 다시 통과했다. [컴파일](Logs/NativeViewportReview-Compile.log) · [EditMode](Logs/NativeViewportReview-EditMode.xml)
- **내가 아침에 직접 해야 할 일** — 없음.

## 외부 에셋 없이 처음 실행할 때

- **한 일** — 그림·음원·씬·프리팹·데이터가 각각 0개인 별도 프로젝트에서 실제 **Tools > Shooter > Build Prototype Scene** 메뉴를 호출했다. 도형 48장과 프리팹 5개, 파일럿 2명, 웨이브와 보스 각 3개가 생성됐다. 메뉴를 다시 실행한 뒤에도 같은 에셋 참조가 유지됐다. [초기 파일](Logs/ShapeOnly-Evidence/initial.json) · [에디터 기록](Logs/ShapeOnly-Evidence/Menu.log)
- **검증 결과** — 재생성한 48장 모두 제공 프로젝트의 PNG 바이트·픽셀·주요 임포트 설정과 일치했다. 사운드 12칸을 비우고 샷·차지·폭탄·피격·적 처치를 시험했을 때 리스너 출력은 0이었다. 시험 신호를 넣으면 같은 리스너에서 0.084853을 측정했다. 폭발은 기본 파티클 42개로 표시됐다. 일반 Windows 빌드에서 두 파일럿 모두 3스테이지를 클리어하고 재시작했다. [이미지 대조](Logs/ShapeOnly-Evidence/regenerated-art.json) · [파티클 전후 프레임](Logs/ShapeOnly-Evidence/spark-comparison.png) · [검사와 출격별 결과](Logs/ShapeOnly-Evidence/REVIEW.md)
- **실패·보류** — 파티클과 무음 검사는 실제 렌더링과 디지털 출력까지 확인했다. 물리 스피커 청취는 검증 안 됨.
- **내가 아침에 직접 해야 할 일** — 없음. 제공 빌드에는 CC0 효과음과 폭발 그림이 연결되어 있다.

## 보스와 같은 순간에 맞은 기체

- **한 일** — 보스에게 마지막 탄이 명중한 순간 기체도 맞으면, 스테이지 전환과 최종 클리어 화면에서 피격 점멸이 멈추던 문제를 고쳤다. 게임을 일시정지한 동안에는 무적 시간도 함께 멈춘다.
- **검증 결과** — 1스테이지 윤해린과 3스테이지 서미나 모두 피격 직후 불투명도는 38%였다. 1.6초 뒤 수정 전에는 둘 다 38%에 머물렀고, 수정 후에는 손상 1단계 그림을 유지하면서 100%로 돌아왔다. 실제 Windows 화면에서 기체와 옆 하늘을 각각 대조했다. [수정 전 XML](Logs/BossRecovery-Evidence/before/Windows.xml) · [수정 후 XML](Logs/BossRecovery-Evidence/after/Windows.xml) · [화면 측정](Logs/BossRecovery-Evidence/measurements.json)
- **실패·보류** — 동시 피격은 웨이브를 앞당긴 통제 검사에서 실제 탄 충돌로 재현했다. 수정 전에는 에디터와 Windows에서 해당 회귀 검사에 실패했다. 수정 후 batchmode 컴파일, EditMode 33개, PlayMode 9개, 독립 Windows 테스트 9개, x64 빌드가 통과했다. [컴파일](Logs/BossRecovery-Compile.log) · [EditMode](Logs/BossRecovery-EditMode.xml) · [PlayMode](Logs/BossRecovery-PlayMode.xml) · [Windows](Logs/BossRecovery-PlayerTests.xml) · [빌드](Logs/BossRecovery-Build.log)
- **일반 실행 파일** — 선택 카드의 테두리로 실제 조종사를 확인했다. 키 입력만으로 윤해린은 78.36초, 서미나는 72.75초에 마지막 보스를 격파하고 R로 재시작했다. 서미나는 앞선 출격에서 3스테이지 게임오버와 재시작도 확인했다. 자동 입력 도구에 잘못 지정한 조종사 번호는 수정했고, 번호를 바로잡기 전의 출격은 이 수치에서 제외했다. [윤해린](Logs/ReleaseInput/BossRecovery-Pilot1-Yun/run.json) · [서미나](Logs/ReleaseInput/BossRecovery-Pilot2-Seo-02/run.json) · [게임오버 기록](Logs/ReleaseInput/BossRecovery-Pilot2-Seo/run.json)
- **내가 아침에 직접 해야 할 일** — 없음.

## 한 Windows 프로세스에서 연속 출격

- **한 일** — 22분 23초 동안 일반 Windows 빌드를 실행한 채로 윤해린과 서미나를 번갈아 선택했다. 매 출격 후 R로 재시작하고 Esc와 Tab으로 선택 화면에 돌아갔다. 실행 파일과 데이터 141개의 SHA-256이 검수 당시 빌드 `b4407b26`과 일치한다. [출격별 결과와 실행 로그](Logs/CampaignSoak/20261201-203524-b4407b26/REVIEW.md)
- **검증 결과** — 두 파일럿 모두 8회 중 7회 마지막 보스를 격파했고 1회씩 3스테이지에서 게임오버가 됐다. 16회 모두 재시작했다. 선택·일시정지·결과·재시작 화면 64장의 고정 영역을 대조했다. 세 번째 출격부터 선택 화면의 프로세스 전용 메모리는 360.66~360.99 MiB, 핸들은 705~707개였다. [검사 수치](Logs/CampaignSoak/20261201-203524-b4407b26/verified.json) · [게임오버](Logs/CampaignSoak/20261201-203524-b4407b26/09-Yun/09-gameover.png) · [재시작](Logs/CampaignSoak/20261201-203524-b4407b26/10-Seo/10-restart.png)
- **실패·보류** — 무음으로 실행했다. 스피커에서 들리는 효과음의 음량과 키보드 조작감은 검증 안 됨.
- **내가 아침에 직접 해야 할 일** — 조작감과 음량은 첫 출격에서 직접 확인할 수 있다.

## 배경 그림 교체와 외부 에셋 원본 대조

- **한 일** — 세 스테이지의 배경 9장을 Tight 메시와 서로 다른 피벗으로 가져왔다. 레이어를 한 장씩 표시하고 진입 시점과 41.37초 스크롤 위치에서 기본 그림과 대조했다. 같은 검사를 Sprite Atlas에 묶은 사본에서도 실행했다.
- **검증 결과** — 1280×720에서 개별 스프라이트 18쌍은 채널 차이가 8을 넘은 픽셀이 0개였다. 아틀라스 18쌍에서는 180도 회전 패킹된 항만 작업선의 선실 창 가장자리에서 48픽셀이 기준을 넘었고 최대 차이는 13/255였다. [개별 PNG 측정](Logs/BackdropSwap-Evidence/original-code/measurements.csv) · [실제 패킹 상태와 측정](Logs/BackdropSwap-Evidence/packed/measurements.csv) · [선실 창 확대](Logs/BackdropSwap-Evidence/packed/port-detail.png) · [Windows 검사](Logs/BackdropSwap-Evidence/packed-Windows.xml)
- **실패·보류** — 그래픽 장치 없이 실행한 에디터에서 패킹 확인이 중단돼 실제 Windows 테스트 플레이어에서 9개 스프라이트 모두 `packed` 상태인지 직접 검사했다. [에디터 기록](Logs/BackdropSwap-Evidence/packed-Editor.log)
- **외부 에셋** — 에셋 소개 페이지 네 곳에서 CC0 표기를 다시 확인했다. 프로젝트에 넣은 PNG 18장과 Ogg 8개 모두 원본 ZIP의 이미지·오디오 항목과 바이트 단위로 일치했다. [ZIP 내부 이름과 SHA-256](Logs/Asset-Provenance.json) · [단계별 Unity 검사와 스테이지 연결](Logs/ObjectiveAudit.json)
- **내가 아침에 직접 해야 할 일** — 없음.

## 폭발의 첫 프레임과 흩어지는 불똥

- **한 일** — 폭발 프리팹과 씬 생성기가 240×240 PNG 한 장 전체를 한 프레임으로 사용한다. 8장의 중심은 (120, 120), 월드 단위당 픽셀 수는 125다. [원본과 수정 전후 Windows 프레임 비교](qa/previews/Windows-explosion-frames.png)
- **검증 결과** — 같은 카메라·같은 크기에서 불티 파티클을 숨기고 실제 폭발 스프라이트를 프레임별로 캡처했다. 원본 알파 윤곽과 Windows 화면의 교집합/합집합 비율이 수정 후 8장 모두 99.62~99.97%였다. [프레임별 측정값](Logs/Explosion-Evidence/silhouettes.json) · [Windows 검사](Logs/Explosion-Evidence/after.xml) · [일반 실행판의 마지막 피격](Logs/ReleaseInput/ExplosionCanvas-Hit/100ms.png)
- **실패·보류** — 수정 전 Unity의 자동 분할이 첫 프레임에서 11×10 불똥 하나를 골랐고 마지막 세 프레임에서도 파편 하나씩만 표시했다. [기존 Windows 8프레임](Logs/Explosion-Evidence/before.xml) · [수정 전 EditMode 재현](Logs/ExplosionBefore-EditMode.xml)
- **씬 생성과 빌드** — 씬·프리팹·데이터·기본 도형 그림이 없는 사본에 기존 자동 분할 설정을 넣고 생성 메뉴와 같은 메서드를 실행했다. 씬 1개, 프리팹 5개, 조종사 2명, 스테이지·웨이브·보스 각 3개를 생성했다. [신규 생성](Logs/Explosion-Evidence/fresh-Scene.log) · [새 사본 EditMode 33개](Logs/Explosion-Evidence/fresh-EditMode.xml) · [기본 프로젝트 컴파일](Logs/ExplosionCanvas-Compile.log) · [씬 열기](Logs/ExplosionCanvas-Scene.log) · [EditMode 33개](Logs/ExplosionCanvas-EditMode.xml) · [PlayMode 8개](Logs/ExplosionCanvas-PlayMode.xml) · [Windows 8개](Logs/ExplosionCanvas-PlayerTests.xml) · [Windows x64 빌드](Logs/ExplosionCanvas-Build.log)
- **그림 전체 확인** — 직접 만든 PNG 48장과 외부 PNG 18장의 크기·임포트 형식·보이는 픽셀 유무를 확인했다. 스프라이트 65장은 한 장씩 가져오며, 증기는 파티클 머티리얼에서 원본 텍스처 전체를 참조한다. [그림 66장 검사](Logs/Explosion-Evidence/all-imports.json)
- **일반 실행 파일** — 세 스테이지 클리어와 R 재시작을 두 조종사로 확인했다. 7.06초 미리보기는 이 빌드의 서미나 플레이에서 캡처했다. [해린 76.83초](Logs/ReleaseInput/ExplosionCanvas-Yun/run.json) · [미나 74.56초](Logs/ReleaseInput/ExplosionCanvas-Seo/run.json) · [플레이 영상](qa/previews/Brasswind-patrol.webp)
- **내가 아침에 직접 해야 할 일** — 없음.

## 게임오버 직후의 기체와 조작 안내

- **한 일** — 마지막 피격의 폭발이 기체가 있던 자리에서 끝까지 재생되게 했다. 전투를 끝낼 때 탄·적·충전·배기 증기를 정리하고, 결과 화면에는 바로 사용할 수 있는 재시작·조종사 선택 키가 표시된다.
- **검증 결과** — 같은 자리에서 X를 누른 채 적탄에 세 번 맞는 일반 Windows 게임을 두 조종사로 확인했다. 폭발이 나타났다가 사라지고, 충전 막대는 비워졌으며 R로 재시작했다. [해린 연속 프레임 기록](Logs/LastHit-Evidence/afterYun/run.json) · [미나 연속 프레임 기록](Logs/LastHit-Evidence/afterSeo/run.json) · [피격 직후](Logs/LastHit-Evidence/afterYun/100ms.png) · [0.75초 뒤](Logs/LastHit-Evidence/afterYun/700ms.png)
- **실패·보류** — 수정 전에는 첫 프레임 전에 폭발이 사라졌고 게임오버에서도 충전이 100%였다. 회귀 검사에서 증기 입자 5개가 멈춘 채 남은 것을 확인했다. 수정 후 같은 검사에서 입자는 0개였다. [수정 전 화면](Logs/LastHit-Evidence/before/impact.png) · [수정 전 재현](Logs/LastHitBefore-PlayMode.xml) · [컴파일](Logs/ResultFeedback-Compile.log) · [EditMode](Logs/ResultFeedback-EditMode.xml) · [PlayMode](Logs/ResultFeedback-PlayMode.xml) · [Windows 테스트](Logs/ResultFeedback-PlayerTests.xml) · [빌드](Logs/ResultFeedback-Build.log)
- **화면 안내** — 일시정지·게임오버·클리어에서는 사용할 수 없는 사격 안내를 숨겼다. 실제 전투에서는 안내가 그대로 표시됐다. [네 화면의 픽셀 대조](Logs/LastHit-Evidence/footer.json)
- **일반 실행 파일** — Windows 실행판에서 두 조종사가 세 번째 보스까지 클리어하고 재시작했다. [해린 81.05초](Logs/ReleaseInput/ResultFeedback-Yun/run.json) · [미나 75.56초](Logs/ReleaseInput/ResultFeedback-Seo/run.json)
- **내가 아침에 직접 해야 할 일** — 없음.

## 1280×600 창의 기체 미리보기

- **한 일** — 창 배율이 소수일 때도 개별 PNG의 선택 화면 실루엣이 전투의 SpriteRenderer와 일치하도록 원본 메시와 UV를 사용했다. 단독 테스트로 실행할 때도 실제 창을 지정된 가로·세로 크기에 맞추고 확인한다.
- **검증 결과** — 1280×600의 동일 조건에서 해린 기체의 채널당 평균 픽셀 오차가 7.99에서 0.00으로 줄었다. 두 조종사의 초상화와 기체 네 영역 모두 기존 기준(5 미만)을 통과했다. [수정 후 Windows 7개](Logs/HudScale-Evidence/1280x600-full.xml) · [실제 선택 화면](Logs/HudScale-Evidence/1280x600-selection.png) · [컴파일](Logs/ReviewWindow-Compile.log) · [EditMode 32개](Logs/ReviewWindow-EditMode.xml) · [PlayMode 7개](Logs/ReviewWindow-PlayMode.xml) · [Windows 빌드](Logs/HudScale-Build.log)
- **실패·보류** — 최초 야간 27회차는 7개 중 1개가 실패해 중단됐다. 실패 시각과 당시 테스트 XML을 보관하고, 같은 회차를 재시도하면 별도 로그를 쓴다. [실패 원본](Logs/Overnight/20261201-165427/0026-7ef0a1b1-1280x600.xml) · [실패 기록 보존 검사](Logs/HudScale-IncidentChecks.json)
- **재검수** — 같은 27회차가 Windows 7개, 캡처 19장, 정적 영역 35개 대조를 통과했다. 다섯 가지 실제 창 크기에서 단독으로 실행한 카드 영역 20개의 최대 평균 RGB 오차는 0.04였다. 일반 실행 파일에서도 두 조종사가 완주하고 재시작했다. [27회차 재실행](Logs/Overnight/20261201-165427/0026-a9f1e680-1280x600.xml) · [다섯 창 크기 측정값](Logs/HudScale-Evidence/five-windows.json) · [미나 75.33초](Logs/ReleaseInput/HudScale-Seo/run.json) · [해린 79.58초](Logs/ReleaseInput/HudScale-Yun/run.json)
- **플레이 중 창 크기 변경** — 사용자 창 설정을 보호하려고 제품명만 구분한 일반 Windows 빌드에서 1001×683, 1143×577, 867×927, 1280×720을 한 세션에서 오갔다. 세로 창의 검은 여백을 클릭한 뒤에도 선택이 유지됐고, 조종사 카드와 출격 버튼을 눌러 전투에 진입했다. Esc로 멈춘 뒤 크기를 다시 바꾸고 Tab으로 선택 화면에 돌아왔다. 14개 실제 게임 화면의 크기와 UI를 확인했다. [측정 기록](Logs/LiveResize-Evidence/resize.json) · [세로 창의 선택 화면](Logs/LiveResize-Evidence/pilot-click.png) · [출격 직후](Logs/LiveResize-Evidence/launch-click.png) · [일시정지](Logs/LiveResize-Evidence/pause-1143x577.png)
- **내가 아침에 직접 해야 할 일** — 없음.

## 출격과 피격 순간에 교체 그림이 잘리던 문제

- **한 일** — 시작 위치와 피격 직후 위치를 현재 스프라이트 경계로 보정했다. 기체 위치 보정은 다음 충돌 검사의 이동 거리에 더하지 않으며, 피격 이펙트는 탄이 부딪힌 원래 위치에 남는다.
- **검증 결과** — Windows 테스트 창에서 원본 해린 기체 그림을 크게 가져오고 정상·손상 그림에 서로 다른 피벗을 지정했다. 1280×720 창에서 출격 시 그림의 왼쪽 끝이 0픽셀, 모서리에서 적탄에 맞은 직후 오른쪽 끝이 1280픽셀이었다. [출격](Logs/SwapEdge-Evidence/spawn-after.png) · [피격](Logs/SwapEdge-Evidence/hit-after.png) · [픽셀 좌표와 검사 결과](Logs/SwapEdge-Evidence/after.xml)
- **실패·보류** — 수정 전 같은 입력으로 출격 첫 프레임이 왼쪽 42.26픽셀, 피격 프레임이 오른쪽 227.28픽셀 잘렸다. Unity의 별도 경계 검사에서도 두 경우 모두 재현했다. [수정 전 출격](Logs/SwapEdge-Evidence/spawn-before.png) · [수정 전 피격](Logs/SwapEdge-Evidence/hit-before.png) · [Windows 재현](Logs/SwapEdge-Evidence/before.xml) · [EditMode 재현](Logs/SwapEdgeBefore-EditMode.xml)
- **기본 프로젝트** — [컴파일](Logs/SwapEdge-Compile.log) · [EditMode 32개](Logs/SwapEdge-EditMode.xml) · [PlayMode 7개](Logs/SwapEdge-PlayMode.xml) · [Windows 7개](Logs/SwapEdge-PlayerTests.xml) · [Windows x64 빌드](Logs/SwapEdge-Build.log)
- **일반 Windows 게임** — 기본 기체로는 해린이 79.77초, 미나가 72.64초에 전 스테이지를 클리어했다. 두 경우 모두 R로 재시작했다. [해린 게임 창 기록](Logs/ReleaseInput/SwapEdge-Yun/run.json) · [미나 게임 창 기록](Logs/ReleaseInput/SwapEdge-Seo/run.json)
- **내가 아침에 직접 해야 할 일** — 없음.

## 아틀라스에 묶인 교체용 그림

- **한 일** — 손상 그림을 포함한 조종사 이미지를 한 장에 묶었을 때 선택 카드와 전투 HUD가 스프라이트의 실제 외곽선·방향과 투명 여백을 따르도록 수정했다. Windows 테스트는 카드 네 영역을 같은 에셋의 Unity 표준 SpriteRenderer 출력과 비교한다.
- **검증 결과** — 교체용 프로젝트 사본에서 조종사 PNG 16개를 Tight 메시로 가져와 Sprite Atlas의 Tight Packing·Allow Rotation을 켰다. 수정 후 카드의 채널당 평균 픽셀 오차는 1280×720에서 0.01, 900×900에서 0.01~0.03이었다(0~255 척도). 정상·피격 HUD를 포함한 스프라이트 아틀라스 검수와 기본 그림의 검수를 각각 통과했다. [1280×720 결과 8개](Logs/AtlasHud-Evidence/fixed-tests.xml) · [900×900 결과 8개](Logs/AtlasHud-Evidence/square-tests.xml) · [수정 후 선택 화면](Logs/AtlasHud-Evidence/selection-after.png) · [작은 창](Logs/AtlasHud-Evidence/square-after.png)
- **실패·보류** — 수정 전 서미나 초상화가 거꾸로 그려졌고 해린 기체의 투명 영역에 다른 기체의 조각이 보였다. 카드 화면을 직접 비교하는 검사가 수정 전 빌드에서 실패하는 것을 확인했다. [수정 전 화면](Logs/AtlasHud-Evidence/selection-before.png) · [재현 테스트](Logs/AtlasHud-Evidence/legacy-tests.xml) · [기본 그림과 패킹 그림의 측정값](Logs/AtlasHud-Visual.json)
- **일반 빌드** — [컴파일](Logs/CardRender-Compile.log) · [EditMode 30개](Logs/CardRender-EditMode.xml) · [PlayMode 7개](Logs/CardRender-PlayMode.xml) · [Windows 7개](Logs/CardRender-PlayerTests.xml) · [Windows x64 빌드](Logs/AtlasHud-Build.log). 두 조종사 모두 일반 실행 파일에서 3스테이지를 클리어하고 재시작했다. [해린 82.33초](Logs/ReleaseInput/AtlasHud-Yun/run.json) · [미나 76.33초](Logs/ReleaseInput/AtlasHud-Seo/run.json)
- **씬 재생성** — 아틀라스가 들어 있는 사본에서 생성 메뉴를 다시 실행하고, 새 Windows 테스트 플레이어에서 8개 검사가 통과했다. [씬 생성 로그](Logs/AtlasHud-Evidence/scene.log) · [메뉴 재실행 후 결과](Logs/AtlasHud-Evidence/rebuilt-tests.xml)
- **내가 아침에 직접 해야 할 일** — 없음. 개별 PNG와 아틀라스에 묶인 Sprite 모두 기존 Pilot 에셋의 같은 필드로 교체할 수 있다.

## 야간 결과표와 일반 실행 화면

- **한 일** — 한국 시각 기준의 종료 예정 시각, 실제 통과 회차, 해상도별 최근 캡처와 테스트 근거를 한 페이지에 모았다. 결과표가 검수 프로세스의 상태 기록을 읽어 갱신된다. 일반 Windows 실행 파일에서 캡처한 선택 화면과 세 번째 보스전을 맨 위에 연결했다. [야간 결과표](Logs/Overnight/20261201-165427/REVIEW.md)
- **검증 결과** — 첫 20회차에서 Unity XML의 개별 테스트 69건을 원기록과 대조하고 보고서의 링크 22개를 열 수 있는지 확인했다. 종료 시각 전 완료 처리, 회차 수 불일치, 실패한 테스트를 포함한 XML을 각각 거부하는지도 확인했다. [검수 결과표 검사](Logs/Overnight-ReportChecks.json) · [컴파일](Logs/MorningReport-Compile.log) · [EditMode 30개](Logs/MorningReport-EditMode.xml)
- **실패·보류** — 진행 중인 회차는 총계에서 제외한다. 목표 시각이 지나고 검수 프로세스에 종료 기록이 남으면 결과표에 완료 시각이 표시된다.
- **내가 아침에 직접 해야 할 일** — 맨 위의 야간 검수 결과표를 열면 된다.

일반 Windows 게임에서 서미나로 다시 출격해 77.08초에 세 번째 보스를 클리어하고 R로 재시작했다. 전투 중 원본 화면은 [신호장의 증기 기관차](qa/previews/Windows-signal-yard.png), [항만의 황동 물고기](qa/previews/Windows-furnace-port.png), [주조장의 일식 기관](qa/previews/Windows-eclipse-foundry.png)에서 볼 수 있다. [실행 기록](Logs/ReleaseInput/NativeAction-Seo/run.json) · [컴파일](Logs/WindowsStills-Compile.log) · [EditMode 결과](Logs/WindowsStills-EditMode.xml)

## 실제 전투 HUD 초상화

- **한 일** — 적탄에 맞을 때마다 두 조종사의 HUD 초상화를 게임 창에서 읽었다. 정상, 첫 피격, 두 번째 피격의 작은 원본 캡처 여섯 장을 보관했다. [실제 HUD 초상화](qa/screenshots/player-tests/hud-portraits)
- **검증 결과** — 1280×720 실행 창에서 읽은 47×49픽셀 영역에서 직전 상태보다 RGB 한 채널 이상이 24 이상 변한 픽셀은 해린이 19개·38개, 미나가 21개·39개였다. 두 조종사 모두 세 번째 피격으로 게임오버에 도달했다. [컴파일](Logs/HudWear-Compile.log) · [EditMode 30개](Logs/HudWear-EditMode.xml) · [PlayMode 7개](Logs/HudWear-PlayMode.xml) · [Windows 테스트 6개와 측정값](Logs/HudWear-PlayerTests.xml)
- **추가 검증** — 야간 20~24회차의 5개 창 크기에서 두 조종사의 정상·손상 1·손상 2 실제 캡처와 Windows 테스트 XML을 다시 대조했다. 900×900 창에서 33×34픽셀인 HUD의 변화량은 해린 6·17픽셀, 미나 6·18픽셀이었다. [5개 해상도의 실제 PNG 측정값](Logs/HudWear-AllSizes.json)
- **내가 아침에 직접 해야 할 일** — 없음.

## 현대식 조종사와 기체

- **한 일** — 29세 윤해린은 올려 쓴 일체형 바이저·통신 마이크·안전 하네스가 있는 시험비행복, 32세 서미나는 묶은 머리·헤드셋·반사띠 재킷·휴대 무전기를 갖춘 도시 항공구조대로 그렸다. 두 기체에는 항법등과 구조용 반사 도장을 넣었다. 피격 단계에는 장비 경고등과 소매 보수 테이프가 나타난다. 초상화 6장과 비행 스프라이트 6장은 원본 도형으로 제작했다. [실제 선택 화면](qa/screenshots/player-tests/01-pilot-select.png) · [정상·손상 1·손상 2 비교](qa/previews/pilot-equipment.png)
- **검증 결과** — 별도 프로젝트에서 새 씬을 생성하고 에셋을 재생성했다. [생성](Logs/ModernWear-FreshScene.log) · [컴파일](Logs/ModernWear-Compile.log) · [EditMode 30개](Logs/ModernWear-EditMode.xml) · [PlayMode 7개](Logs/ModernWear-PlayMode.xml) · [Windows 테스트 6개](Logs/ModernWear-PlayerTests.xml) · [Windows 빌드](Logs/ModernWear-Build.log)
- **일반 Windows 게임** — 서미나는 78.97초, 윤해린은 79.61초에 세 스테이지를 완주했다. 두 경우 모두 실제 창에서 R 키로 1스테이지 재시작까지 확인했다. [서미나 완주 기록](Logs/ReleaseInput/ModernWear-Seo/run.json) · [윤해린 완주 기록](Logs/ReleaseInput/ModernWear-Yun/run.json) · [새 플레이 영상](qa/previews/Brasswind-patrol.webp)
- **실패·보류** — 첫 그림에서 HUD 크기(41×49)의 정상→손상 1 변화가 두 조종사 각각 9픽셀이었다. 경고등과 보수 테이프를 보강한 뒤 같은 RGB 차이 기준에서 해린은 22·39픽셀, 미나는 20·47픽셀로 두 단계 변화를 확인했다. 이 값은 원본 그림을 해당 크기로 축소한 측정값이다. [첫 그림](Logs/ModernCrew-portrait-size-check.json) · [수정 후](Logs/ModernWear-portrait-size-check.json)
- **내가 아침에 직접 해야 할 일** — 실행 파일에서 1·2 키로 조종사를 바꿀 수 있다. 그림 교체는 기존 Pilot 에셋의 Damage Sprites에서 한다.

## 인스펙터 교체와 씬 생성 메뉴 검수

세 스테이지의 **Music** 슬롯을 바꾼 사본도 검수했다. 선택·일시정지·결과 화면과 빈 스테이지에서는 좌우 출력이 0이었고, 재개하면 멈춘 샘플에서 이어졌다. 같은 파일을 연속 스테이지에 지정했을 때는 전환 직전과 직후 재생 위치가 모두 62,464번째 샘플이었다. 두 채널의 주파수를 구분하는 교정 WAV는 검수 사본에서만 사용했다. [세 가지 배치와 원본 측정](Logs/MusicSwap-Evidence/REVIEW.md)

- **한 일** — 생성 메뉴가 시작 씬을 앞으로 가져오고, 기존에 빌드 목록에 있던 다른 씬의 순서와 활성 상태를 보존하도록 수정했다.
- **검증 결과** — 프로젝트 사본의 인스펙터 직렬화 필드로 해린의 기체·초상화 3단계를 미나 그림으로 바꾸고 사운드 슬롯 4개를 비웠다. 항만 스테이지에는 임의 음원을 지정했다. 메뉴를 두 번 실행하고 새 Windows 테스트 플레이어에서 캐릭터의 샷·차지·폭탄·피격 두 번과 교체한 그림을 확인했다. [메뉴 검증](Logs/InspectorSwap-EditMode.xml) · [PlayMode](Logs/InspectorSwap-PlayMode.xml) · [Windows 테스트](Logs/InspectorSwap-PlayerTests.xml) · [정상 기체](Logs/InspectorSwap-Frames/swapped-normal.png) · [손상 2](Logs/InspectorSwap-Frames/swapped-damage-2.png)
- **실패·보류** — 기존 메뉴가 활성 전시 씬과 비활성 작업 씬을 빌드 목록에서 삭제하는 현상을 사본에서 재현했다. 수정 후 메뉴를 두 번 실행해도 세 씬과 각각의 활성 상태가 보존됐다. [수정 전](Logs/SceneListBefore-EditMode.xml) · [수정 후](Logs/SceneList-EditMode.xml) · [본 프로젝트 컴파일](Logs/SceneEntries-Compile.log) · [EditMode 30개](Logs/SceneEntries-EditMode.xml) · [씬 생성](Logs/SceneEntries-Scene.log) · [Windows 빌드](Logs/SceneEntries-Build.log)
- **내가 아침에 직접 해야 할 일** — 본 프로젝트에는 두 파일럿의 실제 기본 그림이 연결되어 있다. 원하는 슬롯만 인스펙터에서 교체할 수 있다.

## 반복 출격 및 오브젝트 풀 검수

- **한 일** — 씬을 다시 불러오지 않고 두 조종사가 번갈아 8초간 발사·폭탄·충전을 한 뒤 일시정지와 기체 선택을 거치도록 했다. 각 출격의 목숨·폭탄·점수·충전을 검사하고, 선택 화면에 탄·적·효과가 남는지 확인했다.
- **검증 결과** — 일반 씬의 Windows 테스트 플레이어에서 두 기체를 한 번씩 사용한 뒤 탄 43개·적 3개·효과 7개가 풀에 할당되어 있었다. 이후 같은 입력을 10회 반복하는 동안 각 개수는 그대로였다. [컴파일](Logs/Sorties-Compile.log) · [EditMode 30개](Logs/Sorties-EditMode.xml) · [PlayMode 7개](Logs/Sorties-PlayMode.xml) · [Windows 테스트 6개](Logs/Sorties-PlayerTests.xml)
- **실패·보류** — 이 개수는 1스테이지 8초 구간의 실측값이다. 보스전까지 필요한 전체 최대 개수는 따로 측정하지 않았다.
- **내가 아침에 직접 해야 할 일** — 일시정지 후 Tab을 누르면 게임을 종료하지 않고 다른 기체로 바꿔 출격할 수 있다.

## 화면 크기별 UI 대조

- **한 일** — 야간 Windows 검수에서 선택 화면의 초상화 둘과 출격 버튼, 세 지역과 보스의 이름, 목숨·점수 라벨 및 결과 화면을 확인한다. 실제 화면의 여백을 제외하고 같은 커밋의 기준 캡처와 35개 영역의 모양·대비를 대조한다. [검수 도구](Tools/review_frames.py)
- **검증 결과** — 기존 5개 창 크기, 13회에서 455개 영역을 검사했다. 가장 낮은 모양 유사도는 0.8198, 기준 캡처 대비 가장 낮은 명암 변화량 비율은 0.8966이었다. 초상화 바꿔치기·누락·결과 제목 교체·밝기 감소 예시를 각각 검출했다. [측정과 결함 예시](Logs/Overnight/20261201-165427/ui-check-calibration.json) · [컴파일](Logs/UiAudit-Compile.log) · [EditMode 30개](Logs/UiAudit-EditMode.xml)
- **실패·보류** — 처음 과거 기록을 읽을 때 Windows 기본 인코딩으로 한글 경로를 해석하지 못했다. UTF-8로 다시 읽어 측정했다. 같은 기준 화면에도 들어 있는 미술적 문제는 이 비교만으로 검출할 수 없어 실제 캡처도 확인한다.
- **내가 아침에 직접 해야 할 일** — 야간 회차별 UI 측정값은 [검수 폴더](Logs/Overnight/20261201-165427)의 `.ui.json`에 기록된다.

## 폭발과 증기 일시정지 검수

- **한 일** — 수동으로 방출한 입자의 시간을 비행·탄막·폭발 이미지와 맞췄다. 정지 중에는 입자의 위치와 남은 수명이 그대로이고 재개하면 이어진다.
- **검증 결과** — 기존 코드에서 일시정지 0.55초 뒤 폭탄 입자 42개가 모두 사라졌다. 손상 기체의 증기도 정지 중 남은 수명이 0.861초에서 0.541초로 줄었다. 수정 뒤 일시정지와 재개, 다른 크기의 폭발로 풀 재사용을 검사했다. [폭발 재현](Logs/SparksBefore-PlayMode.xml) · [증기 재현](Logs/SteamHoldBefore-PlayMode.xml) · [컴파일](Logs/Particles-Compile.log) · [EditMode 30개](Logs/Particles-EditMode.xml) · [PlayMode 6개](Logs/Particles-PlayMode.xml) · [Windows 테스트 5개](Logs/Particles-PlayerTests.xml) · [x64 빌드](Logs/Particles-Build.log)
- **일반 게임** — Windows 게임 창에 C와 Esc 키를 보내 폭탄이 터지는 중 멈췄다. 1.1초 간격으로 찍은 두 화면에서 기체 주변 73,440픽셀 중 달라진 픽셀은 0개였다. Esc로 재개한 뒤 같은 영역이 바뀌었다. [정지 순간](Logs/ReleaseInput/Particles-Pause/01-bomb-paused.png) · [1.1초 뒤](Logs/ReleaseInput/Particles-Pause/02-one-second-later.png) · [픽셀 비교](Logs/ReleaseInput/Particles-Pause/run.json)
- **실패·보류** — 첫 수정은 Unity의 Emit이 자동 재생을 다시 켜면서 실패했다. 방출 직후 Pause를 호출해 같은 테스트를 다시 통과했다.
- **내가 아침에 직접 해야 할 일** — 폭탄 직후 Esc를 눌러 장면을 멈출 수 있다.

## 탄 색상 검수

- **한 일** — 서미나 기체와 폭탄은 구리색으로 유지하고 기본탄·부채꼴·차지탄의 심을 밝은 상아색으로 바꿨다. 두 파일럿의 차지탄은 기본탄 중심색에서 이어지도록 했다. 맨 위 미리보기는 이 빌드의 일반 Windows 게임에서 새로 캡처했다.
- **검증 결과** — 같은 전투 프레임에서 미나 탄 중심 1,255픽셀, 기관차 보스의 황동탄 406픽셀을 비교했다. CIE Lab 색차(ΔE76)는 12.65에서 47.04로 커졌다. [수정 전](Logs/ProjectileReadability/before-seo.png) · [수정 후](qa/screenshots/player-tests/03-flight-seo.png) · [픽셀 측정](Logs/ProjectileReadability/comparison.json)
- **실행 검증** — [컴파일](Logs/Signal-Compile.log), [EditMode 30개](Logs/Signal-EditMode.xml), [PlayMode 4개](Logs/Signal-PlayMode.xml), [Windows 테스트 3개](Logs/Signal-PlayerTests.xml), [x64 빌드](Logs/Signal-Build.log) 통과. 일반 실행 파일에서 윤해린은 81.49초, 서미나는 76.72초에 3스테이지를 클리어하고 R 키로 재시작했다. [윤해린](Logs/ReleaseInput/Signal-Yun/run.json) · [서미나](Logs/ReleaseInput/Signal-Seo/run.json) · [실제 플레이 발췌](qa/previews/Brasswind-patrol.webp)
- **실패·보류** — 새 씬 생성 직후 PowerShell에서 설정되지 않은 외부 프로그램 종료 코드를 검사해 오류를 표시했다. Unity는 0으로 종료했다. 생성된 씬과 프리팹 5개, 파일럿 2명, 스테이지·웨이브·보스 각 3개 및 탄 색상 일치를 별도로 확인했다. [Unity 생성 로그](Logs/SignalFresh-FreshScene.log) · [생성 결과](Logs/ProjectileReadability/fresh-scene.json)
- **내가 아침에 직접 해야 할 일** — 미나로 출격해 밝은 쌍포와 둥근 주황색 적탄을 확인할 수 있다.

## 보스 비행 경로 검수

- **한 일** — 보스가 체력 경계를 통과할 때 기존 위치에서 비행을 이어가고, 다음 패턴에서는 속도만 바뀌도록 수정했다. 풀에서 재사용할 때는 비행 각도를 초기화한다.
- **검증 결과** — 60fps에서 비행 10초 뒤 패턴을 바꾸는 실험으로 전환 프레임의 수직 이동이 2.3304에서 0.0296 월드 단위로 줄었다. 1280×720에서 약 140픽셀에서 2픽셀로 줄어든 값이다. 다음 패턴 전환은 0.0086 단위였다. [수정 전 재현](Logs/ArcBefore-EditMode.xml) · [컴파일](Logs/Arc-Compile.log) · [EditMode 30개](Logs/Arc-EditMode.xml) · [PlayMode 4개](Logs/Arc-PlayMode.xml) · [Windows 테스트 3개](Logs/Arc-PlayerTests.xml) · [x64 빌드](Logs/Arc-Build.log)
- **일반 실행 파일** — 경로 수정 후 키 입력으로 두 파일럿이 각각 3스테이지를 완주했다. [윤해린 80.94초](Logs/ReleaseInput/Arc-Yun/run.json) · [서미나 72.23초](Logs/ReleaseInput/Arc-Seo/run.json)
- **실패·보류** — 직전 빌드의 일반 창에서 윤해린을 조작한 두 차례는 3스테이지에서 게임오버였다. 각각 재시작은 동작했다. 자동 조작의 패배 원인과 보스 경로 결함의 인과 관계는 확인되지 않았다. [첫 시도](Logs/ReleaseInput/Preview-Yun/run.json) · [두 번째 시도](Logs/ReleaseInput/Preview-Yun-02/run.json)
- **내가 아침에 직접 해야 할 일** — 보스 체력이 막대의 구분선에 닿을 때 비행 방향이 자연스럽게 이어지는지 볼 수 있다.

## 전투 표시 및 효과음 검수

- **한 일** — 두 기체의 손상 단계마다 피격 중심에 밝은 리벳을 그렸다. 충전이 끝나면 상단의 CHARGE가 READY로 바뀐다. 보스 체력 막대에 패턴 전환 지점을 표시했다. 일시정지나 결과 화면에서 Tab 키로 파일럿 선택에 돌아갈 수 있다.
- **검증 결과** — [신규 씬 생성](Logs/Readability-FreshScene.log), [컴파일](Logs/Listener-Compile.log), [EditMode 29개](Logs/Listener-EditMode.xml), [PlayMode 4개](Logs/Listener-PlayMode.xml), [Windows 테스트 3개](Logs/Listener-PlayerTests.xml), [Windows x64 빌드](Logs/Listener-Build.log) 통과. 효과음 8개의 PCM 데이터를 읽어 각각 음파가 있는지 확인했다. Windows 플레이어에서 빈 효과음의 출력 피크는 0.0000, 실제 기본 샷 발사 뒤에는 0.1311이었다.
- **일반 실행 파일** — 별도 데스크톱의 일반 게임 창에서 키 입력과 화면 인식만으로 서미나가 80.98초에 전 스테이지를 클리어했다. 일시정지 → Tab → 파일럿 선택, 클리어 → R → 1스테이지 재시작도 화면으로 확인했다. [플레이 기록](Logs/ReleaseInput/Preview-Seo/run.json) · [재시작 캡처](Logs/ReleaseInput/Preview-Seo/10-restart.png) · [46프레임 발췌 영상](qa/previews/Brasswind-patrol.webp)
- **실패·보류** — 처음 사용한 AudioRenderer는 테스트 프레임의 샘플 수가 0이었다. [진단 로그](Logs/MixDiagnostic-PlayMode.log) 확인 후 게임의 AudioListener 출력을 측정했다. 스피커로 들리는 음량과 음색은 검증 안 됨.
- **내가 아침에 직접 해야 할 일** — 게임의 소리를 확인하려면 출격 후 Z를 누른다. 제목 화면과 스테이지 배경음악 슬롯은 비어 있다.

## 증기 입자 검수

- **한 일** — 첫 보스의 굴뚝과 피격된 기체의 엔진에서 증기가 흩어지도록 했다. 정상 기체와 다른 두 보스는 증기를 내지 않는다. 파일럿과 보스 프리팹의 Steam vent에서 위치와 흐르는 방향을, Steam 머티리얼에서 이미지를 교체할 수 있다.
- **검증 결과** — [기관차 전투 화면](qa/screenshots/player-tests/04-boss.png)에 굴뚝에서 퍼지는 입자가 보인다. 피격 전 0개, 피격 후 생성, 새 게임 시작 후 0개를 확인했다. [신규 씬 생성](Logs/Steam-FreshScene.log), 수정 후 [컴파일](Logs/SteamFix-Compile.log), [EditMode 28개](Logs/SteamFix-EditMode.xml), [PlayMode 3개](Logs/SteamFix-PlayMode.xml), [Windows 테스트 2개](Logs/SteamFix-PlayerTests.xml), [Windows 빌드](Logs/SteamFix-Build.log) 통과.
- **실패·보류** — 첫 컴파일에서 EmitParams의 회전 속성 이름이 잘못되어 수정했다. 첫 입자 테스트가 0개를 반환해 [Unity 상태별 실험](Logs/Steam-Probe.log)으로 재현했다. 정지된 시스템을 처음 방출할 때 초기화한 뒤 다시 통과했다.
- **내가 아침에 직접 해야 할 일** — 첫 보스 굴뚝 위나 피격 뒤 기체 꼬리 쪽에서 확인할 수 있다.

## 초상화 검수

- **한 일** — 미나의 얼굴 방향·턱선·헤드셋·구조대 표식을 해린의 고글·비행복과 구분했다. 정상·손상 1·손상 2 초상화 6장은 도형을 가로세로 3배로 그려 투명 경계를 부드럽게 축소했다. 피격 단계가 오르면 초상화 바깥 계기 눈금에 황동색과 주홍색 표시가 더해진다.
- **검증 결과** — [선택 화면](qa/screenshots/player-tests/01-pilot-select.png)과 [피격 HUD](qa/screenshots/player-tests/11-damage-2.png)에서 확인했다. [신규 씬 생성](Logs/Portraits-FreshScene.log), [컴파일](Logs/Portraits-Compile.log), [EditMode 27개](Logs/Portraits-EditMode.xml), [PlayMode 3개](Logs/Portraits-PlayMode.xml), [Windows 테스트 2개](Logs/Portraits-PlayerTests.xml), [Windows 빌드](Logs/Portraits-Build.log) 통과.
- **실패·보류** — 플레이어의 물리 키보드와 실제 스피커 감상은 검증 안 됨.
- **내가 아침에 직접 해야 할 일** — 선택 화면에서 1과 2를 눌러 각 파일럿을 확인할 수 있다.

## 축소 화면과 장소별 배경

- **한 일** — 반복되던 건물과 배에 시계가 달린 역, 급수탑, 열차, 반대 방향으로 선 기중기, 수리 도크, 기선, 용광로를 그렸다. 전투 영역 아래에 배치했다.
- **검증 결과** — 960×540 실제 Windows 프레임에서 기체·보스를 한 프레임 숨긴 뒤 같은 배경과 대조했다. 바운딩 박스에서 한 색상 채널이 32/255 이상 달라진 픽셀은 해린 34.3%, 미나 43.6%, 세 보스 30.1~32.7%였다. 19장 캡처에서 오류 재질 색상과 화면 여백도 검사했다. [축소 화면 시험](Logs/LandmarkSmall-PlayerTests.xml), [표준 Windows 시험](Logs/Landmarks-PlayerTests.xml), [신규 씬 생성](Logs/Landmarks-FreshScene.log), [컴파일](Logs/Landmarks-Compile.log), [EditMode](Logs/Landmarks-EditMode.xml), [PlayMode](Logs/Landmarks-PlayMode.xml), [Windows 빌드](Logs/Landmarks-Build.log) 통과.
- **실패·보류** — 실루엣 수치는 해당 5개 장면의 측정값이다. 다른 창 크기와 장시간 진행의 결과는 야간 보고서에 누적한다.
- **내가 아침에 직접 해야 할 일** — [1스테이지](qa/screenshots/player-tests/03-flight.png), [2스테이지](qa/screenshots/player-tests/04-boss-2.png), [3스테이지](qa/screenshots/player-tests/04-boss-3.png)에서 배경을 비교할 수 있다.

## 무기 연출과 일반 Windows 키 입력

- **한 일** — 기체 앞의 포구에 차지 표시를 붙이고 쌍포 발사 위치를 두 총열에 맞췄다. 해린의 보호막은 동심 호, 미나의 충격파는 방사형으로 그렸다. 폭탄 섬광이 기체 위치에서 발생하며 전투 전환과 재시작 때 무기 이펙트를 초기화한다. 그림은 파일럿 데이터의 Charge Field와 Bomb Field에서 교체한다.
- **검증 결과** — [새 씬 생성](Logs/WeaponFields-FreshScene.log), [컴파일](Logs/WeaponDisplay-Compile.log), [EditMode 27개](Logs/WeaponDisplay-EditMode.xml), [PlayMode 3개](Logs/WeaponDisplay-PlayMode.xml), [Windows 테스트 2개](Logs/WeaponDisplay-PlayerTests.xml), [Windows 빌드](Logs/WeaponDisplay-Build.log) 통과. [충전 화면](qa/screenshots/player-tests/12-charge-1.png)과 [미나 폭탄](qa/screenshots/player-tests/10-bomb-seo.png)을 캡처했다. 야간 검수는 일반 게임과 창 크기 저장 설정을 분리하고, 표준 증거 캡처는 1280×720으로 다시 맞춘다.
- **일반 실행 검수** — 보스 동작 빌드에서 별도 Windows 데스크톱의 게임 창에 직접 키 메시지를 보내고 화면 픽셀을 읽었다. 실제 선택·출격·일시정지·전투를 거쳐 [해린 3스테이지 클리어](Logs/ReleaseInput/Yun-02/09-clear.png), [미나 3스테이지 클리어](Logs/ReleaseInput/Seo-01/09-clear.png)를 확인했다.
- **실패·보류** — 첫 화면 인식 자동 플레이는 2스테이지에서 게임오버였다. 일반 실행 파일은 그대로 두고 화면 인식기의 웨이브 회피 입력을 수정해 두 파일럿으로 완주했다. 이후 일반 키 입력과 야간 검수를 마쳤으며 결과는 맨 위에 있다.
- **내가 아침에 직접 해야 할 일** — X를 길게 눌러 포구의 충전 표시를 확인하고, C로 두 파일럿의 다른 폭탄 효과를 볼 수 있다.

## 보스 동작 검수

- **한 일** — 뜬 채로 멈춰 보이던 기관차에 하부 추진기 2개와 회전 연결봉을 그렸다. 항만 보스는 꼬리와 가슴지느러미가 서로 다른 위상으로 움직이고, 주조소 보스는 천문 고리가 회전한다. 보스마다 여섯 자세가 있으며, 인스펙터의 **Flight Frames**, **Frames Per Second**에서 그림과 속도를 바꿀 수 있다.
- **검증 결과** — [EditMode 25개](Logs/BossMotion-EditMode.xml), [PlayMode 3개](Logs/BossMotion-PlayMode.xml), [Windows 테스트 2개](Logs/BossMotion-PlayerTests.xml) 통과. 세 보스 각각의 6프레임 순환과 풀 재사용 시 첫 자세 복귀를 확인했다. [신규 씬 생성](Logs/BossMotion-FreshScene.log)과 [Windows 빌드](Logs/BossMotion-Build.log)도 통과했다.
- **실패·보류** — 이후 완료한 화면 크기별 검수는 맨 위 결과표에 있다.
- **내가 아침에 직접 해야 할 일** — 파일럿을 출격시켜 보스 앞에서 움직임을 볼 수 있다.

## 장시간 화면 검수

- **한 일** — 12월 2일 아침 기준 시각을 한국 시간 07:00으로 정했다. Windows 테스트 플레이어에서 창 크기를 바꿔 두 파일럿 완주와 피격·재시작을 검사한다. 창 크기별 대표 화면 16장을 저장하고 여백의 실제 픽셀을 확인한다. 반복 도구는 프로젝트 안의 별도 복사본에서 실행하며, 사용자의 데스크톱을 전환하지 않는다.
- **검증 결과** — [1024×768 Windows 테스트 2개](Logs/OvernightChecks-PlayerTests.xml)와 해당 크기의 [캡처](Logs/OvernightPreflight/1024x768)를 확인했다. [컴파일](Logs/OvernightChecks-Compile.log), [EditMode 22개](Logs/OvernightChecks-EditMode.xml), [PlayMode 3개](Logs/OvernightChecks-PlayMode.xml) 통과.
- **실패·보류** — 07:00까지의 누적 결과는 아직 검증 안 됨. 실행 중 상태는 [상태 파일](Logs/Overnight/status.json), 회차별 XML·캡처는 [야간 로그](Logs/Overnight)에 기록한다.
- **내가 아침에 직접 해야 할 일** — 게임 실행에 야간 검수 도구가 필요하지 않다. 결과 확인은 위 상태 파일에서 할 수 있다.

## 배경 검수 · 천체와 하단 키 안내

- **한 일** — 원경의 반복 폭을 화면 두 장으로 늘려 한 화면 양쪽에 같은 태양이 뜨던 문제를 수정했다. 이미지 종횡비와 피벗을 반영해 3개 레이어를 이어 붙인다. 하단 키 안내를 안쪽으로 이동했다.
- **검증 결과** — 표준·광폭·좁은 교체 이미지의 어긋난 피벗 각각에 대해 100회 이동하며 빈틈과 좌우 경계를 확인했다. [컴파일](Logs/Panorama-Compile.log), [EditMode 22개](Logs/Panorama-EditMode.xml), [PlayMode 3개](Logs/Panorama-PlayMode.xml), [Windows 테스트 2개](Logs/Panorama-PlayerTests.xml), [신규 씬 생성](Logs/Panorama-FreshScene.log), [Windows 빌드](Logs/Panorama-Build.log) 통과. [같은 항만 보스전](qa/screenshots/player-tests/04-boss-2.png)에서 오른쪽 중복 태양이 사라지고 개발 빌드 표식 앞에 여백이 생긴 것을 확인했다.
- **실패·보류** — 검증은 자동 입력으로 진행했다. 사용자의 물리 키보드·스피커는 검증 안 됨.
- **내가 아침에 직접 해야 할 일** — 일반 실행 파일을 열면 수정한 배경과 HUD가 표시된다.

## 아트 검수 · 기체, 인물, 보스와 배경

- **한 일** — 두 기체의 날개와 추진부를 단발 매형기와 쌍동 구조기로 그렸다. 두 파일럿의 초상화·피격 상태, 철도 보스의 연결봉, 항만 보스의 비늘, 주조소 보스의 천문 고리를 제작했다. 세 지역에는 철교·기와지붕, 항만 기중기·돛배, 주조로·관측탑을 각각 배치했다. 이후 사용자가 바꾼 슬롯을 보호하기 위해 깨끗한 사본에서 C#으로 29장 PNG를 생성한 뒤 원본과 이름이 일치하는 파일만 반영했다.
- **검증 결과** — [신규 씬 생성](Logs/GeometryFresh-Scene.log), [EditMode 19개](Logs/Geometry-EditMode.xml), [PlayMode 3개](Logs/Geometry-PlayMode.xml), [Windows 테스트 2개](Logs/Geometry-PlayerTests.xml), [Windows 빌드](Logs/Geometry-Build.log) 통과. [조종사](qa/screenshots/player-tests/01-pilot-select.png), [철도](qa/screenshots/player-tests/04-boss.png), [항만](qa/screenshots/player-tests/04-boss-2.png), [주조소](qa/screenshots/player-tests/04-boss-3.png) 실전 화면을 저장했다.
- **실패·보류** — 항만 보스전 캡처에서 배경 타일 양 끝에 태양이 동시에 보였다. Windows 개발 빌드 표식과 하단 키 안내도 일부 겹친다. 다음 검수에서 수정한다.
- **내가 아침에 직접 해야 할 일** — 상단 Windows 실행 파일에서 두 번째 기체까지 선택해 볼 수 있다.

## 최종 확인 · 황동 기계 나비와 출시 빌드

- **한 일** — 사인파 적에 FieraRyan의 CC0 황동 기계 나비 PNG 9장을 적용했다. 다른 이동 패턴과 보스, 두 파일럿은 기존 아트를 사용한다. 애니메이션은 적을 풀에서 다시 꺼낼 때 첫 프레임부터 시작한다. 교체하려면 `Enemy_Sine.asset`의 **Sprite**와 **Flight Frames**를 지정한다. 정지 이미지 하나만 쓰려면 Flight Frames 크기를 0으로 둔다.
- **검증 결과** — 컴파일과 [EditMode 19개](Logs/FinalArt-EditMode.xml), [PlayMode 3개](Logs/FinalArt-PlayMode.xml), [Windows 테스트 플레이어 2개](Logs/FinalArt-PlayerTests.xml)가 통과했다. [새 씬 생성 로그](Logs/FinalArtFresh-Scene.log)에서 생성기를 확인했고, [전투 화면](qa/screenshots/player-tests/03-flight.png)에서 날개를 편 적과 접은 적을 확인했다. [Windows x64 실행 파일](Builds/Windows/Brasswind.exe)은 별도 백그라운드 데스크톱에서 창 모드로 8초간 실행되어 [입력 모듈과 어셈블리 초기화](Logs/FinalArt-WindowedLaunch.log)를 확인했다.
- **실패·보류** — 최초 릴리스 기동 확인 명령이 batchmode 로그에서 다른 키워드를 기대해 실패를 보고했다. 실제 초기화 로그를 확인하고 일반 창 모드로 재검증했다. 물리 키보드와 스피커 청취는 검증 안 됨.
- **내가 아침에 직접 해야 할 일** — 맨 위 실행 파일에서 파일럿을 골라 출격한다.

## 재검수 · 1단계 이동

- **한 일** — 기체 중심에 고정 여백을 두던 이동 제한을 현재 스프라이트의 렌더링 경계에 맞췄다. 화면 모서리와 보스 HUD 아래까지 기체 전체가 보인다.
- **검증 결과** — 수정 전 두 파일럿의 오른쪽 끝이 플레이 영역 10.667을 넘어 11.304까지 나갔다. 같은 프리팹으로 수정 후 네 모서리를 모두 검사했다. batchmode 컴파일과 EditMode 18개가 통과했다. [결과 XML](Logs/Recheck01-EditMode.xml)
- **실패·보류** — 수정 전 재현 테스트에서 2건 실패했고 수정 후 모두 통과했다.
- **내가 아침에 직접 해야 할 일** — 추가 설정 없이 플레이하면 된다.

## 재검수 · 손상 표시와 Windows 빌드

- **한 일** — 비행 스프라이트와 전투 HUD 초상화가 동일한 피격 횟수를 사용한다. 두 슬롯 모두 인스펙터에서 교체할 수 있다. 캐릭터에는 프로젝트의 도형 이미지를 유지했다.
- **검증 결과** — 실전 피격으로 두 손상 단계를 거쳐 게임오버가 되고, 재시작 때 정상 기체로 돌아오는 경로를 검사했다. 에디터에서 시작 스테이지 3을 설정해 Eclipse Foundry로 진입하는 것도 확인했다. [손상 1 화면](qa/screenshots/player-tests/11-damage-1.png) · [손상 2 화면](qa/screenshots/player-tests/11-damage-2.png)
- **빌드** — [EditMode 18개](Logs/Recheck10-EditMode.xml), [PlayMode 3개](Logs/Recheck10-PlayMode.xml), [Windows 테스트 플레이어 2개](Logs/Recheck10-PlayerTests.xml)가 통과했다. 두 파일럿 모두 3스테이지를 클리어했고, 씬 생성 메뉴의 배치 진입점과 Windows x64 일반 빌드도 재실행했다.
- **실패·보류** — 자동 플레이 입력으로 검사했다. 실물 키보드와 실제 스피커 청취는 검증 안 됨.
- **내가 아침에 직접 해야 할 일** — 맨 위의 Windows 실행 파일을 연다.

## 최종 빌드 및 검증

- **한 일** — Windows x64 빌드, 원본 도형 그래픽, 각각 다른 무기를 쓰는 성인 파일럿 두 명, 3개 스테이지를 준비했다. 정지 사격 적이 정지 지점에 도착하기 전에 발사하던 문제를 수정했다. 마지막 보스가 쓰러진 뒤에도 폭발 애니메이션이 끝나도록 했으며, 같은 프레임에 받은 피격과 적 처치 점수를 모두 반영한다.
- **검증 결과** — 두 파일럿 모두 실제 Unity 씬과 Windows 테스트 플레이어에서 이동·발사·차지·폭탄 입력으로 3스테이지를 클리어했다. 재검수 빌드에서 Yun Haerin은 19,725점, Seo Mina는 20,150점을 기록했고 두 파일럿 모두 목숨 3개로 완주했다. 입력 없이 진행한 별도 테스트는 목숨 3개 소진, 게임오버, 재시작 시 점수·목숨·폭탄 초기화, 일시정지와 선택 화면 복귀를 확인했다. 자동 플레이는 게임의 입력 경로에 `FlightInput`을 전달했다.
- **생성 검증** — 기존 씬에서 빌드 메뉴를 재실행했고, 씬·프리팹·스테이지 에셋 없이 별도 복사본에서 새로 생성했다. 둘 다 통과했다. 최종 컴파일 및 테스트 로그는 [Logs](Logs)에 있다.
- **화면 증거** — [선택](qa/screenshots/player-tests/01-pilot-select.png), [전투](qa/screenshots/player-tests/03-flight.png), [보스](qa/screenshots/player-tests/04-boss.png), [폭탄](qa/screenshots/player-tests/10-bomb.png), [게임오버](qa/screenshots/player-tests/06-game-over.png), [클리어](qa/screenshots/player-tests/09-clear.png). Windows 테스트 플레이어 화면이라 우측 하단에 Development Build 표기가 있다.
- **실패·보류** — QA 중 스크린샷 API가 초기 모듈 구성에 없어 컴파일이 한 차례 실패했다. 프레임 버퍼 읽기로 바꾸고 최종 테스트를 통과했다. 릴리스 빌드는 백그라운드에서 6.5초 동안 실행되어 초기화 로그를 남겼다. 실물 키보드 입력과 소리의 청취 검수는 검증 안 됨. 화면 캡처에서 마지막 폭발이 남던 현상은 보정 뒤 다시 캡처해 해소를 확인했다.
- **내가 아침에 직접 해야 할 일** — Windows 실행 파일을 열어 플레이한다. 아트·사운드 교체는 아래 슬롯이 필요할 때만 한다.

## 교체용 에셋

| 용도 | 권장 위치와 파일명 | Unity 설정 |
|---|---|---|
| 출격 장면 | 교체용 폴더의 가로형 PNG. 기본 그림은 `Assets/DepartureArt/HanRiverLeap.png`와 `HarborDescent.png`이고 각 1672×941 | Texture Type Default, 약 16:9. Pilot 에셋의 Departure Art에 연결하고 Info On Right로 글 위치를 고른다. |
| 파일럿 비행 스프라이트 | `Assets/ThirdParty/CustomPilots/{Yun,Seo}/pilot_<id>_flight_<normal/damage_01/damage_02>.png` · 400×312 투명 PNG. 추가 자세는 `_pose_1`, `_pose_2` 접미사 | Sprite (2D and UI), Single, 중앙 Pivot, 168 Pixels Per Unit, Bilinear |
| 파일럿 초상화 | 같은 폴더의 `pilot_<id>_portrait_<normal/damage_01/damage_02>.png` · 432×520 투명 PNG | Sprite (2D and UI), Single, Full Rect, 200 Pixels Per Unit, Bilinear |
| 배경 | `Assets/ThirdParty/CustomStages/stage_<01/02/03>_band_<01/02/03>.png` · 1536×864 | 왼쪽과 오른쪽 끝이 이어지는 이미지. `Stage_*`의 Background Sprites에서 원경·중경·근경 순으로 연결 |
| 적·보스·탄 | `Assets/ThirdParty/CustomCombat/` 아래에 영문 소문자와 밑줄 사용 | `Enemy_*`, `Boss_*`의 Sprite 및 Bullet 프리팹의 Friendly/Hostile Sprite에 연결 |
| 음악·효과음 | `Assets/ThirdParty/CustomAudio/` 아래의 `stage_01_music.ogg`, `pilot_yun_shot.ogg` 형식 | Stage 에셋의 Music 및 Pilot 에셋의 Shot/Charge/Bomb/Hit Sound에 연결 |

`Assets/ScriptableObjects/Pilot_Yun.asset`과 `Pilot_Seo.asset`의 **Damage Sprites**에 정상 → 손상 1 → 손상 2 순으로 넣는다. 각 단계에 Flight, Portrait, Flight Frames가 있다. 애니메이션을 교체할 때는 첫 프레임에 Flight와 같은 이미지를 넣는다. Flight만 교체하면 그 정지 자세를 표시한다. 비어 있는 Flight 또는 Portrait는 앞 단계 이미지로 표시된다. 성인 파일럿의 자체 교체용 폴더는 필요한 때 만들면 된다.

## 외부 에셋

- Kenney Sci-fi Sounds에서 CC0 효과음 8개를 가져왔다. 기본탄·차지·피격·적 폭발에 6개를 쓰며, 두 전자 폭탄음은 방울·북 폴더가 없을 때 새 씬에서 사용한다. [Kenney](https://kenney.nl/assets/sci-fi-sounds) · [라이선스 기록](Assets/ThirdParty/KenneySciFi/LICENSE_SOURCE.txt)
- Gurum Works의 무료 Joseon Asset Sampler에서 OGG 두 개를 원본 그대로 연결했다. 저작자가 개인·상업 프로젝트 이용과 수정을 허용한다. 에셋 자체의 재배포와 AI 모델 훈련은 금지한다. [저작자와 라이선스](https://gurumworks.itch.io/joseon-asset-sampler) · [ZIP 경로와 사용 파일](Assets/ThirdParty/GurumJoseon/LICENSE_SOURCE.txt)
- [OpenGameArt 2D Plane Shooter Side Scrolling Game](https://opengameart.org/content/2d-plane-shooter-side-scrolling-game)의 CC0 폭발 프레임 8장을 연결했다. [출처 및 라이선스 기록](Assets/ThirdParty/OGAPlaneExplosion/LICENSE_SOURCE.txt)
- [FieraRyan의 Steampunk Mechanical Butterflies](https://fieraryan.itch.io/steampunk-mechanical-butterflies)에서 CC0 1.0을 확인했다. 무료 그래픽 ZIP의 2번 나비에서 3프레임마다 PNG를 추출해 12fps로 재생한다. [출처 및 파일 기록](Assets/ThirdParty/FieraRyanButterfly/LICENSE_SOURCE.txt)
- Kenney의 Particle Pack에서 원본 PNG 한 장을 가져와 회색 밝기를 알파로 가져오는 임포트 설정을 적용했다. 저작자가 올린 두 페이지에서 CC0를 확인했다. [Kenney](https://kenney.nl/assets/particle-pack) · [OpenGameArt](https://opengameart.org/content/particle-pack-80-sprites) · [출처 및 라이선스 기록](Assets/ThirdParty/KenneyParticles/LICENSE_SOURCE.txt)
- **확인 필요** — 외부의 측면 한옥·산업 도시 배경을 새로 가져올 경우에는 개별 파일의 이용 조건과 반복 경계를 확인해야 한다. 현재 파일럿 전신·초상화와 보스·3층 배경에는 프로젝트에서 그린 스프라이트를 쓴다. 검토한 Joseon 배경은 등각 시점이고, 무료 16×16 비행선 타일은 풍선과 선체 조립용이다. [Joseon Sampler](https://gurumworks.itch.io/joseon-asset-sampler) · [Sky Islands and Airship](https://reodesuxz.itch.io/free-pixel-platformer-sky-islands-and-airship-tileset-16x16) · [OpenGameArt의 등각 스팀펑크 탑](https://opengameart.org/content/steampunk-archer-tower-medieval-series)

## 환경 및 판단

- 상위 폴더의 기존 Unity 프로젝트와 분리해 `BrasswindShooter` Git 저장소를 생성했다.
- 설치된 Unity 6000.3.27f1의 2D 기본 편집 설정과 내장 렌더러를 사용했다. Windows에서 명령줄 컴파일이 가능했다.
- 스테이지 작업은 처음부터 1회차씩 컴파일·EditMode 테스트·커밋을 마친 뒤 진행했다. 프로젝트에 자체 제작 C#과 원본 도형 리소스를 사용했다. CC0 다운로드 ZIP에서는 명시한 Ogg와 PNG만 추출했다.
- 프로토타입 이름은 **Brasswind Yard Patrol**로 정했다. 첫 파일럿은 좁은 부채꼴과 관통 차지 및 긴 보호 시간, 두 번째는 넓은 부채꼴과 산탄 차지 및 높은 폭탄 피해를 갖는다.
- 기본 조작을 단순하게 유지하기 위해 `Z` 한 키로 기본탄과 보조탄을 함께 발사한다. 풀 차지까지 채웠을 때만 `X`를 떼어 차지 공격을 낼 수 있다.

## 다시 검증하기

프로젝트 루트에서 아래 명령을 실행한다. 야간 화면 검수에는 이 PC에 설치된 Python, pywin32, Pillow, NumPy를 사용했다. 게임을 실행할 때는 필요하지 않다.

```powershell
./Tools/Verify-Unity.ps1 -Stage Local -Mode Compile
./Tools/Verify-Unity.ps1 -Stage Local -Mode EditMode
./Tools/Verify-Unity.ps1 -Stage Local -Mode PlayMode
./Tools/Verify-Unity.ps1 -Stage Local -Mode PlayerTests
./Tools/Verify-Unity.ps1 -Stage Local -Mode Scene
./Tools/Verify-Unity.ps1 -Stage Local -Mode Build
```

## 단계별 작업 기록

## 단계 01

- 한 일 — 방향키/WASD 입력, 대각선 속도 보정, 화면 경계 제한, Z 기본 샷과 발사 간격을 구현했다.
- 검증 결과 — Unity batchmode 컴파일 통과, EditMode 테스트 2개 통과. 로그는 Logs/에 있다.
- 실패·보류 — 당시에는 개별 기능까지 검사했다. 완성 씬의 통합 결과는 위에 기록했다.
- 내가 아침에 직접 해야 할 일 — 없음.

## 단계 02

- 한 일 — 부채꼴 보조탄, X 충전 후 발사, C 폭탄과 적탄 제거를 구현했다. 적 피해는 적 추가 단계에서 연결한다.
- 검증 결과 — Unity batchmode 컴파일 통과, EditMode 테스트 3개 통과. 로그는 Logs/에 있다.
- 실패·보류 — 당시에는 개별 기능까지 검사했다. 완성 씬의 통합 결과는 위에 기록했다.
- 내가 아침에 직접 해야 할 일 — 없음.

## 단계 03

- 한 일 — 세 배경 레이어를 서로 다른 속도로 움직이고, 두 타일을 이어 반복하도록 구현했다.
- 검증 결과 — Unity batchmode 컴파일 통과, EditMode 테스트 4개 통과. 로그는 Logs/에 있다.
- 실패·보류 — 당시에는 개별 기능까지 검사했다. 완성 씬의 통합 결과는 위에 기록했다.
- 내가 아침에 직접 해야 할 일 — 없음.

## 단계 04

- 한 일 — 직선·사인파·정지 후 사격 적과 플레이어 위치 기반 조준탄을 구현했다. 폭탄을 적 체력에 연결했다.
- 검증 결과 — Unity batchmode 컴파일 통과, EditMode 테스트 7개 통과. 로그는 Logs/에 있다.
- 실패·보류 — 당시에는 개별 기능까지 검사했다. 완성 씬의 통합 결과는 위에 기록했다.
- 내가 아침에 직접 해야 할 일 — 없음.

## 단계 05

- 한 일 — 탄·적·입자 이펙트의 재사용 풀과 적 처치 이펙트 진입점을 구현했다.
- 검증 결과 — Unity batchmode 컴파일 통과, EditMode 테스트 8개 통과. 로그는 Logs/에 있다.
- 실패·보류 — 당시에는 개별 기능까지 검사했다. 완성 씬의 통합 결과는 위에 기록했다.
- 내가 아침에 직접 해야 할 일 — 없음.

## 단계 06

- 한 일 — 탄과 기체의 상대 이동 충돌, 관통탄 중복 피해 방지, 피격 점멸, 무적시간, 목숨, 적 처치 점수를 구현했다.
- 검증 결과 — Unity batchmode 컴파일 통과, EditMode 테스트 10개 통과. 로그는 Logs/에 있다.
- 실패·보류 — 당시에는 개별 기능까지 검사했다. 완성 씬의 통합 결과는 위에 기록했다.
- 내가 아침에 직접 해야 할 일 — 없음.

## 단계 07

- 한 일 — ScriptableObject 웨이브에 등장 시간과 위치를 지정하고 같은 시간의 편대를 누락 없이 소환하도록 구현했다.
- 검증 결과 — Unity batchmode 컴파일 통과, EditMode 테스트 11개 통과. 로그는 Logs/에 있다.
- 실패·보류 — 당시에는 개별 기능까지 검사했다. 완성 씬의 통합 결과는 위에 기록했다.
- 내가 아침에 직접 해야 할 일 — 없음.

## 단계 08

- 한 일 — 보스 체력·탄속·패턴 속도를 조절하는 데이터를 추가하고, 세 체력 구간에 각각 다른 탄막을 구현했다.
- 검증 결과 — Unity batchmode 컴파일 통과, EditMode 테스트 12개 통과. 로그는 Logs/에 있다.
- 실패·보류 — 당시에는 개별 기능까지 검사했다. 완성 씬의 통합 결과는 위에 기록했다.
- 내가 아침에 직접 해야 할 일 — 없음.

## 단계 09

- 한 일 — 스테이지 에셋 형식과 웨이브→보스→다음 스테이지 흐름, 마지막 클리어 상태, 에디터 시작 스테이지 설정을 구현했다. 실제 세 에셋은 씬 생성기에서 연결한다.
- 검증 결과 — Unity batchmode 컴파일 통과, EditMode 테스트 13개 통과. 로그는 Logs/에 있다.
- 실패·보류 — 당시에는 개별 기능까지 검사했다. 완성 씬의 통합 결과는 위에 기록했다.
- 내가 아침에 직접 해야 할 일 — 없음.

## 단계 10

- 한 일 — 성인 파일럿 선택 흐름과 기체·초상화의 정상/손상 1/손상 2 슬롯, 무기와 사운드 교체용 필드를 연결했다.
- 검증 결과 — Unity batchmode 컴파일 통과, EditMode 테스트 14개 통과. 로그는 Logs/에 있다.
- 실패·보류 — 당시에는 개별 기능까지 검사했다. 완성 씬의 통합 결과는 위에 기록했다.
- 내가 아침에 직접 해야 할 일 — 없음.

## 단계 11

- 한 일 — 선택·HUD·일시정지·게임오버·재시작·클리어 UI와 한 번 클릭으로 프리팹·데이터·씬을 생성하는 메뉴를 추가했다. 첫 씬 생성과 두 파일럿·세 스테이지 연결을 확인했다.
- 검증 결과 — Unity batchmode 컴파일 통과, EditMode 테스트 16개 통과. 로그는 Logs/에 있다.
- 실패·보류 — 당시에는 개별 기능까지 검사했다. 완성 씬의 통합 결과는 위에 기록했다.
- 내가 아침에 직접 해야 할 일 — 없음.
