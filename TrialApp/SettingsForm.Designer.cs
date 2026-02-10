namespace TrialApp
{
    partial class SettingsForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            groupBox1 = new GroupBox();
            visibleRdBtn = new RadioButton();
            visibilityRdBtn = new RadioButton();
            label3 = new Label();
            button1 = new Button();
            bombCountTxt = new TextBox();
            label2 = new Label();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label1.ForeColor = Color.White;
            label1.Location = new Point(71, 15);
            label1.Name = "label1";
            label1.Size = new Size(134, 25);
            label1.TabIndex = 0;
            label1.Text = "Oyun Ayarları";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(visibleRdBtn);
            groupBox1.Controls.Add(visibilityRdBtn);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(button1);
            groupBox1.Controls.Add(bombCountTxt);
            groupBox1.Controls.Add(label2);
            groupBox1.ForeColor = Color.White;
            groupBox1.Location = new Point(12, 47);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(261, 141);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Oynanış";
            // 
            // visibleRdBtn
            // 
            visibleRdBtn.AutoSize = true;
            visibleRdBtn.Location = new Point(200, 57);
            visibleRdBtn.Name = "visibleRdBtn";
            visibleRdBtn.Size = new Size(50, 19);
            visibleRdBtn.TabIndex = 5;
            visibleRdBtn.TabStop = true;
            visibleRdBtn.Text = "Gizle";
            visibleRdBtn.UseVisualStyleBackColor = true;
            // 
            // visibilityRdBtn
            // 
            visibilityRdBtn.AutoSize = true;
            visibilityRdBtn.Location = new Point(135, 57);
            visibilityRdBtn.Name = "visibilityRdBtn";
            visibilityRdBtn.Size = new Size(59, 19);
            visibilityRdBtn.TabIndex = 4;
            visibilityRdBtn.TabStop = true;
            visibilityRdBtn.Text = "Göster";
            visibilityRdBtn.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label3.Location = new Point(133, 24);
            label3.Name = "label3";
            label3.Size = new Size(117, 30);
            label3.TabIndex = 3;
            label3.Text = "Bulunan bombaların\r\ngörünürlüğü\r\n";
            // 
            // button1
            // 
            button1.ForeColor = Color.Black;
            button1.Location = new Point(6, 98);
            button1.Name = "button1";
            button1.Size = new Size(249, 31);
            button1.TabIndex = 2;
            button1.Text = "Kaydet";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // bombCountTxt
            // 
            bombCountTxt.Location = new Point(11, 51);
            bombCountTxt.Name = "bombCountTxt";
            bombCountTxt.Size = new Size(116, 23);
            bombCountTxt.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label2.Location = new Point(11, 29);
            label2.Name = "label2";
            label2.Size = new Size(79, 15);
            label2.TabIndex = 0;
            label2.Text = "Bomba Sayısı";
            // 
            // SettingsForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonShadow;
            ClientSize = new Size(285, 200);
            Controls.Add(groupBox1);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "SettingsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Bomb Game | Settings";
            Load += SettingsForm_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private GroupBox groupBox1;
        private Label label2;
        private Button button1;
        private TextBox bombCountTxt;
        private RadioButton visibleRdBtn;
        private RadioButton visibilityRdBtn;
        private Label label3;
    }
}