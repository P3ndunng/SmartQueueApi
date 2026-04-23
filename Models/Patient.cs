using System;

namespace SmartQueue.Models
{
    public class Patient
    {
        public int PatientID { get; set; }
        public int UserID { get; set; }
        public string FullName { get; set; } = "";
        public string PhoneNumber { get; set;} = "";
        public DateTime DateOfBirth { get; set;}
        public string Address { get; set; } = "";
    }
}
