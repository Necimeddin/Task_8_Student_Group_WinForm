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
    public partial class Form1 : Form
    {
        private List<Group> _groups = new List<Group>();
        public Form1()
        {
            InitializeComponent();
            Student s1 = new Student("Eli", "Eliyev");
            Student s2 = new Student("Veli", "Veliyev");
            Student s3 = new Student("Ali", "Aliyev");

            Student s4 = new Student("AAA", "AAAAAAA");
            Student s5 = new Student("SSS", "SSSSSSS");
            Student s6 = new Student("DDD", "DDDDDDD");

            Student s7 = new Student("FFF", "FFFFFFF");
            Student s8 = new Student("GGG", "GGGGGGG");
            Student s9 = new Student("HHH", "HHHHHHH");

            Group g1 = new Group("111");
            Group g2 = new Group("222");
            Group g3 = new Group("333");

            g1.AddStudent(s1);
            g1.AddStudent(s2);
            g1.AddStudent(s3);

            g2.AddStudent(s4);
            g2.AddStudent(s5);
            g2.AddStudent(s6);

            g3.AddStudent(s7);
            g3.AddStudent(s8);
            g3.AddStudent(s9);

            _groups.Add(g1);
            _groups.Add(g2);
            _groups.Add(g3);

            cmb_group.Items.AddRange(_groups.ToArray());
            cmb_group.SelectedIndex = 0;
        }

        private void btn_Add_Click(object sender, EventArgs e)
        {
            string name = txb_name.Text.Trim();
            string surname = txb_surname.Text.Trim();
            if (name == "" || surname == "")
            {
                MessageBox.Show("Xanaları doldurun", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            Student student = new Student(name, surname);

            Group selectedGroup = cmb_group.SelectedItem as Group;
            if (selectedGroup == null)
            {
                MessageBox.Show("Qrup seçin", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            selectedGroup.AddStudent(student);
            dgv.DataSource = null;
            dgv.DataSource = selectedGroup.GetAllStudent();

            // formu təmizləyirik
            txb_name.Clear();
            txb_surname.Clear();
        }

        private void deleteToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            Delete delete = new Delete(_groups, cmb_group, dgv);
            delete.ShowDialog();
        }

        private void updateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Update update = new Update(_groups, cmb_group, dgv);
            update.ShowDialog();
        }
    }
}