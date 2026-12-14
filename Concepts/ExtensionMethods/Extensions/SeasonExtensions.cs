namespace ExtensionMethods.Extensions;

public static class SeasonExtensions
{
    public static Season Next(this Season season)
    {
        int currentSeason = (int)season;
        int nextSeason = (currentSeason + 1) % Enum.GetNames(typeof(Season)).Length;
        
        return (Season)nextSeason;
    }
}