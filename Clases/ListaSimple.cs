using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class ListaSimple
    {
        //datos que vamos a guardar
        public Nodo primero = null;

        public void Insertar(Pedido d)
        {
            //1.Crear un nuevo nuevo
            Nodo nuevo = new Nodo();
            nuevo.dato = d;

            if (primero == null)
            {
                primero = nuevo;
            }
            else
            {
                //ubicar al ultimo
                Nodo temp = primero;

                while (temp.sig != null)
                {
                    temp = temp.sig;
                }
                //temp es el ultimo elemento
                temp.sig = nuevo;
            }
        }

        public void Mostrar()
        {
            Nodo temp = primero;

            while (temp != null)
            {
                Console.WriteLine(temp.dato);
                temp = temp.sig;
            }
        }
        public void Buscar(int busqueda)
        {
            Nodo temp = primero;

            while (temp != null)
            {
                if (temp.dato.cod == busqueda)
                {
                    Console.WriteLine("ENCONTRADO: ");
                    Console.WriteLine(temp.dato);
                    return;
                }
                temp = temp.sig;
            }
            Console.WriteLine("Elemento no encontrado");
        }
    }
}
