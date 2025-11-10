namespace Video17_Student_Group
{
    partial class Update
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btn_update = new System.Windows.Forms.Button();
            this.cmb_student_update = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cmb_group_update = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txb_surname_update = new System.Windows.Forms.TextBox();
            this.txb_name_update = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btn_update
            // 
            this.btn_update.BackColor = System.Drawing.SystemColors.HotTrack;
            this.btn_update.Font = new System.Drawing.Font("Showcard Gothic", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_update.ForeColor = System.Drawing.Color.Black;
            this.btn_update.Location = new System.Drawing.Point(73, 453);
            this.btn_update.Name = "btn_update";
            this.btn_update.Size = new System.Drawing.Size(266, 63);
            this.btn_update.TabIndex = 13;
            this.btn_update.Text = "Update";
            this.btn_update.UseVisualStyleBackColor = false;
            this.btn_update.Click += new System.EventHandler(this.btn_update_Click);
            // 
            // cmb_student_update
            // 
            this.cmb_student_update.FormattingEnabled = true;
            this.cmb_student_update.Location = new System.Drawing.Point(73, 227);
            this.cmb_student_update.Name = "cmb_student_update";
            this.cmb_student_update.Size = new System.Drawing.Size(266, 21);
            this.cmb_student_update.TabIndex = 12;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Showcard Gothic", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(122, 172);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(179, 27);
            this.label2.TabIndex = 11;
            this.label2.Text = "Select Student";
            // 
            // cmb_group_update
            // 
            this.cmb_group_update.FormattingEnabled = true;
            this.cmb_group_update.Location = new System.Drawing.Point(73, 76);
            this.cmb_group_update.Name = "cmb_group_update";
            this.cmb_group_update.Size = new System.Drawing.Size(266, 21);
            this.cmb_group_update.TabIndex = 10;
            this.cmb_group_update.SelectedIndexChanged += new System.EventHandler(this.cmb_group_update_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Showcard Gothic", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(122, 21);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(159, 27);
            this.label1.TabIndex = 9;
            this.label1.Text = "Select Group";
            // 
            // txb_surname_update
            // 
            this.txb_surname_update.Location = new System.Drawing.Point(290, 360);
            this.txb_surname_update.Name = "txb_surname_update";
            this.txb_surname_update.Size = new System.Drawing.Size(100, 20);
            this.txb_surname_update.TabIndex = 17;
            // 
            // txb_name_update
            // 
            this.txb_name_update.Location = new System.Drawing.Point(27, 360);
            this.txb_name_update.Name = "txb_name_update";
            this.txb_name_update.Size = new System.Drawing.Size(100, 20);
            this.txb_name_update.TabIndex = 16;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Showcard Gothic", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(294, 315);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(96, 23);
            this.label3.TabIndex = 15;
            this.label3.Text = "Surname";
            // 
            // label4
            // 
            this.label4.Font = new System.Drawing.Font("Showcard Gothic", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(23, 315);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(93, 34);
            this.label4.TabIndex = 14;
            this.label4.Text = "Name";
            // 
            // Update
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(413, 536);
            this.Controls.Add(this.txb_surname_update);
            this.Controls.Add(this.txb_name_update);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.btn_update);
            this.Controls.Add(this.cmb_student_update);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.cmb_group_update);
            this.Controls.Add(this.label1);
            this.Name = "Update";
            this.Text = "Update";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btn_update;
        private System.Windows.Forms.ComboBox cmb_student_update;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmb_group_update;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txb_surname_update;
        private System.Windows.Forms.TextBox txb_name_update;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
    }
}