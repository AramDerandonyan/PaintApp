using System.Collections.Generic;
using Newtonsoft.Json;
using PaintApp.Models.Shapes;

namespace PaintApp.Serialization
{
    public static class ShapeSerializer
    {
        private static readonly JsonSerializerSettings Settings = new JsonSerializerSettings
        {
            TypeNameHandling = TypeNameHandling.None,
            Formatting = Formatting.Indented,
            Converters = new List<JsonConverter> { new ShapeConverter() },
            ReferenceLoopHandling = ReferenceLoopHandling.Ignore
        };


        public static string SerializeShapes(List<Shape> shapes)
        {
            return JsonConvert.SerializeObject(shapes, Settings);
        }

        public static List<Shape> DeserializeShapes(string json)
        {
            return JsonConvert.DeserializeObject<List<Shape>>(json, Settings);
        }
    }
}
