using System;
using System.Collections.Generic;

namespace RecomendacionesTechStore
{
   class Program
    {
        static void Main()
        {
            ArbolBinario arbolTienda = new ArbolBinario();

            arbolTienda.Insertar("Audífonos", 42);
            arbolTienda.Insertar("Memoria de 128GB", 32);
            arbolTienda.Insertar("Teclado gamer", 103);
            arbolTienda.Insertar("Cable HDMI", 16);
            arbolTienda.Insertar("Mouse para dibujantes", 20);
            arbolTienda.Insertar("Webcam", 54);
            arbolTienda.Insertar("Silla de Oficina", 242);
            arbolTienda.Insertar("Monitor Gamer 4K Full HD perron", 365);
            arbolTienda.Insertar("Laptop Huawei", 1299);
            arbolTienda.Insertar("Mouse Inalambrico", 27.9);

            Console.WriteLine("--- INVENTARIO INICIALIZADO ---");
            Console.WriteLine("Todos los productos fueron insertados.");
            
            arbolTienda.ImprimirPorOrder();

            arbolTienda.ImprimirPorNiveles();

            arbolTienda.BuscarPorRangoPrecio(20, 60);
        }
    }
     public class Producto
    {
        public string Nombre { get; set; }
        public double Precio { get; set; }
        public Producto Izquierdo { get; set; }
        public Producto Derecho { get; set; }

        public Producto(string nombre, double precio)
        {
            Nombre = nombre;
            Precio = precio;
            Izquierdo = null;
            Derecho = null;
        }
        public override string ToString()
        {
            return $"[ {Nombre} - ${Precio} ]";
        }
    }
    public class ArbolBinario
    {
        private Producto raiz;

        public ArbolBinario()
        {
            raiz = null;
        }
        public void Insertar(string nombre, double precio)
        {
            raiz = InsertarRecursivo(raiz, nombre, precio);
        }

        private Producto InsertarRecursivo(Producto actual, string nombre, double precio)
        {
            if (actual == null)
            {
                return new Producto(nombre, precio);
            }
            if (precio < actual.Precio)
            {
                actual.Izquierdo = InsertarRecursivo(actual.Izquierdo, nombre, precio);
            }
            else if (precio > actual.Precio)
            {
                actual.Derecho = InsertarRecursivo(actual.Derecho, nombre, precio);
            }
            
            return actual;
        }
        public void ImprimirPorOrder()
        {
            Console.WriteLine("--- PRODUCTOS ORDENADOS POR PRECIO ---");
            DFSInOrderRecursivo(raiz);
        }

        private void DFSInOrderRecursivo(Producto nodo)
        {
            if (nodo != null)
            {
                DFSInOrderRecursivo(nodo.Izquierdo);
                Console.WriteLine($" > {nodo}"); 
                DFSInOrderRecursivo(nodo.Derecho);
            }
        }
        public void ImprimirPorNiveles()
        {
            Console.WriteLine("--- ESTRUCTURA DEL ARBOL POR NIVELES ---");

            if (raiz == null) return;

            Queue<Producto> cola = new Queue<Producto>();
            cola.Enqueue(raiz);

            int nivel = 0;
            while (cola.Count > 0)
            {
                int tamanoNivel = cola.Count;
                Console.Write($"Nivel {nivel}: ");

                for (int i = 0; i < tamanoNivel; i++)
                {
                    Producto actual = cola.Dequeue();
                    Console.Write($"{actual} ");

                    if (actual.Izquierdo != null) cola.Enqueue(actual.Izquierdo);
                    if (actual.Derecho != null) cola.Enqueue(actual.Derecho);
                }
                Console.WriteLine();
                nivel++;
            }
        }
        public void BuscarPorRangoPrecio(double precioMinimo, double precioMaximo)
        {
            Console.WriteLine($"--- BUSQUEDA POR RANGO DE PRECIO (${precioMinimo} - ${precioMaximo} ---)");
            
            bool encontrado = false;
            BuscarRangoRecursivo(raiz, precioMinimo, precioMaximo, ref encontrado);
            
            if (!encontrado)
            {
                Console.WriteLine(" > Ningun producto encontrado en ese rango.");
            }
        }

        private void BuscarRangoRecursivo(Producto nodo, double precioMinimo, double precioMaximo, ref bool encontrado)
        {
            if (nodo == null) return;

            if (nodo.Precio > precioMinimo)
            {
                BuscarRangoRecursivo(nodo.Izquierdo, precioMinimo, precioMaximo, ref encontrado);
            }

            if (nodo.Precio >= precioMinimo && nodo.Precio <= precioMaximo)
            {
                Console.WriteLine($" > {nodo}");
                encontrado = true;
            }
            if (nodo.Precio < precioMaximo)
            {
                BuscarRangoRecursivo(nodo.Derecho, precioMinimo, precioMaximo, ref encontrado);
            }
        }
    }
    
}