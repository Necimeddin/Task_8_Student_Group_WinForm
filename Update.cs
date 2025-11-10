using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Video17_Student_Group
{
    public partial class Update : Form
    {
        private ComboBox _cmb;
        private DataGridView _dgv;
        public Update(List<Group> groups, ComboBox cmb, DataGridView dgv)
        {
            InitializeComponent();
            _cmb = cmb;
            _dgv = dgv;
            cmb_group_update.Items.AddRange(groups.ToArray());
        }

        private void btn_update_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bu tələbəni deyismek istədiyinizə əminsiniz?", "Təsdiq", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Group selectgroup = cmb_group_update.SelectedItem as Group;
                Student selectstudent = cmb_student_update.SelectedItem as Student;
                selectstudent.Name = txb_name_update.Text;
                selectstudent.Surname = txb_surname_update.Text;
                if (selectgroup == _cmb.SelectedItem as Group)
                {
                    _dgv.DataSource = null;
                    _dgv.DataSource = selectgroup.GetAllStudent();
                }
                cmb_group_update.Text = "";
                cmb_student_update.Text = "";
                txb_name_update.Text = "";
                txb_surname_update.Text = "";
                MessageBox.Show("Deyisildi");
            }
        }

        private void cmb_group_update_SelectedIndexChanged(object sender, EventArgs e)
        {
            Group selectedgroup = cmb_group_update.SelectedItem as Group;
            cmb_student_update.Items.Clear();
            cmb_student_update.Text = "";
            cmb_student_update.Items.AddRange(selectedgroup.GetAllStudent().ToArray());
        }
    }
}