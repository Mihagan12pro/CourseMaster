namespace CourseMaster.Domain.ValueObjects
{
    /// <summary>
    /// This class represents a cryptographic salt
    /// </summary>
    public class Salt
    {
        public Guid Id { get; set; }

        public required string Value { get; set; }
    }
}
