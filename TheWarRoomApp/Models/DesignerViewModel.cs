using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace TheWarRoomApp.Models
{
    // The play designer page. The same page draws a new or changed formation, a new or changed play,
    // a change that is being revised while it waits for approval, and a rejected change that is sent again.
    public class DesignerViewModel
    {
        [Required(ErrorMessage = "Name is required.")]
        [StringLength(60, ErrorMessage = "Name can't exceed 60 characters.")]
        public string Name { get; set; } = string.Empty;

        // The drawing. The designer script keeps it in a hidden field of the form.
        [Required(ErrorMessage = "The diagram is missing.")]
        public string DiagramJson { get; set; } = string.Empty;

        [StringLength(1000, ErrorMessage = "Notes can't exceed 1000 characters.")]
        [Display(Name = "Coaching notes")]
        public string? Notes { get; set; }

        // The version of the formation or play the drawing was started from (empty for a new one)
        public int? Version { get; set; }

        // The name under which the browser keeps an unsaved copy of the drawing
        public string? DraftKey { get; set; }

        // What the page shows around the drawing. Filled in by the controller, never read from the form.
        [BindNever]
        [ValidateNever]
        public DesignerPage Page { get; set; } = new DesignerPage();
    }
}
