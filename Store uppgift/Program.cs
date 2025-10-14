static void start()
{
    int pengar = 200;
    int bananer, äpplen, apelsiner = 0;

    Console.WriteLine("Välkommen till affären");

    köpning(köpAntal(köpVal(), pengar), köpVal());
}

static int köpVal()
{
    Console.WriteLine("Vad vill du köpa det finns\nBannan(5kr/st) Äpple(3kr/st) Apelsin(10kr/st)");
    Console.WriteLine("Skriv \'1\' för Bannan, \'2\' för Äpple och \'3\' för Apelsin");
    string köp = Console.ReadLine();

    bool rätt = int.TryParse(köp, out int köpTal);
    if (rätt == true)
    {
        return köpTal;
    }
    else
    {
        köpVal();
        return 0;
    }
}

static int köpAntal(int val, int pengar)
{
    bool rätt = false;
    while (rätt == false)
    {
        Console.WriteLine("Hur månag vill du köpa?");
        string antal = Console.ReadLine();
        rätt = int.TryParse(antal, out int antalTal);
        if (rätt == true)
        {
            return antalTal;
        }
    }
}

static void köpning(int antal, int val)
{

}