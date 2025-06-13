namespace PlacementPortal.DAL.ViewModels;

public class PaginationRequestDTO
{
    public string SearchFilter { get ; set ; } = "";

    public int CurrentPage { get ; set ; }

    public int PageSize { get ; set ; }

    public string SortColumn { get ; set ; } = "Id";

    public string SortOrder { get ; set ; } = "dsc";
}
