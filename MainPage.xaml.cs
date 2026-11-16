using LowEndRig.ViewModels;

namespace LowEndRig;

public partial class MainPage : ContentPage
{
    private readonly SongRigsViewModel _viewModel;

    public MainPage(SongRigsViewModel viewModel)
    {
        InitializeComponent();

        
        _viewModel = viewModel;
        BindingContext = _viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

       
        if (_viewModel != null)
        {
            await _viewModel.WczytajCommand.ExecuteAsync(null);
        }
    }
}