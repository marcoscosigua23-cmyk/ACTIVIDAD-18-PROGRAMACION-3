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
            
            Console.WriteLine("Monto Mayor a 0");
        else
        {
            Console.WriteLine("Saldo insuficiente");
        }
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

       
    }
}