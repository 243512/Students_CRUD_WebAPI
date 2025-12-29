using System.ComponentModel.DataAnnotations;

namespace Students_CRUD_WebAPI.Models
{
    public class StudentModel
    {
        [Key]
        [Required]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string Address { get; set; } = string.Empty;
    }
}