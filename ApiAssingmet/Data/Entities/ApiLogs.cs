namespace ApiAssingmet.Data.Entities
{
    public class ApiLogs
    {
        public long Id { get; set; }
        public int CustomerId { get; set; }
        public string UserId { get; set; } = "anonymous";
        public string Endpoint { get; set; } = default!;
        public DateTime TimestampUtc { get; set; }
    }
}
