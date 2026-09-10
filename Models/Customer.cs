using Azure;
using Azure.Data.Tables;
using System.ComponentModel.DataAnnotations;

namespace WebToTable.Models
{
    public class Customer : ITableEntity

    {
        public string PartitionKey { get; set; } = "Customer";
        public string RowKey { get; set; } = Guid.NewGuid().ToString();
        public DateTimeOffset? Timestamp { get; set; }
        public ETag ETag { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string Email { get; set; }

        [Required]
        public string PhoneNumber { get; set; }
    }
}