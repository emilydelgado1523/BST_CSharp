using System;

class Nodo
{
    public int Valor;
    public Nodo? Izquierdo;
    public Nodo? Derecho;

    public Nodo(int valor)
    {
        Valor = valor;
        Izquierdo = null;
        Derecho = null;
    }
}

class BST
{
    private Nodo? raiz;

    public void Insertar(int valor)
    {
        raiz = InsertarRec(raiz, valor);
    }

    private Nodo InsertarRec(Nodo? nodo, int valor)
    {
        if (nodo == null)
            return new Nodo(valor);

        if (valor < nodo.Valor)
            nodo.Izquierdo = InsertarRec(nodo.Izquierdo, valor);
        else if (valor > nodo.Valor)
            nodo.Derecho = InsertarRec(nodo.Derecho, valor);
        else
            Console.WriteLine("El valor ya existe en el árbol.");

        return nodo;
    }

    public bool Buscar(int valor)
    {
        return BuscarRec(raiz, valor);
    }

    private bool BuscarRec(Nodo? nodo, int valor)
    {
        if (nodo == null) return false;
        if (valor == nodo.Valor) return true;

        if (valor < nodo.Valor)
            return BuscarRec(nodo.Izquierdo, valor);
        else
            return BuscarRec(nodo.Derecho, valor);
    }

    public void Eliminar(int valor)
    {
        raiz = EliminarRec(raiz, valor);
    }

    private Nodo? EliminarRec(Nodo? nodo, int valor)
    {
        if (nodo == null)
        {
            Console.WriteLine("El valor no se encontró en el árbol.");
            return null;
        }

        if (valor < nodo.Valor)
        {
            nodo.Izquierdo = EliminarRec(nodo.Izquierdo, valor);
        }
        else if (valor > nodo.Valor)
        {
            nodo.Derecho = EliminarRec(nodo.Derecho, valor);
        }
        else
        {
            if (nodo.Izquierdo == null && nodo.Derecho == null)
                return null;

            if (nodo.Izquierdo == null)
                return nodo.Derecho;

            if (nodo.Derecho == null)
                return nodo.Izquierdo;

            Nodo sucesor = EncontrarMinNodo(nodo.Derecho);
            nodo.Valor = sucesor.Valor;
            nodo.Derecho = EliminarRec(nodo.Derecho, sucesor.Valor);
        }

        return nodo;
    }

    public void Preorden()
    {
        if (raiz == null)
        {
            Console.WriteLine("El árbol está vacío.");
            return;
        }

        Console.Write("Preorden: ");
        PreordenRec(raiz);
        Console.WriteLine();
    }

    private void PreordenRec(Nodo? nodo)
    {
        if (nodo != null)
        {
            Console.Write(nodo.Valor + " ");
            PreordenRec(nodo.Izquierdo);
            PreordenRec(nodo.Derecho);
        }
    }

    public void Inorden()
    {
        if (raiz == null)
        {
            Console.WriteLine("El árbol está vacío.");
            return;
        }

        Console.Write("Inorden: ");
        InordenRec(raiz);
        Console.WriteLine();
    }

    private void InordenRec(Nodo? nodo)
    {
        if (nodo != null)
        {
            InordenRec(nodo.Izquierdo);
            Console.Write(nodo.Valor + " ");
            InordenRec(nodo.Derecho);
        }
    }

    public void Postorden()
    {
        if (raiz == null)
        {
            Console.WriteLine("El árbol está vacío.");
            return;
        }

        Console.Write("Postorden: ");
        PostordenRec(raiz);
        Console.WriteLine();
    }

    private void PostordenRec(Nodo? nodo)
    {
        if (nodo != null)
        {
            PostordenRec(nodo.Izquierdo);
            PostordenRec(nodo.Derecho);
            Console.Write(nodo.Valor + " ");
        }
    }

    public int Minimo()
    {
        if (raiz == null)
            throw new InvalidOperationException("El árbol está vacío.");

        return EncontrarMinNodo(raiz).Valor;
    }

