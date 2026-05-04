namespace ListasLigadas;

public class ListaDoble<T> where T : IComparable<T>
{
    private Nodo<T>? cabeza;
    private Nodo<T>? cola;
    private bool estaEnOrdenAscendente;

    public ListaDoble()
    {
        cabeza = null;
        cola = null;
        estaEnOrdenAscendente = true;
    }

    public bool EstaVacia()
    {
        return cabeza == null;
    }

    public void Adicionar(T dato)
    {
        if (!estaEnOrdenAscendente)
        {
            OrdenarAscendentemente();
        }

        Nodo<T> nuevo = new Nodo<T>(dato);

        if (EstaVacia())
        {
            cabeza = nuevo;
            cola = nuevo;
            return;
        }

        if (dato.CompareTo(cabeza!.Dato) <= 0)
        {
            nuevo.Siguiente = cabeza;
            cabeza.Anterior = nuevo;
            cabeza = nuevo;
            return;
        }

        if (dato.CompareTo(cola!.Dato) >= 0)
        {
            cola.Siguiente = nuevo;
            nuevo.Anterior = cola;
            cola = nuevo;
            return;
        }

        Nodo<T>? actual = cabeza;

        while (actual != null && dato.CompareTo(actual.Dato) > 0)
        {
            actual = actual.Siguiente;
        }

        Nodo<T> anterior = actual!.Anterior!;

        anterior.Siguiente = nuevo;
        nuevo.Anterior = anterior;

        nuevo.Siguiente = actual;
        actual.Anterior = nuevo;
    }

    public void MostrarAdelante()
    {
        if (EstaVacia())
        {
            Console.WriteLine("La lista está vacía.");
            return;
        }

        Nodo<T>? actual = cabeza;

        Console.Write("Lista hacia adelante: ");

        while (actual != null)
        {
            Console.Write(actual.Dato);

            if (actual.Siguiente != null)
            {
                Console.Write(" <-> ");
            }

            actual = actual.Siguiente;
        }

        Console.WriteLine();
    }

    public void MostrarAtras()
    {
        if (EstaVacia())
        {
            Console.WriteLine("La lista está vacía.");
            return;
        }

        Nodo<T>? actual = cola;

        Console.Write("Lista hacia atrás: ");

        while (actual != null)
        {
            Console.Write(actual.Dato);

            if (actual.Anterior != null)
            {
                Console.Write(" <-> ");
            }

            actual = actual.Anterior;
        }

        Console.WriteLine();
    }

    public void OrdenarDescendentemente()
    {
        if (EstaVacia())
        {
            Console.WriteLine("La lista está vacía. No hay elementos para ordenar.");
            return;
        }

        if (!estaEnOrdenAscendente)
        {
            Console.WriteLine("La lista ya está en orden descendente.");
            return;
        }

        InvertirEnlaces();
        estaEnOrdenAscendente = false;

        Console.WriteLine("La lista fue ordenada descendentemente.");
    }

    private void OrdenarAscendentemente()
    {
        if (EstaVacia())
        {
            estaEnOrdenAscendente = true;
            return;
        }

        if (!estaEnOrdenAscendente)
        {
            InvertirEnlaces();
            estaEnOrdenAscendente = true;
        }
    }

    private void InvertirEnlaces()
    {
        Nodo<T>? actual = cabeza;
        Nodo<T>? temporal = null;

        while (actual != null)
        {
            temporal = actual.Anterior;
            actual.Anterior = actual.Siguiente;
            actual.Siguiente = temporal;

            actual = actual.Anterior;
        }

        temporal = cabeza;
        cabeza = cola;
        cola = temporal;
    }

    public void MostrarModas()
    {
        if (EstaVacia())
        {
            Console.WriteLine("La lista está vacía. No hay moda.");
            return;
        }

        int mayorFrecuencia = 0;
        Nodo<T>? actual = cabeza;

        while (actual != null)
        {
            var grupo = ContarGrupo(actual);

            if (grupo.Cantidad > mayorFrecuencia)
            {
                mayorFrecuencia = grupo.Cantidad;
            }

            actual = grupo.SiguienteGrupo;
        }

        Console.WriteLine($"Moda(s) con {mayorFrecuencia} ocurrencia(s):");

        actual = cabeza;

        while (actual != null)
        {
            var grupo = ContarGrupo(actual);

            if (grupo.Cantidad == mayorFrecuencia)
            {
                Console.WriteLine($"- {grupo.Valor}");
            }

            actual = grupo.SiguienteGrupo;
        }
    }

    public void MostrarGrafico()
    {
        if (EstaVacia())
        {
            Console.WriteLine("La lista está vacía. No hay datos para graficar.");
            return;
        }

        Nodo<T>? actual = cabeza;

        Console.WriteLine("Gráfico de ocurrencias:");

        while (actual != null)
        {
            var grupo = ContarGrupo(actual);
            string barras = new string('*', grupo.Cantidad);

            Console.WriteLine($"{grupo.Valor} {barras}");

            actual = grupo.SiguienteGrupo;
        }
    }

    public bool Existe(T dato)
    {
        Nodo<T>? actual = cabeza;

        while (actual != null)
        {
            if (SonIguales(actual.Dato, dato))
            {
                return true;
            }

            actual = actual.Siguiente;
        }

        return false;
    }

    public bool EliminarUnaOcurrencia(T dato)
    {
        Nodo<T>? actual = cabeza;

        while (actual != null)
        {
            if (SonIguales(actual.Dato, dato))
            {
                EliminarNodo(actual);
                return true;
            }

            actual = actual.Siguiente;
        }

        return false;
    }

    public int EliminarTodasLasOcurrencias(T dato)
    {
        int eliminados = 0;
        Nodo<T>? actual = cabeza;

        while (actual != null)
        {
            Nodo<T>? siguiente = actual.Siguiente;

            if (SonIguales(actual.Dato, dato))
            {
                EliminarNodo(actual);
                eliminados++;
            }

            actual = siguiente;
        }

        if (EstaVacia())
        {
            estaEnOrdenAscendente = true;
        }

        return eliminados;
    }

    private void EliminarNodo(Nodo<T> nodo)
    {
        if (nodo.Anterior != null)
        {
            nodo.Anterior.Siguiente = nodo.Siguiente;
        }
        else
        {
            cabeza = nodo.Siguiente;
        }

        if (nodo.Siguiente != null)
        {
            nodo.Siguiente.Anterior = nodo.Anterior;
        }
        else
        {
            cola = nodo.Anterior;
        }

        nodo.Anterior = null;
        nodo.Siguiente = null;
    }

    private bool SonIguales(T dato1, T dato2)
    {
        return dato1.CompareTo(dato2) == 0;
    }

    private (T Valor, int Cantidad, Nodo<T>? SiguienteGrupo) ContarGrupo(Nodo<T> inicio)
    {
        T valor = inicio.Dato;
        int cantidad = 0;
        Nodo<T>? actual = inicio;

        while (actual != null && SonIguales(actual.Dato, valor))
        {
            cantidad++;
            actual = actual.Siguiente;
        }

        return (valor, cantidad, actual);
    }
}