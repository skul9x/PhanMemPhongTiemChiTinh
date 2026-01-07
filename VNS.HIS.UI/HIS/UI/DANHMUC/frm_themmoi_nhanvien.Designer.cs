namespace VNS.HIS.UI.DANHMUC
{
	// Token: 0x02000104 RID: 260
	public partial class frm_themmoi_nhanvien : global::System.Windows.Forms.Form
	{
		// Token: 0x06001B68 RID: 7016 RVA: 0x0035F92C File Offset: 0x0035DB2C
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06001B69 RID: 7017 RVA: 0x0035F964 File Offset: 0x0035DB64
		private void InitializeComponent()
		{
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.DANHMUC.frm_themmoi_nhanvien));
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout2 = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout3 = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout4 = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout5 = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout6 = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout7 = new global::Janus.Windows.GridEX.GridEXLayout();
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.label3 = new global::System.Windows.Forms.Label();
			this.txtMachungchi = new global::System.Windows.Forms.TextBox();
			this.txtKhoa = new global::System.Windows.Forms.TextBox();
			this.cboUserName = new global::System.Windows.Forms.ComboBox();
			this.tabControl1 = new global::System.Windows.Forms.TabControl();
			this.tabPage1 = new global::System.Windows.Forms.TabPage();
			this.grdQuyen = new global::Janus.Windows.GridEX.GridEX();
			this.tabPage2 = new global::System.Windows.Forms.TabPage();
			this.grdKhoThuoc = new global::Janus.Windows.GridEX.GridEX();
			this.tabPage3 = new global::System.Windows.Forms.TabPage();
			this.grdPhongkham = new global::Janus.Windows.GridEX.GridEX();
			this.grdKhoa = new global::Janus.Windows.GridEX.GridEX();
			this.tabPage4 = new global::System.Windows.Forms.TabPage();
			this.grdKhoanoitru = new global::Janus.Windows.GridEX.GridEX();
			this.tabPage5 = new global::System.Windows.Forms.TabPage();
			this.grdDichvuCls = new global::Janus.Windows.GridEX.GridEX();
			this.tabPage6 = new global::System.Windows.Forms.TabPage();
			this.grdLoaiThuoc = new global::Janus.Windows.GridEX.GridEX();
			this.lblMsg = new global::System.Windows.Forms.Label();
			this.txtUID = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.label1 = new global::System.Windows.Forms.Label();
			this.txtmotathem = new global::System.Windows.Forms.TextBox();
			this.chkHienThi = new global::System.Windows.Forms.CheckBox();
			this.txtDeptType = new global::System.Windows.Forms.TextBox();
			this.label18 = new global::System.Windows.Forms.Label();
			this.Label9 = new global::System.Windows.Forms.Label();
			this.cboDepart = new global::System.Windows.Forms.ComboBox();
			this.Label5 = new global::System.Windows.Forms.Label();
			this.label4 = new global::System.Windows.Forms.Label();
			this.cboUpLevel = new global::System.Windows.Forms.ComboBox();
			this.cboStaffType = new global::System.Windows.Forms.ComboBox();
			this.txtStaffCode = new global::System.Windows.Forms.TextBox();
			this.label10 = new global::System.Windows.Forms.Label();
			this.Label8 = new global::System.Windows.Forms.Label();
			this.txtName = new global::System.Windows.Forms.TextBox();
			this.Label2 = new global::System.Windows.Forms.Label();
			this.txtID = new global::System.Windows.Forms.TextBox();
			this.cmdSave = new global::Janus.Windows.EditControls.UIButton();
			this.cmdExit = new global::Janus.Windows.EditControls.UIButton();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			this.tabControl1.SuspendLayout();
			this.tabPage1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdQuyen).BeginInit();
			this.tabPage2.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdKhoThuoc).BeginInit();
			this.tabPage3.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdPhongkham).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.grdKhoa).BeginInit();
			this.tabPage4.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdKhoanoitru).BeginInit();
			this.tabPage5.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdDichvuCls).BeginInit();
			this.tabPage6.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdLoaiThuoc).BeginInit();
			base.SuspendLayout();
			this.uiGroupBox1.BackColor = global::System.Drawing.Color.FromArgb(224, 224, 224);
			this.uiGroupBox1.Controls.Add(this.label3);
			this.uiGroupBox1.Controls.Add(this.txtMachungchi);
			this.uiGroupBox1.Controls.Add(this.txtKhoa);
			this.uiGroupBox1.Controls.Add(this.cboUserName);
			this.uiGroupBox1.Controls.Add(this.tabControl1);
			this.uiGroupBox1.Controls.Add(this.lblMsg);
			this.uiGroupBox1.Controls.Add(this.txtUID);
			this.uiGroupBox1.Controls.Add(this.label1);
			this.uiGroupBox1.Controls.Add(this.txtmotathem);
			this.uiGroupBox1.Controls.Add(this.chkHienThi);
			this.uiGroupBox1.Controls.Add(this.txtDeptType);
			this.uiGroupBox1.Controls.Add(this.label18);
			this.uiGroupBox1.Controls.Add(this.Label9);
			this.uiGroupBox1.Controls.Add(this.cboDepart);
			this.uiGroupBox1.Controls.Add(this.Label5);
			this.uiGroupBox1.Controls.Add(this.label4);
			this.uiGroupBox1.Controls.Add(this.cboUpLevel);
			this.uiGroupBox1.Controls.Add(this.cboStaffType);
			this.uiGroupBox1.Controls.Add(this.txtStaffCode);
			this.uiGroupBox1.Controls.Add(this.label10);
			this.uiGroupBox1.Controls.Add(this.Label8);
			this.uiGroupBox1.Controls.Add(this.txtName);
			this.uiGroupBox1.Controls.Add(this.Label2);
			this.uiGroupBox1.Controls.Add(this.txtID);
			this.uiGroupBox1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.uiGroupBox1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox1.FrameStyle = global::Janus.Windows.EditControls.FrameStyle.None;
			this.uiGroupBox1.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(732, 469);
			this.uiGroupBox1.TabIndex = 0;
			this.uiGroupBox1.Click += new global::System.EventHandler(this.uiGroupBox1_Click);
			this.label3.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label3.Location = new global::System.Drawing.Point(315, 8);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(99, 21);
			this.label3.TabIndex = 83;
			this.label3.Text = "Mã chứng chỉ:";
			this.label3.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtMachungchi.BackColor = global::System.Drawing.Color.White;
			this.txtMachungchi.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtMachungchi.CharacterCasing = global::System.Windows.Forms.CharacterCasing.Upper;
			this.txtMachungchi.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtMachungchi.Location = new global::System.Drawing.Point(416, 7);
			this.txtMachungchi.MaxLength = 50;
			this.txtMachungchi.Name = "txtMachungchi";
			this.txtMachungchi.Size = new global::System.Drawing.Size(153, 22);
			this.txtMachungchi.TabIndex = 82;
			this.txtKhoa.BackColor = global::System.Drawing.Color.White;
			this.txtKhoa.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtKhoa.CharacterCasing = global::System.Windows.Forms.CharacterCasing.Upper;
			this.txtKhoa.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtKhoa.Location = new global::System.Drawing.Point(646, 29);
			this.txtKhoa.MaxLength = 50;
			this.txtKhoa.Name = "txtKhoa";
			this.txtKhoa.Size = new global::System.Drawing.Size(20, 22);
			this.txtKhoa.TabIndex = 81;
			this.txtKhoa.Visible = false;
			this.cboUserName.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboUserName.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cboUserName.FormattingEnabled = true;
			this.cboUserName.Items.AddRange(new object[]
			{
				"Nhân viên phục vụ",
				"Lãnh đạo đơn vị"
			});
			this.cboUserName.Location = new global::System.Drawing.Point(158, 142);
			this.cboUserName.Name = "cboUserName";
			this.cboUserName.Size = new global::System.Drawing.Size(410, 24);
			this.cboUserName.TabIndex = 80;
			this.cboUserName.SelectedValueChanged += new global::System.EventHandler(this.cboUserName_SelectedValueChanged);
			this.tabControl1.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.tabControl1.Controls.Add(this.tabPage1);
			this.tabControl1.Controls.Add(this.tabPage2);
			this.tabControl1.Controls.Add(this.tabPage3);
			this.tabControl1.Controls.Add(this.tabPage4);
			this.tabControl1.Controls.Add(this.tabPage5);
			this.tabControl1.Controls.Add(this.tabPage6);
			this.tabControl1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.tabControl1.Location = new global::System.Drawing.Point(6, 201);
			this.tabControl1.Name = "tabControl1";
			this.tabControl1.SelectedIndex = 0;
			this.tabControl1.Size = new global::System.Drawing.Size(721, 211);
			this.tabControl1.TabIndex = 78;
			this.tabPage1.Controls.Add(this.grdQuyen);
			this.tabPage1.Location = new global::System.Drawing.Point(4, 24);
			this.tabPage1.Name = "tabPage1";
			this.tabPage1.Padding = new global::System.Windows.Forms.Padding(3);
			this.tabPage1.Size = new global::System.Drawing.Size(713, 183);
			this.tabPage1.TabIndex = 0;
			this.tabPage1.Text = "Quyền";
			this.tabPage1.UseVisualStyleBackColor = true;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdQuyen_DesignTimeLayout.LayoutString");
			this.grdQuyen.DesignTimeLayout = gridEXLayout;
			this.grdQuyen.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdQuyen.DynamicFiltering = true;
			this.grdQuyen.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdQuyen.FilterRowButtonStyle = global::Janus.Windows.GridEX.FilterRowButtonStyle.ConditionOperatorDropDown;
			this.grdQuyen.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdQuyen.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grdQuyen.GroupByBoxVisible = false;
			this.grdQuyen.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdQuyen.Location = new global::System.Drawing.Point(3, 3);
			this.grdQuyen.Name = "grdQuyen";
			this.grdQuyen.Size = new global::System.Drawing.Size(707, 177);
			this.grdQuyen.TabIndex = 74;
			this.grdQuyen.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.tabPage2.Controls.Add(this.grdKhoThuoc);
			this.tabPage2.Location = new global::System.Drawing.Point(4, 24);
			this.tabPage2.Name = "tabPage2";
			this.tabPage2.Padding = new global::System.Windows.Forms.Padding(3);
			this.tabPage2.Size = new global::System.Drawing.Size(713, 183);
			this.tabPage2.TabIndex = 1;
			this.tabPage2.Text = "Kho thuốc";
			this.tabPage2.UseVisualStyleBackColor = true;
			this.grdKhoThuoc.DefaultFilterRowComparison = global::Janus.Windows.GridEX.FilterConditionOperator.Contains;
			gridEXLayout2.LayoutString = componentResourceManager.GetString("grdKhoThuoc_DesignTimeLayout.LayoutString");
			this.grdKhoThuoc.DesignTimeLayout = gridEXLayout2;
			this.grdKhoThuoc.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdKhoThuoc.DynamicFiltering = true;
			this.grdKhoThuoc.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdKhoThuoc.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.LemonChiffon;
			this.grdKhoThuoc.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdKhoThuoc.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grdKhoThuoc.GroupByBoxVisible = false;
			this.grdKhoThuoc.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdKhoThuoc.Location = new global::System.Drawing.Point(3, 3);
			this.grdKhoThuoc.Name = "grdKhoThuoc";
			this.grdKhoThuoc.Size = new global::System.Drawing.Size(707, 177);
			this.grdKhoThuoc.TabIndex = 72;
			this.grdKhoThuoc.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.tabPage3.Controls.Add(this.grdPhongkham);
			this.tabPage3.Controls.Add(this.grdKhoa);
			this.tabPage3.Location = new global::System.Drawing.Point(4, 24);
			this.tabPage3.Name = "tabPage3";
			this.tabPage3.Padding = new global::System.Windows.Forms.Padding(3);
			this.tabPage3.Size = new global::System.Drawing.Size(713, 183);
			this.tabPage3.TabIndex = 2;
			this.tabPage3.Text = "Khoa ngoại trú";
			this.tabPage3.UseVisualStyleBackColor = true;
			gridEXLayout3.LayoutString = componentResourceManager.GetString("grdPhongkham_DesignTimeLayout.LayoutString");
			this.grdPhongkham.DesignTimeLayout = gridEXLayout3;
			this.grdPhongkham.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdPhongkham.DynamicFiltering = true;
			this.grdPhongkham.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdPhongkham.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdPhongkham.GroupByBoxVisible = false;
			this.grdPhongkham.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdPhongkham.Location = new global::System.Drawing.Point(287, 3);
			this.grdPhongkham.Name = "grdPhongkham";
			this.grdPhongkham.Size = new global::System.Drawing.Size(423, 177);
			this.grdPhongkham.TabIndex = 72;
			this.grdPhongkham.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			gridEXLayout4.LayoutString = componentResourceManager.GetString("grdKhoa_DesignTimeLayout.LayoutString");
			this.grdKhoa.DesignTimeLayout = gridEXLayout4;
			this.grdKhoa.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.grdKhoa.DynamicFiltering = true;
			this.grdKhoa.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdKhoa.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdKhoa.GroupByBoxVisible = false;
			this.grdKhoa.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdKhoa.Location = new global::System.Drawing.Point(3, 3);
			this.grdKhoa.Name = "grdKhoa";
			this.grdKhoa.Size = new global::System.Drawing.Size(284, 177);
			this.grdKhoa.TabIndex = 73;
			this.grdKhoa.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.tabPage4.Controls.Add(this.grdKhoanoitru);
			this.tabPage4.Location = new global::System.Drawing.Point(4, 24);
			this.tabPage4.Name = "tabPage4";
			this.tabPage4.Padding = new global::System.Windows.Forms.Padding(3);
			this.tabPage4.Size = new global::System.Drawing.Size(713, 183);
			this.tabPage4.TabIndex = 3;
			this.tabPage4.Text = "Khoa nội trú";
			this.tabPage4.UseVisualStyleBackColor = true;
			gridEXLayout5.LayoutString = componentResourceManager.GetString("grdKhoanoitru_DesignTimeLayout.LayoutString");
			this.grdKhoanoitru.DesignTimeLayout = gridEXLayout5;
			this.grdKhoanoitru.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdKhoanoitru.DynamicFiltering = true;
			this.grdKhoanoitru.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdKhoanoitru.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdKhoanoitru.GroupByBoxVisible = false;
			this.grdKhoanoitru.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdKhoanoitru.Location = new global::System.Drawing.Point(3, 3);
			this.grdKhoanoitru.Name = "grdKhoanoitru";
			this.grdKhoanoitru.Size = new global::System.Drawing.Size(707, 177);
			this.grdKhoanoitru.TabIndex = 73;
			this.grdKhoanoitru.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.tabPage5.Controls.Add(this.grdDichvuCls);
			this.tabPage5.Location = new global::System.Drawing.Point(4, 24);
			this.tabPage5.Name = "tabPage5";
			this.tabPage5.Size = new global::System.Drawing.Size(713, 183);
			this.tabPage5.TabIndex = 4;
			this.tabPage5.Text = "Loại Dịch vụ CLS";
			this.tabPage5.UseVisualStyleBackColor = true;
			gridEXLayout6.LayoutString = componentResourceManager.GetString("grdDichvuCls_DesignTimeLayout.LayoutString");
			this.grdDichvuCls.DesignTimeLayout = gridEXLayout6;
			this.grdDichvuCls.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdDichvuCls.DynamicFiltering = true;
			this.grdDichvuCls.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdDichvuCls.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdDichvuCls.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grdDichvuCls.GroupByBoxVisible = false;
			this.grdDichvuCls.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdDichvuCls.Location = new global::System.Drawing.Point(0, 0);
			this.grdDichvuCls.Name = "grdDichvuCls";
			this.grdDichvuCls.Size = new global::System.Drawing.Size(713, 183);
			this.grdDichvuCls.TabIndex = 75;
			this.grdDichvuCls.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.tabPage6.Controls.Add(this.grdLoaiThuoc);
			this.tabPage6.Location = new global::System.Drawing.Point(4, 24);
			this.tabPage6.Name = "tabPage6";
			this.tabPage6.Size = new global::System.Drawing.Size(713, 183);
			this.tabPage6.TabIndex = 5;
			this.tabPage6.Text = "Loại thuốc";
			this.tabPage6.UseVisualStyleBackColor = true;
			this.grdLoaiThuoc.DefaultFilterRowComparison = global::Janus.Windows.GridEX.FilterConditionOperator.Contains;
			gridEXLayout7.LayoutString = componentResourceManager.GetString("grdLoaiThuoc_DesignTimeLayout.LayoutString");
			this.grdLoaiThuoc.DesignTimeLayout = gridEXLayout7;
			this.grdLoaiThuoc.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdLoaiThuoc.DynamicFiltering = true;
			this.grdLoaiThuoc.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdLoaiThuoc.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdLoaiThuoc.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdLoaiThuoc.GroupByBoxVisible = false;
			this.grdLoaiThuoc.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdLoaiThuoc.Location = new global::System.Drawing.Point(0, 0);
			this.grdLoaiThuoc.Name = "grdLoaiThuoc";
			this.grdLoaiThuoc.Size = new global::System.Drawing.Size(713, 183);
			this.grdLoaiThuoc.TabIndex = 74;
			this.grdLoaiThuoc.UseGroupRowSelector = true;
			this.grdLoaiThuoc.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.lblMsg.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.lblMsg.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblMsg.Location = new global::System.Drawing.Point(0, 448);
			this.lblMsg.Name = "lblMsg";
			this.lblMsg.Size = new global::System.Drawing.Size(732, 21);
			this.lblMsg.TabIndex = 79;
			this.lblMsg.Text = "Msg";
			this.lblMsg.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtUID._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtUID._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtUID._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtUID.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtUID.AutoCompleteList");
			this.txtUID.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtUID.CaseSensitive = false;
			this.txtUID.CompareNoID = true;
			this.txtUID.DefaultCode = "-1";
			this.txtUID.DefaultID = "-1";
			this.txtUID.Drug_ID = null;
			this.txtUID.ExtraWidth = 0;
			this.txtUID.FillValueAfterSelect = false;
			this.txtUID.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtUID.Location = new global::System.Drawing.Point(650, 146);
			this.txtUID.MaxHeight = 289;
			this.txtUID.MinTypedCharacters = 2;
			this.txtUID.MyCode = "-1";
			this.txtUID.MyID = "-1";
			this.txtUID.MyText = "";
			this.txtUID.Name = "txtUID";
			this.txtUID.RaiseEvent = true;
			this.txtUID.RaiseEventEnter = true;
			this.txtUID.RaiseEventEnterWhenEmpty = true;
			this.txtUID.SelectedIndex = -1;
			this.txtUID.Size = new global::System.Drawing.Size(77, 21);
			this.txtUID.splitChar = '@';
			this.txtUID.splitCharIDAndCode = '#';
			this.txtUID.TabIndex = 7;
			this.txtUID.TakeCode = false;
			this.txtUID.txtMyCode = null;
			this.txtUID.txtMyCode_Edit = null;
			this.txtUID.txtMyID = null;
			this.txtUID.txtMyID_Edit = null;
			this.txtUID.txtMyName = null;
			this.txtUID.txtMyName_Edit = null;
			this.txtUID.txtNext = null;
			this.txtUID.Visible = false;
			this.label1.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.Location = new global::System.Drawing.Point(3, 420);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(80, 21);
			this.label1.TabIndex = 76;
			this.label1.Text = "Mô tả thêm";
			this.label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtmotathem.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtmotathem.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtmotathem.Location = new global::System.Drawing.Point(80, 418);
			this.txtmotathem.MaxLength = 100;
			this.txtmotathem.Name = "txtmotathem";
			this.txtmotathem.Size = new global::System.Drawing.Size(643, 22);
			this.txtmotathem.TabIndex = 75;
			this.chkHienThi.AutoSize = true;
			this.chkHienThi.Checked = true;
			this.chkHienThi.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkHienThi.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkHienThi.ForeColor = global::System.Drawing.Color.Navy;
			this.chkHienThi.Location = new global::System.Drawing.Point(160, 173);
			this.chkHienThi.Name = "chkHienThi";
			this.chkHienThi.Size = new global::System.Drawing.Size(118, 20);
			this.chkHienThi.TabIndex = 67;
			this.chkHienThi.Text = "Đang hoạt động";
			this.chkHienThi.UseVisualStyleBackColor = true;
			this.txtDeptType.BackColor = global::System.Drawing.Color.White;
			this.txtDeptType.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtDeptType.CharacterCasing = global::System.Windows.Forms.CharacterCasing.Upper;
			this.txtDeptType.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtDeptType.Location = new global::System.Drawing.Point(664, 67);
			this.txtDeptType.MaxLength = 50;
			this.txtDeptType.Name = "txtDeptType";
			this.txtDeptType.Size = new global::System.Drawing.Size(10, 20);
			this.txtDeptType.TabIndex = 62;
			this.txtDeptType.Visible = false;
			this.label18.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label18.Location = new global::System.Drawing.Point(44, 114);
			this.label18.Name = "label18";
			this.label18.Size = new global::System.Drawing.Size(109, 21);
			this.label18.TabIndex = 59;
			this.label18.Text = "Phòng chính:";
			this.label18.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.Label9.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Label9.Location = new global::System.Drawing.Point(44, 144);
			this.Label9.Name = "Label9";
			this.Label9.Size = new global::System.Drawing.Size(109, 21);
			this.Label9.TabIndex = 58;
			this.Label9.Text = "UserName:";
			this.Label9.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cboDepart.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboDepart.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cboDepart.FormattingEnabled = true;
			this.cboDepart.Items.AddRange(new object[]
			{
				"Nhân viên phục vụ",
				"Lãnh đạo đơn vị"
			});
			this.cboDepart.Location = new global::System.Drawing.Point(159, 114);
			this.cboDepart.Name = "cboDepart";
			this.cboDepart.Size = new global::System.Drawing.Size(410, 24);
			this.cboDepart.TabIndex = 4;
			this.Label5.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Label5.Location = new global::System.Drawing.Point(44, 171);
			this.Label5.Name = "Label5";
			this.Label5.Size = new global::System.Drawing.Size(109, 21);
			this.Label5.TabIndex = 56;
			this.Label5.Text = "Tình trạng:";
			this.Label5.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label4.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label4.Location = new global::System.Drawing.Point(44, 87);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(109, 21);
			this.label4.TabIndex = 51;
			this.label4.Text = "Khoa chính:";
			this.label4.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cboUpLevel.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboUpLevel.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cboUpLevel.FormattingEnabled = true;
			this.cboUpLevel.Items.AddRange(new object[]
			{
				"Nhân viên phục vụ",
				"Lãnh đạo đơn vị"
			});
			this.cboUpLevel.Location = new global::System.Drawing.Point(160, 86);
			this.cboUpLevel.Name = "cboUpLevel";
			this.cboUpLevel.Size = new global::System.Drawing.Size(409, 24);
			this.cboUpLevel.TabIndex = 3;
			this.cboUpLevel.SelectedIndexChanged += new global::System.EventHandler(this.cboUpLevel_SelectedIndexChanged);
			this.cboStaffType.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboStaffType.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cboStaffType.FormattingEnabled = true;
			this.cboStaffType.Items.AddRange(new object[]
			{
				"Nhân viên phục vụ",
				"Lãnh đạo đơn vị"
			});
			this.cboStaffType.Location = new global::System.Drawing.Point(160, 59);
			this.cboStaffType.Name = "cboStaffType";
			this.cboStaffType.Size = new global::System.Drawing.Size(410, 24);
			this.cboStaffType.TabIndex = 2;
			this.txtStaffCode.BackColor = global::System.Drawing.Color.White;
			this.txtStaffCode.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtStaffCode.CharacterCasing = global::System.Windows.Forms.CharacterCasing.Upper;
			this.txtStaffCode.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtStaffCode.Location = new global::System.Drawing.Point(160, 8);
			this.txtStaffCode.MaxLength = 50;
			this.txtStaffCode.Name = "txtStaffCode";
			this.txtStaffCode.Size = new global::System.Drawing.Size(152, 22);
			this.txtStaffCode.TabIndex = 0;
			this.label10.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label10.ForeColor = global::System.Drawing.Color.Red;
			this.label10.Location = new global::System.Drawing.Point(44, 8);
			this.label10.Name = "label10";
			this.label10.Size = new global::System.Drawing.Size(109, 21);
			this.label10.TabIndex = 44;
			this.label10.Text = "Mã nhân viên:";
			this.label10.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.Label8.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Label8.ForeColor = global::System.Drawing.Color.Red;
			this.Label8.Location = new global::System.Drawing.Point(44, 62);
			this.Label8.Name = "Label8";
			this.Label8.Size = new global::System.Drawing.Size(109, 21);
			this.Label8.TabIndex = 43;
			this.Label8.Text = "Loại nhân viên:";
			this.Label8.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtName.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtName.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtName.Location = new global::System.Drawing.Point(160, 33);
			this.txtName.MaxLength = 100;
			this.txtName.Name = "txtName";
			this.txtName.Size = new global::System.Drawing.Size(409, 22);
			this.txtName.TabIndex = 1;
			this.Label2.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Label2.ForeColor = global::System.Drawing.Color.Red;
			this.Label2.Location = new global::System.Drawing.Point(44, 34);
			this.Label2.Name = "Label2";
			this.Label2.Size = new global::System.Drawing.Size(109, 21);
			this.Label2.TabIndex = 39;
			this.Label2.Text = "Tên nhân viên:";
			this.Label2.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtID.BackColor = global::System.Drawing.Color.WhiteSmoke;
			this.txtID.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtID.Enabled = false;
			this.txtID.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtID.Location = new global::System.Drawing.Point(160, 8);
			this.txtID.Name = "txtID";
			this.txtID.Size = new global::System.Drawing.Size(84, 22);
			this.txtID.TabIndex = 35;
			this.cmdSave.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdSave.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSave.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSave.Image");
			this.cmdSave.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdSave.Location = new global::System.Drawing.Point(232, 477);
			this.cmdSave.Name = "cmdSave";
			this.cmdSave.Size = new global::System.Drawing.Size(137, 32);
			this.cmdSave.TabIndex = 1;
			this.cmdSave.Text = "Lưu thông tin ";
			this.cmdSave.ToolTipText = "Lưu lại thông tin ";
			this.cmdSave.Click += new global::System.EventHandler(this.cmdSave_Click);
			this.cmdExit.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdExit.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdExit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExit.Image");
			this.cmdExit.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdExit.Location = new global::System.Drawing.Point(375, 477);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(139, 32);
			this.cmdExit.TabIndex = 2;
			this.cmdExit.Text = "Thoát(Esc)";
			this.cmdExit.ToolTipText = "Thoát Form hiện tại";
			this.cmdExit.Click += new global::System.EventHandler(this.cmdExit_Click);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.None;
			base.ClientSize = new global::System.Drawing.Size(732, 521);
			base.Controls.Add(this.cmdSave);
			base.Controls.Add(this.uiGroupBox1);
			base.Controls.Add(this.cmdExit);
			this.Font = new global::System.Drawing.Font("Tahoma", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedDialog;
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_themmoi_nhanvien";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Thông tin nhân viên";
			base.Load += new global::System.EventHandler(this.frm_themmoi_nhanvien_Load);
			base.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.frm_themmoi_nhanvien_KeyDown);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			this.uiGroupBox1.PerformLayout();
			this.tabControl1.ResumeLayout(false);
			this.tabPage1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdQuyen).EndInit();
			this.tabPage2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdKhoThuoc).EndInit();
			this.tabPage3.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdPhongkham).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.grdKhoa).EndInit();
			this.tabPage4.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdKhoanoitru).EndInit();
			this.tabPage5.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdDichvuCls).EndInit();
			this.tabPage6.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdLoaiThuoc).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x04002CC4 RID: 11460
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04002CC5 RID: 11461
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x04002CC6 RID: 11462
		internal global::System.Windows.Forms.Label label4;

		// Token: 0x04002CC7 RID: 11463
		internal global::System.Windows.Forms.ComboBox cboUpLevel;

		// Token: 0x04002CC8 RID: 11464
		internal global::System.Windows.Forms.ComboBox cboStaffType;

		// Token: 0x04002CC9 RID: 11465
		internal global::System.Windows.Forms.TextBox txtStaffCode;

		// Token: 0x04002CCA RID: 11466
		internal global::System.Windows.Forms.Label label10;

		// Token: 0x04002CCB RID: 11467
		internal global::System.Windows.Forms.Label Label8;

		// Token: 0x04002CCC RID: 11468
		internal global::System.Windows.Forms.TextBox txtName;

		// Token: 0x04002CCD RID: 11469
		internal global::System.Windows.Forms.Label Label2;

		// Token: 0x04002CCE RID: 11470
		internal global::System.Windows.Forms.TextBox txtID;

		// Token: 0x04002CCF RID: 11471
		internal global::System.Windows.Forms.Label label18;

		// Token: 0x04002CD0 RID: 11472
		internal global::System.Windows.Forms.Label Label9;

		// Token: 0x04002CD1 RID: 11473
		internal global::System.Windows.Forms.ComboBox cboDepart;

		// Token: 0x04002CD2 RID: 11474
		internal global::System.Windows.Forms.Label Label5;

		// Token: 0x04002CD3 RID: 11475
		private global::Janus.Windows.EditControls.UIButton cmdSave;

		// Token: 0x04002CD4 RID: 11476
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x04002CD5 RID: 11477
		internal global::System.Windows.Forms.TextBox txtDeptType;

		// Token: 0x04002CD6 RID: 11478
		private global::System.Windows.Forms.CheckBox chkHienThi;

		// Token: 0x04002CD7 RID: 11479
		internal global::System.Windows.Forms.Label label1;

		// Token: 0x04002CD8 RID: 11480
		internal global::System.Windows.Forms.TextBox txtmotathem;

		// Token: 0x04002CD9 RID: 11481
		private global::Janus.Windows.GridEX.GridEX grdKhoThuoc;

		// Token: 0x04002CDA RID: 11482
		private global::Janus.Windows.GridEX.GridEX grdPhongkham;

		// Token: 0x04002CDB RID: 11483
		private global::System.Windows.Forms.TabControl tabControl1;

		// Token: 0x04002CDC RID: 11484
		private global::System.Windows.Forms.TabPage tabPage1;

		// Token: 0x04002CDD RID: 11485
		private global::System.Windows.Forms.TabPage tabPage2;

		// Token: 0x04002CDE RID: 11486
		private global::System.Windows.Forms.TabPage tabPage3;

		// Token: 0x04002CDF RID: 11487
		private global::Janus.Windows.GridEX.GridEX grdKhoa;

		// Token: 0x04002CE0 RID: 11488
		private global::System.Windows.Forms.TabPage tabPage4;

		// Token: 0x04002CE1 RID: 11489
		private global::Janus.Windows.GridEX.GridEX grdKhoanoitru;

		// Token: 0x04002CE2 RID: 11490
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtUID;

		// Token: 0x04002CE3 RID: 11491
		internal global::System.Windows.Forms.Label lblMsg;

		// Token: 0x04002CE4 RID: 11492
		private global::Janus.Windows.GridEX.GridEX grdQuyen;

		// Token: 0x04002CE5 RID: 11493
		private global::System.Windows.Forms.TabPage tabPage5;

		// Token: 0x04002CE6 RID: 11494
		private global::Janus.Windows.GridEX.GridEX grdDichvuCls;

		// Token: 0x04002CE7 RID: 11495
		private global::System.Windows.Forms.TabPage tabPage6;

		// Token: 0x04002CE8 RID: 11496
		private global::Janus.Windows.GridEX.GridEX grdLoaiThuoc;

		// Token: 0x04002CE9 RID: 11497
		internal global::System.Windows.Forms.ComboBox cboUserName;

		// Token: 0x04002CEA RID: 11498
		internal global::System.Windows.Forms.TextBox txtKhoa;

		// Token: 0x04002CEB RID: 11499
		internal global::System.Windows.Forms.Label label3;

		// Token: 0x04002CEC RID: 11500
		internal global::System.Windows.Forms.TextBox txtMachungchi;
	}
}
