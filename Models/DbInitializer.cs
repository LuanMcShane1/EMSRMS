namespace EMSRMS.Models
{
    public static class DbInitializer
    {
        public static void Seed(AppDbContext context)
        {
            if (context.ServiceRequests.Any()) return;

            context.ServiceRequests.AddRange(
                new ServiceRequest { EquipmentName = "HVAC Unit – Block B", AssetId = "EQP-78452", Location = "Engineering Building – Floor 3", FaultDescription = "Unit not cooling properly, unusual noise.", Priority = "High", RequestDate = DateTime.Now.AddDays(-5), Status = "In Progress", AssignedTechnician = "John Smith", ContactEmail = "j.smith@fakecompany.com" },
                new ServiceRequest { EquipmentName = "Fire Alarm Panel", AssetId = "EQP-11230", Location = "Main Reception – Ground Floor", FaultDescription = "Panel showing fault light, zone 3 offline.", Priority = "Critical", RequestDate = DateTime.Now.AddDays(-2), Status = "Logged", AssignedTechnician = "Sarah Connor", ContactEmail = "s.connor@fakecompany.com" },
                new ServiceRequest { EquipmentName = "Elevator – Block A", AssetId = "EQP-33451", Location = "Block A – All Floors", FaultDescription = "Doors not closing fully on floor 2.", Priority = "High", RequestDate = DateTime.Now.AddDays(-10), Status = "Completed", AssignedTechnician = "Mike Nolan", ContactEmail = "m.nolan@fakecompany.com" },
                new ServiceRequest { EquipmentName = "Boiler Unit", AssetId = "EQP-55670", Location = "Basement – Plant Room", FaultDescription = "Pressure dropping overnight.", Priority = "Medium", RequestDate = DateTime.Now.AddDays(-7), Status = "In Progress", AssignedTechnician = "John Smith", ContactEmail = "j.smith@fakecompany.com" },
                new ServiceRequest { EquipmentName = "CCTV Camera #7", AssetId = "EQP-22109", Location = "Car Park – North Side", FaultDescription = "Camera offline, no signal.", Priority = "Low", RequestDate = DateTime.Now.AddDays(-1), Status = "Logged", AssignedTechnician = "Amy Clarke", ContactEmail = "a.clarke@fakecompany.com" },
                new ServiceRequest { EquipmentName = "Air Handling Unit", AssetId = "EQP-44321", Location = "IT Server Room – Floor 1", FaultDescription = "Filter replacement overdue.", Priority = "Medium", RequestDate = DateTime.Now.AddDays(-14), Status = "Deferred", AssignedTechnician = "Mike Nolan", ContactEmail = "m.nolan@fakecompany.com" },
                new ServiceRequest { EquipmentName = "Generator – Backup", AssetId = "EQP-99001", Location = "External – East Side", FaultDescription = "Failed weekly self-test.", Priority = "Critical", RequestDate = DateTime.Now.AddDays(-3), Status = "Logged", AssignedTechnician = "Sarah Connor", ContactEmail = "s.connor@fakecompany.com" },
                new ServiceRequest { EquipmentName = "Sprinkler System", AssetId = "EQP-66780", Location = "Warehouse – Floor 1", FaultDescription = "Pressure test failed in zone 2.", Priority = "High", RequestDate = DateTime.Now.AddDays(-6), Status = "In Progress", AssignedTechnician = "Amy Clarke", ContactEmail = "a.clarke@fakecompany.com" },
                new ServiceRequest { EquipmentName = "PA System", AssetId = "EQP-77654", Location = "Sports Hall", FaultDescription = "No audio output from main amplifier.", Priority = "Low", RequestDate = DateTime.Now.AddDays(-9), Status = "Completed", AssignedTechnician = "John Smith", ContactEmail = "j.smith@fakecompany.com" },
                new ServiceRequest { EquipmentName = "Access Control – Door 4", AssetId = "EQP-88230", Location = "Admin Block – Entrance", FaultDescription = "Card reader not responding.", Priority = "Medium", RequestDate = DateTime.Now, Status = "Logged", AssignedTechnician = "Sarah Connor", ContactEmail = "s.connor@fakecompany.com" }
            );

            context.SaveChanges();
        }
    }
}