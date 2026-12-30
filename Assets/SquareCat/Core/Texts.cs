using System;
using System.Linq;

namespace SquareCat.Core
{
    /// <summary>
    /// 화면에 보이는 글자. 디자인팀 화면 기준서(claude/design/screens-spec.md) 7번이다.
    /// 기능 이름이 바뀌면 여기만 고친다.
    /// </summary>
    public static class Texts
    {
        public const string BeamName = "네모네모빔";
        public const string DefaultCatName = "이름 없는 냥이";

        // 아래 막대와 공원
        public const string TabPark = "공원";
        public const string TabBring = "데려오기";
        public const string TabAlbum = "길냥이";
        public const string MyPark = "내 공원";
        public const string ParkEmptyTitle = "공원이 아직 비어 있어요";
        public const string ParkEmptyBody = "길에서 만난 고양이 사진을 고르면 네모냥이가 되어 이 공원에 들어와요.";
        public const string AddSamples = "연습용 고양이 넣기";
        public static string Count(int count) => $"{count}마리";
        public static string Entered(string name) => Korean.With(name, "이", "가") + " 공원에 들어왔어요";

        // 데려오기
        public const string BringTitle = "어떤 고양이를 데려올까요?";
        public const string PickPhoto = "사진첩에서 고르기";
        public const string PickPhotoNote = "찍어 둔 사진으로 데려와요";
        public const string TakePhoto = "지금 찍기";
        public const string TakePhotoNote = "눈앞에 고양이가 있을 때";
        public const string Close = "닫기";
        public static string CanBring(int count) => $"오늘 {count}마리 더 데려올 수 있어요";
        public static string BeamsLeft(int count) => $"오늘 남은 빔 {count}번";

        // 찍기
        public const string CameraHint = "고양이가 가운데 오게 찍어 주세요";
        public const string Album = "사진첩";
        public const string CuttingOut = "고양이를 찾고 있어요";
        public const string CutoutNotReady =
            "고양이를 오려 내는 기능을 아직 내려받지 못했어요. 인터넷 연결을 확인하고 잠시 뒤에 다시 골라 주세요.";
        public const string CameraDeniedTitle = "카메라를 쓸 수 없어요";
        public const string CameraDeniedBody =
            "설정에서 카메라를 허용하면 바로 찍을 수 있어요. 사진첩에서 고르는 건 지금도 돼요.";
        public const string OpenSettings = "설정 열기";

        // 누끼 확인
        public const string ConfirmTitle = "이 고양이 맞나요?";
        public const string ConfirmBody = "배경을 지우고 고양이만 남겼어요.";
        public const string Shoot = BeamName + " 쏘기";
        public const string PickAnother = "다른 사진 고르기";
        public const string PhotoCheck = "사진 확인";
        public const string NoCatTitle = "고양이를 찾지 못했어요";
        public const string NoCatBody =
            "고양이가 또렷하게 보이는 사진으로 다시 골라 주세요. 한 마리만 있는 사진이 가장 잘돼요.";
        public const string BackToPark = "공원으로 돌아가기";
        public const string SaveFailed = "저장하지 못했어요. 폰에 남은 공간을 확인해 주세요.";

        // 사진 전송 동의
        public const string ConsentTitle = "사진을 보내도 될까요?";
        public const string ConsentSend = "변신시키려면 이 고양이 사진을 네모냥이 서버로 보내요.";
        public const string ConsentDraw = "얼굴과 무늬는 AI(Google Gemini)가 그려요.";
        public const string ConsentKeep = "이름과 만난 곳은 이 폰에만 남아요.";
        public const string ConsentOnce = "처음 한 번만 물어봐요.";
        public const string ConsentAgree = "동의하고 빔 쏘기";
        public const string ConsentRefuse = "보내지 않기";

        // 빔
        public const string BeamTitle = BeamName + "!";
        public const string BeamBody = "사진 속 고양이가 네모로 변하고 있어요";
        public const string BuildTitle = "네모 조각이 입체로 쌓여요";
        public const string BuildBody = "머리, 몸, 다리, 꼬리가 하나씩 만들어져요";
        public const string PaintTitle = "칠과 얼굴을 입히고 있어요";
        public const string PaintBody = "털 무늬가 아래에서 위로 올라오고, 마지막에 얼굴이 나타나요";
        public const string DrawnFace = "그린 얼굴";
        public const string RevealTitle = "펑! 네모냥이가 됐어요";
        public const string TakenPhoto = "찍은 사진";
        public const string DrawnByAi = "얼굴과 무늬는 AI가 그렸어요";
        public const string DemoNotice = "연습 모드: 서버 없이 그린 얼굴이에요";
        public const string SendToPark = "공원으로 보내기";
        public static readonly string[] Steps = { "사진 보냄", "얼굴 그리는 중", "칠 입히기" };
        public static string MetAt(string place) => place.Length > 0 ? place + "에서 만난 고양이" : "길에서 만난 고양이";

