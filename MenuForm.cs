using System;
using System.Windows.Forms;

namespace Puzzle
{
    public partial class MenuForm : Form
    {
        public MenuForm()
        {
            InitializeComponent();
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog { Filter = "Images|*.jpg;*.png" };
            if (ofd.ShowDialog() == DialogResult.OK)
            {
 
                GameForm game = new GameForm((int)numN.Value, (int)numM.Value, ofd.FileName);
                this.Hide();
                game.ShowDialog();
            }
        }

        private void MenuForm_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}