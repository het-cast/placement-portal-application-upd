namespace PlacementPortal.DAL.ViewModels;

public class JobFiltersDTO
{
    public decimal MinCgpaRequired { get ; set ; }

    public int MaxBacklogsAllowed { get ; set ; }

    public decimal MinPackage { get ; set ; }

    public decimal MaxPackage { get ; set ; }

    public string JobDomain { get ; set ; }
}

