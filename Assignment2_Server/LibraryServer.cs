using Assignment2_Shared;
using System;
using System.Collections.Concurrent;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text.Json;
using System.Threading.Tasks;

namespace Assignment2_Server
{
    public class LibraryServer
    {
        private readonly int port;
        private readonly LibraryRequestHandler handler;
        private readonly BlockingCollection<RequestJob> requestQueue;

        public LibraryServer(int port)
        {
            this.port = port;
            handler = new LibraryRequestHandler();
            requestQueue = new BlockingCollection<RequestJob>();
        }

        public void Start()
        {
            TcpListener listener = new TcpListener(IPAddress.Any, port);

            listener.Start();

            Console.WriteLine("Library server started.");
            Console.WriteLine("Listening on port " + port);

            Task.Run(ProcessRequestQueue);

            while (true)
            {
                TcpClient client = listener.AcceptTcpClient();

                Console.WriteLine("Client connected.");

                Task.Run(() => HandleClientAsync(client));
            }
        }

        private async Task HandleClientAsync(TcpClient client)
        {
            try
            {
                using NetworkStream stream = client.GetStream();
                using StreamReader reader = new StreamReader(stream);
                using StreamWriter writer = new StreamWriter(stream);

                writer.AutoFlush = true;

                string requestJson = await reader.ReadLineAsync();

                LibraryRequest request =
                    JsonSerializer.Deserialize<LibraryRequest>(requestJson);

                Console.WriteLine("Request received: " + request.RequestType);

                RequestJob job = new RequestJob(request);

                requestQueue.Add(job);

                Console.WriteLine("Request queued: " + request.RequestType);
                Console.WriteLine("Queue size: " + requestQueue.Count);

                LibraryResponse response = await job.ResponseSource.Task;

                string responseJson = JsonSerializer.Serialize(response);

                await writer.WriteLineAsync(responseJson);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error handling client: " + ex.Message);
            }
            finally
            {
                client.Close();
                Console.WriteLine("Client disconnected.");
            }
        }

        private void ProcessRequestQueue()
        {
            Console.WriteLine("Request queue processor started.");

            foreach (RequestJob job in requestQueue.GetConsumingEnumerable())
            {
                try
                {
                    Console.WriteLine("Processing request: " + job.Request.RequestType);

                    LibraryResponse response = handler.HandleRequest(job.Request);

                    job.ResponseSource.SetResult(response);

                    Console.WriteLine("Request completed: " + job.Request.RequestType);
                }
                catch (Exception ex)
                {
                    LibraryResponse errorResponse = new LibraryResponse
                    {
                        Success = false,
                        Message = "Server error: " + ex.Message
                    };

                    job.ResponseSource.SetResult(errorResponse);
                }
            }
        }
    }
}