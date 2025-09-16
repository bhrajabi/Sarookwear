using Sarookwear.Areas.cpanel.Models.ViewModel;
using Sarookwear.Models.DBModels;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Web;

namespace Sarookwear.Areas.cpanel.Models.ViewModel
{
    public class PagingList : IDisposable
    {
        public IEnumerable<object> Entity { get; set; }
        public PagingItem PagingItems { get; set; }
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (this.Entity != null)
                {
                    this.Entity = null;
                }
            }
        }

        ~PagingList()
        {
            Dispose(true);
        }
    }
    public class PagingItem
    {
        public int TotalItems { get; set; }
        public int PageNumbers { get; set; }
        public int Start { get; set; }
        public int End { get; set; }
        public int CurrentPage { get; set; }
    }

}