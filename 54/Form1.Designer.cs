namespace _54
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtInput;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.Button btnPlus;
        private System.Windows.Forms.Button btnMinus;
        private System.Windows.Forms.Button btnMult;
        private System.Windows.Forms.Button btnDiv;
        private System.Windows.Forms.Button btnUndo;
        private System.Windows.Forms.Button btnRedo;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtInput = new System.Windows.Forms.TextBox();
            this.lblResult = new System.Windows.Forms.Label();
            this.btnPlus = new System.Windows.Forms.Button();
            this.btnMinus = new System.Windows.Forms.Button();
            this.btnMult = new System.Windows.Forms.Button();
            this.btnDiv = new System.Windows.Forms.Button();
            this.btnUndo = new System.Windows.Forms.Button();
            this.btnRedo = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // Поле введення
            this.txtInput.Location = new System.Drawing.Point(15, 15);
            this.txtInput.Size = new System.Drawing.Size(100, 20);
            this.txtInput.Text = "0";

            // Табло результату
            this.lblResult.AutoSize = true;
            this.lblResult.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblResult.Location = new System.Drawing.Point(12, 50);
            this.lblResult.Text = "Результат: 0";

            // Кнопки операцій
            this.btnPlus.Text = "+";
            this.btnPlus.Location = new System.Drawing.Point(130, 12);
            this.btnPlus.Click += new System.EventHandler(this.OnOperatorClick);

            this.btnMinus.Text = "-";
            this.btnMinus.Location = new System.Drawing.Point(170, 12);
            this.btnMinus.Click += new System.EventHandler(this.OnOperatorClick);

            this.btnMult.Text = "*";
            this.btnMult.Location = new System.Drawing.Point(210, 12);
            this.btnMult.Click += new System.EventHandler(this.OnOperatorClick);

            this.btnDiv.Text = "/";
            this.btnDiv.Location = new System.Drawing.Point(250, 12);
            this.btnDiv.Click += new System.EventHandler(this.OnOperatorClick);

            // Керування історією
            this.btnUndo.Text = "Undo (Скасувати)";
            this.btnUndo.Location = new System.Drawing.Point(15, 100);
            this.btnUndo.Size = new System.Drawing.Size(120, 30);
            this.btnUndo.Click += new System.EventHandler(this.btnUndo_Click);

            this.btnRedo.Text = "Redo (Повторити)";
            this.btnRedo.Location = new System.Drawing.Point(145, 100);
            this.btnRedo.Size = new System.Drawing.Size(120, 30);
            this.btnRedo.Click += new System.EventHandler(this.btnRedo_Click);

            // Параметри форми
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(300, 160);
            this.Controls.Add(this.btnRedo);
            this.Controls.Add(this.btnUndo);
            this.Controls.Add(this.btnDiv);
            this.Controls.Add(this.btnMult);
            this.Controls.Add(this.btnMinus);
            this.Controls.Add(this.btnPlus);
            this.Controls.Add(this.lblResult);
            this.Controls.Add(this.txtInput);
            this.Name = "Form1";
            this.Text = "Калькулятор 54 (Command Pattern)";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}