using System.ComponentModel.DataAnnotations;

namespace Exam.Areas.Admin.ViewModels.Member
{
    public class CreateMemberVM
    {
        [Required(ErrorMessage = "Name is required")]
        [StringLength(30, ErrorMessage = "Name can not exceed 30 characters")]
        [MinLength(3, ErrorMessage = "Name must be least 3 characters")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Description is required")]
        [StringLength(30, ErrorMessage = "description can not exceed 30 characters")]
        [MinLength(3, ErrorMessage = "Description must be least 3 characters")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Position is required")]

        public int positionID { get; set; }


        [Required(ErrorMessage = "Image is required")]

        public string? ImageUrl { get; set; }
        public IFormFile ImageFile {get;set;}
       
    }
}
