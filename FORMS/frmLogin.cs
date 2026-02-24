using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace AIS
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        public static string UserID = "-1";

        private void frmLogin_Load(object sender, EventArgs e)
        {
            
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            UserID = "-1";
            this.Dispose();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                Users obj = new Users();
                obj.UserName = txtUserName.Text.Trim();
                obj.Password = txtUserPassowrd.Text.Trim();
                if (obj.GetWhereMulti(UsersFields.UserName, UsersFields.AND__, UsersFields.Password).Rows.Count == 0)
                {
                    UserID = "-1";
                    throw new Exception();
                }
                else
                    UserID = obj.UserName.Trim();
                this.Dispose();
            }
            catch (Exception)
            {
                MessageBox.Show("Login Error!");
                txtUserName.Focus();
            }
        }

        private void txtUserName_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                txtUserPassowrd.Focus();
        }

        private void txtUserPassowrd_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                btnLogin_Click(null, null);
        }
    }
}