using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp10
{
    internal class Comprador
    {
        int DineroActual;
        private List<Item> itemsComprados = new List<Item>();

        public Comprador(int dineroInicial, List<Item> itemsDisponibles)
        {
            DineroActual = dineroInicial;

            for (int i = 0; i < itemsDisponibles.Count; i++)
            {
                Item item = itemsDisponibles[i];
                itemsComprados.Add(new Item(item.nombre, item.precio, 0));
            }
        }

        public int ObtenerDineroActual()
        {
            return DineroActual;
        }

        public void AdquirirObjeto(Item itemAdquirido)
        {
            DineroActual -= itemAdquirido.precio;
            BuscarItem(itemAdquirido).cantidad++;
        }

        public Item BuscarItem(Item itemABuscar)
        {
            foreach(Item item in itemsComprados)
            {
                if(itemABuscar.nombre == item.nombre)
                {
                    return item;
                }
            }

            return null;
        }

        public void MostarItemsComprados()
        {
            for (int i = 0; i < itemsComprados.Count; i++)
            {
                Item itemActual = itemsComprados[i];
                if(itemActual.cantidad > 0)
                {
                    Console.WriteLine($"{itemActual.nombre} x {itemActual.cantidad}, se pagó {itemActual.cantidad * itemActual.precio}");
                }
            }
        }
    }
}
