using System;

namespace Clases
{
    public class Pedido
    {
        public int cod;
        public string nom;
        public string dir;
        public string des;
        public float precio;

        public Pedido()
        {
            Random r= new Random();
            cod = r.Next(100,1000);
        }
        public override string ToString()
        {
            return $"--------------------\n" +
                   $"Pedido nr: {cod} \n" +
                   $"--------------------\n" +
                   $"Nombre: {nom}\n" +
                   $"Direccion: {dir} \n" +
                   $"Descripcion: {des} \n"+
                   $"PRECIO: {precio} \n";
        }
    }
}