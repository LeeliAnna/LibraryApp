using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryApp.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Isbn { get; set; } = string.Empty;
        public int PublishedYear { get; set; }


        public override string ToString()
        {
            return $"{Id} : {Title} - {PublishedYear} - {Isbn}.";
        }
    }
}
