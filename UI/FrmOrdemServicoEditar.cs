using GestaoOS.WinForms.Entities;
using GestaoOS.WinForms.Exceptions;
using GestaoOS.WinForms.Infra;
using GestaoOS.WinForms.Services;
using GestaoOS.WinForms.UI.Styles;
using Npgsql;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;

namespace GestaoOS.WinForms.UI
{
    public partial class FrmOrdemServicoEditar : Form
    {
        private readonly int? _ordemServicoId;

        private readonly OrdemServicoService _ordemServicoService;
        private readonly ClienteService _clienteService;
        private readonly ServicoService _servicoService;

        private BindingList<OrdemServicoItem> _itens;

        public FrmOrdemServicoEditar()
        {
            InitializeComponent();

            _ordemServicoId = null;
            _ordemServicoService = new OrdemServicoService();
            _clienteService = new ClienteService();
            _servicoService = new ServicoService();

            _itens = new BindingList<OrdemServicoItem>();

            AplicarEstilo();
        }

        public FrmOrdemServicoEditar(int ordemServicoId)
        {
            InitializeComponent();

            _ordemServicoId = ordemServicoId;
            _ordemServicoService = new OrdemServicoService();
            _clienteService = new ClienteService();
            _servicoService = new ServicoService();

            _itens = new BindingList<OrdemServicoItem>();

            AplicarEstilo();
        }

        private void FrmOrdemServicoEditar_Load(object sender, EventArgs e)
        {
            ConfigurarTela();
            ConfigurarGrid();
            CarregarClientes();
            CarregarServicos();

            if (_ordemServicoId.HasValue)
                CarregarOrdemServico(_ordemServicoId.Value);
            else
                NovaOrdemServico();
        }

        private void ConfigurarTela()
        {
            txtId.Visible = false;
            txtVersao.ReadOnly = true;
            txtValorTotal.ReadOnly = true;
            txtValorUnitario.ReadOnly = true;
            txtPercentualImposto.ReadOnly = true;
            txtValorTotalItem.ReadOnly = true;

            dtpDataAbertura.Format = DateTimePickerFormat.Short;
            dtpDataConclusao.Format = DateTimePickerFormat.Short;
            dtpDataConclusao.ShowCheckBox = true;

            cboStatus.Items.Clear();
            cboStatus.Items.Add("Aberta");
            cboStatus.Items.Add("Em Andamento");
            cboStatus.Items.Add("Concluída");
            cboStatus.Items.Add("Cancelada");
            cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;

            cboCliente.DropDownStyle = ComboBoxStyle.DropDownList;
            cboServico.DropDownStyle = ComboBoxStyle.DropDownList;

            nudQuantidade.DecimalPlaces = 2;
            nudQuantidade.Minimum = 1;
            nudQuantidade.Maximum = 999999;
            nudQuantidade.Value = 1;
        }

        private void ConfigurarGrid()
        {
            dgvItens.AutoGenerateColumns = false;
            dgvItens.Columns.Clear();

            dgvItens.ReadOnly = true;
            dgvItens.AllowUserToAddRows = false;
            dgvItens.AllowUserToDeleteRows = false;
            dgvItens.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvItens.MultiSelect = false;
            dgvItens.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvItens.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ServicoNome",
                HeaderText = "Serviço",
                Name = "ServicoNome"
            });

