using Assignment2_Shared;
using System.Threading.Tasks;

namespace Assignment2_Server
{
    public class RequestJob
    {
        public LibraryRequest Request { get; }

        public TaskCompletionSource<LibraryResponse> ResponseSource { get; }

        public RequestJob(LibraryRequest request)
        {
            Request = request;

            ResponseSource = new TaskCompletionSource<LibraryResponse>(
                TaskCreationOptions.RunContinuationsAsynchronously);
        }
    }
}