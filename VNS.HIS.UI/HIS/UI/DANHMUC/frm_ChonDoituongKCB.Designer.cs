namespace VNS.HIS.UI.DANHMUC
{
	// Token: 0x02000080 RID: 128
	public partial class frm_ChonDoituongKCB : global::System.Windows.Forms.Form
	{
		// Token: 0x060008E6 RID: 2278 RVA: 0x001244D8 File Offset: 0x001226D8
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060008E7 RID: 2279 RVA: 0x00124510 File Offset: 0x00122710
		private void InitializeComponent()
		{
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.DANHMUC.frm_ChonDoituongKCB));
			this.chkCheckAllorNone = new global::System.Windows.Forms.CheckBox();
			this.grdObjectTypeList = new global::Janus.Windows.GridEX.GridEX();
			this.vbLine1 = new global::VNS.UCs.VBLine();
			this.cmdClose = new global::Janus.Windows.EditControls.UIButton();
			this.cmdAccept = new global::Janus.Windows.EditControls.UIButton();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.label1 = new global::System.Windows.Forms.Label();
			this.panel2 = new global::System.Windows.Forms.Panel();
			((global::System.ComponentModel.ISupportInitialize)this.grdObjectTypeList).BeginInit();
			this.panel1.SuspendLayout();
			base.SuspendLayout();
			this.chkCheckAllorNone.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.chkCheckAllorNone.AutoSize = true;
			this.chkCheckAllorNone.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkCheckAllorNone.Location = new global::System.Drawing.Point(6, 289);
			this.chkCheckAllorNone.Name = "chkCheckAllorNone";
			this.chkCheckAllorNone.Size = new global::System.Drawing.Size(145, 20);
			this.chkCheckAllorNone.TabIndex = 14;
			this.chkCheckAllorNone.Text = "Chọn tất cả/bỏ chọn";
			this.chkCheckAllorNone.UseVisualStyleBackColor = true;
			this.chkCheckAllorNone.CheckedChanged += new global::System.EventHandler(this.chkCheckAllorNone_CheckedChanged);
			this.grdObjectTypeList.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.grdObjectTypeList.ColumnAutoResize = true;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdObjectTypeList_DesignTimeLayout.LayoutString");
			this.grdObjectTypeList.DesignTimeLayout = gridEXLayout;
			this.grdObjectTypeList.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grdObjectTypeList.GroupByBoxVisible = false;
			this.grdObjectTypeList.Location = new global::System.Drawing.Point(6, 75);
			this.grdObjectTypeList.Name = "grdObjectTypeList";
			this.grdObjectTypeList.Size = new global::System.Drawing.Size(584, 208);
			this.grdObjectTypeList.TabIndex = 17;
			this.grdObjectTypeList.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.vbLine1._FontColor = global::System.Drawing.SystemColors.ControlText;
			this.vbLine1.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.vbLine1.BackColor = global::System.Drawing.Color.Transparent;
			this.vbLine1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine1.FontText = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine1.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.vbLine1.Location = new global::System.Drawing.Point(6, 316);
			this.vbLine1.Margin = new global::System.Windows.Forms.Padding(4);
			this.vbLine1.Name = "vbLine1";
			this.vbLine1.Size = new global::System.Drawing.Size(584, 22);
			this.vbLine1.TabIndex = 16;
			this.vbLine1.YourText = "Tính năng";
			this.cmdClose.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdClose.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdClose.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdClose.Image");
			this.cmdClose.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdClose.Location = new global::System.Drawing.Point(301, 340);
			this.cmdClose.Name = "cmdClose";
			this.cmdClose.Size = new global::System.Drawing.Size(103, 30);
			this.cmdClose.TabIndex = 29;
			this.cmdClose.Text = "Hủy bỏ";
			this.cmdAccept.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdAccept.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdAccept.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdAccept.Image");
			this.cmdAccept.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdAccept.Location = new global::System.Drawing.Point(177, 340);
			this.cmdAccept.Name = "cmdAccept";
			this.cmdAccept.Size = new global::System.Drawing.Size(103, 30);
			this.cmdAccept.TabIndex = 28;
			this.cmdAccept.Text = "Đồng ý";
			this.panel1.Controls.Add(this.label1);
			this.panel1.Controls.Add(this.panel2);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.panel1.Location = new global::System.Drawing.Point(0, 0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(590, 69);
			this.panel1.TabIndex = 30;
			this.label1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.label1.Font = new global::System.Drawing.Font("Arial", 15.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.label1.Location = new global::System.Drawing.Point(64, 0);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(526, 69);
			this.label1.TabIndex = 32;
			this.label1.Text = "CHỌN ĐỐI TƯỢNG KHÁM CHỮA BỆNH";
			this.label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.panel2.BackgroundImage = (global::System.Drawing.Image)componentResourceManager.GetObject("panel2.BackgroundImage");
			this.panel2.BackgroundImageLayout = global::System.Windows.Forms.ImageLayout.Stretch;
			this.panel2.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.panel2.Location = new global::System.Drawing.Point(0, 0);
			this.panel2.Name = "panel2";
			this.panel2.Size = new global::System.Drawing.Size(64, 69);
			this.panel2.TabIndex = 31;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(590, 377);
			base.Controls.Add(this.panel1);
			base.Controls.Add(this.cmdClose);
			base.Controls.Add(this.cmdAccept);
			base.Controls.Add(this.grdObjectTypeList);
			base.Controls.Add(this.vbLine1);
			base.Controls.Add(this.chkCheckAllorNone);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_ChonDoituongKCB";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Danh mục đối tượng khám chữa bệnh";
			base.Load += new global::System.EventHandler(this.frm_ChonDoituongKCB_Load);
			base.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.frm_ChonDoituongKCB_KeyDown);
			((global::System.ComponentModel.ISupportInitialize)this.grdObjectTypeList).EndInit();
			this.panel1.ResumeLayout(false);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04001074 RID: 4212
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04001075 RID: 4213
		private global::VNS.UCs.VBLine vbLine1;

		// Token: 0x04001076 RID: 4214
		private global::System.Windows.Forms.CheckBox chkCheckAllorNone;

		// Token: 0x04001077 RID: 4215
		private global::Janus.Windows.GridEX.GridEX grdObjectTypeList;

		// Token: 0x04001078 RID: 4216
		private global::Janus.Windows.EditControls.UIButton cmdClose;

		// Token: 0x04001079 RID: 4217
		private global::Janus.Windows.EditControls.UIButton cmdAccept;

		// Token: 0x0400107A RID: 4218
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x0400107B RID: 4219
		private global::System.Windows.Forms.Label label1;

		// Token: 0x0400107C RID: 4220
		private global::System.Windows.Forms.Panel panel2;
	}
}
