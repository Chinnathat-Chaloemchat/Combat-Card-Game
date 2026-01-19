
namespace Combat_Card_Game
{
    partial class Menu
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
            this.BNewGame = new System.Windows.Forms.Button();
            this.BContinue = new System.Windows.Forms.Button();
            this.BExit = new System.Windows.Forms.Button();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.LSolo = new System.Windows.Forms.Label();
            this.LMultiplayer = new System.Windows.Forms.Label();
            this.BHote = new System.Windows.Forms.Button();
            this.BClient = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // BNewGame
            // 
            this.BNewGame.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BNewGame.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.BNewGame.Font = new System.Drawing.Font("Microsoft Sans Serif", 30F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BNewGame.Location = new System.Drawing.Point(660, 639);
            this.BNewGame.Name = "BNewGame";
            this.BNewGame.Size = new System.Drawing.Size(331, 74);
            this.BNewGame.TabIndex = 0;
            this.BNewGame.Text = "NEW GAME";
            this.BNewGame.UseVisualStyleBackColor = true;
            this.BNewGame.Click += new System.EventHandler(this.BNewGame_Click);
            // 
            // BContinue
            // 
            this.BContinue.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BContinue.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.BContinue.Font = new System.Drawing.Font("Microsoft Sans Serif", 30F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BContinue.Location = new System.Drawing.Point(660, 719);
            this.BContinue.Name = "BContinue";
            this.BContinue.Size = new System.Drawing.Size(331, 74);
            this.BContinue.TabIndex = 1;
            this.BContinue.Text = "CONTINUE";
            this.BContinue.UseVisualStyleBackColor = true;
            this.BContinue.Click += new System.EventHandler(this.BContinue_Click);
            // 
            // BExit
            // 
            this.BExit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BExit.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.BExit.Font = new System.Drawing.Font("Microsoft Sans Serif", 30F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BExit.Location = new System.Drawing.Point(819, 822);
            this.BExit.Name = "BExit";
            this.BExit.Size = new System.Drawing.Size(331, 74);
            this.BExit.TabIndex = 2;
            this.BExit.Text = "EXIT";
            this.BExit.UseVisualStyleBackColor = true;
            this.BExit.Click += new System.EventHandler(this.BExit_Click);
            // 
            // LSolo
            // 
            this.LSolo.AutoSize = true;
            this.LSolo.Font = new System.Drawing.Font("Microsoft Sans Serif", 25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LSolo.Location = new System.Drawing.Point(778, 582);
            this.LSolo.Name = "LSolo";
            this.LSolo.Size = new System.Drawing.Size(111, 39);
            this.LSolo.TabIndex = 3;
            this.LSolo.Text = "SOLO";
            // 
            // LMultiplayer
            // 
            this.LMultiplayer.AutoSize = true;
            this.LMultiplayer.Font = new System.Drawing.Font("Microsoft Sans Serif", 25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LMultiplayer.Location = new System.Drawing.Point(1038, 582);
            this.LMultiplayer.Name = "LMultiplayer";
            this.LMultiplayer.Size = new System.Drawing.Size(255, 39);
            this.LMultiplayer.TabIndex = 4;
            this.LMultiplayer.Text = "MULTIPLAYER";
            // 
            // BHote
            // 
            this.BHote.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BHote.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.BHote.Font = new System.Drawing.Font("Microsoft Sans Serif", 30F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BHote.Location = new System.Drawing.Point(997, 639);
            this.BHote.Name = "BHote";
            this.BHote.Size = new System.Drawing.Size(331, 74);
            this.BHote.TabIndex = 5;
            this.BHote.Text = "HOTE";
            this.BHote.UseVisualStyleBackColor = true;
            this.BHote.Click += new System.EventHandler(this.BHote_Click);
            // 
            // BClient
            // 
            this.BClient.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BClient.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.BClient.Font = new System.Drawing.Font("Microsoft Sans Serif", 30F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BClient.Location = new System.Drawing.Point(997, 719);
            this.BClient.Name = "BClient";
            this.BClient.Size = new System.Drawing.Size(331, 74);
            this.BClient.TabIndex = 6;
            this.BClient.Text = "CLIENT";
            this.BClient.UseVisualStyleBackColor = true;
            this.BClient.Click += new System.EventHandler(this.BClient_Click);
            // 
            // Menu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::Combat_Card_Game.Properties.Resources.Acceuil_Screen;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1904, 1041);
            this.Controls.Add(this.BClient);
            this.Controls.Add(this.BHote);
            this.Controls.Add(this.LMultiplayer);
            this.Controls.Add(this.LSolo);
            this.Controls.Add(this.BExit);
            this.Controls.Add(this.BContinue);
            this.Controls.Add(this.BNewGame);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Menu";
            this.Text = "MENU";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button BNewGame;
        private System.Windows.Forms.Button BContinue;
        private System.Windows.Forms.Button BExit;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
        private System.Windows.Forms.Label LSolo;
        private System.Windows.Forms.Label LMultiplayer;
        private System.Windows.Forms.Button BHote;
        private System.Windows.Forms.Button BClient;
    }
}