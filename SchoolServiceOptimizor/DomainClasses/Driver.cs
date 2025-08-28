using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchoolServiceOptimizor.DomainClasses
{
    #region Domain Models

    public class Driver
    {
        [DisplayName("شناسه")]
        [Key]
        public string DriverId { get; set; }= Guid.NewGuid().ToString();



        public string LocationId { get; set; }
        [DisplayName("موقعیت خانه")]
        [ForeignKey("LocationId")]
        public Location Home { get; set; }


        public List<Student> Students   { get; set; }
    }

    #endregion
}
