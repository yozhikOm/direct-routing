#nullable disable

using System.Drawing;
using System.Windows.Forms;

namespace DirectRouting
{
    partial class MainWindow
    {
        private TableLayoutPanel layout;
        private Label inputLabel;
        private TableLayoutPanel entry;
        private TextBox input;
        private Button previewButton;
        private Button applyButton;
        private TableLayoutPanel previewPanel;
        private Label previewLabel;
        private ListView preview;
        private ColumnHeader previewPrefixColumn;
        private ColumnHeader previewGatewayColumn;
        private ColumnHeader previewInterfaceColumn;
        private TableLayoutPanel rulesPanel;
        private Label rulesLabel;
        private ListView rules;
        private ColumnHeader ruleTargetColumn;
        private ColumnHeader rulePrefixesColumn;
        private FlowLayoutPanel actions;
        private Button refreshButton;
        private Button deleteButton;
        private Button cleanupButton;
        private Label status;

        private void InitializeComponent()
        {
            this.layout = new TableLayoutPanel();
            this.inputLabel = new Label();
            this.entry = new TableLayoutPanel();
            this.input = new TextBox();
            this.previewButton = new Button();
            this.applyButton = new Button();
            this.previewPanel = new TableLayoutPanel();
            this.previewLabel = new Label();
            this.preview = new ListView();
            this.previewPrefixColumn = new ColumnHeader();
            this.previewGatewayColumn = new ColumnHeader();
            this.previewInterfaceColumn = new ColumnHeader();
            this.rulesPanel = new TableLayoutPanel();
            this.rulesLabel = new Label();
            this.rules = new ListView();
            this.ruleTargetColumn = new ColumnHeader();
            this.rulePrefixesColumn = new ColumnHeader();
            this.actions = new FlowLayoutPanel();
            this.refreshButton = new Button();
            this.deleteButton = new Button();
            this.cleanupButton = new Button();
            this.status = new Label();
            this.layout.SuspendLayout();
            this.entry.SuspendLayout();
            this.previewPanel.SuspendLayout();
            this.rulesPanel.SuspendLayout();
            this.actions.SuspendLayout();
            this.SuspendLayout();

            // layout
            this.layout.ColumnCount = 1;
            this.layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.layout.Controls.Add(this.entry, 0, 0);
            this.layout.Controls.Add(this.previewPanel, 0, 1);
            this.layout.Controls.Add(this.rulesPanel, 0, 2);
            this.layout.Controls.Add(this.status, 0, 3);
            this.layout.Dock = DockStyle.Fill;
            this.layout.Name = "layout";
            this.layout.Padding = new Padding(24, 20, 24, 8);
            this.layout.RowCount = 4;
            this.layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.layout.RowStyles.Add(new RowStyle(SizeType.Percent, 39F));
            this.layout.RowStyles.Add(new RowStyle(SizeType.Percent, 61F));
            this.layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));

            // entry
            this.entry.AutoSize = true;
            this.entry.BackColor = Color.White;
            this.entry.ColumnCount = 3;
            this.entry.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.entry.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            this.entry.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            this.entry.Controls.Add(this.inputLabel, 0, 0);
            this.entry.Controls.Add(this.input, 0, 1);
            this.entry.Controls.Add(this.previewButton, 1, 1);
            this.entry.Controls.Add(this.applyButton, 2, 1);
            this.entry.Dock = DockStyle.Fill;
            this.entry.Margin = new Padding(0, 0, 0, 14);
            this.entry.Name = "entry";
            this.entry.Padding = new Padding(18, 12, 18, 12);
            this.entry.RowCount = 2;
            this.entry.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.entry.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.entry.SetColumnSpan(this.inputLabel, 3);

            // inputLabel
            this.inputLabel.AutoSize = true;
            this.inputLabel.Font = new Font("Segoe UI Semibold", 14F);
            this.inputLabel.Margin = new Padding(0, 0, 0, 8);
            this.inputLabel.Name = "inputLabel";
            this.inputLabel.Text = "Ссылка, IP или подсеть";

            // input
            this.input.AccessibleName = "Ссылка, IP или подсеть";
            this.input.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            this.input.BackColor = Color.FromArgb(248, 250, 253);
            this.input.BorderStyle = BorderStyle.FixedSingle;
            this.input.Font = new Font("Segoe UI", 11F);
            this.input.Margin = new Padding(0, 3, 12, 3);
            this.input.Name = "input";
            this.input.TabIndex = 1;

            // previewButton
            this.previewButton.AutoSize = true;
            this.previewButton.BackColor = Color.FromArgb(235, 242, 255);
            this.previewButton.FlatAppearance.BorderSize = 0;
            this.previewButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(211, 226, 252);
            this.previewButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(223, 235, 255);
            this.previewButton.FlatStyle = FlatStyle.Flat;
            this.previewButton.Font = new Font("Segoe UI Semibold", 10F);
            this.previewButton.ForeColor = Color.FromArgb(31, 74, 154);
            this.previewButton.Margin = new Padding(0, 0, 8, 0);
            this.previewButton.MinimumSize = new Size(0, 38);
            this.previewButton.Name = "previewButton";
            this.previewButton.Padding = new Padding(12, 0, 12, 0);
            this.previewButton.TabIndex = 2;
            this.previewButton.Text = "Предпросмотр";
            this.previewButton.UseVisualStyleBackColor = false;

