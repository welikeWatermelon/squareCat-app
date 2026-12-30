namespace SquareCat.Core
{
    /// <summary>공원에 있는 고양이 한 마리의 상태. 화면(CatView)은 이 값을 읽어 그리기만 한다.</summary>
    public sealed class Cat
    {
        public int Id;
        public float X, Z;
        /// <summary>바라보는 방향(라디안). 0이면 +Z.</summary>
        public float Heading;
        public CatState State;
        public CatBody Body;
        public CatPaint Paint;
        public CatLook Look;

        public float StateTime;
        public float Age;
        public float WalkPhase;
        /// <summary>걷기 동작의 세기(0~1). 멈추고 출발할 때 부드럽게 바뀐다.</summary>
        public float WalkBlend;

        /// <summary>앉은 정도(0~1).</summary>
        public float SitBlend;

        /// <summary>가만히 있을 때 고개를 드는 각도(도).</summary>
        public float LookUp;

        internal float TargetX, TargetZ, Wait, NearestToTarget, NoProgressTime;
        internal bool WantsToSit;

        public CatPose Pose => CatPose.Evaluate(new CatMotion
        {
            Phase = WalkPhase,
            Walk = WalkBlend,
            Sit = SitBlend,
            LookUp = LookUp,
            Time = Age,
            React = State == CatState.React ? StateTime : (float?)null,
            Fall = State == CatState.Arrive ? StateTime : (float?)null,
        });
    }
}
