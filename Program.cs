using System;

namespace SistemaReservas
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Sistema de Reservas de Eventos");
            Console.WriteLine("1 - Solo Evento");
            Console.WriteLine("2 - Con Catering");
            Console.WriteLine("3 - Full");

            Console.Write("Tipo de reserva: ");
            int tipoReserva = Convert.ToInt32(Console.ReadLine());

            Console.Write("Nombre del cliente: ");
            string nombre = Console.ReadLine();

            Console.Write("Cantidad de invitados: ");
            int invitados = Convert.ToInt32(Console.ReadLine());

            Console.Write("Cantidad de horas: ");
            int horas = Convert.ToInt32(Console.ReadLine());

            Console.Write("¿Incluye mozos? (s/n): ");
            bool mozos = Console.ReadLine().ToLower() == "s";

            Console.Write("Día (V/S/D): ");
            char dia = Convert.ToChar(Console.ReadLine());

            char menu = 'N';
            int animaciones = 0;

            if (tipoReserva == 2 || tipoReserva == 3)
            {
                Console.Write("Tipo menú (B/P): ");
                menu = Convert.ToChar(Console.ReadLine());
            }

            if (tipoReserva == 3)
            {
                Console.Write("Cantidad de animaciones: ");
                animaciones = Convert.ToInt32(Console.ReadLine());
            }

            Reserva reserva = new Reserva(nombre, invitados, horas, mozos, dia, tipoReserva, menu, animaciones);
            Console.WriteLine("");
            Console.WriteLine("RESUMEN");
            Console.WriteLine(reserva.ObtenerResumen());
            Console.ReadKey();
        }
    }
}