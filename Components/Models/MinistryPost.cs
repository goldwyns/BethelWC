using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BethelWC.Components.Models
{
    public class MinistryPost
    {
        // Firebase data
        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        // "announcement" | "event" | "prayer"
        public string Type { get; set; } = string.Empty;

        // Used only for Events (optional)
        public string? ImageUrl { get; set; }

        // Sorting
        public DateTime DatePosted { get; set; } = DateTime.Now;
    }
}
