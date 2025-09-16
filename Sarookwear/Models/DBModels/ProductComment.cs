using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Sarookwear.Models.DBModels
{
    public class ProductComment
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public DateTime Date { get; set; }
        public string Comment { get; set; }
        public long ProductId { get; set; }
        public bool Published { get; set; }

        public decimal VotNumber { get; set; }

        [ForeignKey("ProductId")]
        public virtual tblProduct Product { get; set; }

        [ForeignKey("UserId")]
        public virtual ApplicationUser User { get; set; }

        public virtual ICollection<ProductCommentLike> ProductCommentLikes { get; set; }
    }
    public class ProductCommentLike
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public int CommentId { get; set; }
        public DateTime Date { get; set; }
        public int LikeNumber { get; set; }
        public int DisLikeNumber { get; set; }


        [ForeignKey("CommentId")]
        public virtual ProductComment ProductComment { get; set; }

        [ForeignKey("UserId")]
        public virtual ApplicationUser User { get; set; }

    }
}