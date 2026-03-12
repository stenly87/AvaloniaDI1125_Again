using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using AvaloniaApplication7.ViewModels;

namespace AvaloniaApplication7.Views;

public partial class PersonEditWindow : Window
{
    public PersonEditWindow()
    {
        InitializeComponent();
        DataContextChanged += (sender, args) =>
        {
            (DataContext as PersonEditViewModel).SetWinClose(Close);
        };
    }
}