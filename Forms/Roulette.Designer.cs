namespace Projekt.Forms
{
    partial class Roulette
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
            this.buttonSpin = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.rouletteField = new System.Windows.Forms.ComboBox();
            this.bet = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            this.rouletteDispaly = new System.Windows.Forms.Label();
            this.labelResult = new System.Windows.Forms.Label();
            this.lastResult = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.bet)).BeginInit();
            this.SuspendLayout();
            // 
            // buttonSpin
            // 
            this.buttonSpin.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonSpin.Location = new System.Drawing.Point(332, 382);
            this.buttonSpin.Name = "buttonSpin";
            this.buttonSpin.Size = new System.Drawing.Size(134, 56);
            this.buttonSpin.TabIndex = 0;
            this.buttonSpin.Text = "Zakręć";
            this.buttonSpin.UseVisualStyleBackColor = true;
            this.buttonSpin.Click += new System.EventHandler(this.buttonSpin_Click);
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(52, 16);
            this.label1.TabIndex = 2;
            this.label1.Text = "Zakład";
            // 
            // rouletteField
            // 
            this.rouletteField.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.rouletteField.FormattingEnabled = true;
            this.rouletteField.Items.AddRange(new object[] {
            "red",
            "black",
            "green"});
            this.rouletteField.Location = new System.Drawing.Point(257, 5);
            this.rouletteField.Name = "rouletteField";
            this.rouletteField.Size = new System.Drawing.Size(121, 24);
            this.rouletteField.TabIndex = 3;
            // 
            // bet
            // 
            this.bet.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.bet.Location = new System.Drawing.Point(70, 7);
            this.bet.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.bet.Name = "bet";
            this.bet.Size = new System.Drawing.Size(120, 22);
            this.bet.TabIndex = 4;
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(196, 9);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(55, 16);
            this.label2.TabIndex = 5;
            this.label2.Text = "Pozycja";
            // 
            // rouletteDispaly
            // 
            this.rouletteDispaly.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.rouletteDispaly.AutoSize = true;
            this.rouletteDispaly.Font = new System.Drawing.Font("Microsoft Sans Serif", 40F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.rouletteDispaly.Location = new System.Drawing.Point(378, 187);
            this.rouletteDispaly.Name = "rouletteDispaly";
            this.rouletteDispaly.Size = new System.Drawing.Size(0, 76);
            this.rouletteDispaly.TabIndex = 6;
            this.rouletteDispaly.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelResult
            // 
            this.labelResult.AutoSize = true;
            this.labelResult.Location = new System.Drawing.Point(329, 343);
            this.labelResult.Name = "labelResult";
            this.labelResult.Size = new System.Drawing.Size(47, 16);
            this.labelResult.TabIndex = 7;
            this.labelResult.Text = "Wynik:";
            // 
            // lastResult
            // 
            this.lastResult.AutoSize = true;
            this.lastResult.Location = new System.Drawing.Point(332, 97);
            this.lastResult.Name = "lastResult";
            this.lastResult.Size = new System.Drawing.Size(125, 16);
            this.lastResult.TabIndex = 8;
            this.lastResult.Text = "Ostatni wynik ruletki:";
            // 
            // Roulette
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lastResult);
            this.Controls.Add(this.labelResult);
            this.Controls.Add(this.rouletteDispaly);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.bet);
            this.Controls.Add(this.rouletteField);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.buttonSpin);
            this.Name = "Roulette";
            this.Text = "Roulette";
            ((System.ComponentModel.ISupportInitialize)(this.bet)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button buttonSpin;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox rouletteField;
        private System.Windows.Forms.NumericUpDown bet;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label rouletteDispaly;
        private System.Windows.Forms.Label labelResult;
        private System.Windows.Forms.Label lastResult;
    }
}