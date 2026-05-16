namespace WarehouseCore.Models
{
    public class Manufacturer : DirectoryItem
    {
        public Manufacturer()
        {
        }

        public Manufacturer(int id, string name)
            : base(id, name)
        {
        }
    }
}
