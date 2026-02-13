namespace laba2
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

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.TextBox txtKoeff1;
        private System.Windows.Forms.TextBox txtKoeff2;
        private System.Windows.Forms.TextBox txtP1;
        private System.Windows.Forms.TextBox txtP2;
        private System.Windows.Forms.TextBox txtResult;
        private System.Windows.Forms.TextBox txtX;
        private System.Windows.Forms.Button btnSetP1;
        private System.Windows.Forms.Button btnSetP2;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnSub;
        private System.Windows.Forms.Button btnMul;
        private System.Windows.Forms.Button btnCalc;
        private System.Windows.Forms.Button btnCopy;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnDefault;
        private System.Windows.Forms.Button btnGC;

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lblCount = new System.Windows.Forms.Label();
            this.txtKoeff1 = new System.Windows.Forms.TextBox();
            this.txtKoeff2 = new System.Windows.Forms.TextBox();
            this.txtP1 = new System.Windows.Forms.TextBox();
            this.txtP2 = new System.Windows.Forms.TextBox();
            this.txtResult = new System.Windows.Forms.TextBox();
            this.txtX = new System.Windows.Forms.TextBox();
            this.btnSetP1 = new System.Windows.Forms.Button();
            this.btnSetP2 = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnSub = new System.Windows.Forms.Button();
            this.btnMul = new System.Windows.Forms.Button();
            this.btnCalc = new System.Windows.Forms.Button();
            this.btnCopy = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnDefault = new System.Windows.Forms.Button();
            this.btnGC = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(12, 114);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(170, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "P1 (коеф через пробіл):";
            // 
            // label2
            // 
            this.label2.Location = new System.Drawing.Point(12, 149);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(166, 20);
            this.label2.TabIndex = 1;
            this.label2.Text = "P2 (коеф через пробіл):";
            // 
            // label3
            // 
            this.label3.Location = new System.Drawing.Point(12, 183);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(79, 20);
            this.label3.TabIndex = 2;
            this.label3.Text = "Результат:";
            // 
            // label4
            // 
            this.label4.Location = new System.Drawing.Point(12, 277);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(30, 20);
            this.label4.TabIndex = 3;
            this.label4.Text = "x =";
            // 
            // lblCount
            // 
            this.lblCount.Location = new System.Drawing.Point(334, 315);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(113, 20);
            this.lblCount.TabIndex = 4;
            this.lblCount.Text = "Об\'єктів: 0";
            // 
            // txtKoeff1
            // 
            this.txtKoeff1.Location = new System.Drawing.Point(184, 111);
            this.txtKoeff1.Name = "txtKoeff1";
            this.txtKoeff1.Size = new System.Drawing.Size(150, 26);
            this.txtKoeff1.TabIndex = 5;
            this.txtKoeff1.Text = "1 2 1";
            // 
            // txtKoeff2
            // 
            this.txtKoeff2.Location = new System.Drawing.Point(184, 146);
            this.txtKoeff2.Name = "txtKoeff2";
            this.txtKoeff2.Size = new System.Drawing.Size(150, 26);
            this.txtKoeff2.TabIndex = 6;
            this.txtKoeff2.Text = "1 1";
            // 
            // txtP1
            // 
            this.txtP1.BackColor = System.Drawing.SystemColors.Window;
            this.txtP1.Location = new System.Drawing.Point(456, 111);
            this.txtP1.Name = "txtP1";
            this.txtP1.ReadOnly = true;
            this.txtP1.Size = new System.Drawing.Size(279, 26);
            this.txtP1.TabIndex = 7;
            // 
            // txtP2
            // 
            this.txtP2.BackColor = System.Drawing.SystemColors.Window;
            this.txtP2.Location = new System.Drawing.Point(456, 146);
            this.txtP2.Name = "txtP2";
            this.txtP2.ReadOnly = true;
            this.txtP2.Size = new System.Drawing.Size(279, 26);
            this.txtP2.TabIndex = 8;
            // 
            // txtResult
            // 
            this.txtResult.BackColor = System.Drawing.SystemColors.Window;
            this.txtResult.Location = new System.Drawing.Point(97, 180);
            this.txtResult.Name = "txtResult";
            this.txtResult.ReadOnly = true;
            this.txtResult.Size = new System.Drawing.Size(638, 26);
            this.txtResult.TabIndex = 9;
            // 
            // txtX
            // 
            this.txtX.Location = new System.Drawing.Point(38, 274);
            this.txtX.Name = "txtX";
            this.txtX.Size = new System.Drawing.Size(69, 26);
            this.txtX.TabIndex = 10;
            this.txtX.Text = "2";
            // 
            // btnSetP1
            // 
            this.btnSetP1.BackColor = System.Drawing.Color.GreenYellow;
            this.btnSetP1.Location = new System.Drawing.Point(350, 112);
            this.btnSetP1.Name = "btnSetP1";
            this.btnSetP1.Size = new System.Drawing.Size(97, 28);
            this.btnSetP1.TabIndex = 11;
            this.btnSetP1.Text = "Задати P1";
            this.btnSetP1.UseVisualStyleBackColor = false;
            this.btnSetP1.Click += new System.EventHandler(this.btnSetP1_Click);
            // 
            // btnSetP2
            // 
            this.btnSetP2.BackColor = System.Drawing.Color.GreenYellow;
            this.btnSetP2.Location = new System.Drawing.Point(350, 146);
            this.btnSetP2.Name = "btnSetP2";
            this.btnSetP2.Size = new System.Drawing.Size(97, 28);
            this.btnSetP2.TabIndex = 12;
            this.btnSetP2.Text = "Задати P2";
            this.btnSetP2.UseVisualStyleBackColor = false;
            this.btnSetP2.Click += new System.EventHandler(this.btnSetP2_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.BackColor = System.Drawing.Color.Gold;
            this.btnAdd.Location = new System.Drawing.Point(6, 227);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(101, 30);
            this.btnAdd.TabIndex = 13;
            this.btnAdd.Text = "Додати";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnSub
            // 
            this.btnSub.BackColor = System.Drawing.Color.Gold;
            this.btnSub.Location = new System.Drawing.Point(113, 227);
            this.btnSub.Name = "btnSub";
            this.btnSub.Size = new System.Drawing.Size(130, 30);
            this.btnSub.TabIndex = 14;
            this.btnSub.Text = "Відняти";
            this.btnSub.UseVisualStyleBackColor = false;
            this.btnSub.Click += new System.EventHandler(this.btnSub_Click);
            // 
            // btnMul
            // 
            this.btnMul.BackColor = System.Drawing.Color.Gold;
            this.btnMul.Location = new System.Drawing.Point(255, 227);
            this.btnMul.Name = "btnMul";
            this.btnMul.Size = new System.Drawing.Size(128, 30);
            this.btnMul.TabIndex = 15;
            this.btnMul.Text = "Помножити";
            this.btnMul.UseVisualStyleBackColor = false;
            this.btnMul.Click += new System.EventHandler(this.btnMul_Click);
            // 
            // btnCalc
            // 
            this.btnCalc.BackColor = System.Drawing.Color.Violet;
            this.btnCalc.Location = new System.Drawing.Point(113, 263);
            this.btnCalc.Name = "btnCalc";
            this.btnCalc.Size = new System.Drawing.Size(130, 47);
            this.btnCalc.TabIndex = 16;
            this.btnCalc.Text = "Обчислити значення";
            this.btnCalc.UseVisualStyleBackColor = false;
            this.btnCalc.Click += new System.EventHandler(this.btnCalc_Click);
            // 
            // btnCopy
            // 
            this.btnCopy.BackColor = System.Drawing.Color.Peru;
            this.btnCopy.Location = new System.Drawing.Point(393, 227);
            this.btnCopy.Name = "btnCopy";
            this.btnCopy.Size = new System.Drawing.Size(120, 30);
            this.btnCopy.TabIndex = 17;
            this.btnCopy.Text = "Копіювати P1→P2";
            this.btnCopy.UseVisualStyleBackColor = false;
            this.btnCopy.Click += new System.EventHandler(this.btnCopy_Click);
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.Salmon;
            this.btnClear.Font = new System.Drawing.Font("Times New Roman", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnClear.Location = new System.Drawing.Point(523, 227);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(212, 83);
            this.btnClear.TabIndex = 18;
            this.btnClear.Text = "Очистити результат";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnDefault
            // 
            this.btnDefault.BackColor = System.Drawing.Color.Violet;
            this.btnDefault.Location = new System.Drawing.Point(253, 263);
            this.btnDefault.Name = "btnDefault";
            this.btnDefault.Size = new System.Drawing.Size(130, 47);
            this.btnDefault.TabIndex = 19;
            this.btnDefault.Text = "Початкові значення";
            this.btnDefault.UseVisualStyleBackColor = false;
            this.btnDefault.Click += new System.EventHandler(this.btnDefault_Click);
            // 
            // btnGC
            // 
            this.btnGC.BackColor = System.Drawing.Color.Violet;
            this.btnGC.Location = new System.Drawing.Point(393, 263);
            this.btnGC.Name = "btnGC";
            this.btnGC.Size = new System.Drawing.Size(120, 47);
            this.btnGC.TabIndex = 20;
            this.btnGC.Text = "Реальні значення";
            this.btnGC.UseVisualStyleBackColor = false;
            this.btnGC.Click += new System.EventHandler(this.btnGC_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label5.Location = new System.Drawing.Point(12, 9);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(730, 84);
            this.label5.TabIndex = 21;
            this.label5.Text = resources.GetString("label5.Text");
            // 
            // Form1
            // 
            this.BackColor = System.Drawing.Color.AntiqueWhite;
            this.ClientSize = new System.Drawing.Size(747, 344);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.lblCount);
            this.Controls.Add(this.txtKoeff1);
            this.Controls.Add(this.txtKoeff2);
            this.Controls.Add(this.txtP1);
            this.Controls.Add(this.txtP2);
            this.Controls.Add(this.txtResult);
            this.Controls.Add(this.txtX);
            this.Controls.Add(this.btnSetP1);
            this.Controls.Add(this.btnSetP2);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnSub);
            this.Controls.Add(this.btnMul);
            this.Controls.Add(this.btnCalc);
            this.Controls.Add(this.btnCopy);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnDefault);
            this.Controls.Add(this.btnGC);
            this.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.Text = "Лабораторна робота №2 (Зубко Олександр 201-ТК)";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Label label5;
    }
}