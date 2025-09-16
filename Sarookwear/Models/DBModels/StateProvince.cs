using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace Sarookwear.Models.DBModels
{
    public class StateProvince
    {
        public StateProvince()
        {
            City = new HashSet<City>();
        }
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; }

        public bool Published { get; set; }

        public int DisplayOrder { get; set; }

        public virtual ICollection<City> City { get; set; }
        public virtual ICollection<ApplicationUser> Users { get; set; }

    }
}