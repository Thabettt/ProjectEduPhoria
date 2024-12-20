using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace MainApp.Models
{
    public partial class Course
    {
        public int CourseId { get; set; }

        public string? Title { get; set; }

        [Column("learning_objective")]
        public string? LearningObjective { get; set; }

        [Column("credit_points")]
        public int? CreditPoints { get; set; }

        [Column("difficulty_level")]
        public string? DifficultyLevel { get; set; }

        public string? Description { get; set; }

        public virtual ICollection<Module> Modules { get; set; } = new List<Module>();
    }
}