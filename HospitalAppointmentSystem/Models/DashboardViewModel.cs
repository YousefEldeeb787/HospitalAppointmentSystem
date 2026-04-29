using System.Collections.Generic;

namespace HospitalAppointmentSystem.Models
{
    public class DashboardViewModel
    {
        public int DoctorsCount { get; set; }
        public int PatientsCount { get; set; }
        public int ServicesCount { get; set; }
        public int MessagesCount { get; set; }

        public List<Doctor> RecentDoctors { get; set; } = new();
        public List<Patient> RecentPatients { get; set; } = new();
        public List<Service> RecentServices { get; set; } = new();
    }
}
