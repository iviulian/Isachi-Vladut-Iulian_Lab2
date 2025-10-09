using System.ComponentModel.DataAnnotations;

namespace Isachi_Vladut_Iulian_Lab2.Models
{
    public class Author
    {
        public int ID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }

        [Display(Name = "Author Name")]
        public string FullName
        {
            get
            {
                return $"{FirstName} {LastName}";
            }
        }

        public ICollection<Book>? Books { get; set; } // Navigation property
    }
}
