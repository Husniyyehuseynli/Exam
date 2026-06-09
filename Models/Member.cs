using Exam.Models.Base;

namespace Exam.Models
{
    public class Member:BaseEntity 
    {
        public string Name { get; set; }
        public string Surname { get; set; }
        public string Description { get; set; }
        public string ImgageUrl { get; set; }
        public int positionID { get; set; }

        public Position? Position {get;set;}





}
}
