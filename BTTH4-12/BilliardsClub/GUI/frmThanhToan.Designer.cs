namespace GUI
{
    partial class frmThanhToan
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
            this.lblHeader = new System.Windows.Forms.Label();
            this.lblTenBan = new System.Windows.Forms.Label();
            this.lblThoiGian = new System.Windows.Forms.Label();
            this.lblChiTietGio = new System.Windows.Forms.Label();
            this.lblTienGio = new System.Windows.Forms.Label();
            this.lblTienDichVu = new System.Windows.Forms.Label();
            this.lblGiamGia = new System.Windows.Forms.Label();
            this.txtGiamGia = new System.Windows.Forms.TextBox();
            this.lblTongThanhToan = new System.Windows.Forms.Label();
            this.btnXacNhan = new System.Windows.Forms.Button();
            this.btnHuy = new System.Windows.Forms.Button();
            this.SuspendLayout();

            this.lblHeader.BackColor = System.Drawing.Color.FromArgb(24, 34, 56);
            this.lblHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblHeader.ForeColor = System.Drawing.Color.White;
            this.lblHeader.Height = 48;
            this.lblHeader.Text = "XÁC NHẬN THANH TOÁN HÓA ĐƠN";
            this.lblHeader.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblTenBan.AutoSize = true;
            this.lblTenBan.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTenBan.Location = new System.Drawing.Point(24, 65);

            this.lblThoiGian.AutoSize = true;
            this.lblThoiGian.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblThoiGian.Location = new System.Drawing.Point(24, 98);

            this.lblChiTietGio.AutoSize = true;
            this.lblChiTietGio.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblChiTietGio.Location = new System.Drawing.Point(24, 128);

            this.lblTienGio.AutoSize = true;
            this.lblTienGio.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblTienGio.Location = new System.Drawing.Point(24, 165);

            this.lblTienDichVu.AutoSize = true;
            this.lblTienDichVu.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblTienDichVu.Location = new System.Drawing.Point(24, 198);

            this.lblGiamGia.AutoSize = true;
            this.lblGiamGia.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblGiamGia.Location = new System.Drawing.Point(24, 236);
            this.lblGiamGia.Text = "Giảm giá (VNĐ):";

            this.txtGiamGia.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtGiamGia.Location = new System.Drawing.Point(165, 233);
            this.txtGiamGia.Size = new System.Drawing.Size(210, 30);
            this.txtGiamGia.Text = "0";
            this.txtGiamGia.TextChanged += new System.EventHandler(this.txtGiamGia_TextChanged);

            this.lblTongThanhToan.AutoSize = true;
            this.lblTongThanhToan.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTongThanhToan.ForeColor = System.Drawing.Color.Crimson;
            this.lblTongThanhToan.Location = new System.Drawing.Point(24, 282);

            this.btnXacNhan.BackColor = System.Drawing.Color.FromArgb(40, 167, 69);
            this.btnXacNhan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXacNhan.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnXacNhan.ForeColor = System.Drawing.Color.White;
            this.btnXacNhan.Location = new System.Drawing.Point(65, 335);
            this.btnXacNhan.Size = new System.Drawing.Size(145, 40);
            this.btnXacNhan.Text = "Xác nhận thu tiền";
            this.btnXacNhan.Click += new System.EventHandler(this.btnXacNhan_Click);

            this.btnHuy.BackColor = System.Drawing.Color.Gray;
            this.btnHuy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHuy.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnHuy.ForeColor = System.Drawing.Color.White;
            this.btnHuy.Location = new System.Drawing.Point(230, 335);
            this.btnHuy.Size = new System.Drawing.Size(120, 40);
            this.btnHuy.Text = "Hủy";
            this.btnHuy.Click += new System.EventHandler(this.btnHuy_Click);

            this.ClientSize = new System.Drawing.Size(420, 400);
            this.Controls.Add(this.btnHuy);
            this.Controls.Add(this.btnXacNhan);
            this.Controls.Add(this.lblTongThanhToan);
            this.Controls.Add(this.txtGiamGia);
            this.Controls.Add(this.lblGiamGia);
            this.Controls.Add(this.lblTienDichVu);
            this.Controls.Add(this.lblTienGio);
            this.Controls.Add(this.lblChiTietGio);
            this.Controls.Add(this.lblThoiGian);
            this.Controls.Add(this.lblTenBan);
            this.Controls.Add(this.lblHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmThanhToan";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Thanh toán hóa đơn";
            this.Load += new System.EventHandler(this.frmThanhToan_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Label lblTenBan;
        private System.Windows.Forms.Label lblThoiGian;
        private System.Windows.Forms.Label lblChiTietGio;
        private System.Windows.Forms.Label lblTienGio;
        private System.Windows.Forms.Label lblTienDichVu;
        private System.Windows.Forms.Label lblGiamGia;
        private System.Windows.Forms.TextBox txtGiamGia;
        private System.Windows.Forms.Label lblTongThanhToan;
        private System.Windows.Forms.Button btnXacNhan;
        private System.Windows.Forms.Button btnHuy;
    }
}