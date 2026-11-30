namespace Cuenta_bancaria;

public class CuentaBanco
{
    public string Titular { get; }
    public string Dni { get; }
    
    public decimal Saldo { get; private set; }

    public EstadoCuenta Estado{ get; set; }

    public class CuentaBanco
{
    private string _titular;
    public string Titular
    {
        get => _titular;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Toda cuenta debe tener un titular.");
            _titular = value;
        }
    }

    private string _dni;
    public string Dni
    {
        get => _dni;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Toda cuenta debe tener un DNI.");
            _dni = value;
        }
    }

    private decimal _saldo = 0;
    public decimal Saldo
    {
        get => _saldo;
        set
        {
            if (value < 0)
                throw new ArgumentException("El saldo inicial no puede ser negativo.");
            _saldo = value;
        }
    }

    public EstadoCuenta Estado { get; set; } = EstadoCuenta.Operativa;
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
        Console.WriteLine($"Saldo actualizado; Nuevo saldo{Saldo}");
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
            Console.WriteLine($"Error: Saldo insuficiente para retirar {cantidad}.");
            return;
        }
        Saldo -= cantidad;
        Console.WriteLine($"Retirada de {cantidad} realizada. Nuevo saldo: {Saldo}");
    }
    
    public override string ToString()
    {
        return $"[Cuenta] Titular: {Titular} | DNI: {Dni} | Saldo: {Saldo} | Estado: {Estado}";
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
