using GestaoOS.WinForms.Entities;
using GestaoOS.WinForms.Exceptions;
using GestaoOS.WinForms.Infra;
using GestaoOS.WinForms.Services;
using GestaoOS.WinForms.UI.Styles;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace GestaoOS.WinForms.UI
{
    public partial class FrmOrdensServico : Form
    {
        private readonly OrdemServicoService _ordemServicoService;
        private readonly ClienteService _clienteService;

        private int _paginaAtual = 1;
        private const int TamanhoPagina = 20;

        public FrmOrdensServico()
        {
            InitializeComponent();

            _ordemServicoService = new OrdemServicoService();
            _clienteService = new ClienteService();

            AplicarEstilo();
        }

        private void FrmOrdensServico_Load(object sender, EventArgs e)
        {
            ConfigurarTela();
            ConfigurarGrid();
            CarregarClientes();
            PesquisarOrdensServico();
        }

        private void ConfigurarTela()
        {
            dtpDataInicial.Format = DateTimePickerFormat.Short;
            dtpDataFinal.Format = DateTimePickerFormat.Short;

            dtpDataInicial.Value = DateTime.Today.AddDays(-30);
            dtpDataFinal.Value = DateTime.Today;

            cboStatus.Items.Clear();
            cboStatus.Items.Add("Todos");
            cboStatus.Items.Add("Aberta");
            cboStatus.Items.Add("Em Andamento");
            cboStatus.Items.Add("Concluída");
            cboStatus.Items.Add("Cancelada");
            cboStatus.SelectedIndex = 0;
            cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;

            lblPagina.Text = "Página 1";
        }

        private void ConfigurarGrid()
        {
            dgvOrdensServico.AutoGenerateColumns = false;
            dgvOrdensServico.Columns.Clear();

            dgvOrdensServico.ReadOnly = true;
            dgvOrdensServico.AllowUserToAddRows = false;
            dgvOrdensServico.AllowUserToDeleteRows = false;
            dgvOrdensServico.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOrdensServico.MultiSelect = false;
            dgvOrdensServico.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvOrdensServico.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Id",
                HeaderText = "Id",
                Name = "Id",
                Width = 60
            });

            dgvOrdensServico.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ClienteNome",
                HeaderText = "Cliente",
                Name = "ClienteNome"
            });

            dgvOrdensServico.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "DataAbertura",
                HeaderText = "Abertura",
                Name = "DataAbertura",
                DefaultCellStyle = { Format = "dd/MM/yyyy" }
            });

            dgvOrdensServico.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "DataConclusao",
                HeaderText = "Conclusão",
                Name = "DataConclusao",
                DefaultCellStyle = { Format = "dd/MM/yyyy" }
            });

            dgvOrdensServico.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Status",
                HeaderText = "Status",
                Name = "Status"
            });

            dgvOrdensServico.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ValorTotal",
                HeaderText = "Valor Total",
                Name = "ValorTotal",
                DefaultCellStyle = { Format = "C2" }
            });

            dgvOrdensServico.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Versao",
                HeaderText = "Versão",
                Name = "Versao",
                Width = 70
            });
        }

        private void CarregarClientes()
        {
            try
            {
                var clientes = _clienteService.Pesquisar(
                    string.Empty,
                    string.Empty,
                    true,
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
                cboCliente.DropDownStyle = ComboBoxStyle.DropDownList;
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

        private void btnPesquisar_Click(object sender, EventArgs e)
        {
            _paginaAtual = 1;
            PesquisarOrdensServico();
        }

        private void PesquisarOrdensServico()
        {
            try
            {
                DateTime? dataInicial = dtpDataInicial.Value.Date;
                DateTime? dataFinal = dtpDataFinal.Value.Date.AddDays(1).AddTicks(-1);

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

                List<OrdemServico> ordens = _ordemServicoService.Pesquisar(
                    dataInicial,
                    dataFinal,
                    clienteId,
                    status,
                    _paginaAtual,
                    TamanhoPagina
                );

                if (ordens.Count == 0 && _paginaAtual > 1)
                {
                    _paginaAtual--;

                    MessageBox.Show(
                        "Não há mais ordens de serviço para exibir.",
                        "Paginação",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    return;
                }

                dgvOrdensServico.DataSource = ordens;
                lblPagina.Text = "Página " + _paginaAtual;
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
                    "Ocorreu um erro inesperado ao pesquisar ordens de serviço.",
                    "Erro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnNova_Click(object sender, EventArgs e)
        {
            using (var form = new FrmOrdemServicoEditar())
            {
                form.ShowDialog(this);
            }

            PesquisarOrdensServico();
        }

        private void btnAbrirEditar_Click(object sender, EventArgs e)
        {
            AbrirOrdemSelecionada();
        }

        private void dgvOrdensServico_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            AbrirOrdemSelecionada();
        }

        private void AbrirOrdemSelecionada()
        {
            try
            {
                if (dgvOrdensServico.CurrentRow == null)
                {
                    MessageBox.Show(
                        "Selecione uma ordem de serviço.",
                        "Atenção",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    return;
                }

                var ordem = dgvOrdensServico.CurrentRow.DataBoundItem as OrdemServico;

                if (ordem == null)
                    return;

                using (var form = new FrmOrdemServicoEditar(ordem.Id))
                {
                    form.ShowDialog(this);
                }

                PesquisarOrdensServico();
            }
            catch (Exception ex)
            {
                AppLogger.Error(ex);

                MessageBox.Show(
                    "Erro ao abrir ordem de serviço.",
                    "Erro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnAnterior_Click(object sender, EventArgs e)
        {
            if (_paginaAtual <= 1)
                return;

            _paginaAtual--;
            PesquisarOrdensServico();
        }

        private void btnProxima_Click(object sender, EventArgs e)
        {
            _paginaAtual++;
            PesquisarOrdensServico();
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            dtpDataInicial.Value = DateTime.Today.AddDays(-30);
            dtpDataFinal.Value = DateTime.Today;

            if (cboCliente.Items.Count > 0)
                cboCliente.SelectedIndex = 0;

            cboStatus.SelectedIndex = 0;

            _paginaAtual = 1;
            PesquisarOrdensServico();
        }

        private void btnFechar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void AplicarEstilo()
        {
            Text = "Ordens de Serviço";

            AppStyle.AplicarFormulario(this);

            AppStyle.AplicarGroupBox(grpFiltros);

            AppStyle.AplicarLabel(lblDataInicial);
            AppStyle.AplicarLabel(lblDataFinal);
            AppStyle.AplicarLabel(lblCliente);
            AppStyle.AplicarLabel(lblStatus);
            AppStyle.AplicarLabel(lblPagina);

            AppStyle.AplicarComboBox(cboCliente);
            AppStyle.AplicarComboBox(cboStatus);

            AppStyle.AplicarGrid(dgvOrdensServico);

            AppStyle.AplicarBotaoPrimario(btnNova);
            AppStyle.AplicarBotaoSecundario(btnAbrirEditar);
            AppStyle.AplicarBotaoSecundario(btnAnterior);
            AppStyle.AplicarBotaoSecundario(btnProxima);
            AppStyle.AplicarBotaoSecundario(btnPesquisar);
            AppStyle.AplicarBotaoSecundario(btnLimpar);
            AppStyle.AplicarBotaoSecundario(btnFechar);
        }

    }
}