namespace WarehouseCore.Models
{
    public class Warehouse
    {
        public int Id { get; set; }

        public int OrganizationId { get; set; }

        public string Name { get; set; }

        public Warehouse()
        {
            Name = string.Empty;
        }

        public Warehouse(int id, int organizationId, string name)
        {
            Id = id;
            OrganizationId = organizationId;
            Name = name;
        }
    }
}
