using LowEndRig.ViewModels;

namespace LowEndRig;

public partial class MainPage : ContentPage
{
    public MainPage(SongRigsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}