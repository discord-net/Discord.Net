using Newtonsoft.Json;

namespace Discord.API;

internal class ColorPickerComponent : IInteractableComponent
{
    [JsonProperty("type")]
    public ComponentType Type { get; set; }

    [JsonProperty("id")]
    public Optional<int> Id { get; set; }

    [JsonProperty("custom_id")]
    public string CustomId { get; set; }

    [JsonProperty("required")]
    public Optional<bool> IsRequired { get; set; }

    [JsonProperty("default")]
    public Optional<uint?> Default { get; set; }

    [JsonProperty("value")]
    public Optional<uint?> Value { get; set; }

    public ColorPickerComponent() { }

    public ColorPickerComponent(Discord.ColorPickerComponent colorPicker)
    {
        Type = colorPicker.Type;
        Id = colorPicker.Id ?? Optional<int>.Unspecified;
        CustomId = colorPicker.CustomId;
        IsRequired = colorPicker.IsRequired ?? Optional<bool>.Unspecified;
        Default = colorPicker.DefaultColor?.RawValue ?? Optional<uint?>.Unspecified;
    }

    [JsonIgnore]
    string IInteractableComponent.CustomId => CustomId;

    [JsonIgnore]
    int? IMessageComponent.Id => Id.ToNullable();

    IMessageComponentBuilder IMessageComponent.ToBuilder() => null;
}
