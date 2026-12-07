using MHWApp.Library.Model;
using System.ComponentModel.DataAnnotations;

namespace MHWApp.Client.Pages.Admin.EditCategory
{
    public class CategoryFormModel : IValidatableObject
    {
        private readonly List<Category> _categoryList;

        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public CategoryType Type { get; set; } = CategoryType.Monster;

        public bool EntityAlreadyExistsFlag { get; set; }
        public bool EntityWasNullFlag { get; set; }
        public bool UnexpectedResponseFlag { get; set; }

        public CategoryFormModel(List<Category> categoryList)
        {
            _categoryList = categoryList;
        }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (EntityAlreadyExistsFlag)
                yield return new ValidationResult("Category already exists", [nameof(Name)]);
            if (EntityWasNullFlag)
                yield return new ValidationResult("The server returned no category", [nameof(Name)]);
            if (UnexpectedResponseFlag)
                yield return new ValidationResult("Unexpected server response", [nameof(Name)]);
            if (string.IsNullOrWhiteSpace(Name))
                yield return new ValidationResult("Name must not be empty", [nameof(Name)]);
            if (_categoryList.Any(c => c.Name.Equals(Name, StringComparison.OrdinalIgnoreCase)))
                yield return new ValidationResult("Category already exists", [nameof(Name)]);
        }
    }
}
