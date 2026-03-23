using Newtonsoft.Json;

namespace AWSCustomerAPI.Models
{
    public class Customer : ICustomer
    {
        [JsonProperty("id")]
        public string Id { get; set; } = string.Empty;

        [JsonProperty("lastupdate")]
        public DateTime? LastUpdate { get; set; }

        [JsonProperty("firstname")]
        public string? Firstname { get; set; }

        [JsonProperty("surname")]
        public string? Surname { get; set; }

        public Customer() { }
    }
}
