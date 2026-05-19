using Assignment2_Shared;
using System.IO;
using System.Net.Sockets;
using System.Text.Json;
using System.Threading.Tasks;

namespace Assignment2_WPF_GUI.ServerConnection
{
    public class LibraryServerClient
    {
        private readonly string serverIp;
        private readonly int port;

        public LibraryServerClient(string serverIp, int port)
        {
            this.serverIp = serverIp;
            this.port = port;
        }

        public async Task<LibraryResponse> SendRequestAsync(LibraryRequest request)
        {
            using TcpClient client = new TcpClient();

            await client.ConnectAsync(serverIp, port);

            using NetworkStream stream = client.GetStream();
            using StreamReader reader = new StreamReader(stream);
            using StreamWriter writer = new StreamWriter(stream);

            writer.AutoFlush = true;

            string requestJson = JsonSerializer.Serialize(request);

            await writer.WriteLineAsync(requestJson);

            string responseJson = await reader.ReadLineAsync();

            LibraryResponse response =
                JsonSerializer.Deserialize<LibraryResponse>(responseJson);

            return response;
        }
    }
}