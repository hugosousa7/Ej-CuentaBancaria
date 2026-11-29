using Cuenta_bancaria;
using static System.Console;

WriteLine("=== BIENVENIDO AL BANCO ===");
Write("Introduce el nombre del titular: ");
string titular = ReadLine() ?? "";

Write("Introduce el DNI del titular: ");
string dni = ReadLine() ?? "";

Write("Introduce el saldo inicial: ");
decimal saldoInicial = decimal.Parse(ReadLine() ?? "0");

CuentaBanco miCuenta = new CuentaBanco(titular, dni, saldoInicial);
WriteLine("\n¡Cuenta creada con éxito!");

int opcion = 0;

while (opcion != 6)
{
    WriteLine("\n--- MENÚ DE OPERACIONES ---");
    WriteLine("1. Consultar datos de la cuenta");
    WriteLine("2. Ingresar dinero");
    WriteLine("3. Retirar dinero");
    WriteLine("4. Cambiar estado (Operativa / Bloqueada)");
    WriteLine("5. Comprobar si otra cuenta es del mismo titular (Equals)");
    WriteLine("6. Salir");
    Write("Elige una opción: ");
    
    int.TryParse(ReadLine(), out opcion);
    WriteLine();

    switch (opcion)
    {
        case 1:
            WriteLine(miCuenta); // Llama a ToString()
            break;
        case 2:
            Write("¿Qué cantidad quieres ingresar?: ");
            if (decimal.TryParse(ReadLine(), out decimal ingreso))
                miCuenta.Ingresar(ingreso);
            else
                WriteLine("Cantidad no válida.");
            break;
        case 3:
            Write("¿Qué cantidad quieres retirar?: ");
            if (decimal.TryParse(ReadLine(), out decimal retiro))
                miCuenta.Retirar(retiro);
            else
                WriteLine("Cantidad no válida.");
            break;
        case 4:
            if (miCuenta.Estado == EstadoCuenta.Operativa)
            {
                miCuenta.Estado = EstadoCuenta.Bloqueada;
                WriteLine("La cuenta ha sido bloqueada.");
            }
            else
            {
                miCuenta.Estado = EstadoCuenta.Operativa;
                WriteLine("La cuenta vuelve a estar operativa.");
            }
            break;
        case 5:
            WriteLine("Introduce los datos de la segunda cuenta para comparar:");
            Write("Titular 2: ");
            string titular2 = ReadLine() ?? "";
            Write("DNI 2: ");
            string dni2 = ReadLine() ?? "";

            CuentaBanco otraCuenta = new CuentaBanco(titular2, dni2, 0);
            if (miCuenta.Equals(otraCuenta))
                WriteLine("Resultado: Ambas cuentas pertenecen a la misma persona.");
            else
                WriteLine("Resultado: Son titulares distintos.");
            break;
        case 6:
            WriteLine("Saliendo del sistema bancario...");
            break;
        default:
            WriteLine("Opción incorrecta. Elige un número del 1 al 6.");
            break;
    }
}
