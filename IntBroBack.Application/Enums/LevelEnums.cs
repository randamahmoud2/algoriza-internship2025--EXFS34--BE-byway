namespace IntBroBack.Application.Enums;

public enum Level
{
    Beginner,
    Intermediate,
    Advanced,
    Expert
}

public static class LevelExtensions
{
    public static IEnumerable<string> GetDisplayNames()
    {
        foreach (Level level in Enum.GetValues<Level>())
        {
            switch (level)
            {
                case Level.Beginner:
                    yield return "Beginner";
                    break;
                case Level.Intermediate:
                    yield return "Intermediate";
                    break;
                case Level.Advanced:
                    yield return "Advanced";
                    break;
                case Level.Expert:
                    yield return "Expert";
                    break;
            }
        }
    }
}

public static class LevelHelper
{
    public static string GetDisplayName(Level level)
    {
        return level switch
        {
            Level.Beginner => "Beginner",
            Level.Intermediate => "Intermediate",
            Level.Advanced => "Advanced",
            Level.Expert => "Expert",
            _ => level.ToString()
        };
    }
    
    public static Level? FromDisplayName(string displayName)
    {
        return displayName switch
        {
            "Beginner" => Level.Beginner,
            "Intermediate" => Level.Intermediate,
            "Advanced" => Level.Advanced,
            "Expert" => Level.Expert,
            _ => null
        };
    }
    
    public static List<string> GetAllDisplayNames()
    {
        return new List<string>
        {
            "Beginner",
            "Intermediate",
            "Advanced", 
            "Expert"
        };
    }
}




