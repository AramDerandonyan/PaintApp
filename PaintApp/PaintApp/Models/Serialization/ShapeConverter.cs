using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Rectangle = PaintApp.Models.Shapes.Rectangle;
using System;
using System.Collections.Generic;
using PaintApp.Models.Shapes;

namespace PaintApp.Serialization
{
    public class ShapeConverter : JsonConverter
    {
        private const string TypeProperty = "ShapeType";

        public override bool CanConvert(Type objectType)
        {
            return typeof(Shape).IsAssignableFrom(objectType);
        }

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            if (value == null)
            {
                writer.WriteNull();
                return;
            }

            JObject obj = new JObject();
            obj.Add("ShapeType", value.GetType().Name);

            JObject shapeData = JObject.FromObject(value, new JsonSerializer
            {
                ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
                NullValueHandling = NullValueHandling.Ignore
            });

            foreach (var property in shapeData.Properties())
            {
                obj[property.Name] = property.Value;
            }

            obj.WriteTo(writer);
        }


        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            JObject obj = JObject.Load(reader);

            if (!obj.TryGetValue(TypeProperty, out JToken typeToken))
                throw new JsonSerializationException("Missing ShapeType discriminator.");

            string typeName = typeToken.ToString();
            Type targetType = typeName switch
            {
                nameof(Circle) => typeof(Circle),
                nameof(Rectangle) => typeof(Rectangle),
                nameof(Triangle) => typeof(Triangle),
                _ => throw new JsonSerializationException($"Unknown ShapeType: {typeName}")
            };

            var cleanSerializer = new JsonSerializer();
            return obj.ToObject(targetType, cleanSerializer);
        }

    }
}
