using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace SimuladorMicroondas
{
    public class Microondas
    {

        private int _potencia;
        private int _tiempoSegundos;
        private bool _puertaAbierta;
        private bool _enFuncionamiento;

        public Microondas(int potencia)
        {
            Potencia = potencia;

            TiempoSegundos = 0;

            PuertaAbierta = false;
            EnFuncionamiento = false;
        }

        public int Potencia
        {
            get { return _potencia; }

            set
            {
                if (value < 1)
                {
                    _potencia = 1;
                }
                else if (value > 10)
                {
                    _potencia = 10;
                }
                else
                {
                    _potencia = value;
                }
            }
        }

        public int TiempoSegundos
        {
            get { return _tiempoSegundos; }

            set
            {
                if (value < 0)
                {
                    _tiempoSegundos = 0;
                }
                else if (value > 3600)
                {
                    _tiempoSegundos = 3600;
                }
                else
                {
                    _tiempoSegundos = value;
                }
            }
        }

        public bool PuertaAbierta
        {
            get { return _puertaAbierta; }

            set
            {
                _puertaAbierta = value;
            }
        }


        public bool EnFuncionamiento
        {
            get { return _enFuncionamiento; }

            set
            {
                _enFuncionamiento = value;
            }
        }


        public string PantallaTiempo
        {
            get
            {
                int minutos = TiempoSegundos / 60;
                int segundos = TiempoSegundos % 60;

                return $"{minutos:D2}:{segundos:D2}";
            }
        }

        public string AgregarTiempo() => AgregarTiempo(30);


        public string AgregarTiempo(int segundos)
        {
            TiempoSegundos += segundos;

            return $"Tiempo actual: {PantallaTiempo}";
        }

        public string Iniciar()
        {
            if (PuertaAbierta)
            {
                return "La puerta esta abierta";
            }

            if (TiempoSegundos == 0)
            {
                return "No hay tiempo configurado";
            }

            EnFuncionamiento = true;

            return "Microondas iniciado";
        }


        public string Detener()
        {
            if (EnFuncionamiento)
            {
                EnFuncionamiento = false;

                return "Microondas pausado";
            }
            else
            {
                TiempoSegundos = 0;

                return "Tiempo borrado";
            }
        }


        public string AbrirCerrarPuerta()
        {
            PuertaAbierta = !PuertaAbierta;

            if (PuertaAbierta)
            {
                EnFuncionamiento = false;

                return "Puerta abierta";
            }
            else
            {
                return "Puerta cerrada";
            }
        }
    }
}