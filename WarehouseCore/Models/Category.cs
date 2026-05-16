namespace WarehouseCore.Models
{
    public class Category : DirectoryItem
    {
        public Category()
        {
        }

        public Category(int id, string name)
            : base(id, name)
        {
        }
    }
}
