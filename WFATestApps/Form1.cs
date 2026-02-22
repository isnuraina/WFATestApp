namespace WFATestApps
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            listBox1.Items.Add(textBox1.Text);
            textBox1.Clear();
            listBox2.Items.Add(textBox2.Text);
            textBox2.Clear();
            listBox3.Items.Add(textBox3.Text);
            textBox3.Clear();
            int not1 = Convert.ToInt32(listBox2.Items[listBox2.Items.Count - 1]);
            int not2 = Convert.ToInt32(listBox3.Items[listBox3.Items.Count - 1]);

            int ortalama = (not1 + not2) / 2;

            listBox4.Items.Add(ortalama.ToString());
            if (ortalama > 50)
            {
                listBox5.Items.Add("Ugurlu!");
            }
            else
            {
                listBox5.Items.Add("Ugursuz!");
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void listBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void listBox4_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void listBox5_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
