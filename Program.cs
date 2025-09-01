using System.Runtime.Intrinsics;
static void Menu ()
{
    Console.Clear();
    Console.WriteLine("Que opção deseja efectuar?");
    Console.WriteLine("1-Soma");
    Console.WriteLine("2-Subtração");
    Console.WriteLine("3-Divisão");
    Console.WriteLine("4-Multiplicação");
    Console.WriteLine("5-Raiz Quadrada");
    Console.WriteLine("6-Exponenciação");
    Console.WriteLine("7-Factorial");
    Console.WriteLine("8-Sair");
    short sel = short.Parse(Console.ReadLine());

    switch (sel) {
    case 1:
        Soma();
        break;
    case 2:
        Subt();
        break;
    case 3:
        Div();
        break;
    case 4:
        Mult();
        break;
    case  5:  raiz(); break; 
    case 6: Expo(); break;
    case 7: Factorial(); break;
    case 8: System.Environment.Exit(0); break;    
    default: Menu(); break;
                   
}
}
static void Soma()
{
    Console.Clear();
    Console.WriteLine("Primeiro Valor: ");
    double v1 = double.Parse(Console.ReadLine());
    Console.WriteLine("Segundo Valor: ");
    double v2 = double.Parse(Console.ReadLine());

    Console.WriteLine("");

    double resultado = v1 + v2;
    Console.WriteLine("A soma dos numeros e igual a:" + resultado);
    Console.WriteLine(resultado);
    //  Console.WriteLine();
    Console.WriteLine(v1 + v2);
    Console.ReadKey();
    Menu();
}

static void Subt()
{
    Console.Clear();
    Console.WriteLine("Digite o primeiro valor");
    double v1 = double.Parse(Console.ReadLine());
    Console.WriteLine("Digite o segundo valor:");
    double v2 = double.Parse(Console.ReadLine());

    double resto = v2 - v1;
    Console.WriteLine($"A diferença entre os dois é:{resto}");
    Console.ReadKey();
    Menu();
}

static void Div()
{
    Console.Clear();
    Console.WriteLine("Digite o primeiro valor");
    double v1 = double.Parse(Console.ReadLine());
    Console.WriteLine("Digite o segundo valor:");
    double v2 = double.Parse(Console.ReadLine());

    double quoc = v2 / v1;
    Console.WriteLine($"O resultado é:{quoc}");
    Console.ReadKey();
    Menu();
}

static void Mult()
{
    Console.Clear();
    Console.WriteLine("Digite o primeiro valor");
    double v1 = double.Parse(Console.ReadLine());
    Console.WriteLine("Digite o segundo valor:");
    double v2 = double.Parse(Console.ReadLine());

    double produto = v2 * v1;
    Console.WriteLine($"O produto entre os dois é:{produto}");
    Console.ReadKey();
    Menu();
}

static void raiz()
{
    Console.Clear();
    Console.WriteLine("Digite o primeiro valor");
    double v1 = double.Parse(Console.ReadLine());
    double resultado = Math.Sqrt(v1);
    Console.WriteLine($"A raiz quadrada do numero é:{resultado}");
    Console.ReadKey();
    Menu();
}

static void Expo()
{
    Console.Clear();
    Console.WriteLine("Digite o primeiro valor");
    double v1 = double.Parse(Console.ReadLine());
    Console.WriteLine("Digite o seu expoente:");
    double v2 = double.Parse(Console.ReadLine());
    double resultado = Math.Pow(v1, v2);
    Console.WriteLine($"O resultado é:{resultado}");
    Console.ReadKey();
    Menu();
}

static void Factorial()
{
    Console.Clear();
    // Pedir e receber o valor do utilizador
    Console.WriteLine("Digite o primeiro valor");
    double v1 = double.Parse(Console.ReadLine());
    // Calcular o factorial e saber o seu limite
    double resultado = 1;
    for (int i = 1; i <= v1; i++)
        resultado *= i;
    Console.WriteLine($"O factorial é:{resultado}");
    Console.ReadKey();
    Menu();
}    

Menu();
