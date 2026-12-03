using backUrbanPark.Model;
using backUrbanPark.Repository;
using frmUrbanPark.Parts;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace frmUrbanPark
{
    public partial class FrmListVagas : Form
    {
        public FrmListVagas()
        {
            InitializeComponent();
        }

        private void FrmListVagas_Load(object sender, EventArgs e)
        {
            CarregarDadosEMontarVisualizacao();
        }


        private void CarregarDadosEMontarVisualizacao()
        {
            List<Vaga> listaVagas = VagaRepository.ListarTodos();

            flwCardVagas.Controls.Clear();

            foreach (var vaga in listaVagas)
            {
                int idVaga = vaga.Id;
                string strNumeroVaga = vaga.NumeroVaga.ToString();
                EStatusVagas statusVaga = Enum.Parse<EStatusVagas>(vaga.TipoStatus.ToString());
                ETipoVaga tipoVaga = Enum.Parse<ETipoVaga>(vaga.TipoVaga.ToString());

                ctrStatusVagas cardVaga = new ctrStatusVagas();

                cardVaga.IdVaga = idVaga;
                cardVaga.StatusVaga = statusVaga;
                cardVaga.NumeroVaga = strNumeroVaga;
                cardVaga.TipoVaga = tipoVaga;

                cardVaga.cardClicado += cardVaga_click;


                flwCardVagas.Controls.Add(cardVaga);

            }
        }


        private void cardVaga_click(object sender, EventArgs e)
        {

            ctrStatusVagas cardSelecionado = (ctrStatusVagas)sender;

            if (cardSelecionado.StatusVaga == EStatusVagas.Livre)
            {
                // Inicializa o formulário de entrada e passa as informações da vaga.
                FrmRegistrarEntrada frmEntrada = new FrmRegistrarEntrada(
                    cardSelecionado.NumeroVaga,
                    cardSelecionado.IdVaga
                );

                if (frmEntrada.ShowDialog() == DialogResult.OK)
                {
                    CarregarDadosEMontarVisualizacao();
                }
            }
            else
            {
                FrmRegistrarSaida frmSaida = new FrmRegistrarSaida(
                    
                );

                if(frmSaida.ShowDialog() == DialogResult.OK)
                {
                    CarregarDadosEMontarVisualizacao();
                }
            }

        }



    } // Classe

} // Namespace
