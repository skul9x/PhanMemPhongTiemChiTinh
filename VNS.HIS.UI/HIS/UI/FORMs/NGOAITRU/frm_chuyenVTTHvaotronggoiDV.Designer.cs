namespace VNS.HIS.UI.Forms.NGOAITRU
{
	// Token: 0x020000CD RID: 205
	public partial class frm_chuyenVTTHvaotronggoiDV : global::System.Windows.Forms.Form
	{
		// Token: 0x060012A7 RID: 4775 RVA: 0x0024C29C File Offset: 0x0024A49C
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060012A8 RID: 4776 RVA: 0x0024C2D4 File Offset: 0x0024A4D4
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.Forms.NGOAITRU.frm_chuyenVTTHvaotronggoiDV));
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout2 = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout3 = new global::Janus.Windows.GridEX.GridEXLayout();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.label4 = new global::System.Windows.Forms.Label();
			this.panel4 = new global::System.Windows.Forms.Panel();
			this.panel2 = new global::System.Windows.Forms.Panel();
			this.cmdHuy = new global::Janus.Windows.EditControls.UIButton();
			this.cmdAccept = new global::Janus.Windows.EditControls.UIButton();
			this.panel3 = new global::System.Windows.Forms.Panel();
			this.grdVTTH_tronggoi = new global::Janus.Windows.GridEX.GridEX();
			this.label3 = new global::System.Windows.Forms.Label();
			this.grdGoidichvu = new global::Janus.Windows.GridEX.GridEX();
			this.label2 = new global::System.Windows.Forms.Label();
			this.label1 = new global::System.Windows.Forms.Label();
			this.grdVTTH = new global::Janus.Windows.GridEX.GridEX();
			this.contextMenuStrip1 = new global::System.Windows.Forms.ContextMenuStrip(this.components);
			this.mnuMoveto = new global::System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem1 = new global::System.Windows.Forms.ToolStripSeparator();
			this.mnuDeleteCheckedItems = new global::System.Windows.Forms.ToolStripMenuItem();
			this.contextMenuStrip2 = new global::System.Windows.Forms.ContextMenuStrip(this.components);
			this.mnuRestore = new global::System.Windows.Forms.ToolStripMenuItem();
			this.toolStripSeparator1 = new global::System.Windows.Forms.ToolStripSeparator();
			this.mnuDelItems = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnumoveIn = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnuMoveout = new global::System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem2 = new global::System.Windows.Forms.ToolStripSeparator();
			this.lblMsg = new global::System.Windows.Forms.Label();
			this.panel1.SuspendLayout();
			this.panel2.SuspendLayout();
			this.panel3.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdVTTH_tronggoi).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.grdGoidichvu).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.grdVTTH).BeginInit();
			this.contextMenuStrip1.SuspendLayout();
			this.contextMenuStrip2.SuspendLayout();
			base.SuspendLayout();
			this.panel1.Controls.Add(this.label4);
			this.panel1.Controls.Add(this.panel4);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.panel1.Location = new global::System.Drawing.Point(0, 0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(1008, 59);
			this.panel1.TabIndex = 0;
			this.label4.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.label4.Font = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold);
			this.label4.Location = new global::System.Drawing.Point(58, 0);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(950, 56);
			this.label4.TabIndex = 7;
			this.label4.Text = "ĐIỀU CHỈNH VẬT TƯ TIÊU HAO TRONG GÓI DỊCH VỤ NỘI TRÚ";
			this.label4.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.panel4.BackgroundImage = (global::System.Drawing.Image)componentResourceManager.GetObject("panel4.BackgroundImage");
			this.panel4.BackgroundImageLayout = global::System.Windows.Forms.ImageLayout.Stretch;
			this.panel4.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.panel4.Location = new global::System.Drawing.Point(0, 0);
			this.panel4.Name = "panel4";
			this.panel4.Size = new global::System.Drawing.Size(58, 59);
			this.panel4.TabIndex = 0;
			this.panel2.Controls.Add(this.lblMsg);
			this.panel2.Controls.Add(this.cmdHuy);
			this.panel2.Controls.Add(this.cmdAccept);
			this.panel2.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.panel2.Location = new global::System.Drawing.Point(0, 675);
			this.panel2.Name = "panel2";
			this.panel2.Size = new global::System.Drawing.Size(1008, 55);
			this.panel2.TabIndex = 1;
			this.cmdHuy.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdHuy.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdHuy.Image");
			this.cmdHuy.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdHuy.Location = new global::System.Drawing.Point(866, 8);
			this.cmdHuy.Name = "cmdHuy";
			this.cmdHuy.Size = new global::System.Drawing.Size(134, 37);
			this.cmdHuy.TabIndex = 3;
			this.cmdHuy.Text = "Hủy thay đổi";
			this.cmdAccept.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdAccept.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdAccept.Image");
			this.cmdAccept.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdAccept.Location = new global::System.Drawing.Point(726, 8);
			this.cmdAccept.Name = "cmdAccept";
			this.cmdAccept.Size = new global::System.Drawing.Size(134, 37);
			this.cmdAccept.TabIndex = 2;
			this.cmdAccept.Text = "Chấp nhận";
			this.panel3.Controls.Add(this.grdVTTH_tronggoi);
			this.panel3.Controls.Add(this.label3);
			this.panel3.Controls.Add(this.grdGoidichvu);
			this.panel3.Controls.Add(this.label2);
			this.panel3.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.panel3.Location = new global::System.Drawing.Point(492, 59);
			this.panel3.Name = "panel3";
			this.panel3.Size = new global::System.Drawing.Size(516, 616);
			this.panel3.TabIndex = 5;
			this.grdVTTH_tronggoi.AlternatingColors = true;
			this.grdVTTH_tronggoi.ContextMenuStrip = this.contextMenuStrip2;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdVTTH_tronggoi_DesignTimeLayout.LayoutString");
			this.grdVTTH_tronggoi.DesignTimeLayout = gridEXLayout;
			this.grdVTTH_tronggoi.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdVTTH_tronggoi.DynamicFiltering = true;
			this.grdVTTH_tronggoi.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdVTTH_tronggoi.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdVTTH_tronggoi.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdVTTH_tronggoi.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grdVTTH_tronggoi.GroupByBoxVisible = false;
			this.grdVTTH_tronggoi.GroupRowFormatStyle.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grdVTTH_tronggoi.GroupRowFormatStyle.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			this.grdVTTH_tronggoi.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdVTTH_tronggoi.Location = new global::System.Drawing.Point(0, 318);
			this.grdVTTH_tronggoi.Name = "grdVTTH_tronggoi";
			this.grdVTTH_tronggoi.RecordNavigator = true;
			this.grdVTTH_tronggoi.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdVTTH_tronggoi.SelectedFormatStyle.BackColor = global::System.Drawing.Color.SteelBlue;
			this.grdVTTH_tronggoi.Size = new global::System.Drawing.Size(516, 298);
			this.grdVTTH_tronggoi.TabIndex = 448;
			this.grdVTTH_tronggoi.TotalRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(255, 224, 192);
			this.grdVTTH_tronggoi.TotalRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdVTTH_tronggoi.TotalRowFormatStyle.ForeColor = global::System.Drawing.Color.Black;
			this.grdVTTH_tronggoi.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdVTTH_tronggoi.UseGroupRowSelector = true;
			this.grdVTTH_tronggoi.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.label3.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.label3.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label3.Location = new global::System.Drawing.Point(0, 295);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(516, 23);
			this.label3.TabIndex = 446;
			this.label3.Text = "Chi tiết vật tư tiêu hao dùng trong gói";
			this.label3.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.grdGoidichvu.AlternatingColors = true;
			gridEXLayout2.LayoutString = componentResourceManager.GetString("grdGoidichvu_DesignTimeLayout.LayoutString");
			this.grdGoidichvu.DesignTimeLayout = gridEXLayout2;
			this.grdGoidichvu.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.grdGoidichvu.DynamicFiltering = true;
			this.grdGoidichvu.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdGoidichvu.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdGoidichvu.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdGoidichvu.GroupByBoxVisible = false;
			this.grdGoidichvu.GroupMode = global::Janus.Windows.GridEX.GroupMode.Collapsed;
			this.grdGoidichvu.GroupRowFormatStyle.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold);
			this.grdGoidichvu.GroupRowFormatStyle.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			this.grdGoidichvu.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdGoidichvu.Location = new global::System.Drawing.Point(0, 23);
			this.grdGoidichvu.Name = "grdGoidichvu";
			this.grdGoidichvu.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdGoidichvu.SelectedFormatStyle.BackColor = global::System.Drawing.Color.SteelBlue;
			this.grdGoidichvu.Size = new global::System.Drawing.Size(516, 272);
			this.grdGoidichvu.TabIndex = 445;
			this.grdGoidichvu.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdGoidichvu.TotalRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(255, 224, 192);
			this.grdGoidichvu.TotalRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdGoidichvu.TotalRowFormatStyle.ForeColor = global::System.Drawing.Color.Black;
			this.grdGoidichvu.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdGoidichvu.UseGroupRowSelector = true;
			this.grdGoidichvu.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.label2.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.label2.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label2.Location = new global::System.Drawing.Point(0, 0);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(516, 23);
			this.label2.TabIndex = 7;
			this.label2.Text = "Danh sách các gói dịch vụ nội trú";
			this.label2.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.label1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.label1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.Location = new global::System.Drawing.Point(0, 59);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(492, 23);
			this.label1.TabIndex = 6;
			this.label1.Text = "Danh sách vật tư tiêu hao kê ngoài gói";
			this.label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.grdVTTH.AlternatingColors = true;
			this.grdVTTH.ContextMenuStrip = this.contextMenuStrip1;
			gridEXLayout3.LayoutString = componentResourceManager.GetString("grdVTTH_DesignTimeLayout.LayoutString");
			this.grdVTTH.DesignTimeLayout = gridEXLayout3;
			this.grdVTTH.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdVTTH.DynamicFiltering = true;
			this.grdVTTH.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdVTTH.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdVTTH.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdVTTH.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grdVTTH.GroupByBoxVisible = false;
			this.grdVTTH.GroupRowFormatStyle.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grdVTTH.GroupRowFormatStyle.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			this.grdVTTH.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdVTTH.Location = new global::System.Drawing.Point(0, 82);
			this.grdVTTH.Name = "grdVTTH";
			this.grdVTTH.RecordNavigator = true;
			this.grdVTTH.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdVTTH.SelectedFormatStyle.BackColor = global::System.Drawing.Color.SteelBlue;
			this.grdVTTH.Size = new global::System.Drawing.Size(492, 593);
			this.grdVTTH.TabIndex = 7;
			this.grdVTTH.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdVTTH.TotalRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(255, 224, 192);
			this.grdVTTH.TotalRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdVTTH.TotalRowFormatStyle.ForeColor = global::System.Drawing.Color.Black;
			this.grdVTTH.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdVTTH.UseGroupRowSelector = true;
			this.grdVTTH.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.contextMenuStrip1.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.mnuMoveto,
				this.toolStripMenuItem1,
				this.mnuDeleteCheckedItems,
				this.toolStripMenuItem2,
				this.mnumoveIn,
				this.mnuMoveout
			});
			this.contextMenuStrip1.Name = "contextMenuStrip1";
			this.contextMenuStrip1.Size = new global::System.Drawing.Size(244, 104);
			this.mnuMoveto.Name = "mnuMoveto";
			this.mnuMoveto.Size = new global::System.Drawing.Size(243, 22);
			this.mnuMoveto.Text = "Chuyển sang gói dịch vụ nội trú";
			this.toolStripMenuItem1.Name = "toolStripMenuItem1";
			this.toolStripMenuItem1.Size = new global::System.Drawing.Size(240, 6);
			this.mnuDeleteCheckedItems.Name = "mnuDeleteCheckedItems";
			this.mnuDeleteCheckedItems.Size = new global::System.Drawing.Size(243, 22);
			this.mnuDeleteCheckedItems.Text = "Xóa các chi tiết đang chọn";
			this.contextMenuStrip2.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.mnuRestore,
				this.toolStripSeparator1,
				this.mnuDelItems
			});
			this.contextMenuStrip2.Name = "contextMenuStrip1";
			this.contextMenuStrip2.Size = new global::System.Drawing.Size(379, 54);
			this.mnuRestore.Name = "mnuRestore";
			this.mnuRestore.Size = new global::System.Drawing.Size(378, 22);
			this.mnuRestore.Text = "Khôi phục các chi tiết bị chuyển gói về phiếu Vật tư ngoài";
			this.toolStripSeparator1.Name = "toolStripSeparator1";
			this.toolStripSeparator1.Size = new global::System.Drawing.Size(375, 6);
			this.mnuDelItems.Name = "mnuDelItems";
			this.mnuDelItems.Size = new global::System.Drawing.Size(378, 22);
			this.mnuDelItems.Text = "Xóa các chi tiết đang chọn";
			this.mnumoveIn.Name = "mnumoveIn";
			this.mnumoveIn.Size = new global::System.Drawing.Size(243, 22);
			this.mnumoveIn.Text = "Chuyển về trạng thái trong gói";
			this.mnuMoveout.Name = "mnuMoveout";
			this.mnuMoveout.Size = new global::System.Drawing.Size(243, 22);
			this.mnuMoveout.Text = "Chuyển về trạng thái ngoài gói";
			this.toolStripMenuItem2.Name = "toolStripMenuItem2";
			this.toolStripMenuItem2.Size = new global::System.Drawing.Size(240, 6);
			this.lblMsg.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.lblMsg.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblMsg.Location = new global::System.Drawing.Point(0, 0);
			this.lblMsg.Name = "lblMsg";
			this.lblMsg.Size = new global::System.Drawing.Size(687, 55);
			this.lblMsg.TabIndex = 7;
			this.lblMsg.Text = "Msg";
			this.lblMsg.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(1008, 730);
			base.Controls.Add(this.grdVTTH);
			base.Controls.Add(this.label1);
			base.Controls.Add(this.panel3);
			base.Controls.Add(this.panel2);
			base.Controls.Add(this.panel1);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_chuyenVTTHvaotronggoiDV";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Chuyển vật tư tiêu hao từ phiếu kê vào các gói dịch vụ nội trú";
			this.panel1.ResumeLayout(false);
			this.panel2.ResumeLayout(false);
			this.panel3.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdVTTH_tronggoi).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.grdGoidichvu).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.grdVTTH).EndInit();
			this.contextMenuStrip1.ResumeLayout(false);
			this.contextMenuStrip2.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x04001F59 RID: 8025
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04001F5A RID: 8026
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x04001F5B RID: 8027
		private global::System.Windows.Forms.Panel panel2;

		// Token: 0x04001F5C RID: 8028
		private global::System.Windows.Forms.Panel panel3;

		// Token: 0x04001F5D RID: 8029
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04001F5E RID: 8030
		private global::Janus.Windows.GridEX.GridEX grdVTTH;

		// Token: 0x04001F5F RID: 8031
		private global::System.Windows.Forms.Label label2;

		// Token: 0x04001F60 RID: 8032
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04001F61 RID: 8033
		private global::Janus.Windows.GridEX.GridEX grdGoidichvu;

		// Token: 0x04001F62 RID: 8034
		private global::Janus.Windows.GridEX.GridEX grdVTTH_tronggoi;

		// Token: 0x04001F63 RID: 8035
		private global::System.Windows.Forms.Label label4;

		// Token: 0x04001F64 RID: 8036
		private global::System.Windows.Forms.Panel panel4;

		// Token: 0x04001F65 RID: 8037
		private global::Janus.Windows.EditControls.UIButton cmdHuy;

		// Token: 0x04001F66 RID: 8038
		private global::Janus.Windows.EditControls.UIButton cmdAccept;

		// Token: 0x04001F67 RID: 8039
		private global::System.Windows.Forms.ContextMenuStrip contextMenuStrip1;

		// Token: 0x04001F68 RID: 8040
		private global::System.Windows.Forms.ToolStripMenuItem mnuMoveto;

		// Token: 0x04001F69 RID: 8041
		private global::System.Windows.Forms.ToolStripSeparator toolStripMenuItem1;

		// Token: 0x04001F6A RID: 8042
		private global::System.Windows.Forms.ToolStripMenuItem mnuDeleteCheckedItems;

		// Token: 0x04001F6B RID: 8043
		private global::System.Windows.Forms.ContextMenuStrip contextMenuStrip2;

		// Token: 0x04001F6C RID: 8044
		private global::System.Windows.Forms.ToolStripMenuItem mnuRestore;

		// Token: 0x04001F6D RID: 8045
		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator1;

		// Token: 0x04001F6E RID: 8046
		private global::System.Windows.Forms.ToolStripMenuItem mnuDelItems;

		// Token: 0x04001F6F RID: 8047
		private global::System.Windows.Forms.ToolStripSeparator toolStripMenuItem2;

		// Token: 0x04001F70 RID: 8048
		private global::System.Windows.Forms.ToolStripMenuItem mnumoveIn;

		// Token: 0x04001F71 RID: 8049
		private global::System.Windows.Forms.ToolStripMenuItem mnuMoveout;

		// Token: 0x04001F72 RID: 8050
		private global::System.Windows.Forms.Label lblMsg;
	}
}
