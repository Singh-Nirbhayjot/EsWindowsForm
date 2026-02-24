namespace EsWindowsForm
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btn_colore = new Button();
            txtNome = new TextBox();
            lblNome = new Label();
            bnt_name = new Button();
            SuspendLayout();
            // 
            // btn_colore
            // 
            btn_colore.Location = new Point(348, 364);
            btn_colore.Name = "btn_colore";
            btn_colore.Size = new Size(75, 23);
            btn_colore.TabIndex = 0;
            btn_colore.Text = "button1";
            btn_colore.UseVisualStyleBackColor = true;
            btn_colore.Click += btn_colore_Click;
            // 
            // txtNome
            // 
            txtNome.Location = new Point(334, 137);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(100, 23);
            txtNome.TabIndex = 1;
            txtNome.TextChanged += txtNome_TextChanged;
            // 
            // lblNome
            // 
            lblNome.AutoSize = true;
            lblNome.Location = new Point(340, 119);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(83, 15);
            lblNome.TabIndex = 2;
            lblNome.Text = "Inserisci nome\r\n";
            lblNome.Click += lblNome_Click;
            // 
            // bnt_name
            // 
            bnt_name.Location = new Point(440, 137);
            bnt_name.Name = "bnt_name";
            bnt_name.Size = new Size(75, 23);
            bnt_name.TabIndex = 3;
            bnt_name.Text = "button1";
            bnt_name.UseVisualStyleBackColor = true;
            bnt_name.Click += bnt_name_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(bnt_name);
            Controls.Add(lblNome);
            Controls.Add(txtNome);
            Controls.Add(btn_colore);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btn_colore;
        private TextBox txtNome;
        private Label lblNome;
        private Button bnt_name;
    }
}
