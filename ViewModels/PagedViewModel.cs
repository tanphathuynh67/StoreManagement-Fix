using System.Collections.Generic;

namespace StoreManagement.ViewModels
{
    public class PagedViewModel<T>
    {
        public List<T> Items { get; set; } = new List<T>();
        public int Page { get; set; }
        public int PageSize { get; set; } = 10;
        public int Total { get; set; }
        public int PageCount => PageSize > 0 ? (int)System.Math.Ceiling(Total / (double)PageSize) : 0;
    }
}
