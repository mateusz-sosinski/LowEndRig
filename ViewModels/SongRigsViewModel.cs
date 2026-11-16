using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LowEndRig.Models;
using LowEndRig.Services;

namespace LowEndRig.ViewModels;

public partial class SongRigsViewModel : ObservableObject
{
    public ObservableCollection<SongRig> SongRigs { get; } = new();

    [ObservableProperty]
    private int _liczbaKonfiguracji;

    private readonly RigDatabase _baza;

    public SongRigsViewModel(RigDatabase baza)
    {
        _baza = baza;
    }

    [RelayCommand]
    public async Task Wczytaj()
    {
        var zapisane = await _baza.PobierzWszystkieAsync();
        SongRigs.Clear();
        foreach (var rig in zapisane)
        {
            SongRigs.Add(rig);
        }
        LiczbaKonfiguracji = SongRigs.Count;
    }

    [RelayCommand]
    private async Task Dodaj()
    {
        var nowyRig = new SongRig
        {
            Title = "Nowy Utwor",
            Tuning = "Standard E",
            Bpm = 100,
            AmpGain = 5.0,
            AmpBass = 5.0,
            AmpMid = 5.0,
            AmpTreble = 5.0,
            IsDropTuning = false,
            LastPracticed = DateTime.Now
        };
        await _baza.ZapiszAsync(nowyRig);
        await Wczytaj();
    }

    [RelayCommand]
    private async Task PokazSzczegoly(SongRig wybraneRig)
    {
        if (wybraneRig == null) return;
        await Shell.Current.GoToAsync(nameof(SzczegolyPage), new ShellNavigationQueryParameters
        {
            ["WybranyRig"] = wybraneRig
        });
    }
}