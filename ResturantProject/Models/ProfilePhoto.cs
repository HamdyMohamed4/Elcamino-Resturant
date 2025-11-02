using System.ComponentModel.DataAnnotations;

namespace ResturantProject.Models
{
    public class ProfilePhoto
    {
        [Key]
        public int Id { get; set; }
        public string ProfileImg { get; set; }
    }
}
