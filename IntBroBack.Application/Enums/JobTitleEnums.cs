namespace IntBroBack.Application.Enums;

public enum JobTitle
{
    FullstackDeveloper,
    BackendDeveloper,
    FrontendDeveloper,
    UXUIDesigner
}

public static class JobTitleExtensions
{
    public static IEnumerable<string> GetDisplayNames()
    {
        foreach (JobTitle title in Enum.GetValues<JobTitle>())
        {
            switch (title)
            {
                case JobTitle.FullstackDeveloper:
                    yield return "Fullstack Developer";
                    break;
                case JobTitle.BackendDeveloper:
                    yield return "Backend Developer";
                    break;
                case JobTitle.FrontendDeveloper:
                    yield return "Frontend Developer";
                    break;
                case JobTitle.UXUIDesigner:
                    yield return "UX/UI Designer";
                    break;
            }
        }
    }
}

public static class JobTitleHelper
{
    public static string GetDisplayName(JobTitle title)
    {
        return title switch
        {
            JobTitle.FullstackDeveloper => "Fullstack Developer",
            JobTitle.BackendDeveloper => "Backend Developer", 
            JobTitle.FrontendDeveloper => "Frontend Developer",
            JobTitle.UXUIDesigner => "UX/UI Designer",
            _ => title.ToString()
        };
    }
    
    public static JobTitle? FromDisplayName(string displayName)
    {
        return displayName switch
        {
            "Fullstack Developer" => JobTitle.FullstackDeveloper,
            "Backend Developer" => JobTitle.BackendDeveloper,
            "Frontend Developer" => JobTitle.FrontendDeveloper,
            "UX/UI Designer" => JobTitle.UXUIDesigner,
            _ => null
        };
    }
    
    public static List<string> GetAllDisplayNames()
    {
        return new List<string>
        {
            "Fullstack Developer",
            "Backend Developer", 
            "Frontend Developer",
            "UX/UI Designer"
        };
    }
}
