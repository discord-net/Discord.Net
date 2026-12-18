using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;

namespace Discord.Net.Converters
{
    internal class MessageComponentConverter : JsonConverter
    {
        public static MessageComponentConverter Instance => new ();

        public override bool CanRead => true;
        public override bool CanWrite => false;
        public override bool CanConvert(Type objectType) => true;
        public override void WriteJson(JsonWriter writer,
            object value, JsonSerializer serializer)
        {
            serializer.Serialize(writer, value);
        }

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            var jsonObject = JObject.Load(reader);
            var typeProperty = jsonObject["type"].Value<int>();

            IMessageComponent messageComponent;
            switch ((ComponentType)typeProperty)
            {
                case ComponentType.ActionRow:
                    messageComponent = new API.ActionRowComponent();
                    break;
                case ComponentType.Button:
                    messageComponent = new API.ButtonComponent();
                    break;
                case ComponentType.SelectMenu:
                case ComponentType.ChannelSelect:
                case ComponentType.MentionableSelect:
                case ComponentType.RoleSelect:
                case ComponentType.UserSelect:
                    messageComponent = new API.SelectMenuComponent{Type = (ComponentType)typeProperty};
                    break;
                case ComponentType.TextInput:
                    messageComponent = new API.TextInputComponent();
                    break;
                case ComponentType.TextDisplay:
                    messageComponent = new API.TextDisplayComponent();
                    break;
                case ComponentType.Thumbnail:
                    messageComponent = new API.ThumbnailComponent();
                    break;
                case ComponentType.Section:
                    messageComponent = new API.SectionComponent();
                    break;
                case ComponentType.MediaGallery:
                    messageComponent = new API.MediaGalleryComponent();
                    break;
                case ComponentType.Separator:
                    messageComponent = new API.SeparatorComponent();
                    break;
                case ComponentType.File:
                    messageComponent = new API.FileComponent();
                    break;
                case ComponentType.Container:
                    messageComponent = new API.ContainerComponent();
                    break;
                case ComponentType.Collapsible:
                    messageComponent = new API.CollapsibleComponent();
                    break;
                case ComponentType.Label:
                    messageComponent = new API.LabelComponent();
                    break;
                case ComponentType.FileUpload:
                    messageComponent = new API.FileUploadComponent();
                    break;
                case ComponentType.RadioGroup:
                    messageComponent = new API.RadioGroupComponent();
                    break;
                case ComponentType.CheckboxGroup:
                    messageComponent = new API.CheckboxGroupComponent();
                    break;
                case ComponentType.Checkbox:
                    messageComponent = new API.CheckboxComponent();
                    break;
                case ComponentType.ColorPicker:
                    messageComponent = new API.ColorPickerComponent();
                    break;
                case ComponentType.OverflowMenu:
                    messageComponent = new API.OverflowMenuComponent();
                    break;
                case ComponentType.MenuActionItem:
                    messageComponent = new API.MenuActionItemComponent();
                    break;
                default:
                    messageComponent = new API.UnknownComponent { RawType = typeProperty, RawJson = jsonObject.ToString() };
                    break;
            }
            serializer.Populate(jsonObject.CreateReader(), messageComponent);
            return messageComponent;
        }
    }
}
