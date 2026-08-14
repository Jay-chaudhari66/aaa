namespace q3.Models
{
    public record EmployeeSearch
    {
        public string name { get; init; }
        public string department { get; init; }
        public string designation { get; init; }
        public string city { get; init; }
    }
}