namespace bazyDanych_lab9_p_wizualne.ViewModels;

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

public partial class MainWindowViewModel : ViewModelBase
{
    // Dane wniosku
    [ObservableProperty]
    private string cityDate;

    [ObservableProperty]
    private string nrAlbumu;

    [ObservableProperty]
    private string imie;

    [ObservableProperty]
    private string nazwisko;

    [ObservableProperty]
    private string semestrIRok;

    [ObservableProperty]
    private string kierunekIStopienStudiow;

    [ObservableProperty]
    private string przedmiot;

    [ObservableProperty]
    private string punkty;

    [ObservableProperty]
    private string prowadzacy;

    [ObservableProperty]
    private string uzasadnienie;

    [ObservableProperty]
    private string podpisStudenta;

    [ObservableProperty]
    private string decyzja;

    [ObservableProperty]
    private string statusMessage;

    [ObservableProperty]
    private System.Collections.ObjectModel.ObservableCollection<bazyDanych_lab9_p_wizualne.Models.Request> requestsList = new();

    [ObservableProperty]
    private bazyDanych_lab9_p_wizualne.Models.Request? selectedRequest;

    partial void OnSelectedRequestChanged(bazyDanych_lab9_p_wizualne.Models.Request? value)
    {
        if (value == null) return;
        CityDate = value.CityDate;
        NrAlbumu = value.NrAlbumu;
        Imie = value.Imie;
        Nazwisko = value.Nazwisko;
        SemestrIRok = value.SemestrIRok;
        KierunekIStopienStudiow = value.KierunekIStopienStudiow;
        Przedmiot = value.Przedmiot;
        Punkty = value.Punkty;
        Prowadzacy = value.Prowadzacy;
        Uzasadnienie = value.Uzasadnienie;
        PodpisStudenta = value.PodpisStudenta;
        Decyzja = value.Decyzja;
        StatusMessage = $"Wczytano wniosek: {value.DisplaySummary}";
    }

    private void RefreshList()
    {
        RequestsList.Clear();
        var all = _dbService.GetAllRequests();
        foreach (var req in all)
        {
            RequestsList.Add(req);
        }
    }

    private readonly bazyDanych_lab9_p_wizualne.Services.DatabaseService _dbService;

    public MainWindowViewModel()
    {
        _dbService = new bazyDanych_lab9_p_wizualne.Services.DatabaseService();
        RefreshList();
    }

    [RelayCommand]
    private void Save()
    {
        try
        {
            var req = new bazyDanych_lab9_p_wizualne.Models.Request
            {
                CityDate = CityDate,
                NrAlbumu = NrAlbumu,
                Imie = Imie,
                Nazwisko = Nazwisko,
                SemestrIRok = SemestrIRok,
                KierunekIStopienStudiow = KierunekIStopienStudiow,
                Przedmiot = Przedmiot,
                Punkty = Punkty,
                Prowadzacy = Prowadzacy,
                Uzasadnienie = Uzasadnienie,
                PodpisStudenta = PodpisStudenta,
                Decyzja = Decyzja
            };
            
            _dbService.SaveRequest(req);
            StatusMessage = "Zapisano wniosek do bazy pomyślnie!";
            
            RefreshList();
             
        }
        catch (System.Exception ex)
        {
            StatusMessage = $"Błąd zapisu: {ex.Message}";
        }
    }
}
