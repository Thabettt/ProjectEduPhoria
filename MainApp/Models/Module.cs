using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MainApp.Models
{
    public partial class Module
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ModuleId { get; set; }

        [ForeignKey("Course")]
        public int CourseId { get; set; }

        public string? Title { get; set; }
        public string? Difficulty { get; set; }
        public string? ContentUrl { get; set; }

        public virtual Course Course { get; set; }
    }

}