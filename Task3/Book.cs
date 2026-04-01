using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Task3
{
    class Book
    {
        public Book(string title)
        {
            Title = title;
        }
        public string Title { get; set; }
        //[JsonIgnore]
        public Author Author { get; set; }
    }

}
