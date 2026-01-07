namespace VNS.HIS.UI.NOITRU
{
	// Token: 0x020000EB RID: 235
	public partial class frm_Xemtonghopchiphi : global::System.Windows.Forms.Form
	{
		// Token: 0x060016A3 RID: 5795 RVA: 0x002CA95C File Offset: 0x002C8B5C
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060016A4 RID: 5796 RVA: 0x002CA994 File Offset: 0x002C8B94
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.NOITRU.frm_Xemtonghopchiphi));
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			this.panel10 = new global::System.Windows.Forms.Panel();
			this.cmdPrint = new global::Janus.Windows.EditControls.UIButton();
			this.optNgoaitru = new global::System.Windows.Forms.RadioButton();
			this.optNoitru = new global::System.Windows.Forms.RadioButton();
			this.label7 = new global::System.Windows.Forms.Label();
			this.optAll = new global::System.Windows.Forms.RadioButton();
			this.cmdRefresh = new global::Janus.Windows.EditControls.UIButton();
			this.cmdExit = new global::Janus.Windows.EditControls.UIButton();
			this.baocaO_TIEUDE1 = new global::VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls.BAOCAO_TIEUDE();
			this.grdThongTinChuaThanhToan = new global::Janus.Windows.GridEX.GridEX();
			this.pnlCachthuchienthidulieu = new global::System.Windows.Forms.Panel();
			this.panel10.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdThongTinChuaThanhToan).BeginInit();
			this.pnlCachthuchienthidulieu.SuspendLayout();
			base.SuspendLayout();
			this.panel10.Controls.Add(this.pnlCachthuchienthidulieu);
			this.panel10.Controls.Add(this.cmdPrint);
			this.panel10.Controls.Add(this.cmdRefresh);
			this.panel10.Controls.Add(this.cmdExit);
			this.panel10.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.panel10.Location = new global::System.Drawing.Point(0, 680);
			this.panel10.Name = "panel10";
			this.panel10.Size = new global::System.Drawing.Size(1008, 50);
			this.panel10.TabIndex = 475;
			this.cmdPrint.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdPrint.ButtonStyle = global::Janus.Windows.EditControls.ButtonStyle.Button;
			this.cmdPrint.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdPrint.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdPrint.Image");
			this.cmdPrint.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdPrint.Location = new global::System.Drawing.Point(672, 12);
			this.cmdPrint.Name = "cmdPrint";
			this.cmdPrint.Office2007ColorScheme = global::Janus.Windows.UI.Office2007ColorScheme.Custom;
			this.cmdPrint.Office2007CustomColor = global::System.Drawing.Color.WhiteSmoke;
			this.cmdPrint.Size = new global::System.Drawing.Size(107, 27);
			this.cmdPrint.TabIndex = 280;
			this.cmdPrint.Text = "In phiếu";
			this.optNgoaitru.AutoSize = true;
			this.optNgoaitru.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.optNgoaitru.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			this.optNgoaitru.Location = new global::System.Drawing.Point(349, 17);
			this.optNgoaitru.Name = "optNgoaitru";
			this.optNgoaitru.Size = new global::System.Drawing.Size(76, 19);
			this.optNgoaitru.TabIndex = 279;
			this.optNgoaitru.Text = "Ngoại trú";
			this.optNgoaitru.UseVisualStyleBackColor = true;
			this.optNoitru.AutoSize = true;
			this.optNoitru.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.optNoitru.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			this.optNoitru.Location = new global::System.Drawing.Point(250, 17);
			this.optNoitru.Name = "optNoitru";
			this.optNoitru.Size = new global::System.Drawing.Size(62, 19);
			this.optNoitru.TabIndex = 278;
			this.optNoitru.Text = "Nội trú";
			this.optNoitru.UseVisualStyleBackColor = true;
			this.label7.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label7.Location = new global::System.Drawing.Point(3, 14);
			this.label7.Name = "label7";
			this.label7.Size = new global::System.Drawing.Size(123, 23);
			this.label7.TabIndex = 277;
			this.label7.Text = "Dữ liệu hiển thị";
			this.label7.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.optAll.AutoSize = true;
			this.optAll.Checked = true;
			this.optAll.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.optAll.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			this.optAll.Location = new global::System.Drawing.Point(146, 17);
			this.optAll.Name = "optAll";
			this.optAll.Size = new global::System.Drawing.Size(60, 19);
			this.optAll.TabIndex = 276;
			this.optAll.TabStop = true;
			this.optAll.Text = "Tất cả";
			this.optAll.UseVisualStyleBackColor = true;
			this.cmdRefresh.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdRefresh.Enabled = false;
			this.cmdRefresh.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdRefresh.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdRefresh.Image");
			this.cmdRefresh.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdRefresh.Location = new global::System.Drawing.Point(785, 12);
			this.cmdRefresh.Name = "cmdRefresh";
			this.cmdRefresh.Size = new global::System.Drawing.Size(107, 27);
			this.cmdRefresh.TabIndex = 18;
			this.cmdRefresh.Text = "Refresh(F5)";
			this.cmdExit.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdExit.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdExit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExit.Image");
			this.cmdExit.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdExit.Location = new global::System.Drawing.Point(898, 12);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(107, 27);
			this.cmdExit.TabIndex = 21;
			this.cmdExit.Text = "Thoát";
			this.baocaO_TIEUDE1.BackColor = global::System.Drawing.SystemColors.Control;
			this.baocaO_TIEUDE1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.baocaO_TIEUDE1.Location = new global::System.Drawing.Point(0, 0);
			this.baocaO_TIEUDE1.MA_BAOCAO = "noitru_tonghopchiphiravien";
			this.baocaO_TIEUDE1.Name = "baocaO_TIEUDE1";
			this.baocaO_TIEUDE1.Phimtat = "Bạn có thể sử dụng phím tắt";
			this.baocaO_TIEUDE1.PicImg = (global::System.Drawing.Image)componentResourceManager.GetObject("baocaO_TIEUDE1.PicImg");
			this.baocaO_TIEUDE1.ShortcutAlignment = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.baocaO_TIEUDE1.ShortcutFont = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.baocaO_TIEUDE1.showHelp = false;
			this.baocaO_TIEUDE1.Size = new global::System.Drawing.Size(1008, 30);
			this.baocaO_TIEUDE1.TabIndex = 477;
			this.baocaO_TIEUDE1.TIEUDE = "TỔNG HỢP CHI PHÍ RA VIỆN";
			this.baocaO_TIEUDE1.TitleFont = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grdThongTinChuaThanhToan.AlternatingRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(224, 224, 224);
			this.grdThongTinChuaThanhToan.BuiltInTextsData = "<LocalizableData ID=\"LocalizableStrings\" Collection=\"true\"><RecordNavigator>Số bản ghi:|/</RecordNavigator></LocalizableData>";
			this.grdThongTinChuaThanhToan.CellSelectionMode = global::Janus.Windows.GridEX.CellSelectionMode.SingleCell;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdThongTinChuaThanhToan_DesignTimeLayout.LayoutString");
			this.grdThongTinChuaThanhToan.DesignTimeLayout = gridEXLayout;
			this.grdThongTinChuaThanhToan.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdThongTinChuaThanhToan.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdThongTinChuaThanhToan.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdThongTinChuaThanhToan.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdThongTinChuaThanhToan.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdThongTinChuaThanhToan.FrozenColumns = 10;
			this.grdThongTinChuaThanhToan.GroupByBoxVisible = false;
			this.grdThongTinChuaThanhToan.GroupRowFormatStyle.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold);
			this.grdThongTinChuaThanhToan.GroupRowFormatStyle.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			this.grdThongTinChuaThanhToan.GroupTotalRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(255, 255, 192);
			this.grdThongTinChuaThanhToan.GroupTotals = global::Janus.Windows.GridEX.GroupTotals.Always;
			this.grdThongTinChuaThanhToan.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdThongTinChuaThanhToan.Location = new global::System.Drawing.Point(0, 30);
			this.grdThongTinChuaThanhToan.Name = "grdThongTinChuaThanhToan";
			this.grdThongTinChuaThanhToan.RecordNavigator = true;
			this.grdThongTinChuaThanhToan.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdThongTinChuaThanhToan.SelectedFormatStyle.BackColor = global::System.Drawing.Color.SteelBlue;
			this.grdThongTinChuaThanhToan.Size = new global::System.Drawing.Size(1008, 650);
			this.grdThongTinChuaThanhToan.TabIndex = 478;
			this.grdThongTinChuaThanhToan.TableHeaders = global::Janus.Windows.GridEX.InheritableBoolean.Default;
			this.grdThongTinChuaThanhToan.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdThongTinChuaThanhToan.TotalRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdThongTinChuaThanhToan.TotalRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdThongTinChuaThanhToan.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdThongTinChuaThanhToan.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.pnlCachthuchienthidulieu.Controls.Add(this.label7);
			this.pnlCachthuchienthidulieu.Controls.Add(this.optAll);
			this.pnlCachthuchienthidulieu.Controls.Add(this.optNgoaitru);
			this.pnlCachthuchienthidulieu.Controls.Add(this.optNoitru);
			this.pnlCachthuchienthidulieu.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.pnlCachthuchienthidulieu.Location = new global::System.Drawing.Point(0, 0);
			this.pnlCachthuchienthidulieu.Name = "pnlCachthuchienthidulieu";
			this.pnlCachthuchienthidulieu.Size = new global::System.Drawing.Size(434, 50);
			this.pnlCachthuchienthidulieu.TabIndex = 281;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(1008, 730);
			base.Controls.Add(this.grdThongTinChuaThanhToan);
			base.Controls.Add(this.baocaO_TIEUDE1);
			base.Controls.Add(this.panel10);
			base.KeyPreview = true;
			base.Name = "frm_Xemtonghopchiphi";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Xem thông tin tổng hợp chi phí Bệnh nhân";
			this.panel10.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdThongTinChuaThanhToan).EndInit();
			this.pnlCachthuchienthidulieu.ResumeLayout(false);
			this.pnlCachthuchienthidulieu.PerformLayout();
			base.ResumeLayout(false);
		}

		// Token: 0x0400263A RID: 9786
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x0400263B RID: 9787
		private global::System.Windows.Forms.Panel panel10;

		// Token: 0x0400263C RID: 9788
		private global::Janus.Windows.EditControls.UIButton cmdRefresh;

		// Token: 0x0400263D RID: 9789
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x0400263E RID: 9790
		private global::System.Windows.Forms.RadioButton optNgoaitru;

		// Token: 0x0400263F RID: 9791
		private global::System.Windows.Forms.RadioButton optNoitru;

		// Token: 0x04002640 RID: 9792
		internal global::System.Windows.Forms.Label label7;

		// Token: 0x04002641 RID: 9793
		private global::System.Windows.Forms.RadioButton optAll;

		// Token: 0x04002642 RID: 9794
		private global::Janus.Windows.EditControls.UIButton cmdPrint;

		// Token: 0x04002643 RID: 9795
		private global::VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls.BAOCAO_TIEUDE baocaO_TIEUDE1;

		// Token: 0x04002644 RID: 9796
		private global::Janus.Windows.GridEX.GridEX grdThongTinChuaThanhToan;

		// Token: 0x04002645 RID: 9797
		private global::System.Windows.Forms.Panel pnlCachthuchienthidulieu;
	}
}
