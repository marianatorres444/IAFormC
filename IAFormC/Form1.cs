using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace IAFormC
{
    public class Form1 : Form
    {
        TextBox tbnombre, tbapellidos, tbtelefono, tbestatura, tbedad;
        RadioButton rb1, rb2;
        Button gua, lim;

        public Form1()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            // Configuración del formulario
            this.Text = "✦ IAFormC ✦";
            this.Size = new Size(500, 600);
            this.BackColor = Color.FromArgb(30, 0, 30);
            this.Font = new Font("Palatino Linotype", 10);
            this.ForeColor = Color.White;

            // Logo
            Label logo = new Label
            {
                Text = "✦ IAFormC ✦",
                Font = new Font("Palatino Linotype", 20, FontStyle.Bold),
                ForeColor = Color.MediumPurple,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 60
            };
            this.Controls.Add(logo);

            // Campos
            AddLabelAndTextbox("Nombre:", out tbnombre, 80);
            AddLabelAndTextbox("Apellidos:", out tbapellidos, 130);
            AddLabelAndTextbox("Teléfono:", out tbtelefono, 180);
            AddLabelAndTextbox("Estatura:", out tbestatura, 230);
            AddLabelAndTextbox("Edad:", out tbedad, 280);

            // Género
            Label generoLabel = new Label { Text = "Género:", Location = new Point(30, 330), Size = new Size(100, 25) };
            this.Controls.Add(generoLabel);

            rb1 = new RadioButton { Text = "Masculino", Location = new Point(130, 330), ForeColor = Color.White };
            rb2 = new RadioButton { Text = "Femenino", Location = new Point(230, 330), ForeColor = Color.White };
            this.Controls.Add(rb1);
            this.Controls.Add(rb2);

            // Botones
            gua = new Button { Text = "Guardar", BackColor = Color.DarkGreen, ForeColor = Color.White, Location = new Point(100, 400), Size = new Size(100, 40) };
            gua.Click += gua_Click;
            this.Controls.Add(gua);

            lim = new Button { Text = "Limpiar", BackColor = Color.DarkRed, ForeColor = Color.White, Location = new Point(250, 400), Size = new Size(100, 40) };
            lim.Click += lim_Click;
            this.Controls.Add(lim);
        }

        private void AddLabelAndTextbox(string text, out TextBox tb, int y)
        {
            Label label = new Label { Text = text, Location = new Point(30, y), Size = new Size(100, 25) };
            tb = new TextBox { Location = new Point(130, y), Size = new Size(300, 25) };
            this.Controls.Add(label);
            this.Controls.Add(tb);
        }

        private void lim_Click(object sender, EventArgs e)
        {
            tbnombre.Clear(); tbapellidos.Clear(); tbtelefono.Clear(); tbestatura.Clear(); tbedad.Clear();
            rb1.Checked = false; rb2.Checked = false;
        }

        private void gua_Click(object sender, EventArgs e)
        {
            string nombre = tbnombre.Text.Trim();
            string apellidos = tbapellidos.Text.Trim();
            string telefono = tbtelefono.Text.Trim();
            string edad = tbedad.Text.Trim();
            string estatura = tbestatura.Text.Trim();
            string genero = rb1.Checked ? "Masculino" : rb2.Checked ? "Femenino" : "No especificado";

            string datos = $"Fecha: {DateTime.Now}\r\nNombre: {nombre}\r\nApellidos: {apellidos}\r\n" +
                           $"Teléfono: {telefono}\r\nEstatura: {estatura}\r\nEdad: {edad}\r\nGénero: {genero}";

            string ruta = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads", "IAFormC_Registro.txt");
            using (StreamWriter writer = new StreamWriter(ruta, true))
            {
                writer.WriteLine(datos);
                writer.WriteLine(new string('-', 40));
            }

            MessageBox.Show("Datos guardados correctamente.", "Confirmación", MessageBoxButtons.OK, MessageBoxIcon.Information);
            lim_Click(sender, e);
        }

        [STAThread]
        public static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
    }
}
