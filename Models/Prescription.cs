using System;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace Walgreens.Models
{
    public class Prescription
    {
        public int PrescriptionId { get; set; }

        [Required(ErrorMessage = "Medication Name is required")]
        public string MedicationName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Fill Status is required")]
        public string FillStatus { get; set; } = "New";

        [Required(ErrorMessage = "Cost is required")]
        [Range(0.01, 100000, ErrorMessage = "Cost must be greater than 0")]
        public double Cost { get; set; }

        [Required]
        public DateTime RequestTime { get; set; } = DateTime.Now;

        public string Slug
        {
            get
            {
                var input = MedicationName ?? string.Empty;
                var slug = Regex.Replace(input.ToLowerInvariant(), @"[^a-z0-9]+", "-").Trim('-');
                return slug;
            }
        }
    }
}
