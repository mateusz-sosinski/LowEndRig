using LowEndRig.ViewModels;

namespace LowEndRig;

public partial class SzczegolyPage : ContentPage
{
    public SzczegolyPage(SzczegolyViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}