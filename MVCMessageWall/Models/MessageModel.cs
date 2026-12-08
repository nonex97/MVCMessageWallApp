using System.ComponentModel.DataAnnotations;

namespace MVCMessageWall.Models
{
    public class MessageModel
    {
        [Required]
        [StringLength(10, MinimumLength = 5)] // no longer than 10 char's, has to be at least 5 char's
        [Display(Name = "Really cool message")]
        public string Message { get; set; }
    }
}
