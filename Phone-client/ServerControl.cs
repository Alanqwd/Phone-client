using Client;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.WebSockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Client
{
    public static class ServerControl
    {
        private const string ServerUrl = "ws://localhost:9000";

        public static async Task<List<Phone>> GetPhones()
        {
            var request = new { command = "GetPhones" };
            var response = await SendRequest(request);
            return JsonConvert.DeserializeObject<List<Phone>>(response);
        }

        public static async Task<List<Company>> GetCompanies()
        {
            var request = new { command = "GetCompanies" };
            var response = await SendRequest(request);
            return JsonConvert.DeserializeObject<List<Company>>(response);
        }

        public static async Task<bool> AddPhone(Phone phone)
        {
            var request = new { command = "AddPhone", data = phone };
            var response = await SendRequest(request);
            var result = JsonConvert.DeserializeObject<Dictionary<string, object>>(response);
            return result.ContainsKey("success") && (bool)result["success"];
        }

        public static async Task<bool> UpdatePhone(Phone phone)
        {
            var request = new { command = "UpdatePhone", data = phone };
            var response = await SendRequest(request);
            var result = JsonConvert.DeserializeObject<Dictionary<string, object>>(response);
            return result.ContainsKey("success") && (bool)result["success"];
        }

        public static async Task<bool> DeletePhone(Phone phone)
        {
            var request = new { command = "DeletePhone", data = new { Id = phone.Id } };
            var response = await SendRequest(request);
            var result = JsonConvert.DeserializeObject<Dictionary<string, object>>(response);
            return result.ContainsKey("success") && (bool)result["success"];
        }

        private static async Task<string> SendRequest(object request)
        {
            using (var client = new ClientWebSocket())
            {
                try
                {
                    Console.WriteLine($"🔄 Подключение к {ServerUrl}...");
                    await client.ConnectAsync(new Uri(ServerUrl), CancellationToken.None);
                    Console.WriteLine("✅ Подключено!");

                    string jsonRequest = JsonConvert.SerializeObject(request);
                    byte[] requestBytes = Encoding.UTF8.GetBytes(jsonRequest);

                    await client.SendAsync(
                        new ArraySegment<byte>(requestBytes),
                        WebSocketMessageType.Text,
                        true,
                        CancellationToken.None);

                    byte[] buffer = new byte[1024 * 8];
                    var responseBuffer = new List<byte>();

                    WebSocketReceiveResult result;
                    do
                    {
                        result = await client.ReceiveAsync(new ArraySegment<byte>(buffer), CancellationToken.None);
                        if (result.MessageType == WebSocketMessageType.Text)
                        {
                            responseBuffer.AddRange(new ArraySegment<byte>(buffer, 0, result.Count));
                        }
                    } while (!result.EndOfMessage);

                    await client.CloseAsync(WebSocketCloseStatus.NormalClosure, "Закрытие", CancellationToken.None);

                    string response = Encoding.UTF8.GetString(responseBuffer.ToArray());
                    Console.WriteLine($"📥 Ответ: {response}");
                    return response;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"❌ Ошибка подключения: {ex.Message}");
                    Console.WriteLine($"🔍 Тип: {ex.GetType().Name}");
                    if (ex.InnerException != null)
                        Console.WriteLine($"🔗 Inner: {ex.InnerException.Message}");

                    throw new Exception($"Не удалось связаться с сервером: {ex.Message}", ex);
                }
            }
        }

    }
}