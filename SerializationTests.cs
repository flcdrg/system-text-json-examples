using System.Text.Json;
using System.Text.Json.Serialization;

namespace Examples;

public class SerializationTests
{
    [Fact]
    public Task CanSerialize()
    {
        var dto = new Dto1 { RegularProperty = "John", IgnoredProperty = "Doe", InternalSetProperty = "Internal" };
        dto.UpdateBackingField("Smith");
        dto.UpdateAnotherBackingField("Johnson");
        var json = JsonSerializer.Serialize(dto, new JsonSerializerOptions
        {
            WriteIndented = true
        });
        
        return Verify(json);
    }

    [Fact]
    public Task CanDeserialize()
    {
        var json = """
        {
          "RegularProperty": "John",
          "AnotherPropertyWithBackingField": "Johnson",
          "_backingField": "Smith",
          "InternalSetProperty": "Internal"
        }
        """;
        
        var dto = JsonSerializer.Deserialize<Dto1>(json);
        
        return Verify(dto);
    }
}

public class Dto1
{
    public string RegularProperty { get; set; }

    [JsonIgnore]
    public string IgnoredProperty { get; set; }

    [JsonInclude]
    private string _backingField;

    [JsonIgnore]
    public string PropertyWithBackingField
    {
        get => _backingField;
    }

    public void UpdateBackingField(string value)
    {
        _backingField = value;
    }

    [JsonInclude]
    [JsonPropertyName("AnotherPropertyWithBackingField")]
    private string _anotherBackingField;

    [JsonIgnore]
    public string AnotherPropertyWithBackingField
    {
        get => _anotherBackingField;
    }

    public void UpdateAnotherBackingField(string value)
    {
        _anotherBackingField = value;
    }

    [JsonInclude]
    public string InternalSetProperty { get; internal set; }
}