            dgvItens.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Quantidade",
                HeaderText = "Quantidade",
                Name = "Quantidade",
                DefaultCellStyle = { Format = "N2" }
            });

            dgvItens.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ValorUnitario",
                HeaderText = "Valor Unitário",
                Name = "ValorUnitario",
                DefaultCellStyle = { Format = "N2" }
            });

            dgvItens.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "PercentualImpostoAplicado",
                HeaderText = "Imposto %",
                Name = "PercentualImpostoAplicado",
                DefaultCellStyle = { Format = "N2" }
            });

            dgvItens.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ValorTotalItem",
                HeaderText = "Total Item",
                Name = "ValorTotalItem",
                DefaultCellStyle = { Format = "N2" }
            });

            dgvItens.DataSource = _itens;
        }

        private void CarregarClientes()
        {
            var clientes = _clienteService.Pesquisar(
                string.Empty,
                string.Empty,
                true,
                1,
                1000
            );

            cboCliente.DataSource = clientes;
            cboCliente.DisplayMember = "Nome";
            cboCliente.ValueMember = "Id";
        }

        private void CarregarServicos()
        {
            var servicos = _servicoService.ListarAtivos();

            cboServico.DataSource = servicos;
            cboServico.DisplayMember = "Nome";
            cboServico.ValueMember = "Id";
        }

        private void NovaOrdemServico()
        {
            txtId.Clear();
            txtVersao.Text = "1";

            dtpDataAbertura.Value = DateTime.Today;
            dtpDataConclusao.Value = DateTime.Today;
            dtpDataConclusao.Checked = false;

            cboStatus.SelectedItem = "Aberta";

            txtObservacao.Clear();
            txtValorTotal.Text = 0.ToString("N2");

            _itens.Clear();

            AtualizarCamposServicoSelecionado();
            AtualizarBloqueioEdicaoItens();
        }

        private void CarregarOrdemServico(int id)
        {
            try
            {
                var ordem = _ordemServicoService.ObterPorId(id);

                if (ordem == null)
                {
                    MessageBox.Show(
                        "Ordem de serviço não encontrada.",
                        "Atenção",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    Close();
                    return;
                }

                txtId.Text = ordem.Id.ToString();
                txtVersao.Text = ordem.Versao.ToString();

                cboCliente.SelectedValue = ordem.ClienteId;
                dtpDataAbertura.Value = ordem.DataAbertura;

                if (ordem.DataConclusao.HasValue)
                {
                    dtpDataConclusao.Checked = true;
                    dtpDataConclusao.Value = ordem.DataConclusao.Value;
                }
                else
                {
                    dtpDataConclusao.Checked = false;
                    dtpDataConclusao.Value = DateTime.Today;
                }

                cboStatus.SelectedItem = ordem.Status;
                txtObservacao.Text = ordem.Observacao;
                txtValorTotal.Text = ordem.ValorTotal.ToString("N2");

                _itens = new BindingList<OrdemServicoItem>(ordem.Itens ?? new List<OrdemServicoItem>());
                dgvItens.DataSource = _itens;

                AtualizarCamposServicoSelecionado();
                AtualizarValorTotal();
                AtualizarBloqueioEdicaoItens();
            }
            catch (Exception ex)
            {
                AppLogger.Error(ex);

                MessageBox.Show(
                    "Erro ao carregar ordem de serviço.",
                    "Erro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void cboServico_SelectedIndexChanged(object sender, EventArgs e)
        {
            AtualizarCamposServicoSelecionado();
        }

        private void nudQuantidade_ValueChanged(object sender, EventArgs e)
        {
            AtualizarPreviewItem();
        }

        private void AtualizarCamposServicoSelecionado()
        {
            var servico = cboServico.SelectedItem as Servico;

            if (servico == null)
            {
                txtValorUnitario.Text = 0.ToString("N2");
                txtPercentualImposto.Text = 0.ToString("N2");
                txtValorTotalItem.Text = 0.ToString("N2");
                return;
            }

            txtValorUnitario.Text = servico.ValorBase.ToString("N2");
            txtPercentualImposto.Text = servico.PercentualImposto.ToString("N2");

            AtualizarPreviewItem();
        }

        private void AtualizarPreviewItem()
        {
            var servico = cboServico.SelectedItem as Servico;

            if (servico == null)
            {
                txtValorTotalItem.Text = 0.ToString("N2");
                return;
            }

            var quantidade = nudQuantidade.Value;
            var subtotal = quantidade * servico.ValorBase;
            var imposto = subtotal * (servico.PercentualImposto / 100);
            var total = subtotal + imposto;

            txtValorTotalItem.Text = total.ToString("N2");
        }

        private void btnAdicionarItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (ItensBloqueados())
                {
                    MessageBox.Show(
                        "Não é permitido alterar itens de uma ordem concluída ou cancelada.",
                        "Atenção",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    return;
                }

                var servico = cboServico.SelectedItem as Servico;

                if (servico == null)
                {
                    MessageBox.Show(
                        "Selecione um serviço.",
                        "Atenção",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    return;
                }

                var quantidade = nudQuantidade.Value;
                var subtotal = quantidade * servico.ValorBase;
                var imposto = subtotal * (servico.PercentualImposto / 100);
                var total = subtotal + imposto;

                var item = new OrdemServicoItem
                {
                    ServicoId = servico.Id,
                    ServicoNome = servico.Nome,
                    Quantidade = quantidade,
                    ValorUnitario = servico.ValorBase,
                    PercentualImpostoAplicado = servico.PercentualImposto,
                    ValorTotalItem = total
                };

                _itens.Add(item);
                AtualizarValorTotal();
            }
            catch (Exception ex)
            {
                AppLogger.Error(ex);

                MessageBox.Show(
                    "Erro ao adicionar item.",
                    "Erro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnRemoverItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (ItensBloqueados())
                {
                    MessageBox.Show(
                        "Não é permitido alterar itens de uma ordem concluída ou cancelada.",
                        "Atenção",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    return;
                }

                if (dgvItens.CurrentRow == null)
                {
                    MessageBox.Show(
                        "Selecione um item para remover.",
                        "Atenção",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    return;
                }

                var item = dgvItens.CurrentRow.DataBoundItem as OrdemServicoItem;

                if (item == null)
                    return;

                _itens.Remove(item);
                AtualizarValorTotal();
            }
            catch (Exception ex)
            {
                AppLogger.Error(ex);

                MessageBox.Show(
                    "Erro ao remover item.",
                    "Erro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void cboStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            AtualizarBloqueioEdicaoItens();
        }

        private void AtualizarBloqueioEdicaoItens()
        {
            var bloqueado = ItensBloqueados();

            cboServico.Enabled = !bloqueado;
            nudQuantidade.Enabled = !bloqueado;
            btnAdicionarItem.Enabled = !bloqueado;
            btnRemoverItem.Enabled = !bloqueado;
        }

        private bool ItensBloqueados()
        {
            var status = cboStatus.SelectedItem == null ? string.Empty : cboStatus.SelectedItem.ToString();

            return status == "Concluída" || status == "Cancelada";
        }

        private void AtualizarValorTotal()
        {
            var total = _itens.Sum(x => x.ValorTotalItem);
            txtValorTotal.Text = total.ToString("N2");
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            try
            {
                var ordem = MontarOrdemDaTela();

                _ordemServicoService.Salvar(ordem, Environment.UserName);

                MessageBox.Show(
                    "Ordem de serviço salva com sucesso.",
                    "Sucesso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                Close();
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
            catch (ConcorrenciaException ex)
            {
                AppLogger.Error(ex);

                MessageBox.Show(
                    ex.Message,
                    "Concorrência",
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
                    "Ocorreu um erro inesperado ao salvar a ordem de serviço.",
                    "Erro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private OrdemServico MontarOrdemDaTela()
        {
            AtualizarValorTotal();

            var ordem = new OrdemServico
            {
                Id = string.IsNullOrWhiteSpace(txtId.Text) ? 0 : Convert.ToInt32(txtId.Text),
                ClienteId = cboCliente.SelectedValue == null ? 0 : Convert.ToInt32(cboCliente.SelectedValue),
                DataAbertura = dtpDataAbertura.Value.Date,
                DataConclusao = dtpDataConclusao.Checked ? (DateTime?)dtpDataConclusao.Value.Date : null,
                Status = cboStatus.SelectedItem == null ? null : cboStatus.SelectedItem.ToString(),
                Observacao = txtObservacao.Text.Trim(),
                ValorTotal = _itens.Sum(x => x.ValorTotalItem),
                Versao = string.IsNullOrWhiteSpace(txtVersao.Text) ? 1 : Convert.ToInt32(txtVersao.Text),
                Itens = _itens.ToList()
            };

            return ordem;
        }

        private void btnFechar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void AplicarEstilo()
        {
            Text = "Ordem de Serviço";

            AppStyle.AplicarFormulario(this);

            AppStyle.AplicarGroupBox(grpDadosOS);
            AppStyle.AplicarGroupBox(grpItens);

            AppStyle.AplicarLabel(lblCliente);
            AppStyle.AplicarLabel(lblStatus);
            AppStyle.AplicarLabel(lblDataAbertura);
            AppStyle.AplicarLabel(lblDataConclusao);
            AppStyle.AplicarLabel(lblVersao);
            AppStyle.AplicarLabel(lblValorTotal);
            AppStyle.AplicarLabel(lblObservacao);

            AppStyle.AplicarLabel(lblServico);
            AppStyle.AplicarLabel(lblQuantidade);
            AppStyle.AplicarLabel(lblValorUnitario);
            AppStyle.AplicarLabel(lblPercentualImposto);
            AppStyle.AplicarLabel(lblValorTotalItem);

            AppStyle.AplicarComboBox(cboCliente);
            AppStyle.AplicarComboBox(cboStatus);
            AppStyle.AplicarComboBox(cboServico);

            AppStyle.AplicarTextBox(txtVersao);
            AppStyle.AplicarTextBox(txtValorTotal);
            AppStyle.AplicarTextBox(txtObservacao);
            AppStyle.AplicarTextBox(txtValorUnitario);
            AppStyle.AplicarTextBox(txtPercentualImposto);
            AppStyle.AplicarTextBox(txtValorTotalItem);

            AppStyle.AplicarGrid(dgvItens);

            AppStyle.AplicarBotaoPrimario(btnAdicionarItem);
            AppStyle.AplicarBotaoPerigo(btnRemoverItem);
            AppStyle.AplicarBotaoPrimario(btnSalvar);
            AppStyle.AplicarBotaoSecundario(btnFechar);
        }
    }
}