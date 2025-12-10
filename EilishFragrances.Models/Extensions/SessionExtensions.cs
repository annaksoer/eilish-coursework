using Microsoft.AspNetCore.Http;
using System.Text.Json;

namespace EilishFragrances.Extensions
{
    public static class SessionExtensions
    {
        // Метод, щоб записати об'єкт у сесію
        public static void SetObjectAsJson(this ISession session, string key, object value)
        {
            session.SetString(key, JsonSerializer.Serialize(value));
        }

        // Метод, щоб дістати об'єкт із сесії
        public static T GetObjectFromJson<T>(this ISession session, string key)
        {
            var value = session.GetString(key);
            return value == null ? default(T) : JsonSerializer.Deserialize<T>(value);
        }
    }
}