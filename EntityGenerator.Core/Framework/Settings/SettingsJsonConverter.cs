using EntityGenerator.Core.Connector.Oracle;
using Wpf.Ui.Appearance;

namespace EntityGenerator.Core.Framework.Settings;

internal class ISettingsJsonConverter : SettingsJsonConverter<ISettings>
{

}

internal class SettingsJsonConverter : SettingsJsonConverter<Impl.Settings>
{

}

internal class SettingsJsonConverter<T> : JsonConverter<T>
    where T : ISettings
{
    public override T? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.StartObject)
        {
            throw new JsonException();
        }

        var settings = Activator.CreateInstance<T>();

        while (reader.Read())
        {
            if (reader.TokenType == JsonTokenType.EndObject)
            {
                return settings;
            }

            if (reader.TokenType == JsonTokenType.PropertyName)
            {
                var propertyName = reader.GetString();

                reader.Read();
                switch (propertyName)
                {
                    case nameof(settings.Theme):
                        settings.Theme = (ApplicationTheme)reader.GetInt32();
                        break;
                    case nameof(settings.Connections):
                        {
                            var propertyDict = new Dictionary<string, string>();

                            while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
                            {
                                if (reader.TokenType is JsonTokenType.EndObject)
                                {
                                    var (key, dbType) = propertyDict.FirstOrDefault(x => x.Key.Equals("DbType", StringComparison.OrdinalIgnoreCase));

                                    if (string.IsNullOrWhiteSpace(dbType))
                                    {
                                        throw new JsonException();
                                    }

                                    if (dbType == "3")
                                    {
                                        var conn = new OracleConnection
                                        {
                                            Id = propertyDict["Id"],
                                            Sort = int.Parse(propertyDict["Sort"]),
                                            DbType = SqlSugar.DbType.Oracle,
                                            Host = System.Net.IPAddress.Parse(propertyDict["Host"]),
                                            Port = int.Parse(propertyDict["Port"]),
                                            Database = propertyDict["Database"],
                                            Mode = (OracleInstanceLocateMode)int.Parse(propertyDict["Mode"]),
                                            Username = propertyDict["Username"],
                                            Password = propertyDict["Password"]
                                        };

                                        settings.Connections.Add(conn);
                                    }

                                    propertyDict.Clear();
                                }

                                if (reader.TokenType is JsonTokenType.StartObject)
                                {
                                    reader.Read();
                                }

                                if (reader.TokenType is JsonTokenType.PropertyName)
                                {
                                    var connectionProperyName = reader.GetString()!;

                                    reader.Read();

                                    var value = reader.TokenType switch
                                    {
                                        JsonTokenType.None => throw new NotImplementedException(),
                                        JsonTokenType.StartObject => throw new NotImplementedException(),
                                        JsonTokenType.EndObject => throw new NotImplementedException(),
                                        JsonTokenType.StartArray => throw new NotImplementedException(),
                                        JsonTokenType.EndArray => throw new NotImplementedException(),
                                        JsonTokenType.PropertyName => throw new NotImplementedException(),
                                        JsonTokenType.Comment => throw new NotImplementedException(),
                                        JsonTokenType.String => reader.GetString(),
                                        JsonTokenType.Number => reader.GetInt32().ToString(),
                                        JsonTokenType.True => throw new NotImplementedException(),
                                        JsonTokenType.False => throw new NotImplementedException(),
                                        JsonTokenType.Null => throw new NotImplementedException(),
                                        _ => throw new NotImplementedException(),
                                    };

                                    propertyDict.Add(connectionProperyName, value!);
                                }
                            }
                        }

                        break;
                };
            }
        }

        throw new JsonException();
    }

    public override void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options)
    {
        writer.WriteStartObject();

        writer.WriteNumber(nameof(value.Theme), Convert.ToDecimal(value.Theme));

        writer.WriteStartArray(nameof(value.Connections));
        foreach (var item in value.Connections)
        {
            writer.WriteStartObject();

            if (item is OracleConnection oracle)
            {
                writer.WriteString(nameof(oracle.Id), oracle.Id);
                writer.WriteNumber(nameof(oracle.Sort), oracle.Sort);
                writer.WriteNumber(nameof(oracle.DbType), Convert.ToDecimal(oracle.DbType));
                writer.WriteString(nameof(oracle.Host), oracle.Host.ToString());
                writer.WriteNumber(nameof(oracle.Port), oracle.Port);
                writer.WriteString(nameof(oracle.Database), oracle.Database);
                writer.WriteNumber(nameof(oracle.Mode), Convert.ToDecimal(oracle.Mode));
                writer.WriteString(nameof(oracle.Username), oracle.Username);
                writer.WriteString(nameof(oracle.Password), oracle.Password);
            }

            writer.WriteEndObject();
        }

        writer.WriteEndArray();

        writer.WriteEndObject();
    }
}