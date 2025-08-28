using System.ComponentModel;

namespace SchoolServiceOptimizor.DomainClasses
{
    #region Domain Models

    public class Driver
    {
        [DisplayName("شناسه")]
        public string Id { get; set; }

        [DisplayName("موقعیت خانه")]
        public Location Home { get; set; }
    }

    #endregion
}
