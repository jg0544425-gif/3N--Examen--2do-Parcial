using System;
using System.Globalization;
using System.IO.Ports;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace _3N__Examen__2do_Parcial
{
    public partial class Form1 : Form
    {
        SerialPort sp = new SerialPort();
        MySqlConnection bd;
        char led = '-';

        public Form1()
        {
            InitializeComponent();
            sp.PortName = "COM10";
            sp.BaudRate = 9600;
            sp.NewLine = "\n";
            sp.DtrEnable = true;
            sp.RtsEnable = true;
            sp.DataReceived += Sp_DataReceived;

            btnEncenido.Click += BtnOn_Click;
            btnApagado.Click += BtnOff_Click;

            tbNombre.TextChanged += TbNombre_TextChanged;
            tbNombre.Leave += TbNombre_Leave;
            tbFecha.TextChanged += TbFecha_TextChanged;
            tbFecha.Leave += TbFecha_Leave;
        }

        void AbrirBd()
        {
            try
            {
                if (bd == null)
                    bd = new MySqlConnection("server=localhost;user=root;password=;database=proyecto_arduino;");
                if (bd.State != System.Data.ConnectionState.Open)
                    bd.Open();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error abriendo BD: " + ex.Message);
            }
        }

        void Insertar(string c, string f)
        {
            try
            {
                using (var bdLocal = new MySqlConnection("server=localhost;user=root;password=;database=proyecto_arduino;"))
                {
                    bdLocal.Open();
                    DateTime fx;
                    if (!DateTime.TryParseExact(tbFecha.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out fx))
                        return;

                    using (var cmd = new MySqlCommand("INSERT INTO registros(nombre, fecha, celsius, fahrenheit, fecha_registro) VALUES(@n, @fe, @c, @f, NOW())", bdLocal))
                    {
                        cmd.Parameters.AddWithValue("@n", tbNombre.Text.Trim());
                        cmd.Parameters.AddWithValue("@fe", fx.ToString("yyyy-MM-dd"));
                        cmd.Parameters.AddWithValue("@c", c);
                        cmd.Parameters.AddWithValue("@f", f);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al insertar en MySQL: " + ex.Message);
            }
        }

        void Sp_DataReceived(object s, SerialDataReceivedEventArgs e)
        {
            try
            {
                var line = sp.ReadLine().Trim();
                string c = null;
                string f = null;

                if (line.StartsWith("C:") && line.Contains("F:"))
                {
                    var iF = line.IndexOf("F:");
                    c = line.Substring(2, iF - 2).Trim();
                    f = line.Substring(iF + 2).Trim();
                }
                else
                {
                    var m = Regex.Match(line, @"-?\d+(\.\d+)?");
                    if (m.Success)
                    {
                        c = m.Value;
                        double dc;
                        if (double.TryParse(c, System.Globalization.NumberStyles.Any, CultureInfo.InvariantCulture, out dc))
                        {
                            double df = dc * 1.8 + 32.0;
                            f = df.ToString("0.0", CultureInfo.InvariantCulture);
                        }
                    }
                }

                if (c != null && f != null)
                {
                    BeginInvoke(new Action(() =>
                    {
                        lblC.Text = "C: " + c;
                        lblF.Text = "F: " + f;
                        if (tbNombre.Text.Trim() != "" && tbFecha.Text.Trim() != "") Insertar(c, f);
                    }));
                }
            }
            catch (Exception ex)
            {
                BeginInvoke(new Action(() => MessageBox.Show("Error lectura serial: " + ex.Message)));
            }
        }

        void AsegurarPuerto()
        {
            try { if (!sp.IsOpen) sp.Open(); } catch (Exception ex) { MessageBox.Show("Error puerto: " + ex.Message); }
        }

        void BtnOn_Click(object s, EventArgs e)
        {
            AsegurarPuerto();
            try { sp.Write("b\n"); led = '1'; lblLed.Text = "LED: ENCENDIDO"; } catch (Exception ex) { MessageBox.Show("Error enviar ON: " + ex.Message); }
        }

        void BtnOff_Click(object s, EventArgs e)
        {
            AsegurarPuerto();
            try { sp.Write("a\n"); led = '0'; lblLed.Text = "LED: APAGADO"; } catch (Exception ex) { MessageBox.Show("Error enviar OFF: " + ex.Message); }
        }

        bool NombreOk(string t) { return Regex.IsMatch(t, @"^[A-Za-zÁÉÍÓÚáéíóúÑñ\s]+$"); }
        bool FechaOk(string t) { return Regex.IsMatch(t, @"^\d{2}/\d{2}/\d{4}$") && DateTime.TryParseExact(t, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out _); }

        void TbNombre_TextChanged(object s, EventArgs e)
        {
            var tb = (TextBox)s;
            if (tb.Text.Length > 0 && !Regex.IsMatch(tb.Text, @"^[A-Za-zÁÉÍÓÚáéíóúÑñ\s]*$")) { MessageBox.Show("Solo letras y espacio"); tb.Clear(); tb.Focus(); }
        }
        void TbNombre_Leave(object s, EventArgs e)
        {
            var tb = (TextBox)s;
            if (tb.Text.Length > 0 && !NombreOk(tb.Text)) { MessageBox.Show("Nombre inválido"); tb.Clear(); tb.Focus(); }
        }
        void TbFecha_TextChanged(object s, EventArgs e)
        {
            var tb = (TextBox)s;
            if (tb.Text.Length > 0 && !Regex.IsMatch(tb.Text, @"^[0-9/]*$")) { MessageBox.Show("Solo números y /"); tb.Clear(); tb.Focus(); }
        }
        void TbFecha_Leave(object s, EventArgs e)
        {
            var tb = (TextBox)s;
            if (tb.Text.Length > 0 && !FechaOk(tb.Text)) { MessageBox.Show("Formato dd/MM/yyyy"); tb.Clear(); tb.Focus(); }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            try { if (sp.IsOpen) sp.Close(); } catch { }
            try { if (bd != null) bd.Close(); } catch { }
            base.OnFormClosed(e);
        }
    }
}
