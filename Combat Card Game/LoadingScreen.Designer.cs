namespace Combat_Card_Game
{
    partial class LoadingScreen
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
            this.LRole = new System.Windows.Forms.Label();
            this.LIPHost = new System.Windows.Forms.Label();
            this.BCancel = new System.Windows.Forms.Button();
            this.LPortHote = new System.Windows.Forms.Label();
            this.TbIPClient = new System.Windows.Forms.TextBox();
            this.BConnect = new System.Windows.Forms.Button();
            this.LIPClient = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // LRole
            // 
            this.LRole.AutoSize = true;
            this.LRole.Font = new System.Drawing.Font("Microsoft Sans Serif", 50F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LRole.Location = new System.Drawing.Point(852, 24);
            this.LRole.Name = "LRole";
            this.LRole.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.LRole.Size = new System.Drawing.Size(214, 76);
            this.LRole.TabIndex = 0;
            this.LRole.Text = "ROLE";
            // 
            // LIPHost
            // 
            this.LIPHost.AutoSize = true;
            this.LIPHost.Enabled = false;
            this.LIPHost.Font = new System.Drawing.Font("Microsoft Sans Serif", 25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LIPHost.Location = new System.Drawing.Point(707, 573);
            this.LIPHost.Name = "LIPHost";
            this.LIPHost.Size = new System.Drawing.Size(154, 39);
            this.LIPHost.TabIndex = 1;
            this.LIPHost.Text = "IP HOTE";
            this.LIPHost.Visible = false;
            // 
            // BCancel
            // 
            this.BCancel.AutoSize = true;
            this.BCancel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 30F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BCancel.Location = new System.Drawing.Point(860, 806);
            this.BCancel.Name = "BCancel";
            this.BCancel.Size = new System.Drawing.Size(193, 56);
            this.BCancel.TabIndex = 2;
            this.BCancel.Text = "CANCEL";
            this.BCancel.UseVisualStyleBackColor = true;
            this.BCancel.Click += new System.EventHandler(this.BCancel_Click);
            // 
            // LPortHote
            // 
            this.LPortHote.AutoSize = true;
            this.LPortHote.Enabled = false;
            this.LPortHote.Font = new System.Drawing.Font("Microsoft Sans Serif", 25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LPortHote.Location = new System.Drawing.Point(707, 624);
            this.LPortHote.Name = "LPortHote";
            this.LPortHote.Size = new System.Drawing.Size(216, 39);
            this.LPortHote.TabIndex = 3;
            this.LPortHote.Text = "PORT HOTE";
            this.LPortHote.Visible = false;
            // 
            // TbIPClient
            // 
            this.TbIPClient.Enabled = false;
            this.TbIPClient.Font = new System.Drawing.Font("Microsoft Sans Serif", 25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TbIPClient.Location = new System.Drawing.Point(705, 624);
            this.TbIPClient.Name = "TbIPClient";
            this.TbIPClient.Size = new System.Drawing.Size(364, 45);
            this.TbIPClient.TabIndex = 4;
            this.TbIPClient.Visible = false;
            // 
            // BConnect
            // 
            this.BConnect.AutoSize = true;
            this.BConnect.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BConnect.Enabled = false;
            this.BConnect.Font = new System.Drawing.Font("Microsoft Sans Serif", 30F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BConnect.Location = new System.Drawing.Point(841, 744);
            this.BConnect.Name = "BConnect";
            this.BConnect.Size = new System.Drawing.Size(228, 56);
            this.BConnect.TabIndex = 5;
            this.BConnect.Text = "CONNECT";
            this.BConnect.UseVisualStyleBackColor = true;
            this.BConnect.Visible = false;
            this.BConnect.Click += new System.EventHandler(this.BConnect_Click);
            // 
            // LIPClient
            // 
            this.LIPClient.AutoSize = true;
            this.LIPClient.Enabled = false;
            this.LIPClient.Font = new System.Drawing.Font("Microsoft Sans Serif", 25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LIPClient.Location = new System.Drawing.Point(707, 573);
            this.LIPClient.Name = "LIPClient";
            this.LIPClient.Size = new System.Drawing.Size(225, 39);
            this.LIPClient.TabIndex = 6;
            this.LIPClient.Text = "IP DE l\'HOTE";
            this.LIPClient.Visible = false;
            // 
            // LoadingScreen
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::Combat_Card_Game.Properties.Resources.Accueil_LoadingScreen;
            this.ClientSize = new System.Drawing.Size(1904, 1041);
            this.Controls.Add(this.BConnect);
            this.Controls.Add(this.BCancel);
            this.Controls.Add(this.LRole);
            this.Controls.Add(this.TbIPClient);
            this.Controls.Add(this.LPortHote);
            this.Controls.Add(this.LIPHost);
            this.Controls.Add(this.LIPClient);
            this.Name = "LoadingScreen";
            this.Text = "LoadingScreen";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label LRole;
        private System.Windows.Forms.Label LIPHost;
        private System.Windows.Forms.Button BCancel;
        private System.Windows.Forms.Label LPortHote;
        private System.Windows.Forms.TextBox TbIPClient;
        private System.Windows.Forms.Button BConnect;
        private System.Windows.Forms.Label LIPClient;
    }
}