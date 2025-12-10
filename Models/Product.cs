using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ViewTask.Models
{
    public class Product : IValidatableObject
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is mandatory")]
        public string Name { get; set; }

       [Range(0d, 100000d, ErrorMessage = "Price must be between 0 and 100000")]
        public double Price { get; set; }

        public string? Description { get; set; } 

        public ProductType Type { get; set; } // Enum

        // Складна логіка валідації (опис залежить від імені)
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (!string.IsNullOrEmpty(Description))
            {
                if (Description.Length <= 2)
                {
                    yield return new ValidationResult(
                        "Description must be longer than 2 symbols", 
                        new[] { nameof(Description) });
                }

                if (string.IsNullOrEmpty(Name))
                {
                     // Якщо імені немає, ми не можемо перевірити, чи починається опис з нього
                }
                else 
                {
                    if (!Description.StartsWith(Name))
                    {
                        yield return new ValidationResult(
                            $"Description must start with the Name ({Name})", 
                            new[] { nameof(Description) });
                    }

                    if (Description == Name)
                    {
                        yield return new ValidationResult(
                            "Description cannot be equal to Name", 
                            new[] { nameof(Description) });
                    }
                }
            }
        }
    }
}