using _01_Intro.Data;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Hello from Windows app!");
        }
        CarDbContext db;
        private void Form1_Load(object sender, EventArgs e)
        {
            using var _ = db = new CarDbContext();
            db.Database.EnsureCreated();
            dataGridView1.DataSource = db.Cars.ToList();
        }
    }
}
