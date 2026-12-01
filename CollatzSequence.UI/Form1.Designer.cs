namespace CollatzSequence.UI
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
            textBoxInput = new TextBox();
            buttonCalculate = new Button();
            buttonClear = new Button();
            textBoxResultOdd = new TextBox();
            textBoxResultEven = new TextBox();
            textBoxResultMax = new TextBox();
            labelInput = new Label();
            labelResultOdd = new Label();
            labelResultEven = new Label();
            labelResultMax = new Label();
            labelResults = new Label();
            SuspendLayout();
            // 
            // textBoxInput
            // 
            textBoxInput.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            textBoxInput.Location = new Point(31, 66);
            textBoxInput.Multiline = true;
            textBoxInput.Name = "textBoxInput";
            textBoxInput.ScrollBars = ScrollBars.Vertical;
            textBoxInput.Size = new Size(745, 160);
            textBoxInput.TabIndex = 0;
            // 
            // buttonCalculate
            // 
            buttonCalculate.Location = new Point(31, 232);
            buttonCalculate.Name = "buttonCalculate";
            buttonCalculate.Size = new Size(322, 56);
            buttonCalculate.TabIndex = 1;
            buttonCalculate.Text = "Calculate";
            buttonCalculate.UseVisualStyleBackColor = true;
            buttonCalculate.Click += buttonCalculate_Click;
            // 
            // buttonClear
            // 
            buttonClear.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonClear.Location = new Point(465, 232);
            buttonClear.Name = "buttonClear";
            buttonClear.Size = new Size(311, 56);
            buttonClear.TabIndex = 2;
            buttonClear.Text = "Clear";
            buttonClear.UseVisualStyleBackColor = true;
            buttonClear.Click += buttonClear_Click;
            // 
            // textBoxResultOdd
            // 
            textBoxResultOdd.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            textBoxResultOdd.Location = new Point(307, 366);
            textBoxResultOdd.Name = "textBoxResultOdd";
            textBoxResultOdd.ReadOnly = true;
            textBoxResultOdd.Size = new Size(469, 35);
            textBoxResultOdd.TabIndex = 3;
            // 
            // textBoxResultEven
            // 
            textBoxResultEven.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            textBoxResultEven.Location = new Point(307, 407);
            textBoxResultEven.Name = "textBoxResultEven";
            textBoxResultEven.ReadOnly = true;
            textBoxResultEven.Size = new Size(469, 35);
            textBoxResultEven.TabIndex = 4;
            // 
            // textBoxResultMax
            // 
            textBoxResultMax.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            textBoxResultMax.Location = new Point(307, 451);
            textBoxResultMax.Multiline = true;
            textBoxResultMax.Name = "textBoxResultMax";
            textBoxResultMax.ReadOnly = true;
            textBoxResultMax.ScrollBars = ScrollBars.Vertical;
            textBoxResultMax.Size = new Size(469, 163);
            textBoxResultMax.TabIndex = 5;
            // 
            // labelInput
            // 
            labelInput.AutoSize = true;
            labelInput.Location = new Point(31, 21);
            labelInput.Name = "labelInput";
            labelInput.Size = new Size(92, 30);
            labelInput.TabIndex = 6;
            labelInput.Text = "Input (n)";
            // 
            // labelResultOdd
            // 
            labelResultOdd.AutoSize = true;
            labelResultOdd.Location = new Point(31, 369);
            labelResultOdd.Name = "labelResultOdd";
            labelResultOdd.Size = new Size(270, 30);
            labelResultOdd.TabIndex = 7;
            labelResultOdd.Text = "Number of 3k+1 operations";
            // 
            // labelResultEven
            // 
            labelResultEven.AutoSize = true;
            labelResultEven.Location = new Point(31, 410);
            labelResultEven.Name = "labelResultEven";
            labelResultEven.Size = new Size(245, 30);
            labelResultEven.TabIndex = 8;
            labelResultEven.Text = "Number of 2k operations";
            // 
            // labelResultMax
            // 
            labelResultMax.AutoSize = true;
            labelResultMax.Location = new Point(31, 454);
            labelResultMax.Name = "labelResultMax";
            labelResultMax.Size = new Size(189, 30);
            labelResultMax.TabIndex = 9;
            labelResultMax.Text = "Maximum member";
            // 
            // labelResults
            // 
            labelResults.AutoSize = true;
            labelResults.Location = new Point(31, 320);
            labelResults.Name = "labelResults";
            labelResults.Size = new Size(79, 30);
            labelResults.TabIndex = 10;
            labelResults.Text = "Output";
            // 
            // Form1
            // 
            AcceptButton = buttonCalculate;
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 626);
            Controls.Add(labelResults);
            Controls.Add(labelResultMax);
            Controls.Add(labelResultEven);
            Controls.Add(labelResultOdd);
            Controls.Add(labelInput);
            Controls.Add(textBoxResultMax);
            Controls.Add(textBoxResultEven);
            Controls.Add(textBoxResultOdd);
            Controls.Add(buttonClear);
            Controls.Add(buttonCalculate);
            Controls.Add(textBoxInput);
            Name = "Form1";
            Text = "Collatz Sequence";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBoxInput;
        private Button buttonCalculate;
        private Button buttonClear;
        private TextBox textBoxResultOdd;
        private TextBox textBoxResultEven;
        private TextBox textBoxResultMax;
        private Label labelInput;
        private Label labelResultOdd;
        private Label labelResultEven;
        private Label labelResultMax;
        private Label labelResults;
    }
}
