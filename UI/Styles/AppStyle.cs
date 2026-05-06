using System.Drawing;
using System.Windows.Forms;

namespace GestaoOS.WinForms.UI.Styles
{
    public static class AppStyle
    {
        public static readonly Color CorFundo = Color.FromArgb(244, 246, 248);
        public static readonly Color CorCard = Color.White;
        public static readonly Color CorPrimaria = Color.FromArgb(31, 78, 121);
        public static readonly Color CorPrimariaEscura = Color.FromArgb(22, 58, 90);
        public static readonly Color CorTexto = Color.FromArgb(31, 41, 51);
        public static readonly Color CorTextoSecundario = Color.FromArgb(95, 107, 122);
        public static readonly Color CorPerigo = Color.FromArgb(180, 35, 24);
        public static readonly Color CorBorda = Color.FromArgb(217, 222, 227);
        public static readonly Color CorSelecaoGrid = Color.FromArgb(220, 235, 247);
        public static readonly Color CorLinhaAlternada = Color.FromArgb(248, 250, 252);

        public static readonly Font FonteTitulo = new Font("Segoe UI", 16F, FontStyle.Bold);
        public static readonly Font FonteSubtitulo = new Font("Segoe UI", 10F, FontStyle.Regular);
        public static readonly Font FontePadrao = new Font("Segoe UI", 9F, FontStyle.Regular);
        public static readonly Font FonteLabel = new Font("Segoe UI", 9F, FontStyle.Regular);
        public static readonly Font FonteGroupBox = new Font("Segoe UI", 9F, FontStyle.Bold);
        public static readonly Font FonteBotao = new Font("Segoe UI", 9F, FontStyle.Bold);

        public static void AplicarFormulario(Form form)
        {
            form.BackColor = CorFundo;
            form.Font = FontePadrao;
            form.StartPosition = FormStartPosition.CenterScreen;
        }

        public static void AplicarTitulo(Label label)
        {
            label.Font = FonteTitulo;
            label.ForeColor = CorTexto;
            label.BackColor = Color.Transparent;
            label.TextAlign = ContentAlignment.MiddleCenter;
        }

        public static void AplicarSubtitulo(Label label)
        {
            label.Font = FonteSubtitulo;
            label.ForeColor = CorTextoSecundario;
            label.BackColor = Color.Transparent;
            label.TextAlign = ContentAlignment.MiddleCenter;
        }

        public static void AplicarGroupBox(GroupBox groupBox)
        {
            groupBox.BackColor = CorCard;
            groupBox.ForeColor = CorTexto;
            groupBox.Font = FonteGroupBox;
        }

        public static void AplicarBotaoPrimario(Button botao)
        {
            botao.BackColor = CorPrimaria;
            botao.ForeColor = Color.White;
            botao.FlatStyle = FlatStyle.Flat;
            botao.FlatAppearance.BorderSize = 0;
            botao.Font = FonteBotao;
            botao.Height = 38;
            botao.Cursor = Cursors.Hand;
            botao.UseVisualStyleBackColor = false;
        }

        public static void AplicarBotaoSecundario(Button botao)
        {
            botao.BackColor = Color.White;
            botao.ForeColor = CorPrimaria;
            botao.FlatStyle = FlatStyle.Flat;
            botao.FlatAppearance.BorderColor = CorPrimaria;
            botao.FlatAppearance.BorderSize = 1;
            botao.Font = FonteBotao;
            botao.Height = 38;
            botao.Cursor = Cursors.Hand;
            botao.UseVisualStyleBackColor = false;
        }

        public static void AplicarBotaoPerigo(Button botao)
        {
            botao.BackColor = CorPerigo;
            botao.ForeColor = Color.White;
            botao.FlatStyle = FlatStyle.Flat;
            botao.FlatAppearance.BorderSize = 0;
            botao.Font = FonteBotao;
            botao.Height = 38;
            botao.Cursor = Cursors.Hand;
            botao.UseVisualStyleBackColor = false;
        }

        public static void AplicarBotaoSucesso(Button botao)
        {
            botao.BackColor = Color.FromArgb(25, 135, 84);
            botao.ForeColor = Color.White;
            botao.FlatStyle = FlatStyle.Flat;
            botao.FlatAppearance.BorderSize = 0;
            botao.Font = FonteBotao;
            botao.Height = 38;
            botao.Cursor = Cursors.Hand;
            botao.UseVisualStyleBackColor = false;
        }

        public static void AplicarGrid(DataGridView grid)
        {
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.FixedSingle;
            grid.EnableHeadersVisualStyles = false;

            grid.ColumnHeadersDefaultCellStyle.BackColor = CorPrimaria;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            grid.ColumnHeadersHeight = 34;

            grid.DefaultCellStyle.Font = FontePadrao;
            grid.DefaultCellStyle.ForeColor = CorTexto;
            grid.DefaultCellStyle.BackColor = Color.White;
            grid.DefaultCellStyle.SelectionBackColor = CorSelecaoGrid;
            grid.DefaultCellStyle.SelectionForeColor = CorTexto;

            grid.AlternatingRowsDefaultCellStyle.BackColor = CorLinhaAlternada;

            grid.RowHeadersVisible = false;
            grid.ReadOnly = true;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        public static void AplicarTextBox(TextBox textBox)
        {
            textBox.Font = FontePadrao;
            textBox.ForeColor = CorTexto;
            textBox.BorderStyle = BorderStyle.FixedSingle;
        }

        public static void AplicarMaskedTextBox(MaskedTextBox maskedTextBox)
        {
            maskedTextBox.Font = FontePadrao;
            maskedTextBox.ForeColor = CorTexto;
            maskedTextBox.BorderStyle = BorderStyle.FixedSingle;
        }

        public static void AplicarComboBox(ComboBox comboBox)
        {
            comboBox.Font = FontePadrao;
            comboBox.ForeColor = CorTexto;
            comboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        public static void AplicarLabel(Label label)
        {
            label.Font = FonteLabel;
            label.ForeColor = CorTexto;
            label.BackColor = Color.Transparent;
        }

        public static void AplicarLinhaTitulo(Panel panel)
        {
            panel.BackColor = CorPrimaria;
            panel.Height = 3;
        }
    }
}