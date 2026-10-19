namespace LowEndRig;
[QueryProperty(nameof(RigNumber), "id")]
public partial class SzczegolyPage : ContentPage
{
	private string _rigNumber;
	public string RigNumber
	{
		get => _rigNumber;
		set
		{
			_rigNumber = value;
			OnPropertyChanged();
			DisplayIdLabel.Text = $"Szczegó³y konfiguracji nr: {_rigNumber}";
		}
	}
	public SzczegolyPage()
	{
		InitializeComponent();
	}
	private async void OnBackButtonClicked(object sender, EventArgs e)
	{
		await Shell.Current.GoToAsync(RigNumber);
	}
}