using MHWApp.Library.Model;
using Microsoft.Extensions.Options;
using MHWApp.Client.Utils;
using System.ComponentModel.DataAnnotations;
using MHWApp.Library.Enums;
using LegacyMaterialType = MHWApp.Library.Enums.LegacyMaterialType;

namespace MHWApp.Client.Pages.Admin.CategoryAdmin.Create
{
    public class CreateFormModel : IValidatableObject
    {
        [Required(ErrorMessage = "CurrentName must not be empty")]
        public string Name { get; set; } = string.Empty;

        public bool DisableToggleCheckboxes => string.IsNullOrEmpty(Name);
        public bool DisableArmorInputs => string.IsNullOrEmpty(Name) || !ArmorToggle;
        public bool DisableArmorPrefixText => string.IsNullOrEmpty(Name) || !ArmorToggle || !ArmorPrefixToggle;
        public bool DisableEntryInputs => string.IsNullOrEmpty(Name) || !EntryToggle;

        public bool ArmorToggle { get; set; } = false;
        public bool ArmorPrefixToggle { get; set; } = false;
        public bool EntryToggle { get; set; } = false;

        public bool RequiresGameExtension => ArmorToggle || EntryToggle;
        public string CustomArmorPrefix { get; set; } = string.Empty;
        public string ArmorPrefix => ArmorPrefixToggle ? CustomArmorPrefix : Name;

        public string HelmetSuffix { get; set; } = "Helmet";
        public string MailSuffix { get; set; } = "Mail";
        public string GreavesSuffix { get; set; } = "Greaves";

        public GameExtension? GeneralGameExtension { get; set; }
        public List<InventoryEntry> CommonEntryNames = new List<InventoryEntry>
        {
            new InventoryEntry { Id = -1, Name = LegacyMaterialType.Tail.ToString(), GameExtensionId = -1, Order = -1 },
            new InventoryEntry { Id = -1, Name = LegacyMaterialType.Fang.ToString(), GameExtensionId = -1, Order = -1 },
            new InventoryEntry { Id = -1, Name = LegacyMaterialType.Claw.ToString(), GameExtensionId = -1, Order = -1 },
            new InventoryEntry { Id = -1, Name = LegacyMaterialType.Pelt.ToString(), GameExtensionId = -1, Order = -1 },
            new InventoryEntry { Id = -1, Name = LegacyMaterialType.Nosebone.ToString(), GameExtensionId = -1, Order = -1 },
            new InventoryEntry { Id = -1, Name = LegacyMaterialType.Plate.ToString(), GameExtensionId = -1, Order = -1 }
        };
        public List<InventoryEntry> SelectedEntryNames = [];

        public bool ShowValidationMessages { get; set; } = true;
        
        public bool EntityAlreadyExistsFlag { get; set; } = false;
        public bool UnexpectedResponseFlag { get; set; } = false;

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (EntityAlreadyExistsFlag)
                yield return new ValidationResult("Category already exists!", [nameof(Name)]);

            if (UnexpectedResponseFlag)
                yield return new ValidationResult("Unexpected server response. Please reload page!", [nameof(Name)]);

            if ((ArmorToggle || EntryToggle) && 
                GeneralGameExtension is null)
                yield return new ValidationResult("Game extension is needed for armor set and/or inventory entries", [nameof(GeneralGameExtension)]);

            if (ArmorToggle)
            {
                if (ArmorPrefixToggle &&
                    CustomArmorPrefix == string.Empty)
                    yield return new ValidationResult("Alternative armor prefix can't be empty", [nameof(CustomArmorPrefix)]);

                if (HelmetSuffix == string.Empty)
                    yield return new ValidationResult("Helmet name can't be empty (prefix doesn't count)", [nameof(HelmetSuffix)]);

                if (MailSuffix == string.Empty)
                    yield return new ValidationResult("Mail name can't be empty (prefix doesn't count)", [nameof(MailSuffix)]);

                if (GreavesSuffix == string.Empty)
                    yield return new ValidationResult("Boots name can't be empty (prefix doesn't count)", [nameof(GreavesSuffix)]);
            }            
        }
    }
}
