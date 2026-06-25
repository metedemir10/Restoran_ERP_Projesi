using System;
using System.Windows.Forms;

namespace RestoranProjesi_1
{
    
    public partial class BaseChildForm : Form
    {
        public BaseChildForm()
        {
            InitializeComponent();   
            this.KeyPreview = true;  
        }

        

       
        
        private void BaseChildForm_Load(object sender, EventArgs e)
        {
            
        }

          
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                this.Close();
                return true;
            }

            if (keyData >= Keys.F1 && keyData <= Keys.F12)
            {
                if (this.Owner is AnaForm ana)
                {
                    this.Close();
                    
                    ana.BeginInvoke(new Action(() => ana.HandleFunctionKey(keyData)));
                    return true;
                }
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}