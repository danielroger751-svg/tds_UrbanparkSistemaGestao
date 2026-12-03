using backUrbanPark.Model;
using backUrbanPark.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace backUrbanPark.Service
{
    public static class TarifaService
    {

        public static decimal calcularPagamento(int qtdDias, int qtdHoras, int qtdMinutos)
        {
            decimal valorTotal = 0;

            DadosTarifa tarifaVigente = TarifaRepository.BuscarVigente();

            // horas incluidas 1 - 12 // hora_adivional - 6 // Pornoite 35, diaria 50

            if (tarifaVigente != null)
            {
                // Calculo de diarias
                if (qtdDias >= 1)
                {
                    valorTotal += tarifaVigente.ValorDiaria * qtdDias;
                }

                // Minutos adicionais
                if (qtdMinutos >= 15)
                {
                    valorTotal += tarifaVigente.ValorHoraAdicional;
                }

                // Cálculo das horas
                if (qtdMinutos >= 1)
                {
                    // Valor primeira hora
                    valorTotal += tarifaVigente.ValorInicial;

                    // Valor horas adicionais
                    int horasAdicionais = qtdHoras - 1;

                    valorTotal += tarifaVigente .ValorHoraAdicional * horasAdicionais;
                }

            }

            return tarifaVigente.HorasIncluidas;

        }


    }
}
