start(200, 0, 0, 0);

static void start(int pengar, int bananer, int äpplen, int apelsiner)
{
    Console.WriteLine("Välkommen till affären");

    int val = köpVal();
    int antal = köpAntal(val, pengar);

    köpning(antal, val, pengar, bananer, äpplen, apelsiner);
}

static int köpVal()
{
    Console.WriteLine("Vad vill du köpa? Det finns:\nBannan(5kr/st) Äpple(3kr/st) Apelsin(10kr/st)");
    Console.WriteLine("Skriv \'1\' för Bannan, \'2\' för Äpple och \'3\' för Apelsin");
    string köp = Console.ReadLine();

    bool rätt = int.TryParse(köp, out int köpTal);
    if (rätt == true)
    {
        return köpTal;
    }
    else
    {
        return köpVal();
    }
}

static int köpAntal(int val, int pengar)
{
    bool rätt = false;
    while (rätt == false)
    {
        int pris = 0;
        Console.WriteLine("Hur månag vill du köpa?");
        string antal = Console.ReadLine();
        
        rätt = int.TryParse(antal, out int antalTal);
        if (rätt == true)
        {
            if (val == 1)
            {
                pris = 5;
            }
            else if (val == 2)
            {
                pris = 3;
            }
            else if (val == 3)
            {
                pris = 10;
            }

            if (antalTal * pris <= pengar)
            {
                return antalTal;
            }
            else
            {
                Console.WriteLine($"Du har inte råd, du har bara {pengar}kr \nAlltså har du bara råd med {pengar / pris}");
                rätt = false;
            }
        }
        else
        {
            Console.WriteLine("\nMåste vara ett giltigt tal");
        }
    }
    return 0;
}

static void köpning(int antal, int val, int pengar, int äpplen, int bananer, int apelsiner)
{
    int pris = 0;
    string valnamn = "bajs";
    if (val == 1)
    {
        pris = 5;
        valnamn = "bananer";
        bananer += antal;
    }
    else if (val == 2)
    {
        pris = 3;
        valnamn = "äpplen";
        äpplen += antal;
    }
    else if (val == 3)
    {
        pris = 10;
        valnamn = "apelsiner"; 
        apelsiner += antal;
    }

    pengar -= pris;

    Console.WriteLine($"Köper {antal} {valnamn}.");
    Console.WriteLine($"Du har nu {bananer} bananer, {äpplen} äpplen och {apelsiner} apelsiner och {pengar}kr");
    Console.ReadLine();
}