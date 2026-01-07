namespace VMS.HIS.KSK.Forms
{
	// Token: 0x02000005 RID: 5
	public partial class FrmDanhMucKhachHang : global::System.Windows.Forms.Form
	{
		// Token: 0x06000014 RID: 20 RVA: 0x00002D9C File Offset: 0x00000F9C
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00002DD4 File Offset: 0x00000FD4
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager resources = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VMS.HIS.KSK.Forms.FrmDanhMucKhachHang));
			global::Janus.Windows.GridEX.GridEXLayout grdkhachhang_DesignTimeLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			this.sysColor = new global::System.Windows.Forms.ToolStrip();
			this.cmdNew = new global::System.Windows.Forms.ToolStripButton();
			this.toolStripSeparator1 = new global::System.Windows.Forms.ToolStripSeparator();
			this.cmdEdit = new global::System.Windows.Forms.ToolStripButton();
			this.toolStripSeparator2 = new global::System.Windows.Forms.ToolStripSeparator();
			this.cmdDelete = new global::System.Windows.Forms.ToolStripButton();
			this.toolStripSeparator4 = new global::System.Windows.Forms.ToolStripSeparator();
			this.cmdThoat = new global::System.Windows.Forms.ToolStripButton();
			this.grpKhoaPhong = new global::Janus.Windows.EditControls.UIGroupBox();
			this.grdkhachhang = new global::Janus.Windows.GridEX.GridEX();
			this.sysColor.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grpKhoaPhong).BeginInit();
			this.grpKhoaPhong.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdkhachhang).BeginInit();
			base.SuspendLayout();
			this.sysColor.BackColor = global::System.Drawing.SystemColors.Control;
			this.sysColor.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.cmdNew,
				this.toolStripSeparator1,
				this.cmdEdit,
				this.toolStripSeparator2,
				this.cmdDelete,
				this.toolStripSeparator4,
				this.cmdThoat
			});
			this.sysColor.Location = new global::System.Drawing.Point(0, 0);
			this.sysColor.Name = "sysColor";
			this.sysColor.Size = new global::System.Drawing.Size(1172, 39);
			this.sysColor.TabIndex = 5;
			this.sysColor.Text = "toolStrip1";
			this.cmdNew.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f);
			this.cmdNew.Image = (global::System.Drawing.Image)resources.GetObject("cmdNew.Image");
			this.cmdNew.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdNew.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdNew.Name = "cmdNew";
			this.cmdNew.Size = new global::System.Drawing.Size(144, 36);
			this.cmdNew.Text = "Thêm mới (Ctrl+N)";
			this.cmdNew.Click += new global::System.EventHandler(this.cmdNew_Click);
			this.toolStripSeparator1.Name = "toolStripSeparator1";
			this.toolStripSeparator1.Size = new global::System.Drawing.Size(6, 39);
			this.cmdEdit.Font = new global::System.Drawing.Font("Tahoma", 9f);
			this.cmdEdit.Image = (global::System.Drawing.Image)resources.GetObject("cmdEdit.Image");
			this.cmdEdit.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdEdit.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdEdit.Name = "cmdEdit";
			this.cmdEdit.Size = new global::System.Drawing.Size(107, 36);
			this.cmdEdit.Text = "Sửa(Ctrl+E)";
			this.cmdEdit.Click += new global::System.EventHandler(this.cmdEdit_Click);
			this.toolStripSeparator2.Name = "toolStripSeparator2";
			this.toolStripSeparator2.Size = new global::System.Drawing.Size(6, 39);
			this.cmdDelete.Font = new global::System.Drawing.Font("Tahoma", 9f);
			this.cmdDelete.Image = (global::System.Drawing.Image)resources.GetObject("cmdDelete.Image");
			this.cmdDelete.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdDelete.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdDelete.Name = "cmdDelete";
			this.cmdDelete.Size = new global::System.Drawing.Size(107, 36);
			this.cmdDelete.Text = "Xoá(Ctrl+D)";
			this.cmdDelete.Click += new global::System.EventHandler(this.cmdDelete_Click);
			this.toolStripSeparator4.Name = "toolStripSeparator4";
			this.toolStripSeparator4.Size = new global::System.Drawing.Size(6, 39);
			this.cmdThoat.Font = new global::System.Drawing.Font("Tahoma", 9f);
			this.cmdThoat.Image = (global::System.Drawing.Image)resources.GetObject("cmdThoat.Image");
			this.cmdThoat.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdThoat.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdThoat.Name = "cmdThoat";
			this.cmdThoat.Size = new global::System.Drawing.Size(104, 36);
			this.cmdThoat.Text = "Thoát(Esc)";
			this.cmdThoat.Click += new global::System.EventHandler(this.cmdThoat_Click);
			this.grpKhoaPhong.Controls.Add(this.grdkhachhang);
			this.grpKhoaPhong.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grpKhoaPhong.Font = new global::System.Drawing.Font("Tahoma", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grpKhoaPhong.Location = new global::System.Drawing.Point(0, 39);
			this.grpKhoaPhong.Name = "grpKhoaPhong";
			this.grpKhoaPhong.Size = new global::System.Drawing.Size(1172, 578);
			this.grpKhoaPhong.TabIndex = 30;
			this.grpKhoaPhong.Text = "&Thông tin khách hàng";
			this.grdkhachhang.AlternatingColors = true;
			this.grdkhachhang.BuiltInTextsData = "<LocalizableData ID=\"LocalizableStrings\" Collection=\"true\"><FilterRowInfoText>Lọc thông tin khoa phòng</FilterRowInfoText></LocalizableData>";
			grdkhachhang_DesignTimeLayout.LayoutString = resources.GetString("grdkhachhang_DesignTimeLayout.LayoutString");
			this.grdkhachhang.DesignTimeLayout = grdkhachhang_DesignTimeLayout;
			this.grdkhachhang.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdkhachhang.DynamicFiltering = true;
			this.grdkhachhang.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdkhachhang.FilterRowButtonStyle = global::Janus.Windows.GridEX.FilterRowButtonStyle.ConditionOperatorDropDown;
			this.grdkhachhang.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(255, 255, 192);
			this.grdkhachhang.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdkhachhang.Font = new global::System.Drawing.Font("Tahoma", 9f);
			this.grdkhachhang.GroupByBoxVisible = false;
			this.grdkhachhang.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdkhachhang.Location = new global::System.Drawing.Point(3, 18);
			this.grdkhachhang.Name = "grdkhachhang";
			this.grdkhachhang.RecordNavigator = true;
			this.grdkhachhang.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdkhachhang.Size = new global::System.Drawing.Size(1166, 557);
			this.grdkhachhang.TabIndex = 31;
			this.grdkhachhang.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(7f, 14f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(1172, 617);
			base.Controls.Add(this.grpKhoaPhong);
			base.Controls.Add(this.sysColor);
			this.Font = new global::System.Drawing.Font("Tahoma", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			base.KeyPreview = true;
			base.Name = "FrmDanhMucKhachHang";
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "Danh mục khách hàng";
			base.Load += new global::System.EventHandler(this.FrmDanhMucKhachHang_Load);
			base.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.FrmDanhMucKhachHang_KeyDown);
			this.sysColor.ResumeLayout(false);
			this.sysColor.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grpKhoaPhong).EndInit();
			this.grpKhoaPhong.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdkhachhang).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04000004 RID: 4
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000005 RID: 5
		private global::System.Windows.Forms.ToolStrip sysColor;

		// Token: 0x04000006 RID: 6
		private global::System.Windows.Forms.ToolStripButton cmdNew;

		// Token: 0x04000007 RID: 7
		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator1;

		// Token: 0x04000008 RID: 8
		private global::System.Windows.Forms.ToolStripButton cmdEdit;

		// Token: 0x04000009 RID: 9
		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator2;

		// Token: 0x0400000A RID: 10
		private global::System.Windows.Forms.ToolStripButton cmdDelete;

		// Token: 0x0400000B RID: 11
		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator4;

		// Token: 0x0400000C RID: 12
		private global::System.Windows.Forms.ToolStripButton cmdThoat;

		// Token: 0x0400000D RID: 13
		private global::Janus.Windows.EditControls.UIGroupBox grpKhoaPhong;

		// Token: 0x0400000E RID: 14
		private global::Janus.Windows.GridEX.GridEX grdkhachhang;
	}
}
