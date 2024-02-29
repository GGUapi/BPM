using System.Text;

namespace OASWeb.ApiModels.Data
{
    public class DataTableModel<T>
    {
        public List<T> Items { get; set; }
        public int CurrentPage { get; set; } = 1;
        public int TotalPages { get; set; }
        public int PageSize { get; set; } = 6;
        public int LastPage => TotalPages;
        public int NextPage => CurrentPage < TotalPages ? CurrentPage + 1 : TotalPages;
        public int PreviousPage => CurrentPage > 1 ? CurrentPage - 1 : 1;
        public bool IsFirstPage => CurrentPage == 1;
        public bool IsLastPage => CurrentPage == TotalPages;

        public DataTableModel(List<T> items, int totalCount, int currentPage, int pageSize)
        {
            Items = new List<T>(items);
            CurrentPage = currentPage;
            PageSize = pageSize;
            TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
            Items = items.Skip(((currentPage - 1) * pageSize)).Take(pageSize).ToList();
        }
    }
}
