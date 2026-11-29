using System.ComponentModel.DataAnnotations;

namespace EgitimPortali.ViewModels
{
    public class CategoryModel : BaseModel
    {
        [Display(Name = "Kategori Adı")]
        [Required(ErrorMessage = "Kategori Adı Giriniz!")]
        [StringLength(100)]
        public string Name { get; set; }

        [Display(Name = "Açıklama")]
        public string Description { get; set; }

        [Display(Name = "İkon (Font Awesome)")]
        public string Icon { get; set; }

        public int CourseCount { get; set; }
    }
}
