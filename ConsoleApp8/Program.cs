using System;
using System.IO;
using System.Text.Json;
class Pracownik
{   
    public string Imie;
    public string Nazwisko;
    public int Wiek;
    public string Zawod;
    public string Wyksztalcenie;
    public string Adres;
    public bool CzyAwans;

    public Pracownik (string imie, string nazwisko, int wiek, string zawod, string wyksztalcenie, string adres, bool czyAwans)
    {
        Imie = imie;
        Nazwisko = nazwisko;
        Wiek = wiek;
        Zawod = zawod;
        Wyksztalcenie = wyksztalcenie;
        Adres = adres;
        CzyAwans = czyAwans;
    }
    public string Opis()
    {
        string awans = CzyAwans ? "Tak" : "Nie";

        return "--- KARTA PRACOWNIKA ---\n" +
               "Imię i nazwisko: " + Imie + " " + Nazwisko + "\n" +
               "Wiek: " + Wiek + "\n" +
               "Zawód: " + Zawod + "\n" +
               "Wyksztalcenie: " + Wyksztalcenie + "\n" +
               "Adres: " + Adres + "\n" +
               "Awans: " + awans;
    }
}

class Program
{
    static void Main()
    {
        Pracownik pracownik1 = new ("Bogdan", "Bogdanowicz", 36, "Elektryk", "Średnie", "Gdańsk, ul. Grunwaldzka", false);
        Pracownik pracownik2 = new("Mariusz", "Mariuszowicz", 44, "Tokarz", "Średnie", "Warszawa, ul. Elektryczna", false);
        Pracownik pracownik3 = new("Marek", "Markowski", 57, "Hydraulik", "Wyższe", "Wrocław, ul. Niska", false);
        Pracownik pracownik4 = new("Janusz", "Jankowski", 51, "Mechanik", "Średnie", "Szczecin, ul. Srebrna", true);
        List<Pracownik> pracownicy = [pracownik1, pracownik2, pracownik3, pracownik4];
        pracownicy.Add(pracownik1);

        Console.WriteLine(pracownicy[0].Wyksztalcenie);

        string json_lista = JsonSerializer.Serialize(pracownicy);
        File.WriteAllText("pracownicy.json", json_lista);
        Console.WriteLine("Serializacja zakończona");

        string json_fromlista = File.ReadAllText("pracownicy.json");
        List<Pracownik> zapisani_pracownicy = JsonSerializer.Deserialize<List<Pracownik>>(json_fromlista);
        Console.WriteLine("Deserializacja zakończona.");

        string opis = pracownicy.Opis();

        string plik = "parcownik.json";
        File.WriteAllText(plik, opis);

        string kolejnyplik = File.ReadAllText(plik);
        Console.WriteLine(kolejnyplik);
    }
}