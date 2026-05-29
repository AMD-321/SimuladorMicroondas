using System;

namespace SimuladorMicroondas
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Ingrese potencia (1-10): ");
            int potencia = Convert.ToInt32(Console.ReadLine());

            Microondas microondas = new Microondas(potencia);

            int op = 0;

            while (op != 6)
            {
                Console.Clear();

                Console.WriteLine(" MICROONDAS DIGITAL ");

                Console.WriteLine($"Puerta: {(microondas.PuertaAbierta ? "ABIERTA" : "CERRADA")}");
                Console.WriteLine($"Funcionando: {(microondas.EnFuncionamiento ? "SI" : "NO")}");
                Console.WriteLine($"Potencia: {microondas.Potencia}");
                Console.WriteLine($"Tiempo: {microondas.PantallaTiempo}");

                Console.WriteLine();

                Console.WriteLine("1- Abrir/Cerrar puerta");
                Console.WriteLine("2- Agregar 30 segundos");
                Console.WriteLine("3- Agregar tiempo personalizado");
                Console.WriteLine("4- Iniciar");
                Console.WriteLine("5- Detener");
                Console.WriteLine("6- Salir");

                op = Convert.ToInt32(Console.ReadLine());

                string resultado = "";

                switch (op)
                {
                    case 1:

                        resultado = microondas.AbrirCerrarPuerta();

                        break;

                    case 2:

                        resultado = microondas.AgregarTiempo();

                        break;

                    case 3:

                        Console.Write("Ingrese segundos: ");
                        int segundos = Convert.ToInt32(Console.ReadLine());

                        resultado = microondas.AgregarTiempo(segundos);

                        break;

                    case 4:

                        resultado = microondas.Iniciar();

                        break;

                    case 5:

                        resultado = microondas.Detener();

                        break;
                }
            }
        }
    }
}