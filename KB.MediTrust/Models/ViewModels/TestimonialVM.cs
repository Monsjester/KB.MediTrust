using KB.MediTrust.Models.Entities;

namespace KB.MediTrust.Models.ViewModels
{
    public class TestimonialVM
    {
        public IEnumerable<Testimonial> FirstSection { get; set; } = new List<Testimonial>();
        public IEnumerable<Testimonial> SecondSection { get; set; } = new List<Testimonial>();
    }
}
