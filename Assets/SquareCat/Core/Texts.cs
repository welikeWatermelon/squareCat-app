namespace SquareCat.Core
{
    /// <summary>화면에 보이는 글자. 기능 이름이 바뀌면 여기만 고친다.</summary>
    public static class Texts
    {
        public const string BeamName = "네모네모빔";
        public const string DefaultCatName = "이름 없는 냥이";

        // 공원
        public const string ParkEmptyTitle = "아직 공원이 비어 있어요";
        public const string ParkEmptyBody = "길에서 만난 고양이를 찍어 보세요.\n네모냥이가 되어 공원에 들어와요.";
        public const string OpenCamera = "고양이 찍기";
        public const string OpenCollection = "만난 고양이";
        public const string AddSamples = "연습용 고양이 넣기";
        public const string More = "자세히";
        public static string ParkCount(int count) => $"내 공원 · {count}마리";

        // 촬영
        public const string CameraHint = "고양이가 화면에 크게 들어오게 찍어 주세요";
        public const string CameraDenied = "카메라를 쓸 수 없어요.\n설정에서 카메라를 허용하거나 사진첩에서 골라 주세요.";
        public const string PickPhoto = "사진첩";
        public const string Shoot = "찍기";
        public const string CuttingOut = "고양이를 찾고 있어요";
        public const string PhotoUnreadable = "사진을 열지 못했어요. 다른 사진을 골라 주세요.";
        public const string CatNotFound = "사진에서 고양이를 찾지 못했어요. 고양이가 더 크게 나온 사진을 골라 주세요.";

        // 저장
        public const string SaveTitle = "새로 만난 고양이";
        public const string NameLabel = "이름";
        public const string NamePlaceholder = "예: 치즈";
        public const string PlaceLabel = "만난 곳";
        public const string PlacePlaceholder = "예: 행신역 앞 화단";
        public const string KeepLocation = "지도 위치도 저장하기";
        public const string KeepLocationNote = "위치는 이 폰에만 저장되고 밖으로 보내지 않아요.";
        public const string LocationSearching = "위치를 찾고 있어요";
        public const string LocationFromPhoto = "사진을 찍은 곳으로 저장해요";
        public const string LocationMissingInPhoto = "사진에 위치가 없어요. 만난 곳을 글로 적어 주세요.";
        public const string LocationFromNow = "지금 있는 곳으로 저장해요";
        public const string LocationUnavailable = "위치를 찾지 못했어요. 만난 곳을 글로 적어도 돼요.";
        public const string Save = "저장하기";
        public const string Retake = "다시 고르기";
        public const string SaveFailed = "저장하지 못했어요. 폰에 남은 공간을 확인해 주세요.";

        // 보관함과 상세
        public const string CollectionTitle = "만난 고양이";
        public const string CollectionEmpty = "아직 만난 고양이가 없어요";
        public const string InPark = "공원에 있어요";
        public const string NotAdopted = "아직 입양 전";
        public const string OpenMap = "지도에서 보기";
        public const string ChooseBody = "체형 고르기";
        public const string Adopt = "입양하기";
        public const string AdoptNote = BeamName + "을 쏘면 네모냥이가 되어 공원에 들어와요";
        public const string GoToPark = "공원에서 보기";
        public const string Delete = "지우기";
        public const string DeleteTitle = "이 고양이를 지울까요?";
        public const string DeleteBody = "사진과 기록이 사라지고 공원에서도 나가요. 되돌릴 수 없어요.";
        public static string RemainingToday(int count) => count > 0 ? $"오늘 {count}번 더 입양할 수 있어요" : LimitReached;

        // 동의
        public const string ConsentTitle = "사진을 보내도 될까요?";
        public const string ConsentBody =
            "얼굴을 그리려고 고양이 사진을 네모냥이 서버와 Google Gemini로 보내요.\n"
            + "위치와 이름은 보내지 않아요.";
        public const string ConsentAgree = "동의하고 입양하기";

        // 빔
        public const string BeamWaiting = BeamName + " 모으는 중";
        public const string BeamFire = BeamName + "!";
        public const string BeamDone = "네모냥이가 됐어요";
        public const string DemoNotice = "연습 모드: 서버 없이 그린 얼굴이에요";

        // 입양 실패
        public const string LimitReached = "오늘은 입양을 다 했어요. 내일 다시 와 주세요.";
        public const string NotACat = "사진에서 고양이 얼굴을 찾지 못했어요. 얼굴이 잘 보이는 사진으로 다시 해 주세요.";
        public const string ServiceBusy = "지금은 입양하려는 사람이 너무 많아요. 내일 다시 와 주세요.";
        public const string ArtistUnavailable = "얼굴을 그리지 못했어요. 횟수는 줄지 않았으니 잠시 뒤 다시 해 주세요.";
        public const string Offline = "서버에 연결하지 못했어요. 인터넷 연결을 확인해 주세요.";
        public const string AdoptionFailed = "입양하지 못했어요. 잠시 뒤 다시 해 주세요.";

        // 공통
        public const string Back = "뒤로";
        public const string Cancel = "취소";
        public const string Retry = "다시 하기";
        public const string Close = "닫기";

        public static string BodyName(BodyType type)
        {
            switch (type)
            {
                case BodyType.Chubby: return "뚱뚱";
                case BodyType.Slim: return "마름";
                default: return "보통";
            }
        }
    }
}
