namespace Vector3
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnAddDays = new Button();
            txtNumberOfDays = new TextBox();
            label1 = new Label();
            btnAddHours = new Button();
            label2 = new Label();
            txtNumberOfHours = new TextBox();
            LstResults = new ListView();
            SuspendLayout();
            // 
            // btnAddDays
            // 
            btnAddDays.Location = new Point(181, 83);
            btnAddDays.Name = "btnAddDays";
            btnAddDays.Size = new Size(94, 29);
            btnAddDays.TabIndex = 0;
            btnAddDays.Text = "Add days";
            btnAddDays.UseVisualStyleBackColor = true;
            btnAddDays.Click += btnAddDays_Click;
            // 
            // txtNumberOfDays
            // 
            txtNumberOfDays.Location = new Point(31, 83);
            txtNumberOfDays.Name = "txtNumberOfDays";
            txtNumberOfDays.Size = new Size(125, 27);
            txtNumberOfDays.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.PeachPuff;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(31, 38);
            label1.Name = "label1";
            label1.Size = new Size(367, 28);
            label1.TabIndex = 2;
            label1.Text = "Write how many days do you wanna add";
            // 
            // btnAddHours
            // 
            btnAddHours.Location = new Point(181, 186);
            btnAddHours.Name = "btnAddHours";
            btnAddHours.Size = new Size(94, 29);
            btnAddHours.TabIndex = 3;
            btnAddHours.Text = "Add Hours";
            btnAddHours.UseVisualStyleBackColor = true;
            btnAddHours.Click += btnAddHours_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.PeachPuff;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(31, 145);
            label2.Name = "label2";
            label2.Size = new Size(326, 28);
            label2.TabIndex = 4;
            label2.Text = "Write how many hours do you sleep";
            // 
            // txtNumberOfHours
            // 
            txtNumberOfHours.Location = new Point(31, 188);
            txtNumberOfHours.Name = "txtNumberOfHours";
            txtNumberOfHours.Size = new Size(125, 27);
            txtNumberOfHours.TabIndex = 5;
            // 
            // LstResults
            // 
            LstResults.Location = new Point(427, 38);
            LstResults.Name = "LstResults";
            LstResults.Size = new Size(349, 400);
            LstResults.TabIndex = 6;
            LstResults.UseCompatibleStateImageBehavior = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(LstResults);
            Controls.Add(txtNumberOfHours);
            Controls.Add(label2);
            Controls.Add(btnAddHours);
            Controls.Add(label1);
            Controls.Add(txtNumberOfDays);
            Controls.Add(btnAddDays);
            Name = "Form1";
            Text = "Text1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnAddDays;
        private TextBox txtNumberOfDays;
        private Label label1;
        private Button btnAddHours;
        private Label label2;
        private TextBox txtNumberOfHours;
        private ListView LstResults;
    }
}
