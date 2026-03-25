using KB.MediTrust.Models.Entities;

namespace KB.MediTrust.Models.ViewModels
{
    public class HomePageVM
    {
        public HomePage? Page { get; set; } = new HomePage();
        public List<Certification> Certifications { get; set; } = new List<Certification>();
        public List<Department> Departments { get; set; } = new List<Department>();
        public List<Service> Services { get; set; } = new List<Service>();
        public List<Doctor> Doctors { get; set; } = new List<Doctor>();

    }
}
