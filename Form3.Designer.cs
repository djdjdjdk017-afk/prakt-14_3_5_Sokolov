namespace Praktika_14_345
{
    partial class Form3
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
            this.button_SortGr = new System.Windows.Forms.Button();
            this.listBox_Result = new System.Windows.Forms.ListBox();
            this.label_Status = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // button_Load
            // 
            this.button_Load.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button_Load.Location = new System.Drawing.Point(12, 39);
            this.button_Load.Name = "button_Load";
            this.button_Load.Size = new System.Drawing.Size(157, 66);
            this.button_Load.TabIndex = 0;
            this.button_Load.Text = "Загрузить данные из двух файлов";
            this.button_Load.UseVisualStyleBackColor = true;
            this.button_Load.Click += new System.EventHandler(this.button_Load_Click);
            // 
            // button_SortGr
            // 
            this.button_SortGr.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button_SortGr.Location = new System.Drawing.Point(170, 39);
            this.button_SortGr.Name = "button_SortGr";
            this.button_SortGr.Size = new System.Drawing.Size(157, 66);
            this.button_SortGr.TabIndex = 1;
            this.button_SortGr.Text = "Вывести с сортировкой и группировкой";
            this.button_SortGr.UseVisualStyleBackColor = true;
            this.button_SortGr.Click += new System.EventHandler(this.button_SortGr_Click);
            // 
            // listBox_Result
            // 
            this.listBox_Result.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.listBox_Result.FormattingEnabled = true;
            this.listBox_Result.ItemHeight = 18;
            this.listBox_Result.Location = new System.Drawing.Point(12, 147);
            this.listBox_Result.Name = "listBox_Result";
            this.listBox_Result.Size = new System.Drawing.Size(315, 220);
            this.listBox_Result.TabIndex = 2;
            // 
            // label_Status
            // 
            this.label_Status.AutoSize = true;
            this.label_Status.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label_Status.Location = new System.Drawing.Point(12, 392);
            this.label_Status.Name = "label_Status";
            this.label_Status.Size = new System.Drawing.Size(44, 16);
            this.label_Status.TabIndex = 3;
            this.label_Status.Text = "label1";
            // 
            // Form3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(339, 436);
            this.Controls.Add(this.label_Status);
            this.Controls.Add(this.listBox_Result);
            this.Controls.Add(this.button_SortGr);
            this.Controls.Add(this.button_Load);
            this.Name = "Form3";
            this.Text = "Задание 5";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button_Load;
        private System.Windows.Forms.Button button_SortGr;
        private System.Windows.Forms.ListBox listBox_Result;
        private System.Windows.Forms.Label label_Status;
    }
}