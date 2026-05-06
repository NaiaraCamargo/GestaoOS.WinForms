using GestaoOS.WinForms.Entities;
using GestaoOS.WinForms.Exceptions;
using GestaoOS.WinForms.Infra;
using GestaoOS.WinForms.Services;
using GestaoOS.WinForms.Utils;
using GestaoOS.WinForms.UI.Styles;
using Microsoft.Reporting.WinForms;
using Npgsql;
using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace GestaoOS.WinForms.UI
{
    public partial class FrmRelatorioOrdensServico : Form
    {
        private readonly RelatorioService _relatorioService;
        private readonly ClienteService _clienteService;

        private List<RelatorioOrdemServicoDto> _dadosRelatorio;

        public FrmRelatorioOrdensServico()
        {
            InitializeComponent();

            _relatorioService = new RelatorioService();
            _clienteService = new ClienteService();
            _dadosRelatorio = new List<RelatorioOrdemServicoDto>();

            AplicarEstilo();
        }

        private void FrmRelatorioOrdensServico_Load(object sender, EventArgs e)
        {
            ConfigurarTela();
            CarregarClientes();
            LimparFiltros();
        }

        private void ConfigurarTela()
        {
            dtpDataInicial.Format = DateTimePickerFormat.Short;
            dtpDataFinal.Format = DateTimePickerFormat.Short;

            cboStatus.Items.Clear();
            cboStatus.Items.Add("Todos");
            cboStatus.Items.Add("Aberta");
            cboStatus.Items.Add("Em Andamento");
            cboStatus.Items.Add("Concluída");
            cboStatus.Items.Add("Cancelada");
            cboStatus.SelectedIndex = 0;
            cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;

            cboCliente.DropDownStyle = ComboBoxStyle.DropDownList;

            reportViewerOS.ProcessingMode = ProcessingMode.Local;
            reportViewerOS.LocalReport.DataSources.Clear();
        }

        private void CarregarClientes()
        {
            try
            {
                var clientes = _clienteService.Pesquisar(
                    string.Empty,
                    string.Empty,
                    null,
                    1,
                    1000
                );

                clientes.Insert(0, new Cliente
                {
                    Id = 0,
                    Nome = "Todos"
                });

                cboCliente.DataSource = null;
                cboCliente.DisplayMember = "Nome";
                cboCliente.ValueMember = "Id";
                cboCliente.DataSource = clientes;
            }
            catch (Exception ex)
            {
                AppLogger.Error(ex);

                MessageBox.Show(
                    "Erro ao carregar clientes.",
                    "Erro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnGerarRelatorio_Click(object sender, EventArgs e)
        {
            GerarRelatorio();
        }

        private void GerarRelatorio()
        {
            try
            {
                DateTime dataInicial = dtpDataInicial.Value.Date;
                DateTime dataFinal = dtpDataFinal.Value.Date.AddDays(1).AddTicks(-1);

                int? clienteId = null;

                if (cboCliente.SelectedValue != null)
                {
                    var idSelecionado = Convert.ToInt32(cboCliente.SelectedValue);

                    if (idSelecionado > 0)
                        clienteId = idSelecionado;
                }

                string status = null;

                if (cboStatus.SelectedItem != null && cboStatus.SelectedItem.ToString() != "Todos")
                    status = cboStatus.SelectedItem.ToString();

                _dadosRelatorio = _relatorioService.GerarRelatorioOrdensServico(
                    dataInicial,
                    dataFinal,
                    clienteId,
                    status
                );

                if (_dadosRelatorio == null || _dadosRelatorio.Count == 0)
                {
                    reportViewerOS.LocalReport.DataSources.Clear();
                    reportViewerOS.RefreshReport();

                    MessageBox.Show(
                        "Não existem ordens de serviço para os filtros selecionados.",
                        "Relatório sem dados",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    return;
                }

                ConfigurarReportViewer(dataInicial, dataFinal, status);

                reportViewerOS.RefreshReport();
            }
            catch (RegraNegocioException ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Atenção",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
            catch (PostgresException ex)
            {
                AppLogger.Error(ex);

                MessageBox.Show(
                    DatabaseExceptionHandler.ObterMensagemAmigavel(ex),
                    "Erro no banco de dados",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            catch (Exception ex)
            {
                AppLogger.Error(ex);

                MessageBox.Show(
                    "Ocorreu um erro inesperado ao gerar o relatório.",
                    "Erro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void ConfigurarReportViewer(DateTime dataInicial, DateTime dataFinal, string status)
        {
            reportViewerOS.LocalReport.DataSources.Clear();

            var caminhoRelatorio = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Reports",
                "RelatorioOrdensServico.rdlc"
            );

            reportViewerOS.LocalReport.ReportPath = caminhoRelatorio;

            var dataSource = new ReportDataSource(
                "DsOrdensServico",
                _dadosRelatorio
            );

            reportViewerOS.LocalReport.DataSources.Add(dataSource);

            var totalGeral = 0m;
            var totalImpostos = 0m;
            var quantidadeOS = _dadosRelatorio.Count;

            foreach (var item in _dadosRelatorio)
            {
                totalGeral += item.ValorTotal;
                totalImpostos += item.ValorImpostos;
            }

            string clienteFiltro = "Todos";

            if (cboCliente.SelectedItem is Cliente clienteSelecionado)
                clienteFiltro = clienteSelecionado.Nome;

            string statusFiltro = string.IsNullOrWhiteSpace(status) ? "Todos" : status;

            var parametros = new List<ReportParameter>
            {
                new ReportParameter("Periodo", dataInicial.ToString("dd/MM/yyyy") + " a " + dataFinal.ToString("dd/MM/yyyy")),
                new ReportParameter("ClienteFiltro", clienteFiltro),
                new ReportParameter("StatusFiltro", statusFiltro),
                new ReportParameter("TotalGeral", totalGeral.ToString("N2")),
                new ReportParameter("TotalImpostos", totalImpostos.ToString("N2")),
                new ReportParameter("QuantidadeOS", quantidadeOS.ToString())
            };

            reportViewerOS.LocalReport.SetParameters(parametros);
        }

        private void btnExportarPdf_Click(object sender, EventArgs e)
        {
            try
            {
                if (_dadosRelatorio == null || _dadosRelatorio.Count == 0)
                {
                    MessageBox.Show(
                        "Gere o relatório antes de exportar.",
                        "Atenção",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    return;
                }

                using (var dialog = new SaveFileDialog())
                {
                    dialog.Filter = "Arquivo PDF (*.pdf)|*.pdf";
                    dialog.FileName = GerarNomeArquivoRelatorio();

                    if (dialog.ShowDialog() != DialogResult.OK)
                        return;

                    Warning[] warnings;
                    string[] streamIds;
                    string mimeType;
                    string encoding;
                    string extension;

                    byte[] bytes = reportViewerOS.LocalReport.Render(
                        "PDF",
                        null,
                        out mimeType,
                        out encoding,
                        out extension,
                        out streamIds,
                        out warnings
                    );

                    File.WriteAllBytes(dialog.FileName, bytes);

                    MessageBox.Show(
                        "Relatório exportado com sucesso.",
                        "Sucesso",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
            }
            catch (Exception ex)
            {
                AppLogger.Error(ex);

                MessageBox.Show(
                    "Ocorreu um erro ao exportar o relatório para PDF.",
                    "Erro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            LimparFiltros();
        }

        private void LimparFiltros()
        {
            dtpDataInicial.Value = DateTime.Today.AddDays(-30);
            dtpDataFinal.Value = DateTime.Today;

            if (cboCliente.Items.Count > 0)
                cboCliente.SelectedIndex = 0;

            cboStatus.SelectedIndex = 0;

            _dadosRelatorio.Clear();

            reportViewerOS.LocalReport.DataSources.Clear();
            reportViewerOS.RefreshReport();
        }

        private void btnFechar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private string GerarNomeArquivoRelatorio()
        {
            var dataInicial = dtpDataInicial.Value.Date.ToString("yyyyMMdd");
            var dataFinal = dtpDataFinal.Value.Date.ToString("yyyyMMdd");

            var cliente = "TodosClientes";

            if (cboCliente.SelectedItem is Cliente clienteSelecionado && clienteSelecionado.Id > 0)
                cliente = FileUtils.LimparNomeArquivo(clienteSelecionado.Nome);

            var status = "TodosStatus";

            if (cboStatus.SelectedItem != null && cboStatus.SelectedItem.ToString() != "Todos")
                status = FileUtils.LimparNomeArquivo(cboStatus.SelectedItem.ToString());

            return $"Relatorio_OrdensServico_{cliente}_{status}_{dataInicial}_a_{dataFinal}.pdf";
        }

        private void AplicarEstilo()
        {
            Text = "Relatório de Ordens de Serviço";

            AppStyle.AplicarFormulario(this);

            AppStyle.AplicarGroupBox(grpFiltros);

            AppStyle.AplicarLabel(lblDataInicial);
            AppStyle.AplicarLabel(lblDataFinal);
            AppStyle.AplicarLabel(lblCliente);
            AppStyle.AplicarLabel(lblStatus);

            AppStyle.AplicarComboBox(cboCliente);
            AppStyle.AplicarComboBox(cboStatus);

            AppStyle.AplicarBotaoPrimario(btnGerarRelatorio);
            AppStyle.AplicarBotaoSecundario(btnExportarPdf);
            AppStyle.AplicarBotaoSecundario(btnLimpar);
            AppStyle.AplicarBotaoSecundario(btnFechar);
        }
    }
}