            // applyButton
            this.applyButton.AutoSize = true;
            this.applyButton.BackColor = Color.FromArgb(37, 86, 193);
            this.applyButton.FlatAppearance.BorderSize = 0;
            this.applyButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(25, 59, 138);
            this.applyButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(32, 74, 168);
            this.applyButton.FlatStyle = FlatStyle.Flat;
            this.applyButton.Font = new Font("Segoe UI Semibold", 10F);
            this.applyButton.ForeColor = Color.White;
            this.applyButton.Margin = new Padding(0);
            this.applyButton.MinimumSize = new Size(0, 38);
            this.applyButton.Name = "applyButton";
            this.applyButton.Padding = new Padding(16, 0, 16, 0);
            this.applyButton.TabIndex = 3;
            this.applyButton.Text = "Применить";
            this.applyButton.UseVisualStyleBackColor = false;

            // previewPanel
            this.previewPanel.BackColor = Color.White;
            this.previewPanel.ColumnCount = 1;
            this.previewPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.previewPanel.Controls.Add(this.previewLabel, 0, 0);
            this.previewPanel.Controls.Add(this.preview, 0, 1);
            this.previewPanel.Dock = DockStyle.Fill;
            this.previewPanel.Margin = new Padding(0, 0, 0, 14);
            this.previewPanel.Name = "previewPanel";
            this.previewPanel.Padding = new Padding(18, 10, 18, 8);
            this.previewPanel.RowCount = 2;
            this.previewPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.previewPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.previewPanel.TabIndex = 1;

            // previewLabel
            this.previewLabel.AutoSize = true;
            this.previewLabel.Font = new Font("Segoe UI Semibold", 12F);
            this.previewLabel.Margin = new Padding(0, 0, 0, 8);
            this.previewLabel.Name = "previewLabel";
            this.previewLabel.Text = "Предпросмотр маршрутов";

            // preview
            this.preview.AccessibleName = "Предпросмотр маршрутов";
            this.preview.BorderStyle = BorderStyle.None;
            this.preview.Columns.AddRange(new ColumnHeader[] {
                this.previewPrefixColumn,
                this.previewGatewayColumn,
                this.previewInterfaceColumn
            });
            this.preview.Dock = DockStyle.Fill;
            this.preview.FullRowSelect = true;
            this.preview.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            this.preview.HideSelection = false;
            this.preview.Margin = new Padding(0);
            this.preview.MultiSelect = false;
            this.preview.Name = "preview";
            this.preview.ShowItemToolTips = true;
            this.preview.TabIndex = 1;
            this.preview.UseCompatibleStateImageBehavior = false;
            this.preview.View = View.Details;

            // previewPrefixColumn
            this.previewPrefixColumn.Text = "Префикс";
            this.previewPrefixColumn.Width = 220;

            // previewGatewayColumn
            this.previewGatewayColumn.Text = "Шлюз Wi-Fi";
            this.previewGatewayColumn.Width = 160;

            // previewInterfaceColumn
            this.previewInterfaceColumn.Text = "Интерфейс";
            this.previewInterfaceColumn.Width = 270;

            // rulesPanel
            this.rulesPanel.BackColor = Color.White;
            this.rulesPanel.ColumnCount = 1;
            this.rulesPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.rulesPanel.Controls.Add(this.rulesLabel, 0, 0);
            this.rulesPanel.Controls.Add(this.rules, 0, 1);
            this.rulesPanel.Controls.Add(this.actions, 0, 2);
            this.rulesPanel.Dock = DockStyle.Fill;
            this.rulesPanel.Margin = new Padding(0);
            this.rulesPanel.Name = "rulesPanel";
            this.rulesPanel.Padding = new Padding(18, 12, 18, 12);
            this.rulesPanel.RowCount = 3;
            this.rulesPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.rulesPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.rulesPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.rulesPanel.TabIndex = 2;

            // rulesLabel
            this.rulesLabel.AutoSize = true;
            this.rulesLabel.Font = new Font("Segoe UI Semibold", 12F);
            this.rulesLabel.Margin = new Padding(0, 0, 0, 8);
            this.rulesLabel.Name = "rulesLabel";
            this.rulesLabel.Text = "Сохранённые правила";

            // rules
            this.rules.AccessibleName = "Сохранённые правила";
            this.rules.BorderStyle = BorderStyle.None;
            this.rules.Columns.AddRange(new ColumnHeader[] {
                this.ruleTargetColumn,
                this.rulePrefixesColumn
            });
            this.rules.Dock = DockStyle.Fill;
            this.rules.FullRowSelect = true;
            this.rules.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            this.rules.HideSelection = false;
            this.rules.Margin = new Padding(0);
            this.rules.MultiSelect = false;
            this.rules.Name = "rules";
            this.rules.ShowItemToolTips = true;
            this.rules.TabIndex = 1;
            this.rules.UseCompatibleStateImageBehavior = false;
            this.rules.View = View.Details;

