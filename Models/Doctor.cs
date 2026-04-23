using System;

namespace SmartQueue.Models
{
    public class Doctor
    {
        public int DoctorID { get; set; }
        public string Name { get; set; } = "";
        public string Specialization { get; set; } = "";
        public int QueueLimit { get; set; }
        public string Status { get; set; } = "";
    }
}