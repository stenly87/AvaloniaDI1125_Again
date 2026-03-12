using System.Linq;

namespace AvaloniaApplication7.ViewModels;

public class StatisticsService : IStatisticsService
{
    private readonly IPersonRepository _personRepository;

    public StatisticsService(IPersonRepository personRepository)
    {
        _personRepository = personRepository;
    }
    
    public int GetTotalCount()
    {
        return _personRepository.GetAll().Count();
    }

    public double GetAverageAge()
    {
        double count = GetTotalCount();
        int ageTotal = _personRepository.GetAll()
            .Select(s=>s.Age)
            .Sum();
        return ageTotal / count;
    }

    public Person? GetOldestPerson()
    {
        return _personRepository.GetAll()
            .OrderByDescending(s => s.Age).
            FirstOrDefault();
    }

    public int GetCountByAgeRange(int minAge, int maxAge)
    {
       return _personRepository.GetAll()
            .Where(s => s.Age >= minAge && s.Age <= maxAge)
            .Count();
    }
}