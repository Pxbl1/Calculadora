namespace CalculadoraSimples
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblX           = new System.Windows.Forms.Label();
            this.lblY           = new System.Windows.Forms.Label();
            this.lblTotal       = new System.Windows.Forms.Label();
            this.txtX           = new System.Windows.Forms.TextBox();
            this.txtY           = new System.Windows.Forms.TextBox();
            this.txtTotal       = new System.Windows.Forms.TextBox();
            this.grpAritmetica  = new System.Windows.Forms.GroupBox();
            this.rdbSomar       = new System.Windows.Forms.RadioButton();
            this.rdbSubtrair    = new System.Windows.Forms.RadioButton();
            this.rdbMultiplicar = new System.Windows.Forms.RadioButton();
            this.rdbDividir     = new System.Windows.Forms.RadioButton();
            this.btnCalcular    = new System.Windows.Forms.Button();
            this.btnLimpar      = new System.Windows.Forms.Button();
            this.btnFechar      = new System.Windows.Forms.Button();
            this.grpAritmetica.SuspendLayout();
            this.SuspendLayout();

            // lblX
            this.lblX.AutoSize = true;
            this.lblX.Location = new System.Drawing.Point(12, 18);
            this.lblX.Name     = "lblX";
            this.lblX.Text     = "X";

            // txtX
            this.txtX.Location = new System.Drawing.Point(60, 15);
            this.txtX.Name     = "txtX";
            this.txtX.Size     = new System.Drawing.Size(180, 23);
            this.txtX.TabIndex = 0;

            // lblY
            this.lblY.AutoSize = true;
            this.lblY.Location = new System.Drawing.Point(12, 52);
            this.lblY.Name     = "lblY";
            this.lblY.Text     = "Y";

            // txtY
            this.txtY.Location = new System.Drawing.Point(60, 49);
            this.txtY.Name     = "txtY";
            this.txtY.Size     = new System.Drawing.Size(180, 23);
            this.txtY.TabIndex = 1;

            // lblTotal
            this.lblTotal.AutoSize = true;
            this.lblTotal.Location = new System.Drawing.Point(12, 86);
            this.lblTotal.Name     = "lblTotal";
            this.lblTotal.Text     = "Total";

            // txtTotal
            this.txtTotal.Location  = new System.Drawing.Point(60, 83);
            this.txtTotal.Name      = "txtTotal";
            this.txtTotal.ReadOnly  = true;
            this.txtTotal.Size      = new System.Drawing.Size(180, 23);
            this.txtTotal.TabIndex  = 2;

            // grpAritmetica
            this.grpAritmetica.Controls.Add(this.rdbSomar);
            this.grpAritmetica.Controls.Add(this.rdbSubtrair);
            this.grpAritmetica.Controls.Add(this.rdbMultiplicar);
            this.grpAritmetica.Controls.Add(this.rdbDividir);
            this.grpAritmetica.Location = new System.Drawing.Point(12, 120);
            this.grpAritmetica.Name     = "grpAritmetica";
            this.grpAritmetica.Size     = new System.Drawing.Size(228, 130);
            this.grpAritmetica.TabIndex = 3;
            this.grpAritmetica.Text     = "Operações";

            // rdbSomar
            this.rdbSomar.AutoSize = true;
            this.rdbSomar.Location = new System.Drawing.Point(10, 22);
            this.rdbSomar.Name     = "rdbSomar";
            this.rdbSomar.Text     = "Somar";
            this.rdbSomar.TabIndex = 0;

            // rdbSubtrair
            this.rdbSubtrair.AutoSize = true;
            this.rdbSubtrair.Location = new System.Drawing.Point(10, 48);
            this.rdbSubtrair.Name     = "rdbSubtrair";
            this.rdbSubtrair.Text     = "Subtrair";
            this.rdbSubtrair.TabIndex = 1;

            // rdbMultiplicar
            this.rdbMultiplicar.AutoSize = true;
            this.rdbMultiplicar.Location = new System.Drawing.Point(10, 74);
            this.rdbMultiplicar.Name     = "rdbMultiplicar";
            this.rdbMultiplicar.Text     = "Multiplicar";
            this.rdbMultiplicar.TabIndex = 2;

            // rdbDividir
            this.rdbDividir.AutoSize = true;
            this.rdbDividir.Location = new System.Drawing.Point(10, 100);
            this.rdbDividir.Name     = "rdbDividir";
            this.rdbDividir.Text     = "Dividir";
            this.rdbDividir.TabIndex = 3;

            // btnCalcular
            this.btnCalcular.Location = new System.Drawing.Point(12, 265);
            this.btnCalcular.Name     = "btnCalcular";
            this.btnCalcular.Size     = new System.Drawing.Size(90, 32);
            this.btnCalcular.TabIndex = 4;
            this.btnCalcular.Text     = "Calcular";
            this.btnCalcular.UseVisualStyleBackColor = true;
            this.btnCalcular.Click += new System.EventHandler(this.btnCalcular_Click);

            // btnLimpar
            this.btnLimpar.Location = new System.Drawing.Point(114, 265);
            this.btnLimpar.Name     = "btnLimpar";
            this.btnLimpar.Size     = new System.Drawing.Size(90, 32);
            this.btnLimpar.TabIndex = 5;
            this.btnLimpar.Text     = "Limpar";
            this.btnLimpar.UseVisualStyleBackColor = true;
            this.btnLimpar.Click += new System.EventHandler(this.btnLimpar_Click);

            // btnFechar
            this.btnFechar.Location = new System.Drawing.Point(12, 308);
            this.btnFechar.Name     = "btnFechar";
            this.btnFechar.Size     = new System.Drawing.Size(192, 32);
            this.btnFechar.TabIndex = 6;
            this.btnFechar.Text     = "Fechar";
            this.btnFechar.UseVisualStyleBackColor = true;
            this.btnFechar.Click += new System.EventHandler(this.btnFechar_Click);

            // Form1
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize          = new System.Drawing.Size(260, 358);
            this.Controls.Add(this.lblX);
            this.Controls.Add(this.txtX);
            this.Controls.Add(this.lblY);
            this.Controls.Add(this.txtY);
            this.Controls.Add(this.lblTotal);
            this.Controls.Add(this.txtTotal);
            this.Controls.Add(this.grpAritmetica);
            this.Controls.Add(this.btnCalcular);
            this.Controls.Add(this.btnLimpar);
            this.Controls.Add(this.btnFechar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox     = true;
            this.MinimizeBox     = true;
            this.Name            = "Form1";
            this.StartPosition   = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text            = "Calculadora";
            this.grpAritmetica.ResumeLayout(false);
            this.grpAritmetica.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label      lblX;
        private System.Windows.Forms.Label      lblY;
        private System.Windows.Forms.Label      lblTotal;
        private System.Windows.Forms.TextBox    txtX;
        private System.Windows.Forms.TextBox    txtY;
        private System.Windows.Forms.TextBox    txtTotal;
        private System.Windows.Forms.GroupBox   grpAritmetica;
        private System.Windows.Forms.RadioButton rdbSomar;
        private System.Windows.Forms.RadioButton rdbSubtrair;
        private System.Windows.Forms.RadioButton rdbMultiplicar;
        private System.Windows.Forms.RadioButton rdbDividir;
        private System.Windows.Forms.Button     btnCalcular;
        private System.Windows.Forms.Button     btnLimpar;
        private System.Windows.Forms.Button     btnFechar;
    }
}
