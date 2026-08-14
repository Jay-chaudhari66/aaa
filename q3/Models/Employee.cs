namespace q3.Models
{
    public record Employee
    {
        public int employeeid { get; init; }
        public string name { get; init; }
        public string email { get; init; }
        public string phone { get; init; }
        public string department { get; init; }
        public string designation { get; init; }
        public string city { get; init; }
        public string address { get; init; }
        public int age { get; init; }
        public string gender { get; init; }
        public DateTime joiningdate { get; init; }
        public decimal salary { get; init; }
        public string qualification { get; init; }
        public string experience { get; init; }
        public string status { get; init; }
    }
}