using LowEndRig.Models;

namespace LowEndRig;

[QueryProperty(nameof(RigParametr), "WybranyRig")]
public partial class SzczegolyPage : ContentPage
{
    public SongRig RigParametr
    {
        set => BindingContext = value;
    }

    public SzczegolyPage()
    {
        InitializeComponent();
    }

    private async void OnBackButtonClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}