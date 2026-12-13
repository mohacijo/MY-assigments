namespace practice_methods
{
    partial class Form1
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txtname = new System.Windows.Forms.TextBox();
            this.txtprogramingmarks = new System.Windows.Forms.TextBox();
            this.txtdatabasemarks = new System.Windows.Forms.TextBox();
            this.txtnetworkingmarks = new System.Windows.Forms.TextBox();
            this.btncalculate = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.lblresult = new System.Windows.Forms.Label();
            this.lblgrade = new System.Windows.Forms.Label();
            this.lblavarage = new System.Windows.Forms.Label();
            this.lbltotal = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(168, 115);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(372, 55);
            this.label1.TabIndex = 0;
            this.label1.Text = "Student Name: ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(79, 224);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(461, 55);
            this.label2.TabIndex = 1;
            this.label2.Text = "Programing Marks: ";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(123, 345);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(417, 55);
            this.label3.TabIndex = 2;
            this.label3.Text = "Database Marks: ";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(87, 461);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(453, 55);
            this.label4.TabIndex = 3;
            this.label4.Text = "Networking Marks: ";
            // 
            // txtname
            // 
            this.txtname.Location = new System.Drawing.Point(617, 96);
            this.txtname.Multiline = true;
            this.txtname.Name = "txtname";
            this.txtname.Size = new System.Drawing.Size(642, 78);
            this.txtname.TabIndex = 5;
            // 
            // txtprogramingmarks
            // 
            this.txtprogramingmarks.Location = new System.Drawing.Point(617, 214);
            this.txtprogramingmarks.Multiline = true;
            this.txtprogramingmarks.Name = "txtprogramingmarks";
            this.txtprogramingmarks.Size = new System.Drawing.Size(642, 78);
            this.txtprogramingmarks.TabIndex = 6;
            // 
            // txtdatabasemarks
            // 
            this.txtdatabasemarks.Location = new System.Drawing.Point(617, 337);
            this.txtdatabasemarks.Multiline = true;
            this.txtdatabasemarks.Name = "txtdatabasemarks";
            this.txtdatabasemarks.Size = new System.Drawing.Size(642, 78);
            this.txtdatabasemarks.TabIndex = 7;
            // 
            // txtnetworkingmarks
            // 
            this.txtnetworkingmarks.Location = new System.Drawing.Point(617, 442);
            this.txtnetworkingmarks.Multiline = true;
            this.txtnetworkingmarks.Name = "txtnetworkingmarks";
            this.txtnetworkingmarks.Size = new System.Drawing.Size(642, 78);
            this.txtnetworkingmarks.TabIndex = 8;
            // 
            // btncalculate
            // 
            this.btncalculate.Location = new System.Drawing.Point(642, 563);
            this.btncalculate.Name = "btncalculate";
            this.btncalculate.Size = new System.Drawing.Size(445, 126);
            this.btncalculate.TabIndex = 9;
            this.btncalculate.Text = "Calculate Result";
            this.btncalculate.UseVisualStyleBackColor = true;
            this.btncalculate.Click += new System.EventHandler(this.btncalculate_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.groupBox1.Controls.Add(this.txtnetworkingmarks);
            this.groupBox1.Controls.Add(this.btncalculate);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.txtdatabasemarks);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.txtprogramingmarks);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.txtname);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(103, 57);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1375, 740);
            this.groupBox1.TabIndex = 10;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Student Result Calculator";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(174, 89);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(275, 52);
            this.label5.TabIndex = 11;
            this.label5.Text = "Total marks: ";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(253, 188);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(196, 52);
            this.label6.TabIndex = 12;
            this.label6.Text = "Avarage:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(294, 310);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(155, 52);
            this.label7.TabIndex = 13;
            this.label7.Text = "Grade:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(144, 429);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(305, 52);
            this.label8.TabIndex = 14;
            this.label8.Text = "Result Status :";
            this.label8.Click += new System.EventHandler(this.label8_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.groupBox2.Controls.Add(this.lblresult);
            this.groupBox2.Controls.Add(this.lblgrade);
            this.groupBox2.Controls.Add(this.lblavarage);
            this.groupBox2.Controls.Add(this.lbltotal);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Controls.Add(this.label7);
            this.groupBox2.Controls.Add(this.label8);
            this.groupBox2.Location = new System.Drawing.Point(1549, 57);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(1188, 740);
            this.groupBox2.TabIndex = 19;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Results";
            // 
            // lblresult
            // 
            this.lblresult.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblresult.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblresult.Location = new System.Drawing.Point(522, 401);
            this.lblresult.Name = "lblresult";
            this.lblresult.Size = new System.Drawing.Size(340, 67);
            this.lblresult.TabIndex = 18;
            this.lblresult.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblgrade
            // 
            this.lblgrade.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblgrade.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblgrade.Location = new System.Drawing.Point(522, 276);
            this.lblgrade.Name = "lblgrade";
            this.lblgrade.Size = new System.Drawing.Size(340, 73);
            this.lblgrade.TabIndex = 17;
            this.lblgrade.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblavarage
            // 
            this.lblavarage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblavarage.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblavarage.Location = new System.Drawing.Point(522, 175);
            this.lblavarage.Name = "lblavarage";
            this.lblavarage.Size = new System.Drawing.Size(340, 65);
            this.lblavarage.TabIndex = 16;
            this.lblavarage.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbltotal
            // 
            this.lbltotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbltotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbltotal.Location = new System.Drawing.Point(522, 63);
            this.lbltotal.Name = "lbltotal";
            this.lbltotal.Size = new System.Drawing.Size(340, 65);
            this.lbltotal.TabIndex = 15;
            this.lbltotal.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbltotal.Click += new System.EventHandler(this.label9_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(19F, 37F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(3090, 1371);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtname;
        private System.Windows.Forms.TextBox txtprogramingmarks;
        private System.Windows.Forms.TextBox txtdatabasemarks;
        private System.Windows.Forms.TextBox txtnetworkingmarks;
        private System.Windows.Forms.Button btncalculate;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label lblresult;
        private System.Windows.Forms.Label lblgrade;
        private System.Windows.Forms.Label lblavarage;
        private System.Windows.Forms.Label lbltotal;
    }
}

