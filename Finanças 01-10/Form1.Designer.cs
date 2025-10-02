namespace Finanças_01_10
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
            label1 = new Label();
            txbMotivo = new TextBox();
            label2 = new Label();
            label4 = new Label();
            txbValor = new TextBox();
            txbData = new TextBox();
            label3 = new Label();
            lblSaldo = new Label();
            btnCredito = new Button();
            btnDebito = new Button();
            btnExtrato = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F);
            label1.Location = new Point(44, 35);
            label1.Name = "label1";
            label1.Size = new Size(62, 21);
            label1.TabIndex = 0;
            label1.Text = "Motivo:";
            // 
            // txbMotivo
            // 
            txbMotivo.Location = new Point(44, 59);
            txbMotivo.Name = "txbMotivo";
            txbMotivo.Size = new Size(206, 23);
            txbMotivo.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F);
            label2.Location = new Point(44, 133);
            label2.Name = "label2";
            label2.Size = new Size(49, 21);
            label2.TabIndex = 2;
            label2.Text = "Valor:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F);
            label4.Location = new Point(150, 133);
            label4.Name = "label4";
            label4.Size = new Size(45, 21);
            label4.TabIndex = 3;
            label4.Text = "Data:";
            // 
            // txbValor
            // 
            txbValor.Location = new Point(44, 157);
            txbValor.Name = "txbValor";
            txbValor.Size = new Size(100, 23);
            txbValor.TabIndex = 4;
            // 
            // txbData
            // 
            txbData.Location = new Point(150, 157);
            txbData.Name = "txbData";
            txbData.Size = new Size(100, 23);
            txbData.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 20F);
            label3.Location = new Point(587, 19);
            label3.Name = "label3";
            label3.Size = new Size(90, 37);
            label3.TabIndex = 6;
            label3.Text = "Saldo:";
            // 
            // lblSaldo
            // 
            lblSaldo.AutoSize = true;
            lblSaldo.Font = new Font("Segoe UI", 20F);
            lblSaldo.Location = new Point(683, 19);
            lblSaldo.Name = "lblSaldo";
            lblSaldo.Size = new Size(32, 37);
            lblSaldo.TabIndex = 7;
            lblSaldo.Text = "0";
            // 
            // btnCredito
            // 
            btnCredito.Location = new Point(44, 235);
            btnCredito.Name = "btnCredito";
            btnCredito.Size = new Size(100, 62);
            btnCredito.TabIndex = 8;
            btnCredito.Text = "Credito";
            btnCredito.UseVisualStyleBackColor = true;
            btnCredito.Click += btnCredito_Click;
            // 
            // btnDebito
            // 
            btnDebito.Location = new Point(150, 235);
            btnDebito.Name = "btnDebito";
            btnDebito.Size = new Size(100, 62);
            btnDebito.TabIndex = 9;
            btnDebito.Text = "Debito";
            btnDebito.UseVisualStyleBackColor = true;
            btnDebito.Click += btnDebito_Click;
            // 
            // btnExtrato
            // 
            btnExtrato.Location = new Point(44, 303);
            btnExtrato.Name = "btnExtrato";
            btnExtrato.Size = new Size(206, 59);
            btnExtrato.TabIndex = 10;
            btnExtrato.Text = "Extrato";
            btnExtrato.UseVisualStyleBackColor = true;
            btnExtrato.Click += btnExtrato_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnExtrato);
            Controls.Add(btnDebito);
            Controls.Add(btnCredito);
            Controls.Add(lblSaldo);
            Controls.Add(label3);
            Controls.Add(txbData);
            Controls.Add(txbValor);
            Controls.Add(label4);
            Controls.Add(label2);
            Controls.Add(txbMotivo);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txbMotivo;
        private Label label2;
        private Label label4;
        private TextBox txbValor;
        private TextBox txbData;
        private Label label3;
        private Label lblSaldo;
        private Button btnCredito;
        private Button btnDebito;
        private Button btnExtrato;
    }
}
