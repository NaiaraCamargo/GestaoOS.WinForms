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
    public partial class FrmServicos : Form
    {
        private readonly ServicoService _servicoService;

        private int _paginaAtual = 1;
        private const int TamanhoPagina = 20;

        public FrmServicos()
        {
            InitializeComponent();
            _servicoService = new ServicoService();
            AplicarEstilo();
        }

        private void FrmServicos_Load(object sender, EventArgs e)
        {
            ConfigurarTela();
            ConfigurarGrid();
            PesquisarServicos();
        }

        private void ConfigurarTela()
        {
            cboFiltroAtivo.Items.Clear();
            cboFiltroAtivo.Items.Add("Todos");
            cboFiltroAtivo.Items.Add("Ativo");
            cboFiltroAtivo.Items.Add("Inativo");
            cboFiltroAtivo.SelectedIndex = 0;
            cboFiltroAtivo.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        private void ConfigurarGrid()
        {
            dgvServicos.AutoGenerateColumns = false;
            dgvServicos.Columns.Clear();

            dgvServicos.ReadOnly = true;
            dgvServicos.AllowUserToAddRows = false;
            dgvServicos.AllowUserToDeleteRows = false;
            dgvServicos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvServicos.MultiSelect = false;
            dgvServicos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvServicos.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Id",
                HeaderText = "Id",
                Name = "Id",
                Width = 60
            });

            dgvServicos.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Nome",
                HeaderText = "Nome",
                Name = "Nome"
            });

            dgvServicos.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ValorBase",
                HeaderText = "Valor Base",
                Name = "ValorBase",
                DefaultCellStyle = { Format = "N2" }
            });

            dgvServicos.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "PercentualImposto",
                HeaderText = "Imposto %",
                Name = "PercentualImposto",
                DefaultCellStyle = { Format = "N2" }
            });

            dgvServicos.Columns.Add(new DataGridViewCheckBoxColumn
            {
                DataPropertyName = "Ativo",
                HeaderText = "Ativo",
                Name = "Ativo",
                Width = 70
            });
        }

        private void btnPesquisar_Click(object sender, EventArgs e)
        {
            _paginaAtual = 1;
            PesquisarServicos();
        }

        private void PesquisarServicos()
        {
            try
            {
                bool? ativo = ObterFiltroAtivo();

                List<Servico> servicos = _servicoService.Pesquisar(
                    txtFiltroNome.Text,
                    ativo,
                    _paginaAtual,
                    TamanhoPagina
                );

                if (servicos.Count == 0 && _paginaAtual > 1)
                {
                    _paginaAtual--;

                    MessageBox.Show(
                        "Não há mais serviços para exibir.",
                        "Paginação",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    return;
                }


                dgvServicos.DataSource = servicos;

                dgvServicos.DataSource = servicos;
                lblPagina.Text = "Página " + _paginaAtual;
            }
            catch (RegraNegocioException ex)
            {
                MessageBox.Show(ex.Message, "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                    "Ocorreu um erro inesperado ao pesquisar serviços.",
                    "Erro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private bool? ObterFiltroAtivo()
        {
            if (cboFiltroAtivo.SelectedItem == null)
                return null;

            var valor = cboFiltroAtivo.SelectedItem.ToString();

            if (valor == "Ativo")
                return true;

            if (valor == "Inativo")
                return false;

            return null;
        }

        private Servico ObterServicoSelecionado()
        {
            if (dgvServicos.CurrentRow == null)
                return null;

            return dgvServicos.CurrentRow.DataBoundItem as Servico;
        }

        private void btnNovo_Click(object sender, EventArgs e)
        {
            using (var form = new FrmServicoEditar())
            {
                form.ShowDialog(this);
            }

            PesquisarServicos();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            AbrirServicoSelecionado();
        }

        private void dgvServicos_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            AbrirServicoSelecionado();
        }

        private void AbrirServicoSelecionado()
        {
            var servico = ObterServicoSelecionado();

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

            using (var form = new FrmServicoEditar(servico.Id))
            {
                form.ShowDialog(this);
            }

            PesquisarServicos();
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            try
            {
                var servico = ObterServicoSelecionado();

                if (servico == null)
                {
                    MessageBox.Show(
                        "Selecione um serviço para excluir.",
                        "Atenção",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    return;
                }

                var confirmacao = MessageBox.Show(
                    "Deseja realmente excluir este serviço?",
                    "Confirmação",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (confirmacao != DialogResult.Yes)
                    return;

                _servicoService.Excluir(servico.Id);

                MessageBox.Show(
                    "Serviço excluído com sucesso.",
                    "Sucesso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                PesquisarServicos();
            }
            catch (RegraNegocioException ex)
            {
                MessageBox.Show(ex.Message, "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                    "Ocorreu um erro inesperado ao excluir o serviço.",
                    "Erro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            txtFiltroNome.Clear();
            cboFiltroAtivo.SelectedIndex = 0;

            _paginaAtual = 1;
            PesquisarServicos();
        }

        private void btnAnterior_Click(object sender, EventArgs e)
        {
            if (_paginaAtual <= 1)
                return;

            _paginaAtual--;
            PesquisarServicos();
        }

        private void btnProxima_Click(object sender, EventArgs e)
        {
            _paginaAtual++;
            PesquisarServicos();
        }

        private void btnFechar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void AplicarEstilo()
        {
            Text = "Serviços";

            AppStyle.AplicarFormulario(this);

            AppStyle.AplicarGroupBox(grpFiltros);

            AppStyle.AplicarLabel(lblFiltroNome);
            AppStyle.AplicarLabel(lblFiltroAtivo);
            AppStyle.AplicarLabel(lblPagina);

            AppStyle.AplicarTextBox(txtFiltroNome);
            AppStyle.AplicarComboBox(cboFiltroAtivo);

            AppStyle.AplicarGrid(dgvServicos);

            AppStyle.AplicarBotaoPrimario(btnNovo);
            AppStyle.AplicarBotaoSecundario(btnEditar);
            AppStyle.AplicarBotaoPerigo(btnExcluir);
            AppStyle.AplicarBotaoSecundario(btnPesquisar);
            AppStyle.AplicarBotaoSecundario(btnLimpar);
            AppStyle.AplicarBotaoSecundario(btnFechar);
            AppStyle.AplicarBotaoSecundario(btnAnterior);
            AppStyle.AplicarBotaoSecundario(btnProxima);
        }
    }
}