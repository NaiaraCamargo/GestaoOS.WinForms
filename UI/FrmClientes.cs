using GestaoOS.WinForms.Entities;
using GestaoOS.WinForms.Exceptions;
using GestaoOS.WinForms.Infra;
using GestaoOS.WinForms.Services;
using GestaoOS.WinForms.Utils;
using GestaoOS.WinForms.UI.Styles;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace GestaoOS.WinForms.UI
{
    public partial class FrmClientes : Form
    {
        private readonly ClienteService _clienteService;

        private int _paginaAtual = 1;
        private const int TamanhoPagina = 20;

        public FrmClientes()
        {
            InitializeComponent();
            _clienteService = new ClienteService();

            AplicarEstilo();
        }

        private void FrmClientes_Load(object sender, EventArgs e)
        {
            ConfigurarTela();
            ConfigurarGrid();
            PesquisarClientes();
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
            dgvClientes.AutoGenerateColumns = false;
            dgvClientes.Columns.Clear();

            dgvClientes.ReadOnly = true;
            dgvClientes.AllowUserToAddRows = false;
            dgvClientes.AllowUserToDeleteRows = false;
            dgvClientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvClientes.MultiSelect = false;
            dgvClientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvClientes.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Id",
                HeaderText = "Id",
                Name = "Id",
                Width = 60
            });

            dgvClientes.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Nome",
                HeaderText = "Nome",
                Name = "Nome"
            });

            dgvClientes.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Documento",
                HeaderText = "Documento",
                Name = "Documento"
            });

            dgvClientes.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Tipo",
                HeaderText = "Tipo",
                Name = "Tipo",
                Width = 90
            });

            dgvClientes.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Email",
                HeaderText = "E-mail",
                Name = "Email"
            });

            dgvClientes.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Telefone",
                HeaderText = "Telefone",
                Name = "Telefone"
            });

            dgvClientes.Columns.Add(new DataGridViewCheckBoxColumn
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
            PesquisarClientes();
        }

        private void PesquisarClientes()
        {
            try
            {
                bool? ativo = ObterFiltroAtivo();

                List<Cliente> clientes = _clienteService.Pesquisar(
                    txtFiltroNome.Text,
                    ValidationUtils.SomenteNumeros(txtFiltroDocumento.Text),
                    ativo,
                    _paginaAtual,
                    TamanhoPagina
                );

                if (clientes.Count == 0 && _paginaAtual > 1)
                {
                    _paginaAtual--;

                    MessageBox.Show(
                        "Não há mais clientes para exibir.",
                        "Paginação",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    return;
                }

                dgvClientes.DataSource = clientes;

                dgvClientes.DataSource = clientes;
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
                    "Ocorreu um erro inesperado ao pesquisar clientes.",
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

        private Cliente ObterClienteSelecionado()
        {
            if (dgvClientes.CurrentRow == null)
                return null;

            return dgvClientes.CurrentRow.DataBoundItem as Cliente;
        }

        private void btnNovo_Click(object sender, EventArgs e)
        {
            using (var form = new FrmClienteEditar())
            {
                form.ShowDialog(this);
            }

            PesquisarClientes();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            AbrirClienteSelecionado();
        }

        private void dgvClientes_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            AbrirClienteSelecionado();
        }

        private void AbrirClienteSelecionado()
        {
            var cliente = ObterClienteSelecionado();

            if (cliente == null)
            {
                MessageBox.Show(
                    "Selecione um cliente.",
                    "Atenção",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            using (var form = new FrmClienteEditar(cliente.Id))
            {
                form.ShowDialog(this);
            }

            PesquisarClientes();
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            try
            {
                var cliente = ObterClienteSelecionado();

                if (cliente == null)
                {
                    MessageBox.Show(
                        "Selecione um cliente para excluir.",
                        "Atenção",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    return;
                }

                var confirmacao = MessageBox.Show(
                    "Deseja realmente excluir este cliente?",
                    "Confirmação",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (confirmacao != DialogResult.Yes)
                    return;

                _clienteService.Excluir(cliente.Id);

                MessageBox.Show(
                    "Cliente excluído com sucesso.",
                    "Sucesso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                PesquisarClientes();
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
                    "Ocorreu um erro inesperado ao excluir o cliente.",
                    "Erro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            txtFiltroNome.Clear();
            txtFiltroDocumento.Clear();
            cboFiltroAtivo.SelectedIndex = 0;

            _paginaAtual = 1;
            PesquisarClientes();
        }

        private void btnAnterior_Click(object sender, EventArgs e)
        {
            if (_paginaAtual <= 1)
                return;

            _paginaAtual--;
            PesquisarClientes();
        }

        private void btnProxima_Click(object sender, EventArgs e)
        {
            _paginaAtual++;
            PesquisarClientes();
        }
        private void btnFechar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void AplicarEstilo()
        {
            Text = "Clientes";

            AppStyle.AplicarFormulario(this);

            AppStyle.AplicarGroupBox(grpFiltros);

            AppStyle.AplicarLabel(lblFiltroNome);
            AppStyle.AplicarLabel(lblFiltroDocumento);
            AppStyle.AplicarLabel(lblFiltroAtivo);
            AppStyle.AplicarLabel(lblPagina);

            AppStyle.AplicarTextBox(txtFiltroNome);
            AppStyle.AplicarTextBox(txtFiltroDocumento);
            AppStyle.AplicarComboBox(cboFiltroAtivo);

            AppStyle.AplicarGrid(dgvClientes);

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