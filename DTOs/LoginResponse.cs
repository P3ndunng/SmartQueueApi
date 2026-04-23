namespace SmartQueue.DTOs
{
    public class ApiResponseData
    {
        public int UserID { get; set; }

        public int? DoctorID { get; set; }

        public int? PatientID { get; set; }

        public string Email { get; set; } = "";

        public string? FullName { get; set; } = "";

        public string Role { get; set; } = "";

        public string Token { get; set; } = "";
    }
}
