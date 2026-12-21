namespace LastStation
{
    public enum DayPhase
    {
        MorningGate,
        AfternoonExpedition,
        NightPlant,
        MidnightTrain,
        Day5PolicyChoice,
        ExpeditionReturn,
        EscapeChoice,
        Victory,
        GameOver
    }

    public enum SpecialistRole
    {
        None,
        Guard,
        Doctor,
        Engineer
    }

    public enum PassTier
    {
        Green,
        Blue
    }

    public enum B2Policy
    {
        None,
        StrictElite,
        OpenRation
    }

    public enum MotorcarModule
    {
        None,
        SteelArmor,
        DrainPump,
        CargoBay,
        UvcTurret
    }

    public enum StationNodeType
    {
        Base,
        Minor,
        Branch,
        Gate,
        Major,
        Final
    }

    public enum GateContactType
    {
        SurvivorCard,
        RaiderAssault,
        TraderCaravan,
        ReturningSuspect
    }

    public enum ResourceType
    {
        Fuel,
        Food,
        Meds,
        Parts,
        Mist
    }

    public enum CrisisType
    {
        None,
        ExtremeCold75,
        GroundwaterSurge,
        HeavyRaiderWave
    }

    public enum GameDifficulty
    {
        Standard = 0, // 표준 (기존 밸런스 — 구 세이브 기본값 호환)
        Relief = 1,   // 관제 입문
        Hardcore = 2  // 영하 60°C 극한
    }

    public enum SporeStage
    {
        Clean = 0,
        Latent = 1,       // 잠복 (무증상, 전염 가능!)
        Symptomatic = 2,  // 발병 (기침·발열)
        Severe = 3        // 중증 (미치료 시 사망 또는 광기화)
    }

    public enum SanityState
    {
        Stable = 0,
        Anxious = 1,
        Broken = 2,
        Feral = 3         // 포자 동화 / 집단 광기
    }
}
