using System;
using System.Collections.Generic;

class GraKomputerowa
{
    // Pola
    public string tytul;
    public string platforma;
    public string gatunek;
    public int rokWydania;
    public string producent;
    public string opis;
    public string wymaganiaSprzetowe;
    public List<string> recenzje;

    private bool rozpocznieta;
    private bool ukonczona;

    // Konstruktor
    public GraKomputerowa(string tytul, string platforma, string gatunek, int rokWydania,
                          string producent, string opis, string wymaganiaSprzetowe)
    {
        this.tytul = tytul;
        this.platforma = platforma;
        this.gatunek = gatunek;
        this.rokWydania = rokWydania;
        this.producent = producent;
        this.opis = opis;
        this.wymaganiaSprzetowe = wymaganiaSprzetowe;

        recenzje = new List<string>();
        rozpocznieta = false;
        ukonczona = false;
    }

    // Metody

    public void Zagraj()
    {
        rozpocznieta = true;
        Console.WriteLine("Rozpoczeto gre: " + tytul);
    }

    public void ZapiszGre()
    {
        if (rozpocznieta)
            Console.WriteLine("Stan gry '" + tytul + "' zostal zapisany.");
        else
            Console.WriteLine("Nie mozna zapisac gry, bo nie zostala uruchomiona.");
    }

    public void WczytajGre()
    {
        Console.WriteLine("Wczytano zapisany stan gry: " + tytul);
    }

    public void UkonczGre()
    {
        if (rozpocznieta)
        {
            ukonczona = true;
            Console.WriteLine("Gra '" + tytul + "' zostala ukonczona!");
        }
        else
        {
            Console.WriteLine("Najpierw musisz uruchomic gre.");
        }
    }

    public void DodajRecenzje(string recenzja)
    {
        recenzje.Add(recenzja);
        Console.WriteLine("Dodano recenzje: " + recenzja);
    }
}