namespace Vector3
{
    public partial class Form1 : Form
    {
        int[] SleepHours;
        int currentindex = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnAddDays_Click(object sender, EventArgs e)
        {
          
            if(int.TryParse(txtNumberOfDays.Text , out int days))
            {
                SleepHours = new int[days];
                currentindex = 0;
                LstResults.Items.Clear();
                txtNumberOfDays.Clear();
                  MessageBox.Show($"{days} new days has been created  ");
               
            }
          else
            {
                MessageBox.Show("Please enter a valid number ");
                txtNumberOfDays.Clear();
                txtNumberOfHours.Clear();
            }
        }

        private void btnAddHours_Click(object sender, EventArgs e)
        {
            if (SleepHours == null)
            {
                MessageBox.Show("You must create the day first");
                return;
            }

           if (int.TryParse(txtNumberOfHours.Text, out int hours))
            {
                if (currentindex < SleepHours.Length)
                {
                    SleepHours[currentindex] = int.Parse(txtNumberOfHours.Text);
                    LstResults.Items.Add($"Day {currentindex + 1}: {SleepHours[currentindex]} Hours ");
                    currentindex++;
                    
                }
                else
                {
                    MessageBox.Show("All days Are already filled ");
                   
                }
             }
            else
            {
                MessageBox.Show("Please enter a valir number for hours ");
                txtNumberOfHours.Clear();
                txtNumberOfDays.Clear();
            } 
        }
    }
}
