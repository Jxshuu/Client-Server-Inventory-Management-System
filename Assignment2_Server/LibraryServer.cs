using System;
using System.IO;
using System.Net;
using System.Net.Sockets;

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

                string request = reader.ReadLine();

                Console.WriteLine("Client said: " + request);

                writer.WriteLine("Hello client, the server received: " + request);

                client.Close();

                Console.WriteLine("Client disconnected.");
            }
        }
    }
}