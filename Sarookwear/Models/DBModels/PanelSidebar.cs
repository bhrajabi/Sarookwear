using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace Sarookwear.Models
{
    public class PanelSidebar
    {
        public PanelSidebar()
        {
            //Users = new HashSet<tbluser>();
        }
        public int Id { get; set; }
        [Display(Name = "دسته بندی")]

        [ForeignKey("Parent")]
        public int? ParentId { get; set; }
        [Required(ErrorMessage = "آدرس را وارد کنید", AllowEmptyStrings = false)]
        [Display(Name = "آدرس")]
        public string Url { get; set; }
        [Required(ErrorMessage = "عنوان را وارد کنید", AllowEmptyStrings = false)]
        [Display(Name = "عنوان")]
        public string Name { get; set; }
        [Display(Name = "آیکون")]
        public string Icon { get; set; }
        [Display(Name = "ترتیب نمایش")]
        public int DisplayOrder { get; set; }
        [Display(Name = "انتشار")]
        public bool Published { get; set; }

        public virtual PanelSidebar Parent { get; set; }
        public virtual ICollection<PanelSidebar> Childs { get; set; }
       // public virtual ICollection<tbluser> Users { get; set; }
    }

    
}