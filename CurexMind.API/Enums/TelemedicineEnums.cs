namespace CurexMind.API.Enums
{
    public enum TelemedicineSessionStatus
    {
        Scheduled = 1,
        InWaitingRoom = 2,
        InProgress = 3,
        Completed = 4,
        Cancelled = 5,
        NoShow = 6
    }

    public enum RpmDeviceType
    {
        BloodPressureMonitor = 1,
        Glucometer = 2,
        PulseOximeter = 3,
        DigitalWeightScale = 4,
        ContinuousGlucoseMonitor = 5
    }

    public enum RpmAlertSeverity
    {
        Normal = 1,
        ModerateAlert = 2,
        CriticalPanicAlert = 3
    }

    public enum VirtualRoomProvider
    {
        InternalWebRtc = 1,
        JitsiMeet = 2,
        TwilioVideo = 3,
        ZoomHealthcare = 4
    }
}
