using LowEndRig.ViewModels;

namespace LowEndRig;

public partial class FormularzPage : ContentPage
{
    public FormularzPage(FormularzViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}