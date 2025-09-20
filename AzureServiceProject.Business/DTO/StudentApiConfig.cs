namespace AzureServiceProject.Business.DTO
{
    public class StudentApiConfig
    {
        public string? BaseUrl { get; set; } = "";
        public string? GetStudentsEndpoint { get; set; } = "";
        public string? GetStudentByIdEndpoint { get; set; } = "";
        public string? AddStudentEndpoint { get; set; } =   "";
        public string? UpdateStudentEndpoint { get; set; } = "";
    }
}
