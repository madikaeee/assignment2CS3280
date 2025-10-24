using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Threading;


namespace assignment2Retry
{
    public partial class Form1 : Form
    {
        /// <summary>
        /// Number of times the user has played the game
        /// </summary>
        private int num_played;

        /// <summary>
        /// Number of times the user has lost
        /// </summary>
        private int num_lost;

        /// <summary>
        ///Number of times the user has won
        /// </summary>
        private int num_won;

        /// <summary>
        /// Number the user guessed
        /// </summary>
        private int num_guessed;

        ///<summary>
        ///Number random generator made that will be compared
        ///</summary>
        private int num_compare;

        /// <summary>
        /// Frequency1 number for stats
        /// </summary>
        private int freq1;

        /// <summary>
        /// Frequency2 number for stats
        /// </summary>
        private int freq2;

        /// <summary>
        /// Frequency3 number for stats
        /// </summary>
        private int freq3;

        /// <summary>
        /// Frequency4 number for stats
        /// </summary>
        private int freq4;

        /// <summary>
        /// Frequency5 number for stats
        /// </summary>
        private int freq5;

        /// <summary>
        /// Frequency6 number for stats
        /// </summary>
        private int freq6;

        /// <summary>
        /// Percent1 number for stats
        /// </summary>
        private double perc1;

        /// <summary>
        /// Percent2 number for stats
        /// </summary>
        private double perc2;

        /// <summary>
        /// Percent3 number for stats
        /// </summary>
        private double perc3;

        /// <summary>
        /// Percent4 number for stats
        /// </summary>
        private double perc4;

        /// <summary>
        /// Percent5 number for stats
        /// </summary>
        private double perc5;

        /// <summary>
        /// Percent6 number for stats
        /// </summary>
        private double perc6;

        /// <summary>
        /// Number of times face1 guessed
        /// </summary>
        private int guess1;

        /// <summary>
        /// Number of times face2 is guessed
        /// </summary>
        private int guess2;

        /// <summary>
        /// Number of times face3 guessed
        /// </summary>
        private int guess3;

        /// <summary>
        /// Number of times face4 guessed
        /// </summary>
        private int guess4;

        /// <summary>
        /// Number of times face5 guessed
        /// </summary>
        private int guess5;

        /// <summary>
        /// Number of times face 6 guessed
        /// </summary>
        private int guess6;



        public Form1()
        {
            InitializeComponent();
        }

        /// <summary>
        /// user enters their guess, checks if valid
        /// If not, show the entry_invalid label
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Guess_text_TextChanged(object sender, EventArgs e)
        {
            //User's guess in int
            if (Int32.TryParse(guess_text.Text, out int guess_text_int))
            {
                if (guess_text_int >= 1 && guess_text_int <= 6)
                {
                    // Allow the roll button to work if the guess is valid
                    RollBtn.Enabled = true;
                    invalid_label.Text = "";
                }
                else
                {
                    // Disable the roll button and show an error if the guess is out of range.(less than 0, greather than 6)
                    RollBtn.Enabled = false;
                    invalid_label.Text = "Entry is Invalid. Please enter a number between 1 and 6.";
                }
            }
            else
            {
                // Disable the roll button, show an error if the guess is not a valid. (letters)
                RollBtn.Enabled = false;
                invalid_label.Text = "Entry is Invalid. Please enter a valid integer.";
            }
        }

        /// <summary>
        /// when button clicked sets number guessed, uses number genrator
        /// Set num_guessed, Update num_played Call image updater
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void RollBtn_Click(object sender, EventArgs e)
        {
            //Set num_guessed
            num_guessed = Int32.Parse(guess_text.Text);

            //Update num_played
            num_played += 1;


            //For loop to roll dice
            for (int i = 1; i < 8; i++)
            {
                Image_updater(Generate_rand());
            }

            //Set num_compare
            num_compare = Generate_rand();

            //Call image updater
            Image_updater(num_compare);

            //call game rules
            Game_logic();
        }

