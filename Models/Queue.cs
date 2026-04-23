using System;

namespace SmartQueue.Models
{
    public class Queue
    {
        public int QueueID { get; set; }
        public int DoctorID { get; set; }
        public int PatientID { get; set; }
        public int QueueNumber { get; set; }
        public DateTime QueueDate{ get; set; }
        public string Status { get; set; } = "";
        public DateTime CreatedAt { get; set; }
        public Doctor? Doctor { get; set; }
        public Patient? Patient { get; set; }
    }
}