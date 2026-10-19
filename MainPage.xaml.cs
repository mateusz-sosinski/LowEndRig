namespace LowEndRig;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }
    private async void OnRigTapped(object sender, TappedEventArgs e)
    {
        string id = e.Parameter.ToString();
        await Shell.Current.GoToAsync($"{nameof(SzczegolyPage)}?id={id}");
    }
}
