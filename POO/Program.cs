using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//public class Racional
//{
//    //TALLER POO
//    // Punto 1 Clase Racional


//    private int numerador;  // Parte de arriba de la fracción
//    private int denominador; // Parte de abajo de la fracción

//    // Constructor
//    public Racional()
//    {
//        numerador = 0;
//        denominador = 1;
//    }

//    // Constructor parametrizado
//    public Racional(int num, int den)
//    {
//        if (den == 0) throw new ArgumentException("El denominador no puede ser cero");
//        numerador = num;
//        denominador = den;
//    }

//    // Accesores (get y set)
//    public int Numerador
//    {
//        get { return numerador; }
//        set { numerador = value; }
//    }

//    public int Denominador
//    {
//        get { return denominador; }
//        set
//        {
//            if (value == 0) throw new ArgumentException("El denominador no puede ser cero");
//            denominador = value;
//        }
//    }

//    // Método para leer datos desde consola
//    public void Leer()
//    {
//        Console.Write("Ingrese numerador: ");
//        numerador = int.Parse(Console.ReadLine());

//        Console.Write("Ingrese denominador (no cero): ");
//        int den = int.Parse(Console.ReadLine());
//        if (den == 0) throw new ArgumentException("El denominador no puede ser cero");
//        denominador = den;
//    }

//    // Suma
//    public Racional Sumar(Racional otro)
//    {
//        int num = (numerador * otro.denominador) + (otro.numerador * denominador);
//        int den = denominador * otro.denominador;
//        return new Racional(num, den);
//    }

//    // Resta
//    public Racional Restar(Racional otro)
//    {
//        int num = (numerador * otro.denominador) - (otro.numerador * denominador);
//        int den = denominador * otro.denominador;
//        return new Racional(num, den);
//    }

//    // Multiplicación
//    public Racional Multiplicar(Racional otro)
//    {
//        int num = numerador * otro.numerador;
//        int den = denominador * otro.denominador;
//        return new Racional(num, den);
//    }

//    // División
//    public Racional Dividir(Racional otro)
//    {
//        if (otro.numerador == 0) throw new DivideByZeroException("No se puede dividir entre cero");
//        int num = numerador * otro.denominador;
//        int den = denominador * otro.numerador;
//        return new Racional(num, den);
//    }

//    // Para mostrar en formato "a/b"
//    public override string ToString()
//    {
//        return $"{numerador}/{denominador}";
//    }
//}

//// Programa principal
//class Program
//{
//    static void Main()
//    {
//        Racional r1 = new Racional();
//        Console.WriteLine("Ingrese el primer número racional:");
//        r1.Leer();

//        Racional r2 = new Racional();
//        Console.WriteLine("Ingrese el segundo número racional:");
//        r2.Leer();

//        Console.WriteLine($"Suma: {r1.Sumar(r2)}");
//        Console.WriteLine($"Resta: {r1.Restar(r2)}");
//        Console.WriteLine($"Multiplicación: {r1.Multiplicar(r2)}");
//        Console.WriteLine($"División: {r1.Dividir(r2)}");
//    }
//}

// PUNTO 2 CLASE CUENTA BANCARIA

//public class Cuenta
//{
//    private long numeroCuenta;
//    private long dniCliente;
//    private double saldoActual;
//    private double interesAnual;

//    public Cuenta()
//    {
//        numeroCuenta = GenerarNumeroCuenta();
//        dniCliente = 0;
//        saldoActual = 0.0;
//        interesAnual = 0.0;
//    }

//    public Cuenta(long dniCliente, double saldoInicial, double interesAnual)
//    {
//        numeroCuenta = GenerarNumeroCuenta();
//        this.dniCliente = dniCliente;
//        saldoActual = saldoInicial;
//        this.interesAnual = interesAnual;
//    }

//    public long NumeroCuenta => numeroCuenta;
//    public long DniCliente
//    {
//        get { return dniCliente; }
//        set { dniCliente = value; }
//    }
//    public double SaldoActual
//    {
//        get { return saldoActual; }
//        set { saldoActual = value; }
//    }
//    public double InteresAnual
//    {
//        get { return interesAnual; }
//        set { interesAnual = value; }
//    }

//    public void ActualizarSaldo()
//    {
//        double interesDiario = interesAnual / 365;
//        saldoActual += saldoActual * (interesDiario / 100);
//    }

//    public void Ingresar(double cantidad)
//    {
//        if (cantidad > 0)
//            saldoActual += cantidad;
//        else
//            Console.WriteLine("La cantidad a ingresar debe ser positiva.");
//    }

//    public void Retirar(double cantidad)
//    {
//        if (cantidad > 0)
//        {
//            if (cantidad <= saldoActual)
//                saldoActual -= cantidad;
//            else
//                Console.WriteLine("Fondos insuficientes.");
//        }
//        else
//        {
//            Console.WriteLine("La cantidad a retirar debe ser positiva.");
//        }
//    }

