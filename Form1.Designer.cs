namespace A01_Calculator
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
            btn0 = new Button();
            btnPoint = new Button();
            btnAdd = new Button();
            btnEqual = new Button();
            btn1 = new Button();
            btn2 = new Button();
            btn3 = new Button();
            btnSubtract = new Button();
            btn4 = new Button();
            btn5 = new Button();
            btn6 = new Button();
            btnDivide = new Button();
            btn7 = new Button();
            btn8 = new Button();
            btn9 = new Button();
            btnMulitply = new Button();
            btnClear = new Button();
            btnDelete = new Button();
            btnErase = new Button();
            txtDisplay = new TextBox();
            btnSettings = new Button();
            txtHistory = new TextBox();
            label1 = new Label();
            txtEquation = new TextBox();
            SuspendLayout();
            // 
            // btn0
            // 
            btn0.BackColor = Color.PaleTurquoise;
            btn0.Font = new Font("Monospac821 BT", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn0.Location = new Point(14, 297);
            btn0.Name = "btn0";
            btn0.Size = new Size(46, 44);
            btn0.TabIndex = 0;
            btn0.Text = "0";
            btn0.UseVisualStyleBackColor = false;
            btn0.Click += Load_Key;
            // 
            // btnPoint
            // 
            btnPoint.BackColor = Color.PaleTurquoise;
            btnPoint.Font = new Font("Monospac821 BT", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPoint.Location = new Point(73, 297);
            btnPoint.Name = "btnPoint";
            btnPoint.Size = new Size(46, 44);
            btnPoint.TabIndex = 1;
            btnPoint.Text = ".";
            btnPoint.UseVisualStyleBackColor = false;
            btnPoint.Click += Load_Key;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.PaleTurquoise;
            btnAdd.Font = new Font("Monospac821 BT", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAdd.Location = new Point(132, 296);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(46, 44);
            btnAdd.TabIndex = 2;
            btnAdd.Text = "+";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += Operator;
            // 
            // btnEqual
            // 
            btnEqual.BackColor = Color.OldLace;
            btnEqual.Font = new Font("Monospac821 BT", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEqual.Location = new Point(191, 296);
            btnEqual.Name = "btnEqual";
            btnEqual.Size = new Size(46, 44);
            btnEqual.TabIndex = 3;
            btnEqual.Text = "=";
            btnEqual.UseVisualStyleBackColor = false;
            btnEqual.Click += btnEqual_Click;
            // 
            // btn1
            // 
            btn1.BackColor = Color.PaleTurquoise;
            btn1.Font = new Font("Monospac821 BT", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn1.Location = new Point(14, 247);
            btn1.Name = "btn1";
            btn1.Size = new Size(46, 44);
            btn1.TabIndex = 4;
            btn1.Text = "1";
            btn1.UseVisualStyleBackColor = false;
            btn1.Click += Load_Key;
            // 
            // btn2
            // 
            btn2.BackColor = Color.PaleTurquoise;
            btn2.Font = new Font("Monospac821 BT", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn2.Location = new Point(73, 247);
            btn2.Name = "btn2";
            btn2.Size = new Size(46, 44);
            btn2.TabIndex = 5;
            btn2.Text = "2";
            btn2.UseVisualStyleBackColor = false;
            btn2.Click += Load_Key;
            // 
            // btn3
            // 
            btn3.BackColor = Color.PaleTurquoise;
            btn3.Font = new Font("Monospac821 BT", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn3.Location = new Point(132, 247);
            btn3.Name = "btn3";
            btn3.Size = new Size(46, 44);
            btn3.TabIndex = 6;
            btn3.Text = "3";
            btn3.UseVisualStyleBackColor = false;
            btn3.Click += Load_Key;
            // 
            // btnSubtract
            // 
            btnSubtract.BackColor = Color.OldLace;
            btnSubtract.Font = new Font("Monospac821 BT", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSubtract.Location = new Point(191, 247);
            btnSubtract.Name = "btnSubtract";
            btnSubtract.Size = new Size(46, 44);
            btnSubtract.TabIndex = 7;
            btnSubtract.Text = "-";
            btnSubtract.UseVisualStyleBackColor = false;
            btnSubtract.Click += Operator;
            // 
            // btn4
            // 
            btn4.BackColor = Color.PaleTurquoise;
            btn4.Font = new Font("Monospac821 BT", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn4.Location = new Point(14, 197);
            btn4.Name = "btn4";
            btn4.Size = new Size(46, 44);
            btn4.TabIndex = 8;
            btn4.Text = "4";
            btn4.UseVisualStyleBackColor = false;
            btn4.Click += Load_Key;
            // 
            // btn5
            // 
            btn5.BackColor = Color.PaleTurquoise;
            btn5.Font = new Font("Monospac821 BT", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn5.Location = new Point(73, 197);
            btn5.Name = "btn5";
            btn5.Size = new Size(46, 44);
            btn5.TabIndex = 9;
            btn5.Text = "5";
            btn5.UseVisualStyleBackColor = false;
            btn5.Click += Load_Key;
            // 
            // btn6
            // 
            btn6.BackColor = Color.PaleTurquoise;
            btn6.Font = new Font("Monospac821 BT", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn6.Location = new Point(132, 197);
            btn6.Name = "btn6";
            btn6.Size = new Size(46, 44);
            btn6.TabIndex = 10;
            btn6.Text = "6";
            btn6.UseVisualStyleBackColor = false;
            btn6.Click += Load_Key;
            // 
            // btnDivide
            // 
            btnDivide.BackColor = Color.OldLace;
            btnDivide.Font = new Font("Monospac821 BT", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDivide.Location = new Point(191, 197);
            btnDivide.Name = "btnDivide";
            btnDivide.Size = new Size(46, 44);
            btnDivide.TabIndex = 11;
            btnDivide.Text = "/";
            btnDivide.UseVisualStyleBackColor = false;
            btnDivide.Click += Operator;
            // 
            // btn7
            // 
            btn7.BackColor = Color.PaleTurquoise;
            btn7.Font = new Font("Monospac821 BT", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn7.Location = new Point(14, 147);
            btn7.Name = "btn7";
            btn7.Size = new Size(46, 44);
            btn7.TabIndex = 12;
            btn7.Text = "7";
            btn7.UseVisualStyleBackColor = false;
            btn7.Click += Load_Key;
            // 
            // btn8
            // 
            btn8.BackColor = Color.PaleTurquoise;
            btn8.Font = new Font("Monospac821 BT", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn8.Location = new Point(73, 147);
            btn8.Name = "btn8";
            btn8.Size = new Size(46, 44);
            btn8.TabIndex = 13;
            btn8.Text = "8";
            btn8.UseVisualStyleBackColor = false;
            btn8.Click += Load_Key;
            // 
            // btn9
            // 
            btn9.BackColor = Color.PaleTurquoise;
            btn9.Font = new Font("Monospac821 BT", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn9.Location = new Point(132, 147);
            btn9.Name = "btn9";
            btn9.Size = new Size(46, 44);
            btn9.TabIndex = 14;
            btn9.Text = "9";
            btn9.UseVisualStyleBackColor = false;
            btn9.Click += Load_Key;
            // 
            // btnMulitply
            // 
            btnMulitply.BackColor = Color.OldLace;
            btnMulitply.Font = new Font("Monospac821 BT", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMulitply.Location = new Point(191, 147);
            btnMulitply.Name = "btnMulitply";
            btnMulitply.Size = new Size(46, 44);
            btnMulitply.TabIndex = 15;
            btnMulitply.Text = "*";
            btnMulitply.UseVisualStyleBackColor = false;
            btnMulitply.Click += Operator;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.LightBlue;
            btnClear.Font = new Font("Monospac821 BT", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClear.Location = new Point(73, 97);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(46, 44);
            btnClear.TabIndex = 16;
            btnClear.Text = "CE";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.SkyBlue;
            btnDelete.Font = new Font("Monospac821 BT", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDelete.Location = new Point(132, 97);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(46, 44);
            btnDelete.TabIndex = 17;
            btnDelete.Text = "C";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnErase
            // 
            btnErase.BackColor = Color.SkyBlue;
            btnErase.Font = new Font("Monospac821 BT", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnErase.Location = new Point(191, 97);
            btnErase.Name = "btnErase";
            btnErase.Size = new Size(46, 44);
            btnErase.TabIndex = 18;
            btnErase.Text = "⌫";
            btnErase.UseVisualStyleBackColor = false;
            btnErase.Click += btnErase_Click;
            // 
            // txtDisplay
            // 
            txtDisplay.BackColor = Color.Azure;
            txtDisplay.Location = new Point(11, 53);
            txtDisplay.Multiline = true;
            txtDisplay.Name = "txtDisplay";
            txtDisplay.Size = new Size(226, 38);
            txtDisplay.TabIndex = 19;
            // 
            // btnSettings
            // 
            btnSettings.Font = new Font("Monospac821 BT", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSettings.Location = new Point(212, 0);
            btnSettings.Name = "btnSettings";
            btnSettings.Size = new Size(25, 26);
            btnSettings.TabIndex = 20;
            btnSettings.Text = "☰";
            btnSettings.UseVisualStyleBackColor = true;
            btnSettings.Click += btnSettings_Click;
            // 
            // txtHistory
            // 
            txtHistory.Location = new Point(243, 42);
            txtHistory.Multiline = true;
            txtHistory.Name = "txtHistory";
            txtHistory.Size = new Size(101, 298);
            txtHistory.TabIndex = 21;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Monospac821 BT", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(243, 17);
            label1.Name = "label1";
            label1.Size = new Size(79, 19);
            label1.TabIndex = 22;
            label1.Text = "History";
            label1.Click += label1_Click;
            // 
            // txtEquation
            // 
            txtEquation.BackColor = Color.PaleTurquoise;
            txtEquation.Location = new Point(11, 32);
            txtEquation.Multiline = true;
            txtEquation.Name = "txtEquation";
            txtEquation.Size = new Size(226, 22);
            txtEquation.TabIndex = 23;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LavenderBlush;
            ClientSize = new Size(355, 352);
            Controls.Add(txtEquation);
            Controls.Add(label1);
            Controls.Add(txtHistory);
            Controls.Add(btnSettings);
            Controls.Add(txtDisplay);
            Controls.Add(btnErase);
            Controls.Add(btnDelete);
            Controls.Add(btnClear);
            Controls.Add(btnMulitply);
            Controls.Add(btn9);
            Controls.Add(btn8);
            Controls.Add(btn7);
            Controls.Add(btnDivide);
            Controls.Add(btn6);
            Controls.Add(btn5);
            Controls.Add(btn4);
            Controls.Add(btnSubtract);
            Controls.Add(btn3);
            Controls.Add(btn2);
            Controls.Add(btn1);
            Controls.Add(btnEqual);
            Controls.Add(btnAdd);
            Controls.Add(btnPoint);
            Controls.Add(btn0);
            Name = "Form1";
            Text = "CALCULATOR";
            Load += Form1_Load_1;
            Click += Load_Key;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btn0;
        private Button btnPoint;
        private Button btnAdd;
        private Button btnEqual;
        private Button btn1;
        private Button btn2;
        private Button btn3;
        private Button btnSubtract;
        private Button btn4;
        private Button btn5;
        private Button btn6;
        private Button btnDivide;
        private Button btn7;
        private Button btn8;
        private Button btn9;
        private Button btnMulitply;
        private Button btnClear;
        private Button btnDelete;
        private Button btnErase;
        private TextBox txtDisplay;
        private Button btnSettings;
        private TextBox txtHistory;
        private Label label1;
        private TextBox txtEquation;
    }
}
