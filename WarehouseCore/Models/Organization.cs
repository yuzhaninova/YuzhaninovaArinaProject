namespace WarehouseCore.Models
{
    public class Organization
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public Organization()
        {
            Name = string.Empty;
        }

        public Organization(int id, string name)
        {
            Id = id;
            Name = name;
        }
    }
}
