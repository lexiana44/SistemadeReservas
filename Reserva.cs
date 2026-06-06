using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;

namespace SistemaReservas
{
    public class Reserva
    {
        private string _nombreCliente;
        private int _cantidadInvitados;
        private int _cantidadHoras;
        private bool _incluyeMozos;
        private char _dia;
        private int _tipoReserva;
        private char _tipoMenu;
        private int _cantidadAnimaciones;

        private int _precioHora;
        private int _precioMozo;
        private int _menuBasico;
        private int _menuPremium;
        private int _precioAnimacion;

        public Reserva(string nombreCliente, int cantidadInvitados, int cantidadHoras, bool incluyeMozos, char dia, int tipoReserva, char tipoMenu, int cantidadAnimaciones)
        {
            NombreCliente = nombreCliente;
            CantidadInvitados = cantidadInvitados;
            CantidadHoras = cantidadHoras;
            IncluyeMozos = incluyeMozos;
            Dia = dia;
            TipoReserva = tipoReserva;
            TipoMenu = tipoMenu;
            CantidadAnimaciones = cantidadAnimaciones;

            _precioHora = 6000;
            _precioMozo = 3000;
            _menuBasico = 5000;
            _menuPremium = 11000;
            _precioAnimacion = 18000;
        }
        public Reserva(string nombreCliente, int cantidadInvitados, int cantidadHoras)
        {
            NombreCliente = nombreCliente;
            CantidadInvitados = cantidadInvitados;
            CantidadHoras = cantidadHoras;

            IncluyeMozos = false;
            Dia = 'V';
            TipoReserva = 1;
            TipoMenu = 'N';
            CantidadAnimaciones = 0;

            _precioHora = 6000;
            _precioMozo = 3000;
            _menuBasico = 5000;
            _menuPremium = 11000;
            _precioAnimacion = 18000;
        }
        public string NombreCliente
        {
            get { return _nombreCliente; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _nombreCliente = value;
                }
                else
                {
                    _nombreCliente = "Sin Nombre";
                }
            }
        }
        public int CantidadInvitados
        {
            get { return _cantidadInvitados; }
            set
            {
                if (value > 0)
                {
                    _cantidadInvitados = value;
                }
                else
                {
                    _cantidadInvitados = 1;
                }
            }
        }
        public int CantidadHoras
        {
            get { return _cantidadHoras; }
            set
            {
                if (value > 0)
                {
                    _cantidadHoras = value;
                }
                else
                {
                    _cantidadHoras = 1;
                }
            }
        }
        public bool IncluyeMozos
        {
            get { return _incluyeMozos; }
            set { _incluyeMozos = value; }
        }
        public char Dia
        {
            get { return _dia; }
            set
            {
                value = Char.ToUpper(value);

                if (value == 'V' || value == 'S' || value == 'D')
                {
                    _dia = value;
                }
                else
                {
                    _dia = 'V';
                }
            }
        }
        public int TipoReserva
        {
            get { return _tipoReserva; }
            set
            {
                if (value >= 1 && value <= 3)
                {
                    _tipoReserva = value;
                }
                else
                {
                    _tipoReserva = 1;
                }
            }
        }
        public char TipoMenu
        {
            get { return _tipoMenu; }
            set
            {
                value = Char.ToUpper(value);

                if (value == 'B' || value == 'P' || value == 'N')
                {
                    _tipoMenu = value;
                }
                else
                {
                    _tipoMenu = 'N';
                }
            }
        }
        public int CantidadAnimaciones
        {
            get { return _cantidadAnimaciones; }
            set
            {
                if (value >= 0)
                {
                    _cantidadAnimaciones = value;
                }
                else
                {
                    _cantidadAnimaciones = 0;
                }
            }
        }

        public int CalcularValor()
        {
            int total = 0;
            total += CantidadHoras * _precioHora;
            if (IncluyeMozos)
            {
                int cantidadMozos = (CantidadInvitados + 14) / 15;

                total += cantidadMozos * _precioMozo;
            }
            if (Dia == 'S')
            {
                total += (int)(total * 0.80);
            }
            else if (Dia == 'D')
            {
                total += (int)(total * 0.50);
            }
            if (TipoReserva == 2 || TipoReserva == 3)
            {
                if (TipoMenu == 'B')
                {
                    total += CantidadInvitados * _menuBasico;
                }
                else if (TipoMenu == 'P')
                {
                    total += CantidadInvitados * _menuPremium;
                }
            }
            if (TipoReserva == 3)
            {
                total += CantidadAnimaciones * _precioAnimacion;
            }

            return total;
        }
        public string ObtenerResumen()
        {
            return $"{NombreCliente} - Inv: {CantidadInvitados} - Horas: {CantidadHoras} - PRECIO $ {CalcularValor()}";
        }
    }
}