using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NewsReaderApp.Models
{
    [Table("Subscriptions")]
    public class Subscription
    {
        [Key]
        public int SubID { get; set; }
        public int UserID { get; set; }
        public int? SourceID { get; set; }
        public int? CategoryID { get; set; }
        public DateTime CreatedDate { get; set; }
        public int IsActive { get; set; }
    }
}