namespace Puzzle
{
    partial class MenuForm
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
            numM = new NumericUpDown();
            numN = new NumericUpDown();
            btnStart = new Button();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)numM).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numN).BeginInit();
            SuspendLayout();
            // 
            // numM
            // 
            numM.Location = new Point(205, 32);
            numM.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            numM.Minimum = new decimal(new int[] { 2, 0, 0, 0 });
            numM.Name = "numM";
            numM.Size = new Size(120, 23);
            numM.TabIndex = 0;
            numM.Value = new decimal(new int[] { 2, 0, 0, 0 });
            // 
            // numN
            // 
            numN.Location = new Point(66, 32);
            numN.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            numN.Minimum = new decimal(new int[] { 2, 0, 0, 0 });
            numN.Name = "numN";
            numN.Size = new Size(120, 23);
            numN.TabIndex = 1;
            numN.Value = new decimal(new int[] { 2, 0, 0, 0 });
            // 
            // btnStart
            // 
            btnStart.BackColor = SystemColors.Control;
            btnStart.Location = new Point(122, 75);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(140, 33);
            btnStart.TabIndex = 2;
            btnStart.Text = "Play";
            btnStart.UseVisualStyleBackColor = false;
            btnStart.Click += btnStart_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Impact", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label1.ForeColor = SystemColors.ActiveCaptionText;
            label1.ImageAlign = ContentAlignment.MiddleRight;
            label1.Location = new Point(122, 9);
            label1.Name = "label1";
            label1.Size = new Size(146, 20);
            label1.TabIndex = 3;
            label1.Text = "Select the puzzle size";
            label1.Click += label1_Click;
            // 
            // MenuForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(389, 120);
            Controls.Add(label1);
            Controls.Add(btnStart);
            Controls.Add(numN);
            Controls.Add(numM);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Name = "MenuForm";
            Text = "Pazzle Game";
            Load += MenuForm_Load;
            ((System.ComponentModel.ISupportInitialize)numM).EndInit();
            ((System.ComponentModel.ISupportInitialize)numN).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private NumericUpDown numM;
        private NumericUpDown numN;
        private Button btnStart;
        private Label label1;
    }
}