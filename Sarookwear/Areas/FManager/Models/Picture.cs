using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

public class Picture
{
    public Picture()
    {
        SubItems = new HashSet<Picture>();
    }
    public int Id { get; set; }
    public string FileName { get; set; }
    [ForeignKey("Item")]
    public int? ParentId { get; set; }
    public string Path { get; set; }
    public Picture Item { get; set; }
    public virtual ICollection<Picture> SubItems { get; set; }
}