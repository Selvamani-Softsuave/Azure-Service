using System.Net;

namespace AzureServiceProject.Common.Response
{
    public class APIResponse
    {
        public HttpStatusCode StatusCode { get; set; }
        public string? ErrorMsg { get; set; }
        public string StatusMsg { get; set; } = null!;
        public string? Response { get; set; }
        public string Timestamp { get; set; } = DateTime.UtcNow.ToString();
    }
}
