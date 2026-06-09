using Exam.Models.Base;

namespace Exam.Models
{
    public class Position:BaseEntity 
    {

        public string Name { get; set; }
        public List <Position>? Positions { get; set; }





    }
}
