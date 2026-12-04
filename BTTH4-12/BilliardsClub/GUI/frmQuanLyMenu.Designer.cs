namespace GUI
{
    partial class frmQuanLyMenu
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dgvMenu = new System.Windows.Forms.DataGridView();
            this.txtTenDV = new System.Windows.Forms.TextBox();
            this.cboLoaiDV = new System.Windows.Forms.ComboBox();
            this.numDonGia = new System.Windows.Forms.NumericUpDown();
            this.numTonKho = new System.Windows.Forms.NumericUpDown();
            this.btnThem = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.lblTen = new System.Windows.Forms.Label();
            this.lblLoai = new System.Windows.Forms.Label();
            this.lblGia = new System.Windows.Forms.Label();
            this.lblKho = new System.Windows.Forms.Label();

            ((System.ComponentModel.ISupportInitialize)(this.dgvMenu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDonGia)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTonKho)).BeginInit();
            this.SuspendLayout();

            this.lblTen.Location = new System.Drawing.Point(16, 18);
            this.lblTen.Size = new System.Drawing.Size(80, 23);
            this.lblTen.Text = "Tên dịch vụ:";

            this.txtTenDV.Location = new System.Drawing.Point(100, 15);
            this.txtTenDV.Size = new System.Drawing.Size(220, 26);

            this.lblLoai.Location = new System.Drawing.Point(340, 18);
            this.lblLoai.Size = new System.Drawing.Size(55, 23);
            this.lblLoai.Text = "Loại:";

            this.cboLoaiDV.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLoaiDV.Items.AddRange(new object[] { "Đồ uống", "Đồ ăn", "Phụ kiện" });
            this.cboLoaiDV.Location = new System.Drawing.Point(400, 15);
            this.cboLoaiDV.SelectedIndex = 0;
            this.cboLoaiDV.Size = new System.Drawing.Size(130, 26);

            this.lblGia.Location = new System.Drawing.Point(16, 54);
            this.lblGia.Size = new System.Drawing.Size(80, 23);
            this.lblGia.Text = "Đơn giá:";

            this.numDonGia.Increment = 1000;
            this.numDonGia.Location = new System.Drawing.Point(100, 51);
            this.numDonGia.Maximum = 10000000;
            this.numDonGia.Size = new System.Drawing.Size(130, 26);

            this.lblKho.Location = new System.Drawing.Point(250, 54);
            this.lblKho.Size = new System.Drawing.Size(65, 23);
            this.lblKho.Text = "Tồn kho:";

            this.numTonKho.Location = new System.Drawing.Point(320, 51);
            this.numTonKho.Maximum = 10000;
            this.numTonKho.Size = new System.Drawing.Size(90, 26);

            this.btnThem.Location = new System.Drawing.Point(430, 49);
            this.btnThem.Size = new System.Drawing.Size(75, 30);
            this.btnThem.Text = "Thêm";
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);

            this.btnSua.Location = new System.Drawing.Point(515, 49);
            this.btnSua.Size = new System.Drawing.Size(75, 30);
            this.btnSua.Text = "Sửa";
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);

            this.btnXoa.Location = new System.Drawing.Point(600, 49);
            this.btnXoa.Size = new System.Drawing.Size(75, 30);
            this.btnXoa.Text = "Xóa";
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);

            this.dgvMenu.AllowUserToAddRows = false;
            this.dgvMenu.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMenu.Location = new System.Drawing.Point(16, 92);
            this.dgvMenu.ReadOnly = true;
            this.dgvMenu.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMenu.Size = new System.Drawing.Size(660, 310);
            this.dgvMenu.SelectionChanged += new System.EventHandler(this.dgvMenu_SelectionChanged);

            this.ClientSize = new System.Drawing.Size(692, 418);
            this.Controls.Add(this.dgvMenu);
            this.Controls.Add(this.btnXoa);
            this.Controls.Add(this.btnSua);
            this.Controls.Add(this.btnThem);
            this.Controls.Add(this.numTonKho);
            this.Controls.Add(this.lblKho);
            this.Controls.Add(this.numDonGia);
            this.Controls.Add(this.lblGia);
            this.Controls.Add(this.cboLoaiDV);
            this.Controls.Add(this.lblLoai);
            this.Controls.Add(this.txtTenDV);
            this.Controls.Add(this.lblTen);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "frmQuanLyMenu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Quản lý Menu Dịch vụ & Nhập tồn kho";
            this.Load += new System.EventHandler(this.frmQuanLyMenu_Load);

            ((System.ComponentModel.ISupportInitialize)(this.dgvMenu)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDonGia)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTonKho)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.DataGridView dgvMenu;
        private System.Windows.Forms.TextBox txtTenDV;
        private System.Windows.Forms.ComboBox cboLoaiDV;
        private System.Windows.Forms.NumericUpDown numDonGia;
        private System.Windows.Forms.NumericUpDown numTonKho;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Label lblTen;
        private System.Windows.Forms.Label lblLoai;
        private System.Windows.Forms.Label lblGia;
        private System.Windows.Forms.Label lblKho;
    }
}