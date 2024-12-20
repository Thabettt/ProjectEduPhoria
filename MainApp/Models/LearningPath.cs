using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MainApp.Models
{
    public partial class LearningPath
    {
        [Key]
        public int PathId { get; set; }

        public int? LearnerId { get; set; }

        public int? ProfileId { get; set; }

        public string? CompletionStatus { get; set; }

        public string? CustomContent { get; set; }

        public string? AdaptiveRules { get; set; }

        public virtual PersonalizationProfile? PersonalizationProfile { get; set; }
    }
}