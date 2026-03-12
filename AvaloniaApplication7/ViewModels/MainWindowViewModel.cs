using System;
using System.Collections.ObjectModel;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Controls.ApplicationLifetimes;
using AvaloniaApplication7.Views;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;

namespace AvaloniaApplication7.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly IServiceProvider _serviceProvider;
    private readonly IPersonRepository _personRepository;
    private readonly IStatisticsService _statisticsService;

    public MainWindowViewModel(IServiceProvider serviceProvider,
        IPersonRepository personRepository,
        IStatisticsService statisticsService)
    {
        _serviceProvider = serviceProvider;
        _personRepository = personRepository;
        _statisticsService = statisticsService;

        ViewPeople();
    }

    private void ViewPeople()
    {
        People = new ObservableCollection<Person>(_personRepository.GetAll());
        TotalCount = $"Всего людей: {_statisticsService.GetTotalCount()}";
        AverageAge = $"Средний возраст: {_statisticsService.GetAverageAge()}";
        Old = $"Самый старый пердун: {_statisticsService.GetOldestPerson()?.Name}";
    }

    [ObservableProperty]
    ObservableCollection<Person> _people;

    [ObservableProperty]
    private string totalCount;

    [ObservableProperty]
    private string averageAge;

    [ObservableProperty]
    private string old;
    [ObservableProperty]
    private int minAge;
    [ObservableProperty]
    private int maxAge;

    partial void OnMaxAgeChanged(int x)
    {
        CountFromMinToMax = $"Кол-во людей с возрастом от {MinAge} до {MaxAge}: {_statisticsService.GetCountByAgeRange(MinAge, MaxAge)}";        
    }
    
    partial void OnMinAgeChanged(int x)
    {
        CountFromMinToMax = $"Кол-во людей с возрастом от {MinAge} до {MaxAge}: {_statisticsService.GetCountByAgeRange(MinAge, MaxAge)}";
    }

    [ObservableProperty]
    private string countFromMinToMax;


    [RelayCommand]
    public async void AddPerson()
    {
        var vm = _serviceProvider.GetRequiredService<PersonEditViewModel>();
        var win = _serviceProvider.GetRequiredService<PersonEditWindow>();
        win.DataContext = vm;
        var main = (App.Current.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime).MainWindow;
        await win.ShowDialog(main);
        //продолжение после закрытия окна win
        ViewPeople();
    }
}