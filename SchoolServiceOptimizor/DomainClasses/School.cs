using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace SchoolServiceOptimizor.DomainClasses
{
    #region Domain Models

    public class School
    {
        [Key]
        [DisplayName("شناسه")]
        public string SchoolId { get; set; }

        [DisplayName("موقعیت")]
        public Location SchoolLocation { get; set; }
    }

    #endregion
}
