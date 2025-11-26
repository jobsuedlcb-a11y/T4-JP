using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp6
{
    //Crea un menu con la opcion insertar :Agrega un producto validando los datos y calculando el total.
    //listar cada producto insertado alfabeticamente con el algoritmo de burbuja
    //modificar un producto.
    //eliminar un producto .
    //Buscar un producto .
    public class Producto
    {
        public string nombre;
        public int cantidad,codigo;
        public double precio;
        public double total;
    }
    internal class Program
    {
        static List<Producto> listaproductos = new List<Producto>();
        static void Main(string[] args)
        {
            do 
            { 
                Console.WriteLine("Menu:");
                Console.WriteLine("1. Insertar producto");
                Console.WriteLine("2. Mostrar productos");
                Console.WriteLine("3. Modificar producto");
                Console.WriteLine("4. Eliminar producto");
                Console.WriteLine("5. Buscar producto");
                Console.WriteLine("6. Salir");
                Console.Write("Seleccione una opcion: ");
                string opcion = Console.ReadLine();
                switch (opcion)
                {
                    case "1":
                        InsertarProducto();
                        break;
                    case "2":
                        MostrarProductos();
                        break;
                    case "3":
                        ModificarProducto();
                        break;
                    case "4":
                        EliminarProducto(); 
                        break;
                    case "5":
                        BuscarProducto();
                        break;
                    case "6":
                        return;
                    default:
                        Console.WriteLine("Opcion invalida. Intente de nuevo.");
                        break;
                }
            } while (true) ;
        }
        public static void InsertarProducto()
        {
            Console.Clear();
            Console.WriteLine("Insertar Producto");
            Console.WriteLine("Inserte un codigo para el producto");
            int codigo = 0;
            codigo =int.Parse(Console.ReadLine());
            if(codigo <= 0)
            {
                Console.Write("Codigo invalido");
                Console.Write("Ingrese un codigo: ");
            }
            Console.Write("Nombre del producto: ");
            string nombre = Console.ReadLine();
            int cantidad = 0; 
            Console.Write("Cantidad: ");
            cantidad= int.Parse(Console.ReadLine());
            if (cantidad <= 0)
            {
                    Console.Write("Cantidad invalida. Ingrese una cantidad positiva: ");
                    Console.Write("Cantidad: ");
            }
            decimal precio = 0;
            Console.Write("Precio unitario: ");
            precio = decimal.Parse(Console.ReadLine());
            if(precio<=0)
            {
                Console.Write("Precio invalido. Ingrese un precio positivo: ");
                Console.Write("Precio unitario: ");
            }
            Producto nuevoProducto = new Producto()
            {
                nombre = nombre,
                cantidad = cantidad,
                precio = (double)precio,
                codigo = codigo,
            };
            listaproductos.Add(nuevoProducto);
            Console.WriteLine("Producto agregado exitosamente.");
            Console.WriteLine("Total: " + (nuevoProducto.cantidad * nuevoProducto.precio));
            Console.WriteLine("Presione una tecla para regresar al menú principal...");
            Console.ReadKey();

        }
        public static void MostrarProductos()
        {
            Console.Clear();
            Console.WriteLine("Lista de Productos:");
            //Algoritmo de burbuja para ordenar alfabeticamente
            for (int i = 0; i < listaproductos.Count - 1; i++)
            {
                for (int j = 0; j < listaproductos.Count - i - 1; j++)
                {
                    if (string.Compare(listaproductos[j].nombre, listaproductos[j + 1].nombre) > 0)
                    {
                        //Intercambiar
                        Producto temp = listaproductos[j];
                        listaproductos[j] = listaproductos[j + 1];
                        listaproductos[j + 1] = temp;
                    }
                }
            }
            foreach ( var producto in listaproductos)
            {
                Console.WriteLine("Codigo: "+producto.codigo+", Nombre: " + producto.nombre + ", Cantidad: " + producto.cantidad + ", Precio unitario: " + producto.precio + ", Total: " + (producto.cantidad * producto.precio));
            }
            Console.WriteLine("Presione una tecla para regresar al menú principal...");
            Console.ReadKey();
        }
        public static void ModificarProducto()
        {
            Console.Clear();
            Console.WriteLine("Modificar Producto: ");
            Console.Write("Ingrese el nombre del producto a modificar: ");
            string nombre = Console.ReadLine();
            Producto productoAModificar = listaproductos.Find(p => p.nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase));
            if (productoAModificar != null)
            {
                Console.Write("Nueva codigo(deje en blanco para no cambiar): ");
                string nuevoCodigoxd=Console.ReadLine();
                if(int.TryParse(nuevoCodigoxd, out int nuevocodigo) && nuevocodigo > 0)
                {
                    productoAModificar.codigo = nuevocodigo;
                }
                Console.Write("Nuevo nombre (deje en blanco para no cambiar): ");
                string nuevoNombre = Console.ReadLine();
                if (!string.IsNullOrEmpty(nuevoNombre))
                {
                    productoAModificar.nombre = nuevoNombre;
                }
                Console.Write("Nueva cantidad (deje en blanco para no cambiar): ");
                string nuevaCantidadStr = Console.ReadLine();
                if (int.TryParse(nuevaCantidadStr, out int nuevaCantidad) && nuevaCantidad > 0)
                {
                    productoAModificar.cantidad = nuevaCantidad;
                }
                Console.Write("Nuevo precio unitario (deje en blanco para no cambiar): ");
                string nuevoPrecioStr = Console.ReadLine();
                if (double.TryParse(nuevoPrecioStr, out double nuevoPrecio) && nuevoPrecio > 0)
                {
                    productoAModificar.precio = nuevoPrecio;
                }
                Console.WriteLine("Producto modificado exitosamente.");
            }
            else
            {
                Console.WriteLine("Producto no encontrado.");
            }
            Console.WriteLine("Presione una tecla para regresar al menú principal...");
            Console.ReadKey();
        }
        public static void EliminarProducto()
        {
            Console.Clear();
            Console.WriteLine("Eliminar producto");
            Console.Write("Ingrese el codigo del producto a eliminar: ");
            string codigo = Console.ReadLine().Trim().ToUpper();

            for (int i = 0; i < listaproductos.Count; i++)
            {
                if (listaproductos[i] != null && listaproductos[i].codigo.ToString() == codigo)
                {
                    Console.WriteLine($"Se eliminará: {listaproductos[i].nombre}");
                    Console.WriteLine("¿Confirmar? (S/N)");
                    string respuesta = Console.ReadLine().ToUpper();
                    if (respuesta != "S")
                    {
                        Console.WriteLine("Operación cancelada.");
                        Console.ReadKey();
                        return;
                    }
                    {
                        listaproductos.RemoveAt(i);
                        Console.WriteLine("¡Producto eliminado correctamente!");
                        Console.ReadKey();
                        return;
                    }
                }
            }
        }
        public static void BuscarProducto()
        {
            Console.Clear();
            Console.WriteLine("Buscar Producto");
            Console.Write("Escriba el nombre del producto a buscar: ");
            string nombre = Console.ReadLine();
            Producto productoEncontrado = listaproductos.Find(p => p.nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase));
            if (productoEncontrado != null)
            {
                Console.WriteLine("Codigo" + productoEncontrado.codigo+ ", Nombre: " + productoEncontrado.nombre + ", Cantidad: " + productoEncontrado.cantidad + ", Precio unitario: " + productoEncontrado.precio + ", Total: " + (productoEncontrado.cantidad * productoEncontrado.precio));
            }
            else
            {
                Console.WriteLine("Producto no encontrado.");
            }
            Console.WriteLine("Presione una tecla para regresar al menú principal...");
            Console.ReadKey();
        }
    }
}
