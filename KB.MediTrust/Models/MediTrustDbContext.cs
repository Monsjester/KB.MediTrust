using KB.MediTrust.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace KB.MediTrust.Models
{
    public class MediTrustDbContext : DbContext
    {
        public MediTrustDbContext() { }
        public MediTrustDbContext(DbContextOptions<MediTrustDbContext> options) : base(options) { }

        public DbSet<AboutPage> AboutPages { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<AppointmentMessage> AppointmentMessages { get; set; }
        public DbSet<AppointmentProcessItem> AppointmentProcessItems { get; set; }
        public DbSet<CAItem> CAItems { get; set; }
        public DbSet<Certification> Certifications { get; set; }
        public DbSet<ContactMessage> ContactMessages { get; set; }
        public DbSet<ContactPage> ContactPages { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<DepartmentDetail> DepartmentDetails { get; set; }
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<EmergencyItem> EmergencyItems { get; set; }
        public DbSet<EmergencyQAItem> EmergencyQAItems { get; set; }
        public DbSet<Faq> Faqs { get; set; }
        public DbSet<FaqPage> FaqPages { get; set; }
        public DbSet<GalleryImage> GalleryImages { get; set; }
        public DbSet<HomePage> HomePages { get; set; }
        public DbSet<ImageCategory> ImageCategories { get; set; }
        public DbSet<Service> Services { get; set; }
        public DbSet<ServiceCard> ServiceCards { get; set; }
        public DbSet<ServiceCategory> ServiceCategories { get; set; }
        public DbSet<ServiceDetail> ServiceDetails { get; set; }
        public DbSet<ServicePage> ServicePages { get; set; }
        public DbSet<Testimonial> Testimonials { get; set; }
    }
}
