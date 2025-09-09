using System;
using System.Collections.Generic;

namespace LibrarySystem
{
    public class Member
    {
        private readonly string name;
        private readonly List<LibraryItem> borrowedItems = new();

        public string Name => name;

        public Member(string name)
        {
            this.name = name;
        }

        public string BorrowItem(LibraryItem item)
        {
            if (borrowedItems.Count >= 3)
                return "You cannot borrow more than 3 items.";

            borrowedItems.Add(item);
            return $"{item.Title} has been added to {name}'s borrowed books.";
        }

        public string ReturnItem(LibraryItem item)
        {
            if (borrowedItems.Contains(item))
            {
                borrowedItems.Remove(item);
                return $"{item.Title} has been successfully returned.";
            }

            return $"{item.Title} was not in the list of borrowed items.";
        }

        public List<LibraryItem> GetBorrowedItems()
        {
            return borrowedItems;
        }
    }
}