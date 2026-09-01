namespace CurexMind.API.Enums
{
    public enum DuplicateMatchConfidence
    {
        ExactMatch = 1,
        HighProbability = 2,
        PotentialMatch = 3,
        Dismissed = 4
    }

    public enum ProxyRelationshipType
    {
        Parent = 1,
        LegalGuardian = 2,
        Spouse = 3,
        AdultChildCaregiver = 4,
        HealthcarePowerOfAttorney = 5
    }

    public enum ProxyAccessStatus
    {
        Active = 1,
        Revoked = 2,
        Expired = 3
    }

    public enum PortalMessageSenderType
    {
        Patient = 1,
        Doctor = 2,
        CareCoordinator = 3
    }
}
