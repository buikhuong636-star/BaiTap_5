using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BookManager.Models
{
    public class Topic
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Tên chủ đề không được để trống")]
        [Display(Name = "Tên chủ đề")]
        public string Name { get; set; }

        public ICollection<Book> Books { get; set; } = new List<Book>();
    }
}
