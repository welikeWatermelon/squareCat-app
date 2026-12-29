# squareCat-app

길에서 만난 고양이를 찍으면 **네모냥이**가 되어 내 공원을 걸어 다니는 iOS 앱. Unity 6.7 LTS, C#.
서버는 [squareCat-server](https://github.com/welikeWatermelon/squareCat-server)에 있다.

지금은 **공원 실험**까지 되어 있다. 임시 몸의 고양이들이 돌아다니고, 누르면 반응하고, 칠·체형·악세사리를 바꿀 수 있다. 촬영과 서버 연결은 아직 없다.

> Unity 에디터에서는 아직 실행해 보지 않았다. `Core` 테스트와 Unity API 컴파일까지만 확인했다.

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

1. 에디터 위쪽 메뉴에서 **네모냥이 → 실험 공원 만들기**를 누른다.
2. **Play(▶)** 를 누른다. 고양이를 누르면 반응하고, 아래 버튼으로 칠·체형·악세사리를 바꾼다.

## 테스트

| 무엇 | 어디서 |
|---|---|
| `Core` 규칙 | PowerShell에서 `dotnet test CoreTests/SquareCat.Core.Tests.csproj` (.NET 8 SDK 이상, Unity 없이 된다) |
| 전체 | 에디터의 Window → General → Test Runner에서 EditMode, PlayMode를 Run All |

## 구조

```
Assets/SquareCat/
├── Core/       순수 C# 규칙 (Cats: 몸·칠·자세, Park: 이동)
├── Runtime/    화면과 입력 (Cats, Park, Input)
├── Editor/     에디터 메뉴
└── Tests/      EditMode, PlayMode
CoreTests/      Unity 없이 Core를 테스트하는 .NET 프로젝트
```

| 바꿀 것 | 볼 곳 |
|---|---|
| 몸 크기, 체형 | `Core/Cats/CatBody.cs` |
| 걷기, 터치 반응 동작 | `Core/Cats/CatPose.cs` |
| 돌아다니는 규칙 | `Core/Park/ParkSimulation.cs` |
| 귀, 얼굴 폭, 악세사리 | `Core/Cats/CatLook.cs` |
| 텍스처 칸 배치 | `Core/Cats/PaintAtlas.cs` |
| 공원 모습 | `Runtime/Park/ParkScenery.cs` |

코드 규칙은 [`docs/conventions.md`](docs/conventions.md)에 있다.
