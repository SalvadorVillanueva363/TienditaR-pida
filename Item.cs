using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp10
{
    internal class Item
    {
        public string nombre;
        public int precio;
        public int cantidad;

        public Item(string nombreExterno, int precioExterno, int cantidadExterna)
        {
            nombre = nombreExterno;
            precio = precioExterno;
            cantidad = cantidadExterna;
        }

        public void Comprar(Comprador comprador)
        {
            if(cantidad > 0)
            {
                if (comprador.ObtenerDineroActual() >= precio)
                {
                    comprador.AdquirirObjeto(this);
                    cantidad--;
                }
                else
                {
                    Console.WriteLine("No hay suficiente dinero, elige otro item");
                }
            }
            else
            {
                Console.WriteLine("No hay suficientes items, elige otro");
            }
        }
    }
}
