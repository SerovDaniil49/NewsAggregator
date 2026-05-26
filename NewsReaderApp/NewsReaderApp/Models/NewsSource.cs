using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NewsReaderApp.Models
{
    [Table("NewsSources")]
    public class NewsSource
    {
        [Key]
        public int SourceID { get; set; }
        public string SourceName { get; set; }
        public string SourceType { get; set; }
        public string SourceURL { get; set; }
        public int IsActive { get; set; }
        public DateTime DateAdded { get; set; }
    }
}