        // 기다리는 동안
        public const string WaitTitle = "기다리는 동안 이름을 지어 주세요";
        public const string NameLabel = "이름";
        public const string BodyLabel = "체형";
        public const string PlaceLabel = "만난 곳";
        public const string PlacePlaceholder = "예: 놀이터 벤치 앞";
        public const string PlaceFromPhoto = "사진에 든 정보로 채웠어요";
        public const string PlaceFromNow = "지금 있는 곳으로 채웠어요";
        public const string PlaceSearching = "지금 있는 곳을 찾고 있어요";
        public const string PlaceMissing = "사진에 위치 정보가 없어요. 안 적어도 괜찮아요.";
        public const string PlaceUnnamed = "위치 저장됨";
        public const string Ready = "다 됐어요";

        // 막혔을 때
        public const string KeepPhoto = "사진 골라 두기";
        public const string FailTitle = "지금은 변신시킬 수 없어요";
        public const string ShootAgain = "다시 쏘기";
        public const string Later = "나중에 하기";
        public static string LimitBody(int limit) =>
            $"내일 다시 {limit}마리를 데려올 수 있어요. 사진을 지금 골라 두면 '내 길냥이'에서 빔을 기다려요.";
        public static string LimitTitle(int limit) => $"오늘은 {limit}마리를 모두 데려왔어요";
        public static string FailBody(string reason, string name) =>
            $"{reason} {Korean.With(name, "은", "는")} 이름과 함께 '내 길냥이'에 넣어 뒀어요.";
        public const string ReasonOffline = "인터넷 연결을 확인하고 다시 쏴 주세요.";
        public const string ReasonBusy = "지금은 그림을 그릴 수 없어요. 잠시 뒤에 다시 쏴 주세요.";

        // 내 길냥이
        public const string AlbumTitle = "내 길냥이";
        public const string AlbumEmpty = "아직 만난 길냥이가 없어요";
        public const string ShootWaiting = "빔 쏘기";
        public static string WaitingCount(int count) => $"빔을 기다리는 길냥이 {count}";
        public static string ResidentCount(int count) => $"공원에 사는 네모냥이 {count}";

        // 상세
        public const string MetOnLabel = "만난 날";
        public const string ArrivedLabel = "공원에 온 날";
        public const string Edit = "이름과 만난 곳 고치기";
        public const string ShowInPark = "공원에서 보기";
        public const string Unknown = "-";
        public const string Save = "저장하기";
        public const string DeleteBody = "사진과 네모냥이가 이 폰에서 지워져요. 지우면 되돌릴 수 없어요.";
        public const string Delete = "지우기";
        public const string Keep = "그만두기";
        public static string DeleteTitle(string name) => Korean.With(name, "을", "를") + " 지울까요?";

        // 더 보기
        public const string MoreTitle = "더 보기";
        public const string MoreSending = "사진을 보내는 방식";
        public const string MoreAi = "얼굴과 무늬는 AI가 그려요";
        public const string MorePrivacy = "개인정보 처리방침";
        public const string MoreLicenses = "글꼴과 오픈소스 라이선스";
        public const string MoreVersion = "버전";
        public const string MoreNote = "고양이와 사진은 이 폰에만 저장돼요. 앱을 지우면 함께 지워져요.";
        public const string NotReady = "준비 중";
        public const string SendingBody =
            "사진첩에서 고르거나 찍기만 하면 사진은 이 폰 밖으로 나가지 않아요. 배경을 지우는 일도 폰 안에서 해요.\n\n"
            + "빔을 쏘면 고양이에 맞춰 자른 사진 1장이 네모냥이 서버를 거쳐 Google Gemini로 가요. "
            + "촬영 위치와 날짜는 지우고 보내요. 이름과 만난 곳도 보내지 않아요.\n\n"
            + "네모냥이 서버는 사진과 그린 얼굴을 저장하지 않아요. 하루에 쓴 빔의 수만 세요.";
        public const string SendingToAppleMap =
            "만난 곳을 지도로 보여 줄 때는 그 자리의 지도를 받으려고 위치를 Apple 지도에 보내요.";
        public const string SendingToMlKit =
            "배경은 Google ML Kit이 이 폰 안에서 지워요. 사진은 보내지 않지만, "
            + "기능이 잘 도는지 보려고 폰 종류와 걸린 시간 같은 정보를 Google에 보내요.";
        public const string AiBody =
            "네모냥이의 얼굴과 무늬는 사진을 보고 AI(Google Gemini)가 그려요. 몸의 모양은 모두 같아요.\n\n"
            + "AI가 그리기 때문에 진짜 고양이와 조금 다를 수 있어요.";

        public static string BodyName(BodyType type)
        {
            switch (type)
            {
                case BodyType.Chubby: return "뚱뚱";
                case BodyType.Slim: return "마름";
                default: return "보통";
            }
        }

        public static string ShortDate(DateTimeOffset? date) =>
            date is DateTimeOffset day ? $"{day.Month}월 {day.Day}일" : "";

        public static string LongDate(DateTimeOffset? date) =>
            date is DateTimeOffset day ? $"{day.Year}년 {day.Month}월 {day.Day}일" : Unknown;

        /// <summary>비어 있는 것은 빼고 가운뎃점으로 잇는다.</summary>
        public static string Join(params string[] parts) => string.Join(" · ", parts.Where(part => part.Length > 0));
    }
}
