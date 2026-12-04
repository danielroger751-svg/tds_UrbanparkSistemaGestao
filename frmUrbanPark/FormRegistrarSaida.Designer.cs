namespace frmUrbanPark
{
    partial class FrmRegistrarSaida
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmRegistrarSaida));
            panel1 = new Panel();
            pictureBox3 = new PictureBox();
            pictureBox2 = new PictureBox();
            btnRegistrarSaida = new Button();
            btnCancelar = new Button();
            lblCorModelo = new Label();
            lblCliente = new Label();
            dtISaida = new DateTimePicker();
            txtCorModelo = new TextBox();
            txtNomeCliente = new TextBox();
            lblDataSaida = new Label();
            grpMovimentacao = new GroupBox();
            btnAtualizarDtHora_Click = new Button();
            grpCalculo = new GroupBox();
            panel2 = new Panel();
            lblValorPagar = new Label();
            label2 = new Label();
            txtInfoTarifa = new TextBox();
            txtInfoTempoPermanencia = new TextBox();
            lblTarifaVigente = new Label();
            lblTempoPermanencia = new Label();
            dtInfoDtEntrada = new DateTimePicker();
            HrSaida = new DateTimePicker();
            lblDataHoraEntrada = new Label();
            lblHoraSaida = new Label();
            grpDadosVeiculo = new GroupBox();
            txtVaga = new TextBox();
            textBox4 = new TextBox();
            txtPlaca = new TextBox();
            lblVaga = new Label();
            lblPlaca = new Label();
            pictureBox1 = new PictureBox();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            grpMovimentacao.SuspendLayout();
            grpCalculo.SuspendLayout();
            panel2.SuspendLayout();
            grpDadosVeiculo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.Black;
            panel1.Controls.Add(pictureBox3);
            panel1.Controls.Add(pictureBox2);
            panel1.Controls.Add(btnRegistrarSaida);
            panel1.Controls.Add(btnCancelar);
            panel1.Dock = DockStyle.Bottom;
            panel1.Location = new Point(0, 453);
            panel1.Name = "panel1";
            panel1.Size = new Size(800, 57);
            panel1.TabIndex = 12;
            // 
            // pictureBox3
            // 
            pictureBox3.BackColor = Color.Black;
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(701, 16);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(25, 28);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 7;
            pictureBox3.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.Black;
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(489, 16);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(26, 27);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 6;
            pictureBox2.TabStop = false;
            // 
            // btnRegistrarSaida
            // 
            btnRegistrarSaida.BackColor = Color.Black;
            btnRegistrarSaida.FlatStyle = FlatStyle.Flat;
            btnRegistrarSaida.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegistrarSaida.ForeColor = Color.White;
            btnRegistrarSaida.Image = Properties.Resources.icoConfirmado;
            btnRegistrarSaida.ImageAlign = ContentAlignment.MiddleLeft;
            btnRegistrarSaida.Location = new Point(486, 12);
            btnRegistrarSaida.Name = "btnRegistrarSaida";
            btnRegistrarSaida.Size = new Size(148, 36);
            btnRegistrarSaida.TabIndex = 4;
            btnRegistrarSaida.Text = "Registrar Saida";
            btnRegistrarSaida.UseVisualStyleBackColor = false;
            btnRegistrarSaida.Click += btnRegistrarSaida_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.Black;
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancelar.ForeColor = Color.White;
            btnCancelar.Image = Properties.Resources.IcoCancelar;
            btnCancelar.ImageAlign = ContentAlignment.MiddleLeft;
            btnCancelar.Location = new Point(701, 12);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(81, 36);
            btnCancelar.TabIndex = 5;
            btnCancelar.Text = "Cancelar";
            btnCancelar.TextAlign = ContentAlignment.MiddleRight;
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // lblCorModelo
            // 
            lblCorModelo.AutoSize = true;
            lblCorModelo.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCorModelo.ForeColor = Color.White;
            lblCorModelo.Location = new Point(6, 141);
            lblCorModelo.Name = "lblCorModelo";
            lblCorModelo.Size = new Size(91, 17);
            lblCorModelo.TabIndex = 0;
            lblCorModelo.Text = "Cor / Modelo:";
            // 
            // lblCliente
            // 
            lblCliente.AutoSize = true;
            lblCliente.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCliente.ForeColor = Color.White;
            lblCliente.Location = new Point(6, 35);
            lblCliente.Name = "lblCliente";
            lblCliente.Size = new Size(52, 17);
            lblCliente.TabIndex = 0;
            lblCliente.Text = "Cliente:";
            // 
            // dtISaida
            // 
            dtISaida.CustomFormat = "HH:mm";
            dtISaida.Font = new Font("Microsoft Sans Serif", 8.25F);
            dtISaida.Format = DateTimePickerFormat.Short;
            dtISaida.Location = new Point(115, 66);
            dtISaida.Name = "dtISaida";
            dtISaida.ShowUpDown = true;
            dtISaida.Size = new Size(90, 20);
            dtISaida.TabIndex = 3;
            // 
            // txtCorModelo
            // 
            txtCorModelo.BackColor = SystemColors.ScrollBar;
            txtCorModelo.Location = new Point(108, 136);
            txtCorModelo.Name = "txtCorModelo";
            txtCorModelo.Size = new Size(200, 28);
            txtCorModelo.TabIndex = 1;
            // 
            // txtNomeCliente
            // 
            txtNomeCliente.BackColor = SystemColors.ScrollBar;
            txtNomeCliente.Location = new Point(108, 32);
            txtNomeCliente.Name = "txtNomeCliente";
            txtNomeCliente.Size = new Size(200, 28);
            txtNomeCliente.TabIndex = 1;
            // 
            // lblDataSaida
            // 
            lblDataSaida.AutoSize = true;
            lblDataSaida.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDataSaida.ForeColor = Color.White;
            lblDataSaida.Location = new Point(5, 65);
            lblDataSaida.Name = "lblDataSaida";
            lblDataSaida.Size = new Size(94, 17);
            lblDataSaida.TabIndex = 0;
            lblDataSaida.Text = "Data de Saída:";
            // 
            // grpMovimentacao
            // 
            grpMovimentacao.Controls.Add(btnAtualizarDtHora_Click);
            grpMovimentacao.Controls.Add(grpCalculo);
            grpMovimentacao.Controls.Add(dtInfoDtEntrada);
            grpMovimentacao.Controls.Add(HrSaida);
            grpMovimentacao.Controls.Add(dtISaida);
            grpMovimentacao.Controls.Add(lblDataHoraEntrada);
            grpMovimentacao.Controls.Add(lblHoraSaida);
            grpMovimentacao.Controls.Add(lblDataSaida);
            grpMovimentacao.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpMovimentacao.ForeColor = Color.White;
            grpMovimentacao.Location = new Point(353, 92);
            grpMovimentacao.Name = "grpMovimentacao";
            grpMovimentacao.Size = new Size(424, 340);
            grpMovimentacao.TabIndex = 9;
            grpMovimentacao.TabStop = false;
            grpMovimentacao.Text = "Movimentação";
            // 
            // btnAtualizarDtHora_Click
            // 
            btnAtualizarDtHora_Click.BackColor = Color.Black;
            btnAtualizarDtHora_Click.FlatStyle = FlatStyle.Flat;
            btnAtualizarDtHora_Click.ForeColor = Color.White;
            btnAtualizarDtHora_Click.Location = new Point(225, 109);
            btnAtualizarDtHora_Click.Name = "btnAtualizarDtHora_Click";
            btnAtualizarDtHora_Click.Size = new Size(94, 33);
            btnAtualizarDtHora_Click.TabIndex = 4;
            btnAtualizarDtHora_Click.Text = "Atualizar";
            btnAtualizarDtHora_Click.UseVisualStyleBackColor = false;
            btnAtualizarDtHora_Click.Click += btnAtualizarDtHora_Click_Click;
            // 
            // grpCalculo
            // 
            grpCalculo.Controls.Add(panel2);
            grpCalculo.Controls.Add(txtInfoTarifa);
            grpCalculo.Controls.Add(txtInfoTempoPermanencia);
            grpCalculo.Controls.Add(lblTarifaVigente);
            grpCalculo.Controls.Add(lblTempoPermanencia);
            grpCalculo.ForeColor = Color.White;
            grpCalculo.Location = new Point(0, 167);
            grpCalculo.Margin = new Padding(3, 2, 3, 2);
            grpCalculo.Name = "grpCalculo";
            grpCalculo.Padding = new Padding(3, 2, 3, 2);
            grpCalculo.Size = new Size(424, 173);
            grpCalculo.TabIndex = 5;
            grpCalculo.TabStop = false;
            grpCalculo.Text = "Cálculo do Estacionamento";
            // 
            // panel2
            // 
            panel2.BackColor = SystemColors.ScrollBar;
            panel2.Controls.Add(lblValorPagar);
            panel2.Controls.Add(label2);
            panel2.Location = new Point(17, 121);
            panel2.Name = "panel2";
            panel2.Size = new Size(394, 41);
            panel2.TabIndex = 13;
            // 
            // lblValorPagar
            // 
            lblValorPagar.Font = new Font("Segoe UI Semibold", 16F, FontStyle.Bold);
            lblValorPagar.ForeColor = Color.Green;
            lblValorPagar.Location = new Point(221, 3);
            lblValorPagar.Name = "lblValorPagar";
            lblValorPagar.Size = new Size(170, 36);
            lblValorPagar.TabIndex = 4;
            lblValorPagar.Text = "R$ 0,00";
            lblValorPagar.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(4, 8);
            label2.Name = "label2";
            label2.Size = new Size(127, 25);
            label2.TabIndex = 3;
            label2.Text = "Total a Pagar:";
            // 
            // txtInfoTarifa
            // 
            txtInfoTarifa.BackColor = SystemColors.ScrollBar;
            txtInfoTarifa.ForeColor = SystemColors.ScrollBar;
            txtInfoTarifa.Location = new Point(173, 83);
            txtInfoTarifa.Margin = new Padding(3, 2, 3, 2);
            txtInfoTarifa.Multiline = true;
            txtInfoTarifa.Name = "txtInfoTarifa";
            txtInfoTarifa.ReadOnly = true;
            txtInfoTarifa.Size = new Size(238, 25);
            txtInfoTarifa.TabIndex = 1;
            // 
            // txtInfoTempoPermanencia
            // 
            txtInfoTempoPermanencia.BackColor = SystemColors.ScrollBar;
            txtInfoTempoPermanencia.ForeColor = SystemColors.ScrollBar;
            txtInfoTempoPermanencia.Location = new Point(173, 32);
            txtInfoTempoPermanencia.Margin = new Padding(3, 2, 3, 2);
            txtInfoTempoPermanencia.Name = "txtInfoTempoPermanencia";
            txtInfoTempoPermanencia.ReadOnly = true;
            txtInfoTempoPermanencia.Size = new Size(238, 28);
            txtInfoTempoPermanencia.TabIndex = 1;
            // 
            // lblTarifaVigente
            // 
            lblTarifaVigente.AutoSize = true;
            lblTarifaVigente.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTarifaVigente.ForeColor = Color.White;
            lblTarifaVigente.Location = new Point(17, 86);
            lblTarifaVigente.Name = "lblTarifaVigente";
            lblTarifaVigente.Size = new Size(93, 17);
            lblTarifaVigente.TabIndex = 0;
            lblTarifaVigente.Text = "Tarifa Vigente:";
            // 
            // lblTempoPermanencia
            // 
            lblTempoPermanencia.AutoSize = true;
            lblTempoPermanencia.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTempoPermanencia.ForeColor = Color.White;
            lblTempoPermanencia.Location = new Point(9, 35);
            lblTempoPermanencia.Name = "lblTempoPermanencia";
            lblTempoPermanencia.Size = new Size(153, 17);
            lblTempoPermanencia.TabIndex = 0;
            lblTempoPermanencia.Text = "Tempo de Permanência:";
            // 
            // dtInfoDtEntrada
            // 
            dtInfoDtEntrada.CustomFormat = "dd/MM/yyyy HH:mm";
            dtInfoDtEntrada.Font = new Font("Microsoft Sans Serif", 8.25F);
            dtInfoDtEntrada.Format = DateTimePickerFormat.Custom;
            dtInfoDtEntrada.Location = new Point(173, 32);
            dtInfoDtEntrada.Name = "dtInfoDtEntrada";
            dtInfoDtEntrada.Size = new Size(169, 20);
            dtInfoDtEntrada.TabIndex = 4;
            // 
            // HrSaida
            // 
            HrSaida.CustomFormat = "HH:mm";
            HrSaida.Font = new Font("Microsoft Sans Serif", 8.25F);
            HrSaida.Format = DateTimePickerFormat.Custom;
            HrSaida.Location = new Point(115, 111);
            HrSaida.Name = "HrSaida";
            HrSaida.ShowUpDown = true;
            HrSaida.Size = new Size(90, 20);
            HrSaida.TabIndex = 3;
            // 
            // lblDataHoraEntrada
            // 
            lblDataHoraEntrada.AutoSize = true;
            lblDataHoraEntrada.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDataHoraEntrada.ForeColor = Color.White;
            lblDataHoraEntrada.Location = new Point(5, 29);
            lblDataHoraEntrada.Name = "lblDataHoraEntrada";
            lblDataHoraEntrada.Size = new Size(152, 17);
            lblDataHoraEntrada.TabIndex = 0;
            lblDataHoraEntrada.Text = "Data / Hora de Entrada:";
            // 
            // lblHoraSaida
            // 
            lblHoraSaida.AutoSize = true;
            lblHoraSaida.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblHoraSaida.ForeColor = Color.White;
            lblHoraSaida.Location = new Point(3, 111);
            lblHoraSaida.Name = "lblHoraSaida";
            lblHoraSaida.Size = new Size(96, 17);
            lblHoraSaida.TabIndex = 0;
            lblHoraSaida.Text = "Hora de Saída:";
            // 
            // grpDadosVeiculo
            // 
            grpDadosVeiculo.Controls.Add(txtVaga);
            grpDadosVeiculo.Controls.Add(txtCorModelo);
            grpDadosVeiculo.Controls.Add(textBox4);
            grpDadosVeiculo.Controls.Add(txtPlaca);
            grpDadosVeiculo.Controls.Add(lblVaga);
            grpDadosVeiculo.Controls.Add(txtNomeCliente);
            grpDadosVeiculo.Controls.Add(lblCorModelo);
            grpDadosVeiculo.Controls.Add(lblPlaca);
            grpDadosVeiculo.Controls.Add(lblCliente);
            grpDadosVeiculo.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpDadosVeiculo.ForeColor = Color.White;
            grpDadosVeiculo.Location = new Point(20, 92);
            grpDadosVeiculo.Name = "grpDadosVeiculo";
            grpDadosVeiculo.Size = new Size(327, 219);
            grpDadosVeiculo.TabIndex = 10;
            grpDadosVeiculo.TabStop = false;
            grpDadosVeiculo.Text = "Dados do Veículo";
            // 
            // txtVaga
            // 
            txtVaga.BackColor = SystemColors.ScrollBar;
            txtVaga.Location = new Point(108, 177);
            txtVaga.Name = "txtVaga";
            txtVaga.Size = new Size(73, 28);
            txtVaga.TabIndex = 1;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(506, 165);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(200, 28);
            textBox4.TabIndex = 1;
            // 
            // txtPlaca
            // 
            txtPlaca.BackColor = SystemColors.ScrollBar;
            txtPlaca.Location = new Point(108, 83);
            txtPlaca.Name = "txtPlaca";
            txtPlaca.Size = new Size(200, 28);
            txtPlaca.TabIndex = 1;
            // 
            // lblVaga
            // 
            lblVaga.AutoSize = true;
            lblVaga.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblVaga.ForeColor = Color.White;
            lblVaga.Location = new Point(6, 181);
            lblVaga.Name = "lblVaga";
            lblVaga.Size = new Size(40, 17);
            lblVaga.TabIndex = 0;
            lblVaga.Text = "Vaga:";
            // 
            // lblPlaca
            // 
            lblPlaca.AutoSize = true;
            lblPlaca.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPlaca.ForeColor = Color.White;
            lblPlaca.Location = new Point(6, 85);
            lblPlaca.Name = "lblPlaca";
            lblPlaca.Size = new Size(42, 17);
            lblPlaca.TabIndex = 0;
            lblPlaca.Text = "Placa:";
            // 
            // pictureBox1
            // 
            pictureBox1.Dock = DockStyle.Top;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(800, 86);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 11;
            pictureBox1.TabStop = false;
            // 
            // FrmRegistrarSaida
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Black;
            ClientSize = new Size(800, 510);
            Controls.Add(panel1);
            Controls.Add(pictureBox1);
            Controls.Add(grpMovimentacao);
            Controls.Add(grpDadosVeiculo);
            Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FrmRegistrarSaida";
            Text = "Registro Saidas";
            Load += FrmRegistrarSaida_Load;
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            grpMovimentacao.ResumeLayout(false);
            grpMovimentacao.PerformLayout();
            grpCalculo.ResumeLayout(false);
            grpCalculo.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            grpDadosVeiculo.ResumeLayout(false);
            grpDadosVeiculo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button btnRegistrarSaida;
        private Button btnCancelar;
        private Label lblCorModelo;
        private Label lblCliente;
        private DateTimePicker dtISaida;
        private TextBox txtCorModelo;
        private TextBox txtNomeCliente;
        private Label lblDataSaida;
        private GroupBox grpMovimentacao;
        private GroupBox grpDadosVeiculo;
        private Label lblPlaca;
        private TextBox txtPlaca;
        private DateTimePicker dtInfoDtEntrada;
        private Label lblDataHoraEntrada;
        private TextBox txtVaga;
        private Label lblVaga;
        private DateTimePicker HrSaida;
        private Label lblHoraSaida;
        private GroupBox grpCalculo;
        private Label lblTempoPermanencia;
        private Label lblTarifaVigente;
        private TextBox textBox4;
        private TextBox txtInfoTempoPermanencia;
        private TextBox txtInfoTarifa;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private PictureBox pictureBox3;
        private Button btnAtualizarDtHora_Click;
        private Label label2;
        private Panel panel2;
        private Label lblValorPagar;
    }
}