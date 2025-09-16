using System.ComponentModel.DataAnnotations;

namespace Sarookwear.Models.DBModels
{
    public class SlideShow
    {
        [Key]
        public int Id { get; set; }

        [StringLength(200)]
        [Display(Name="عنوان")]
        public string Name { get; set; }
        [Display(Name = "انتشار")]
        public bool Published { get; set; }
        [Display(Name = "ترتیب نمایش")]
        public int? DisplayOrder { get; set; }
        [Display(Name = "تصویر")]
        public string Path { get; set; }
        [Display(Name = "لینک")]
        public string Url { get; set; }
    }
}