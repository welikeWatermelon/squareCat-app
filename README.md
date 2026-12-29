# squareCat-app

길에서 만난 고양이를 찍으면 **네모냥이**가 되어 내 공원을 걸어 다니는 iOS 앱. Unity 6.7 LTS, C#.
서버는 [squareCat-server](https://github.com/welikeWatermelon/squareCat-server)에 있다.

첫 출시 기능의 코드가 모두 들어 있다: 촬영·사진첩, 누끼, 이름·위치 저장, 입양하기, 네모네모빔, 공원. 기능별 계획은 [`docs/plan.md`](docs/plan.md)에 있다.

> **아직 Unity 에디터와 아이폰에서 실행해 보지 않았다.** `Core` 테스트와 Unity API 컴파일까지만 확인했다. 고양이 몸과 화면 모양은 디자인이 나오기 전의 임시 모습이다.

## 처음 한 번: Unity 프로젝트 설정 채우기

`ProjectSettings`와 `Packages`는 Unity가 만들어 주는 파일이라 아직 저장소에 없다. 모두 내 Windows 컴퓨터에서 한다.

1. Unity Hub에서 **Unity 6.7 LTS**와 **iOS Build Support** 모듈을 설치한다.
2. Hub의 New project에서 **Universal 3D** 템플릿, 이름 `squareCat-template`, 위치 `C:\projects`로 만들고 **Use Unity CLI**를 체크한다. 에디터가 다 열리면 닫는다.
3. PowerShell에서 설정만 가져온다.

   ```powershell
   cd C:\projects\squareCat-app
   Copy-Item ..\squareCat-template\ProjectSettings, ..\squareCat-template\Packages . -Recurse
   Copy-Item ..\squareCat-template\Assets\Settings, ..\squareCat-template\Assets\Settings.meta, ..\squareCat-template\Assets\InputSystem_Actions* Assets -Recurse
   ```

4. Hub의 Add → Add project from disk에서 `C:\projects\squareCat-app`을 연다.
5. 잘 열리면 새로 생긴 `ProjectSettings`, `Packages`, `.meta` 파일을 커밋한다. `squareCat-template` 폴더는 지워도 된다.

## 실행

1. 에디터 위쪽 메뉴에서 **네모냥이 → 앱 장면 만들기**를 누른다. 장면, 설정 파일, 아이폰 권한 문구가 만들어진다.
2. Game 창의 화면 비율을 세로(예: 1170x2532)로 바꾸고 **Play(▶)** 를 누른다.
3. **고양이 찍기 → 사진첩**에서 컴퓨터의 고양이 사진을 고르고 저장 → 입양하기를 눌러 본다.

서버 주소가 비어 있으면 **연습 모드**로 돈다. 얼굴을 간단한 코드로 그리므로 서버와 Gemini 키 없이 전체 흐름을 볼 수 있다.

### 서버와 연결하기

1. [squareCat-server](https://github.com/welikeWatermelon/squareCat-server)를 README대로 내 컴퓨터에서 켠다.
2. 에디터에서 `Assets/SquareCat/Generated/AppConfig`를 누르고 **Server Url**에 `http://localhost:8000`을 적는다.

### 에디터와 아이폰이 다른 점

| 기능 | 에디터 | 아이폰 |
|---|---|---|
| 촬영 | 웹캠이 있으면 웹캠 | 뒤쪽 카메라 |
| 사진첩 | 파일 고르기 창 | iOS 사진 고르기 창 |
| 누끼 | 가운데를 동그랗게 오린다 | Apple Vision이 고양이를 찾는다 (iOS 17 이상, 시뮬레이터에서는 안 된다) |
| 지금 위치 | 항상 서울시청 | GPS |

## 테스트

| 무엇 | 어디서 |
|---|---|
| `Core` 규칙 | PowerShell에서 `dotnet test CoreTests/SquareCat.Core.Tests.csproj` (.NET 8 SDK 이상, Unity 없이 된다) |
| 전체 | 에디터의 Window → General → Test Runner에서 EditMode, PlayMode를 Run All |

## 구조

```
Assets/SquareCat/
├── Core/       순수 C# 규칙 (Cats, Park, Photos, Collection, Adoption, Beam, Texts)
├── Runtime/    화면과 폰 기능 (App, Ui, Park, Cats, Capture, Location, Adoption)
├── Editor/     에디터 메뉴, 아이폰 빌드 설정
├── Plugins/    아이폰 네이티브 코드 (사진첩, 누끼)
└── Tests/      EditMode, PlayMode
CoreTests/      Unity 없이 Core를 테스트하는 .NET 프로젝트
```

시작점은 `Runtime/App/AppController.cs`이다. 여기서 모든 것을 만들어 연결하고 화면을 바꾼다.

| 바꿀 것 | 볼 곳 |
|---|---|
| 화면 글자 | `Core/Texts.cs` |
| 화면 색과 크기 | `Runtime/Ui/App.uss` 맨 위의 변수 |
| 네모네모빔 순서와 움직임 | `Core/Beam/BeamShow.cs` |
| 네모네모빔 색 | `Runtime/Adoption/BeamStageView.cs` |
| 몸 크기, 체형 | `Core/Cats/CatBody.cs` |
| 걷기, 터치, 떨어지는 동작 | `Core/Cats/CatPose.cs` |
| 돌아다니는 규칙 | `Core/Park/ParkSimulation.cs` |
| 귀, 얼굴 폭, 악세사리 | `Core/Cats/CatLook.cs` |
| 공원 모습 | `Runtime/Park/ParkScenery.cs` |
| 저장하는 내용 | `Core/Collection/CatRecord.cs` |

코드 규칙은 [`docs/conventions.md`](docs/conventions.md)에 있다.
글꼴은 [Gothic A1](https://fonts.google.com/specimen/Gothic+A1)이고 SIL Open Font License로 쓴다(`Runtime/Ui/Fonts/OFL.txt`).
