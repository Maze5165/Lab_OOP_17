namespace Lab_17_OOP
{
    partial class Form1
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
            this.txtF1Val = new System.Windows.Forms.TextBox();
            this.txtF1Err = new System.Windows.Forms.TextBox();
            this.txtF2Val = new System.Windows.Forms.TextBox();
            this.txtF2Err = new System.Windows.Forms.TextBox();
            this.txtFr1Int = new System.Windows.Forms.TextBox();
            this.txtFr1Frac = new System.Windows.Forms.TextBox();
            this.txtFr2Int = new System.Windows.Forms.TextBox();
            this.txtFr2Frac = new System.Windows.Forms.TextBox();
            this.lblResultFrac = new System.Windows.Forms.Label();
            this.lblResultFuzzy = new System.Windows.Forms.Label();
            this.btnCalcFuzzy = new System.Windows.Forms.Button();
            this.btnCalcFrac = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // txtF1Val
            // 
            this.txtF1Val.Location = new System.Drawing.Point(110, 55);
            this.txtF1Val.Name = "txtF1Val";
            this.txtF1Val.Size = new System.Drawing.Size(100, 20);
            this.txtF1Val.TabIndex = 0;
            // 
            // txtF1Err
            // 
            this.txtF1Err.Location = new System.Drawing.Point(284, 55);
            this.txtF1Err.Name = "txtF1Err";
            this.txtF1Err.Size = new System.Drawing.Size(100, 20);
            this.txtF1Err.TabIndex = 1;
            // 
            // txtF2Val
            // 
            this.txtF2Val.Location = new System.Drawing.Point(437, 55);
            this.txtF2Val.Name = "txtF2Val";
            this.txtF2Val.Size = new System.Drawing.Size(100, 20);
            this.txtF2Val.TabIndex = 2;
            // 
            // txtF2Err
            // 
            this.txtF2Err.Location = new System.Drawing.Point(586, 55);
            this.txtF2Err.Name = "txtF2Err";
            this.txtF2Err.Size = new System.Drawing.Size(100, 20);
            this.txtF2Err.TabIndex = 3;
            // 
            // txtFr1Int
            // 
            this.txtFr1Int.Location = new System.Drawing.Point(100, 259);
            this.txtFr1Int.Name = "txtFr1Int";
            this.txtFr1Int.Size = new System.Drawing.Size(100, 20);
            this.txtFr1Int.TabIndex = 4;
            // 
            // txtFr1Frac
            // 
            this.txtFr1Frac.Location = new System.Drawing.Point(274, 259);
            this.txtFr1Frac.Name = "txtFr1Frac";
            this.txtFr1Frac.Size = new System.Drawing.Size(100, 20);
            this.txtFr1Frac.TabIndex = 5;
            // 
            // txtFr2Int
            // 
            this.txtFr2Int.Location = new System.Drawing.Point(427, 259);
            this.txtFr2Int.Name = "txtFr2Int";
            this.txtFr2Int.Size = new System.Drawing.Size(100, 20);
            this.txtFr2Int.TabIndex = 6;
            // 
            // txtFr2Frac
            // 
            this.txtFr2Frac.Location = new System.Drawing.Point(576, 259);
            this.txtFr2Frac.Name = "txtFr2Frac";
            this.txtFr2Frac.Size = new System.Drawing.Size(100, 20);
            this.txtFr2Frac.TabIndex = 7;
            // 
            // lblResultFrac
            // 
            this.lblResultFrac.AutoSize = true;
            this.lblResultFrac.Location = new System.Drawing.Point(537, 314);
            this.lblResultFrac.Name = "lblResultFrac";
            this.lblResultFrac.Size = new System.Drawing.Size(62, 13);
            this.lblResultFrac.TabIndex = 8;
            this.lblResultFrac.Text = "Результат:";
            // 
            // lblResultFuzzy
            // 
            this.lblResultFuzzy.AutoSize = true;
            this.lblResultFuzzy.Location = new System.Drawing.Point(527, 116);
            this.lblResultFuzzy.Name = "lblResultFuzzy";
            this.lblResultFuzzy.Size = new System.Drawing.Size(62, 13);
            this.lblResultFuzzy.TabIndex = 9;
            this.lblResultFuzzy.Text = "Результат:";
            this.lblResultFuzzy.Click += new System.EventHandler(this.lblResultFuzzy_Click);
            // 
            // btnCalcFuzzy
            // 
            this.btnCalcFuzzy.Location = new System.Drawing.Point(331, 116);
            this.btnCalcFuzzy.Name = "btnCalcFuzzy";
            this.btnCalcFuzzy.Size = new System.Drawing.Size(149, 35);
            this.btnCalcFuzzy.TabIndex = 10;
            this.btnCalcFuzzy.Text = "Обчислити нечіткі числа";
            this.btnCalcFuzzy.UseVisualStyleBackColor = true;
            // 
            // btnCalcFrac
            // 
            this.btnCalcFrac.Location = new System.Drawing.Point(331, 314);
            this.btnCalcFrac.Name = "btnCalcFrac";
            this.btnCalcFrac.Size = new System.Drawing.Size(149, 35);
            this.btnCalcFrac.TabIndex = 11;
            this.btnCalcFrac.Text = "Обчислити дроби";
            this.btnCalcFrac.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnCalcFrac);
            this.Controls.Add(this.btnCalcFuzzy);
            this.Controls.Add(this.lblResultFuzzy);
            this.Controls.Add(this.lblResultFrac);
            this.Controls.Add(this.txtFr2Frac);
            this.Controls.Add(this.txtFr2Int);
            this.Controls.Add(this.txtFr1Frac);
            this.Controls.Add(this.txtFr1Int);
            this.Controls.Add(this.txtF2Err);
            this.Controls.Add(this.txtF2Val);
            this.Controls.Add(this.txtF1Err);
            this.Controls.Add(this.txtF1Val);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtF1Val;
        private System.Windows.Forms.TextBox txtF1Err;
        private System.Windows.Forms.TextBox txtF2Val;
        private System.Windows.Forms.TextBox txtF2Err;
        private System.Windows.Forms.TextBox txtFr1Int;
        private System.Windows.Forms.TextBox txtFr1Frac;
        private System.Windows.Forms.TextBox txtFr2Int;
        private System.Windows.Forms.TextBox txtFr2Frac;
        private System.Windows.Forms.Label lblResultFrac;
        private System.Windows.Forms.Label lblResultFuzzy;
        private System.Windows.Forms.Button btnCalcFuzzy;
        private System.Windows.Forms.Button btnCalcFrac;
    }
}