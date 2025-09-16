using Sarookwear.Models.DBModels;
using System.Collections.Generic;

namespace Sarookwear.Areas.Mobile.Interfaces
{
    public interface IProductCommentService
    {
        void AddComment(ProductComment comment);
        IList<ProductComment> Comments(long productId);
        IList<ProductComment> Comments(string userId, long productId);
        ProductComment Comment(int id);
        void LikeComment(int id, string userId);
        void DisLikeComment(int id, string userId);
    }
}