        /// <summary>
        /// Takes in the number and displays image of the dice
        /// could not get to work with the method from canvas, researched other ways to do it
        /// </summary>
        /// <param name="rand"></param>
        private void Image_updater(int rand)
        {
            Random random = new Random();

            for (int i = 1; i < 6; i++) // Loop 5 times for the animation
            {
                int tempRand = random.Next(1, 7); // temp random number for the animation
                pbImage.Image = Image.FromFile("die" + i.ToString() + ".gif");
                pbImage.Refresh();
                Thread.Sleep(50);//quicky goes though dice photos

            }
         
            pbImage.Image = Image.FromFile("die" + rand.ToString() + ".gif");
        }

        /// <summary>
        ///Reset button, when clicked resets everything to 0
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void resetBtn_Click(object sender, EventArgs e)
        {
            guess_text.Text = "";
            invalid_label.Text = "";
            Display_numbers();
        }

        /// <summary>
        /// checks if num guessed= correct num, if yes won++, if no lost++
        /// </summary>
        private void Game_logic()
        {
            if (num_guessed == num_compare)
            {
                num_won += 1;
            }
            else
            {
                num_lost += 1;
            }
            Display_numbers();
            Stats();
        }

        /// <summary>
        /// Random number generator
        /// </summary>
        /// <returns>Random number int</returns>
        private int Generate_rand()
        {
            Random rnd_num = new Random();
            return rnd_num.Next(1, 7);
        }

        /// <summary>
        /// Updating the labels based on guesses
        /// </summary>
        private void Display_numbers()
        {
            //Game info labels
            num_lost_label.Text = num_lost.ToString();
            num_played_label.Text = num_played.ToString();
            num_won_label.Text = num_won.ToString();

            //Frequency labels
            freq1_text.Text = freq1.ToString();
            freq2_text.Text = freq2.ToString();
            freq3_text.Text = freq3.ToString();
            freq4_text.Text = freq4.ToString();
            freq5_text.Text = freq5.ToString();
            freq6_text.Text = freq6.ToString();

            //Percent labels
            percent1_text.Text = perc1.ToString()+"%";
            percent2_text.Text = perc2.ToString()+"%";
            percent3_text.Text = perc3.ToString()+ "%";
            percent4_text.Text = perc4.ToString()+ "%";
            percent5_text.Text = perc5.ToString()+ "%";
            percent6_text.Text = perc6.ToString() + "%";

            //Guess labels
            guess1_text.Text = guess1.ToString();
            guess2_text.Text = guess2.ToString();
            guess3_text.Text = guess3.ToString();
            guess4_text.Text = guess4.ToString();
            guess5_text.Text = guess5.ToString();
            guess6_text.Text = guess6.ToString();

        }

        /// <summary>
        /// Updates stats (frequency, percent, num guessed)
        /// </summary>
        private void Stats()
        {
            switch (num_compare)
            {
                case 1:
                    freq1 += 1;
                    break;
                case 2:
                    freq2 += 1;
                    break;
                case 3:
                    freq3 += 1;
                    break;
                case 4:
                    freq4 += 1;
                    break;
                case 5:
                    freq5 += 1;
                    break;
                default:
                    freq6 += 1;
                    break;

            }

            switch (num_guessed)
            {
                case 1:
                    guess1 += 1;
                    break;
                case 2:
                    guess2 += 1;
                    break;
                case 3:
                    guess3 += 1;
                    break;
                case 4:
                    guess4 += 1;
                    break;
                case 5:
                    guess5 += 1;
                    break;
                default:
                    guess6 += 1;
                    break;
            }

            //Percent calcuation
            double d1 = (double)freq1;
            double d2 = (double)freq2;
            double d3 = (double)freq3;
            double d4 = (double)freq4;
            double d5 = (double)freq5;
            double d6 = (double)freq6;
            double play = (double)num_played;

            perc1 = d1 / play*100;
            perc2 = d2 / play*100;
            perc3 = d3 / play * 100;
            perc4 = d4 / play* 100;
            perc5 = d5 / play * 100;
            perc6 = d6 / play * 100;
        }
    }
}
