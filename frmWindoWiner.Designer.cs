namespace Tic_Tac_Toe_Game
{
    partial class frmWindoWiner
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
            this.lblWinerPage = new System.Windows.Forms.Label();
            this.lblWinerPlayer = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblWinerPage
            // 
            this.lblWinerPage.AutoSize = true;
            this.lblWinerPage.BackColor = System.Drawing.Color.Transparent;
            this.lblWinerPage.Font = new System.Drawing.Font("Arial Rounded MT Bold", 48F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWinerPage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(102)))), ((int)(((byte)(178)))), ((int)(((byte)(211)))));
            this.lblWinerPage.Location = new System.Drawing.Point(389, 460);
            this.lblWinerPage.Name = "lblWinerPage";
            this.lblWinerPage.Size = new System.Drawing.Size(418, 75);
            this.lblWinerPage.TabIndex = 3;
            this.lblWinerPage.Text = "The Winer Is";
            // 
            // lblWinerPlayer
            // 
            this.lblWinerPlayer.AutoSize = true;
            this.lblWinerPlayer.BackColor = System.Drawing.Color.Transparent;
            this.lblWinerPlayer.Font = new System.Drawing.Font("Arial Rounded MT Bold", 26.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWinerPlayer.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(183)))), ((int)(((byte)(62)))));
            this.lblWinerPlayer.Location = new System.Drawing.Point(524, 564);
            this.lblWinerPlayer.Name = "lblWinerPlayer";
            this.lblWinerPlayer.Size = new System.Drawing.Size(125, 40);
            this.lblWinerPlayer.TabIndex = 4;
            this.lblWinerPlayer.Text = "Player";
            // 
            // frmWindoWiner
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::Tic_Tac_Toe_Game.Properties.Resources.Backgroud_windowwineer;
            this.ClientSize = new System.Drawing.Size(1184, 907);
            this.Controls.Add(this.lblWinerPlayer);
            this.Controls.Add(this.lblWinerPage);
            this.ImeMode = System.Windows.Forms.ImeMode.Hiragana;
            this.Name = "frmWindoWiner";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmWindoWiner";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblWinerPage;
        private System.Windows.Forms.Label lblWinerPlayer;
    }
}