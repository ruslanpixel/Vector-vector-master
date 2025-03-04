using Newtonsoft.Json;

namespace MeisterSoft.Common
{
    public static class StringExtensions
    {
        public static T TryDeserializeObject<T>(this string serializedObject) where T : new()
        {
            if (serializedObject == null)
                return new T();

            try
            {
                return JsonConvert.DeserializeObject<T>(serializedObject);
            }
            catch
            {
                return new T();
            }
        }
    }
}
