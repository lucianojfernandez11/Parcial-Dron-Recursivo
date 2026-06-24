namespace PARCIALDRON;

using System;
using System.Collections.Generic;

public class SimuladorDron
{
    private int N;
    public int[,] Terreno { get; private set; }
    public List<int[]> SecuenciaMovimientos { get; private set; }
    private readonly int[] dx = { -2, -2, -1, -1, 1, 1, 2, 2 };
    private readonly int[] dy = { -1, 1, -2, 2, -2, 2, -1, 1 };

    public SimuladorDron(int tamanio)
    {
        N = tamanio;
        Terreno = new int[N, N];
        SecuenciaMovimientos = new List<int[]>();
        InicializarTerreno(0, 0);
    }

    private void InicializarTerreno(int i, int j)
    {
        if (i < N)
        {
            if (j < N) { Terreno[i, j] = -1; InicializarTerreno(i, j + 1); }
            else InicializarTerreno(i + 1, 0);
        }
    }

    public bool ResolverDron(int x, int y, int paso)
    {
        Terreno[x, y] = paso;
        SecuenciaMovimientos.Add(new int[] { paso, x, y });
        if (paso == N * N) return true;

        List<int[]> movimientos = ObtenerPosiblesSaltos(x, y, 0);

        // Usamos una función recursiva para intentar los movimientos sin foreach
        return IntentarMovimientos(movimientos, 0, paso);
    }

    private bool IntentarMovimientos(List<int[]> movs, int idx, int paso)
    {
        if (idx >= movs.Count) return false;
        if (ResolverDron(movs[idx][0], movs[idx][1], paso + 1)) return true;

        // Backtracking si falla
        int x = movs[idx][0];
        int y = movs[idx][1];
        Terreno[x, y] = -1;
        SecuenciaMovimientos.RemoveAt(SecuenciaMovimientos.Count - 1);

        return IntentarMovimientos(movs, idx + 1, paso);
    }

    private List<int[]> ObtenerPosiblesSaltos(int x, int y, int i)
    {
        List<int[]> lista = new List<int[]>();
        if (i < 8)
        {
            int nx = x + dx[i], ny = y + dy[i];
            if (nx >= 0 && nx < N && ny >= 0 && ny < N && Terreno[nx, ny] == -1)
                lista.Add(new int[] { nx, ny });

            lista.AddRange(ObtenerPosiblesSaltos(x, y, i + 1));
        }
        return lista;
    }

    public void MostrarMatriz()
    {
        Console.WriteLine("\n--- Matriz del recorrido del Dron ---");
        RecorrerFilas(0);
    }

    private void RecorrerFilas(int i)
    {
        if (i < N) { RecorrerColumnas(i, 0); Console.WriteLine(); RecorrerFilas(i + 1); }
    }

    private void RecorrerColumnas(int i, int j)
    {
        if (j < N)
        {
            Console.Write((Terreno[i, j] > 0 ? Terreno[i, j].ToString() : ".").PadLeft(3) + " ");
            RecorrerColumnas(i, j + 1);
        }
    }
}