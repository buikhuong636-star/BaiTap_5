using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookManager.Models
{
    public class Book
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Tên sách không được để trống")]
        [Display(Name = "Tên sách")]
        public string Title { get; set; }

        [Display(Name = "Tác giả")]
        public string Author { get; set; }

        [Display(Name = "Giá")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        [Display(Name = "Mô tả")]
        public string? Description { get; set; }

        [Display(Name = "Hình ảnh bìa")]
        public string? ImageCover { get; set; }

        [Display(Name = "Chủ đề")]
        public int TopicId { get; set; }

        [ForeignKey("TopicId")]
        [Display(Name = "Chủ đề")]
        public Topic? Topic { get; set; }
    }
}
