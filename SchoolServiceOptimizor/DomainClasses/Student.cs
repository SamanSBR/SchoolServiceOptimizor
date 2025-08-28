using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchoolServiceOptimizor.DomainClasses
{
    #region Domain Models

    public class Student
    {
        [Key]
        [DisplayName("شناسه")]
        public string Id { get; set; }

        [DisplayName("موقعیت خانه")]
        public Location Home { get; set; }
    
        [DisplayName("شناسه مدرسه")]
     
        public string SchoolId { get; set; }

        [ForeignKey("SchoolId")]
        public School School  { get; set; }
    }

    #endregion
}
