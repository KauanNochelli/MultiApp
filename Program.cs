using System.Threading;
using System.Globalization;


class Program
{

    static void Main(string[] args)
    {   
        Console.Clear();
        Console.WriteLine("Olá! Esse é um app multiuso criado como uma biblioteca de mini programas. vamos lá! Escolha uma opção:\n");
        Console.WriteLine("[1 - Calculadora         ]");
        Console.WriteLine("[2 - Calculadora de IMC  ]");
        Console.WriteLine("[3 - Calculadora de Área ]");
        Console.WriteLine("[4 - Jogo do Tigrinho    ]");
        Console.WriteLine("[5 - Sair                ]");


        string opc = Console.ReadLine();
        if (opc == "1")
        {
            Calculadora();
        }
        else if (opc == "2")
        {
            CalculadoraIMC();
        }
        else if (opc == "3")
        {
            CalculadoraArea();
        }
        else if (opc == "4")
        {
            JogoDoTigrinho();
        }
        else if (opc == "5")
        {
            Sair();
        }
        else
        {
            Console.WriteLine("Opção inválida. Tente novamente.");
            Thread.Sleep(2000);
            Main(args);
        }
    }

    static void Calculadora()
    {
        Console.Clear();
     Console.WriteLine("Bem-vindo à Calculadora! Escolha uma operação:");
     Console.WriteLine("[1 - Adição       ]");
     Console.WriteLine("[2 - Subtração    ]");
     Console.WriteLine("[3 - Multiplicação]");
     Console.WriteLine("[4 - Divisão      ]");
     Console.WriteLine("[5 - Potenciação  ]");
     Console.WriteLine("[6 - Voltar       ]");

     string operacao = Console.ReadLine();
     Console.Clear();
     if (operacao == "6")
     {
        Console.WriteLine("Voltando ao menu principal...");
        Thread.Sleep(2000);
         Main(new string[] { });
     }

     Console.WriteLine("Digite o primeiro número: ");
     int CalNum1 = int.Parse(Console.ReadLine());

     Console.WriteLine("Digite o segundo número: ");
     int CalNum2 = int.Parse(Console.ReadLine());

     if (operacao == "1")
     {
        Console.Clear();
         int resultado = CalNum1 + CalNum2;
         Console.WriteLine($"O resultado da adição é: {resultado}");
         Console.ReadKey();
         Calculadora();
     }
     else if (operacao == "2")
     {
         Console.Clear();
         int resultado = CalNum1 - CalNum2;
         Console.WriteLine($"O resultado da subtração é: {resultado}");
         Console.ReadKey();
         Calculadora();
     }
     else if (operacao == "3")
     {
         Console.Clear();
         int resultado = CalNum1 * CalNum2;
         Console.WriteLine($"O resultado da multiplicação é: {resultado}");
         Console.ReadKey();
         Calculadora();
     }
     else if (operacao == "4")
     {
         Console.Clear();
         if (CalNum2 != 0)
         {
             double resultado = (double)CalNum1 / CalNum2;
             Console.WriteLine($"O resultado da divisão é: {resultado}");
             Console.ReadKey();
             Calculadora();
         }
         else
         {
            Console.Clear();
             Console.WriteLine("Divisão por zero não é permitida.");
             Console.ReadKey();
             Calculadora();
         }
     }
     else if (operacao == "5")
     {
         double resultado = Math.Pow(CalNum1, CalNum2);
         Console.WriteLine($"O resultado da potenciação é: {resultado}");
         Console.ReadKey();
         Calculadora();
     }
     else
     {
         Console.WriteLine("Operação inválida. Tente novamente.");
            Thread.Sleep(2000);
            Console.Clear();
            Calculadora();
     }
     
    }

    static void CalculadoraIMC()
    {
        Console.Clear();
        Console.WriteLine("Bem-vindo à Calculadora de IMC! Aqui vamos ver se você está no peso ideal.");
        Console.WriteLine("Digite seu peso em kg: ");
        float peso = float.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
        Console.WriteLine("Digite sua altura em metros: ");
        float altura = float.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
        float imc = peso / (altura * altura);
        if (peso == 0 || altura == 0)
        {
            Console.WriteLine("Valor inválido. Tente novamente.");
            Console.ReadKey();
            CalculadoraIMC();
            
        }
        
        else if (imc <= 18.5)
        {
        Console.WriteLine($"Seu IMC é {imc:F2}. você está abaixo do peso ideal.");
        Console.ReadKey();
             Main(new string[] { });
        }
        else if (imc > 18.5 && imc <= 24.9)
        {
        Console.WriteLine($"Seu IMC é {imc:F2}. você está no peso ideal.");
        Console.ReadKey();
          Main(new string[] { });
        }
        else if (imc >= 25 && imc <= 29.9)
        {
        Console.WriteLine($"Seu IMC é {imc:F2}. você está com sobrepeso.");
        Console.ReadKey();
          Main(new string[] { });
        }
        else if (imc >= 30 && imc <= 34.9)
        {
        Console.WriteLine($"Seu IMC é {imc:F2}. você está com obesidade grau 1.");
        Console.ReadKey();
         Main(new string[] { });
        }
        else if (imc >= 35 && imc <= 39.9)
        {
        Console.WriteLine($"Seu IMC é {imc:F2}. você está com obesidade grau 2.");
        Console.ReadKey();
         Main(new string[] { });
        }
        else
        {
        Console.WriteLine($"Seu IMC é {imc:F2}. você está com obesidade grau 3.");
        Console.ReadKey();
          Main(new string[] { });
        }
    }

