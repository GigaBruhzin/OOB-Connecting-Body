namespace OliveBranchBakes.Branches.RainbowCity.Forms
{
    partial class ProjectInfoForm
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
            pnlHeader = new Panel();
            lblTitle = new Label();
            lblStudent = new Label();
            lblStudentValue = new Label();
            lblPhase = new Label();
            lblPhaseValue = new Label();
            lblCourse = new Label();
            lblCourseValue = new Label();
            lblDate = new Label();
            lblDateValue = new Label();
            lblDescription = new Label();
            lblDescriptionValue = new Label();
            btnClose = new Button();
            btnDataCheck = new Button();
            pnlHeader.SuspendLayout();
            SuspendLayout();
            //
            // pnlHeader
            //
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(700, 70);
            pnlHeader.TabIndex = 0;
            //
            // lblTitle
            //
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitle.Location = new Point(20, 12);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(660, 45);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Olive Branch Bakes";
            //
            // lblStudent
            //
            lblStudent.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblStudent.Location = new Point(30, 95);
            lblStudent.Name = "lblStudent";
            lblStudent.Size = new Size(140, 30);
            lblStudent.TabIndex = 1;
            lblStudent.Text = "Student:";
            //
            // lblStudentValue
            //
            lblStudentValue.Location = new Point(180, 95);
            lblStudentValue.Name = "lblStudentValue";
            lblStudentValue.Size = new Size(490, 30);
            lblStudentValue.TabIndex = 2;
            lblStudentValue.Text = "Diego Yamashitafuji";
            //
            // lblPhase
            //
            lblPhase.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblPhase.Location = new Point(30, 135);
            lblPhase.Name = "lblPhase";
            lblPhase.Size = new Size(140, 30);
            lblPhase.TabIndex = 3;
            lblPhase.Text = "Phase:";
            //
            // lblPhaseValue
            //
            lblPhaseValue.Location = new Point(180, 135);
            lblPhaseValue.Name = "lblPhaseValue";
            lblPhaseValue.Size = new Size(490, 30);
            lblPhaseValue.TabIndex = 4;
            lblPhaseValue.Text = "Phase 3 - Core Ordering System (Checkpoint 3A)";
            //
            // lblCourse
            //
            lblCourse.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblCourse.Location = new Point(30, 175);
            lblCourse.Name = "lblCourse";
            lblCourse.Size = new Size(140, 30);
            lblCourse.TabIndex = 5;
            lblCourse.Text = "Class:";
            //
            // lblCourseValue
            //
            lblCourseValue.Location = new Point(180, 175);
            lblCourseValue.Name = "lblCourseValue";
            lblCourseValue.Size = new Size(490, 30);
            lblCourseValue.TabIndex = 6;
            lblCourseValue.Text = "CS3388 Object-Oriented Programming";
            //
            // lblDate
            //
            lblDate.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblDate.Location = new Point(30, 215);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(140, 30);
            lblDate.TabIndex = 7;
            lblDate.Text = "Date:";
            //
            // lblDateValue
            //
            lblDateValue.Location = new Point(180, 215);
            lblDateValue.Name = "lblDateValue";
            lblDateValue.Size = new Size(490, 30);
            lblDateValue.TabIndex = 8;
            //
            // lblDescription
            //
            lblDescription.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblDescription.Location = new Point(30, 255);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(140, 30);
            lblDescription.TabIndex = 9;
            lblDescription.Text = "Description:";
            //
            // lblDescriptionValue
            //
            lblDescriptionValue.Location = new Point(180, 255);
            lblDescriptionValue.Name = "lblDescriptionValue";
            lblDescriptionValue.Size = new Size(490, 110);
            lblDescriptionValue.TabIndex = 10;
            lblDescriptionValue.Text = "A Windows Forms app that lets Olive Branch Bakes record order requests from guest and account customers in one place, track allergies, and manage the weekly menu.";
            //
            // btnClose
            //
            btnClose.Location = new Point(510, 380);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(160, 55);
            btnClose.TabIndex = 0;
            btnClose.Text = "&Close";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            //
            // btnDataCheck
            //
            btnDataCheck.Location = new Point(290, 380);
            btnDataCheck.Name = "btnDataCheck";
            btnDataCheck.Size = new Size(200, 55);
            btnDataCheck.TabIndex = 1;
            btnDataCheck.Text = "Saved &Data Check";
            btnDataCheck.UseVisualStyleBackColor = true;
            btnDataCheck.Click += btnDataCheck_Click;
            //
            // ProjectInfoForm
            //
            AcceptButton = btnClose;
            AutoScaleDimensions = new SizeF(10F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnClose;
            ClientSize = new Size(700, 460);
            Controls.Add(btnClose);
            Controls.Add(btnDataCheck);
            Controls.Add(lblDescriptionValue);
            Controls.Add(lblDescription);
            Controls.Add(lblDateValue);
            Controls.Add(lblDate);
            Controls.Add(lblCourseValue);
            Controls.Add(lblCourse);
            Controls.Add(lblPhaseValue);
            Controls.Add(lblPhase);
            Controls.Add(lblStudentValue);
            Controls.Add(lblStudent);
            Controls.Add(pnlHeader);
            Font = new Font("Segoe UI", 12F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ProjectInfoForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Project Information";
            Load += ProjectInfoForm_Load;
            pnlHeader.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblTitle;
        private Label lblStudent;
        private Label lblStudentValue;
        private Label lblPhase;
        private Label lblPhaseValue;
        private Label lblCourse;
        private Label lblCourseValue;
        private Label lblDate;
        private Label lblDateValue;
        private Label lblDescription;
        private Label lblDescriptionValue;
        private Button btnClose;
        private Button btnDataCheck;
    }
}
