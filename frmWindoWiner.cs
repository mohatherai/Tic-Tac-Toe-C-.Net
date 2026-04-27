using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Tic_Tac_Toe_Game
{
    public partial class frmWindoWiner : Form
    {
        public frmWindoWiner(string result)
        {
            InitializeComponent();
            lblWinerPlayer.Text = result;
            this.ControlBox = false;

        }
    }
}
