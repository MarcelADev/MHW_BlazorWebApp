using MHWApp.Library.Model;
using System.ComponentModel.DataAnnotations;

namespace MHWApp.Client.Pages.Admin.EditCategory
{
    public class CategoryCardFormModel : IValidatableObject
    {
        public string Name { get; set; } = string.Empty;
        public string NewName { get; set; } = string.Empty;
        public CategoryType Type { get; set; }
        public bool EntityAlreadyExistsFlag { get; set; }
        public bool EntityWasNullFlag { get; set; }
        public bool EntityWasNotFoundFlag { get; set; }
        public bool UnexpectedResponseFlag { get; set; }
        public bool CancelFlag { get; set; }

        public CategoryCardFormModel(Category category)
        {
            Name = NewName = category.Name;
            Type = category.Type;
        }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (string.IsNullOrWhiteSpace(NewName))
                yield return new ValidationResult("Name must not be empty", [nameof(NewName)]);
            if (Name.Equals(NewName, StringComparison.Ordinal) && !EntityAlreadyExistsFlag)
                yield return new ValidationResult("Nothing was changed", [nameof(NewName)]);
            if (EntityAlreadyExistsFlag)
                yield return new ValidationResult("Category already exists", [nameof(NewName)]);
            if (EntityWasNotFoundFlag)
                yield return new ValidationResult("Category was not found", [nameof(NewName)]);
            if (UnexpectedResponseFlag)
                yield return new ValidationResult("Unexpected server response", [nameof(NewName)]);
        }
    }
}