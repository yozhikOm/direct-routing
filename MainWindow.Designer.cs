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
        private Label previewLabel;
        private ListView preview;
        private ColumnHeader previewPrefixColumn;
        private ColumnHeader previewGatewayColumn;
        private ColumnHeader previewInterfaceColumn;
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
            this.layout = new System.Windows.Forms.TableLayoutPanel();
            this.inputLabel = new System.Windows.Forms.Label();
            this.entry = new System.Windows.Forms.TableLayoutPanel();
            this.input = new System.Windows.Forms.TextBox();
            this.previewButton = new System.Windows.Forms.Button();
            this.applyButton = new System.Windows.Forms.Button();
            this.previewLabel = new System.Windows.Forms.Label();
            this.preview = new System.Windows.Forms.ListView();
            this.previewPrefixColumn = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.previewGatewayColumn = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.previewInterfaceColumn = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.rulesLabel = new System.Windows.Forms.Label();
            this.rules = new System.Windows.Forms.ListView();
            this.ruleTargetColumn = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.rulePrefixesColumn = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.actions = new System.Windows.Forms.FlowLayoutPanel();
            this.refreshButton = new System.Windows.Forms.Button();
            this.deleteButton = new System.Windows.Forms.Button();
            this.cleanupButton = new System.Windows.Forms.Button();
            this.status = new System.Windows.Forms.Label();
            this.layout.SuspendLayout();
            this.entry.SuspendLayout();
            this.actions.SuspendLayout();
            this.SuspendLayout();
            // 
            // layout
            // 
            this.layout.ColumnCount = 1;
            this.layout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layout.Controls.Add(this.inputLabel, 0, 0);
            this.layout.Controls.Add(this.entry, 0, 1);
            this.layout.Controls.Add(this.previewLabel, 0, 2);
            this.layout.Controls.Add(this.preview, 0, 3);
            this.layout.Controls.Add(this.rulesLabel, 0, 4);
            this.layout.Controls.Add(this.rules, 0, 5);
            this.layout.Controls.Add(this.actions, 0, 6);
            this.layout.Controls.Add(this.status, 0, 7);
            this.layout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layout.Location = new System.Drawing.Point(0, 0);
            this.layout.Name = "layout";
            this.layout.Padding = new System.Windows.Forms.Padding(20, 14, 20, 12);
            this.layout.RowCount = 8;
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 42F));
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 58F));
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 72F));
            this.layout.Size = new System.Drawing.Size(750, 540);
            this.layout.TabIndex = 0;
            // 
            // inputLabel
            // 
            this.inputLabel.AutoSize = true;
            this.inputLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.inputLabel.Location = new System.Drawing.Point(20, 24);
            this.inputLabel.Margin = new System.Windows.Forms.Padding(0, 10, 0, 5);
            this.inputLabel.Name = "inputLabel";
            this.inputLabel.Size = new System.Drawing.Size(205, 23);
            this.inputLabel.TabIndex = 0;
            this.inputLabel.Text = "Ссылка, IP или подсеть";
            // 
            // entry
            // 
            this.entry.AutoSize = true;
            this.entry.ColumnCount = 3;
            this.entry.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.entry.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.entry.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.entry.Controls.Add(this.input, 0, 0);
            this.entry.Controls.Add(this.previewButton, 1, 0);
            this.entry.Controls.Add(this.applyButton, 2, 0);
            this.entry.Dock = System.Windows.Forms.DockStyle.Fill;
            this.entry.Location = new System.Drawing.Point(23, 55);
            this.entry.Name = "entry";
            this.entry.RowCount = 1;
            this.entry.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.entry.Size = new System.Drawing.Size(704, 39);
            this.entry.TabIndex = 1;
            // 
            // input
            // 
            this.input.AccessibleName = "Ссылка, IP или подсеть";
            this.input.Dock = System.Windows.Forms.DockStyle.Fill;
            this.input.Location = new System.Drawing.Point(0, 5);
            this.input.Margin = new System.Windows.Forms.Padding(0, 5, 8, 0);
            this.input.Name = "input";
            this.input.Size = new System.Drawing.Size(406, 30);
            this.input.TabIndex = 0;
            // 
            // previewButton
            // 
            this.previewButton.AutoSize = true;
            this.previewButton.Location = new System.Drawing.Point(417, 3);
            this.previewButton.MinimumSize = new System.Drawing.Size(0, 33);
            this.previewButton.Name = "previewButton";
            this.previewButton.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.previewButton.Size = new System.Drawing.Size(153, 33);
            this.previewButton.TabIndex = 1;
            this.previewButton.Text = "Предпросмотр";
            // 
            // applyButton
            // 
            this.applyButton.AutoSize = true;
            this.applyButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(91)))), ((int)(((byte)(170)))));
            this.applyButton.FlatAppearance.BorderSize = 0;
            this.applyButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.applyButton.ForeColor = System.Drawing.Color.White;
            this.applyButton.Location = new System.Drawing.Point(576, 3);
            this.applyButton.MinimumSize = new System.Drawing.Size(0, 33);
            this.applyButton.Name = "applyButton";
            this.applyButton.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.applyButton.Size = new System.Drawing.Size(125, 33);
            this.applyButton.TabIndex = 2;
            this.applyButton.Text = "Применить";
            this.applyButton.UseVisualStyleBackColor = false;
            // 
            // previewLabel
            // 
            this.previewLabel.AutoSize = true;
            this.previewLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.previewLabel.Location = new System.Drawing.Point(20, 107);
            this.previewLabel.Margin = new System.Windows.Forms.Padding(0, 10, 0, 5);
            this.previewLabel.Name = "previewLabel";
            this.previewLabel.Size = new System.Drawing.Size(236, 23);
            this.previewLabel.TabIndex = 2;
            this.previewLabel.Text = "Предпросмотр маршрутов";
            // 
            // preview
            // 
            this.preview.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.previewPrefixColumn,
            this.previewGatewayColumn,
            this.previewInterfaceColumn});
            this.preview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.preview.FullRowSelect = true;
            this.preview.HideSelection = false;
            this.preview.Location = new System.Drawing.Point(20, 135);
            this.preview.Margin = new System.Windows.Forms.Padding(0);
            this.preview.MultiSelect = false;
            this.preview.Name = "preview";
            this.preview.ShowItemToolTips = true;
            this.preview.Size = new System.Drawing.Size(710, 99);
            this.preview.TabIndex = 3;
            this.preview.UseCompatibleStateImageBehavior = false;
            this.preview.View = System.Windows.Forms.View.Details;
            // 
            // previewPrefixColumn
            // 
            this.previewPrefixColumn.Text = "Префикс";
            this.previewPrefixColumn.Width = 230;
            // 
            // previewGatewayColumn
            // 
            this.previewGatewayColumn.Text = "Шлюз Wi-Fi";
            this.previewGatewayColumn.Width = 200;
            // 
            // previewInterfaceColumn
            // 
            this.previewInterfaceColumn.Text = "Интерфейс";
            this.previewInterfaceColumn.Width = 180;
            // 
            // rulesLabel
            // 
            this.rulesLabel.AutoSize = true;
            this.rulesLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.rulesLabel.Location = new System.Drawing.Point(20, 244);
            this.rulesLabel.Margin = new System.Windows.Forms.Padding(0, 10, 0, 5);
            this.rulesLabel.Name = "rulesLabel";
            this.rulesLabel.Size = new System.Drawing.Size(197, 23);
            this.rulesLabel.TabIndex = 4;
            this.rulesLabel.Text = "Сохранённые правила";
            // 
            // rules
            // 
            this.rules.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.ruleTargetColumn,
            this.rulePrefixesColumn});
            this.rules.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rules.FullRowSelect = true;
            this.rules.HideSelection = false;
            this.rules.Location = new System.Drawing.Point(20, 272);
            this.rules.Margin = new System.Windows.Forms.Padding(0);
            this.rules.MultiSelect = false;
            this.rules.Name = "rules";
            this.rules.ShowItemToolTips = true;
            this.rules.Size = new System.Drawing.Size(710, 138);
            this.rules.TabIndex = 5;
            this.rules.UseCompatibleStateImageBehavior = false;
            this.rules.View = System.Windows.Forms.View.Details;
            // 
            // ruleTargetColumn
            // 
            this.ruleTargetColumn.Text = "Домен, IP или подсеть";
            this.ruleTargetColumn.Width = 260;
            // 
            // rulePrefixesColumn
            // 
            this.rulePrefixesColumn.Text = "Префиксы";
            this.rulePrefixesColumn.Width = 350;
            // 
            // actions
            // 
            this.actions.AutoSize = true;
            this.actions.Controls.Add(this.refreshButton);
            this.actions.Controls.Add(this.deleteButton);
            this.actions.Controls.Add(this.cleanupButton);
            this.actions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.actions.Location = new System.Drawing.Point(23, 413);
            this.actions.Name = "actions";
            this.actions.Size = new System.Drawing.Size(704, 39);
            this.actions.TabIndex = 6;
            this.actions.WrapContents = false;
            // 
            // refreshButton
            // 
            this.refreshButton.AutoSize = true;
            this.refreshButton.Location = new System.Drawing.Point(3, 3);
            this.refreshButton.MinimumSize = new System.Drawing.Size(0, 33);
            this.refreshButton.Name = "refreshButton";
            this.refreshButton.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.refreshButton.Size = new System.Drawing.Size(114, 33);
            this.refreshButton.TabIndex = 0;
            this.refreshButton.Text = "Обновить";
            // 
            // deleteButton
            // 
            this.deleteButton.AutoSize = true;
            this.deleteButton.Location = new System.Drawing.Point(123, 3);
            this.deleteButton.MinimumSize = new System.Drawing.Size(0, 33);
            this.deleteButton.Name = "deleteButton";
            this.deleteButton.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.deleteButton.Size = new System.Drawing.Size(99, 33);
            this.deleteButton.TabIndex = 1;
            this.deleteButton.Text = "Удалить";
            // 
            // cleanupButton
            // 
            this.cleanupButton.AutoSize = true;
            this.cleanupButton.Location = new System.Drawing.Point(228, 3);
            this.cleanupButton.MinimumSize = new System.Drawing.Size(0, 33);
            this.cleanupButton.Name = "cleanupButton";
            this.cleanupButton.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.cleanupButton.Size = new System.Drawing.Size(186, 33);
            this.cleanupButton.TabIndex = 2;
            this.cleanupButton.Text = "Повторить очистку";
            // 
            // status
            // 
            this.status.AutoEllipsis = true;
            this.status.Dock = System.Windows.Forms.DockStyle.Fill;
            this.status.Location = new System.Drawing.Point(23, 455);
            this.status.Name = "status";
            this.status.Padding = new System.Windows.Forms.Padding(0, 9, 0, 0);
            this.status.Size = new System.Drawing.Size(704, 73);
            this.status.TabIndex = 7;
            // 
            // MainWindow
            // 
            this.AcceptButton = this.previewButton;
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(750, 540);
            this.Controls.Add(this.layout);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(42)))), ((int)(((byte)(58)))));
            this.MinimumSize = new System.Drawing.Size(640, 480);
            this.Name = "MainWindow";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Прямые маршруты Wi-Fi";
            this.layout.ResumeLayout(false);
            this.layout.PerformLayout();
            this.entry.ResumeLayout(false);
            this.entry.PerformLayout();
            this.actions.ResumeLayout(false);
            this.actions.PerformLayout();
            this.ResumeLayout(false);

        }
    }
}
