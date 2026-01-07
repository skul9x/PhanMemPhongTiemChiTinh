namespace VNS.HIS.UI.DANHMUC
{
	// Token: 0x02000078 RID: 120
	public partial class frm_ChonQloiBHYT : global::System.Windows.Forms.Form
	{
		// Token: 0x060007F4 RID: 2036 RVA: 0x001108A4 File Offset: 0x0010EAA4
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060007F5 RID: 2037 RVA: 0x001108DC File Offset: 0x0010EADC
		private void InitializeComponent()
		{
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.DANHMUC.frm_ChonQloiBHYT));
			this.chkCheckAllorNone = new global::System.Windows.Forms.CheckBox();
			this.grdList = new global::Janus.Windows.GridEX.GridEX();
			this.vbLine1 = new global::VNS.UCs.VBLine();
			this.cmdClose = new global::Janus.Windows.EditControls.UIButton();
			this.cmdAccept = new global::Janus.Windows.EditControls.UIButton();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.lblTitle = new global::System.Windows.Forms.Label();
			this.panel2 = new global::System.Windows.Forms.Panel();
			this.lblMsg = new global::System.Windows.Forms.Label();
			this.label2 = new global::System.Windows.Forms.Label();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).BeginInit();
			this.panel1.SuspendLayout();
			base.SuspendLayout();
			this.chkCheckAllorNone.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.chkCheckAllorNone.AutoSize = true;
			this.chkCheckAllorNone.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkCheckAllorNone.Location = new global::System.Drawing.Point(10, 289);
			this.chkCheckAllorNone.Name = "chkCheckAllorNone";
			this.chkCheckAllorNone.Size = new global::System.Drawing.Size(145, 20);
			this.chkCheckAllorNone.TabIndex = 14;
			this.chkCheckAllorNone.Text = "Chọn tất cả/bỏ chọn";
			this.chkCheckAllorNone.UseVisualStyleBackColor = true;
			this.chkCheckAllorNone.CheckedChanged += new global::System.EventHandler(this.chkCheckAllorNone_CheckedChanged);
			this.grdList.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.grdList.ColumnAutoResize = true;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdList_DesignTimeLayout.LayoutString");
			this.grdList.DesignTimeLayout = gridEXLayout;
			this.grdList.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grdList.GroupByBoxVisible = false;
			this.grdList.Location = new global::System.Drawing.Point(6, 75);
			this.grdList.Name = "grdList";
			this.grdList.Size = new global::System.Drawing.Size(445, 208);
			this.grdList.TabIndex = 17;
			this.grdList.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.vbLine1._FontColor = global::System.Drawing.SystemColors.ControlText;
			this.vbLine1.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.vbLine1.BackColor = global::System.Drawing.Color.Transparent;
			this.vbLine1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine1.FontText = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine1.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.vbLine1.Location = new global::System.Drawing.Point(6, 316);
			this.vbLine1.Margin = new global::System.Windows.Forms.Padding(4);
			this.vbLine1.Name = "vbLine1";
			this.vbLine1.Size = new global::System.Drawing.Size(445, 22);
			this.vbLine1.TabIndex = 16;
			this.vbLine1.YourText = "Tính năng";
			this.cmdClose.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdClose.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdClose.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdClose.Image");
			this.cmdClose.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdClose.Location = new global::System.Drawing.Point(231, 345);
			this.cmdClose.Name = "cmdClose";
			this.cmdClose.Size = new global::System.Drawing.Size(103, 30);
			this.cmdClose.TabIndex = 29;
			this.cmdClose.Text = "Hủy bỏ";
			this.cmdAccept.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdAccept.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdAccept.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdAccept.Image");
			this.cmdAccept.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdAccept.Location = new global::System.Drawing.Point(107, 345);
			this.cmdAccept.Name = "cmdAccept";
			this.cmdAccept.Size = new global::System.Drawing.Size(103, 30);
			this.cmdAccept.TabIndex = 28;
			this.cmdAccept.Text = "Đồng ý";
			this.panel1.Controls.Add(this.label2);
			this.panel1.Controls.Add(this.lblTitle);
			this.panel1.Controls.Add(this.panel2);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.panel1.Location = new global::System.Drawing.Point(0, 0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(451, 69);
			this.panel1.TabIndex = 30;
			this.lblTitle.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.lblTitle.Font = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold);
			this.lblTitle.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.lblTitle.Location = new global::System.Drawing.Point(64, 0);
			this.lblTitle.Name = "lblTitle";
			this.lblTitle.Size = new global::System.Drawing.Size(387, 30);
			this.lblTitle.TabIndex = 32;
			this.lblTitle.Text = "CHỌN QUYỀN LỢI BHYT CHO MÃ ĐẦU THẺ DN";
			this.lblTitle.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.panel2.BackgroundImage = (global::System.Drawing.Image)componentResourceManager.GetObject("panel2.BackgroundImage");
			this.panel2.BackgroundImageLayout = global::System.Windows.Forms.ImageLayout.Stretch;
			this.panel2.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.panel2.Location = new global::System.Drawing.Point(0, 0);
			this.panel2.Name = "panel2";
			this.panel2.Size = new global::System.Drawing.Size(64, 69);
			this.panel2.TabIndex = 31;
			this.lblMsg.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblMsg.Location = new global::System.Drawing.Point(160, 289);
			this.lblMsg.Name = "lblMsg";
			this.lblMsg.Size = new global::System.Drawing.Size(287, 37);
			this.lblMsg.TabIndex = 31;
			this.lblMsg.Text = "Msg";
			this.lblMsg.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label2.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.label2.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label2.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.label2.Location = new global::System.Drawing.Point(64, 30);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(387, 39);
			this.label2.TabIndex = 33;
			this.label2.Text = "Chọn quyền lợi BHYT -->Nhập phần trăm BHYT-->Nhấn nút Đồng ý";
			this.label2.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(451, 377);
			base.Controls.Add(this.lblMsg);
			base.Controls.Add(this.panel1);
			base.Controls.Add(this.cmdClose);
			base.Controls.Add(this.cmdAccept);
			base.Controls.Add(this.grdList);
			base.Controls.Add(this.vbLine1);
			base.Controls.Add(this.chkCheckAllorNone);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_ChonQloiBHYT";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Chọn quyền lợi BHYT";
			base.Load += new global::System.EventHandler(this.frm_ChonQloiBHYT_Load);
			base.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.frm_ChonQloiBHYT_KeyDown);
			((global::System.ComponentModel.ISupportInitialize)this.grdList).EndInit();
			this.panel1.ResumeLayout(false);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04000F28 RID: 3880
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000F29 RID: 3881
		private global::VNS.UCs.VBLine vbLine1;

		// Token: 0x04000F2A RID: 3882
		private global::System.Windows.Forms.CheckBox chkCheckAllorNone;

		// Token: 0x04000F2B RID: 3883
		private global::Janus.Windows.GridEX.GridEX grdList;

		// Token: 0x04000F2C RID: 3884
		private global::Janus.Windows.EditControls.UIButton cmdClose;

		// Token: 0x04000F2D RID: 3885
		private global::Janus.Windows.EditControls.UIButton cmdAccept;

		// Token: 0x04000F2E RID: 3886
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x04000F2F RID: 3887
		private global::System.Windows.Forms.Label lblTitle;

		// Token: 0x04000F30 RID: 3888
		private global::System.Windows.Forms.Panel panel2;

		// Token: 0x04000F31 RID: 3889
		private global::System.Windows.Forms.Label lblMsg;

		// Token: 0x04000F32 RID: 3890
		private global::System.Windows.Forms.Label label2;
	}
}
