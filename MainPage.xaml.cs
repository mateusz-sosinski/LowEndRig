using LowEndRig.Models;
using System.Collections.ObjectModel;

namespace LowEndRig;

public partial class MainPage : ContentPage
{
    public ObservableCollection<SongRig> SongRigs {get; } = new()
    {
        new SongRig {Title = "Killing in the Name", Tuning = "Drop D", Bpm = 89, AmpGain = 7.0, AmpBass = 8.0, AmpMid = 5.5, AmpTreble = 7.5, IsDropTuning = true, LastPracticed = new DateTime(2026, 10, 12)},
        new SongRig {Title = "Hysteria", Tuning = "Standard E", Bpm = 94, AmpGain = 9.0, AmpBass = 6.0, AmpMid = 8.0, AmpTreble = 6.0, IsDropTuning = false, LastPracticed = new DateTime(2026, 10, 15)},
        new SongRig {Title = "Bring Me to Life", Tuning = "Standard E", Bpm = 95, AmpGain = 7.5, AmpBass = 7.5, AmpMid = 5.0, AmpTreble = 6.5, IsDropTuning = false, LastPracticed = new DateTime(2026, 10, 18)},
        new SongRig {Title = "Supermassive Black Hole", Tuning = "Standard E", Bpm = 120, AmpGain = 8.5, AmpBass = 7.0, AmpMid = 7.0, AmpTreble = 6.0, IsDropTuning = false, LastPracticed = new DateTime(2026, 10, 20)},
        new SongRig {Title = "Creep", Tuning = "Standard E", Bpm = 92, AmpGain = 4.0, AmpBass = 8.0, AmpMid = 5.0, AmpTreble = 5.0, IsDropTuning = false, LastPracticed = new DateTime(2026, 10, 25)}
    };
    public MainPage()
    {
        InitializeComponent();
        BindingContext = this;
    }
    private async void OnRzeczWybrana(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not SongRig wybraneRig)
            return;
        await Shell.Current.GoToAsync(nameof(SzczegolyPage), new ShellNavigationQueryParameters
        {
            ["WybranyRig"] = wybraneRig
        });
        ((CollectionView)sender!).SelectedItem = null;
    }
    private void OnDodajClicked(object? sender, EventArgs e)
    {
        SongRigs.Add(new SongRig { 
            Title = "Nowy Utwor",
            Tuning = "Standard E",
            Bpm = 100,
            AmpGain = 5.0,
            AmpBass = 5.0,
            AmpMid = 5.0,
            AmpTreble = 5.0,
            IsDropTuning = false,
            LastPracticed = DateTime.Now,
        });
    }
    
}
