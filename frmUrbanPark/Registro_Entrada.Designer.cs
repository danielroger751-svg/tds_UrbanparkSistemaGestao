namespace frmUrbanPark
{
    partial class Registro_Entrada
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Registro_Entrada));
            groupBox1 = new GroupBox();
            txtCPF = new TextBox();
            txtNome = new TextBox();
            label2 = new Label();
            label1 = new Label();
            groupBox2 = new GroupBox();
            textBox2 = new TextBox();
            textBox1 = new TextBox();
            labEndereco = new Label();
            labContato = new Label();
            groupBox3 = new GroupBox();
            labDataEntrada = new Label();
            dateTimePicker1 = new DateTimePicker();
            panel2 = new Panel();
            pictureBox3 = new PictureBox();
            pictureBox4 = new PictureBox();
            butCancelar = new Button();
            butCadastrar = new Button();
            mySqlDataAdapter1 = new MySqlConnector.MySqlDataAdapter();
            pictureBox1 = new PictureBox();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txtCPF);
            groupBox1.Controls.Add(txtNome);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox1.ForeColor = Color.White;
            groupBox1.Location = new Point(12, 97);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(776, 126);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Cadastrar Cliente";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // txtCPF
            // 
            txtCPF.BackColor = SystemColors.ScrollBar;
            txtCPF.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtCPF.Location = new Point(76, 77);
            txtCPF.Name = "txtCPF";
            txtCPF.Size = new Size(226, 25);
            txtCPF.TabIndex = 4;
            // 
            // txtNome
            // 
            txtNome.BackColor = SystemColors.ScrollBar;
            txtNome.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNome.Location = new Point(76, 29);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(385, 25);
            txtNome.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(14, 77);
            label2.Name = "label2";
            label2.Size = new Size(32, 17);
            label2.TabIndex = 2;
            label2.Text = "CPF:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(14, 29);
            label1.Name = "label1";
            label1.Size = new Size(47, 17);
            label1.TabIndex = 1;
            label1.Text = "Nome:";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(textBox2);
            groupBox2.Controls.Add(textBox1);
            groupBox2.Controls.Add(labEndereco);
            groupBox2.Controls.Add(labContato);
            groupBox2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox2.ForeColor = Color.White;
            groupBox2.Location = new Point(12, 229);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(372, 144);
            groupBox2.TabIndex = 2;
            groupBox2.TabStop = false;
            groupBox2.Text = "Dados do Cliente";
            // 
            // textBox2
            // 
            textBox2.BackColor = SystemColors.ScrollBar;
            textBox2.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox2.Location = new Point(108, 73);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(247, 25);
            textBox2.TabIndex = 3;
            // 
            // textBox1
            // 
            textBox1.BackColor = SystemColors.ScrollBar;
            textBox1.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox1.Location = new Point(108, 38);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(247, 25);
            textBox1.TabIndex = 2;
            // 
            // labEndereco
            // 
            labEndereco.AutoSize = true;
            labEndereco.Location = new Point(14, 75);
            labEndereco.Name = "labEndereco";
            labEndereco.Size = new Size(77, 21);
            labEndereco.TabIndex = 1;
            labEndereco.Text = "Endereço:";
            // 
            // labContato
            // 
            labContato.AutoSize = true;
            labContato.Location = new Point(14, 38);
            labContato.Name = "labContato";
            labContato.Size = new Size(68, 21);
            labContato.TabIndex = 0;
            labContato.Text = "Contato:";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(labDataEntrada);
            groupBox3.Controls.Add(dateTimePicker1);
            groupBox3.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox3.ForeColor = Color.White;
            groupBox3.Location = new Point(425, 229);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(363, 144);
            groupBox3.TabIndex = 3;
            groupBox3.TabStop = false;
            groupBox3.Text = "Movimentação";
            // 
            // labDataEntrada
            // 
            labDataEntrada.AutoSize = true;
            labDataEntrada.Location = new Point(6, 64);
            labDataEntrada.Name = "labDataEntrada";
            labDataEntrada.Size = new Size(123, 21);
            labDataEntrada.TabIndex = 2;
            labDataEntrada.Text = "Data de Entrada:";
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dateTimePicker1.Format = DateTimePickerFormat.Custom;
            dateTimePicker1.Location = new Point(148, 64);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(200, 25);
            dateTimePicker1.TabIndex = 0;
            // 
            // panel2
            // 
            panel2.Controls.Add(pictureBox3);
            panel2.Controls.Add(pictureBox4);
            panel2.Controls.Add(butCancelar);
            panel2.Controls.Add(butCadastrar);
            panel2.Dock = DockStyle.Bottom;
            panel2.Location = new Point(0, 392);
            panel2.Name = "panel2";
            panel2.Size = new Size(800, 58);
            panel2.TabIndex = 4;
            // 
            // pictureBox3
            // 
            pictureBox3.BackColor = Color.Transparent;
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(682, 15);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(28, 29);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 9;
            pictureBox3.TabStop = false;
            // 
            // pictureBox4
            // 
            pictureBox4.BackColor = Color.Transparent;
            pictureBox4.Image = (Image)resources.GetObject("pictureBox4.Image");
            pictureBox4.Location = new Point(506, 15);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(28, 29);
            pictureBox4.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox4.TabIndex = 8;
            pictureBox4.TabStop = false;
            // 
            // butCancelar
            // 
            butCancelar.BackColor = Color.Black;
            butCancelar.FlatStyle = FlatStyle.Flat;
            butCancelar.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            butCancelar.ForeColor = Color.White;
            butCancelar.Location = new Point(672, 12);
            butCancelar.Name = "butCancelar";
            butCancelar.Size = new Size(101, 34);
            butCancelar.TabIndex = 1;
            butCancelar.Text = "Cancelar";
            butCancelar.TextAlign = ContentAlignment.MiddleRight;
            butCancelar.UseVisualStyleBackColor = false;
            // 
            // butCadastrar
            // 
            butCadastrar.BackColor = Color.Black;
            butCadastrar.FlatStyle = FlatStyle.Flat;
            butCadastrar.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            butCadastrar.ForeColor = Color.White;
            butCadastrar.Location = new Point(494, 12);
            butCadastrar.Name = "butCadastrar";
            butCadastrar.Size = new Size(154, 34);
            butCadastrar.TabIndex = 0;
            butCadastrar.Text = "Cadastrar Cliente";
            butCadastrar.TextAlign = ContentAlignment.MiddleRight;
            butCadastrar.UseVisualStyleBackColor = false;
            // 
            // mySqlDataAdapter1
            // 
            mySqlDataAdapter1.DeleteCommand = null;
            mySqlDataAdapter1.InsertCommand = null;
            mySqlDataAdapter1.SelectCommand = null;
            mySqlDataAdapter1.UpdateBatchSize = 0;
            mySqlDataAdapter1.UpdateCommand = null;
            // 
            // pictureBox1
            // 
            pictureBox1.Dock = DockStyle.Top;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(800, 91);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 5;
            pictureBox1.TabStop = false;
            // 
            // Registro_Entrada
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Black;
            ClientSize = new Size(800, 450);
            Controls.Add(pictureBox1);
            Controls.Add(panel2);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Registro_Entrada";
            Text = "Cadastrar Cliente";
            TransparencyKey = Color.Transparent;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private Panel panel2;
        private Button butCadastrar;
        private Button butCancelar;
        private Label label1;
        private Label label2;
        private Label labContato;
        private Label labEndereco;
        private Label labDataEntrada;
        private MySqlConnector.MySqlDataAdapter mySqlDataAdapter1;
        private DateTimePicker dateTimePicker1;
        private PictureBox pictureBox1;
        private TextBox txtNome;
        private TextBox txtCPF;
        private TextBox textBox1;
        private TextBox textBox2;
        private PictureBox pictureBox4;
        private PictureBox pictureBox3;
    }
}