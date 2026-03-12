using System.Collections.Generic;
using System.Linq;

namespace AvaloniaApplication7.ViewModels;

public class PersonRepository : IPersonRepository
{
    List<Person> persons;

    public PersonRepository()
    {
        persons = new List<Person>();
        persons.Add(new Person
        {
            Age = 20, Name = "John Doe 0" 
            , Email = "1@1.1"
        });
        persons.Add(new Person
        {
            Age = 21, Name = "John Doe 1" 
            , Email = "2@2.2"
        });
        persons.Add(new Person
        {
            Age = 22, Name = "John Doe 2" 
            , Email = "3@3.3"
        });
    }
    
    public IEnumerable<Person> GetAll()
    {
        return persons;
    }

    public void Add(Person person)
    {
        persons.Add(person);
    }

    public void Update(Person person)
    {
        var search = persons.FirstOrDefault(s=>s.Id == person.Id);
        int id = persons.IndexOf(search);
        persons[id] = person;
    }

    public void Delete(Person person)
    {
        var search = persons.FirstOrDefault(s=>s.Id == person.Id);
        persons.Remove(search);
    }

    public Person? GetById(string id)
    {
        var search = persons.FirstOrDefault(s=>s.Id == id);
        return search;
    }
}