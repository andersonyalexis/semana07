using Clases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejecucion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int op;
            Cola cola_pedidos= new Cola();
            ListaSimple ls= new ListaSimple();
            do
            {
                Console.Clear();

                Console.WriteLine("-----REPARTO DE PEDIDOS-----");
                Console.WriteLine("1. Asignar Pedido (Encolar)");
                Console.WriteLine("2. Atender Pedido (Desencolar)");
                Console.WriteLine("3. Emergencia de reparto (Destruir cola)");
                Console.WriteLine("4. Lista de Pedidos atendidos (Mostrar lista)");
                Console.Write("Ingrese opcion: ");
                op = int.Parse(Console.ReadLine());

                switch (op)
                {
                    case 0:
                        Console.WriteLine("Saliendo...");
                        break;
                    case 1:
                        Pedido p= new Pedido();
                        Console.Write("Nombre: ");
                        p.nom=Console.ReadLine();
                        Console.Write("Direccion: ");
                        p.dir=Console.ReadLine();
                        Console.Write("Descripcion: ");
                        p.des = Console.ReadLine();
                        Console.Write("Precio: ");
                        p.precio = float.Parse(Console.ReadLine());

                        cola_pedidos.Encolar(p);
                        break;
                    case 2:
                        Console.WriteLine("Pedido atendido: ");
                        Pedido aux = cola_pedidos.Desencolar();
                        Console.WriteLine(aux);
                        ls.Insertar(aux);
                        break;
                    case 3:
                        cola_pedidos.Destruir();
                        break;
                    case 4:
                        ls.Mostrar();
                        break;
                    default:
                        break;
                }

                Console.ReadKey();
            } while (op != 0);
        }
    }
}
