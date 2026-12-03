using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace frmUrbanPark.Parts
{

    public enum EStatusVagas { Livre, Ocupada }
    public enum ETipoVaga { Carro, Moto, PCD, Idoso }

    public partial class ctrStatusVagas : UserControl
    {

        private EStatusVagas _statusVaga;
        private string _numeroVaga;
        private int _idVaga;
        private ETipoVaga _tipoVaga;
        

        // Evento púlico com assinatura de delegado EventHandler, que será disparado quando o card for clicado (object Sender, EventArgs e)
        public event EventHandler cardClicado;


        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public EStatusVagas StatusVaga { get => _statusVaga; set => _statusVaga = value; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string NumeroVaga { get => _numeroVaga; set => _numeroVaga = value; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int IdVaga { get => _idVaga; set => _idVaga = value; }
        
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public ETipoVaga TipoVaga { get => _tipoVaga; set => _tipoVaga = value; }



        private Color _verdeClaro = Color.FromArgb(223, 247, 231);
        private Color _vermelhoClaro = Color.FromArgb(254, 224, 221);


        public ctrStatusVagas()
        {
            InitializeComponent();

            // =================================================================
            // 2. INSCRIÇÃO NOS EVENTOS INTERNOS (+=)
            // No Windows Forms, clicar em um Label ou PictureBox dentro de um
            // UserControl NÃO dispara o Click do UserControl automaticamente.
            // Por isso, conectamos o Click do fundo, do texto e da imagem
            // ao mesmo método (AoClicarNoCard), garantindo que o card inteiro
            // seja clicável.
            // =================================================================
            this.Click += AoClicarNoCard;
            this.lblNumeroVaga.Click += AoClicarNoCard;
            this.picStatusVaga.Click += AoClicarNoCard;
            this.lbl_TipoVaga.Click += AoClicarNoCard;
        }

        private void ctrStatusVagas_Load(object sender, EventArgs e)
        {

            AtualizarAparenciaCard();

        }

        private void AtualizarAparenciaCard()
        {
            this.lblNumeroVaga.Text = this.NumeroVaga;
            this.lbl_TipoVaga.Text = this.TipoVaga.ToString();
            // Define a cor de fundo conforme o status
            this.BackColor = this.StatusVaga switch
            {
                EStatusVagas.Livre => _verdeClaro,
                EStatusVagas.Ocupada => _vermelhoClaro,
                _ => this.BackColor
            };
            // Define o ícone conforme o tipo e status da vaga
            this.picStatusVaga.Image = (this.TipoVaga, this.StatusVaga) switch
            {
                (ETipoVaga.Carro, EStatusVagas.Livre) => frmUrbanPark.Properties.Resources.carIconVerde,
                (ETipoVaga.Carro, EStatusVagas.Ocupada) => frmUrbanPark.Properties.Resources.carIconVermlho,
                (ETipoVaga.Moto, EStatusVagas.Livre) => frmUrbanPark.Properties.Resources.motoIconeVerde,
                (ETipoVaga.Moto, EStatusVagas.Ocupada) => frmUrbanPark.Properties.Resources.motoIconeVermelho,
                (ETipoVaga.PCD, EStatusVagas.Livre) => frmUrbanPark.Properties.Resources.pcdVerde,
                (ETipoVaga.PCD, EStatusVagas.Ocupada) => frmUrbanPark.Properties.Resources.pcdVermelho,
                (ETipoVaga.Idoso, EStatusVagas.Livre) => frmUrbanPark.Properties.Resources.idosoVerde,
                (ETipoVaga.Idoso, EStatusVagas.Ocupada) => frmUrbanPark.Properties.Resources.idosoVermelho,
                _ => null
            };
        }


        private void AoClicarNoCard(object sender, EventArgs e)
        {
            // Dispara o evento CardClicado, se houver algum inscrito
            cardClicado?.Invoke(this, EventArgs.Empty);
        }

        private void lblNumeroVaga_Click(object sender, EventArgs e)
        {

        }
    } // Classe

} // NameSpace
