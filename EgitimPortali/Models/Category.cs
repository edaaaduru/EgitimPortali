namespace EgitimPortali.Models
{
    public class Category : BaseEntity
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string Icon { get; set; }   // Font Awesome sınıfı, ör: fa-code

        public ICollection<Course> Courses { get; set; }
    }
}