//    public void MostrarDatos()
//    {
//        Console.WriteLine("Número de cuenta: " + numeroCuenta);
//        Console.WriteLine("DNI del cliente: " + dniCliente);
//        Console.WriteLine("Saldo actual: " + saldoActual);
//        Console.WriteLine("Interés anual: " + interesAnual + "%");
//    }

//    private long GenerarNumeroCuenta()
//    {
//        Random rnd = new Random();
//        string numero = "";
//        for (int i = 0; i < 10; i++)
//        {
//            numero += rnd.Next(0, 10).ToString();
//        }
//        return long.Parse(numero);
//    }
//}

//public class Program
//{
//    public static void Main()
//    {
//        // Solicitar datos iniciales
//        Console.Write("Ingrese su DNI: ");
//        long dni = long.Parse(Console.ReadLine());

//        Console.Write("Ingrese el saldo inicial: ");
//        double saldoInicial = double.Parse(Console.ReadLine());

//        Console.Write("Ingrese el interés anual (%): ");
//        double interesAnual = double.Parse(Console.ReadLine());

//        // Crear cuenta
//        Cuenta miCuenta = new Cuenta(dni, saldoInicial, interesAnual);

//        Console.WriteLine("\n--- Datos iniciales ---");
//        miCuenta.MostrarDatos();

//        // Ingreso
//        Console.Write("\nIngrese la cantidad que desea depositar: ");
//        double ingreso = double.Parse(Console.ReadLine());
//        miCuenta.Ingresar(ingreso);
//        Console.WriteLine("\nDespués del ingreso:");
//        miCuenta.MostrarDatos();

//        // Retiro
//        Console.Write("\nIngrese la cantidad que desea retirar: ");
//        double retiro = double.Parse(Console.ReadLine());
//        miCuenta.Retirar(retiro);
//        Console.WriteLine("\nDespués del retiro:");
//        miCuenta.MostrarDatos();

//        // Actualizar saldo con interés diario
//        miCuenta.ActualizarSaldo();
//        Console.WriteLine("\nDespués de aplicar interés diario:");
//        miCuenta.MostrarDatos();
//    }
//}

//PUNTO 3 CLASE MOTOR 
public class Motor
{
    public void Arrancar()
    {
        Console.WriteLine("El motor ha arrancado.");
    }

    public void Apagar()
    {
        Console.WriteLine("El motor se ha apagado.");
    }
}


public class Rueda
{
    public void Inflar()
    {
        Console.WriteLine("La rueda está inflada.");
    }

    public void Desinflar()
    {
        Console.WriteLine("La rueda está desinflada.");
    }
}

public class Ventana
{
    public void Abrir()
    {
        Console.WriteLine("La ventana está abierta.");
    }

    public void Cerrar()
    {
        Console.WriteLine("La ventana está cerrada.");
    }
}

public class Puerta
{
    private Ventana ventana = new Ventana();

    public void AbrirPuerta()
    {
        Console.WriteLine("La puerta está abierta.");
    }

    public void CerrarPuerta()
    {
        Console.WriteLine("La puerta está cerrada.");
    }

    public void AbrirVentana()
    {
        ventana.Abrir();
    }

    public void CerrarVentana()
    {
        ventana.Cerrar();
    }
}
public class Coche
{
    private Motor motor = new Motor();
    private Rueda[] ruedas = new Rueda[4];
    private Puerta[] puertas = new Puerta[2];

    public Coche()
    {
        for (int i = 0; i < ruedas.Length; i++)
            ruedas[i] = new Rueda();

        for (int i = 0; i < puertas.Length; i++)
            puertas[i] = new Puerta();
    }

    public void ArrancarMotor()
    {
        motor.Arrancar();
    }

    public void ApagarMotor()
    {
        motor.Apagar();
    }

    public void InflarRuedas()
    {
        foreach (var rueda in ruedas)
            rueda.Inflar();
    }

    public void DesinflarRuedas()
    {
        foreach (var rueda in ruedas)
            rueda.Desinflar();
    }

    public void AbrirPuerta(int indice)
    {
        if (indice >= 0 && indice < puertas.Length)
            puertas[indice].AbrirPuerta();
    }

    public void CerrarPuerta(int indice)
    {
        if (indice >= 0 && indice < puertas.Length)
            puertas[indice].CerrarPuerta();
    }

    public void AbrirVentana(int indicePuerta)
    {
        if (indicePuerta >= 0 && indicePuerta < puertas.Length)
            puertas[indicePuerta].AbrirVentana();
    }

    public void CerrarVentana(int indicePuerta)
    {
        if (indicePuerta >= 0 && indicePuerta < puertas.Length)
            puertas[indicePuerta].CerrarVentana();
    }
}

public class Program
{
    public static void Main()
    {
        Coche miCoche = new Coche();

        Console.WriteLine("\n--- Probando el coche ---\n");

        miCoche.ArrancarMotor();
        miCoche.InflarRuedas();

        miCoche.AbrirPuerta(0);
        miCoche.AbrirVentana(0);

        miCoche.CerrarVentana(0);
        miCoche.CerrarPuerta(0);

        miCoche.ApagarMotor();
        miCoche.DesinflarRuedas();
    }
}