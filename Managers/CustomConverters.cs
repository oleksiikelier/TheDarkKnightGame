using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using TheDarkKnight.Game.Environment;
using TheDarkKnight.Game.Items;

namespace TheDarkKnight.Managers;

public class Array2DConverter : JsonConverterFactory
{
    public override bool CanConvert(Type typeToConvert) => typeToConvert.IsArray && typeToConvert.GetArrayRank() == 2;

    public override JsonConverter CreateConverter(Type type, JsonSerializerOptions options) =>
        (JsonConverter)Activator.CreateInstance(
            typeof(Array2DConverterInner<>).MakeGenericType(new [] { type.GetElementType() }),
            BindingFlags.Instance | BindingFlags.Public,
            binder: null,
            args: new object[] { options },
            culture: null);         
    
    class Array2DConverterInner<T> : JsonConverter<T [,]>
    {
        readonly JsonConverter<T> _valueConverter;

        public Array2DConverterInner(JsonSerializerOptions options) =>
            this._valueConverter = (typeof(T) == typeof(object) ? null : (JsonConverter<T>)options.GetConverter(typeof(T))); // Encountered a bug using the builtin ObjectConverter 
        
        public override void Write(Utf8JsonWriter writer, T [,] array, JsonSerializerOptions options)
        {
            // Adapted from this answer https://stackoverflow.com/a/25995025/3744182
            // By https://stackoverflow.com/users/3258160/pedro
            // To https://stackoverflow.com/questions/21986909/convert-multidimensional-array-to-jagged-array-in-c-sharp
            var rowsFirstIndex = array.GetLowerBound(0);
            var rowsLastIndex = array.GetUpperBound(0);
            var columnsFirstIndex = array.GetLowerBound(1);
            var columnsLastIndex = array.GetUpperBound(1);

            writer.WriteStartArray();
            for (var i = rowsFirstIndex; i <= rowsLastIndex; i++)
            {
                writer.WriteStartArray();
                for (var j = columnsFirstIndex; j <= columnsLastIndex; j++)
                    _valueConverter.WriteOrSerialize(writer, array[i, j], options);
                writer.WriteEndArray();
            }
            writer.WriteEndArray();
        }
        
        public override T [,] Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
            JsonSerializer.Deserialize<List<List<T>>>(ref reader, options)?.To2D();
    }
}

public static partial class ArrayExtensions
{
    public static T[,] To2D<T>(this List<List<T>> source)
    {
        // Adapted from this answer https://stackoverflow.com/a/26291720/3744182
        // By https://stackoverflow.com/users/3909293/diligent-key-presser
        // To https://stackoverflow.com/questions/26291609/converting-jagged-array-to-2d-array-c-sharp
        var firstDim = source.Count;
        var secondDim = source.Select(row => row.Count).FirstOrDefault();
        if (!source.All(row => row.Count == secondDim))
            throw new InvalidOperationException();
        var result = new T[firstDim, secondDim];
        for (var i = 0; i < firstDim; i++)
        for (int j = 0, count = source[i].Count; j < count; j++)
            result[i, j] = source[i][j];
        return result;
    }
}   

public static class JsonSerializerExtensions
{
    public static void WriteOrSerialize<T>(this JsonConverter<T> converter, Utf8JsonWriter writer, T value, JsonSerializerOptions options)
    {
        if (converter != null)
            converter.Write(writer, value, options);
        else
            JsonSerializer.Serialize(writer, value, typeof(T), options);
    }
}

public class ChestItemsConverter : JsonConverter<ChestItems>
{
    public override ChestItems Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        // Deserialize the JSON into a temporary object
        var jsonObject = JsonSerializer.Deserialize<Dictionary<string, List<ItemSubType>>>(ref reader, options);

        // Get the singleton instance
        var chestItems = ChestItems.Instance;

        // Update the singleton's state with the deserialized data
        if (jsonObject != null && jsonObject.TryGetValue("AvailableItems", out var value))
        {
            chestItems.UpdateState(value);
        }

        return chestItems;
    }

    public override void Write(Utf8JsonWriter writer, ChestItems value, JsonSerializerOptions options)
    {
        // Serialize the singleton's state
        writer.WriteStartObject();
        writer.WritePropertyName("AvailableItems");
        JsonSerializer.Serialize(writer, value.AvailableItems, options);
        writer.WriteEndObject();
    }
}

public class DictionaryWithANonPrimitiveKeyConverter<TKey, TValue> : JsonConverter<Dictionary<TKey, TValue>>
{
    public override bool CanConvert(Type typeToConvert)
    {
        return typeToConvert == typeof(Dictionary<TKey, TValue>);
    }

    public override Dictionary<TKey, TValue> Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.StartArray)
        {
            throw new JsonException($"Expected to start with an array, but got {reader.TokenType}.");
        }

        var dictionary = new Dictionary<TKey, TValue>();

        while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
        {
            if (reader.TokenType != JsonTokenType.StartArray)
            {
                throw new JsonException($"Expected to start with an array, but got {reader.TokenType}.");
            }

            TKey key = default;
            TValue value = default;

            reader.Read();
            key = JsonSerializer.Deserialize<TKey>(ref reader, options);

            reader.Read();
            value = JsonSerializer.Deserialize<TValue>(ref reader, options);
            // Black Magic:
            // We only use this with <ItemData,int> where the deserialized int doesn't advance the reader, so we do. 
            reader.Read();
            
            dictionary.Add(key, value);

            if (reader.TokenType != JsonTokenType.EndArray)
            {
                throw new JsonException($"Expected to end an array, but got {reader.TokenType}.");
            }
        }

        return dictionary;
    }

    public override void Write(Utf8JsonWriter writer, Dictionary<TKey, TValue> value, JsonSerializerOptions options)
    {
        writer.WriteStartArray();

        foreach (var (key, val) in value)
        {
            writer.WriteStartArray();
            JsonSerializer.Serialize(writer, key, options);
            JsonSerializer.Serialize(writer, val, options);
            writer.WriteEndArray();
        }

        writer.WriteEndArray();
    }
}
