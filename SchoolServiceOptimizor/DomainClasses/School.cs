using System.ComponentModel;

namespace SchoolServiceOptimizor.DomainClasses
{
    #region Domain Models

    public class School
    {
        [DisplayName("شناسه")]
        public string Id { get; set; }

        [DisplayName("موقعیت")]
        public Location Location { get; set; }
    }

    #endregion
}
