namespace PARCIALDRON;

using Npgsql;
using System.Collections.Generic;
using System;

public class ControlRepository
{
    private readonly Database _db;

    public ControlRepository(Database db)
    {
        _db = db;
    }

    public int GuardarSimulacion(int tamanio, int x, int y, List<int[]> movimientos)
    {
        using var conn = _db.GetConnection();
        conn.Open();
        using var transaction = conn.BeginTransaction();

        try
        {
            // INSERT simplificado para coincidir con la estructura estándar
            const string sqlMaster = "INSERT INTO tb_master_control (tamanio_terreno, x_inicio, y_inicio) VALUES (@n, @x, @y) RETURNING id;";
            using var cmdMaster = new NpgsqlCommand(sqlMaster, conn, transaction);
            cmdMaster.Parameters.AddWithValue("n", tamanio);
            cmdMaster.Parameters.AddWithValue("x", x);
            cmdMaster.Parameters.AddWithValue("y", y);

            int masterId = Convert.ToInt32(cmdMaster.ExecuteScalar());

            int i = 0;
            while (i < movimientos.Count)
            {
                int pasoReal = movimientos[i][0];
                int coordX = movimientos[i][1];
                int coordY = movimientos[i][2];

                int pasoOfuscado = (pasoReal % 2 == 0) ? (pasoReal * 2) : (-pasoReal);

                const string sqlDet = "INSERT INTO tb_det_log (master_id, paso, x, y) VALUES (@m_id, @paso, @cx, @cy);";
                using var cmdDet = new NpgsqlCommand(sqlDet, conn, transaction);
                cmdDet.Parameters.AddWithValue("m_id", masterId);
                cmdDet.Parameters.AddWithValue("paso", pasoOfuscado);
                cmdDet.Parameters.AddWithValue("cx", coordX);
                cmdDet.Parameters.AddWithValue("cy", coordY);
                cmdDet.ExecuteNonQuery();
                i++;
            }

            transaction.Commit();
            return masterId;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }
}