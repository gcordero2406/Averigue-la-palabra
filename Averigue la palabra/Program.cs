string[] palabras = new string[] {"conejo", "gato", "perro", "elefante", "jirafa", "tigre", "leon", "delfin", "aguila", "serpiente", "caballo", "tortuga", "cocodrilo", "pinguino", "lobo"};
Random random = new Random();
byte intentos = 5;

while (true)
{
    string palabra = palabras[random.Next(palabras.Length)];
    string letras = "", temp = "", letraActual = "";

    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine($"Intentos disponibles: {intentos}");
    Console.Write("Palabra: ");
    for (int i = 0; i < palabra.Length; i++)
    {
        Console.Write(" * ");
    }
    Console.WriteLine();
    Console.ForegroundColor = ConsoleColor.White;
    Console.WriteLine("Averigue la palabra");
    letraActual = Console.ReadLine();

    while (intentos > 0)
    {
        if (palabra.Contains(letraActual))
        {
            Console.ForegroundColor = ConsoleColor.Green;
            letras += letraActual;
            temp = "";
            Console.WriteLine("¡Correcto!");
            for (int i = 0; i < palabra.Length; i++)
            {
                if (letras.Contains(palabra[i].ToString()))
                {
                    temp += palabra[i];
                    Console.Write($" {palabra[i]} ");
                }
                else
                {
                    temp += "*";
                    Console.Write(" * ");
                }
            }
            Console.WriteLine();
            Console.WriteLine($"Palabra Oculta: {temp}");
            if (palabra == temp)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("¡Has ganado! +1 intento extra");
                intentos++;
                break;
            }
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Red;
            intentos--;
            Console.WriteLine($"¡Incorrecto! Te quedan {intentos} intentos.");
        }

        if (intentos == 0)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"¡Has perdido! La palabra era: {palabra}");
            intentos = 5;
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("Averigue la palabra");
            letraActual = Console.ReadLine();
        }
    }
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine("\nIngrese (1) si desea salirse del juego o (2) si quiere continuar");
    byte op = byte.Parse(Console.ReadLine());

    if (op == 1)
    {
        break;
    }    
    else
    {
        Console.Clear();
    }
        
}
