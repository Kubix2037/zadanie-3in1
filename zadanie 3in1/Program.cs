enum Miesiace
{
    Styczen = 1,
    Luty = 2,
    Marzec = 3,
    Kwiecien = 4,
    Maj = 5,
    Czerwiec = 6,
    Lipiec = 7,
    Sierpien = 8,
    Wrzesien = 9,
    Pazdziernik = 10,
    Listopad = 11,
    Grudzien = 12
}

class Program
{
    static void Main()
    {
        System.Collections.Generic.List<string> lista =
            new System.Collections.Generic.List<string>();

        System.Console.WriteLine("Wpisuj produkty (stop lub nic zeby skonczyc):");
        while (true)
        {
            string p = System.Console.ReadLine();
            if (p == "stop" || p == "")
            {
                break;
            }
            lista.Add(p);
        }

        lista.Sort();

        System.Console.WriteLine("Lista alfabetycznie:");
        for (int i = 0; i < lista.Count; i++)
        {
            System.Console.WriteLine(lista[i]);
        }

        if (lista.Count > 2)
        {
            lista.RemoveAt(0);
            lista.RemoveAt(1);
            lista.RemoveAt(1);
        }

        System.Console.WriteLine("Po usunieciu:");
        foreach (string x in lista)
        {
            System.Console.WriteLine(x);
        }

        System.Console.WriteLine("Podaj miesiac (np. Styczen):");
        string miesiac = System.Console.ReadLine();

        Miesiace m = (Miesiace)System.Enum.Parse(typeof(Miesiace), miesiac);
        System.Console.WriteLine("Numer miesiaca:");
        System.Console.WriteLine((int)m);

        System.Collections.Generic.Dictionary<string, string> slownik =
            new System.Collections.Generic.Dictionary<string, string>();

        slownik.Add("Styczen", "January");
        slownik.Add("Luty", "February");
        slownik.Add("Marzec", "March");
        slownik.Add("Kwiecien", "April");
        slownik.Add("Maj", "May");
        slownik.Add("Czerwiec", "June");
        slownik.Add("Lipiec", "July");
        slownik.Add("Sierpien", "August");
        slownik.Add("Wrzesien", "September");
        slownik.Add("Pazdziernik", "October");
        slownik.Add("Listopad", "November");
        slownik.Add("Grudzien", "December");

        System.Console.WriteLine(slownik[miesiac]);
    }
}
