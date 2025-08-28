using System.ComponentModel;

namespace SchoolServiceOptimizor.DomainClasses
{
    #region Domain Models

    public class Student
    {
        [DisplayName("شناسه")]
        public string Id { get; set; }

        [DisplayName("موقعیت خانه")]
        public Location Home { get; set; }

        [DisplayName("شناسه مدرسه")]
        public string SchoolId { get; set; }
    }

    #endregion
}
