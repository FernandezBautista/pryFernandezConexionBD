using System;
using System.Data;
using System.Data.OleDb;
using System.Collections.Generic;

namespace pryFernandezConexionBD
{
    internal class CConexion
    {
        private string Cadena(string ruta)
        {
            return "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + ruta + ";";
        }

        public List<string> ObtenerTablas(string ruta)
        {
            List<string> lista = new List<string>();

            using (OleDbConnection cnn = new OleDbConnection(Cadena(ruta)))
            {
                cnn.Open();
                DataTable esquema = cnn.GetSchema("Tables");

                foreach (DataRow fila in esquema.Rows)
                {
                    if (fila["TABLE_TYPE"].ToString() == "TABLE")
                    {
                        string nombre = fila["TABLE_NAME"].ToString();

                        if (!nombre.StartsWith("MSys"))
                            lista.Add(nombre);
                    }
                }
            }

            return lista;
        }

        public DataTable ObtenerDatos(string ruta, string tabla)
        {
            DataTable dt = new DataTable();

            using (OleDbConnection cnn = new OleDbConnection(Cadena(ruta)))
            {
                string sql = "SELECT * FROM [" + tabla + "]";

                OleDbDataAdapter da = new OleDbDataAdapter(sql, cnn);
                da.Fill(dt);
            }

            return dt;
        }
    }
}