using System;
using System.Collections.Generic;

namespace Isachi_Vladut_Iulian_Lab2.Models
{
    public class PublisherData
    {
        public IEnumerable<Publisher> Publishers { get; set; }
        public IEnumerable<Book> Books { get; set; }
    }
}