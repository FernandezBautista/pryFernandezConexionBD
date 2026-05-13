using System;
using System.Data;
using System.Data.OleDb;
using System.IO;
using System.Windows.Forms;

namespace pryFernandezConexionBD
{
    public partial class frmBD : Form
    {
        public frmBD()
        {
            InitializeComponent();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Base de datos Access|*.mdb;*.accdb";
            ofd.Title = "Seleccione una base de datos";

            string rutaBase = Path.Combine(Application.StartupPath, @"..\..\BD");

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                cmbRuta.Items.Add(ofd.FileName);
                cmbRuta.Text = ofd.FileName;

                CargarTablas(ofd.FileName);
            }
        }

        private void CargarTablas(string ruta)
        {
            try
            {
                cmbTabla.Items.Clear();

                string extension = Path.GetExtension(ruta).ToLower();
                string cadena = "";

                if (extension == ".mdb")
                    cadena = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + ruta + ";";
                else
                    cadena = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + ruta + ";";

                using (OleDbConnection cnn = new OleDbConnection(cadena))
                {
                    cnn.Open();

                    DataTable schema = cnn.GetSchema("Tables");

                    foreach (DataRow row in schema.Rows)
                    {
                        string tipo = row["TABLE_TYPE"].ToString();
                        string nombre = row["TABLE_NAME"].ToString();

                        if (tipo == "TABLE" && !nombre.StartsWith("MSys"))
                        {
                            cmbTabla.Items.Add(nombre);
                        }
                    }
                }

                if (cmbTabla.Items.Count > 0)
                    cmbTabla.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error cargando tablas: " + ex.Message);
            }
        }

        private void btnCargar_Click(object sender, EventArgs e)
        {
            if (cmbRuta.Text == "" || cmbTabla.Text == "")
            {
                MessageBox.Show("Seleccione base y tabla");
                return;
            }

            try
            {
                string ruta = cmbRuta.Text;
                string tabla = cmbTabla.Text;

                string cadena = "";

                if (ruta.EndsWith(".mdb"))
                    cadena = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + ruta + ";";
                else
                    cadena = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + ruta + ";";

                OleDbDataAdapter da = new OleDbDataAdapter(
                    "SELECT * FROM [" + tabla + "]",
                    cadena
                );

                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvBases.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error cargando datos: " + ex.Message);
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (cmbRuta.Text == "" || cmbTabla.Text == "")
            {
                MessageBox.Show("Seleccione base y tabla");
                return;
            }

            try
            {
                string ruta = cmbRuta.Text;
                string tabla = cmbTabla.Text;

                string cadena = "";

                if (ruta.EndsWith(".mdb"))
                    cadena = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + ruta + ";";
                else
                    cadena = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + ruta + ";";

                OleDbDataAdapter da = new OleDbDataAdapter(
                    "SELECT * FROM [" + tabla + "]",
                    cadena
                );

                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvBases.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error cargando datos: " + ex.Message);
            }
        }
    }
}