namespace VNS.HIS.UI.THUOC
{
	// Token: 0x020000A8 RID: 168
	public partial class frm_PhieuDuTru : global::System.Windows.Forms.Form
	{
		// Token: 0x06000D8F RID: 3471 RVA: 0x001ACDBC File Offset: 0x001AAFBC
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000D90 RID: 3472 RVA: 0x001ACDF4 File Offset: 0x001AAFF4
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.THUOC.frm_PhieuDuTru));
			this.grdList = new global::Janus.Windows.GridEX.GridEX();
			this.contextMenuStrip1 = new global::System.Windows.Forms.ContextMenuStrip(this.components);
			this.mnuHuy = new global::System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem1 = new global::System.Windows.Forms.ToolStripSeparator();
			this.mnuHuyAll = new global::System.Windows.Forms.ToolStripMenuItem();
			this.chkUpdate = new global::Janus.Windows.EditControls.UICheckBox();
			this.uiGroupBox2 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.label6 = new global::System.Windows.Forms.Label();
			this.cboKhoalinh = new global::Janus.Windows.EditControls.UIComboBox();
			this.label5 = new global::System.Windows.Forms.Label();
			this.cboKhonhan = new global::Janus.Windows.EditControls.UIComboBox();
			this.chkHienthithuoccoDutru = new global::Janus.Windows.EditControls.UICheckBox();
			this.label4 = new global::System.Windows.Forms.Label();
			this.txtSoluongdutru = new global::MaskedTextBox.MaskedTextBox();
			this.label3 = new global::System.Windows.Forms.Label();
			this.txtthuoc = new global::VNS.HIS.UCs.AutoCompleteTextbox_Thuoc();
			this.label2 = new global::System.Windows.Forms.Label();
			this.label1 = new global::System.Windows.Forms.Label();
			this.cboKhoxuat = new global::Janus.Windows.EditControls.UIComboBox();
			this.cmdSave = new global::Janus.Windows.EditControls.UIButton();
			this.cmdExit = new global::Janus.Windows.EditControls.UIButton();
			this.cmdHuydutru_all = new global::Janus.Windows.EditControls.UIButton();
			this.cmdPrint = new global::Janus.Windows.EditControls.UIButton();
			this.toolTip1 = new global::System.Windows.Forms.ToolTip(this.components);
			((global::System.ComponentModel.ISupportInitialize)this.grdList).BeginInit();
			this.contextMenuStrip1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).BeginInit();
			this.uiGroupBox2.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			base.SuspendLayout();
			this.grdList.AlternatingColors = true;
			this.grdList.ColumnAutoResize = true;
			this.grdList.ContextMenuStrip = this.contextMenuStrip1;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdList_DesignTimeLayout.LayoutString");
			this.grdList.DesignTimeLayout = gridEXLayout;
			this.grdList.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdList.EnterKeyBehavior = global::Janus.Windows.GridEX.EnterKeyBehavior.None;
			this.grdList.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdList.FilterRowButtonStyle = global::Janus.Windows.GridEX.FilterRowButtonStyle.ConditionOperatorDropDown;
			this.grdList.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdList.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdList.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdList.GroupByBoxVisible = false;
			this.grdList.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdList.Location = new global::System.Drawing.Point(3, 17);
			this.grdList.Name = "grdList";
			this.grdList.RecordNavigator = true;
			this.grdList.RowHeaderContent = global::Janus.Windows.GridEX.RowHeaderContent.RowIndex;
			this.grdList.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdList.RowWithErrorsFormatStyle.ForeColor = global::System.Drawing.SystemColors.Control;
			this.grdList.Size = new global::System.Drawing.Size(987, 350);
			this.grdList.TabIndex = 4;
			this.grdList.TabStop = false;
			this.grdList.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.grdList.CellUpdated += new global::Janus.Windows.GridEX.ColumnActionEventHandler(this.grdList_CellUpdated);
			this.contextMenuStrip1.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.mnuHuy,
				this.toolStripMenuItem1,
				this.mnuHuyAll
			});
			this.contextMenuStrip1.Name = "contextMenuStrip1";
			this.contextMenuStrip1.Size = new global::System.Drawing.Size(325, 54);
			this.mnuHuy.Name = "mnuHuy";
			this.mnuHuy.Size = new global::System.Drawing.Size(324, 22);
			this.mnuHuy.Text = "Hủy dự trù thuốc đang chọn";
			this.toolStripMenuItem1.Name = "toolStripMenuItem1";
			this.toolStripMenuItem1.Size = new global::System.Drawing.Size(321, 6);
			this.mnuHuyAll.Name = "mnuHuyAll";
			this.mnuHuyAll.Size = new global::System.Drawing.Size(324, 22);
			this.mnuHuyAll.Text = "Hủy dự trù toàn bộ thuốc trong kho đang chọn";
			this.chkUpdate.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.chkUpdate.Checked = true;
			this.chkUpdate.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkUpdate.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkUpdate.Location = new global::System.Drawing.Point(3, 498);
			this.chkUpdate.Name = "chkUpdate";
			this.chkUpdate.Size = new global::System.Drawing.Size(353, 23);
			this.chkUpdate.TabIndex = 9;
			this.chkUpdate.Text = "Cập nhật ngay sau khi thay đổi trên lưới?";
			this.chkUpdate.Visible = false;
			this.uiGroupBox2.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.uiGroupBox2.Controls.Add(this.grdList);
			this.uiGroupBox2.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox2.Location = new global::System.Drawing.Point(3, 109);
			this.uiGroupBox2.Name = "uiGroupBox2";
			this.uiGroupBox2.Size = new global::System.Drawing.Size(993, 370);
			this.uiGroupBox2.TabIndex = 465;
			this.uiGroupBox2.Text = "Danh sách thuốc";
			this.uiGroupBox1.Controls.Add(this.label6);
			this.uiGroupBox1.Controls.Add(this.cboKhoalinh);
			this.uiGroupBox1.Controls.Add(this.label5);
			this.uiGroupBox1.Controls.Add(this.cboKhonhan);
			this.uiGroupBox1.Controls.Add(this.chkHienthithuoccoDutru);
			this.uiGroupBox1.Controls.Add(this.label4);
			this.uiGroupBox1.Controls.Add(this.txtSoluongdutru);
			this.uiGroupBox1.Controls.Add(this.label3);
			this.uiGroupBox1.Controls.Add(this.txtthuoc);
			this.uiGroupBox1.Controls.Add(this.label2);
			this.uiGroupBox1.Controls.Add(this.label1);
			this.uiGroupBox1.Controls.Add(this.cboKhoxuat);
			this.uiGroupBox1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.uiGroupBox1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox1.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(1008, 142);
			this.uiGroupBox1.TabIndex = 464;
			this.uiGroupBox1.Text = "Chọn kho thuốc";
			this.label6.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label6.Location = new global::System.Drawing.Point(586, 54);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(90, 20);
			this.label6.TabIndex = 50;
			this.label6.Text = "Kho dự trù:";
			this.label6.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cboKhoalinh.Location = new global::System.Drawing.Point(682, 16);
			this.cboKhoalinh.MaxDropDownItems = 15;
			this.cboKhoalinh.Name = "cboKhoalinh";
			this.cboKhoalinh.Size = new global::System.Drawing.Size(314, 23);
			this.cboKhoalinh.TabIndex = 49;
			this.cboKhoalinh.Text = "Khoa lĩnh";
			this.cboKhoalinh.SelectedIndexChanged += new global::System.EventHandler(this.cboKhoalinh_SelectedIndexChanged);
			this.label5.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label5.Location = new global::System.Drawing.Point(586, 16);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(90, 20);
			this.label5.TabIndex = 21;
			this.label5.Text = "Khoa dự trù:";
			this.label5.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cboKhonhan.ComboStyle = global::Janus.Windows.EditControls.ComboStyle.DropDownList;
			this.cboKhonhan.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cboKhonhan.Location = new global::System.Drawing.Point(682, 54);
			this.cboKhonhan.Name = "cboKhonhan";
			this.cboKhonhan.Size = new global::System.Drawing.Size(314, 21);
			this.cboKhonhan.TabIndex = 20;
			this.cboKhonhan.Text = "Kho thuốc";
			this.cboKhonhan.SelectedIndexChanged += new global::System.EventHandler(this.cboKhonhan_SelectedIndexChanged);
			this.chkHienthithuoccoDutru.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.chkHienthithuoccoDutru.Checked = true;
			this.chkHienthithuoccoDutru.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkHienthithuoccoDutru.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkHienthithuoccoDutru.Location = new global::System.Drawing.Point(127, 109);
			this.chkHienthithuoccoDutru.Name = "chkHienthithuoccoDutru";
			this.chkHienthithuoccoDutru.Size = new global::System.Drawing.Size(257, 23);
			this.chkHienthithuoccoDutru.TabIndex = 3;
			this.chkHienthithuoccoDutru.TabStop = false;
			this.chkHienthithuoccoDutru.Text = "Hiển thị các thuốc có dự trù lên trên cùng?";
			this.label4.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label4.Location = new global::System.Drawing.Point(124, 20);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(422, 20);
			this.label4.TabIndex = 19;
			this.label4.Text = "(Chú ý: Chỉ các kho lẻ mới hiển thị để lập dự trù)";
			this.label4.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.txtSoluongdutru.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtSoluongdutru.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSoluongdutru.Location = new global::System.Drawing.Point(809, 84);
			this.txtSoluongdutru.Masked = global::MaskedTextBox.Mask.Digit;
			this.txtSoluongdutru.Name = "txtSoluongdutru";
			this.txtSoluongdutru.Size = new global::System.Drawing.Size(184, 21);
			this.txtSoluongdutru.TabIndex = 2;
			this.txtSoluongdutru.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.label3.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label3.Location = new global::System.Drawing.Point(688, 84);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(115, 20);
			this.label3.TabIndex = 4;
			this.label3.Text = "Số lượng dự trù:";
			this.label3.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtthuoc._backcolor = global::System.Drawing.SystemColors.Control;
			this.txtthuoc._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtthuoc.AllowedSelectPrice = false;
			this.txtthuoc.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtthuoc.AutoCompleteList");
			this.txtthuoc.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtthuoc.CaseSensitive = false;
			this.txtthuoc.CompareNoID = true;
			this.txtthuoc.DefaultCode = "-1";
			this.txtthuoc.DefaultID = "-1";
			this.txtthuoc.Drug_ID = null;
			this.txtthuoc.ExtraWidth = 0;
			this.txtthuoc.ExtraWidth_Pre = 0;
			this.txtthuoc.FillValueAfterSelect = true;
			this.txtthuoc.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtthuoc.GridView = false;
			this.txtthuoc.Location = new global::System.Drawing.Point(127, 84);
			this.txtthuoc.MaxHeight = 300;
			this.txtthuoc.MinTypedCharacters = 2;
			this.txtthuoc.MyCode = "-1";
			this.txtthuoc.MyID = "-1";
			this.txtthuoc.MyText = "";
			this.txtthuoc.Name = "txtthuoc";
			this.txtthuoc.RaiseEvent = true;
			this.txtthuoc.RaiseEventEnter = true;
			this.txtthuoc.RaiseEventEnterWhenEmpty = true;
			this.txtthuoc.SelectedIndex = -1;
			this.txtthuoc.Size = new global::System.Drawing.Size(419, 21);
			this.txtthuoc.splitChar = '@';
			this.txtthuoc.splitCharIDAndCode = '#';
			this.txtthuoc.TabIndex = 1;
			this.txtthuoc.TakeCode = false;
			this.txtthuoc.txtMyCode = null;
			this.txtthuoc.txtMyCode_Edit = null;
			this.txtthuoc.txtMyID = null;
			this.txtthuoc.txtMyID_Edit = null;
			this.txtthuoc.txtMyName = null;
			this.txtthuoc.txtMyName_Edit = null;
			this.txtthuoc.txtNext = null;
			this.label2.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label2.Location = new global::System.Drawing.Point(31, 85);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(90, 20);
			this.label2.TabIndex = 2;
			this.label2.Text = "Thuốc dự trù:";
			this.label2.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.Location = new global::System.Drawing.Point(31, 54);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(90, 20);
			this.label1.TabIndex = 1;
			this.label1.Text = "Chọn kho xuất:";
			this.label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cboKhoxuat.ComboStyle = global::Janus.Windows.EditControls.ComboStyle.DropDownList;
			this.cboKhoxuat.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cboKhoxuat.Location = new global::System.Drawing.Point(127, 54);
			this.cboKhoxuat.Name = "cboKhoxuat";
			this.cboKhoxuat.Size = new global::System.Drawing.Size(419, 21);
			this.cboKhoxuat.TabIndex = 0;
			this.cboKhoxuat.Text = "Kho thuốc";
			this.cboKhoxuat.SelectedIndexChanged += new global::System.EventHandler(this.cboKho_SelectedIndexChanged);
			this.cmdSave.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdSave.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSave.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSave.Image");
			this.cmdSave.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdSave.Location = new global::System.Drawing.Point(580, 491);
			this.cmdSave.Name = "cmdSave";
			this.cmdSave.Size = new global::System.Drawing.Size(133, 31);
			this.cmdSave.TabIndex = 6;
			this.cmdSave.Text = "Lưu thông tin ";
			this.cmdSave.Click += new global::System.EventHandler(this.cmdSave_Click);
			this.cmdExit.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdExit.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdExit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExit.Image");
			this.cmdExit.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdExit.Location = new global::System.Drawing.Point(858, 490);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(135, 31);
			this.cmdExit.TabIndex = 8;
			this.cmdExit.Text = "Thoát Form";
			this.cmdExit.Click += new global::System.EventHandler(this.cmdExit_Click);
			this.cmdHuydutru_all.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdHuydutru_all.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdHuydutru_all.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdHuydutru_all.Image");
			this.cmdHuydutru_all.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdHuydutru_all.Location = new global::System.Drawing.Point(425, 491);
			this.cmdHuydutru_all.Name = "cmdHuydutru_all";
			this.cmdHuydutru_all.Size = new global::System.Drawing.Size(149, 31);
			this.cmdHuydutru_all.TabIndex = 5;
			this.cmdHuydutru_all.TabStop = false;
			this.cmdHuydutru_all.Text = "Hủy dự trù";
			this.toolTip1.SetToolTip(this.cmdHuydutru_all, "Hủy dự trù cho các thuốc đánh dấu chọn trên lưới");
			this.cmdHuydutru_all.Visible = false;
			this.cmdHuydutru_all.Click += new global::System.EventHandler(this.cmdHuydutru_all_Click);
			this.cmdPrint.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdPrint.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdPrint.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdPrint.Image");
			this.cmdPrint.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdPrint.Location = new global::System.Drawing.Point(719, 490);
			this.cmdPrint.Name = "cmdPrint";
			this.cmdPrint.Size = new global::System.Drawing.Size(133, 31);
			this.cmdPrint.TabIndex = 7;
			this.cmdPrint.Text = "In dự trù";
			this.cmdPrint.Click += new global::System.EventHandler(this.cmdPrint_Click);
			this.toolTip1.IsBalloon = true;
			this.toolTip1.ToolTipTitle = "Trợ giúp";
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.None;
			base.ClientSize = new global::System.Drawing.Size(1008, 530);
			base.Controls.Add(this.cmdPrint);
			base.Controls.Add(this.chkUpdate);
			base.Controls.Add(this.cmdHuydutru_all);
			base.Controls.Add(this.uiGroupBox2);
			base.Controls.Add(this.uiGroupBox1);
			base.Controls.Add(this.cmdExit);
			base.Controls.Add(this.cmdSave);
			base.KeyPreview = true;
			base.Name = "frm_PhieuDuTru";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Quản lý lập dự trù thuốc trong kho/Cơ số tủ trực";
			base.Load += new global::System.EventHandler(this.frm_PhieuDuTru_Load);
			((global::System.ComponentModel.ISupportInitialize)this.grdList).EndInit();
			this.contextMenuStrip1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).EndInit();
			this.uiGroupBox2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			this.uiGroupBox1.PerformLayout();
			base.ResumeLayout(false);
		}

		// Token: 0x04001731 RID: 5937
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04001732 RID: 5938
		private global::Janus.Windows.GridEX.GridEX grdList;

		// Token: 0x04001733 RID: 5939
		private global::Janus.Windows.EditControls.UICheckBox chkUpdate;

		// Token: 0x04001734 RID: 5940
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox2;

		// Token: 0x04001735 RID: 5941
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x04001736 RID: 5942
		private global::Janus.Windows.EditControls.UIComboBox cboKhoxuat;

		// Token: 0x04001737 RID: 5943
		private global::Janus.Windows.EditControls.UIButton cmdSave;

		// Token: 0x04001738 RID: 5944
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x04001739 RID: 5945
		private global::System.Windows.Forms.Label label2;

		// Token: 0x0400173A RID: 5946
		private global::System.Windows.Forms.Label label1;

		// Token: 0x0400173B RID: 5947
		private global::System.Windows.Forms.Label label3;

		// Token: 0x0400173C RID: 5948
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Thuoc txtthuoc;

		// Token: 0x0400173D RID: 5949
		private global::MaskedTextBox.MaskedTextBox txtSoluongdutru;

		// Token: 0x0400173E RID: 5950
		private global::System.Windows.Forms.Label label4;

		// Token: 0x0400173F RID: 5951
		private global::Janus.Windows.EditControls.UIButton cmdHuydutru_all;

		// Token: 0x04001740 RID: 5952
		private global::System.Windows.Forms.ContextMenuStrip contextMenuStrip1;

		// Token: 0x04001741 RID: 5953
		private global::System.Windows.Forms.ToolStripMenuItem mnuHuy;

		// Token: 0x04001742 RID: 5954
		private global::System.Windows.Forms.ToolStripSeparator toolStripMenuItem1;

		// Token: 0x04001743 RID: 5955
		private global::System.Windows.Forms.ToolStripMenuItem mnuHuyAll;

		// Token: 0x04001744 RID: 5956
		private global::Janus.Windows.EditControls.UIButton cmdPrint;

		// Token: 0x04001745 RID: 5957
		private global::Janus.Windows.EditControls.UICheckBox chkHienthithuoccoDutru;

		// Token: 0x04001746 RID: 5958
		private global::System.Windows.Forms.ToolTip toolTip1;

		// Token: 0x04001747 RID: 5959
		private global::System.Windows.Forms.Label label5;

		// Token: 0x04001748 RID: 5960
		private global::Janus.Windows.EditControls.UIComboBox cboKhonhan;

		// Token: 0x04001749 RID: 5961
		private global::System.Windows.Forms.Label label6;

		// Token: 0x0400174A RID: 5962
		private global::Janus.Windows.EditControls.UIComboBox cboKhoalinh;
	}
}
