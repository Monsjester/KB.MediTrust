using KB.MediTrust.Models.Entities;

namespace KB.MediTrust.Models.ViewModels
{
    public class ServiceVM
    {
        public ServicePage? Page { get; set; } = new ServicePage();
        public IEnumerable<ServiceCategory>? Categories { get; set; } = new List<ServiceCategory>();
    }
}
