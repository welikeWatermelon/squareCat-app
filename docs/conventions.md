# 앱 컨벤션

직접 만든 규칙이 아니라 Unity와 Microsoft의 가이드를 따른다.
가이드와 다르게 정한 것은 이유를 함께 적는다.

## 1. 폴더와 파일

- 우리가 만든 것은 모두 `Assets/SquareCat/`에 둔다. 외부 에셋이 `Assets/`에 섞여도 구분된다.
- 그 안은 어셈블리로 먼저 나누고, 다음에 기능(`Cats`, `Park`, `Capture`, `Adoption` …)으로 나눈다.

| 어셈블리 | 하는 일 | 쓸 수 있는 것 |
|---|---|---|
| `Core` | 규칙과 계산: 이동, 자세, 칠, 저장, 빔 시간표, 화면 글자 | 순수 C#만. `UnityEngine` 금지 |
| `Runtime` | 화면, 카메라, 위치, 서버 호출 | `Core`, `UnityEngine` |
| `Editor` | 에디터 메뉴 | 위의 모두, `UnityEditor` |
| `Tests` | EditMode는 `Core`, PlayMode는 `Runtime` | - |

- 부르는 방향은 `Editor → Runtime → Core` 한쪽이다. asmdef가 거꾸로 부르는 것을 막는다.
- 파일 하나에 타입 하나. 파일 이름은 타입 이름과 같다.
- `.meta` 파일은 항상 같이 커밋한다. 빠지면 장면과 스크립트의 연결이 끊어진다.

## 2. 이름

| 대상 | 모양 | 예 |
|---|---|---|
| 타입, 메서드, 프로퍼티, public 필드, enum 값 | PascalCase | `ParkController`, `TapAt` |
| 매개변수, 지역 변수 | camelCase | `screenPoint` |
| private 필드 | `_camelCase` | `_parkSize` |
| `const`, `static readonly` | PascalCase | `ReactSeconds` |
| 메서드 | 동사로 시작 | `AddCat` |
| bool | 질문처럼 | `IsFree`, `Sees` |
| 테스트 | 결과를 문장으로 | `한_마리의_칠과_체형과_악세사리만_바뀐다` |

## 3. 코드

- `MonoBehaviour`는 얇게 둔다. 규칙은 `Core`에 두고, 화면은 그 값을 옮기기만 한다. Unity 없이 테스트할 수 있어서다.
- Inspector에 보일 값은 `public` 대신 `[SerializeField] private`로 둔다.
- 다른 오브젝트는 `Find`로 찾지 않고 넘겨받는다.
- 코드로 만든 `Material`, `Texture2D`는 만든 쪽이 `OnDestroy`나 `Dispose`에서 지운다.
- 이름으로 설명한다. 주석은 **왜** 그렇게 했는지만 적는다.
- 화면 글자는 `Core/Texts.cs`에만 적는다.
- 화면은 `AppView`, 위에 뜨는 창은 `BottomSheet`나 `Overlay`를 상속해 `Runtime/Ui`의 기능별 폴더에 만든다.
- 화면끼리 서로 부르지 않는다. 누른 것은 생성자로 받은 `Action`으로 알리고, 어디로 갈지는 `AppScreens`와 `BringFlow`가 정한다.
- 색과 크기는 C#이 아니라 `Ui/Styles`의 uss에 적는다. 색은 `Theme.uss`의 변수만 쓴다. 매 프레임 바뀌는 자리만 C#에서 정한다.
- uss 클래스 이름은 `조각__부분--상태`로 짓는다(예: `body-choice__name`, `sheet--up`).
- 폰마다 다른 기능(사진첩, 누끼, 지도, 폰 설정)은 인터페이스 뒤에 두고 에디터용 가짜를 함께 만든다. 폰이 없어도 화면을 확인할 수 있다.
- 같은 기능의 아이폰 코드와 안드로이드 코드는 똑같이 동작해야 한다. 한쪽을 고치면 다른 쪽도 확인한다.
- 기다리는 일은 `async`로 쓴다. `async void`는 이벤트에서만 쓰고, 끝났을 때 화면이 이미 닫혔는지(`IsClosed`) 확인한다.
- 시간과 무작위는 밖에서 넣는다(`deltaTime`, `seed`). 같은 입력이면 같은 결과가 나와야 테스트할 수 있다.

## 4. Git

- `main`은 항상 동작한다. `feat/...`, `fix/...` 브랜치에서 작업하고 PR로 합친다.
- 커밋은 [Conventional Commits](https://www.conventionalcommits.org/ko/v1.0.0/) 형식이다. 설명은 한국어로 쓴다.
- 그림, 3D 모델, 소리는 Git LFS로 올라간다(`.gitattributes`). 화면 아이콘과 글꼴은 작아서 그대로 넣는다.

```
feat(park): 고양이가 앉아서 쉰다
fix(cats): 체형을 바꾸면 칠이 사라지던 문제를 고친다
```

## 5. 자동으로 검사하는 것

| 규칙 | 도구 | 범위 |
|---|---|---|
| 모양, 이름 | `.editorconfig` + `dotnet format` | `Core`, EditMode 테스트 |
| 이동·자세·칠 규칙 | `dotnet test` | `Core` |
| 안드로이드 네이티브 코드 | `AndroidTests`의 Gradle 빌드, 테스트, lint | `Plugins/Android` |
| 부르는 방향 | asmdef | 전체, Unity가 컴파일할 때 |

GitHub에는 Unity 라이선스가 없어서 `Runtime`과 PlayMode 테스트는 내 컴퓨터의 에디터에서 돌린다.

## 6. 가이드와 다르게 정한 것

- **private 필드는 `m_` 대신 `_`.** Unity 가이드의 예시는 `m_`, `k_`, `s_`이다. 같은 가이드가 `_`도 허용하고, Microsoft C# 규칙과 편집기 기본값이 `_`라서 골랐다.
- **타입별 폴더(`Scripts/`, `Materials/`)를 쓰지 않는다.** 어셈블리로 부르는 방향을 강제하는 편이 유지보수에 유리하다.

## 7. 참고한 자료

- [Unity, Naming and code style tips for C#](https://unity.com/how-to/naming-and-code-style-tips-c-scripting-unity)
- [Unity, Best practices for organizing your project](https://unity.com/how-to/organizing-your-project)
- [Microsoft, C# 식별자 이름 규칙](https://learn.microsoft.com/ko-kr/dotnet/csharp/fundamentals/coding-style/identifier-names)
- [GitHub, Unity.gitignore](https://github.com/github/gitignore/blob/main/Unity.gitignore)
