namespace SchoolServiceOptimizor.DomainClasses
{
    #region Domain Models
    /// <summary>
    /// A reusable struct to represent a 2D coordinate.
    /// </summary>
    public struct Location
    {
        public string LocationId { get; set; }= Guid.NewGuid().ToString();

        public string? LocationName { get; set; }
        public double X { get; set; }
        public double Y { get; set; }

        public Location(double x, double y)
        {
            X = x;
            Y = y;
        }

        public override string ToString() => $"({X}, {Y})";
    }

    #endregion
}
