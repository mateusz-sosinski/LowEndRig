using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LowEndRig.Models;

namespace LowEndRig.ViewModels;

public partial class SongRigsViewModel : ObservableObject
{
    public ObservableCollection<SongRig> SongRigs { get; } = new()
    {
        new SongRig { Title = "Killing in the Name", Tuning = "Drop D", Bpm = 89, AmpGain = 7.0, AmpBass = 8.0, AmpMid = 5.5, AmpTreble = 7.5, IsDropTuning = true, LastPracticed = new DateTime(2026, 10, 12) },
        new SongRig { Title = "Hysteria", Tuning = "Standard E", Bpm = 94, AmpGain = 9.0, AmpBass = 6.0, AmpMid = 8.0, AmpTreble = 6.0, IsDropTuning = false, LastPracticed = new DateTime(2026, 10, 15) },
        new SongRig { Title = "Bring Me to Life", Tuning = "Standard E", Bpm = 95, AmpGain = 7.5, AmpBass = 7.5, AmpMid = 5.0, AmpTreble = 6.5, IsDropTuning = false, LastPracticed = new DateTime(2026, 10, 18) },
        new SongRig { Title = "Supermassive Black Hole", Tuning = "Standard E", Bpm = 120, AmpGain = 8.5, AmpBass = 7.0, AmpMid = 7.0, AmpTreble = 6.0, IsDropTuning = false, LastPracticed = new DateTime(2026, 10, 20) },
        new SongRig { Title = "Creep", Tuning = "Standard E", Bpm = 92, AmpGain = 4.0, AmpBass = 8.0, AmpMid = 5.0, AmpTreble = 5.0, IsDropTuning = false, LastPracticed = new DateTime(2026, 10, 25) }
    };

    [ObservableProperty]
    private int _liczbaKonfiguracji;

    public SongRigsViewModel()
    {
        LiczbaKonfiguracji = SongRigs.Count;
    }

    [RelayCommand]
    private void Dodaj()
    {
        SongRigs.Add(new SongRig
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
        });
        LiczbaKonfiguracji = SongRigs.Count;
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