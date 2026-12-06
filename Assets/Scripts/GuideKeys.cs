public static class GuideKeys
{
    // Общие
    public const string Greet = "greet";
    public const string HelpMenu = "help_menu";
    public const string Pause = "pause";
    public const string Unknown = "unknown";
    public const string Collected = "collected";
    public const string GameFinished = "game_finished";

    // Спутник-1
    public const string Sputnik1Intro = "sputnik1_intro";
    public const string Sputnik1QAntenna = "sputnik1_q_antenna";
    public const string Sputnik1QBeep = "sputnik1_q_beep";
    public const string Sputnik1QWhy = "sputnik1_q_why";
    public const string Sputnik1Pickup = "sputnik1_pickup";
    public const string Sputnik1Signal = "sputnik1_signal";
    public const string Sputnik1Placed = "sputnik1_placed";
    public const string Sputnik1PartWrong = "sputnik1_part_wrong";
    public const string Sputnik1NotReady = "sputnik1_not_ready";
    public const string Sputnik1Finish = "sputnik1_finish";

    // Скафандр (на месте экспоната Гагарина)
    public const string SpacesuitIntro = "spacesuit_intro";
    public const string SpacesuitQWhy = "spacesuit_q_why";
    public const string SpacesuitQFlight = "spacesuit_q_flight";
    public const string SpacesuitQReturn = "spacesuit_q_return";
    public const string SpacesuitTimelineStart = "spacesuit_timeline_start";
    public const string SpacesuitTimelineOrbit = "spacesuit_timeline_orbit";
    public const string SpacesuitTimelineDone = "spacesuit_timeline_done";
    public const string SpacesuitTimelineNotReady = "spacesuit_timeline_not_ready";
    public const string SpacesuitFinish = "spacesuit_finish";

    // Ракета «Восток-1»
    public const string VostokRocketIntro = "vostok_rocket_intro";
    public const string VostokRocketQStages = "vostok_rocket_q_stages";
    public const string VostokRocketQFairing = "vostok_rocket_q_fairing";
    public const string VostokRocketQSeparate = "vostok_rocket_q_separate";
    public const string VostokRocketExplode = "vostok_rocket_explode";
    public const string VostokRocketAssembled = "vostok_rocket_assembled";
    public const string VostokRocketPartWrong = "vostok_rocket_part_wrong";
    public const string VostokRocketNotReady = "vostok_rocket_not_ready";
    public const string VostokRocketBooster1Info = "vostok_rocket_booster_1_info";
    public const string VostokRocketBooster2Info = "vostok_rocket_booster_2_info";
    public const string VostokRocketBooster3Info = "vostok_rocket_booster_3_info";
    public const string VostokRocketBooster4Info = "vostok_rocket_booster_4_info";
    public const string VostokRocketStage2Info = "vostok_rocket_stage2_info";
    public const string VostokRocketStage3Info = "vostok_rocket_stage3_info";
    public const string VostokRocketCountdown = "vostok_rocket_countdown";
    public const string VostokRocketLaunch = "vostok_rocket_launch";
    public const string VostokRocketFinish = "vostok_rocket_finish";

    // Корабль «Восток-1»
    public const string VostokShipIntro = "vostok_ship_intro";
    public const string VostokShipQOrientation = "vostok_ship_q_orientation";
    public const string VostokShipQControl = "vostok_ship_q_control";
    public const string VostokShipQSeat = "vostok_ship_q_seat";
    public const string VostokShipEnter = "vostok_ship_enter";
    public const string VostokShipNotReady = "vostok_ship_not_ready";
    public const string VostokShipPowerOn = "vostok_ship_power_on";
    public const string VostokShipOrientOn = "vostok_ship_orient_on";
    public const string VostokShipTurn = "vostok_ship_turn";
    public const string VostokShipFinish = "vostok_ship_finish";

    // РД-0109
    public const string Rd0109Intro = "rd0109_intro";
    public const string Rd0109QComponents = "rd0109_q_components";
    public const string Rd0109QTurbopump = "rd0109_q_turbopump";
    public const string Rd0109QNozzle = "rd0109_q_nozzle";
    public const string Rd0109FuelOpen = "rd0109_fuel_open";
    public const string Rd0109ValveOpen = "rd0109_valve_open";
    public const string Rd0109NotReady = "rd0109_not_ready";
    public const string Rd0109Ignite = "rd0109_ignite";
    public const string Rd0109Finish = "rd0109_finish";

    // Кошельков
    public const string KoshelkovIntro = "koshelkov_intro";
    public const string KoshelkovQDrawing = "koshelkov_q_drawing";
    public const string KoshelkovQPrecision = "koshelkov_q_precision";
    public const string KoshelkovQRole = "koshelkov_q_role";
    public const string KoshelkovPartOk = "koshelkov_part_ok";
    public const string KoshelkovPartWrong = "koshelkov_part_wrong";
    public const string KoshelkovAssembled = "koshelkov_assembled";
    public const string KoshelkovFinish = "koshelkov_finish";

    public static readonly string[] All =
    {
        Greet, HelpMenu, Pause, Unknown, Collected, GameFinished,

        Sputnik1Intro, Sputnik1QAntenna, Sputnik1QBeep, Sputnik1QWhy,
        Sputnik1Pickup, Sputnik1Signal, Sputnik1Placed, Sputnik1PartWrong, Sputnik1NotReady,
        Sputnik1Finish,

        SpacesuitIntro, SpacesuitQWhy, SpacesuitQFlight, SpacesuitQReturn,
        SpacesuitTimelineStart, SpacesuitTimelineOrbit, SpacesuitTimelineDone,
        SpacesuitTimelineNotReady, SpacesuitFinish,

        VostokRocketIntro, VostokRocketQStages, VostokRocketQFairing, VostokRocketQSeparate,
        VostokRocketExplode, VostokRocketAssembled, VostokRocketPartWrong, VostokRocketNotReady,
        VostokRocketBooster1Info, VostokRocketBooster2Info, VostokRocketBooster3Info, VostokRocketBooster4Info,
        VostokRocketStage2Info, VostokRocketStage3Info,
        VostokRocketCountdown, VostokRocketLaunch, VostokRocketFinish,

        VostokShipIntro, VostokShipQOrientation, VostokShipQControl, VostokShipQSeat,
        VostokShipEnter, VostokShipNotReady,
        VostokShipPowerOn, VostokShipOrientOn, VostokShipTurn, VostokShipFinish,

        Rd0109Intro, Rd0109QComponents, Rd0109QTurbopump, Rd0109QNozzle,
        Rd0109FuelOpen, Rd0109ValveOpen, Rd0109NotReady, Rd0109Ignite, Rd0109Finish,

        KoshelkovIntro, KoshelkovQDrawing, KoshelkovQPrecision, KoshelkovQRole,
        KoshelkovPartOk, KoshelkovPartWrong, KoshelkovAssembled, KoshelkovFinish,
    };
}