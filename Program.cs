using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BiblioteClases;

namespace PF_EstDat_3387
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== SISTEMA DE VENTAS DE STREAMING ===");
            Console.WriteLine("=== PRUEBA DE LISTA SIMPLE ===\n");

            Lista lsInventario=new Lista();

            Cuentas cuenta1 = new Cuentas(1, "Netflix", "user1@mail.com", "pass123", 15.00);
            Cuentas cuenta2 = new Cuentas(2, "Disney+", "user2@mail.com", "pass456", 12.00);
            Cuentas cuenta3 = new Cuentas(3, "HBO Max", "user3@mail.com", "pass789", 14.00);
            Cuentas cuenta4 = new Cuentas(4, "Spotify", "user4@mail.com", "pass321", 10.00);

            Console.WriteLine("Agregando cuentas...");
            lsInventario.Insertar(cuenta1);
            lsInventario.Insertar(cuenta2);
            lsInventario.Insertar(cuenta3);
            lsInventario.Insertar(cuenta4);

            Console.WriteLine("=== INVENTARIO COMPLETO ===");
            lsInventario.Mostrar();

            Console.WriteLine("Ingrese código de plataforma a Buscar: ");
            int codigo = int.Parse(Console.ReadLine());
            lsInventario.Buscar(codigo);

            Console.WriteLine("Ingrese código de plataforma a eliminar: ");
            int eliminar = int.Parse(Console.ReadLine());
            lsInventario.Eliminar(eliminar);

            Console.WriteLine("Plataforma eliminada");
            lsInventario.Mostrar();

            Console.ReadKey();
        }
    }
}
