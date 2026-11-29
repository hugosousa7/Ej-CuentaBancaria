namespace Cuenta_bancaria;

public class CuentaBanco
{
    public string Titular { get; }
    public string Dni { get; }
    
    public decimal Saldo { get; private set; }

    public EstadoCuenta Estado{ get; set; }

    public CuentaBanco(string titular, string dni, decimal saldoInicial = 0)
    {
        if (string.IsNullOrWhiteSpace(titular))
            throw new ArgumentException("Toda cuenta debe tener un titular.");

        if (string.IsNullOrWhiteSpace(dni))
            throw new ArgumentException("Toda cuenta debe tener un DNI.");

        if (saldoInicial < 0)
            throw new ArgumentException("El saldo inicial no puede ser negativo.");

        Titular = titular;
        Dni = dni;
        Saldo = saldoInicial;
        Estado = EstadoCuenta.Operativa;
    }

    public void Ingresar(decimal cantidad)
    {
        if (Estado == EstadoCuenta.Bloqueada)
        {
            Console.WriteLine("Operación denegada, cuenta bloqueada");
            return;
        }

        if (cantidad <= 0)
        {
            Console.WriteLine("La cantidad para ingresar debe de ser mayor que 0");
            return;
        }
        Saldo += cantidad;
        Console.WriteLine($"Saldo actualizado; Nuevo saldo{Saldo:C}");
    }
    
    public void Retirar(decimal cantidad)
    {
        if (Estado == EstadoCuenta.Bloqueada)
        {
            Console.WriteLine("Operación denegada: La cuenta está bloqueada.");
            return;
        }
        if (cantidad <= 0)
        {
            Console.WriteLine("Error: La cantidad a retirar debe ser positiva.");
            return;
        }
        if (cantidad > Saldo)
        {
            Console.WriteLine($"Error: Saldo insuficiente ({Saldo:C}) para retirar {cantidad:C}.");
            return;
        }
        Saldo -= cantidad;
        Console.WriteLine($"Retirada de {cantidad:C} realizada. Nuevo saldo: {Saldo:C}");
    }
    
    public override string ToString()
    {
        return $"[Cuenta] Titular: {Titular} | DNI: {Dni} | Saldo: {Saldo:C} | Estado: {Estado}";
    }
    public override bool Equals(object? obj)
    {
        if (obj is not CuentaBanco otraCuentaBanco)
            return false;
        
        return Titular.Equals(otraCuentaBanco.Titular, StringComparison.OrdinalIgnoreCase) &&
               Dni.Equals(otraCuentaBanco.Dni, StringComparison.OrdinalIgnoreCase);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Titular.ToLower(), Dni.ToLower());
    }
}