namespace VNS.HIS.UI.THUOC
{
	// Token: 0x0200008D RID: 141
	public partial class frm_DanhSachLoThuoc : global::System.Windows.Forms.Form
	{
		// Token: 0x060009D9 RID: 2521 RVA: 0x0013EC40 File Offset: 0x0013CE40
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060009DA RID: 2522 RVA: 0x0013EC78 File Offset: 0x0013CE78
		private void InitializeComponent()
		{
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.THUOC.frm_DanhSachLoThuoc));
			this.tabSoLuongThuocKho = new global::Janus.Windows.UI.Tab.UITab();
			this.TabPageThuocKho = new global::Janus.Windows.UI.Tab.UITabPage();
			this.uiGroupBox2 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.grdList = new global::Janus.Windows.GridEX.GridEX();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.cmdChoXacNhan = new global::Janus.Windows.EditControls.UIButton();
			this.cmdSave = new global::Janus.Windows.EditControls.UIButton();
			((global::System.ComponentModel.ISupportInitialize)this.tabSoLuongThuocKho).BeginInit();
			this.tabSoLuongThuocKho.SuspendLayout();
			this.TabPageThuocKho.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).BeginInit();
			this.uiGroupBox2.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).BeginInit();
			this.panel1.SuspendLayout();
			base.SuspendLayout();
			this.tabSoLuongThuocKho.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.tabSoLuongThuocKho.Location = new global::System.Drawing.Point(0, 0);
			this.tabSoLuongThuocKho.Name = "tabSoLuongThuocKho";
			this.tabSoLuongThuocKho.Size = new global::System.Drawing.Size(1054, 572);
			this.tabSoLuongThuocKho.TabIndex = 467;
			this.tabSoLuongThuocKho.TabPages.AddRange(new global::Janus.Windows.UI.Tab.UITabPage[]
			{
				this.TabPageThuocKho
			});
			this.TabPageThuocKho.Controls.Add(this.uiGroupBox2);
			this.TabPageThuocKho.Controls.Add(this.panel1);
			this.TabPageThuocKho.Location = new global::System.Drawing.Point(1, 21);
			this.TabPageThuocKho.Name = "TabPageThuocKho";
			this.TabPageThuocKho.Size = new global::System.Drawing.Size(1050, 548);
			this.TabPageThuocKho.TabStop = true;
			this.uiGroupBox2.BackgroundStyle = global::Janus.Windows.EditControls.BackgroundStyle.Panel;
			this.uiGroupBox2.Controls.Add(this.grdList);
			this.uiGroupBox2.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox2.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox2.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox2.Name = "uiGroupBox2";
			this.uiGroupBox2.Size = new global::System.Drawing.Size(1050, 495);
			this.uiGroupBox2.TabIndex = 469;
			this.uiGroupBox2.Text = "&Thông tin số lượng tồn, dòng thuốc để thay thế";
			this.uiGroupBox2.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2007;
			this.grdList.BuiltInTextsData = "<LocalizableData ID=\"LocalizableStrings\" Collection=\"true\"><FilterRowInfoText>Lọc thông tin cập nhập số lượng tồn</FilterRowInfoText></LocalizableData>";
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdList_DesignTimeLayout.LayoutString");
			this.grdList.DesignTimeLayout = gridEXLayout;
			this.grdList.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdList.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdList.FilterRowButtonStyle = global::Janus.Windows.GridEX.FilterRowButtonStyle.ConditionOperatorDropDown;
			this.grdList.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdList.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f);
			this.grdList.GroupByBoxVisible = false;
			this.grdList.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdList.Location = new global::System.Drawing.Point(3, 19);
			this.grdList.Name = "grdList";
			this.grdList.RecordNavigator = true;
			this.grdList.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdList.Size = new global::System.Drawing.Size(1044, 473);
			this.grdList.TabIndex = 0;
			this.grdList.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.panel1.Controls.Add(this.cmdChoXacNhan);
			this.panel1.Controls.Add(this.cmdSave);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.panel1.Location = new global::System.Drawing.Point(0, 495);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(1050, 53);
			this.panel1.TabIndex = 468;
			this.cmdChoXacNhan.Anchor = global::System.Windows.Forms.AnchorStyles.Bottom;
			this.cmdChoXacNhan.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdChoXacNhan.Location = new global::System.Drawing.Point(388, 13);
			this.cmdChoXacNhan.Name = "cmdChoXacNhan";
			this.cmdChoXacNhan.Size = new global::System.Drawing.Size(109, 31);
			this.cmdChoXacNhan.TabIndex = 469;
			this.cmdChoXacNhan.Text = "Thuốc chờ";
			this.cmdChoXacNhan.Click += new global::System.EventHandler(this.cmdChoXacNhan_Click);
			this.cmdSave.Anchor = global::System.Windows.Forms.AnchorStyles.Bottom;
			this.cmdSave.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSave.Location = new global::System.Drawing.Point(545, 13);
			this.cmdSave.Name = "cmdSave";
			this.cmdSave.Size = new global::System.Drawing.Size(109, 31);
			this.cmdSave.TabIndex = 465;
			this.cmdSave.Text = "Lưu thông tin ";
			this.cmdSave.Click += new global::System.EventHandler(this.cmdSave_Click);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(1054, 572);
			base.Controls.Add(this.tabSoLuongThuocKho);
			base.Name = "frm_DanhSachLoThuoc";
			this.Text = "Danh sách thuốc";
			base.Load += new global::System.EventHandler(this.frm_DanhSachLoThuoc_Load);
			((global::System.ComponentModel.ISupportInitialize)this.tabSoLuongThuocKho).EndInit();
			this.tabSoLuongThuocKho.ResumeLayout(false);
			this.TabPageThuocKho.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).EndInit();
			this.uiGroupBox2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdList).EndInit();
			this.panel1.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x040011EA RID: 4586
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x040011EB RID: 4587
		private global::Janus.Windows.UI.Tab.UITab tabSoLuongThuocKho;

		// Token: 0x040011EC RID: 4588
		private global::Janus.Windows.UI.Tab.UITabPage TabPageThuocKho;

		// Token: 0x040011ED RID: 4589
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox2;

		// Token: 0x040011EE RID: 4590
		private global::Janus.Windows.GridEX.GridEX grdList;

		// Token: 0x040011EF RID: 4591
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x040011F0 RID: 4592
		private global::Janus.Windows.EditControls.UIButton cmdChoXacNhan;

		// Token: 0x040011F1 RID: 4593
		private global::Janus.Windows.EditControls.UIButton cmdSave;
	}
}
