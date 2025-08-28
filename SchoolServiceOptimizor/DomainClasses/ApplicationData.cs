namespace SchoolServiceOptimizor.DomainClasses
{
    /// <summary>
    /// This class acts as the root of our data model, representing the entire "database."
    /// </summary>
    public class ApplicationData
    {
        public List<Driver> Drivers { get; set; } = new List<Driver>();
        public List<Student> Students { get; set; } = new List<Student>();
        public List<School> Schools { get; set; } = new List<School>();
    }

   
}
