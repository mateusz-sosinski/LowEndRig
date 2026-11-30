using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LowEndRig.Models;
using LowEndRig.Services;

namespace LowEndRig.ViewModels;

public partial class FormularzViewModel : ObservableObject, IQueryAttributable
{
    private readonly RigDatabase _baza;
    private int _id = 0;

    [ObservableProperty]
    private string _tytulStrony = "Nowa konfiguracja";

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(ZapiszCommand))]
    private string _title = "";

    [ObservableProperty]
    private string _bladTytulu = "";

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(ZapiszCommand))]
    private string _bpmTekst = "";

    [ObservableProperty]
    private string _bladBpm = "";

    public List<string> Strojenia { get; } = new()
    {
        "Standard E",
        "Drop D",
        "D Standard",
        "Drop C",
        "Standard B"
    };

    [ObservableProperty]
    private string _tuning = "Standard E";

    [ObservableProperty]
    private double _ampGain = 5.0;

    [ObservableProperty]
    private double _ampBass = 5.0;

    [ObservableProperty]
    private double _ampMid = 5.0;

    [ObservableProperty]
    private double _ampTreble = 5.0;

    [ObservableProperty]
    private bool _isDropTuning = false;

    [ObservableProperty]
    private DateTime _lastPracticed = DateTime.Today;

    [ObservableProperty]
    private string? _imagePath;

    public FormularzViewModel(RigDatabase baza)
    {
        _baza = baza;
        Sprawdz();
    }

    partial void OnTitleChanged(string value) => Sprawdz();

    partial void OnBpmTekstChanged(string value) => Sprawdz();

    private void Sprawdz()
    {
        if (string.IsNullOrWhiteSpace(Title))
            BladTytulu = "Podaj tytul utworu";
        else
            BladTytulu = "";

        if (!int.TryParse(BpmTekst, out int bpm))
            BladBpm = "Wpisz tempo cyframi, np. 100";
        else if (bpm < 30 || bpm > 300)
            BladBpm = "Tempo musi byc od 30 do 300 BPM";
        else
            BladBpm = "";
    }

    private bool MoznaZapisac()
    {
        return string.IsNullOrEmpty(BladTytulu) && string.IsNullOrEmpty(BladBpm);
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("WybranyRig", out var obiekt) && obiekt is SongRig rig)
        {
            _id = rig.Id;
            TytulStrony = "Edycja";
            Title = rig.Title;
            BpmTekst = rig.Bpm.ToString();
            if (!Strojenia.Contains(rig.Tuning))
                Strojenia.Add(rig.Tuning);
            Tuning = rig.Tuning;
            AmpGain = rig.AmpGain;
            AmpBass = rig.AmpBass;
            AmpMid = rig.AmpMid;
            AmpTreble = rig.AmpTreble;
            IsDropTuning = rig.IsDropTuning;
            LastPracticed = rig.LastPracticed;
            ImagePath = rig.ImagePath;
            Sprawdz();
            ZapiszCommand.NotifyCanExecuteChanged();
        }
    }

    private async Task<string> ZapiszPlikZdjeciaAsync(FileResult plik)
    {
        string rozszerzenie = Path.GetExtension(plik.FileName);
        if (string.IsNullOrWhiteSpace(rozszerzenie))
            rozszerzenie = ".jpg";

        string nazwaPliku = $"rig_{Guid.NewGuid()}{rozszerzenie}";
        string sciezka = Path.Combine(FileSystem.AppDataDirectory, nazwaPliku);

        using Stream zrodlo = await plik.OpenReadAsync();
        using FileStream cel = File.OpenWrite(sciezka);
        await zrodlo.CopyToAsync(cel);

        return sciezka;
    }

    [RelayCommand]
    private async Task ZrobZdjecie()
    {
        var status = await Permissions.CheckStatusAsync<Permissions.Camera>();
        if (status != PermissionStatus.Granted)
        {
            status = await Permissions.RequestAsync<Permissions.Camera>();
        }

        if (status != PermissionStatus.Granted)
        {
            await Shell.Current.DisplayAlert(
                "Brak dostepu do aparatu",
                "Bez zgody na aparat mozesz wybrac zdjecie z galerii.",
                "OK");
            return;
        }

        if (!MediaPicker.Default.IsCaptureSupported)
        {
            await Shell.Current.DisplayAlert(
                "Aparat niedostepny",
                "To urzadzenie nie obsluguje aparatu. Wybierz zdjecie z galerii.",
                "OK");
            return;
        }

        var plik = await MediaPicker.Default.CapturePhotoAsync();
        if (plik == null)
            return;

        ImagePath = await ZapiszPlikZdjeciaAsync(plik);
    }

    [RelayCommand]
    private async Task WybierzZGalerii()
    {
        var plik = await MediaPicker.Default.PickPhotoAsync();
        if (plik == null)
            return;

        ImagePath = await ZapiszPlikZdjeciaAsync(plik);
    }

    [RelayCommand(CanExecute = nameof(MoznaZapisac))]
    private async Task Zapisz()
    {
        var rig = new SongRig
        {
            Id = _id,
            Title = Title.Trim(),
            Tuning = Tuning,
            Bpm = int.Parse(BpmTekst),
            AmpGain = Math.Round(AmpGain, 1),
            AmpBass = Math.Round(AmpBass, 1),
            AmpMid = Math.Round(AmpMid, 1),
            AmpTreble = Math.Round(AmpTreble, 1),
            IsDropTuning = IsDropTuning,
            LastPracticed = LastPracticed,
            ImagePath = string.IsNullOrWhiteSpace(ImagePath) ? null : ImagePath
        };

        await _baza.ZapiszAsync(rig);

        if (_id == 0)
            await Shell.Current.GoToAsync("..");
        else
            await Shell.Current.GoToAsync("../..");
    }

    [RelayCommand]
    private async Task Anuluj()
    {
        await Shell.Current.GoToAsync("..");
    }
}