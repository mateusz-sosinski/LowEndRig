using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LowEndRig.Models;
using LowEndRig.Services;

namespace LowEndRig.ViewModels;

public partial class SzczegolyViewModel : ObservableObject, IQueryAttributable
{
    [ObservableProperty]
    private SongRig? _wybranyRig;

    private readonly RigDatabase _baza;

    public SzczegolyViewModel(RigDatabase baza)
    {
        _baza = baza;
    }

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

    [RelayCommand]
    private async Task Edytuj()
    {
        if (WybranyRig == null) return;
        await Shell.Current.GoToAsync(nameof(FormularzPage), new ShellNavigationQueryParameters
        {
            ["WybranyRig"] = WybranyRig
        });
    }

    [RelayCommand]
    private async Task Usun()
    {
        if (WybranyRig == null) return;

        bool tak = await Shell.Current.DisplayAlert("Usunac?", WybranyRig.Title, "Tak", "Nie");
        if (!tak) return;

        await _baza.UsunAsync(WybranyRig);
        await Shell.Current.GoToAsync("..");
    }
}