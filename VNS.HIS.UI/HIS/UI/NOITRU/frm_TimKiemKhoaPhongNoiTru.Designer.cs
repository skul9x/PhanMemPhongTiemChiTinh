namespace VNS.HIS.UI.NOITRU
{
	// Token: 0x020000E9 RID: 233
	public partial class frm_TimKiemKhoaPhongNoiTru : global::System.Windows.Forms.Form
	{
		// Token: 0x06001684 RID: 5764 RVA: 0x002C88BC File Offset: 0x002C6ABC
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06001685 RID: 5765 RVA: 0x002C88F4 File Offset: 0x002C6AF4
		private void InitializeComponent()
		{
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.NOITRU.frm_TimKiemKhoaPhongNoiTru));
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.grdKhoaNoiTru = new global::Janus.Windows.GridEX.GridEX();
			this.cmdClose = new global::Janus.Windows.EditControls.UIButton();
			this.cmdChapNhan = new global::Janus.Windows.EditControls.UIButton();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.label1 = new global::System.Windows.Forms.Label();
			this.txtTimKiem = new global::Janus.Windows.GridEX.EditControls.EditBox();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdKhoaNoiTru).BeginInit();
			this.panel1.SuspendLayout();
			base.SuspendLayout();
			this.uiGroupBox1.Controls.Add(this.grdKhoaNoiTru);
			this.uiGroupBox1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.uiGroupBox1.Location = new global::System.Drawing.Point(0, 39);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(541, 327);
			this.uiGroupBox1.TabIndex = 0;
			this.uiGroupBox1.Text = "&Khoa nội trú";
			this.grdKhoaNoiTru.AllowEdit = global::Janus.Windows.GridEX.InheritableBoolean.False;
			this.grdKhoaNoiTru.BuiltInTextsData = "<LocalizableData ID=\"LocalizableStrings\" Collection=\"true\"><FilterRowInfoText>Lọc thông tin mã bệnh ICD-10</FilterRowInfoText></LocalizableData>";
			this.grdKhoaNoiTru.ColumnAutoResize = true;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdKhoaNoiTru_DesignTimeLayout.LayoutString");
			this.grdKhoaNoiTru.DesignTimeLayout = gridEXLayout;
			this.grdKhoaNoiTru.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdKhoaNoiTru.EnterKeyBehavior = global::Janus.Windows.GridEX.EnterKeyBehavior.None;
			this.grdKhoaNoiTru.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grdKhoaNoiTru.GroupByBoxVisible = false;
			this.grdKhoaNoiTru.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdKhoaNoiTru.Location = new global::System.Drawing.Point(3, 16);
			this.grdKhoaNoiTru.Name = "grdKhoaNoiTru";
			this.grdKhoaNoiTru.Size = new global::System.Drawing.Size(535, 308);
			this.grdKhoaNoiTru.TabIndex = 3;
			this.grdKhoaNoiTru.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.grdKhoaNoiTru.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.grdKhoaNoiTru_KeyDown);
			this.cmdClose.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdClose.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdClose.Image");
			this.cmdClose.Location = new global::System.Drawing.Point(440, 372);
			this.cmdClose.Name = "cmdClose";
			this.cmdClose.Size = new global::System.Drawing.Size(97, 27);
			this.cmdClose.TabIndex = 5;
			this.cmdClose.Text = "&Thoát Form";
			this.cmdClose.Click += new global::System.EventHandler(this.cmdClose_Click);
			this.cmdChapNhan.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdChapNhan.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdChapNhan.Image");
			this.cmdChapNhan.Location = new global::System.Drawing.Point(337, 372);
			this.cmdChapNhan.Name = "cmdChapNhan";
			this.cmdChapNhan.Size = new global::System.Drawing.Size(97, 27);
			this.cmdChapNhan.TabIndex = 4;
			this.cmdChapNhan.Text = "&Chấp nhận";
			this.cmdChapNhan.Click += new global::System.EventHandler(this.cmdChapNhan_Click);
			this.panel1.Controls.Add(this.label1);
			this.panel1.Controls.Add(this.txtTimKiem);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.panel1.Location = new global::System.Drawing.Point(0, 0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(541, 39);
			this.panel1.TabIndex = 6;
			this.label1.AutoSize = true;
			this.label1.Location = new global::System.Drawing.Point(12, 12);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(49, 13);
			this.label1.TabIndex = 1;
			this.label1.Text = "&Tìm kiếm";
			this.txtTimKiem.BackColor = global::System.Drawing.Color.FromArgb(0, 192, 192);
			this.txtTimKiem.Font = new global::System.Drawing.Font("Times New Roman", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtTimKiem.Location = new global::System.Drawing.Point(67, 9);
			this.txtTimKiem.Name = "txtTimKiem";
			this.txtTimKiem.Size = new global::System.Drawing.Size(463, 22);
			this.txtTimKiem.TabIndex = 0;
			this.txtTimKiem.TextChanged += new global::System.EventHandler(this.txtTimKiem_TextChanged);
			this.txtTimKiem.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.txtTimKiem_KeyDown);
			this.txtTimKiem.KeyPress += new global::System.Windows.Forms.KeyPressEventHandler(this.txtTimKiem_KeyPress);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(541, 407);
			base.Controls.Add(this.uiGroupBox1);
			base.Controls.Add(this.panel1);
			base.Controls.Add(this.cmdClose);
			base.Controls.Add(this.cmdChapNhan);
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_TimKiemKhoaPhongNoiTru";
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Tìm kiếm khoa nội trú";
			base.Load += new global::System.EventHandler(this.frm_TimKiemKhoaPhongNoiTru_Load);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdKhoaNoiTru).EndInit();
			this.panel1.ResumeLayout(false);
			this.panel1.PerformLayout();
			base.ResumeLayout(false);
		}

		// Token: 0x04002618 RID: 9752
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04002619 RID: 9753
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x0400261A RID: 9754
		private global::Janus.Windows.GridEX.GridEX grdKhoaNoiTru;

		// Token: 0x0400261B RID: 9755
		private global::Janus.Windows.EditControls.UIButton cmdClose;

		// Token: 0x0400261C RID: 9756
		private global::Janus.Windows.EditControls.UIButton cmdChapNhan;

		// Token: 0x0400261D RID: 9757
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x0400261E RID: 9758
		private global::System.Windows.Forms.Label label1;

		// Token: 0x0400261F RID: 9759
		private global::Janus.Windows.GridEX.EditControls.EditBox txtTimKiem;
	}
}
