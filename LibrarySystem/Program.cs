using System;

namespace LibrarySystem
{
    class Program
    {
        static void Main(string[] args)
        {
            LibraryManager library = new();

            library.AddItem(new Novel(1, "A", "Li Xiang"));
            library.AddItem(new Magazine(2, "B", 202));
            library.AddItem(new TextBook(3, "C", "Li Xiang"));

            Member alice = new("Alice");
            Member bob = new("Bob");
            library.RegisterMember(alice);
            library.RegisterMember(bob);

            library.ShowCatalog();

            var item = library.FindItemById(1);
            if (item != null)
                Console.WriteLine(alice.BorrowItem(item));

            item = library.FindItemById(2);
            if (item != null)
                Console.WriteLine(alice.BorrowItem(item));

            item = library.FindItemById(3);
            if (item != null)
                Console.WriteLine(alice.BorrowItem(item));

            item = new Novel(4, "Hello World", "Li Xiang");
            library.AddItem(item);
            Console.WriteLine(alice.BorrowItem(item));
        }
    }
}