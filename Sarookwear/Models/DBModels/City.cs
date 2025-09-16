using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Sarookwear.Models.DBModels
{
    public class City
    {

        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Id { get; set; }

        public int? StateProvinceId { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; }

        public bool Published { get; set; }

        public int DisplayOrder { get; set; }

        [ForeignKey("StateProvinceId")]
        public virtual StateProvince StateProvince { get; set; }

        public virtual ICollection<ApplicationUser> Users { get; set; }
    }
}