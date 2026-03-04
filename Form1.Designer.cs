namespace DatabaseSQLMusicApp
{
    partial class Search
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
            LoadAlbums = new Button();
            dataGridView1 = new DataGridView();
            button1 = new Button();
            textBox1 = new TextBox();
            pictureBox1 = new PictureBox();
            groupBox1 = new GroupBox();
            btn_add = new Button();
            txt_image = new TextBox();
            txt_description = new TextBox();
            txt_year = new TextBox();
            txt_artist = new TextBox();
            txt_album = new TextBox();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            dataGridView2 = new DataGridView();
            label6 = new Label();
            webView21 = new Microsoft.Web.WebView2.WinForms.WebView2();
            button2 = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)webView21).BeginInit();
            SuspendLayout();
            // 
            // LoadAlbums
            // 
            LoadAlbums.Location = new Point(394, 34);
            LoadAlbums.Name = "LoadAlbums";
            LoadAlbums.Size = new Size(131, 31);
            LoadAlbums.TabIndex = 0;
            LoadAlbums.Text = "Load Albums";
            LoadAlbums.UseVisualStyleBackColor = true;
            LoadAlbums.Click += LoadAlbums_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(394, 86);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(796, 228);
            dataGridView1.TabIndex = 1;
            dataGridView1.CellClick += dataGridView1_CellClick;
            // 
            // button1
            // 
            button1.Location = new Point(971, 34);
            button1.Name = "button1";
            button1.Size = new Size(99, 31);
            button1.TabIndex = 2;
            button1.Text = "Search";
            button1.UseVisualStyleBackColor = true;
            button1.Click += SearchAlbum_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(552, 38);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(413, 27);
            textBox1.TabIndex = 3;
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(1208, 86);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(198, 188);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 4;
            pictureBox1.TabStop = false;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btn_add);
            groupBox1.Controls.Add(txt_image);
            groupBox1.Controls.Add(txt_description);
            groupBox1.Controls.Add(txt_year);
            groupBox1.Controls.Add(txt_artist);
            groupBox1.Controls.Add(txt_album);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(31, 86);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(340, 353);
            groupBox1.TabIndex = 5;
            groupBox1.TabStop = false;
            groupBox1.Text = "Add Album";
            // 
            // btn_add
            // 
            btn_add.Location = new Point(17, 302);
            btn_add.Name = "btn_add";
            btn_add.Size = new Size(81, 29);
            btn_add.TabIndex = 10;
            btn_add.Text = "Add";
            btn_add.UseVisualStyleBackColor = true;
            btn_add.Click += addButton_Click;
            // 
            // txt_image
            // 
            txt_image.Location = new Point(124, 168);
            txt_image.Name = "txt_image";
            txt_image.Size = new Size(210, 27);
            txt_image.TabIndex = 9;
            // 
            // txt_description
            // 
            txt_description.Location = new Point(124, 241);
            txt_description.Name = "txt_description";
            txt_description.Size = new Size(210, 27);
            txt_description.TabIndex = 8;
            // 
            // txt_year
            // 
            txt_year.Location = new Point(124, 123);
            txt_year.Name = "txt_year";
            txt_year.Size = new Size(210, 27);
            txt_year.TabIndex = 7;
            // 
            // txt_artist
            // 
            txt_artist.Location = new Point(124, 87);
            txt_artist.Name = "txt_artist";
            txt_artist.Size = new Size(210, 27);
            txt_artist.TabIndex = 6;
            // 
            // txt_album
            // 
            txt_album.Location = new Point(124, 46);
            txt_album.Name = "txt_album";
            txt_album.Size = new Size(210, 27);
            txt_album.TabIndex = 5;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(17, 241);
            label5.Name = "label5";
            label5.Size = new Size(85, 20);
            label5.TabIndex = 4;
            label5.Text = "Description";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(17, 168);
            label4.Name = "label4";
            label4.Size = new Size(81, 20);
            label4.TabIndex = 3;
            label4.Text = "Image URL";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(17, 130);
            label3.Name = "label3";
            label3.Size = new Size(37, 20);
            label3.TabIndex = 2;
            label3.Text = "Year";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(17, 87);
            label2.Name = "label2";
            label2.Size = new Size(44, 20);
            label2.TabIndex = 1;
            label2.Text = "Artist";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(17, 46);
            label1.Name = "label1";
            label1.Size = new Size(97, 20);
            label1.TabIndex = 0;
            label1.Text = "Album Name";
            // 
            // dataGridView2
            // 
            dataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView2.Location = new Point(394, 352);
            dataGridView2.Name = "dataGridView2";
            dataGridView2.RowHeadersWidth = 51;
            dataGridView2.Size = new Size(605, 219);
            dataGridView2.TabIndex = 6;
            dataGridView2.CellClick += dataGridView2_CellClick;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(394, 327);
            label6.Name = "label6";
            label6.Size = new Size(49, 20);
            label6.TabIndex = 7;
            label6.Text = "Tracks";
            // 
            // webView21
            // 
            webView21.AllowExternalDrop = true;
            webView21.CreationProperties = null;
            webView21.DefaultBackgroundColor = Color.White;
            webView21.Location = new Point(1019, 352);
            webView21.Name = "webView21";
            webView21.Size = new Size(387, 266);
            webView21.TabIndex = 8;
            webView21.ZoomFactor = 1D;
            // 
            // button2
            // 
            button2.Location = new Point(394, 589);
            button2.Name = "button2";
            button2.Size = new Size(174, 29);
            button2.TabIndex = 9;
            button2.Text = "Delete Selected Track";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // Search
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1429, 648);
            Controls.Add(button2);
            Controls.Add(webView21);
            Controls.Add(label6);
            Controls.Add(dataGridView2);
            Controls.Add(groupBox1);
            Controls.Add(pictureBox1);
            Controls.Add(textBox1);
            Controls.Add(button1);
            Controls.Add(dataGridView1);
            Controls.Add(LoadAlbums);
            Name = "Search";
            Text = "Form1";
            Click += SearchAlbum_Click;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).EndInit();
            ((System.ComponentModel.ISupportInitialize)webView21).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button LoadAlbums;
        private DataGridView dataGridView1;
        private Button button1;
        private TextBox textBox1;
        private PictureBox pictureBox1;
        private GroupBox groupBox1;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private TextBox txt_image;
        private TextBox txt_description;
        private TextBox txt_year;
        private TextBox txt_artist;
        private TextBox txt_album;
        private Button btn_add;
        private DataGridView dataGridView2;
        private Label label6;
        private Microsoft.Web.WebView2.WinForms.WebView2 webView21;
        private Button button2;
    }
}
