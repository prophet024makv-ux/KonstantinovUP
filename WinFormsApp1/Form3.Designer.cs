
namespace WinFormsApp1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form3));
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            txtTitle = new TextBox();
            txtDescription = new TextBox();
            txtPrice = new TextBox();
            txtStock = new TextBox();
            txtDiscount = new TextBox();
            pbPhoto = new PictureBox();
            cmbCategory = new ComboBox();
            cmbProducer = new ComboBox();
            cmbProvider = new ComboBox();
            btnSave = new Button();
            btnCancel = new Button();
            btnSelectPhoto = new Button();
            label6 = new Label();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pbPhoto).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(100, 23);
            label1.TabIndex = 17;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.FlatStyle = FlatStyle.Flat;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label2.ForeColor = Color.DarkMagenta;
            label2.Location = new Point(33, 88);
            label2.Name = "label2";
            label2.Size = new Size(88, 21);
            label2.TabIndex = 1;
            label2.Text = "Описание";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.FlatStyle = FlatStyle.Flat;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label3.ForeColor = Color.DarkMagenta;
            label3.Location = new Point(33, 138);
            label3.Name = "label3";
            label3.Size = new Size(51, 21);
            label3.TabIndex = 2;
            label3.Text = "Цена";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.FlatStyle = FlatStyle.Flat;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label4.ForeColor = Color.DarkMagenta;
            label4.Location = new Point(33, 188);
            label4.Name = "label4";
            label4.Size = new Size(147, 21);
            label4.TabIndex = 3;
            label4.Text = "Кол-во на складе";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.FlatStyle = FlatStyle.Flat;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label5.ForeColor = Color.DarkMagenta;
            label5.Location = new Point(33, 238);
            label5.Name = "label5";
            label5.Size = new Size(67, 21);
            label5.TabIndex = 4;
            label5.Text = "Скидка";
            // 
            // txtTitle
            // 
            txtTitle.BackColor = SystemColors.Window;
            txtTitle.BorderStyle = BorderStyle.FixedSingle;
            txtTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            txtTitle.ForeColor = Color.DimGray;
            txtTitle.Location = new Point(33, 62);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(100, 23);
            txtTitle.TabIndex = 5;
            // 
            // txtDescription
            // 
            txtDescription.BorderStyle = BorderStyle.FixedSingle;
            txtDescription.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            txtDescription.ForeColor = Color.DimGray;
            txtDescription.Location = new Point(33, 112);
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(100, 23);
            txtDescription.TabIndex = 6;
            // 
            // txtPrice
            // 
            txtPrice.BorderStyle = BorderStyle.FixedSingle;
            txtPrice.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            txtPrice.ForeColor = Color.DimGray;
            txtPrice.Location = new Point(33, 162);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(100, 23);
            txtPrice.TabIndex = 7;
            // 
            // txtStock
            // 
            txtStock.BorderStyle = BorderStyle.FixedSingle;
            txtStock.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            txtStock.ForeColor = Color.DimGray;
            txtStock.Location = new Point(33, 212);
            txtStock.Name = "txtStock";
            txtStock.Size = new Size(100, 23);
            txtStock.TabIndex = 8;
            // 
            // txtDiscount
            // 
            txtDiscount.BorderStyle = BorderStyle.FixedSingle;
            txtDiscount.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            txtDiscount.ForeColor = Color.DimGray;
            txtDiscount.Location = new Point(33, 262);
            txtDiscount.Name = "txtDiscount";
            txtDiscount.Size = new Size(100, 23);
            txtDiscount.TabIndex = 9;
            // 
            // pbPhoto
            // 
            pbPhoto.Location = new Point(445, 247);
            pbPhoto.Name = "pbPhoto";
            pbPhoto.Size = new Size(100, 50);
            pbPhoto.SizeMode = PictureBoxSizeMode.Zoom;
            pbPhoto.TabIndex = 10;
            pbPhoto.TabStop = false;
            // 
            // cmbCategory
            // 
            cmbCategory.FlatStyle = FlatStyle.Flat;
            cmbCategory.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            cmbCategory.ForeColor = Color.DimGray;
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Items.AddRange(new object[] { "Нити", "Вышивки", "Ленты" });
            cmbCategory.Location = new Point(228, 61);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(122, 23);
            cmbCategory.TabIndex = 11;
            // 
            // cmbProducer
            // 
            cmbProducer.FlatStyle = FlatStyle.Flat;
            cmbProducer.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            cmbProducer.ForeColor = Color.DimGray;
            cmbProducer.FormattingEnabled = true;
            cmbProducer.Items.AddRange(new object[] { "Золотые пуки", "Катерина", "Швейная база" });
            cmbProducer.Location = new Point(228, 111);
            cmbProducer.Name = "cmbProducer";
            cmbProducer.Size = new Size(122, 23);
            cmbProducer.TabIndex = 12;
            // 
            // cmbProvider
            // 
            cmbProvider.FlatStyle = FlatStyle.Flat;
            cmbProvider.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            cmbProvider.ForeColor = Color.DimGray;
            cmbProvider.FormattingEnabled = true;
            cmbProvider.Items.AddRange(new object[] { "SIMALEND", "HANDWORK" });
            cmbProvider.Location = new Point(228, 162);
            cmbProvider.Name = "cmbProvider";
            cmbProvider.Size = new Size(122, 23);
            cmbProvider.TabIndex = 13;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.DarkMagenta;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(475, 112);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(131, 23);
            btnSave.TabIndex = 14;
            btnSave.Text = "СОХРАНИТЬ";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.DarkMagenta;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCancel.ForeColor = Color.White;
            btnCancel.Location = new Point(475, 162);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(131, 23);
            btnCancel.TabIndex = 15;
            btnCancel.Text = "НАЗАД/ОТМЕНИТЬ";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnSelectPhoto
            // 
            btnSelectPhoto.BackColor = Color.DarkMagenta;
            btnSelectPhoto.FlatAppearance.BorderSize = 0;
            btnSelectPhoto.FlatStyle = FlatStyle.Flat;
            btnSelectPhoto.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSelectPhoto.ForeColor = Color.White;
            btnSelectPhoto.Location = new Point(475, 62);
            btnSelectPhoto.Name = "btnSelectPhoto";
            btnSelectPhoto.Size = new Size(131, 23);
            btnSelectPhoto.TabIndex = 16;
            btnSelectPhoto.Text = "ВЫБРАТЬ ФОТО";
            btnSelectPhoto.UseVisualStyleBackColor = false;
            btnSelectPhoto.Click += btnSelectPhoto_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.FlatStyle = FlatStyle.Flat;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label6.ForeColor = Color.DarkMagenta;
            label6.Location = new Point(33, 38);
            label6.Name = "label6";
            label6.Size = new Size(129, 21);
            label6.TabIndex = 18;
            label6.Text = "Наименование";
            label6.Click += label6_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(257, 327);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(80, 42);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 19;
            pictureBox1.TabStop = false;
            // 
            // Form3
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 192, 255);
            ClientSize = new Size(638, 385);
            Controls.Add(pictureBox1);
            Controls.Add(label6);
            Controls.Add(btnSelectPhoto);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(cmbProvider);
            Controls.Add(cmbProducer);
            Controls.Add(cmbCategory);
            Controls.Add(pbPhoto);
            Controls.Add(txtDiscount);
            Controls.Add(txtStock);
            Controls.Add(txtPrice);
            Controls.Add(txtDescription);
            Controls.Add(txtTitle);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Cursor = Cursors.Hand;
            Name = "Form3";
            Text = "Form3";
            ((System.ComponentModel.ISupportInitialize)pbPhoto).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private void label6_Click(object sender, EventArgs e)
        {
            
        }

        private void label1_Click(object sender, EventArgs e)
        {
            
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txtTitle;
        private TextBox txtDescription;
        private TextBox txtPrice;
        private TextBox txtStock;
        private TextBox txtDiscount;
        private PictureBox pbPhoto;
        private ComboBox cmbCategory;
        private ComboBox cmbProducer;
        private ComboBox cmbProvider;
        private Button btnSave;
        private Button btnCancel;
        private Button btnSelectPhoto;
        private Label label6;
        private PictureBox pictureBox1;
    }
}