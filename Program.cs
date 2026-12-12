// See https://aka.ms/new-console-template for more information

using System;
using System.Collections.Generic;

namespace CalculadoraDeCuotas
{
    public record Systems(
        string systemName,
        decimal month,
        decimal totalQuote,
        decimal amortQuote,
        decimal interests,
        decimal restMoney,
        decimal iva
    );
    internal class Program
    {
        static void Main(string[] args)
        {
            var table = new List<Systems>();


            Console.Write("Introduzca el precio inicial del pago: ");
            decimal capital = Convert.ToDecimal(Console.ReadLine());

            Console.Write("Intorduzca los meses de fincanciacion: ");
            decimal quotes = Convert.ToDecimal(Console.ReadLine());

            Console.Write("Introduzca la tasa de interes mensual: ");
            decimal mensualInterests = Convert.ToDecimal(Console.ReadLine()) / 100;

            Console.WriteLine("¿Que cuota prefiere? (F = Francesa / A = Aleman)");
            string type = Console.ReadLine()?.Trim().ToUpper();



            if (type == "F" || type == "FRANCESA")
            {
                table = FrenchCalculator(type, capital, quotes, mensualInterests, 0.21m);
            }

            if (type == "A" || type == "ALEMAN")
            {
                table = GermanCalculator(type, capital, quotes, mensualInterests, 0.21m);

            }

            Console.WriteLine($"Usted eligio ");
            Console.WriteLine($"Sistema: {type}");
            Console.WriteLine($"Capital: {capital}");
            Console.WriteLine($"Cuotas: {quotes}");
            Console.WriteLine($"Interes mensual: {mensualInterests}");

            Console.WriteLine("Oprima un boton para ver simulacion");
            Console.ReadLine();


            foreach (var item in table)
            {
                Console.WriteLine("------------------------------------------");
                Console.WriteLine($"Cuota {item.month}");
                Console.WriteLine("Cuota total $" + item.totalQuote);
                Console.WriteLine("Capital $" + item.amortQuote);
                Console.WriteLine("Intereses $" + item.interests);
                Console.WriteLine("IVA $" + item.iva);
                Console.WriteLine("Saldo restante $" + item.restMoney);
                Console.WriteLine("------------------------------------------");

            }

        }

        public static List<Systems> FrenchCalculator(string name, decimal capital, decimal qt, decimal mI, decimal ivaAmount)
        {
            var table = new List<Systems>();
            var saldo = capital;

            decimal factor = (decimal)Math.Pow((double)(1 + mI), (double)qt);

            decimal ct = mI == 0 ? Math.Round(capital / qt, 2) : 
                                   Math.Round(capital * (mI * factor) / (factor - 1), 2);

            for (int month = 1; month <= qt; month++)
            {
                decimal interest = Math.Round(saldo * mI, 2);
                decimal iva = ivaAmount <= 0 ? 0 : Math.Round(interest * ivaAmount, 2);
                decimal totalInterest = interest + iva;
                decimal amort = month == qt ? saldo : ct - interest;
                decimal totalQuote = amort + totalInterest;

                saldo -= amort;
                table.Add(new Systems(name, month, totalQuote, amort, interest, saldo, iva));
            }

            return table;
        }

        public static List<Systems> GermanCalculator(string name, decimal capital, decimal qt, decimal mI, decimal ivaAmount)
        {
            var table = new List<Systems>();
            var saldo = capital;
            var amort = Math.Round(capital / qt, 2);

            for (int month = 1; month <= qt; month++)
            {
                var mensualInt = Math.Round(saldo * mI, 2);
                decimal iva = ivaAmount <= 0 ? 0 : Math.Round(mensualInt * ivaAmount, 2);
                var totalInterest = mensualInt + iva; 

                var amorti = (month == qt) ? saldo : amort;
                var totalquote = amorti + totalInterest;

                saldo -= amorti;
                table.Add(new Systems(name, month, totalquote, amorti, mensualInt, saldo, iva));
            }


            return table;
        }
    }


}





//Calculo del interes
//Saldo de la deuda pendiente * Interes

//Sistema Frances
//C = P * (i * (1 + i)potenciado n / (1 + i)potenciado n - 1)

///C = Cuota Total
///P = Capital (Ejemplo 32000)
///i = Tasa mensual (0,01) 1%
///n = Cantidad de cuotas (36)
///Resultado 32000 * (0,01 * (1 + 0,01)potenciado 36 / (1 + 0,01)potenciado 36 - 1)
///
///Calculo del interes mensual (It)
///Mes 1 = 32000 * 0,01 = 320,00
///Mes 2 = 31.257,14  * 0,01 = 312,57
///Calculo de la amortizacion de capital (At) 
///C - It
///Mes 1 = 1062 - 320 = 742,86 (Nuevo saldo: 31257,14)
///Mes 2 = 1062 - 312,57 = 750,29 (Nuevo saldo: 30.506,86)

//Sistema Aleman
///A = Calculo de la amortizacion fija
///A = P / n
///32000/36 = 888,89
///Interes del Mes (It)
///Mes 1 = 32000 * 0,01 = 320,00
///Mes 2 = (32000 - 888,89) * 0,01 = 311,11
///Cuota Total (Ct)
///A + It
///Mes 1 = 888,89 + 320,00 = 1208,89
///Mes 2 = 888,89 + 311,11  = 1.200,00
///Mes 36 = 888,89 + 8,89 = 897,78