using backUrbanPark.Model;
using backUrbanPark.Model.DTO;
using backUrbanPark.Repository;
using backUrbanPark.Service;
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
    public partial class FrmRegistrarSaida : Form
    {
        private string _numVaga;
        private int _idVaga;

        private DadosSaidaVeiculo? _dados = null;
        private decimal vlrPagamento = 0;
        DateTime dataHoraSaida;



        public FrmRegistrarSaida()
        {
            InitializeComponent();
        }

        private void btnBuscarPorPlaca_Click(object sender, EventArgs e)
        {

        }

        private void FrmRegistrarSaida_Load(object sender, EventArgs e)
        {
            _dados = SaidaVeiculoRepository.BuscarMovimentacaoAbertaPorIdVaga(_idVaga);

            if (_dados == null)
            {
                return;
            }

            bool sucesso = SaidaVeiculoRepository.RegistrarSaida(
                _dados.IdMovimentacao, 
                dataHoraSaida, 
                vlrPagamento
                );

            if (sucesso)
            {
                MessageBox.Show("Movimentação Registrada com Sucesso!",
                    "Sucesso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }

            // Dados do veículo
            txtPlaca.Text = _dados.Placa;
            txtNomeCliente.Text = _dados.NomeCliente;
            txtCorModelo.Text = $"{_dados.Cor}/{_dados.Modelo}";
            txtVaga.Text = _dados.NumeroVaga.ToString();

            // Movimentação
            dtInfoDtEntrada.Value = _dados.DataHoraEntrada;

            // Somente leitura
            txtPlaca.ReadOnly = true;
            txtNomeCliente.ReadOnly = true;
            txtCorModelo.ReadOnly = true;
            txtVaga.ReadOnly = true;
            dtInfoDtEntrada.Enabled = false;

            AtualizarHoraSaida();

            DateTime daraHoraSaida = HrSaida.Value
                .AddHours(HrSaida.Value.Hour)
                .AddMinutes(HrSaida.Value.Minute)
                .AddSeconds(HrSaida.Value.Second);

            calcularDiferencaPermanencia(_dados.DataHoraEntrada, daraHoraSaida);
        }


        private void btnAtualizarDtHora_Click_Click(object sender, EventArgs e)
        {
            AtualizarHoraSaida();
        }

        private void AtualizarHoraSaida()
        {
            dtISaida.Value = DateTime.Now.Date;
            HrSaida.Value = DateTime.Today
                .AddHours(DateTime.Now.Hour)
                .AddMinutes(DateTime.Now.Minute);


        }

        private void calcularDiferencaPermanencia(DateTime hInicio, DateTime hFim)
        {
            TimeSpan diferenca = hFim - hInicio;

            int qtdTotalHoras = (int)diferenca.TotalHours;

            int qtdHoras = (int)diferenca.Hours;
            int qtdMinutos = diferenca.Minutes;
            int qtdDias = diferenca.Days;

            vlrPagamento = TarifaService.calcularPagamento(qtdDias, qtdHoras, qtdMinutos);

            if (qtdDias >= 1)
            {
                txtInfoTempoPermanencia.Text =
                    $"{qtdDias.ToString()}, {(qtdDias > 1 ? "dias" : "dia")}, " +
                    $"{qtdHoras:D2}:{qtdMinutos:D2}";
            }
            else
            {
                txtInfoTempoPermanencia.Text = $"{qtdHoras:D2}:{qtdMinutos:D2} Horas";
            }

            lblValorPagar.Text = vlrPagamento.ToString("C2");


        }

        private void TempoPermanencia_Click()
        {

        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }

        private void btnRegistrarSaida_Click(object sender, EventArgs e)
        {
            SaidaVeiculoRepository.RegistrarSaida(_dados.IdMovimentacao, dataHoraSaida, vlrPagamento);
        }
    }
}

    