    private Nodo EncontrarMinNodo(Nodo nodo)
    {
        while (nodo.Izquierdo != null)
            nodo = nodo.Izquierdo;

        return nodo;
    }

    public int Maximo()
    {
        if (raiz == null)
            throw new InvalidOperationException("El árbol está vacío.");

        Nodo actual = raiz;
        while (actual.Derecho != null)
            actual = actual.Derecho;

        return actual.Valor;
    }

    public int Altura()
    {
        return AlturaRec(raiz);
    }

    private int AlturaRec(Nodo? nodo)
    {
        if (nodo == null)
            return -1;

        int izquierda = AlturaRec(nodo.Izquierdo);
        int derecha = AlturaRec(nodo.Derecho);

        return Math.Max(izquierda, derecha) + 1;
    }

    public void Limpiar()
    {
        raiz = null;
    }

    public bool EstaVacio()
    {
        return raiz == null;
    }
}

class Program
{
    static void Main()
    {
        BST arbol = new BST();
        int opcion, valor;

        do
        {
            Console.WriteLine("\n===== MENÚ ÁRBOL BINARIO DE BÚSQUEDA =====");
            Console.WriteLine("1. Insertar valor");
            Console.WriteLine("2. Buscar valor");
            Console.WriteLine("3. Eliminar valor");
            Console.WriteLine("4. Mostrar recorrido Preorden");
            Console.WriteLine("5. Mostrar recorrido Inorden");
            Console.WriteLine("6. Mostrar recorrido Postorden");
            Console.WriteLine("7. Mostrar valor mínimo");
            Console.WriteLine("8. Mostrar valor máximo");
            Console.WriteLine("9. Mostrar altura del árbol");
            Console.WriteLine("10. Limpiar árbol");
            Console.WriteLine("0. Salir");
            Console.Write("Seleccione una opción: ");

            if (!int.TryParse(Console.ReadLine(), out opcion))
            {
                Console.WriteLine("Entrada inválida.");
                continue;
            }

            switch (opcion)
            {
                case 1:
                    Console.Write("Ingrese el valor a insertar: ");
                    if (int.TryParse(Console.ReadLine(), out valor))
                    {
                        arbol.Insertar(valor);
                        Console.WriteLine("Valor insertado correctamente.");
                    }
                    else
                    {
                        Console.WriteLine("Entrada inválida.");
                    }
                    break;

                case 2:
                    Console.Write("Ingrese el valor a buscar: ");
                    if (int.TryParse(Console.ReadLine(), out valor))
                    {
                        Console.WriteLine(arbol.Buscar(valor)
                            ? "El valor sí existe en el árbol."
                            : "El valor no existe en el árbol.");
                    }
                    else
                    {
                        Console.WriteLine("Entrada inválida.");
                    }
                    break;

                case 3:
                    Console.Write("Ingrese el valor a eliminar: ");
                    if (int.TryParse(Console.ReadLine(), out valor))
                    {
                        arbol.Eliminar(valor);
                        Console.WriteLine("Proceso de eliminación completado.");
                    }
                    else
                    {
                        Console.WriteLine("Entrada inválida.");
                    }
                    break;

                case 4:
                    arbol.Preorden();
                    break;

                case 5:
                    arbol.Inorden();
                    break;

                case 6:
                    arbol.Postorden();
                    break;

                case 7:
                    try
                    {
                        Console.WriteLine("Valor mínimo: " + arbol.Minimo());
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                    break;

                case 8:
                    try
                    {
                        Console.WriteLine("Valor máximo: " + arbol.Maximo());
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                    break;

                case 9:
                    if (arbol.EstaVacio())
                        Console.WriteLine("El árbol está vacío.");
                    else
                        Console.WriteLine("Altura del árbol: " + arbol.Altura());
                    break;

                case 10:
                    arbol.Limpiar();
                    Console.WriteLine("El árbol ha sido limpiado completamente.");
                    break;

                case 0:
                    Console.WriteLine("Saliendo del programa...");
                    break;

                default:
                    Console.WriteLine("Opción no válida.");
                    break;
            }

        } while (opcion != 0);
    }
}