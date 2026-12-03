using backUrbanPark.Model;
using backUrbanPark.Model.DTO;
using backUrbanPark.Repository;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using EntradaRepository = backUrbanPark.Repository.EntradaRepository;

namespace frmUrbanPark
{
    public partial class FrmRegistrarEntrada : Form
    {

        private string _numVaga;
        private int _idVaga;

        private DadosEntradaVeiculo? dadosVeiculo = null;

        public FrmRegistrarEntrada()
        {
            InitializeComponent();
        }



        public FrmRegistrarEntrada(string numVaga, int idVaga) : this()
        {
            _numVaga = numVaga;
            _idVaga = idVaga;
        }

        private void FrmRegistrarEntrada_Load(object sender, EventArgs e)
        {

            txtVagaSelecionada.Text = _numVaga;
            txtVagaSelecionada.Enabled = false;

            dtInfoDtEntrada.Value = DateTime.Now.Date;
            dtInfoDtEntrada.Value = DateTime.Today
                .AddHours(DateTime.Now.Hour)
                .AddMinutes(DateTime.Now.Minute);

            dtInfoDtEntrada.Enabled = false;
            dtInfoHrEntrada.Enabled = false;

        }

        private void btnBuscarPorPlaca_Click(object sender, EventArgs e)
        {

            dadosVeiculo = new DadosEntradaVeiculo();

            dadosVeiculo = EntradaRepository.BuscarDadosPorPlaca(mskPlacaVeiculo.Text);

            if (dadosVeiculo == null)
            {
                MessageBox.Show("Veiculo não encontrado",
                    "Atenção",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Exclamation
                );
                txtNomeCliente.Clear();
                txtCorModelo.Clear();


                return;
            }

            btnRegistrarEntrada.Enabled = true;
            txtNomeCliente.Text = dadosVeiculo.NomeCliente;
            txtCorModelo.Text = $"{dadosVeiculo.Cor}/{dadosVeiculo.Modelo}";

        }

        private void btnregistrarEntrada_Click(object sender, EventArgs e)
        {
            // ERRADO

        }

        private void btnRegistrarEntrada_Click_1(object sender, EventArgs e)
        {
            /* Criar um objeto de movimentação
            * Data/Hora - OK
            * id_vaga - OK
            * id_veiculo - OK
            * id_funcionario - OK
            */

            if (dadosVeiculo == null)
            {
                MessageBox.Show("Não foi possível validar o veiculo");
                return;
            }

            DateTime dataHoraEntrada = dtInfoDtEntrada.Value.Date.AddHours(dtInfoHrEntrada.Value.Hour).AddMinutes(dtInfoHrEntrada.Value.Minute).AddSeconds(dtInfoHrEntrada.Value.Second);


            int idVeiculo = dadosVeiculo.IdVeiculo;
            int idVaga = _idVaga;
            int idFuncionario = 3;

            Movimentacao novamovimentacao = new Movimentacao(idVeiculo, idVaga, idFuncionario, dataHoraEntrada);

            if (MovimentacaoRepository.RegistrarEntrada(novamovimentacao))
            {
                MessageBox.Show("Movimentação registrada com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
    }
}
