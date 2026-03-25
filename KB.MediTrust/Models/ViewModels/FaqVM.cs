using KB.MediTrust.Models.Entities;

namespace KB.MediTrust.Models.ViewModels
{
    public class FaqVM
    {
        public FaqPage? Page { get; set; } = new FaqPage();
        public IEnumerable<Faq> Faqs { get; set; } = new List<Faq>();
    }
}
