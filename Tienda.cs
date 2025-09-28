using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp10
{
    internal class Tienda
    {
        private List<Item> itemsTotales = new List<Item>();

        public Tienda() { }

        public void Game()
        {
            Item Dulce = new Item("Dulce", 10, 1);
            Item Fruta = new Item("Fruta", 20, 1);
            Item Medicina = new Item("Medicina", 5, 1);

            itemsTotales.Add(Dulce);
            itemsTotales.Add(Fruta);
            itemsTotales.Add(Medicina);

            Comprador comprador = new Comprador(100, itemsTotales);

            bool suficientesItems = SuficientesItems();
            while (true)
            {
                suficientesItems = SuficientesItems();
                if (suficientesItems == false) { break; }
                Console.WriteLine("Elige un Item");
                Console.WriteLine("0) Dulce  1) Fruta  2) Medicina");

                int respuesta = int.Parse(Console.ReadLine());
                itemsTotales[respuesta].Comprar(comprador);

                Console.WriteLine("Quiere seguir comprando?");
                Console.WriteLine("0) Si  1) No");
                int respuesta2 = int.Parse(Console.ReadLine());

                if (respuesta2 == 0)
                {
                    Console.WriteLine("Ok, elige tu siguiente objeto!");
                }
                else if (respuesta2 == 1)
                {
                    Console.WriteLine("Gracias por su compra");
                    break;
                }
            }

            if(suficientesItems == false) { Console.WriteLine("Lo siento! Ya no hay items disponibles :c"); }

            comprador.MostarItemsComprados();
            Console.ReadLine();
        }

        private bool SuficientesItems()
        {
            int cantidadTotal = 0;
            foreach (Item item in itemsTotales)
            {
                cantidadTotal += item.cantidad;
            }

            if(cantidadTotal > 0) { return true; }
            else { return false; }
        }
    }
}
