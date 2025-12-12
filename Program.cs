using System;

namespace AsignacionHorario
{
    class Program
    {
        static void Main()
        {
            string[] docentes = new string[5];
            string[] grupos = { "6°", "7°", "8°", "9°", "10°" };
            int[,] horario = new int[5, 5];

            for (int i = 0; i < 5; i++)
                for (int j = 0; j < 5; j++)
                    horario[i, j] = 0;

            Console.WriteLine("");
            for (int i = 0; i < 5; i++)
            {
                Console.Write($"Ingrese el nombre del docente {i + 1}: ");
                docentes[i] = Console.ReadLine()!;
            }

            int opcion;

            do
            {
                Console.Clear();
                Console.WriteLine("Sistema de asignación horaria");
                Console.WriteLine("1. Asignar docente a grupo");
                Console.WriteLine("2. Mostrar horario");
                Console.WriteLine("3. Mostrar estadísticas");
                Console.WriteLine("4. Reiniciar sistema");
                Console.WriteLine("5. Salir");
                Console.Write("Seleccione una opción: ");

                if (!int.TryParse(Console.ReadLine(), out opcion) || opcion < 1 || opcion > 5)
                {
                    Console.WriteLine("Opción inválida. Presione una tecla para continuar...");
                    Console.ReadKey();
                    continue;
                }

                switch (opcion)
                {
                    case 1:
                        AsignarDocente(docentes, grupos, horario);
                        break;
                    case 2:
                        MostrarHorario(docentes, grupos, horario);
                        break;
                    case 3:
                        MostrarEstadisticas(docentes, grupos, horario);
                        break;
                    case 4:
                        ReiniciarSistema(horario);
                        break;
                    case 5:
                        Console.WriteLine("Saliendo del sistema...");
                        break;
                }

                if (opcion != 5)
                {
                    Console.WriteLine("\nPresione una tecla para continuar...");
                    Console.ReadKey();
                }

            } while (opcion != 5);
        }

        static void AsignarDocente(string[] docentes, string[] grupos, int[,] horario)
        {
            Console.Clear();
            Console.WriteLine("Asignar docente al grupo");

            for (int i = 0; i < docentes.Length; i++)
                Console.WriteLine($"{i + 1}. {docentes[i]}");

            Console.Write("Seleccione el número del docente: ");
            if (!int.TryParse(Console.ReadLine(), out int docNum) || docNum < 1 || docNum > 5)
            {
                Console.WriteLine("Docente inválido.");
                return;
            }

            docNum--;

            for (int j = 0; j < grupos.Length; j++)
                Console.WriteLine($"{j + 1}. {grupos[j]}");

            Console.Write("Seleccione el número del grupo: ");
            if (!int.TryParse(Console.ReadLine(), out int grupNum) || grupNum < 1 || grupNum > 5)
            {
                Console.WriteLine("Grupo inválido.");
                return;
            }

            grupNum--;

            Console.WriteLine("Turno: 1 = mañana, 2 = tarde");
            Console.Write("Seleccione el turno: ");
            if (!int.TryParse(Console.ReadLine(), out int turno) || (turno != 1 && turno != 2))
            {
                Console.WriteLine("Turno inválido.");
                return;
            }

            if (horario[docNum, grupNum] == 0)
            {
                horario[docNum, grupNum] = turno;
                Console.WriteLine($"Asignación exitosa: {docentes[docNum]} - {grupos[grupNum]}");
            }
            else if (horario[docNum, grupNum] == turno)
            {
                Console.WriteLine("Ya estaba asignado en este turno.");
            }
            else
            {
                horario[docNum, grupNum] = 3;
                Console.WriteLine($"Ahora está asignado en ambos turnos.");
            }
        }

        static void MostrarHorario(string[] docentes, string[] grupos, int[,] horario)
        {
            Console.Clear();
            Console.WriteLine("Horario actual\n");

            Console.Write("Docente".PadRight(15));
            foreach (string g in grupos)
                Console.Write(g.PadRight(8));
            Console.WriteLine();

            for (int i = 0; i < docentes.Length; i++)
            {
                Console.Write(docentes[i].PadRight(15));

                for (int j = 0; j < grupos.Length; j++)
                {
                    string valor = horario[i, j] switch
                    {
                        0 => "",
                        1 => "M",
                        2 => "T",
                        3 => "MT",
                        _ => "?"
                    };

                    Console.Write(valor.PadRight(8));
                }
                Console.WriteLine();
            }
        }

        static void MostrarEstadisticas(string[] docentes, string[] grupos, int[,] horario)
        {
            Console.Clear();
            Console.WriteLine("Estadísticas del sistema");

            Console.WriteLine("\nClases asignadas por docente:");
            for (int i = 0; i < docentes.Length; i++)
            {
                int total = 0;
                for (int j = 0; j < grupos.Length; j++)
                {
                    if (horario[i, j] == 1 || horario[i, j] == 2) total++;
                    else if (horario[i, j] == 3) total += 2;
                }
                Console.WriteLine($"{docentes[i]}: {total} clase(s)");
            }

            Console.WriteLine("\nCarga por grupo (número de docentes asignados):");
            for (int j = 0; j < grupos.Length; j++)
            {
                int asignados = 0;

                for (int i = 0; i < docentes.Length; i++)
                    if (horario[i, j] != 0)
                        asignados++;

                Console.WriteLine($"{grupos[j]}: {asignados} docente(s)");
            }
        }

        static void ReiniciarSistema(int[,] horario)
        {
            for (int i = 0; i < 5; i++)
                for (int j = 0; j < 5; j++)
                    horario[i, j] = 0;

            Console.WriteLine("Sistema reiniciado. Todas las asignaciones eliminadas.");
        }
    }
}
