using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KonyvtarApp.Models
{
    [Table("books")]
    public class Book
    {
        [Key]
        public int id { get; set; }

        public string title { get; set; }

        public string author { get; set; }

        public int year { get; set; }

        public int price { get; set; }
    }
}