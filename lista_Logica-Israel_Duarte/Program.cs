using System;


public delegate void NotificacaoAlerta(string mensagem);


class ContaBancaria
{
    public string Titular { get; set; }
    public double Saldo { get; private set; }
    private double _limiteExtra;
    public double LimiteExtra
    {
        get { return _limiteExtra; }
        set
        {
            if (value < 0)
            {
                _limiteExtra = 0;
                Console.WriteLine("Limite extra não pode ser negativo. Definido como 0.");
            }
            else
            {
                _limiteExtra = value;
            }
        }
    }


    public ContaBancaria(string titular, double saldo, double limiteExtra)
    {
        Titular = titular;
        Saldo = saldo;
        LimiteExtra = limiteExtra;
    }

    public void Depositar(double valor)
    {
        if (valor <= 0)
        {
            Console.WriteLine("Deposite um valor válido!");
        }
        else
        {
            Saldo += valor;
            Console.WriteLine($"Depósito de {valor:C} realizado. Saldo atual: {Saldo:C}");
        }
    }

    public void Sacar(double valor, NotificacaoAlerta alerta)
    {
        if (valor <= Saldo + LimiteExtra)
        {
            Saldo -= valor;


            if (valor > 1000 || Saldo < 0)
            {
                alerta?.Invoke($"ALERTA: Saque de alto valor ou uso de limite detectado na conta de {Titular}.");
            }

            Console.WriteLine($"Saque de {valor:C} realizado. Saldo atual: {Saldo:C}");
        }
        else
        {
            Console.WriteLine("Saldo insuficiente para este saque.");
        }
    }
}


class Program
{

    public static void EnviarEmail(string msg)
    {
        Console.WriteLine($"Enviando E-mail: {msg}");
    }

    public static void EnviarSMS(string msg)
    {
        Console.WriteLine($"Enviando SMS: {msg}");
    }

    static void Main()
    {
      
        ContaBancaria conta = new ContaBancaria("João Silva", 5000, 1000);

        Console.WriteLine($"Conta de {conta.Titular} criada com saldo inicial de {conta.Saldo:C} e limite extra de {conta.LimiteExtra:C}\n");

        
        Console.WriteLine("Teste 1: Saque com alerta por E-mail");
        conta.Sacar(1500, EnviarEmail); // saque alto → dispara alerta

        Console.WriteLine("\nTeste 2: Saque com alerta por SMS");
        conta.Sacar(6000, EnviarSMS); // saque que usa limite → dispara alerta

        Console.WriteLine("\nTeste 3: Saque sem disparar alerta");
        conta.Sacar(200, null); // saque pequeno → sem alerta

        Console.WriteLine("\nTeste 4: Depósito");
        conta.Depositar(1000); // depósito normal
    }
}