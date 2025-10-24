namespace assignment2Retry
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
            gameInfo_text = new GroupBox();
            num_lost_label = new Label();
            num_won_label = new Label();
            num_played_label = new Label();
            lost_label = new Label();
            won_label = new Label();
            played_label = new Label();
            prompt_label = new Label();
            guess_text = new TextBox();
            RollBtn = new Button();
            resetBtn = new Button();
            pbImage = new PictureBox();
            face_label = new Label();
            freq_label = new Label();
            percent_label = new Label();
            guessed_label = new Label();
            face1_label = new Label();
            face6_label = new Label();
            face5_label = new Label();
            face4_label = new Label();
            face3_label = new Label();
            face2_label = new Label();
            freq6_text = new Label();
            freq5_text = new Label();
            freq4_text = new Label();
            freq3_text = new Label();
            freq2_text = new Label();
            freq1_text = new Label();
            guess6_text = new Label();
            guess5_text = new Label();
            guess4_text = new Label();
            guess3_text = new Label();
            guess2_text = new Label();
            guess1_text = new Label();
            percent6_text = new Label();
            percent5_text = new Label();
            percent4_text = new Label();
            percent3_text = new Label();
            percent2_text = new Label();
            percent1_text = new Label();
            invalid_label = new Label();
            gameInfo_text.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbImage).BeginInit();
            SuspendLayout();
            // 
            // gameInfo_text
            // 
            gameInfo_text.Controls.Add(num_lost_label);
            gameInfo_text.Controls.Add(num_won_label);
            gameInfo_text.Controls.Add(num_played_label);
            gameInfo_text.Controls.Add(lost_label);
            gameInfo_text.Controls.Add(won_label);
            gameInfo_text.Controls.Add(played_label);
            gameInfo_text.Location = new Point(45, 28);
            gameInfo_text.Name = "gameInfo_text";
            gameInfo_text.Size = new Size(312, 202);
            gameInfo_text.TabIndex = 0;
            gameInfo_text.TabStop = false;
            gameInfo_text.Text = "Game Info";
            // 
            // num_lost_label
            // 
            num_lost_label.AutoSize = true;
            num_lost_label.Location = new Point(241, 134);
            num_lost_label.Name = "num_lost_label";
            num_lost_label.Size = new Size(22, 25);
            num_lost_label.TabIndex = 5;
            num_lost_label.Text = "0";
            // 
            // num_won_label
            // 
            num_won_label.AutoSize = true;
            num_won_label.Location = new Point(241, 89);
            num_won_label.Name = "num_won_label";
            num_won_label.Size = new Size(22, 25);
            num_won_label.TabIndex = 4;
            num_won_label.Text = "0";
            // 
            // num_played_label
            // 
            num_played_label.AutoSize = true;
            num_played_label.Location = new Point(241, 43);
            num_played_label.Name = "num_played_label";
            num_played_label.Size = new Size(22, 25);
            num_played_label.TabIndex = 3;
            num_played_label.Text = "0";
            // 
            // lost_label
            // 
            lost_label.AutoSize = true;
            lost_label.Location = new Point(19, 134);
            lost_label.Name = "lost_label";
            lost_label.Size = new Size(200, 25);
            lost_label.TabIndex = 2;
            lost_label.Text = "Number Of Times Lost: ";
            // 
            // won_label
            // 
            won_label.AutoSize = true;
            won_label.Location = new Point(19, 89);
            won_label.Name = "won_label";
            won_label.Size = new Size(197, 25);
            won_label.TabIndex = 1;
            won_label.Text = "Number of TImes Won:";
            // 
            // played_label
            // 
            played_label.AutoSize = true;
            played_label.Location = new Point(19, 43);
            played_label.Name = "played_label";
            played_label.Size = new Size(216, 25);
            played_label.TabIndex = 0;
            played_label.Text = "Number of Times Played: ";
            // 
            // prompt_label
            // 
            prompt_label.AutoSize = true;
            prompt_label.Location = new Point(65, 264);
            prompt_label.Name = "prompt_label";
            prompt_label.Size = new Size(154, 25);
            prompt_label.TabIndex = 1;
            prompt_label.Text = "Enter a guess 1-6 ";
            // 
            // guess_text
            // 
            guess_text.Location = new Point(225, 258);
            guess_text.Name = "guess_text";
            guess_text.Size = new Size(69, 31);
            guess_text.TabIndex = 2;
            guess_text.TextChanged += Guess_text_TextChanged;
            // 
            // RollBtn
            // 
            RollBtn.Enabled = false;
            RollBtn.Location = new Point(266, 341);
            RollBtn.Name = "RollBtn";
            RollBtn.Size = new Size(102, 47);
            RollBtn.TabIndex = 3;
            RollBtn.Text = "Roll";
            RollBtn.UseVisualStyleBackColor = true;
            RollBtn.Click += RollBtn_Click;
            // 
            // resetBtn
            // 
            resetBtn.Location = new Point(266, 439);
            resetBtn.Name = "resetBtn";
            resetBtn.Size = new Size(102, 42);
            resetBtn.TabIndex = 4;
            resetBtn.Text = "Reset";
            resetBtn.UseVisualStyleBackColor = true;
            resetBtn.Click += resetBtn_Click;
            // 
            // pbImage
            // 
            pbImage.Location = new Point(65, 341);
            pbImage.Name = "pbImage";
            pbImage.Size = new Size(154, 140);
            pbImage.TabIndex = 5;
            pbImage.TabStop = false;
            // 
            // face_label
            // 
            face_label.AutoSize = true;
            face_label.Location = new Point(65, 560);
            face_label.Name = "face_label";
            face_label.Size = new Size(46, 25);
            face_label.TabIndex = 6;
            face_label.Text = "Face";
            // 
            // freq_label
            // 
            freq_label.AutoSize = true;
            freq_label.Location = new Point(162, 560);
            freq_label.Name = "freq_label";
            freq_label.Size = new Size(83, 25);
            freq_label.TabIndex = 7;
            freq_label.Text = "Freqency";
            // 
            // percent_label
            // 
            percent_label.AutoSize = true;
            percent_label.Location = new Point(286, 560);
            percent_label.Name = "percent_label";
            percent_label.Size = new Size(69, 25);
            percent_label.TabIndex = 8;
            percent_label.Text = "Percent";
            // 
            // guessed_label
            // 
            guessed_label.AutoSize = true;
            guessed_label.Location = new Point(406, 560);
            guessed_label.Name = "guessed_label";
            guessed_label.Size = new Size(222, 25);
            guessed_label.TabIndex = 9;
            guessed_label.Text = "Number of Times Guessed";
            // 
            // face1_label
            // 
            face1_label.AutoSize = true;
            face1_label.Location = new Point(77, 597);
            face1_label.Name = "face1_label";
            face1_label.Size = new Size(22, 25);
            face1_label.TabIndex = 10;
            face1_label.Text = "1";
            // 
            // face6_label
            // 
            face6_label.AutoSize = true;
            face6_label.Location = new Point(77, 795);
            face6_label.Name = "face6_label";
            face6_label.Size = new Size(22, 25);
            face6_label.TabIndex = 11;
            face6_label.Text = "6";
            // 
            // face5_label
            // 
            face5_label.AutoSize = true;
            face5_label.Location = new Point(77, 758);
            face5_label.Name = "face5_label";
            face5_label.Size = new Size(22, 25);
            face5_label.TabIndex = 12;
            face5_label.Text = "5";
            // 
            // face4_label
            // 
            face4_label.AutoSize = true;
            face4_label.Location = new Point(77, 719);
            face4_label.Name = "face4_label";
            face4_label.Size = new Size(22, 25);
            face4_label.TabIndex = 13;
            face4_label.Text = "4";
            // 
            // face3_label
            // 
            face3_label.AutoSize = true;
            face3_label.Location = new Point(77, 676);
            face3_label.Name = "face3_label";
            face3_label.Size = new Size(22, 25);
            face3_label.TabIndex = 14;
            face3_label.Text = "3";
            // 
            // face2_label
            // 
            face2_label.AutoSize = true;
            face2_label.Location = new Point(77, 637);
            face2_label.Name = "face2_label";
            face2_label.Size = new Size(22, 25);
            face2_label.TabIndex = 15;
            face2_label.Text = "2";
            // 
            // freq6_text
            // 
            freq6_text.AutoSize = true;
            freq6_text.Location = new Point(197, 795);
            freq6_text.Name = "freq6_text";
            freq6_text.Size = new Size(22, 25);
            freq6_text.TabIndex = 16;
            freq6_text.Text = "0";
            // 
            // freq5_text
            // 
            freq5_text.AutoSize = true;
            freq5_text.Location = new Point(197, 758);
            freq5_text.Name = "freq5_text";
            freq5_text.Size = new Size(22, 25);
            freq5_text.TabIndex = 17;
            freq5_text.Text = "0";
            // 
            // freq4_text
            // 
            freq4_text.AutoSize = true;
            freq4_text.Location = new Point(197, 719);
            freq4_text.Name = "freq4_text";
            freq4_text.Size = new Size(22, 25);
            freq4_text.TabIndex = 18;
            freq4_text.Text = "0";
            // 
            // freq3_text
            // 
            freq3_text.AutoSize = true;
            freq3_text.Location = new Point(197, 676);
            freq3_text.Name = "freq3_text";
            freq3_text.Size = new Size(22, 25);
            freq3_text.TabIndex = 19;
            freq3_text.Text = "0";
            // 
            // freq2_text
            // 
            freq2_text.AutoSize = true;
            freq2_text.Location = new Point(197, 637);
            freq2_text.Name = "freq2_text";
            freq2_text.Size = new Size(22, 25);
            freq2_text.TabIndex = 20;
            freq2_text.Text = "0";
            // 
            // freq1_text
            // 
            freq1_text.AutoSize = true;
            freq1_text.Location = new Point(197, 597);
            freq1_text.Name = "freq1_text";
            freq1_text.Size = new Size(22, 25);
            freq1_text.TabIndex = 21;
            freq1_text.Text = "0";
            // 
            // guess6_text
            // 
            guess6_text.AutoSize = true;
            guess6_text.Location = new Point(460, 795);
            guess6_text.Name = "guess6_text";
            guess6_text.Size = new Size(22, 25);
            guess6_text.TabIndex = 22;
            guess6_text.Text = "0";
            // 
            // guess5_text
            // 
            guess5_text.AutoSize = true;
            guess5_text.Location = new Point(460, 758);
            guess5_text.Name = "guess5_text";
            guess5_text.Size = new Size(22, 25);
            guess5_text.TabIndex = 23;
            guess5_text.Text = "0";
            // 
            // guess4_text
            // 
            guess4_text.AutoSize = true;
            guess4_text.Location = new Point(460, 719);
            guess4_text.Name = "guess4_text";
            guess4_text.Size = new Size(22, 25);
            guess4_text.TabIndex = 24;
            guess4_text.Text = "0";
            // 
            // guess3_text
            // 
            guess3_text.AutoSize = true;
            guess3_text.Location = new Point(460, 676);
            guess3_text.Name = "guess3_text";
            guess3_text.Size = new Size(22, 25);
            guess3_text.TabIndex = 25;
            guess3_text.Text = "0";
            // 
            // guess2_text
            // 
            guess2_text.AutoSize = true;
            guess2_text.Location = new Point(460, 637);
            guess2_text.Name = "guess2_text";
            guess2_text.Size = new Size(22, 25);
            guess2_text.TabIndex = 26;
            guess2_text.Text = "0";
            // 
            // guess1_text
            // 
            guess1_text.AutoSize = true;
            guess1_text.Location = new Point(460, 597);
            guess1_text.Name = "guess1_text";
            guess1_text.Size = new Size(22, 25);
            guess1_text.TabIndex = 27;
            guess1_text.Text = "0";
            // 
            // percent6_text
            // 
            percent6_text.AutoSize = true;
            percent6_text.Location = new Point(311, 795);
            percent6_text.Name = "percent6_text";
            percent6_text.Size = new Size(22, 25);
            percent6_text.TabIndex = 28;
            percent6_text.Text = "0";
            // 
            // percent5_text
            // 
            percent5_text.AutoSize = true;
            percent5_text.Location = new Point(311, 758);
            percent5_text.Name = "percent5_text";
            percent5_text.Size = new Size(22, 25);
            percent5_text.TabIndex = 29;
            percent5_text.Text = "0";
            // 
            // percent4_text
            // 
            percent4_text.AutoSize = true;
            percent4_text.Location = new Point(311, 719);
            percent4_text.Name = "percent4_text";
            percent4_text.Size = new Size(22, 25);
            percent4_text.TabIndex = 30;
            percent4_text.Text = "0";
            // 
            // percent3_text
            // 
            percent3_text.AutoSize = true;
            percent3_text.Location = new Point(311, 676);
            percent3_text.Name = "percent3_text";
            percent3_text.Size = new Size(22, 25);
            percent3_text.TabIndex = 31;
            percent3_text.Text = "0";
            // 
            // percent2_text
            // 
            percent2_text.AutoSize = true;
            percent2_text.Location = new Point(311, 637);
            percent2_text.Name = "percent2_text";
            percent2_text.Size = new Size(22, 25);
            percent2_text.TabIndex = 32;
            percent2_text.Text = "0";
            // 
            // percent1_text
            // 
            percent1_text.AutoSize = true;
            percent1_text.Location = new Point(311, 597);
            percent1_text.Name = "percent1_text";
            percent1_text.Size = new Size(22, 25);
            percent1_text.TabIndex = 33;
            percent1_text.Text = "0";
            // 
            // invalid_label
            // 
            invalid_label.AutoSize = true;
            invalid_label.Location = new Point(344, 262);
            invalid_label.Name = "invalid_label";
            invalid_label.Size = new Size(0, 25);
            invalid_label.TabIndex = 34;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(679, 854);
            Controls.Add(invalid_label);
            Controls.Add(percent1_text);
            Controls.Add(percent2_text);
            Controls.Add(percent3_text);
            Controls.Add(percent4_text);
            Controls.Add(percent5_text);
            Controls.Add(percent6_text);
            Controls.Add(guess1_text);
            Controls.Add(guess2_text);
            Controls.Add(guess3_text);
            Controls.Add(guess4_text);
            Controls.Add(guess5_text);
            Controls.Add(guess6_text);
            Controls.Add(freq1_text);
            Controls.Add(freq2_text);
            Controls.Add(freq3_text);
            Controls.Add(freq4_text);
            Controls.Add(freq5_text);
            Controls.Add(freq6_text);
            Controls.Add(face2_label);
            Controls.Add(face3_label);
            Controls.Add(face4_label);
            Controls.Add(face5_label);
            Controls.Add(face6_label);
            Controls.Add(face1_label);
            Controls.Add(guessed_label);
            Controls.Add(percent_label);
            Controls.Add(freq_label);
            Controls.Add(face_label);
            Controls.Add(pbImage);
            Controls.Add(resetBtn);
            Controls.Add(RollBtn);
            Controls.Add(guess_text);
            Controls.Add(prompt_label);
            Controls.Add(gameInfo_text);
            Name = "Form1";
            Text = "Form1";
            gameInfo_text.ResumeLayout(false);
            gameInfo_text.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pbImage).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox gameInfo_text;
        private Label played_label;
        private Label num_lost_label;
        private Label num_won_label;
        private Label num_played_label;
        private Label lost_label;
        private Label won_label;
        private Label prompt_label;
        private TextBox guess_text;
        private Button RollBtn;
        private Button resetBtn;
        private PictureBox pbImage;
        private Label face_label;
        private Label freq_label;
        private Label percent_label;
        private Label guessed_label;
        private Label face1_label;
        private Label face6_label;
        private Label face5_label;
        private Label face4_label;
        private Label face3_label;
        private Label face2_label;
        private Label freq6_text;
        private Label freq5_text;
        private Label freq4_text;
        private Label freq3_text;
        private Label freq2_text;
        private Label freq1_text;
        private Label guess6_text;
        private Label guess5_text;
        private Label guess4_text;
        private Label guess3_text;
        private Label guess2_text;
        private Label guess1_text;
        private Label percent6_text;
        private Label percent5_text;
        private Label percent4_text;
        private Label percent3_text;
        private Label percent2_text;
        private Label percent1_text;
        private Label invalid_label;
    }
}



