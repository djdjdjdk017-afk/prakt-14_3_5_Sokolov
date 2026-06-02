namespace Praktika_14_345
{
    partial class Form2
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
            this.button_Load = new System.Windows.Forms.Button();
            this.button_Young = new System.Windows.Forms.Button();
            this.button_Other = new System.Windows.Forms.Button();
            this.listBox_Result = new System.Windows.Forms.ListBox();
            this.label_Status = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // button_Load
            // 
            this.button_Load.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button_Load.Location = new System.Drawing.Point(12, 47);
            this.button_Load.Name = "button_Load";
            this.button_Load.Size = new System.Drawing.Size(103, 23);
            this.button_Load.TabIndex = 0;
            this.button_Load.Text = "Загрузить данные из файла";
            this.button_Load.UseVisualStyleBackColor = true;
            this.button_Load.Click += new System.EventHandler(this.button_Load_Click);
            // 
            // button_Young
            // 
            this.button_Young.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button_Young.Location = new System.Drawing.Point(177, 298);
            this.button_Young.Name = "button_Young";
            this.button_Young.Size = new System.Drawing.Size(161, 26);
            this.button_Young.TabIndex = 1;
            this.button_Young.Text = " Младше 40";
            this.button_Young.UseVisualStyleBackColor = true;
            this.button_Young.Click += new System.EventHandler(this.button_Young_Click);
            // 
            // button_Other
            // 
            this.button_Other.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button_Other.Location = new System.Drawing.Point(12, 298);
            this.button_Other.Name = "button_Other";
            this.button_Other.Size = new System.Drawing.Size(161, 26);
            this.button_Other.TabIndex = 2;
            this.button_Other.Text = "40 лет и выше";
            this.button_Other.UseVisualStyleBackColor = true;
            this.button_Other.Click += new System.EventHandler(this.button_Other_Click);
            // 
            // listBox_Result
            // 
            this.listBox_Result.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.listBox_Result.FormattingEnabled = true;
            this.listBox_Result.ItemHeight = 16;
            this.listBox_Result.Location = new System.Drawing.Point(12, 96);
            this.listBox_Result.Name = "listBox_Result";
            this.listBox_Result.Size = new System.Drawing.Size(326, 196);
            this.listBox_Result.TabIndex = 3;
            // 
            // label_Status
            // 
            this.label_Status.AutoSize = true;
            this.label_Status.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label_Status.Location = new System.Drawing.Point(12, 342);
            this.label_Status.Name = "label_Status";
            this.label_Status.Size = new System.Drawing.Size(41, 15);
            this.label_Status.TabIndex = 4;
            this.label_Status.Text = "label1";
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(350, 450);
            this.Controls.Add(this.label_Status);
            this.Controls.Add(this.listBox_Result);
            this.Controls.Add(this.button_Other);
            this.Controls.Add(this.button_Young);
            this.Controls.Add(this.button_Load);
            this.Name = "Form2";
            this.Text = "Задание 4";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button_Load;
        private System.Windows.Forms.Button button_Young;
        private System.Windows.Forms.Button button_Other;
        private System.Windows.Forms.ListBox listBox_Result;
        private System.Windows.Forms.Label label_Status;
    }
}