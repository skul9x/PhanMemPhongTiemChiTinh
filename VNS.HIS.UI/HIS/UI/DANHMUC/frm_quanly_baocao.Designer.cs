namespace VNS.HIS.UI.DANHMUC
{
	// Token: 0x0200007B RID: 123
	public partial class frm_quanly_baocao : global::System.Windows.Forms.Form
	{
		// Token: 0x0600084D RID: 2125 RVA: 0x00118688 File Offset: 0x00116888
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600084E RID: 2126 RVA: 0x001186C0 File Offset: 0x001168C0
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.DANHMUC.frm_quanly_baocao));
			this.toolStripStatusLabel11 = new global::System.Windows.Forms.ToolStripStatusLabel();
			this.toolStripStatusLabel9 = new global::System.Windows.Forms.ToolStripStatusLabel();
			this.toolStripStatusLabel7 = new global::System.Windows.Forms.ToolStripStatusLabel();
			this.toolStripStatusLabel5 = new global::System.Windows.Forms.ToolStripStatusLabel();
			this.toolStripStatusLabel3 = new global::System.Windows.Forms.ToolStripStatusLabel();
			this.toolStripStatusLabel1 = new global::System.Windows.Forms.ToolStripStatusLabel();
			this.statusStrip1 = new global::System.Windows.Forms.StatusStrip();
			this.errorProvider1 = new global::System.Windows.Forms.ErrorProvider(this.components);
			this.sysColor = new global::System.Windows.Forms.ToolStrip();
			this.cmdThemMoi = new global::System.Windows.Forms.ToolStripButton();
			this.toolStripSeparator1 = new global::System.Windows.Forms.ToolStripSeparator();
			this.cmdSua = new global::System.Windows.Forms.ToolStripButton();
			this.toolStripSeparator2 = new global::System.Windows.Forms.ToolStripSeparator();
			this.cmdXoa = new global::System.Windows.Forms.ToolStripButton();
			this.cmdXML = new global::System.Windows.Forms.ToolStripButton();
			this.cmdUpdateXml = new global::System.Windows.Forms.ToolStripButton();
			this.cmdThoat = new global::System.Windows.Forms.ToolStripButton();
			this.grdList = new global::Janus.Windows.GridEX.GridEX();
			this.dataGridViewTextBoxColumn7 = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this.dataGridViewTextBoxColumn6 = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this.dataGridViewTextBoxColumn5 = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this.dataGridViewTextBoxColumn4 = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this.DataGridViewTextBoxColumn3 = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this.DataGridViewTextBoxColumn2 = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this.DataGridViewTextBoxColumn1 = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this.statusStrip1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider1).BeginInit();
			this.sysColor.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).BeginInit();
			base.SuspendLayout();
			this.toolStripStatusLabel11.Name = "toolStripStatusLabel11";
			this.toolStripStatusLabel11.Size = new global::System.Drawing.Size(106, 17);
			this.toolStripStatusLabel11.Text = "Escape: Thoát, hủy";
			this.toolStripStatusLabel9.Name = "toolStripStatusLabel9";
			this.toolStripStatusLabel9.Size = new global::System.Drawing.Size(112, 17);
			this.toolStripStatusLabel9.Text = "Ctrl+P: In ấn             ";
			this.toolStripStatusLabel7.Name = "toolStripStatusLabel7";
			this.toolStripStatusLabel7.Size = new global::System.Drawing.Size(102, 17);
			this.toolStripStatusLabel7.Text = "Ctrl+S: Lưu            ";
			this.toolStripStatusLabel5.Name = "toolStripStatusLabel5";
			this.toolStripStatusLabel5.Size = new global::System.Drawing.Size(83, 17);
			this.toolStripStatusLabel5.Text = "Del: Xóa           ";
			this.toolStripStatusLabel3.Name = "toolStripStatusLabel3";
			this.toolStripStatusLabel3.Size = new global::System.Drawing.Size(135, 17);
			this.toolStripStatusLabel3.Text = "Ctrl+C: Cập nhập            ";
			this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
			this.toolStripStatusLabel1.Size = new global::System.Drawing.Size(128, 17);
			this.toolStripStatusLabel1.Text = "Ctrl+N: Thêm mới        ";
			this.statusStrip1.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.toolStripStatusLabel1,
				this.toolStripStatusLabel3,
				this.toolStripStatusLabel5,
				this.toolStripStatusLabel7,
				this.toolStripStatusLabel9,
				this.toolStripStatusLabel11
			});
			this.statusStrip1.Location = new global::System.Drawing.Point(0, 599);
			this.statusStrip1.Name = "statusStrip1";
			this.statusStrip1.Size = new global::System.Drawing.Size(944, 22);
			this.statusStrip1.TabIndex = 45;
			this.statusStrip1.Text = "statusStrip1";
			this.errorProvider1.ContainerControl = this;
			this.sysColor.BackColor = global::System.Drawing.SystemColors.Control;
			this.sysColor.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.cmdThemMoi,
				this.toolStripSeparator1,
				this.cmdSua,
				this.toolStripSeparator2,
				this.cmdXoa,
				this.cmdXML,
				this.cmdUpdateXml,
				this.cmdThoat
			});
			this.sysColor.Location = new global::System.Drawing.Point(0, 0);
			this.sysColor.Name = "sysColor";
			this.sysColor.Size = new global::System.Drawing.Size(944, 31);
			this.sysColor.TabIndex = 47;
			this.sysColor.Text = "toolStrip1";
			this.cmdThemMoi.Font = new global::System.Drawing.Font("Tahoma", 9f);
			this.cmdThemMoi.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdThemMoi.Image");
			this.cmdThemMoi.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdThemMoi.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdThemMoi.Name = "cmdThemMoi";
			this.cmdThemMoi.Size = new global::System.Drawing.Size(90, 28);
			this.cmdThemMoi.Text = "Thêm mới";
			this.cmdThemMoi.Click += new global::System.EventHandler(this.cmdThemMoi_Click);
			this.toolStripSeparator1.Name = "toolStripSeparator1";
			this.toolStripSeparator1.Size = new global::System.Drawing.Size(6, 31);
			this.cmdSua.Font = new global::System.Drawing.Font("Tahoma", 9f);
			this.cmdSua.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSua.Image");
			this.cmdSua.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdSua.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdSua.Name = "cmdSua";
			this.cmdSua.Size = new global::System.Drawing.Size(84, 28);
			this.cmdSua.Text = "Cập nhật";
			this.toolStripSeparator2.Name = "toolStripSeparator2";
			this.toolStripSeparator2.Size = new global::System.Drawing.Size(6, 31);
			this.cmdXoa.Font = new global::System.Drawing.Font("Tahoma", 9f);
			this.cmdXoa.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdXoa.Image");
			this.cmdXoa.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdXoa.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdXoa.Name = "cmdXoa";
			this.cmdXoa.Size = new global::System.Drawing.Size(55, 28);
			this.cmdXoa.Text = "Xóa";
			this.cmdXML.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdXML.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdXML.Image");
			this.cmdXML.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdXML.Name = "cmdXML";
			this.cmdXML.Size = new global::System.Drawing.Size(81, 28);
			this.cmdXML.Text = "Xuất XML";
			this.cmdXML.Click += new global::System.EventHandler(this.cmdXML_Click);
			this.cmdUpdateXml.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdUpdateXml.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdUpdateXml.Image");
			this.cmdUpdateXml.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdUpdateXml.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdUpdateXml.Name = "cmdUpdateXml";
			this.cmdUpdateXml.Size = new global::System.Drawing.Size(104, 28);
			this.cmdUpdateXml.Text = "Update XML";
			this.cmdUpdateXml.Click += new global::System.EventHandler(this.cmdUpdateXml_Click);
			this.cmdThoat.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdThoat.Image");
			this.cmdThoat.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdThoat.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdThoat.Name = "cmdThoat";
			this.cmdThoat.Size = new global::System.Drawing.Size(91, 28);
			this.cmdThoat.Text = "Thoát(Esc)";
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdList_DesignTimeLayout.LayoutString");
			this.grdList.DesignTimeLayout = gridEXLayout;
			this.grdList.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdList.Font = new global::System.Drawing.Font("Arial", 9.75f);
			this.grdList.GroupByBoxVisible = false;
			this.grdList.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdList.Location = new global::System.Drawing.Point(0, 31);
			this.grdList.Name = "grdList";
			this.grdList.RecordNavigator = true;
			this.grdList.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdList.Size = new global::System.Drawing.Size(944, 568);
			this.grdList.TabIndex = 74;
			this.grdList.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.dataGridViewTextBoxColumn7.DataPropertyName = "Insurance_Level";
			this.dataGridViewTextBoxColumn7.HeaderText = "Mức bảo hiểm";
			this.dataGridViewTextBoxColumn7.Name = "dataGridViewTextBoxColumn7";
			this.dataGridViewTextBoxColumn6.DataPropertyName = "sDesc";
			this.dataGridViewTextBoxColumn6.HeaderText = "Mô tả thêm";
			this.dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
			this.dataGridViewTextBoxColumn6.ReadOnly = true;
			this.dataGridViewTextBoxColumn6.Width = 200;
			this.dataGridViewTextBoxColumn5.DataPropertyName = "sDesc";
			this.dataGridViewTextBoxColumn5.HeaderText = "Mô tả thêm";
			this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
			this.dataGridViewTextBoxColumn5.ReadOnly = true;
			this.dataGridViewTextBoxColumn5.Width = 200;
			this.dataGridViewTextBoxColumn4.DataPropertyName = "Desc";
			this.dataGridViewTextBoxColumn4.HeaderText = "Mô tả thêm";
			this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
			this.dataGridViewTextBoxColumn4.ReadOnly = true;
			this.dataGridViewTextBoxColumn4.Width = 200;
			this.DataGridViewTextBoxColumn3.DataPropertyName = "Desc";
			this.DataGridViewTextBoxColumn3.HeaderText = "Mô tả thêm";
			this.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3";
			this.DataGridViewTextBoxColumn3.ReadOnly = true;
			this.DataGridViewTextBoxColumn3.Width = 200;
			this.DataGridViewTextBoxColumn2.DataPropertyName = "PaymentMethod_Name";
			this.DataGridViewTextBoxColumn2.HeaderText = "Tên PTTT";
			this.DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2";
			this.DataGridViewTextBoxColumn2.ReadOnly = true;
			this.DataGridViewTextBoxColumn2.Visible = false;
			this.DataGridViewTextBoxColumn2.Width = 200;
			this.DataGridViewTextBoxColumn1.DataPropertyName = "PaymentMethod_ID";
			this.DataGridViewTextBoxColumn1.HeaderText = "Mã PTTT";
			this.DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1";
			this.DataGridViewTextBoxColumn1.ReadOnly = true;
			this.DataGridViewTextBoxColumn1.Width = 80;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(944, 621);
			base.Controls.Add(this.grdList);
			base.Controls.Add(this.sysColor);
			base.Controls.Add(this.statusStrip1);
			base.Name = "frm_quanly_baocao";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Quản lý báo cáo";
			base.Load += new global::System.EventHandler(this.frm_quanly_baocao_Load);
			base.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.frm_quanly_baocao_KeyDown);
			this.statusStrip1.ResumeLayout(false);
			this.statusStrip1.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider1).EndInit();
			this.sysColor.ResumeLayout(false);
			this.sysColor.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04000F94 RID: 3988
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000F95 RID: 3989
		private global::System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn7;

		// Token: 0x04000F96 RID: 3990
		private global::System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;

		// Token: 0x04000F97 RID: 3991
		private global::System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;

		// Token: 0x04000F98 RID: 3992
		private global::System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;

		// Token: 0x04000F99 RID: 3993
		internal global::System.Windows.Forms.DataGridViewTextBoxColumn DataGridViewTextBoxColumn3;

		// Token: 0x04000F9A RID: 3994
		internal global::System.Windows.Forms.DataGridViewTextBoxColumn DataGridViewTextBoxColumn2;

		// Token: 0x04000F9B RID: 3995
		private global::System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel11;

		// Token: 0x04000F9C RID: 3996
		private global::System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel9;

		// Token: 0x04000F9D RID: 3997
		private global::System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel7;

		// Token: 0x04000F9E RID: 3998
		private global::System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel5;

		// Token: 0x04000F9F RID: 3999
		private global::System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel3;

		// Token: 0x04000FA0 RID: 4000
		private global::System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;

		// Token: 0x04000FA1 RID: 4001
		private global::System.Windows.Forms.StatusStrip statusStrip1;

		// Token: 0x04000FA2 RID: 4002
		private global::System.Windows.Forms.ErrorProvider errorProvider1;

		// Token: 0x04000FA3 RID: 4003
		internal global::System.Windows.Forms.DataGridViewTextBoxColumn DataGridViewTextBoxColumn1;

		// Token: 0x04000FA4 RID: 4004
		private global::Janus.Windows.GridEX.GridEX grdList;

		// Token: 0x04000FA5 RID: 4005
		private global::System.Windows.Forms.ToolStrip sysColor;

		// Token: 0x04000FA6 RID: 4006
		private global::System.Windows.Forms.ToolStripButton cmdThemMoi;

		// Token: 0x04000FA7 RID: 4007
		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator1;

		// Token: 0x04000FA8 RID: 4008
		private global::System.Windows.Forms.ToolStripButton cmdSua;

		// Token: 0x04000FA9 RID: 4009
		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator2;

		// Token: 0x04000FAA RID: 4010
		private global::System.Windows.Forms.ToolStripButton cmdXoa;

		// Token: 0x04000FAB RID: 4011
		private global::System.Windows.Forms.ToolStripButton cmdThoat;

		// Token: 0x04000FAC RID: 4012
		private global::System.Windows.Forms.ToolStripButton cmdXML;

		// Token: 0x04000FAD RID: 4013
		private global::System.Windows.Forms.ToolStripButton cmdUpdateXml;
	}
}
