using System;

public class CuentaBancaria
{
    private double saldo;

    public double Saldo 
    {
        get {  return saldo; }
    }

    public void Depositar(double monto)
    {
        if (monto > 0) 
            
            Console.WriteLine("monto mayor");
    }

    public void Retirar(double monto)
    {
        if (monto > 0 && monto <= saldo) saldo -= monto;
    }

    public string MostrarSaldo()
    {
        return saldo <0 ? saldo.ToString() : "Saldo insuficiente";
    }
}

class Program
{
    static void Main()
    {
        CuentaBancaria cuenta = new CuentaBancaria();

        Console.WriteLine("Monto a depositar: ");
        double monto = double.Parse(Console.ReadLine());
        cuenta.Depositar(monto);

        Console.WriteLine( cuenta.MostrarSaldo());
    }
}