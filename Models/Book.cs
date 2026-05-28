using System.ComponentModel.DataAnnotations;

namespace BookManagerAPI.Models
{
    public class Book
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Tên sách không được để trống")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Tác giả không được để trống")]
        public string Author { get; set; }

        [Range(1, double.MaxValue, ErrorMessage = "Giá sách phải lớn hơn 0")]
        public decimal Price { get; set; }
    }
}