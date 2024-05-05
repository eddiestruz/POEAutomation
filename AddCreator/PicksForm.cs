using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AddCreator
{
    public partial class PicksForm : Form
    {
        public PicksForm(string back, string front)
        {
            InitializeComponent();

            this.BackPic.Image = Image.FromFile(back);
            this.FrontPic.Image = Image.FromFile(front);
            this.BackPic.Size = this.BackPic.Image.Size;
            this.FrontPic.Size = this.FrontPic.Image.Size;

            PicsBlender.BlendPics(this.BackPic, this.FrontPic);

        }
    }
}
