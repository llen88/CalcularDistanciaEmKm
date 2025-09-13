
using System;
using System.Data;

class Program
{
    static double ParaRadianos(double graus)
    {

        return graus * Math.PI / 180;
    }
    static double CalcularDelta(double radiano1, double radiano2)
    {
        return radiano2 - radiano1;

    }


    static double CalcularValorA(double deltaLat, double deltaLon, double spLatRad, double toklatRad)
    {
        
        return Math.Pow(Math.Sin(deltaLat / 2), 2) +
         Math.Cos(spLatRad) * Math.Cos(toklatRad) *
         Math.Pow(Math.Sin(deltaLon / 2), 2);
   
    }

    


    static double FormuHaversine(double latitude1, double longitude1, double latitude2, double longitude2)
    {
        double raioTerra = 6371; // Raio da Terra em km

        // Converter coordenadas para radianos
        double spLatRad = ParaRadianos(latitude1);
        double spLonRad = ParaRadianos(longitude1);
        double toklatRad = ParaRadianos(latitude2);
        double tokLonRad = ParaRadianos(longitude2);

        // Calcular deltas chamando função
        double deltaLat = CalcularDelta(spLatRad, toklatRad);
        double deltaLon = CalcularDelta(spLonRad, tokLonRad);

        // Calcular "a" chamando função
        double a = CalcularValorA(deltaLat, deltaLon, spLatRad, toklatRad);

        // Calcular ângulo central
        double c = 2 * Math.Asin(Math.Sqrt(a));

        // Retornar distância final
        return raioTerra * c;
    }


    static void Main()
    {

        //Coordenadas do ponto 1(São Paulo)
        double spLat = -23.5505;
        double spLon = -46.6333;

        // Coordenadas do ponto 2 (Tóquio)
        double toklat = -23.9540;
        double tokLon = -46.3336;

        double distancia = FormuHaversine(spLat, spLon, toklat, tokLon);
        Console.WriteLine("Distância: " + distancia + " km");


        // 5284,
        //18589

    }
}