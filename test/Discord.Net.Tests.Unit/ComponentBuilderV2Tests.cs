using Discord.Rest;
using Xunit;

namespace Discord
{
    /// <summary>
    ///     Tests the <see cref="Discord.ComponentBuilderV2"/> class.
    /// </summary>
    public class ComponentBuilderV2Tests
    {
        public static TheoryData<ComponentBuilderV2, string> JsonExamples =>
            new()
            {
                {
                    new ComponentBuilderV2()
                        .WithTextDisplay("example"),
                    """
                    {
                      "components": [
                        {
                          "type": 10,
                          "content": "example"
                        }
                      ]
                    }
                    """
                },
                {

                    new ComponentBuilderV2()
                        .WithActionRow(r => r.WithButton(label: "example", customId: "example")),
                    """
                    {
                      "components": [
                        {
                          "type": 1,
                          "components": [
                            {
                              "type": 2,
                              "style": 1,
                              "label": "example",
                              "custom_id": "example",
                              "url": null,
                              "disabled": false
                            }
                          ]
                        }
                      ]
                    }
                    """
                }
            };

        /// <summary>
        ///     Tests the JSON serialization.
        /// </summary>
        [Theory]
        [MemberData(nameof(JsonExamples))]
        public void ToJsonString(ComponentBuilderV2 builder, string expectedJson)
        {
            var actualJson = builder.ToJsonString();
            Assert.Equal(actualJson, expectedJson);
        }

        /// <summary>
        ///     Tests the JSON deserialization.
        /// </summary>
        [Theory]
        [MemberData(nameof(JsonExamples))]
        public void Parse(ComponentBuilderV2 expectedBuilder, string json)
        {
            var actualBuilder = ComponentBuilderV2Utils.Parse(json);
            Assert.Equivalent(actualBuilder, expectedBuilder);
        }
    }
}
