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
    public partial class Delete : Form
    {
        private ComboBox _cmb;
        private DataGridView _dgv;

        public Delete(List<Group> groups, ComboBox cmb, DataGridView dgv)
        {
            InitializeComponent();
            _cmb = cmb;
            _dgv = dgv;
            cmb_group_delete.Items.AddRange(groups.ToArray());
        }

        private void btn_delete_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bu tələbəni silmək istədiyinizə əminsiniz?", "Təsdiq", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Group selectgroup = cmb_group_delete.SelectedItem as Group;
                Student selectstudent = cmb_student_delete.SelectedItem as Student;
                selectgroup.DeleteStudent(selectstudent);
                if (selectgroup == _cmb.SelectedItem as Group)
                {
                    _dgv.DataSource = null;
                    _dgv.DataSource = selectgroup.GetAllStudent();
                }
                cmb_group_delete.Text = "";
                cmb_student_delete.Text = "";
                MessageBox.Show("Silindi");
            }
        }

        private void cmb_group_delete_SelectedIndexChanged(object sender, EventArgs e)
        {
            Group selectedgroup = cmb_group_delete.SelectedItem as Group;
            cmb_student_delete.Items.Clear();
            cmb_student_delete.Text = "";
            cmb_student_delete.Items.AddRange(selectedgroup.GetAllStudent().ToArray());
        }
    }
}