using System;
using AvaloniaApplication7.Views;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AvaloniaApplication7.ViewModels;

public partial class PersonEditViewModel : ViewModelBase
{
    private readonly IPersonRepository _personRepository;

    [ObservableProperty]
    Person person;

    public PersonEditViewModel(IPersonRepository  personRepository)
    {
        _personRepository = personRepository;
        Person = new Person();
    }

    [RelayCommand]
    public void SaveClose()
    {
        _personRepository.Add(Person);
        close();
    }

    private Action close;
    public void SetWinClose(Action close)
    {
        this.close = close;
    }
}