using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class Cola
    {
        Nodo frente = null;
        Nodo final = null;

        //ENCOLAR
        public void Encolar(Pedido p)
        {
            Nodo nuevo = new Nodo();
            nuevo.dato = p;

            if (frente == null)
            {
                frente = nuevo;
            }
            else
            {
                final.sig = nuevo;
            }
            final = nuevo;
        }
        //DESENCOLAR
        public Pedido Desencolar()
        {
            Pedido aux = null;
            if (frente != null)
            {
                aux = frente.dato;
                frente = frente.sig;
            }

            return aux;

            /*try
            {
                Pedido aux = frente.dato;
                frente = frente.sig;
                return aux;
            }
            catch (Exception)
            {
                return null;
            }*/
        }

        //DESTRUIR
        public void Destruir()
        {
            frente = null;
            final = null;
        }
        //mostrar (opcional, no es parte de la cola)
        public void Mostrar()
        {
            Nodo temp = frente;
            while (temp!=null)
            {
                Console.WriteLine(temp.dato);
                temp = temp.sig;
            }
        }
    }
}
