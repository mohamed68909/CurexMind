namespace CurexMind.API.Abstractions.Consts
{
    public static class DefaultRoles
    {
        public partial class Patient
        {
            public const string Name = nameof(Patient);
            public const string Id = "4D447E8A-B35A-4DAE-BCE3-4552BF828693";
            public const string ConcurrencyStamp = "E9FD0D85-6770-4A99-B3A2-69158B9EF3D7";
        }
        public partial class Admin
        {
            public const string Name = nameof(Admin);
            public const string Id = "8757DDE1-DA74-4A92-9EEB-46C4A35AC090";
            public const string ConcurrencyStamp = "F167EA47-FC22-4A47-81F9-1E21C11DB217";
        }
        public partial class Doctor
        {
            public const string Name = nameof(Doctor);
            public const string Id = "A2B3C4D5-E6F7-48A9-9B0C-1D2E3F4A5B6C";
            public const string ConcurrencyStamp = "B3C4D5E6-F7A8-49B0-AC1D-2E3F4A5B6C7D";
        }
        public partial class Receptionist
        {
            public const string Name = nameof(Receptionist);
            public const string Id = "C5D6E7F8-A9B0-41C2-8D3E-4F5A6B7C8D9E";
            public const string ConcurrencyStamp = "D7E8F9A0-B1C2-43D4-9E5F-6A7B8C9D0E1F";
        }
        public partial class Nurse
        {
            public const string Name = nameof(Nurse);
            public const string Id = "E1F2A3B4-C5D6-47E8-89F0-1A2B3C4D5E6F";
            public const string ConcurrencyStamp = "F2A3B4C5-D6E7-48F9-90A1-2B3C4D5E6F7A";
        }
        public partial class LabTechnician
        {
            public const string Name = nameof(LabTechnician);
            public const string Id = "A3B4C5D6-E7F8-49A0-B1C2-3D4E5F6A7B8C";
            public const string ConcurrencyStamp = "B4C5D6E7-F8A9-40B1-C2D3-4E5F6A7B8C9D";
        }
        public partial class Pharmacist
        {
            public const string Name = nameof(Pharmacist);
            public const string Id = "C6D7E8F9-A0B1-42C3-D4E5-5F6A7B8C9D0E";
            public const string ConcurrencyStamp = "D8E9F0A1-B2C3-44D5-E6F7-6A7B8C9D0E1F";
        }
        public partial class Accountant
        {
            public const string Name = nameof(Accountant);
            public const string Id = "E9F0A1B2-C3D4-45E6-F7A8-7B8C9D0E1F2A";
            public const string ConcurrencyStamp = "F0A1B2C3-D4E5-46F7-A8B9-8C9D0E1F2A3B";
        }
        public partial class Manager
        {
            public const string Name = nameof(Manager);
            public const string Id = "A1B2C3D4-E5F6-47A8-B9C0-9D0E1F2A3B4C";
            public const string ConcurrencyStamp = "B2C3D4E5-F6A7-48B9-C0D1-0E1F2A3B4C5D";
        }
    }
}
