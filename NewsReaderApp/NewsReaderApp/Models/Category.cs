using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NewsReaderApp.Models
{
    [Table("Categories")]
    public class Category
    {
        [Key]
        public int CategoryID { get; set; }
        public string CategoryName { get; set; }
        public string Description { get; set; }
        public int? ParentID { get; set; }
        public int IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public int SortOrder { get; set; }
    }
}