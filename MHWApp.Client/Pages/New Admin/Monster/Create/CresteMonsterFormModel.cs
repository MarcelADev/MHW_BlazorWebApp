using MHWApp.Library.Model;
using System.ComponentModel.DataAnnotations;

namespace MHWApp.Client.Pages.New_Admin.Monster.Create
{
    public class CresteMonsterFormModel : IValidatableObject
    {
        /// <summary>
        /// Property to disable the game extension select
        /// </summary>
        public bool DisableGameExtensionSelect = false;

        /// <summary>
        /// Property to disable the base monster material multi select
        /// </summary>
        public bool DisableBaseMonsterMaterialMultiSelect = false;

        /// <summary>
        /// Property that stores the name of the monster
        /// </summary>
        [Required(ErrorMessage = "CurrentName must not be empty")]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Property that stores the selected game extension
        /// </summary>
        public GameExtension? GameExtension { get; set; }

        /// <summary>
        /// Property that stores all base monster materials
        /// </summary>
        public List<BaseMonsterMaterial>? BaseMonsterMaterials { get; set; }

        /// <summary>
        /// Property that stores all selected base monster materials
        /// </summary>
        public List<BaseMonsterMaterial> SelectedBaseMonsterMaterials { get; set; } = [];

        /// <summary>
        /// This flag can be set to true, if the server returns a entity already exists response
        /// </summary>
        public bool EntityAlreadyExistsFlag { get; set; } = false;
        /// <summary>
        /// This flag can be set to true, if the server sends an unexpected response
        /// </summary>
        public bool UnexpectedResponseFlag { get; set; } = false;

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (EntityAlreadyExistsFlag)
                yield return new ValidationResult("Monster already exists!", [nameof(Name)]);

            if (UnexpectedResponseFlag)
                yield return new ValidationResult("Unexpected server response. Please reload page!", [nameof(Name)]);

            if (GameExtension is null)
                yield return new ValidationResult("Game extension is needed!", [nameof(GameExtension)]);
        }
    }
}
