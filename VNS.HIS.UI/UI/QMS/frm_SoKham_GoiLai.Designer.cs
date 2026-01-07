namespace VNS.UI.QMS
{
	// Token: 0x020000FD RID: 253
	public partial class frm_SoKham_GoiLai : global::System.Windows.Forms.Form
	{
		// Token: 0x06001A92 RID: 6802 RVA: 0x0034416C File Offset: 0x0034236C
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06001A93 RID: 6803 RVA: 0x003441A4 File Offset: 0x003423A4
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.UI.QMS.frm_SoKham_GoiLai));
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.cmdReset4me = new global::System.Windows.Forms.Button();
			this.cmdReset = new global::System.Windows.Forms.Button();
			this.grdListGoiLaiSoKham = new global::Janus.Windows.GridEX.GridEX();
			this.toolTip1 = new global::System.Windows.Forms.ToolTip(this.components);
			this.panel1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdListGoiLaiSoKham).BeginInit();
			base.SuspendLayout();
			this.panel1.Controls.Add(this.cmdReset4me);
			this.panel1.Controls.Add(this.cmdReset);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.panel1.Location = new global::System.Drawing.Point(0, 493);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(552, 56);
			this.panel1.TabIndex = 4;
			this.cmdReset4me.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.cmdReset4me.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdReset4me.Location = new global::System.Drawing.Point(271, 0);
			this.cmdReset4me.Name = "cmdReset4me";
			this.cmdReset4me.Size = new global::System.Drawing.Size(278, 56);
			this.cmdReset4me.TabIndex = 4;
			this.cmdReset4me.Text = "Kích hoạt số QMS đang chọn dùng cho chính máy tiếp đón này (F2)";
			this.toolTip1.SetToolTip(this.cmdReset4me, "Kích hoạt số QMS đang chọn dùng cho chính máy tiếp đón này");
			this.cmdReset4me.UseVisualStyleBackColor = true;
			this.cmdReset.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.cmdReset.Font = new global::System.Drawing.Font("Arial", 9f);
			this.cmdReset.Location = new global::System.Drawing.Point(0, 0);
			this.cmdReset.Name = "cmdReset";
			this.cmdReset.Size = new global::System.Drawing.Size(271, 56);
			this.cmdReset.TabIndex = 3;
			this.cmdReset.Text = "Kích hoạt lại các số QMS dùng cho cả các máy tiếp đón khác (F1)";
			this.toolTip1.SetToolTip(this.cmdReset, "Kích hoạt tất cả các số QMS đang chọn để dùng lại(Các máy tiếp đón khác cũng dùng lại được các số QMS này)");
			this.cmdReset.UseVisualStyleBackColor = true;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdListGoiLaiSoKham_DesignTimeLayout.LayoutString");
			this.grdListGoiLaiSoKham.DesignTimeLayout = gridEXLayout;
			this.grdListGoiLaiSoKham.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdListGoiLaiSoKham.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grdListGoiLaiSoKham.GroupByBoxVisible = false;
			this.grdListGoiLaiSoKham.Location = new global::System.Drawing.Point(0, 0);
			this.grdListGoiLaiSoKham.Name = "grdListGoiLaiSoKham";
			this.grdListGoiLaiSoKham.RecordNavigator = true;
			this.grdListGoiLaiSoKham.Size = new global::System.Drawing.Size(552, 493);
			this.grdListGoiLaiSoKham.TabIndex = 5;
			this.grdListGoiLaiSoKham.UseGroupRowSelector = true;
			this.grdListGoiLaiSoKham.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			this.toolTip1.IsBalloon = true;
			this.toolTip1.ToolTipTitle = "Trợ giúp";
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.None;
			base.ClientSize = new global::System.Drawing.Size(552, 549);
			base.Controls.Add(this.grdListGoiLaiSoKham);
			base.Controls.Add(this.panel1);
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_SoKham_GoiLai";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Gọi lại số khám bị hủy hoặc bỏ qua";
			base.Load += new global::System.EventHandler(this.frm_SoKham_GoiLai_Load);
			this.panel1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdListGoiLaiSoKham).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x04002B4D RID: 11085
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04002B4E RID: 11086
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x04002B4F RID: 11087
		private global::System.Windows.Forms.Button cmdReset4me;

		// Token: 0x04002B50 RID: 11088
		private global::System.Windows.Forms.Button cmdReset;

		// Token: 0x04002B51 RID: 11089
		private global::Janus.Windows.GridEX.GridEX grdListGoiLaiSoKham;

		// Token: 0x04002B52 RID: 11090
		private global::System.Windows.Forms.ToolTip toolTip1;
	}
}
