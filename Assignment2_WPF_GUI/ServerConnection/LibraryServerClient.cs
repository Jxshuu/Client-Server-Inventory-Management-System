using System.IO;
using System.Net.Sockets;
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

        public async Task<string> SendMessageAsync(string message)
        {
            using TcpClient client = new TcpClient();

            await client.ConnectAsync(serverIp, port);

            using NetworkStream stream = client.GetStream();
            using StreamReader reader = new StreamReader(stream);
            using StreamWriter writer = new StreamWriter(stream);

            writer.AutoFlush = true;

            await writer.WriteLineAsync(message);

            string response = await reader.ReadLineAsync();

            return response;
        }
    }
}