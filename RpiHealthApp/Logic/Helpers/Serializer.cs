using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RpiHealthApp.Logic.Helpers
{
    public static class Serializer
    {
        public static string SerializeList(List<int> values)
        {
            return JsonConvert.SerializeObject(values);
        }

        public static List<int> DeserializeList(string json)
        {
            return JsonConvert.DeserializeObject<List<int>>(json);
        }
    }
}