    static void CalculadoraArea()
    {
        Console.Clear();
        Console.WriteLine("Bem-vindo à Calculadora de Área! O que você gostaria de calcular?");
        Console.WriteLine("[1 - Área do Quadrado   ]");
        Console.WriteLine("[2 - Área do Retângulo  ]");
        Console.WriteLine("[3 - Área do Círculo    ]");
        Console.WriteLine("[4 - Área do Triângulo  ]");
        Console.WriteLine("[5 - Área do Trapézio   ]");
        Console.WriteLine("[6 - Voltar             ]");
        string escolha = Console.ReadLine();
        if (escolha == "6")
        {
            Console.WriteLine("Voltando ao menu principal...");
            Thread.Sleep(2000);
            Main(new string[] { });
        }
        if (escolha == "1")
        {
            Console.Clear();
            Console.WriteLine("Digite o lado do quadrado: ");
            float lado = float.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
            float area = lado * lado;
            Console.WriteLine($"A área do quadrado é: {area:F2}");
            Console.ReadKey();
            CalculadoraArea();
        }
        else if (escolha == "2")
        {
            Console.Clear();
            Console.WriteLine("Digite a base do retângulo: ");
            float baseR = float.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
            Console.WriteLine("Digite a altura do retângulo: ");
            float alturaR = float.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
            float area = baseR * alturaR;
            Console.WriteLine($"A área do retângulo é: {area:F2}");
            Console.ReadKey();
            CalculadoraArea();
        }
        else if (escolha == "3")
        {
            Console.Clear();
            Console.WriteLine("Digite o raio do círculo: ");
            float raio = float.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
            float area = (float)(Math.PI * raio * raio);
            Console.WriteLine($"A área do círculo é: {area:F2}");
            Console.ReadKey();
            CalculadoraArea();
        }
        else if (escolha == "4")
        {
            Console.Clear();
            Console.WriteLine("Digite a base do triângulo: ");
            float baseT = float.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
            Console.WriteLine("Digite a altura do triângulo: ");
            float alturaT = float.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
            float area = (baseT * alturaT) / 2;
            Console.WriteLine($"A área do triângulo é: {area:F2}");
            Console.ReadKey();
            CalculadoraArea();
        }
        else if (escolha == "5")
        {
            Console.Clear();
            Console.WriteLine("Digite a base maior do trapézio: ");
            float baseMaior = float.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
            Console.WriteLine("Digite a base menor do trapézio: ");
            float baseMenor = float.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
            Console.WriteLine("Digite a altura do trapézio: ");
            float alturaT = float.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
            float area = ((baseMaior + baseMenor) * alturaT) / 2;
            Console.WriteLine($"A área do trapézio é: {area:F2}");
            Console.ReadKey();
            CalculadoraArea();
        }
        else
        {
            Console.WriteLine("Opção inválida. Tente novamente.");
            Thread.Sleep(2000);
            CalculadoraArea();
        }
    }
    static void JogoDoTigrinho()
    {
        Console.Clear();
        Console.WriteLine("Bem-vindo ao Jogo do Tigrinho! Escolha um número entre 1 e 20 [0 Para Voltar ao Menu]");
        int numeroEscolhido = int.Parse(Console.ReadLine());
        Random rand = new Random();
        int numeroSorteado = rand.Next(1, 21);
        if (numeroEscolhido < 0 || numeroEscolhido > 20)
        {
            Console.WriteLine("Número inválido. Tente novamente bobão.");
            Thread.Sleep(2000);
            JogoDoTigrinho();
        }

        else if(numeroEscolhido == 0)
        {
            Console.WriteLine("Voltando ao menu principal medroso...");
            Thread.Sleep(2000);
            Main(new string[] { });
        }


        if (numeroEscolhido == numeroSorteado)
        {
            Console.WriteLine($"VOCÊ ACERTOU AAAAAAAA LEVE ESSA DROGA DE DINHEIRO! ERA MESMO O {numeroSorteado}.");
            Console.ReadKey();
            JogoDoTigrinho();
        }
        else
        {
            Console.WriteLine($"HAHAHA OTARIO, LEVEI TODO TEU DINHEIRO! ERA O {numeroSorteado} SEU BURRO.");
            Console.ReadKey();
            JogoDoTigrinho();
        }
    }

    static void Sair()
    {
        Console.Clear();
        Console.WriteLine("Obrigado por usar o app multiuso! Até a próxima!");
        Environment.Exit(0);
    }
}