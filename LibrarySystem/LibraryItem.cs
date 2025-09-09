namespace LibrarySystem
{
    public enum ItemType
    {
        Novel,
        Magazine,
        TextBook
    }

    public abstract class LibraryItem
    {
        private readonly int id;
        private readonly string title;

        public int Id => id;
        public string Title => title;
        public ItemType Type { get; }

        public LibraryItem(int id, string title, ItemType type)
        {
            this.id = id;
            this.title = title;
            this.Type = type;
        }

        public abstract string GetDetails();
    }
}