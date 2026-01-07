namespace VNS.HIS.UI.Forms.DUOC
{
	// Token: 0x02000097 RID: 151
	public partial class frm_IE_Excel : global::System.Windows.Forms.Form
	{
		// Token: 0x06000B3F RID: 2879 RVA: 0x0016C414 File Offset: 0x0016A614
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000B40 RID: 2880 RVA: 0x0016C44C File Offset: 0x0016A64C
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.Forms.DUOC.frm_IE_Excel));
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout2 = new global::Janus.Windows.GridEX.GridEXLayout();
			this.cmdExport = new global::Janus.Windows.EditControls.UIButton();
			this.cmdImport = new global::Janus.Windows.EditControls.UIButton();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.grdList = new global::Janus.Windows.GridEX.GridEX();
			this.toolTip1 = new global::System.Windows.Forms.ToolTip(this.components);
			this.optOffice2003 = new global::System.Windows.Forms.RadioButton();
			this.optOffice2007 = new global::System.Windows.Forms.RadioButton();
			this.cmdLoadExcel = new global::Janus.Windows.EditControls.UIButton();
			this.tabControl1 = new global::System.Windows.Forms.TabControl();
			this.tabPage1 = new global::System.Windows.Forms.TabPage();
			this.lblCount = new global::System.Windows.Forms.Label();
			this.progressBar1 = new global::System.Windows.Forms.ProgressBar();
			this.chkQuanhe = new global::System.Windows.Forms.CheckBox();
			this.grdObjectTypeList = new global::Janus.Windows.GridEX.GridEX();
			this.tabPage2 = new global::System.Windows.Forms.TabPage();
			this.pnlHelp = new global::System.Windows.Forms.Panel();
			this.txtHelp = new global::System.Windows.Forms.RichTextBox();
			this.lblNofile = new global::System.Windows.Forms.Label();
			this.panel1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).BeginInit();
			this.tabControl1.SuspendLayout();
			this.tabPage1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdObjectTypeList).BeginInit();
			this.tabPage2.SuspendLayout();
			this.pnlHelp.SuspendLayout();
			base.SuspendLayout();
			this.cmdExport.Font = new global::System.Drawing.Font("Arial", 9f);
			this.cmdExport.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExport.Image");
			this.cmdExport.ImageHorizontalAlignment = global::Janus.Windows.EditControls.ImageHorizontalAlignment.Far;
			this.cmdExport.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdExport.Location = new global::System.Drawing.Point(5, 6);
			this.cmdExport.Name = "cmdExport";
			this.cmdExport.Size = new global::System.Drawing.Size(124, 31);
			this.cmdExport.TabIndex = 425;
			this.cmdExport.TabStop = false;
			this.cmdExport.Text = "Xuất Excel";
			this.cmdImport.Font = new global::System.Drawing.Font("Arial", 9f);
			this.cmdImport.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdImport.Image");
			this.cmdImport.ImageHorizontalAlignment = global::Janus.Windows.EditControls.ImageHorizontalAlignment.Far;
			this.cmdImport.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdImport.Location = new global::System.Drawing.Point(645, 6);
			this.cmdImport.Name = "cmdImport";
			this.cmdImport.Size = new global::System.Drawing.Size(124, 31);
			this.cmdImport.TabIndex = 427;
			this.cmdImport.TabStop = false;
			this.cmdImport.Text = "Cập nhật";
			this.panel1.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.panel1.Controls.Add(this.grdList);
			this.panel1.Location = new global::System.Drawing.Point(8, 41);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(762, 340);
			this.panel1.TabIndex = 429;
			this.grdList.AlternatingColors = true;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdList_DesignTimeLayout.LayoutString");
			this.grdList.DesignTimeLayout = gridEXLayout;
			this.grdList.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdList.DynamicFiltering = true;
			this.grdList.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdList.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdList.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdList.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdList.GroupByBoxVisible = false;
			this.grdList.GroupRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdList.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdList.Location = new global::System.Drawing.Point(0, 0);
			this.grdList.Name = "grdList";
			this.grdList.RecordNavigator = true;
			this.grdList.Size = new global::System.Drawing.Size(762, 340);
			this.grdList.TabIndex = 16;
			this.toolTip1.SetToolTip(this.grdList, "Lưới danh sách các thuốc nhập từ file Excel");
			this.grdList.UseGroupRowSelector = true;
			this.grdList.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.toolTip1.IsBalloon = true;
			this.toolTip1.ToolTipTitle = "Trợ giúp";
			this.optOffice2003.AutoSize = true;
			this.optOffice2003.Checked = true;
			this.optOffice2003.Font = new global::System.Drawing.Font("Arial", 9f);
			this.optOffice2003.Location = new global::System.Drawing.Point(192, 16);
			this.optOffice2003.Name = "optOffice2003";
			this.optOffice2003.Size = new global::System.Drawing.Size(145, 19);
			this.optOffice2003.TabIndex = 431;
			this.optOffice2003.TabStop = true;
			this.optOffice2003.Text = "Excel 1997,2003 (.xls)";
			this.toolTip1.SetToolTip(this.optOffice2003, "Nếu file excel danh mục thuốc tạo từ bộ Office 2003,2007 thì chọn mục này?");
			this.optOffice2003.UseVisualStyleBackColor = true;
			this.optOffice2007.AutoSize = true;
			this.optOffice2007.Font = new global::System.Drawing.Font("Arial", 9f);
			this.optOffice2007.Location = new global::System.Drawing.Point(353, 16);
			this.optOffice2007.Name = "optOffice2007";
			this.optOffice2007.Size = new global::System.Drawing.Size(150, 19);
			this.optOffice2007.TabIndex = 432;
			this.optOffice2007.Text = "Excel 2007,2012 (.xslx)";
			this.toolTip1.SetToolTip(this.optOffice2007, "Nếu file excel danh mục thuốc tạo từ bộ Office >=2007 thì chọn mục này?");
			this.optOffice2007.UseVisualStyleBackColor = true;
			this.cmdLoadExcel.Font = new global::System.Drawing.Font("Arial", 9f);
			this.cmdLoadExcel.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdLoadExcel.Image");
			this.cmdLoadExcel.ImageHorizontalAlignment = global::Janus.Windows.EditControls.ImageHorizontalAlignment.Far;
			this.cmdLoadExcel.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdLoadExcel.Location = new global::System.Drawing.Point(515, 6);
			this.cmdLoadExcel.Name = "cmdLoadExcel";
			this.cmdLoadExcel.Size = new global::System.Drawing.Size(124, 31);
			this.cmdLoadExcel.TabIndex = 430;
			this.cmdLoadExcel.TabStop = false;
			this.cmdLoadExcel.Text = "Chọn file Excel";
			this.tabControl1.Controls.Add(this.tabPage1);
			this.tabControl1.Controls.Add(this.tabPage2);
			this.tabControl1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.tabControl1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.tabControl1.Location = new global::System.Drawing.Point(0, 0);
			this.tabControl1.Name = "tabControl1";
			this.tabControl1.SelectedIndex = 0;
			this.tabControl1.Size = new global::System.Drawing.Size(784, 562);
			this.tabControl1.TabIndex = 433;
			this.tabPage1.BackColor = global::System.Drawing.SystemColors.Control;
			this.tabPage1.Controls.Add(this.lblCount);
			this.tabPage1.Controls.Add(this.progressBar1);
			this.tabPage1.Controls.Add(this.chkQuanhe);
			this.tabPage1.Controls.Add(this.grdObjectTypeList);
			this.tabPage1.Controls.Add(this.cmdExport);
			this.tabPage1.Controls.Add(this.panel1);
			this.tabPage1.Controls.Add(this.optOffice2007);
			this.tabPage1.Controls.Add(this.cmdImport);
			this.tabPage1.Controls.Add(this.optOffice2003);
			this.tabPage1.Controls.Add(this.cmdLoadExcel);
			this.tabPage1.Location = new global::System.Drawing.Point(4, 24);
			this.tabPage1.Name = "tabPage1";
			this.tabPage1.Padding = new global::System.Windows.Forms.Padding(3);
			this.tabPage1.Size = new global::System.Drawing.Size(776, 534);
			this.tabPage1.TabIndex = 0;
			this.tabPage1.Text = "Nhập - xuất file excel";
			this.lblCount.AutoSize = true;
			this.lblCount.Location = new global::System.Drawing.Point(679, 393);
			this.lblCount.Name = "lblCount";
			this.lblCount.Size = new global::System.Drawing.Size(24, 15);
			this.lblCount.TabIndex = 436;
			this.lblCount.Text = "0/0";
			this.lblCount.Visible = false;
			this.progressBar1.Location = new global::System.Drawing.Point(290, 392);
			this.progressBar1.Name = "progressBar1";
			this.progressBar1.Size = new global::System.Drawing.Size(383, 15);
			this.progressBar1.TabIndex = 435;
			this.progressBar1.Visible = false;
			this.chkQuanhe.AutoSize = true;
			this.chkQuanhe.Location = new global::System.Drawing.Point(8, 392);
			this.chkQuanhe.Name = "chkQuanhe";
			this.chkQuanhe.Size = new global::System.Drawing.Size(223, 19);
			this.chkQuanhe.TabIndex = 434;
			this.chkQuanhe.Text = "Tạo giá quan hệ cho các đối tượng?";
			this.chkQuanhe.UseVisualStyleBackColor = true;
			this.grdObjectTypeList.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.grdObjectTypeList.ColumnAutoResize = true;
			gridEXLayout2.LayoutString = componentResourceManager.GetString("grdObjectTypeList_DesignTimeLayout.LayoutString");
			this.grdObjectTypeList.DesignTimeLayout = gridEXLayout2;
			this.grdObjectTypeList.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdObjectTypeList.GroupByBoxVisible = false;
			this.grdObjectTypeList.Location = new global::System.Drawing.Point(8, 417);
			this.grdObjectTypeList.Name = "grdObjectTypeList";
			this.grdObjectTypeList.Size = new global::System.Drawing.Size(762, 109);
			this.grdObjectTypeList.TabIndex = 433;
			this.grdObjectTypeList.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.tabPage2.BackColor = global::System.Drawing.SystemColors.Control;
			this.tabPage2.Controls.Add(this.pnlHelp);
			this.tabPage2.Location = new global::System.Drawing.Point(4, 24);
			this.tabPage2.Name = "tabPage2";
			this.tabPage2.Padding = new global::System.Windows.Forms.Padding(3);
			this.tabPage2.Size = new global::System.Drawing.Size(776, 534);
			this.tabPage2.TabIndex = 1;
			this.tabPage2.Text = "Hướng dẫn sử dụng";
			this.pnlHelp.Controls.Add(this.txtHelp);
			this.pnlHelp.Controls.Add(this.lblNofile);
			this.pnlHelp.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.pnlHelp.Location = new global::System.Drawing.Point(3, 3);
			this.pnlHelp.Name = "pnlHelp";
			this.pnlHelp.Size = new global::System.Drawing.Size(770, 528);
			this.pnlHelp.TabIndex = 1;
			this.txtHelp.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.txtHelp.Location = new global::System.Drawing.Point(0, 0);
			this.txtHelp.Name = "txtHelp";
			this.txtHelp.Size = new global::System.Drawing.Size(770, 528);
			this.txtHelp.TabIndex = 0;
			this.txtHelp.Text = "";
			this.lblNofile.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.lblNofile.Font = new global::System.Drawing.Font("Arial", 27.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblNofile.Location = new global::System.Drawing.Point(0, 0);
			this.lblNofile.Name = "lblNofile";
			this.lblNofile.Size = new global::System.Drawing.Size(770, 528);
			this.lblNofile.TabIndex = 0;
			this.lblNofile.Text = "File not found";
			this.lblNofile.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(784, 562);
			base.Controls.Add(this.tabControl1);
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_IE_Excel";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Nhập-xuất với Excel";
			this.panel1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdList).EndInit();
			this.tabControl1.ResumeLayout(false);
			this.tabPage1.ResumeLayout(false);
			this.tabPage1.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdObjectTypeList).EndInit();
			this.tabPage2.ResumeLayout(false);
			this.pnlHelp.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x040013DE RID: 5086
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x040013DF RID: 5087
		private global::Janus.Windows.EditControls.UIButton cmdExport;

		// Token: 0x040013E0 RID: 5088
		private global::Janus.Windows.EditControls.UIButton cmdImport;

		// Token: 0x040013E1 RID: 5089
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x040013E2 RID: 5090
		private global::Janus.Windows.GridEX.GridEX grdList;

		// Token: 0x040013E3 RID: 5091
		private global::System.Windows.Forms.ToolTip toolTip1;

		// Token: 0x040013E4 RID: 5092
		private global::Janus.Windows.EditControls.UIButton cmdLoadExcel;

		// Token: 0x040013E5 RID: 5093
		private global::System.Windows.Forms.RadioButton optOffice2003;

		// Token: 0x040013E6 RID: 5094
		private global::System.Windows.Forms.RadioButton optOffice2007;

		// Token: 0x040013E7 RID: 5095
		private global::System.Windows.Forms.TabControl tabControl1;

		// Token: 0x040013E8 RID: 5096
		private global::System.Windows.Forms.TabPage tabPage1;

		// Token: 0x040013E9 RID: 5097
		private global::System.Windows.Forms.TabPage tabPage2;

		// Token: 0x040013EA RID: 5098
		private global::System.Windows.Forms.RichTextBox txtHelp;

		// Token: 0x040013EB RID: 5099
		private global::System.Windows.Forms.CheckBox chkQuanhe;

		// Token: 0x040013EC RID: 5100
		private global::Janus.Windows.GridEX.GridEX grdObjectTypeList;

		// Token: 0x040013ED RID: 5101
		private global::System.Windows.Forms.Panel pnlHelp;

		// Token: 0x040013EE RID: 5102
		private global::System.Windows.Forms.Label lblNofile;

		// Token: 0x040013EF RID: 5103
		private global::System.Windows.Forms.Label lblCount;

		// Token: 0x040013F0 RID: 5104
		private global::System.Windows.Forms.ProgressBar progressBar1;
	}
}
