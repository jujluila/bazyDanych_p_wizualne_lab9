using System;

namespace bazyDanych_lab9_p_wizualne.Models;

public class Request
{
    public int Id { get; set; }
    public string CityDate { get; set; }
    public string NrAlbumu { get; set; }
    public string Imie { get; set; }
    public string Nazwisko { get; set; }
    public string SemestrIRok { get; set; }
    public string KierunekIStopienStudiow { get; set; }
    public string Przedmiot { get; set; }
    public string Punkty { get; set; }
    public string Prowadzacy { get; set; }
    public string Uzasadnienie { get; set; }
    public string PodpisStudenta { get; set; }
    public string Decyzja { get; set; }
    public DateTime CreatedAt { get; set; }

    public string DisplaySummary => $"{Id}: {Imie} {Nazwisko} - {Przedmiot}";
}
