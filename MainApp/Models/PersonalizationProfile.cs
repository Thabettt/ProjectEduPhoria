using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MainApp.Models
{
    public partial class PersonalizationProfile
    {
        public int LearnerId { get; set; }

        [Key]
        public int ProfileId { get; set; }

        public string? PreferedContentType { get; set; }

        public string? EmotionalState { get; set; }

        public string? PersonalityType { get; set; }

        public virtual ICollection<LearningPath> LearningPaths { get; set; } = new List<LearningPath>();
    }
}