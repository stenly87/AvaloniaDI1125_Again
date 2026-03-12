namespace AvaloniaApplication7.ViewModels;

public interface IStatisticsService
{
    int GetTotalCount();
    double GetAverageAge();
    Person? GetOldestPerson();
    int GetCountByAgeRange(int minAge, int maxAge);
}