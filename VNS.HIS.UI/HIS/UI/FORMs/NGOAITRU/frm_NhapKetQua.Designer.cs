namespace VNS.HIS.UI.Forms.NGOAITRU
{
	// Token: 0x020000D0 RID: 208
	public partial class frm_NhapKetQua : global::System.Windows.Forms.Form
	{
		// Token: 0x060012E7 RID: 4839 RVA: 0x00259454 File Offset: 0x00257654
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060012E8 RID: 4840 RVA: 0x0025948C File Offset: 0x0025768C
		private void InitializeComponent()
		{
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.Forms.NGOAITRU.frm_NhapKetQua));
			this.statusStrip1 = new global::System.Windows.Forms.StatusStrip();
			this.toolStripStatusLabel1 = new global::System.Windows.Forms.ToolStripStatusLabel();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.splitContainer1 = new global::System.Windows.Forms.SplitContainer();
			this.groupBox1 = new global::System.Windows.Forms.GroupBox();
			this.cmdExit = new global::Janus.Windows.EditControls.UIButton();
			this.cmdDelete = new global::Janus.Windows.EditControls.UIButton();
			this.cmdPrint = new global::Janus.Windows.EditControls.UIButton();
			this.cmdSave = new global::Janus.Windows.EditControls.UIButton();
			this.dtpNgaytraketqua = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.label10 = new global::System.Windows.Forms.Label();
			this.txtThongbao = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtidbenhnhan = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label9 = new global::System.Windows.Forms.Label();
			this.label8 = new global::System.Windows.Forms.Label();
			this.label7 = new global::System.Windows.Forms.Label();
			this.label6 = new global::System.Windows.Forms.Label();
			this.label5 = new global::System.Windows.Forms.Label();
			this.label4 = new global::System.Windows.Forms.Label();
			this.label3 = new global::System.Windows.Forms.Label();
			this.label2 = new global::System.Windows.Forms.Label();
			this.label1 = new global::System.Windows.Forms.Label();
			this.txtchandoan = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtphong = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtnamsinh = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtgioitinh = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtdiachi = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txthovaten = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtmathebhyt = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtmaluotkham = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtSoPhieu = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.groupBox2 = new global::System.Windows.Forms.GroupBox();
			this.grdChidinh = new global::Janus.Windows.GridEX.GridEX();
			this.statusStrip1.SuspendLayout();
			this.panel1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer1).BeginInit();
			this.splitContainer1.Panel1.SuspendLayout();
			this.splitContainer1.Panel2.SuspendLayout();
			this.splitContainer1.SuspendLayout();
			this.groupBox1.SuspendLayout();
			this.groupBox2.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdChidinh).BeginInit();
			base.SuspendLayout();
			this.statusStrip1.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.toolStripStatusLabel1
			});
			this.statusStrip1.Location = new global::System.Drawing.Point(0, 515);
			this.statusStrip1.Name = "statusStrip1";
			this.statusStrip1.Size = new global::System.Drawing.Size(638, 22);
			this.statusStrip1.TabIndex = 0;
			this.statusStrip1.Text = "statusStrip1";
			this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
			this.toolStripStatusLabel1.Size = new global::System.Drawing.Size(110, 17);
			this.toolStripStatusLabel1.Text = "Ctrl+S(Lưu kết quả)";
			this.panel1.Controls.Add(this.splitContainer1);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel1.Location = new global::System.Drawing.Point(0, 0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(638, 515);
			this.panel1.TabIndex = 1;
			this.splitContainer1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.splitContainer1.Location = new global::System.Drawing.Point(0, 0);
			this.splitContainer1.Name = "splitContainer1";
			this.splitContainer1.Orientation = global::System.Windows.Forms.Orientation.Horizontal;
			this.splitContainer1.Panel1.Controls.Add(this.groupBox1);
			this.splitContainer1.Panel2.Controls.Add(this.groupBox2);
			this.splitContainer1.Size = new global::System.Drawing.Size(638, 515);
			this.splitContainer1.SplitterDistance = 210;
			this.splitContainer1.SplitterWidth = 5;
			this.splitContainer1.TabIndex = 0;
			this.groupBox1.Controls.Add(this.cmdExit);
			this.groupBox1.Controls.Add(this.cmdDelete);
			this.groupBox1.Controls.Add(this.cmdPrint);
			this.groupBox1.Controls.Add(this.cmdSave);
			this.groupBox1.Controls.Add(this.dtpNgaytraketqua);
			this.groupBox1.Controls.Add(this.label10);
			this.groupBox1.Controls.Add(this.txtThongbao);
			this.groupBox1.Controls.Add(this.txtidbenhnhan);
			this.groupBox1.Controls.Add(this.label9);
			this.groupBox1.Controls.Add(this.label8);
			this.groupBox1.Controls.Add(this.label7);
			this.groupBox1.Controls.Add(this.label6);
			this.groupBox1.Controls.Add(this.label5);
			this.groupBox1.Controls.Add(this.label4);
			this.groupBox1.Controls.Add(this.label3);
			this.groupBox1.Controls.Add(this.label2);
			this.groupBox1.Controls.Add(this.label1);
			this.groupBox1.Controls.Add(this.txtchandoan);
			this.groupBox1.Controls.Add(this.txtphong);
			this.groupBox1.Controls.Add(this.txtnamsinh);
			this.groupBox1.Controls.Add(this.txtgioitinh);
			this.groupBox1.Controls.Add(this.txtdiachi);
			this.groupBox1.Controls.Add(this.txthovaten);
			this.groupBox1.Controls.Add(this.txtmathebhyt);
			this.groupBox1.Controls.Add(this.txtmaluotkham);
			this.groupBox1.Controls.Add(this.txtSoPhieu);
			this.groupBox1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.groupBox1.Location = new global::System.Drawing.Point(0, 0);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new global::System.Drawing.Size(638, 210);
			this.groupBox1.TabIndex = 0;
			this.groupBox1.TabStop = false;
			this.groupBox1.Text = "Thông tin tìm kiếm";
			this.cmdExit.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdExit.Font = new global::System.Drawing.Font("Arial", 9f);
			this.cmdExit.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdExit.Location = new global::System.Drawing.Point(429, 172);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(100, 30);
			this.cmdExit.TabIndex = 25;
			this.cmdExit.Text = "Thoát";
			this.cmdExit.ToolTipText = "Bạn nhấn nút in phiếu để thực hiện in phiếu xét nghiệm cho bệnh nhân";
			this.cmdExit.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdExit.Click += new global::System.EventHandler(this.cmdExit_Click);
			this.cmdDelete.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdDelete.Font = new global::System.Drawing.Font("Arial", 9f);
			this.cmdDelete.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdDelete.Location = new global::System.Drawing.Point(217, 172);
			this.cmdDelete.Name = "cmdDelete";
			this.cmdDelete.Size = new global::System.Drawing.Size(100, 30);
			this.cmdDelete.TabIndex = 24;
			this.cmdDelete.Text = "Xóa kết quả";
			this.cmdDelete.ToolTipText = "Bạn nhấn nút in phiếu để thực hiện in phiếu xét nghiệm cho bệnh nhân";
			this.cmdDelete.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdDelete.Click += new global::System.EventHandler(this.cmdDelete_Click);
			this.cmdPrint.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdPrint.Font = new global::System.Drawing.Font("Arial", 9f);
			this.cmdPrint.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdPrint.Location = new global::System.Drawing.Point(323, 172);
			this.cmdPrint.Name = "cmdPrint";
			this.cmdPrint.Size = new global::System.Drawing.Size(100, 30);
			this.cmdPrint.TabIndex = 23;
			this.cmdPrint.Text = "In kết quả";
			this.cmdPrint.ToolTipText = "Bạn nhấn nút in phiếu để thực hiện in phiếu xét nghiệm cho bệnh nhân";
			this.cmdPrint.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdPrint.Click += new global::System.EventHandler(this.cmdPrint_Click);
			this.cmdSave.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdSave.Font = new global::System.Drawing.Font("Arial", 9f);
			this.cmdSave.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdSave.Location = new global::System.Drawing.Point(111, 172);
			this.cmdSave.Name = "cmdSave";
			this.cmdSave.Size = new global::System.Drawing.Size(100, 30);
			this.cmdSave.TabIndex = 22;
			this.cmdSave.Text = "Lưu kết quả";
			this.cmdSave.ToolTipText = "Bạn nhấn nút in phiếu để thực hiện in phiếu xét nghiệm cho bệnh nhân";
			this.cmdSave.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdSave.Click += new global::System.EventHandler(this.cmdSave_Click);
			this.dtpNgaytraketqua.CustomFormat = "dd/MM/yyyy HH:mm";
			this.dtpNgaytraketqua.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtpNgaytraketqua.DropDownCalendar.Name = "";
			this.dtpNgaytraketqua.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtpNgaytraketqua.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtpNgaytraketqua.Location = new global::System.Drawing.Point(456, 141);
			this.dtpNgaytraketqua.Name = "dtpNgaytraketqua";
			this.dtpNgaytraketqua.ShowUpDown = true;
			this.dtpNgaytraketqua.Size = new global::System.Drawing.Size(140, 21);
			this.dtpNgaytraketqua.TabIndex = 21;
			this.dtpNgaytraketqua.Value = new global::System.DateTime(2014, 9, 28, 0, 0, 0, 0);
			this.dtpNgaytraketqua.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.label10.AutoSize = true;
			this.label10.Location = new global::System.Drawing.Point(359, 144);
			this.label10.Name = "label10";
			this.label10.Size = new global::System.Drawing.Size(98, 15);
			this.label10.TabIndex = 19;
			this.label10.Text = "Ngày trả kết quả:";
			this.txtThongbao.BackColor = global::System.Drawing.Color.White;
			this.txtThongbao.Enabled = false;
			this.txtThongbao.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtThongbao.Location = new global::System.Drawing.Point(84, 140);
			this.txtThongbao.Name = "txtThongbao";
			this.txtThongbao.ReadOnly = true;
			this.txtThongbao.Size = new global::System.Drawing.Size(274, 23);
			this.txtThongbao.TabIndex = 18;
			this.txtThongbao.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtThongbao.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			this.txtidbenhnhan.Location = new global::System.Drawing.Point(532, 12);
			this.txtidbenhnhan.Name = "txtidbenhnhan";
			this.txtidbenhnhan.ReadOnly = true;
			this.txtidbenhnhan.Size = new global::System.Drawing.Size(63, 21);
			this.txtidbenhnhan.TabIndex = 17;
			this.txtidbenhnhan.Visible = false;
			this.label9.AutoSize = true;
			this.label9.Location = new global::System.Drawing.Point(189, 117);
			this.label9.Name = "label9";
			this.label9.Size = new global::System.Drawing.Size(71, 15);
			this.label9.TabIndex = 11;
			this.label9.Text = "Chẩn đoán:";
			this.label8.AutoSize = true;
			this.label8.Location = new global::System.Drawing.Point(35, 117);
			this.label8.Name = "label8";
			this.label8.Size = new global::System.Drawing.Size(46, 15);
			this.label8.TabIndex = 16;
			this.label8.Text = "Phòng:";
			this.label7.AutoSize = true;
			this.label7.Location = new global::System.Drawing.Point(33, 90);
			this.label7.Name = "label7";
			this.label7.Size = new global::System.Drawing.Size(48, 15);
			this.label7.TabIndex = 15;
			this.label7.Text = "Địa chỉ:";
			this.label6.AutoSize = true;
			this.label6.Location = new global::System.Drawing.Point(477, 63);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(64, 15);
			this.label6.TabIndex = 14;
			this.label6.Text = "Năm sinh:";
			this.label5.AutoSize = true;
			this.label5.Location = new global::System.Drawing.Point(362, 63);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(56, 15);
			this.label5.TabIndex = 13;
			this.label5.Text = "Giới tính:";
			this.label4.AutoSize = true;
			this.label4.Location = new global::System.Drawing.Point(20, 63);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(61, 15);
			this.label4.TabIndex = 12;
			this.label4.Text = "Họ và tên:";
			this.label3.AutoSize = true;
			this.label3.Location = new global::System.Drawing.Point(371, 36);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(45, 15);
			this.label3.TabIndex = 11;
			this.label3.Text = "Số thẻ:";
			this.label2.AutoSize = true;
			this.label2.Location = new global::System.Drawing.Point(214, 36);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(44, 15);
			this.label2.TabIndex = 10;
			this.label2.Text = "Mã LK:";
			this.label1.AutoSize = true;
			this.label1.Location = new global::System.Drawing.Point(37, 36);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(44, 15);
			this.label1.TabIndex = 9;
			this.label1.Text = "Mã LK:";
			this.txtchandoan.Location = new global::System.Drawing.Point(266, 113);
			this.txtchandoan.Name = "txtchandoan";
			this.txtchandoan.ReadOnly = true;
			this.txtchandoan.Size = new global::System.Drawing.Size(329, 21);
			this.txtchandoan.TabIndex = 8;
			this.txtchandoan.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			this.txtphong.Location = new global::System.Drawing.Point(84, 113);
			this.txtphong.Name = "txtphong";
			this.txtphong.ReadOnly = true;
			this.txtphong.Size = new global::System.Drawing.Size(105, 21);
			this.txtphong.TabIndex = 7;
			this.txtphong.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			this.txtnamsinh.Location = new global::System.Drawing.Point(541, 60);
			this.txtnamsinh.Name = "txtnamsinh";
			this.txtnamsinh.ReadOnly = true;
			this.txtnamsinh.Size = new global::System.Drawing.Size(54, 21);
			this.txtnamsinh.TabIndex = 6;
			this.txtnamsinh.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			this.txtgioitinh.Location = new global::System.Drawing.Point(420, 60);
			this.txtgioitinh.Name = "txtgioitinh";
			this.txtgioitinh.ReadOnly = true;
			this.txtgioitinh.Size = new global::System.Drawing.Size(57, 21);
			this.txtgioitinh.TabIndex = 5;
			this.txtgioitinh.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			this.txtdiachi.Location = new global::System.Drawing.Point(84, 87);
			this.txtdiachi.Name = "txtdiachi";
			this.txtdiachi.ReadOnly = true;
			this.txtdiachi.Size = new global::System.Drawing.Size(511, 21);
			this.txtdiachi.TabIndex = 4;
			this.txtdiachi.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			this.txthovaten.Location = new global::System.Drawing.Point(84, 60);
			this.txthovaten.Name = "txthovaten";
			this.txthovaten.ReadOnly = true;
			this.txthovaten.Size = new global::System.Drawing.Size(276, 21);
			this.txthovaten.TabIndex = 3;
			this.txthovaten.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			this.txtmathebhyt.Location = new global::System.Drawing.Point(420, 33);
			this.txtmathebhyt.Name = "txtmathebhyt";
			this.txtmathebhyt.ReadOnly = true;
			this.txtmathebhyt.Size = new global::System.Drawing.Size(175, 21);
			this.txtmathebhyt.TabIndex = 2;
			this.txtmathebhyt.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			this.txtmaluotkham.Location = new global::System.Drawing.Point(266, 33);
			this.txtmaluotkham.Name = "txtmaluotkham";
			this.txtmaluotkham.ReadOnly = true;
			this.txtmaluotkham.Size = new global::System.Drawing.Size(94, 21);
			this.txtmaluotkham.TabIndex = 1;
			this.txtmaluotkham.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			this.txtSoPhieu.BackColor = global::System.Drawing.Color.NavajoWhite;
			this.txtSoPhieu.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSoPhieu.Location = new global::System.Drawing.Point(84, 33);
			this.txtSoPhieu.Name = "txtSoPhieu";
			this.txtSoPhieu.Size = new global::System.Drawing.Size(105, 23);
			this.txtSoPhieu.TabIndex = 0;
			this.txtSoPhieu.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtSoPhieu.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			this.txtSoPhieu.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.txtSoPhieu_KeyDown);
			this.groupBox2.Controls.Add(this.grdChidinh);
			this.groupBox2.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.groupBox2.Location = new global::System.Drawing.Point(0, 0);
			this.groupBox2.Name = "groupBox2";
			this.groupBox2.Size = new global::System.Drawing.Size(638, 300);
			this.groupBox2.TabIndex = 1;
			this.groupBox2.TabStop = false;
			this.groupBox2.Text = "Thông tin chỉ định";
			this.grdChidinh.ColumnAutoResize = true;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdChidinh_DesignTimeLayout.LayoutString");
			this.grdChidinh.DesignTimeLayout = gridEXLayout;
			this.grdChidinh.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdChidinh.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdChidinh.GroupByBoxVisible = false;
			this.grdChidinh.Location = new global::System.Drawing.Point(3, 17);
			this.grdChidinh.Name = "grdChidinh";
			this.grdChidinh.RecordNavigator = true;
			this.grdChidinh.RowHeaderContent = global::Janus.Windows.GridEX.RowHeaderContent.RowIndex;
			this.grdChidinh.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdChidinh.Size = new global::System.Drawing.Size(632, 280);
			this.grdChidinh.TabIndex = 0;
			this.grdChidinh.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			this.grdChidinh.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.grdChidinh_KeyDown);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(7f, 15f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(638, 537);
			base.Controls.Add(this.panel1);
			base.Controls.Add(this.statusStrip1);
			this.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			base.Icon = (global::System.Drawing.Icon)componentResourceManager.GetObject("$this.Icon");
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_NhapKetQua";
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "Nhập kết quả ";
			base.Load += new global::System.EventHandler(this.frm_NhapKetQua_Load);
			this.statusStrip1.ResumeLayout(false);
			this.statusStrip1.PerformLayout();
			this.panel1.ResumeLayout(false);
			this.splitContainer1.Panel1.ResumeLayout(false);
			this.splitContainer1.Panel2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer1).EndInit();
			this.splitContainer1.ResumeLayout(false);
			this.groupBox1.ResumeLayout(false);
			this.groupBox1.PerformLayout();
			this.groupBox2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdChidinh).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04002032 RID: 8242
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04002033 RID: 8243
		private global::System.Windows.Forms.StatusStrip statusStrip1;

		// Token: 0x04002034 RID: 8244
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x04002035 RID: 8245
		private global::System.Windows.Forms.SplitContainer splitContainer1;

		// Token: 0x04002036 RID: 8246
		private global::System.Windows.Forms.GroupBox groupBox1;

		// Token: 0x04002037 RID: 8247
		private global::System.Windows.Forms.Label label9;

		// Token: 0x04002038 RID: 8248
		private global::System.Windows.Forms.Label label8;

		// Token: 0x04002039 RID: 8249
		private global::System.Windows.Forms.Label label7;

		// Token: 0x0400203A RID: 8250
		private global::System.Windows.Forms.Label label6;

		// Token: 0x0400203B RID: 8251
		private global::System.Windows.Forms.Label label5;

		// Token: 0x0400203C RID: 8252
		private global::System.Windows.Forms.Label label4;

		// Token: 0x0400203D RID: 8253
		private global::System.Windows.Forms.Label label3;

		// Token: 0x0400203E RID: 8254
		private global::System.Windows.Forms.Label label2;

		// Token: 0x0400203F RID: 8255
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04002040 RID: 8256
		private global::Janus.Windows.GridEX.EditControls.EditBox txtchandoan;

		// Token: 0x04002041 RID: 8257
		private global::Janus.Windows.GridEX.EditControls.EditBox txtphong;

		// Token: 0x04002042 RID: 8258
		private global::Janus.Windows.GridEX.EditControls.EditBox txtnamsinh;

		// Token: 0x04002043 RID: 8259
		private global::Janus.Windows.GridEX.EditControls.EditBox txtgioitinh;

		// Token: 0x04002044 RID: 8260
		private global::Janus.Windows.GridEX.EditControls.EditBox txtdiachi;

		// Token: 0x04002045 RID: 8261
		private global::Janus.Windows.GridEX.EditControls.EditBox txthovaten;

		// Token: 0x04002046 RID: 8262
		private global::Janus.Windows.GridEX.EditControls.EditBox txtmathebhyt;

		// Token: 0x04002047 RID: 8263
		private global::Janus.Windows.GridEX.EditControls.EditBox txtmaluotkham;

		// Token: 0x04002048 RID: 8264
		private global::Janus.Windows.GridEX.EditControls.EditBox txtSoPhieu;

		// Token: 0x04002049 RID: 8265
		private global::System.Windows.Forms.GroupBox groupBox2;

		// Token: 0x0400204A RID: 8266
		private global::Janus.Windows.GridEX.GridEX grdChidinh;

		// Token: 0x0400204B RID: 8267
		private global::Janus.Windows.GridEX.EditControls.EditBox txtidbenhnhan;

		// Token: 0x0400204C RID: 8268
		private global::System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;

		// Token: 0x0400204D RID: 8269
		private global::Janus.Windows.GridEX.EditControls.EditBox txtThongbao;

		// Token: 0x0400204E RID: 8270
		private global::System.Windows.Forms.Label label10;

		// Token: 0x0400204F RID: 8271
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtpNgaytraketqua;

		// Token: 0x04002050 RID: 8272
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x04002051 RID: 8273
		private global::Janus.Windows.EditControls.UIButton cmdDelete;

		// Token: 0x04002052 RID: 8274
		private global::Janus.Windows.EditControls.UIButton cmdPrint;

		// Token: 0x04002053 RID: 8275
		private global::Janus.Windows.EditControls.UIButton cmdSave;
	}
}
