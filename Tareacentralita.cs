using System;

public class Llamada
{
    public string origen;
    public string destino;
    public double duracion;

    public Llamada(string ori, string des, double dur)
    {
        origen = ori;
        destino = des;
        duracion = dur;
    }

    public virtual double CalcularPrecio()
    {
        return 0;
    }
}

public class LlamadaLocal : Llamada
{
    public LlamadaLocal(string ori, string des, double dur) : base(ori, des, dur) { }

    public override double CalcularPrecio()
    {
        return duracion * 15; 
    }
}

public class LlamadaProvincial : Llamada
{
    public int franja;

    public LlamadaProvincial(string ori, string des, double dur, int f) : base(ori, des, dur)
    {
        franja = f;
    }

    public override double CalcularPrecio()
    {
        if (franja == 1) return duracion * 20;
        if (franja == 2) return duracion * 25;
        return duracion * 30;
    }
}

public class Centralita
{
    public int contador = 0;
    public double acumulado = 0;

    public void Registrar(Llamada ll)
    {
        contador++;
        acumulado += ll.CalcularPrecio();
        Console.WriteLine("Nueva llamada de " + ll.origen + " a " + ll.destino + " | Costo: " + ll.CalcularPrecio());
    }

    public void MostrarInforme()
    {
        Console.WriteLine("\n--- Resultados ---");
        Console.WriteLine("El total llamadas: " + contador);
        Console.WriteLine("L facturación total: " + acumulado + " centimos");
    }
}

class Practica2
{
    static void Main()
    {
        Centralita miCentralita = new Centralita();
        Llamada l1 = new LlamadaLocal("111", "222", 10);
        Llamada l2 = new LlamadaProvincial("333", "444", 20, 1);
        Llamada l3 = new LlamadaProvincial("555", "666", 15, 3);
        miCentralita.Registrar(l1);
        miCentralita.Registrar(l2);
        miCentralita.Registrar(l3);
        miCentralita.MostrarInforme();
        Console.ReadLine(); 
    }
}
