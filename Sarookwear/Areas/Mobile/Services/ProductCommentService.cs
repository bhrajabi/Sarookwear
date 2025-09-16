using Sarookwear.Areas.Mobile.Interfaces;
using Sarookwear.Models.DBModels;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Sarookwear.Areas.Mobile.Services
{
    public class ProductCommentService : IProductCommentService
    {
        private readonly ApplicationDbContext db;

        public ProductCommentService()
        {
            this.db = new ApplicationDbContext();
        }

        public void AddComment(ProductComment comment)
        {
            db.ProductComments.Add(comment);
            db.SaveChanges();
        }

        public ProductComment Comment(int id)
        {
            return db.ProductComments.Where(x => x.Id == id).FirstOrDefault();
        }

        public IList<ProductComment> Comments(long productId)
        {
            return db.ProductComments.Where(x => x.ProductId == productId).ToList();
        }

        public IList<ProductComment> Comments(string userId, long productId)
        {
            return db.ProductComments.Where(x => x.ProductId == productId && x.UserId == userId).ToList();
        }

        public void DisLikeComment(int id, string userId)
        {

            var comment = Comment(id);
            var commentLike = db.CommentLikes.Where(x => x.CommentId == id && x.UserId == userId).FirstOrDefault();
            if (commentLike == null)
            {
                db.CommentLikes.Add(new ProductCommentLike
                {
                    CommentId = id,
                    Date = DateTime.Now,
                    UserId = userId,
                    DisLikeNumber = 1
                });
            }
            else
            {
                commentLike.DisLikeNumber += 1;
            }

            db.SaveChanges();
        }

        public void LikeComment(int id, string userId)
        {
            var comment = Comment(id);
            var commentLike = db.CommentLikes.Where(x => x.CommentId == id && x.UserId == userId).FirstOrDefault();
            if (commentLike == null)
            {
                db.CommentLikes.Add(new ProductCommentLike
                {
                    CommentId = id,
                    Date = DateTime.Now,
                    UserId = userId,
                    LikeNumber = 1
                });
            }
            else
            {
                commentLike.LikeNumber += 1;
            }

            db.SaveChanges();
        }
    }
}