            // ruleTargetColumn
            this.ruleTargetColumn.Text = "Домен, IP или подсеть";
            this.ruleTargetColumn.Width = 270;

            // rulePrefixesColumn
            this.rulePrefixesColumn.Text = "Префиксы";
            this.rulePrefixesColumn.Width = 410;

            // actions
            this.actions.AutoSize = true;
            this.actions.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            this.actions.Controls.Add(this.refreshButton);
            this.actions.Controls.Add(this.deleteButton);
            this.actions.Controls.Add(this.cleanupButton);
            this.actions.Dock = DockStyle.Fill;
            this.actions.Margin = new Padding(0, 10, 0, 0);
            this.actions.Name = "actions";
            this.actions.TabIndex = 2;
            this.actions.WrapContents = true;

            // refreshButton
            this.refreshButton.AutoSize = true;
            this.refreshButton.BackColor = Color.White;
            this.refreshButton.FlatAppearance.BorderColor = Color.FromArgb(210, 222, 243);
            this.refreshButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(223, 235, 255);
            this.refreshButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 246, 255);
            this.refreshButton.FlatStyle = FlatStyle.Flat;
            this.refreshButton.ForeColor = Color.FromArgb(31, 74, 154);
            this.refreshButton.Margin = new Padding(0, 0, 8, 0);
            this.refreshButton.MinimumSize = new Size(0, 34);
            this.refreshButton.Name = "refreshButton";
            this.refreshButton.Padding = new Padding(10, 0, 10, 0);
            this.refreshButton.Text = "Обновить";
            this.refreshButton.UseVisualStyleBackColor = false;

            // deleteButton
            this.deleteButton.AutoSize = true;
            this.deleteButton.BackColor = Color.White;
            this.deleteButton.FlatAppearance.BorderColor = Color.FromArgb(236, 217, 221);
            this.deleteButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(250, 225, 228);
            this.deleteButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 241, 243);
            this.deleteButton.FlatStyle = FlatStyle.Flat;
            this.deleteButton.ForeColor = Color.FromArgb(151, 42, 61);
            this.deleteButton.Margin = new Padding(0, 0, 8, 0);
            this.deleteButton.MinimumSize = new Size(0, 34);
            this.deleteButton.Name = "deleteButton";
            this.deleteButton.Padding = new Padding(10, 0, 10, 0);
            this.deleteButton.TabIndex = 1;
            this.deleteButton.Text = "Удалить";
            this.deleteButton.UseVisualStyleBackColor = false;

            // cleanupButton
            this.cleanupButton.AutoSize = true;
            this.cleanupButton.BackColor = Color.White;
            this.cleanupButton.FlatAppearance.BorderColor = Color.FromArgb(210, 222, 243);
            this.cleanupButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(223, 235, 255);
            this.cleanupButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 246, 255);
            this.cleanupButton.FlatStyle = FlatStyle.Flat;
            this.cleanupButton.ForeColor = Color.FromArgb(31, 74, 154);
            this.cleanupButton.Margin = new Padding(0);
            this.cleanupButton.MinimumSize = new Size(0, 34);
            this.cleanupButton.Name = "cleanupButton";
            this.cleanupButton.Padding = new Padding(10, 0, 10, 0);
            this.cleanupButton.TabIndex = 2;
            this.cleanupButton.Text = "Повторить очистку";
            this.cleanupButton.UseVisualStyleBackColor = false;

            // status
            this.status.AutoEllipsis = true;
            this.status.Dock = DockStyle.Fill;
            this.status.ForeColor = Color.FromArgb(68, 85, 111);
            this.status.Margin = new Padding(2, 10, 2, 0);
            this.status.Name = "status";
            this.status.TabIndex = 3;

            // MainWindow
            this.AcceptButton = this.previewButton;
            this.AutoScaleDimensions = new SizeF(7F, 17F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(239, 244, 250);
            this.ClientSize = new Size(850, 620);
            this.Controls.Add(this.layout);
            this.Font = new Font("Segoe UI", 10F);
            this.ForeColor = Color.FromArgb(26, 40, 63);
            this.MinimumSize = new Size(640, 535);
            this.Name = "MainWindow";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Прямые маршруты Wi-Fi";
            this.actions.ResumeLayout(false);
            this.actions.PerformLayout();
            this.rulesPanel.ResumeLayout(false);
            this.rulesPanel.PerformLayout();
            this.previewPanel.ResumeLayout(false);
            this.previewPanel.PerformLayout();
            this.entry.ResumeLayout(false);
            this.entry.PerformLayout();
            this.layout.ResumeLayout(false);
            this.layout.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
