namespace Tyuiu.DerikotEA.Sprint6.Task0.V12
{
    partial class FormMain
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            groupBoxYslovie_KVS = new GroupBox();
            pictureBoxIzoprazenie_KVS = new PictureBox();
            labelYslovie_KVS = new Label();
            groupBoxVvod_KVS = new GroupBox();
            textBoxZnac_KVS = new TextBox();
            labelX_KVS = new Label();
            groupBoxVivod_KVS = new GroupBox();
            textBoxRez_KVS = new TextBox();
            buttonRez_KVS = new Button();
            buttonHelp_KVS = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBoxIzoprazenie_KVS).BeginInit();
            groupBoxVvod_KVS.SuspendLayout();
            groupBoxVivod_KVS.SuspendLayout();
            SuspendLayout();
            // 
            // groupBoxYslovie_KVS
            // 
            groupBoxYslovie_KVS.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            groupBoxYslovie_KVS.Location = new Point(15, 36);
            groupBoxYslovie_KVS.Margin = new Padding(2);
            groupBoxYslovie_KVS.Name = "groupBoxYslovie_KVS";
            groupBoxYslovie_KVS.Padding = new Padding(2);
            groupBoxYslovie_KVS.Size = new Size(345, 122);
            groupBoxYslovie_KVS.TabIndex = 0;
            groupBoxYslovie_KVS.TabStop = false;
            groupBoxYslovie_KVS.Text = "Дано выражение вычислить его значение при x = 3, результат вывести в TextBox. Округлить до трёх знаков после запятой. Графический интерфейс оформить по шаблону из лекции.";
            // 
            // pictureBoxIzoprazenie_KVS
            // 
            pictureBoxIzoprazenie_KVS.Image = (Image)resources.GetObject("pictureBoxIzoprazenie_KVS.Image");
            pictureBoxIzoprazenie_KVS.Location = new Point(364, 36);
            pictureBoxIzoprazenie_KVS.Margin = new Padding(2);
            pictureBoxIzoprazenie_KVS.Name = "pictureBoxIzoprazenie_KVS";
            pictureBoxIzoprazenie_KVS.Size = new Size(188, 122);
            pictureBoxIzoprazenie_KVS.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBoxIzoprazenie_KVS.TabIndex = 1;
            pictureBoxIzoprazenie_KVS.TabStop = false;
            // 
            // labelYslovie_KVS
            // 
            labelYslovie_KVS.AutoSize = true;
            labelYslovie_KVS.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 204);
            labelYslovie_KVS.Location = new Point(8, 5);
            labelYslovie_KVS.Margin = new Padding(2, 0, 2, 0);
            labelYslovie_KVS.Name = "labelYslovie_KVS";
            labelYslovie_KVS.Size = new Size(119, 32);
            labelYslovie_KVS.TabIndex = 2;
            labelYslovie_KVS.Text = "Условия:";
            // 
            // groupBoxVvod_KVS
            // 
            groupBoxVvod_KVS.Controls.Add(textBoxZnac_KVS);
            groupBoxVvod_KVS.Controls.Add(labelX_KVS);
            groupBoxVvod_KVS.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 204);
            groupBoxVvod_KVS.Location = new Point(15, 161);
            groupBoxVvod_KVS.Margin = new Padding(2);
            groupBoxVvod_KVS.Name = "groupBoxVvod_KVS";
            groupBoxVvod_KVS.Padding = new Padding(2);
            groupBoxVvod_KVS.Size = new Size(345, 60);
            groupBoxVvod_KVS.TabIndex = 1;
            groupBoxVvod_KVS.TabStop = false;
            groupBoxVvod_KVS.Text = "Ввод данных";
            // 
            // textBoxZnac_KVS
            // 
            textBoxZnac_KVS.Location = new Point(44, 28);
            textBoxZnac_KVS.Margin = new Padding(2);
            textBoxZnac_KVS.Name = "textBoxZnac_KVS";
            textBoxZnac_KVS.Size = new Size(171, 25);
            textBoxZnac_KVS.TabIndex = 1;
            textBoxZnac_KVS.KeyPress += textBoxZnac_KVS_KeyPress;
            // 
            // labelX_KVS
            // 
            labelX_KVS.AutoSize = true;
            labelX_KVS.Location = new Point(10, 28);
            labelX_KVS.Margin = new Padding(2, 0, 2, 0);
            labelX_KVS.Name = "labelX_KVS";
            labelX_KVS.Size = new Size(31, 19);
            labelX_KVS.TabIndex = 0;
            labelX_KVS.Text = "X =";
            // 
            // groupBoxVivod_KVS
            // 
            groupBoxVivod_KVS.Controls.Add(textBoxRez_KVS);
            groupBoxVivod_KVS.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 204);
            groupBoxVivod_KVS.Location = new Point(364, 161);
            groupBoxVivod_KVS.Margin = new Padding(2);
            groupBoxVivod_KVS.Name = "groupBoxVivod_KVS";
            groupBoxVivod_KVS.Padding = new Padding(2);
            groupBoxVivod_KVS.Size = new Size(188, 60);
            groupBoxVivod_KVS.TabIndex = 2;
            groupBoxVivod_KVS.TabStop = false;
            groupBoxVivod_KVS.Text = "Вывод данных";
            // 
            // textBoxRez_KVS
            // 
            textBoxRez_KVS.Location = new Point(4, 26);
            textBoxRez_KVS.Margin = new Padding(2);
            textBoxRez_KVS.Name = "textBoxRez_KVS";
            textBoxRez_KVS.ReadOnly = true;
            textBoxRez_KVS.Size = new Size(180, 25);
            textBoxRez_KVS.TabIndex = 2;
            // 
            // buttonRez_KVS
            // 
            buttonRez_KVS.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 204);
            buttonRez_KVS.Location = new Point(364, 225);
            buttonRez_KVS.Margin = new Padding(2);
            buttonRez_KVS.Name = "buttonRez_KVS";
            buttonRez_KVS.Size = new Size(188, 38);
            buttonRez_KVS.TabIndex = 3;
            buttonRez_KVS.Text = "Вычислить";
            buttonRez_KVS.UseVisualStyleBackColor = true;
            buttonRez_KVS.Click += buttonRez_KVS_Click;
            // 
            // buttonHelp_KVS
            // 
            buttonHelp_KVS.BackColor = SystemColors.Control;
            buttonHelp_KVS.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 204);
            buttonHelp_KVS.Location = new Point(321, 225);
            buttonHelp_KVS.Margin = new Padding(2);
            buttonHelp_KVS.Name = "buttonHelp_KVS";
            buttonHelp_KVS.Size = new Size(38, 38);
            buttonHelp_KVS.TabIndex = 4;
            buttonHelp_KVS.Text = "?";
            buttonHelp_KVS.UseVisualStyleBackColor = false;
            buttonHelp_KVS.Click += buttonHelp_KVS_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(560, 270);
            Controls.Add(buttonHelp_KVS);
            Controls.Add(buttonRez_KVS);
            Controls.Add(groupBoxVivod_KVS);
            Controls.Add(groupBoxVvod_KVS);
            Controls.Add(labelYslovie_KVS);
            Controls.Add(pictureBoxIzoprazenie_KVS);
            Controls.Add(groupBoxYslovie_KVS);
            Margin = new Padding(2);
            MaximizeBox = false;
            Name = "FormMain";
            Text = "Спринт 6 | Таск 0 | Вариант 3";
            ((System.ComponentModel.ISupportInitialize)pictureBoxIzoprazenie_KVS).EndInit();
            groupBoxVvod_KVS.ResumeLayout(false);
            groupBoxVvod_KVS.PerformLayout();
            groupBoxVivod_KVS.ResumeLayout(false);
            groupBoxVivod_KVS.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBoxYslovie_KVS;
        private PictureBox pictureBoxIzoprazenie_KVS;
        private Label labelYslovie_KVS;
        private GroupBox groupBoxVvod_KVS;
        private TextBox textBoxZnac_KVS;
        private Label labelX_KVS;
        private GroupBox groupBoxVivod_KVS;
        private TextBox textBoxRez_KVS;
        private Button buttonRez_KVS;
        private Button buttonHelp_KVS;
    }
}
