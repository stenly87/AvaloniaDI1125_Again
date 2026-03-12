using System.Collections.Generic;

namespace AvaloniaApplication7.ViewModels;

public interface IPersonRepository
{
    IEnumerable<Person> GetAll();
    void Add(Person person);
    void Update(Person person);
    void Delete(Person person);
    Person? GetById(string id);
}