using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej5.Domain;

public class VehiculoCombustible: Vehiculo
{
    private double kilometrosPorLitro;
    private double litrosExtra;
    private int anio;

    public VehiculoCombustible(string patente, string marca, string modelo, int anio, double capacidadCarga, 
        Sucursal sucursal, double kilometrosPorLitro, double litrosExtra) : base(VehiculoTipo.Combustible, patente, marca, modelo, anio, capacidadCarga, sucursal)
    {
        this.anio = anio;
        this.kilometrosPorLitro = kilometrosPorLitro;
        this.litrosExtra = litrosExtra;
    }

    public double GetKilometrosPorLitro()
    {
        return kilometrosPorLitro;
    }

     public int Getanio()
    {

        return anio;

    }
    public double GetLitrosExtra()
    {
        return litrosExtra;
    }

    
    public override double CalcularConsumo(double kilometros)
    {
     
        int anioActual = DateTime.Now.Year;
        int antiguedad = anioActual - anio;

        double consumoBase = kilometros / kilometrosPorLitro;

        if (antiguedad > 5)
        {
            // Cálculo extra si el vehículo supera los 5 años
            double extra = kilometros / 15;
            return kilometros / kilometrosPorLitro + extra;
        }

        return kilometros / kilometrosPorLitro;
    }
}








