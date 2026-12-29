# squareCat-app

- 코드를 쓰기 전에 `docs/conventions.md`를 읽고 따른다.
- 끝내기 전에 `dotnet format CoreTests/SquareCat.Core.Tests.csproj --verify-no-changes`와 `dotnet test CoreTests/SquareCat.Core.Tests.csproj`를 통과시킨다.
- Unity 에디터가 열려 있으면 `unity command`로 다시 컴파일하고 EditMode, PlayMode 테스트까지 돌린다. 못 돌렸으면 못 돌렸다고 적는다.
- `Assets` 안의 파일을 만들거나 옮기거나 지우면 짝이 되는 `.meta`도 같이 커밋한다.
- `ProjectSettings`, `Packages`는 필요한 이유를 먼저 말하고 바꾼다.
- API 키, 비밀번호, 토큰을 앱에 넣지 않는다. 앱은 squareCat-server만 부른다.
- `main`에 바로 커밋하지 않는다. 브랜치를 만들고 PR로 합친다.
