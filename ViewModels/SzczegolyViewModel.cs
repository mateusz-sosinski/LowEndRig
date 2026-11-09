using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LowEndRig.Models;

namespace LowEndRig.ViewModels;

public partial class SzczegolyViewModel : ObservableObject, IQueryAttributable
{
    [ObservableProperty]
    private SongRig? _wybranyRig;

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("WybranyRig", out var odebranyRig))
        {
            WybranyRig = odebranyRig as SongRig;
        }
    }

    [RelayCommand]
    private async Task Wroc()
    {
        await Shell.Current.GoToAsync("..");
    }
}