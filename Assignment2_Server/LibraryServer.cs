using Assignment2_Shared;
using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text.Json;

namespace Assignment2_Server
{
    public class LibraryServer
    {
        private readonly int port;

        public LibraryServer(int port)
        {
            this.port = port;
        }

        public void Start()
        {
            TcpListener listener = new TcpListener(IPAddress.Any, port);

            listener.Start();

            Console.WriteLine("Library server started.");
            Console.WriteLine("Listening on port " + port);

            while (true)
            {
                TcpClient client = listener.AcceptTcpClient();

                Console.WriteLine("Client connected.");

                NetworkStream stream = client.GetStream();

                StreamReader reader = new StreamReader(stream);
                StreamWriter writer = new StreamWriter(stream);

                writer.AutoFlush = true;

                string requestJson = reader.ReadLine();

                LibraryRequest request =
                    JsonSerializer.Deserialize<LibraryRequest>(requestJson);

                Console.WriteLine("Request received: " + request.RequestType);

                LibraryRequestHandler handler = new LibraryRequestHandler();

                LibraryResponse response = handler.HandleRequest(request);

                string responseJson = JsonSerializer.Serialize(response);

                writer.WriteLine(responseJson);

                client.Close();

                Console.WriteLine("Client disconnected.");
            }
        }
    }
}