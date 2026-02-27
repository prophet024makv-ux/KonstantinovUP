
namespace WinFormsApp1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form2));
            flowLayoutPanel1 = new FlowLayoutPanel();
            pictureBox1 = new PictureBox();
            txtSearch = new TextBox();
            cmbSort = new ComboBox();
            cmbFilter = new ComboBox();
            label1 = new Label();
            button1 = new Button();
            btnDelete = new Button();
            btnAdd = new Button();
            btnEdit = new Button();
            panel1 = new Panel();
            button2 = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.AutoScroll = true;
            flowLayoutPanel1.Location = new Point(0, 124);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(821, 354);
            flowLayoutPanel1.TabIndex = 1;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(735, 484);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(80, 42);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // txtSearch
            // 
            txtSearch.BackColor = Color.MistyRose;
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Location = new Point(327, 15);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(161, 23);
            txtSearch.TabIndex = 1;
            // 
            // cmbSort
            // 
            cmbSort.BackColor = Color.MistyRose;
            cmbSort.FlatStyle = FlatStyle.Popup;
            cmbSort.FormattingEnabled = true;
            cmbSort.Items.AddRange(new object[] { "По возрастанию цены", "По убыванию цены" });
            cmbSort.Location = new Point(164, 59);
            cmbSort.Name = "cmbSort";
            cmbSort.Size = new Size(121, 23);
            cmbSort.TabIndex = 2;
            // 
            // cmbFilter
            // 
            cmbFilter.BackColor = Color.MistyRose;
            cmbFilter.FlatStyle = FlatStyle.Popup;
            cmbFilter.FormattingEnabled = true;
            cmbFilter.Items.AddRange(new object[] { "Нити", "Вышивки", "Атласные изделия", "Все категории" });
            cmbFilter.Location = new Point(164, 15);
            cmbFilter.Name = "cmbFilter";
            cmbFilter.Size = new Size(121, 23);
            cmbFilter.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Lavender;
            label1.Location = new Point(12, 92);
            label1.Name = "label1";
            label1.Size = new Size(34, 15);
            label1.TabIndex = 4;
            label1.Text = "ФИО";
            label1.Click += label1_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.DarkMagenta;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button1.ForeColor = Color.Beige;
            button1.Location = new Point(12, 15);
            button1.Name = "button1";
            button1.Size = new Size(75, 36);
            button1.TabIndex = 5;
            button1.Text = "НАЗАД";
            button1.UseVisualStyleBackColor = false;
            button1.TextChanged += btnExit_Click;
            button1.Click += btnExit_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.DarkMagenta;
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnDelete.ForeColor = Color.Beige;
            btnDelete.Location = new Point(696, 44);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(119, 23);
            btnDelete.TabIndex = 6;
            btnDelete.Text = "УДАЛИТЬ";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.DarkMagenta;
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAdd.ForeColor = Color.Beige;
            btnAdd.Location = new Point(696, 15);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(119, 23);
            btnAdd.TabIndex = 7;
            btnAdd.Text = "ДОБАВИТЬ";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.DarkMagenta;
            btnEdit.FlatAppearance.BorderSize = 0;
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnEdit.ForeColor = Color.Beige;
            btnEdit.Location = new Point(696, 73);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(119, 23);
            btnEdit.TabIndex = 8;
            btnEdit.Text = "РЕДАКТИРОВАТЬ";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.Orchid;
            panel1.Controls.Add(button2);
            panel1.Controls.Add(btnEdit);
            panel1.Controls.Add(btnAdd);
            panel1.Controls.Add(btnDelete);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(cmbFilter);
            panel1.Controls.Add(cmbSort);
            panel1.Controls.Add(txtSearch);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(827, 118);
            panel1.TabIndex = 0;
            panel1.Paint += panel1_Paint;
            // 
            // button2
            // 
            button2.BackColor = Color.DarkMagenta;
            button2.FlatAppearance.BorderSize = 0;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button2.ForeColor = Color.Beige;
            button2.Location = new Point(550, 15);
            button2.Name = "button2";
            button2.Size = new Size(128, 23);
            button2.TabIndex = 9;
            button2.Text = "ЗАКАЗЫ";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Thistle;
            ClientSize = new Size(827, 536);
            Controls.Add(pictureBox1);
            Controls.Add(flowLayoutPanel1);
            Controls.Add(panel1);
            Cursor = Cursors.Hand;
            Name = "Form2";
            Text = "M-Parts - Товары";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
           
        }

        #endregion

        private Panel panel1;
        private TextBox txtSearch;
        private ComboBox cmbSort;
        private Label label1;
        private ComboBox cmbFilter;
        private FlowLayoutPanel flowLayoutPanel1;
        private PictureBox pictureBox1;
        private Button btnEdit;
        private Button btnAdd;
        private Button btnDelete;
        private Button button1;
        private Button button2;
    }
}