using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryApp.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int ISBN { get; private set; }
        public DateOnly PublishedYear { get; set; }


        public override string ToString()
        {
            return $"{Id} : {Title} - {PublishedYear} - {ISBN}.";
        }
    }
}
