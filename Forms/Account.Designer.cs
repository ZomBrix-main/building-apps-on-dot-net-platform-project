namespace Projekt.Forms
{
    partial class Account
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
            this.components = new System.ComponentModel.Container();
            this.User = new System.Windows.Forms.Label();
            this.balance = new System.Windows.Forms.Label();
            this.buttonAdd = new System.Windows.Forms.Button();
            this.bindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.refresh = new System.Windows.Forms.Button();
            this.labelWins = new System.Windows.Forms.Label();
            this.labelLosts = new System.Windows.Forms.Label();
            this.labelRatio = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource1)).BeginInit();
            this.SuspendLayout();
            // 
            // User
            // 
            this.User.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.User.AutoSize = true;
            this.User.Location = new System.Drawing.Point(322, 9);
            this.User.Name = "User";
            this.User.Size = new System.Drawing.Size(127, 16);
            this.User.TabIndex = 0;
            this.User.Text = "Balans Użytkownika";
            // 
            // balance
            // 
            this.balance.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.balance.AutoSize = true;
            this.balance.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.balance.Location = new System.Drawing.Point(347, 173);
            this.balance.Name = "balance";
            this.balance.Size = new System.Drawing.Size(0, 39);
            this.balance.TabIndex = 1;
            // 
            // buttonAdd
            // 
            this.buttonAdd.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonAdd.Location = new System.Drawing.Point(294, 362);
            this.buttonAdd.Name = "buttonAdd";
            this.buttonAdd.Size = new System.Drawing.Size(170, 76);
            this.buttonAdd.TabIndex = 2;
            this.buttonAdd.Text = "Dodaj balans";
            this.buttonAdd.UseVisualStyleBackColor = true;
            this.buttonAdd.Click += new System.EventHandler(this.buttonAdd_Click);
            // 
            // refresh
            // 
            this.refresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.refresh.Location = new System.Drawing.Point(713, 414);
            this.refresh.Name = "refresh";
            this.refresh.Size = new System.Drawing.Size(75, 23);
            this.refresh.TabIndex = 3;
            this.refresh.Text = "Odśwież";
            this.refresh.UseVisualStyleBackColor = true;
            this.refresh.Click += new System.EventHandler(this.refresh_Click);
            // 
            // labelWins
            // 
            this.labelWins.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.labelWins.AutoSize = true;
            this.labelWins.Location = new System.Drawing.Point(13, 92);
            this.labelWins.Name = "labelWins";
            this.labelWins.Size = new System.Drawing.Size(65, 16);
            this.labelWins.TabIndex = 4;
            this.labelWins.Text = "Wygrane:";
            this.labelWins.Click += new System.EventHandler(this.label1_Click);
            // 
            // labelLosts
            // 
            this.labelLosts.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.labelLosts.AutoSize = true;
            this.labelLosts.Location = new System.Drawing.Point(16, 112);
            this.labelLosts.Name = "labelLosts";
            this.labelLosts.Size = new System.Drawing.Size(72, 16);
            this.labelLosts.TabIndex = 5;
            this.labelLosts.Text = "Przegrane:";
            // 
            // labelRatio
            // 
            this.labelRatio.AutoSize = true;
            this.labelRatio.Location = new System.Drawing.Point(19, 132);
            this.labelRatio.Name = "labelRatio";
            this.labelRatio.Size = new System.Drawing.Size(56, 16);
            this.labelRatio.TabIndex = 6;
            this.labelRatio.Text = "Winrate:";
            this.labelRatio.Click += new System.EventHandler(this.labelRatio_Click);
            // 
            // Account
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.labelRatio);
            this.Controls.Add(this.labelLosts);
            this.Controls.Add(this.labelWins);
            this.Controls.Add(this.refresh);
            this.Controls.Add(this.buttonAdd);
            this.Controls.Add(this.balance);
            this.Controls.Add(this.User);
            this.Name = "Account";
            this.Text = "Account";
            this.Load += new System.EventHandler(this.Account_Load);
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.BindingSource bindingSource1;
        private System.Windows.Forms.Label User;
        private System.Windows.Forms.Label balance;
        private System.Windows.Forms.Button buttonAdd;
        private System.Windows.Forms.Button refresh;
        private System.Windows.Forms.Label labelWins;
        private System.Windows.Forms.Label labelLosts;
        private System.Windows.Forms.Label labelRatio;
    }
}