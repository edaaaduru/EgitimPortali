using System.ComponentModel.DataAnnotations;

namespace EgitimPortali.ViewModels
{
    public class BaseModel
    {
        public int Id { get; set; }

        [Display(Name = "Aktif")]
        public bool IsActive { get; set; }

        [Display(Name = "Oluşturulma")]
        public DateTime Created { get; set; }

        [Display(Name = "Güncellenme")]
        public DateTime Updated { get; set; }
    }
}
