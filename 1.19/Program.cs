class Program
{
    static void Main(string[] args)
    {
        GraKomputerowa gra1 = new GraKomputerowa(
            "Cyberpunk 2077",
            "PC",
            "RPG",
            2020,
            "CD Projekt Red",
            "Gra RPG w otwartym swiecie przyszlosci",
            "CPU: i5, RAM: 8GB, GPU: GTX 1060"
        );

        gra1.Zagraj();
        gra1.ZapiszGre();
        gra1.WczytajGre();
        gra1.UkonczGre();
        gra1.DodajRecenzje("Gra wizualnie oszałamiająca, ale z bugami na premierę.");
    }
}