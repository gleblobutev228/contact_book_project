using System.Windows;
using ContactBook.Services;
using ContactBook.ViewModels;

namespace ContactBook;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        var viewModel = new MainViewModel(new ContactService());
        DataContext = viewModel;

        Loaded += async (_, _) => await viewModel.LoadCommand.ExecuteAsync(null);
    }
}
