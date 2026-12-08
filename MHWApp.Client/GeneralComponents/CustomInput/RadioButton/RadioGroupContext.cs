using Microsoft.AspNetCore.Components;

namespace MHWApp.Client.GeneralComponents.CustomInput.RadioButton
{
    public class RadioGroupContext
    {
        public required string GroupName { get; init; }

        public int? Value { get; set; }

        public required EventCallback<int?> ValueChanged { get; set; }

        public async Task SelectValueAsync(int value)
        {
            if (Value == value)
                return;

            Value = value;

            await ValueChanged.InvokeAsync(value);
        }
    }
}
