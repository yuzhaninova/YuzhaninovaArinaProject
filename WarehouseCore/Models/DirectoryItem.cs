namespace WarehouseCore.Models
{
    public abstract class DirectoryItem
    {
        public int Id { get; set; }

        public string Name { get; set; }

        protected DirectoryItem()
        {
            Name = string.Empty;
        }

        protected DirectoryItem(int id, string name)
        {
            Id = id;
            Name = name;
        }
    }
}
