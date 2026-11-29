namespace Cuenta_bancaria;
using static System.Console;
using CuentaBancaria;

WriteLine("--- CREACIÓN DE CUENTAS ---");
CuentaBancaria cuenta1 = new CuentaBancaria("Carlos Sainz", "12345678A", 1000m);
CuentaBancaria cuenta2 = new CuentaBancaria("Carlos Sainz", "12345678A", 250m);
CuentaBancaria cuenta3 = new CuentaBancaria("Fernando Alonso", "87654321B", 5000m);

WriteLine(cuenta1);
Console.WriteLine(cuenta3);

WriteLine("\n--- OPERACIONES ---");
cuenta1.Ingresar(500m);
cuenta1.Ingresar(-50m); 
cuenta1.Retirar(2000m);
cuenta1.Retirar(300m);    

WriteLine("\n--- BLOQUEO DE CUENTA ---");
cuenta1.Estado = EstadoCuenta.Bloqueada;
cuenta1.Ingresar(100m);
WriteLine(cuenta1);

WriteLine("\n--- FUSIÓN / COMPARACIÓN DE ENTIDADES ---");
WriteLine($"¿Cuenta 1 y Cuenta 2 son la misma? {cuenta1.Equals(cuenta2)}");
WriteLine($"¿Cuenta 1 y Cuenta 3 son la misma? {cuenta1.Equals(cuenta3)}");
