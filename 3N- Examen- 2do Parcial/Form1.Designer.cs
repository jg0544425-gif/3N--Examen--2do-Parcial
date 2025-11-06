using System.Windows.Forms;

namespace _3N__Examen__2do_Parcial
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private GroupBox gbDatos;
        private Label lblNom;
        private TextBox tbNombre;
        private Label lblFechaTxt;
        private TextBox tbFecha;
        private GroupBox gbControl;
        private Button btnEncenido;
        private Button btnApagado;
        private GroupBox gbLectura;
        private Label lblC;
        private Label lblF;
        private Label lblLed;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.gbDatos = new System.Windows.Forms.GroupBox();
            this.lblNom = new System.Windows.Forms.Label();
            this.tbNombre = new System.Windows.Forms.TextBox();
            this.lblFechaTxt = new System.Windows.Forms.Label();
            this.tbFecha = new System.Windows.Forms.TextBox();
            this.gbControl = new System.Windows.Forms.GroupBox();
            this.btnEncenido = new System.Windows.Forms.Button();
            this.btnApagado = new System.Windows.Forms.Button();
            this.gbLectura = new System.Windows.Forms.GroupBox();
            this.lblC = new System.Windows.Forms.Label();
            this.lblF = new System.Windows.Forms.Label();
            this.lblLed = new System.Windows.Forms.Label();
            this.gbDatos.SuspendLayout();
            this.gbControl.SuspendLayout();
            this.gbLectura.SuspendLayout();
            this.SuspendLayout();
            // 
            // gbDatos
            // 
            this.gbDatos.Controls.Add(this.lblNom);
            this.gbDatos.Controls.Add(this.tbNombre);
            this.gbDatos.Controls.Add(this.lblFechaTxt);
            this.gbDatos.Controls.Add(this.tbFecha);
            this.gbDatos.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.gbDatos.Location = new System.Drawing.Point(20, 23);
            this.gbDatos.Name = "gbDatos";
            this.gbDatos.Size = new System.Drawing.Size(772, 151);
            this.gbDatos.TabIndex = 1;
            this.gbDatos.TabStop = false;
            this.gbDatos.Text = "Datos";
            // 
            // lblNom
            // 
            this.lblNom.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblNom.Location = new System.Drawing.Point(16, 32);
            this.lblNom.Name = "lblNom";
            this.lblNom.Size = new System.Drawing.Size(179, 34);
            this.lblNom.TabIndex = 0;
            this.lblNom.Text = "Nombre de usuario:";
            // 
            // tbNombre
            // 
            this.tbNombre.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.tbNombre.Location = new System.Drawing.Point(201, 32);
            this.tbNombre.Name = "tbNombre";
            this.tbNombre.Size = new System.Drawing.Size(460, 34);
            this.tbNombre.TabIndex = 1;
            // 
            // lblFechaTxt
            // 
            this.lblFechaTxt.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblFechaTxt.Location = new System.Drawing.Point(16, 72);
            this.lblFechaTxt.Name = "lblFechaTxt";
            this.lblFechaTxt.Size = new System.Drawing.Size(69, 34);
            this.lblFechaTxt.TabIndex = 2;
            this.lblFechaTxt.Text = "Fecha:";
            // 
            // tbFecha
            // 
            this.tbFecha.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.tbFecha.Location = new System.Drawing.Point(91, 72);
            this.tbFecha.Name = "tbFecha";
            this.tbFecha.Size = new System.Drawing.Size(180, 34);
            this.tbFecha.TabIndex = 3;
            // 
            // gbControl
            // 
            this.gbControl.Controls.Add(this.btnEncenido);
            this.gbControl.Controls.Add(this.btnApagado);
            this.gbControl.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.gbControl.Location = new System.Drawing.Point(20, 262);
            this.gbControl.Name = "gbControl";
            this.gbControl.Size = new System.Drawing.Size(280, 143);
            this.gbControl.TabIndex = 2;
            this.gbControl.TabStop = false;
            this.gbControl.Text = "Control del led";
            // 
            // btnEncenido
            // 
            this.btnEncenido.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnEncenido.Location = new System.Drawing.Point(16, 34);
            this.btnEncenido.Name = "btnEncenido";
            this.btnEncenido.Size = new System.Drawing.Size(110, 53);
            this.btnEncenido.TabIndex = 0;
            this.btnEncenido.Text = "Encender";
            // 
            // btnApagado
            // 
            this.btnApagado.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnApagado.Location = new System.Drawing.Point(146, 34);
            this.btnApagado.Name = "btnApagado";
            this.btnApagado.Size = new System.Drawing.Size(110, 53);
            this.btnApagado.TabIndex = 1;
            this.btnApagado.Text = "Apagar";
            // 
            // gbLectura
            // 
            this.gbLectura.Controls.Add(this.lblC);
            this.gbLectura.Controls.Add(this.lblF);
            this.gbLectura.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.gbLectura.Location = new System.Drawing.Point(563, 262);
            this.gbLectura.Name = "gbLectura";
            this.gbLectura.Size = new System.Drawing.Size(300, 163);
            this.gbLectura.TabIndex = 3;
            this.gbLectura.TabStop = false;
            this.gbLectura.Text = "Temperatura";
            // 
            // lblC
            // 
            this.lblC.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblC.Location = new System.Drawing.Point(16, 30);
            this.lblC.Name = "lblC";
            this.lblC.Size = new System.Drawing.Size(260, 57);
            this.lblC.TabIndex = 0;
            this.lblC.Text = "C:";
            // 
            // lblF
            // 
            this.lblF.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblF.Location = new System.Drawing.Point(16, 87);
            this.lblF.Name = "lblF";
            this.lblF.Size = new System.Drawing.Size(260, 51);
            this.lblF.TabIndex = 1;
            this.lblF.Text = "F:";
            // 
            // lblLed
            // 
            this.lblLed.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblLed.Location = new System.Drawing.Point(15, 414);
            this.lblLed.Name = "lblLed";
            this.lblLed.Size = new System.Drawing.Size(200, 26);
            this.lblLed.TabIndex = 4;
            this.lblLed.Text = "LED: ";
            // 
            // Form1
            // 
            this.BackColor = System.Drawing.Color.PowderBlue;
            this.ClientSize = new System.Drawing.Size(974, 643);
            this.Controls.Add(this.gbDatos);
            this.Controls.Add(this.gbControl);
            this.Controls.Add(this.gbLectura);
            this.Controls.Add(this.lblLed);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Examen – Lectura y Control";
            this.gbDatos.ResumeLayout(false);
            this.gbDatos.PerformLayout();
            this.gbControl.ResumeLayout(false);
            this.gbLectura.ResumeLayout(false);
            this.ResumeLayout(false);

        }
    }
}