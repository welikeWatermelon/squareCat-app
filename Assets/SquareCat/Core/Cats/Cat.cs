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

        internal float TargetX, TargetZ, Wait, FaceHeading;

        public CatPose Pose
        {
            get
            {
                var pose = CatPose.Evaluate(WalkPhase, WalkBlend, Age, State == CatState.React ? StateTime : -1f);
                if (State == CatState.Arrive) pose.FallIn(StateTime);
                return pose;
            }
        }
    }
}
