namespace WinFormsApp1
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
            OlympicBox = new GroupBox();
            label3 = new Label();
            label2 = new Label();
            GoldMedalsBox = new TextBox();
            RankBox = new TextBox();
            MedalsBox = new TextBox();
            AthletesBox = new TextBox();
            CountryBox = new TextBox();
            ResultBox = new TextBox();
            label1 = new Label();
            label4 = new Label();
            label5 = new Label();
            AddButton = new Button();
            OlympicBox.SuspendLayout();
            SuspendLayout();
            // 
            // OlympicBox
            // 
            OlympicBox.Controls.Add(AddButton);
            OlympicBox.Controls.Add(label5);
            OlympicBox.Controls.Add(label4);
            OlympicBox.Controls.Add(label1);
            OlympicBox.Controls.Add(label3);
            OlympicBox.Controls.Add(label2);
            OlympicBox.Controls.Add(GoldMedalsBox);
            OlympicBox.Controls.Add(RankBox);
            OlympicBox.Controls.Add(MedalsBox);
            OlympicBox.Controls.Add(AthletesBox);
            OlympicBox.Controls.Add(CountryBox);
            OlympicBox.Location = new Point(59, 22);
            OlympicBox.Name = "OlympicBox";
            OlympicBox.Size = new Size(339, 268);
            OlympicBox.TabIndex = 0;
            OlympicBox.TabStop = false;
            OlympicBox.Text = "Olympic Info";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(16, 101);
            label3.Name = "label3";
            label3.Size = new Size(45, 15);
            label3.TabIndex = 7;
            label3.Text = "Medals";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(16, 72);
            label2.Name = "label2";
            label2.Size = new Size(50, 15);
            label2.TabIndex = 6;
            label2.Text = "Athletes";
            // 
            // GoldMedalsBox
            // 
            GoldMedalsBox.Location = new Point(216, 151);
            GoldMedalsBox.Name = "GoldMedalsBox";
            GoldMedalsBox.Size = new Size(100, 23);
            GoldMedalsBox.TabIndex = 4;
            // 
            // RankBox
            // 
            RankBox.Location = new Point(216, 122);
            RankBox.Name = "RankBox";
            RankBox.Size = new Size(100, 23);
            RankBox.TabIndex = 3;
            // 
            // MedalsBox
            // 
            MedalsBox.Location = new Point(216, 93);
            MedalsBox.Name = "MedalsBox";
            MedalsBox.Size = new Size(100, 23);
            MedalsBox.TabIndex = 2;
            // 
            // AthletesBox
            // 
            AthletesBox.Location = new Point(216, 64);
            AthletesBox.Name = "AthletesBox";
            AthletesBox.Size = new Size(100, 23);
            AthletesBox.TabIndex = 1;
            // 
            // CountryBox
            // 
            CountryBox.Location = new Point(216, 35);
            CountryBox.Name = "CountryBox";
            CountryBox.Size = new Size(100, 23);
            CountryBox.TabIndex = 0;
            // 
            // ResultBox
            // 
            ResultBox.Location = new Point(404, 32);
            ResultBox.Multiline = true;
            ResultBox.Name = "ResultBox";
            ResultBox.Size = new Size(301, 258);
            ResultBox.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(16, 43);
            label1.Name = "label1";
            label1.Size = new Size(50, 15);
            label1.TabIndex = 8;
            label1.Text = "Country";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(16, 130);
            label4.Name = "label4";
            label4.Size = new Size(33, 15);
            label4.TabIndex = 9;
            label4.Text = "Rank";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(16, 159);
            label5.Name = "label5";
            label5.Size = new Size(73, 15);
            label5.TabIndex = 10;
            label5.Text = "Gold Medals";
            // 
            // AddButton
            // 
            AddButton.Location = new Point(16, 215);
            AddButton.Name = "AddButton";
            AddButton.Size = new Size(300, 27);
            AddButton.TabIndex = 11;
            AddButton.Text = "Add";
            AddButton.UseVisualStyleBackColor = true;
            AddButton.Click += AddButton_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(ResultBox);
            Controls.Add(OlympicBox);
            Name = "Form1";
            Text = "Form1";
            OlympicBox.ResumeLayout(false);
            OlympicBox.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox OlympicBox;
        private Label label3;
        private Label label2;
        private TextBox GoldMedalsBox;
        private TextBox RankBox;
        private TextBox MedalsBox;
        private TextBox AthletesBox;
        private TextBox CountryBox;
        private TextBox ResultBox;
        private Button AddButton;
        private Label label5;
        private Label label4;
        private Label label1;
    }
}
