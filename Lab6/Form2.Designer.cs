namespace Lab6
{
    partial class Form2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelGrid;
        private System.Windows.Forms.Label labelTimer;
        private System.Windows.Forms.Label labelFound;
        private System.Windows.Forms.Button buttonClose;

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
            panelGrid = new Panel();
            labelTimer = new Label();
            labelFound = new Label();
            buttonClose = new Button();
            SuspendLayout();
            // 
            // panelGrid
            // 
            panelGrid.Location = new Point(12, 44);
            panelGrid.Name = "panelGrid";
            panelGrid.Size = new Size(560, 560);
            panelGrid.TabIndex = 0;
            // 
            // labelTimer
            // 
            labelTimer.AutoSize = true;
            labelTimer.Location = new Point(12, 15);
            labelTimer.Name = "labelTimer";
            labelTimer.Size = new Size(81, 20);
            labelTimer.TabIndex = 1;
            labelTimer.Text = "Czas: 00:00";
            // 
            // labelFound
            // 
            labelFound.AutoSize = true;
            labelFound.Location = new Point(140, 15);
            labelFound.Name = "labelFound";
            labelFound.Size = new Size(120, 20);
            labelFound.TabIndex = 2;
            labelFound.Text = "Znaleziono: 0 / 0";
            // 
            // buttonClose
            // 
            buttonClose.Location = new Point(497, 9);
            buttonClose.Name = "buttonClose";
            buttonClose.Size = new Size(75, 29);
            buttonClose.TabIndex = 3;
            buttonClose.Text = "Zamknij";
            buttonClose.UseVisualStyleBackColor = true;
            // 
            // Form2
            // 
            ClientSize = new Size(584, 621);
            Controls.Add(buttonClose);
            Controls.Add(labelFound);
            Controls.Add(labelTimer);
            Controls.Add(panelGrid);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Name = "Form2";
            Text = "Gra";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}