using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Drawing.Imaging;

namespace Puzzle
{
    public class PuzzleBox : PictureBox
    {
        public int CorrectID { get; set; }
        public int CurrentRotation { get; set; }
    }

    public partial class GameForm : Form
    {
        private int N, M;
        private string imagePath;
        private PuzzleBox firstSelected = null;

        public GameForm(int n, int m, string path)
        {
            InitializeComponent();
            this.Text = "Puzzle";
            this.N = n;
            this.M = m;
            this.imagePath = path;
            LoadGame();
        }

        private void LoadGame()
        {
            Bitmap fullImage = new Bitmap(imagePath);
            int w = fullImage.Width / M;
            int h = fullImage.Height / N;

            this.Controls.Clear();
            TableLayoutPanel tlp = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = M, RowCount = N };
            for (int i = 0; i < M; i++) tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / M));
            for (int i = 0; i < N; i++) tlp.RowStyles.Add(new RowStyle(SizeType.Percent, 100f / N));

            Random rnd = new Random();
            List<PuzzleBox> puzzleBoxes = new List<PuzzleBox>();

            for (int i = 0; i < N * M; i++)
            {
                Bitmap p = fullImage.Clone(new Rectangle((i % M) * w, (i / M) * h, w, h), fullImage.PixelFormat);
                bool isRotated = rnd.Next(2) == 1;
                if (isRotated) p.RotateFlip(RotateFlipType.Rotate180FlipNone);

                PuzzleBox pb = new PuzzleBox
                {
                    Image = p,
                    CorrectID = i,
                    CurrentRotation = isRotated ? 180 : 0,
                    SizeMode = PictureBoxSizeMode.StretchImage,
                    Dock = DockStyle.Fill,
                    BorderStyle = BorderStyle.FixedSingle
                };

                pb.MouseClick += (s, e) => {
                    var box = (PuzzleBox)s;
                    if (e.Button == MouseButtons.Right)
                    {
                        box.Image.RotateFlip(RotateFlipType.Rotate180FlipNone);
                        box.CurrentRotation = (box.CurrentRotation == 0) ? 180 : 0;
                        box.Invalidate();
                        CheckVictory();
                    }
                    else HandleClick(box);
                };
                puzzleBoxes.Add(pb);
            }

            foreach (var pb in puzzleBoxes.OrderBy(x => rnd.Next())) tlp.Controls.Add(pb);
            this.Controls.Add(tlp);
        }

        private void HandleClick(PuzzleBox clicked)
        {
            if (firstSelected == null)
            {
                firstSelected = clicked;
                firstSelected.BorderStyle = BorderStyle.Fixed3D;
            }
            else
            {
                Image tempImg = firstSelected.Image;
                int tempRot = firstSelected.CurrentRotation;
                int tempID = firstSelected.CorrectID;

                firstSelected.Image = clicked.Image;
                firstSelected.CurrentRotation = clicked.CurrentRotation;
                firstSelected.CorrectID = clicked.CorrectID;

                clicked.Image = tempImg;
                clicked.CurrentRotation = tempRot;
                clicked.CorrectID = tempID;

                firstSelected.BorderStyle = BorderStyle.FixedSingle;
                firstSelected = null;
                CheckVictory();
            }
        }

        private void CheckVictory()
        {
            TableLayoutPanel tlp = (TableLayoutPanel)this.Controls[0];

            for (int row = 0; row < N; row++)
            {
                for (int col = 0; col < M; col++)
                {
                    PuzzleBox pb = (PuzzleBox)tlp.GetControlFromPosition(col, row);
                    if (pb == null || pb.CorrectID != (row * M + col) || pb.CurrentRotation != 0) return;
                }
            }

            try
            {
                System.Media.SoundPlayer player = new System.Media.SoundPlayer("victory.wav");
                player.Play();
            }
            catch { }
            MessageBox.Show("Victory!!!");
            Application.Exit();
        }
    }
}