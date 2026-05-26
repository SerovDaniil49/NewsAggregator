using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NewsReaderApp.Models
{
    [Table("NewsArticles")]
    public class NewsArticle
    {
        [Key]
        public int ArticleID { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public DateTime PublishDate { get; set; }
        public DateTime CollectDate { get; set; }
        public int SourceID { get; set; }
    }
}