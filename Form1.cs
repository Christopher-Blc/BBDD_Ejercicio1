using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BBDD_Ejercicio1
{
    public partial class Form1 : Form
    {
        //Declaramos la datatable en la que vamos a guardar los datos que tenemos en la bd 
        //y se llenara con el metodo RellenarDt.
        DataTable dtAlumnos = new DataTable();
        //Ya que cadea siempre es la misma y se utiliza cada vez que creamos una coneccion , 
        //directamente la guardamos en una variable.
        string cadena = "Server=CHRIS-PC\\SQLEXPRESS;Database=Instituto;Trusted_Connection=True";


        public Form1()
        {
            InitializeComponent();
        }

        private void Connectar()
        {

            using (SqlConnection conn = new SqlConnection(cadena))
            {
               
                conn.Open();
                MessageBox.Show("Conexión abierta");
            }
        }

        //funcion que rellena nuestro dgv con los datos de la bbdd
        public void RellenarDt()
        {
            //creamos la coneccion
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                //hacemos un da que contendra todos los alumnos de la bbdd
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Alumnos" , conn);

                //vaciamos el dtalumnos para que se vuelva a insertar los datos actualizados
                //y llenamos nuestro dtAlumnos con los alumnos que hemos almacenado en el da
                dtAlumnos.Clear();
                da.Fill(dtAlumnos);

            }
        }

        //funcion que crea 3 alumnos basicos
        private void crearAlumnos()
        {
            //creamos una coneccion con la bbdd
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                //abrimos la coneccion
                conn.Open();
                //cadena sql que inserta 3 usuarios
                string sql = "INSERT INTO Alumnos (nombre , apellidos , edad) VALUES ('Christopher' , 'Bolocan' , 18);" +
                    "INSERT INTO Alumnos (nombre , apellidos , edad) VALUES ('David' , 'Torro' , 20);" +
                    "INSERT INTO Alumnos (nombre , apellidos , edad) VALUES ('Ioan' , 'Bolocan' , 17)"; 

                //ejecuta el comando sql 
                SqlCommand cmd = new SqlCommand(sql, conn);
                
                //nos dice cuantas filas han sido afectadas
                int filas = cmd.ExecuteNonQuery();
                MessageBox.Show("Filas afectadas: " +  filas);
            }
        }

        private void crearAlumnoNuevo(string nombre , string apellidos , int edad)
        {
            //creamos una coneccion con la bbdd
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                //abrimos la coneccion
                conn.Open();


                string sql = "INSERT INTO Alumnos (nombre , apellidos , edad) VALUES (@nombre ,@apellidos , @edad);";

                //ejecuta el comando sql 
                SqlCommand cmd = new SqlCommand(sql, conn);

                //Añadimos los valores pasados al insert
                cmd.Parameters.AddWithValue("@nombre", nombre);
                cmd.Parameters.AddWithValue("@apellidos", apellidos);
                cmd.Parameters.AddWithValue("@edad", edad);


                //nos dice cuantas filas han sido afectadas
                int filas = cmd.ExecuteNonQuery();
                MessageBox.Show("Cant. de filas afectadas: " + filas);
            }
        }


        private void Form1_Load(object sender, EventArgs e)
        {
            //Connectar();
        }
 
        private void Refrescar()
        {
            RellenarDt();
            dgvAlumnos.DataSource = null;
            dgvAlumnos.DataSource = dtAlumnos;   
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            crearAlumnos();
            Refrescar();
        }

        private void btnAgregarUno_Click(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text;
            string apellido = txtApellido.Text;
            string edad = txtEdad.Text;

            //llamamos a la funcion para que nos suba el usuario con estos datos a la bbdd
            crearAlumnoNuevo(nombre, apellido, int.Parse(edad));
            Refrescar();
        }
    }
}
