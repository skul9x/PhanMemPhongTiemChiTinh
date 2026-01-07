namespace VNS.HIS.UI.DANHMUC
{
	// Token: 0x0200007A RID: 122
	public partial class frm_themmoi_diachinh_new : global::System.Windows.Forms.Form
	{
		// Token: 0x0600083A RID: 2106 RVA: 0x001165BC File Offset: 0x001147BC
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600083B RID: 2107 RVA: 0x001165F4 File Offset: 0x001147F4
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.DANHMUC.frm_themmoi_diachinh_new));
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout2 = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout3 = new global::Janus.Windows.GridEX.GridEXLayout();
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.cmdExit = new global::Janus.Windows.EditControls.UIButton();
			this.cmdClear = new global::Janus.Windows.EditControls.UIButton();
			this.cmdSave = new global::Janus.Windows.EditControls.UIButton();
			this.lblMessge = new global::System.Windows.Forms.Label();
			this.uiGroupBox2 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.grpQuanHuyen = new global::System.Windows.Forms.GroupBox();
			this.lblMsgQH = new global::System.Windows.Forms.Label();
			this.grdQuanHuyen = new global::Janus.Windows.GridEX.GridEX();
			this.txtMoTaQuanHuyen = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtTenQuanHuyen = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtMaQuanHuyen = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label4 = new global::System.Windows.Forms.Label();
			this.label5 = new global::System.Windows.Forms.Label();
			this.label6 = new global::System.Windows.Forms.Label();
			this.grpXaPhuong = new global::System.Windows.Forms.GroupBox();
			this.lblMsgXP = new global::System.Windows.Forms.Label();
			this.grdXaPhuong = new global::Janus.Windows.GridEX.GridEX();
			this.txtMoTaXaPhuong = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtTenXaPhuong = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtMaXaPhuong = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label9 = new global::System.Windows.Forms.Label();
			this.label7 = new global::System.Windows.Forms.Label();
			this.label8 = new global::System.Windows.Forms.Label();
			this.grpTinhThanh = new global::System.Windows.Forms.GroupBox();
			this.lblMsgTP = new global::System.Windows.Forms.Label();
			this.grdTinhThanh = new global::Janus.Windows.GridEX.GridEX();
			this.txtMoTaTinhThanh = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtTenTinhthanh = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtMaTinhThanh = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label3 = new global::System.Windows.Forms.Label();
			this.label2 = new global::System.Windows.Forms.Label();
			this.label1 = new global::System.Windows.Forms.Label();
			this.toolTip1 = new global::System.Windows.Forms.ToolTip(this.components);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).BeginInit();
			this.uiGroupBox2.SuspendLayout();
			this.grpQuanHuyen.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdQuanHuyen).BeginInit();
			this.grpXaPhuong.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdXaPhuong).BeginInit();
			this.grpTinhThanh.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdTinhThanh).BeginInit();
			base.SuspendLayout();
			this.uiGroupBox1.Controls.Add(this.cmdExit);
			this.uiGroupBox1.Controls.Add(this.cmdClear);
			this.uiGroupBox1.Controls.Add(this.cmdSave);
			this.uiGroupBox1.Controls.Add(this.lblMessge);
			this.uiGroupBox1.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.uiGroupBox1.Location = new global::System.Drawing.Point(0, 408);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(1008, 52);
			this.uiGroupBox1.TabIndex = 3;
			this.uiGroupBox1.Text = "Chức năng";
			this.cmdExit.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdExit.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdExit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExit.Image");
			this.cmdExit.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdExit.Location = new global::System.Drawing.Point(608, 15);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(110, 30);
			this.cmdExit.TabIndex = 35;
			this.cmdExit.Text = "Thoát";
			this.toolTip1.SetToolTip(this.cmdExit, "Esc=Thoát khỏi chức năng");
			this.cmdClear.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdClear.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdClear.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdClear.Image");
			this.cmdClear.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdClear.Location = new global::System.Drawing.Point(487, 15);
			this.cmdClear.Name = "cmdClear";
			this.cmdClear.Size = new global::System.Drawing.Size(110, 30);
			this.cmdClear.TabIndex = 34;
			this.cmdClear.Text = "Làm sạch";
			this.toolTip1.SetToolTip(this.cmdClear, "Ctrl+X=Làm sạch thông tin");
			this.cmdSave.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdSave.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSave.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSave.Image");
			this.cmdSave.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdSave.Location = new global::System.Drawing.Point(366, 15);
			this.cmdSave.Name = "cmdSave";
			this.cmdSave.Size = new global::System.Drawing.Size(110, 30);
			this.cmdSave.TabIndex = 33;
			this.cmdSave.Text = "Lưu";
			this.toolTip1.SetToolTip(this.cmdSave, "Ctrl+S để lưu lại thông tin");
			this.lblMessge.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Bold | global::System.Drawing.FontStyle.Italic, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblMessge.ForeColor = global::System.Drawing.Color.Black;
			this.lblMessge.Location = new global::System.Drawing.Point(15, 16);
			this.lblMessge.Name = "lblMessge";
			this.lblMessge.Size = new global::System.Drawing.Size(322, 29);
			this.lblMessge.TabIndex = 14;
			this.lblMessge.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.uiGroupBox2.Controls.Add(this.grpQuanHuyen);
			this.uiGroupBox2.Controls.Add(this.grpXaPhuong);
			this.uiGroupBox2.Controls.Add(this.grpTinhThanh);
			this.uiGroupBox2.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox2.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox2.Name = "uiGroupBox2";
			this.uiGroupBox2.Size = new global::System.Drawing.Size(1008, 408);
			this.uiGroupBox2.TabIndex = 4;
			this.grpQuanHuyen.Controls.Add(this.lblMsgQH);
			this.grpQuanHuyen.Controls.Add(this.grdQuanHuyen);
			this.grpQuanHuyen.Controls.Add(this.txtMoTaQuanHuyen);
			this.grpQuanHuyen.Controls.Add(this.txtTenQuanHuyen);
			this.grpQuanHuyen.Controls.Add(this.txtMaQuanHuyen);
			this.grpQuanHuyen.Controls.Add(this.label4);
			this.grpQuanHuyen.Controls.Add(this.label5);
			this.grpQuanHuyen.Controls.Add(this.label6);
			this.grpQuanHuyen.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grpQuanHuyen.Location = new global::System.Drawing.Point(337, 8);
			this.grpQuanHuyen.Name = "grpQuanHuyen";
			this.grpQuanHuyen.Size = new global::System.Drawing.Size(340, 397);
			this.grpQuanHuyen.TabIndex = 5;
			this.grpQuanHuyen.TabStop = false;
			this.grpQuanHuyen.Text = "Thông tin Quận/Huyện";
			this.lblMsgQH.AutoSize = true;
			this.lblMsgQH.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblMsgQH.ForeColor = global::System.Drawing.Color.Maroon;
			this.lblMsgQH.Location = new global::System.Drawing.Point(74, 107);
			this.lblMsgQH.Name = "lblMsgQH";
			this.lblMsgQH.Size = new global::System.Drawing.Size(65, 15);
			this.lblMsgQH.TabIndex = 14;
			this.lblMsgQH.Text = "Thêm mới";
			this.grdQuanHuyen.AllowEdit = global::Janus.Windows.GridEX.InheritableBoolean.False;
			this.grdQuanHuyen.AlternatingColors = true;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdQuanHuyen_DesignTimeLayout.LayoutString");
			this.grdQuanHuyen.DesignTimeLayout = gridEXLayout;
			this.grdQuanHuyen.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.grdQuanHuyen.DynamicFiltering = true;
			this.grdQuanHuyen.EnterKeyBehavior = global::Janus.Windows.GridEX.EnterKeyBehavior.None;
			this.grdQuanHuyen.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdQuanHuyen.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(255, 255, 192);
			this.grdQuanHuyen.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdQuanHuyen.GridLineStyle = global::Janus.Windows.GridEX.GridLineStyle.Solid;
			this.grdQuanHuyen.GroupByBoxVisible = false;
			this.grdQuanHuyen.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdQuanHuyen.Location = new global::System.Drawing.Point(3, 130);
			this.grdQuanHuyen.Name = "grdQuanHuyen";
			this.grdQuanHuyen.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdQuanHuyen.SelectionMode = global::Janus.Windows.GridEX.SelectionMode.MultipleSelection;
			this.grdQuanHuyen.Size = new global::System.Drawing.Size(334, 264);
			this.grdQuanHuyen.TabIndex = 13;
			this.grdQuanHuyen.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.grdQuanHuyen.SelectionChanged += new global::System.EventHandler(this.grdQuanHuyen_SelectionChanged);
			this.grdQuanHuyen.DoubleClick += new global::System.EventHandler(this.grdQuanHuyen_DoubleClick);
			this.grdQuanHuyen.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.grdQuanHuyen_KeyDown);
			this.txtMoTaQuanHuyen.Location = new global::System.Drawing.Point(77, 78);
			this.txtMoTaQuanHuyen.Name = "txtMoTaQuanHuyen";
			this.txtMoTaQuanHuyen.Size = new global::System.Drawing.Size(212, 21);
			this.txtMoTaQuanHuyen.TabIndex = 12;
			this.txtMoTaQuanHuyen.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.txtMoTaQuanHuyen_KeyDown);
			this.txtTenQuanHuyen.Location = new global::System.Drawing.Point(77, 54);
			this.txtTenQuanHuyen.Name = "txtTenQuanHuyen";
			this.txtTenQuanHuyen.Size = new global::System.Drawing.Size(212, 21);
			this.txtTenQuanHuyen.TabIndex = 11;
			this.txtTenQuanHuyen.TextChanged += new global::System.EventHandler(this.txtTenQuanHuyen_TextChanged);
			this.txtTenQuanHuyen.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.txtTenQuanHuyen_KeyDown);
			this.txtMaQuanHuyen.Location = new global::System.Drawing.Point(77, 29);
			this.txtMaQuanHuyen.Name = "txtMaQuanHuyen";
			this.txtMaQuanHuyen.Size = new global::System.Drawing.Size(212, 21);
			this.txtMaQuanHuyen.TabIndex = 10;
			this.txtMaQuanHuyen.TextChanged += new global::System.EventHandler(this.txtMaQuanHuyen_TextChanged);
			this.txtMaQuanHuyen.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.txtMaQuanHuyen_KeyDown);
			this.label4.AutoSize = true;
			this.label4.Location = new global::System.Drawing.Point(8, 85);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(46, 15);
			this.label4.TabIndex = 9;
			this.label4.Text = "Viết tắt:";
			this.label5.AutoSize = true;
			this.label5.Location = new global::System.Drawing.Point(8, 58);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(52, 15);
			this.label5.TabIndex = 8;
			this.label5.Text = "Tên QH:";
			this.label6.AutoSize = true;
			this.label6.Location = new global::System.Drawing.Point(8, 29);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(47, 15);
			this.label6.TabIndex = 7;
			this.label6.Text = "Mã QH:";
			this.grpXaPhuong.Controls.Add(this.lblMsgXP);
			this.grpXaPhuong.Controls.Add(this.grdXaPhuong);
			this.grpXaPhuong.Controls.Add(this.txtMoTaXaPhuong);
			this.grpXaPhuong.Controls.Add(this.txtTenXaPhuong);
			this.grpXaPhuong.Controls.Add(this.txtMaXaPhuong);
			this.grpXaPhuong.Controls.Add(this.label9);
			this.grpXaPhuong.Controls.Add(this.label7);
			this.grpXaPhuong.Controls.Add(this.label8);
			this.grpXaPhuong.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.grpXaPhuong.Location = new global::System.Drawing.Point(677, 8);
			this.grpXaPhuong.Name = "grpXaPhuong";
			this.grpXaPhuong.Size = new global::System.Drawing.Size(328, 397);
			this.grpXaPhuong.TabIndex = 4;
			this.grpXaPhuong.TabStop = false;
			this.grpXaPhuong.Text = "Thông tin Xã/Phường";
			this.lblMsgXP.AutoSize = true;
			this.lblMsgXP.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblMsgXP.ForeColor = global::System.Drawing.Color.Maroon;
			this.lblMsgXP.Location = new global::System.Drawing.Point(77, 107);
			this.lblMsgXP.Name = "lblMsgXP";
			this.lblMsgXP.Size = new global::System.Drawing.Size(65, 15);
			this.lblMsgXP.TabIndex = 15;
			this.lblMsgXP.Text = "Thêm mới";
			this.grdXaPhuong.AllowEdit = global::Janus.Windows.GridEX.InheritableBoolean.False;
			this.grdXaPhuong.AlternatingColors = true;
			gridEXLayout2.LayoutString = componentResourceManager.GetString("grdXaPhuong_DesignTimeLayout.LayoutString");
			this.grdXaPhuong.DesignTimeLayout = gridEXLayout2;
			this.grdXaPhuong.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.grdXaPhuong.DynamicFiltering = true;
			this.grdXaPhuong.EnterKeyBehavior = global::Janus.Windows.GridEX.EnterKeyBehavior.None;
			this.grdXaPhuong.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdXaPhuong.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(255, 255, 192);
			this.grdXaPhuong.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdXaPhuong.GridLineStyle = global::Janus.Windows.GridEX.GridLineStyle.Solid;
			this.grdXaPhuong.GroupByBoxVisible = false;
			this.grdXaPhuong.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdXaPhuong.Location = new global::System.Drawing.Point(3, 130);
			this.grdXaPhuong.Name = "grdXaPhuong";
			this.grdXaPhuong.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdXaPhuong.SelectionMode = global::Janus.Windows.GridEX.SelectionMode.MultipleSelection;
			this.grdXaPhuong.Size = new global::System.Drawing.Size(322, 264);
			this.grdXaPhuong.TabIndex = 19;
			this.grdXaPhuong.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.grdXaPhuong.SelectionChanged += new global::System.EventHandler(this.grdXaPhuong_SelectionChanged);
			this.grdXaPhuong.DoubleClick += new global::System.EventHandler(this.grdXaPhuong_DoubleClick);
			this.grdXaPhuong.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.grdXaPhuong_KeyDown);
			this.txtMoTaXaPhuong.Location = new global::System.Drawing.Point(80, 78);
			this.txtMoTaXaPhuong.Name = "txtMoTaXaPhuong";
			this.txtMoTaXaPhuong.Size = new global::System.Drawing.Size(212, 21);
			this.txtMoTaXaPhuong.TabIndex = 18;
			this.txtMoTaXaPhuong.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.txtMoTaXaPhuong_KeyDown);
			this.txtTenXaPhuong.Location = new global::System.Drawing.Point(80, 54);
			this.txtTenXaPhuong.Name = "txtTenXaPhuong";
			this.txtTenXaPhuong.Size = new global::System.Drawing.Size(212, 21);
			this.txtTenXaPhuong.TabIndex = 17;
			this.txtTenXaPhuong.TextChanged += new global::System.EventHandler(this.txtTenXaPhuong_TextChanged);
			this.txtTenXaPhuong.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.txtTenXaPhuong_KeyDown);
			this.txtMaXaPhuong.Location = new global::System.Drawing.Point(80, 25);
			this.txtMaXaPhuong.Name = "txtMaXaPhuong";
			this.txtMaXaPhuong.Size = new global::System.Drawing.Size(212, 21);
			this.txtMaXaPhuong.TabIndex = 16;
			this.txtMaXaPhuong.TextChanged += new global::System.EventHandler(this.txtMaXaPhuong_TextChanged);
			this.txtMaXaPhuong.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.txtMaXaPhuong_KeyDown);
			this.label9.AutoSize = true;
			this.label9.Location = new global::System.Drawing.Point(21, 25);
			this.label9.Name = "label9";
			this.label9.Size = new global::System.Drawing.Size(44, 15);
			this.label9.TabIndex = 13;
			this.label9.Text = "Mã XP:";
			this.label7.AutoSize = true;
			this.label7.Location = new global::System.Drawing.Point(21, 85);
			this.label7.Name = "label7";
			this.label7.Size = new global::System.Drawing.Size(46, 15);
			this.label7.TabIndex = 15;
			this.label7.Text = "Viết tắt:";
			this.label8.AutoSize = true;
			this.label8.Location = new global::System.Drawing.Point(21, 58);
			this.label8.Name = "label8";
			this.label8.Size = new global::System.Drawing.Size(49, 15);
			this.label8.TabIndex = 14;
			this.label8.Text = "Tên XP:";
			this.grpTinhThanh.Controls.Add(this.lblMsgTP);
			this.grpTinhThanh.Controls.Add(this.grdTinhThanh);
			this.grpTinhThanh.Controls.Add(this.txtMoTaTinhThanh);
			this.grpTinhThanh.Controls.Add(this.txtTenTinhthanh);
			this.grpTinhThanh.Controls.Add(this.txtMaTinhThanh);
			this.grpTinhThanh.Controls.Add(this.label3);
			this.grpTinhThanh.Controls.Add(this.label2);
			this.grpTinhThanh.Controls.Add(this.label1);
			this.grpTinhThanh.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.grpTinhThanh.Location = new global::System.Drawing.Point(3, 8);
			this.grpTinhThanh.Name = "grpTinhThanh";
			this.grpTinhThanh.Size = new global::System.Drawing.Size(334, 397);
			this.grpTinhThanh.TabIndex = 3;
			this.grpTinhThanh.TabStop = false;
			this.grpTinhThanh.Text = "Thông tin Tỉnh/Thành Phố";
			this.lblMsgTP.AutoSize = true;
			this.lblMsgTP.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblMsgTP.ForeColor = global::System.Drawing.Color.Maroon;
			this.lblMsgTP.Location = new global::System.Drawing.Point(80, 107);
			this.lblMsgTP.Name = "lblMsgTP";
			this.lblMsgTP.Size = new global::System.Drawing.Size(65, 15);
			this.lblMsgTP.TabIndex = 7;
			this.lblMsgTP.Text = "Thêm mới";
			this.grdTinhThanh.AllowEdit = global::Janus.Windows.GridEX.InheritableBoolean.False;
			this.grdTinhThanh.AlternatingColors = true;
			gridEXLayout3.LayoutString = componentResourceManager.GetString("grdTinhThanh_DesignTimeLayout.LayoutString");
			this.grdTinhThanh.DesignTimeLayout = gridEXLayout3;
			this.grdTinhThanh.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.grdTinhThanh.DynamicFiltering = true;
			this.grdTinhThanh.EnterKeyBehavior = global::Janus.Windows.GridEX.EnterKeyBehavior.None;
			this.grdTinhThanh.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdTinhThanh.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(255, 255, 192);
			this.grdTinhThanh.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdTinhThanh.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grdTinhThanh.GroupByBoxVisible = false;
			this.grdTinhThanh.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdTinhThanh.Location = new global::System.Drawing.Point(3, 130);
			this.grdTinhThanh.Name = "grdTinhThanh";
			this.grdTinhThanh.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdTinhThanh.SelectionMode = global::Janus.Windows.GridEX.SelectionMode.MultipleSelection;
			this.grdTinhThanh.Size = new global::System.Drawing.Size(328, 264);
			this.grdTinhThanh.TabIndex = 0;
			this.grdTinhThanh.TabStop = false;
			this.grdTinhThanh.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdTinhThanh.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.grdTinhThanh.SelectionChanged += new global::System.EventHandler(this.grdTinhThanh_SelectionChanged);
			this.grdTinhThanh.DoubleClick += new global::System.EventHandler(this.grdTinhThanh_DoubleClick);
			this.grdTinhThanh.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.grdTinhThanh_KeyDown);
			this.grdTinhThanh.Leave += new global::System.EventHandler(this.grdTinhThanh_Leave);
			this.grdTinhThanh.MouseClick += new global::System.Windows.Forms.MouseEventHandler(this.grdTinhThanh_MouseClick);
			this.txtMoTaTinhThanh.Location = new global::System.Drawing.Point(78, 78);
			this.txtMoTaTinhThanh.Name = "txtMoTaTinhThanh";
			this.txtMoTaTinhThanh.Size = new global::System.Drawing.Size(212, 21);
			this.txtMoTaTinhThanh.TabIndex = 6;
			this.txtMoTaTinhThanh.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.txtMoTaTinhThanh_KeyDown);
			this.txtTenTinhthanh.Location = new global::System.Drawing.Point(78, 54);
			this.txtTenTinhthanh.Name = "txtTenTinhthanh";
			this.txtTenTinhthanh.Size = new global::System.Drawing.Size(212, 21);
			this.txtTenTinhthanh.TabIndex = 5;
			this.txtTenTinhthanh.TextChanged += new global::System.EventHandler(this.txtTenTinhthanh_TextChanged);
			this.txtTenTinhthanh.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.txtTenTinhthanh_KeyDown);
			this.txtMaTinhThanh.Location = new global::System.Drawing.Point(78, 29);
			this.txtMaTinhThanh.Name = "txtMaTinhThanh";
			this.txtMaTinhThanh.Size = new global::System.Drawing.Size(212, 21);
			this.txtMaTinhThanh.TabIndex = 4;
			this.txtMaTinhThanh.TextChanged += new global::System.EventHandler(this.txtMaTinhThanh_TextChanged);
			this.txtMaTinhThanh.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.txtMaTinhThanh_KeyDown);
			this.label3.AutoSize = true;
			this.label3.Location = new global::System.Drawing.Point(12, 85);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(46, 15);
			this.label3.TabIndex = 3;
			this.label3.Text = "Viết tắt:";
			this.label2.AutoSize = true;
			this.label2.Location = new global::System.Drawing.Point(12, 58);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(49, 15);
			this.label2.TabIndex = 2;
			this.label2.Text = "Tên TP:";
			this.label1.AutoSize = true;
			this.label1.Location = new global::System.Drawing.Point(12, 29);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(44, 15);
			this.label1.TabIndex = 1;
			this.label1.Text = "Mã TP:";
			this.toolTip1.IsBalloon = true;
			this.toolTip1.ToolTipTitle = "Trợ giúp:";
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(7f, 15f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(1008, 460);
			base.Controls.Add(this.uiGroupBox2);
			base.Controls.Add(this.uiGroupBox1);
			this.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			base.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_themmoi_diachinh_new";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Thêm mới địa chỉ bệnh nhân";
			base.Load += new global::System.EventHandler(this.frm_themmoi_diachinh_new_Load);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).EndInit();
			this.uiGroupBox2.ResumeLayout(false);
			this.grpQuanHuyen.ResumeLayout(false);
			this.grpQuanHuyen.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdQuanHuyen).EndInit();
			this.grpXaPhuong.ResumeLayout(false);
			this.grpXaPhuong.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdXaPhuong).EndInit();
			this.grpTinhThanh.ResumeLayout(false);
			this.grpTinhThanh.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdTinhThanh).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x04000F6F RID: 3951
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000F70 RID: 3952
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x04000F71 RID: 3953
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox2;

		// Token: 0x04000F72 RID: 3954
		private global::System.Windows.Forms.GroupBox grpQuanHuyen;

		// Token: 0x04000F73 RID: 3955
		private global::Janus.Windows.GridEX.EditControls.EditBox txtMoTaQuanHuyen;

		// Token: 0x04000F74 RID: 3956
		private global::Janus.Windows.GridEX.EditControls.EditBox txtTenQuanHuyen;

		// Token: 0x04000F75 RID: 3957
		private global::Janus.Windows.GridEX.EditControls.EditBox txtMaQuanHuyen;

		// Token: 0x04000F76 RID: 3958
		private global::System.Windows.Forms.Label label4;

		// Token: 0x04000F77 RID: 3959
		private global::System.Windows.Forms.Label label5;

		// Token: 0x04000F78 RID: 3960
		private global::System.Windows.Forms.Label label6;

		// Token: 0x04000F79 RID: 3961
		private global::System.Windows.Forms.GroupBox grpXaPhuong;

		// Token: 0x04000F7A RID: 3962
		private global::Janus.Windows.GridEX.EditControls.EditBox txtMoTaXaPhuong;

		// Token: 0x04000F7B RID: 3963
		private global::Janus.Windows.GridEX.EditControls.EditBox txtTenXaPhuong;

		// Token: 0x04000F7C RID: 3964
		private global::Janus.Windows.GridEX.EditControls.EditBox txtMaXaPhuong;

		// Token: 0x04000F7D RID: 3965
		private global::System.Windows.Forms.Label label9;

		// Token: 0x04000F7E RID: 3966
		private global::System.Windows.Forms.Label label7;

		// Token: 0x04000F7F RID: 3967
		private global::System.Windows.Forms.Label label8;

		// Token: 0x04000F80 RID: 3968
		private global::System.Windows.Forms.GroupBox grpTinhThanh;

		// Token: 0x04000F81 RID: 3969
		private global::Janus.Windows.GridEX.GridEX grdTinhThanh;

		// Token: 0x04000F82 RID: 3970
		private global::Janus.Windows.GridEX.EditControls.EditBox txtMoTaTinhThanh;

		// Token: 0x04000F83 RID: 3971
		private global::Janus.Windows.GridEX.EditControls.EditBox txtTenTinhthanh;

		// Token: 0x04000F84 RID: 3972
		private global::Janus.Windows.GridEX.EditControls.EditBox txtMaTinhThanh;

		// Token: 0x04000F85 RID: 3973
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04000F86 RID: 3974
		private global::System.Windows.Forms.Label label2;

		// Token: 0x04000F87 RID: 3975
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04000F88 RID: 3976
		private global::Janus.Windows.GridEX.GridEX grdQuanHuyen;

		// Token: 0x04000F89 RID: 3977
		private global::Janus.Windows.GridEX.GridEX grdXaPhuong;

		// Token: 0x04000F8A RID: 3978
		private global::System.Windows.Forms.Label lblMessge;

		// Token: 0x04000F8B RID: 3979
		private global::System.Windows.Forms.Label lblMsgQH;

		// Token: 0x04000F8C RID: 3980
		private global::System.Windows.Forms.Label lblMsgXP;

		// Token: 0x04000F8D RID: 3981
		private global::System.Windows.Forms.Label lblMsgTP;

		// Token: 0x04000F8E RID: 3982
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x04000F8F RID: 3983
		private global::System.Windows.Forms.ToolTip toolTip1;

		// Token: 0x04000F90 RID: 3984
		private global::Janus.Windows.EditControls.UIButton cmdClear;

		// Token: 0x04000F91 RID: 3985
		private global::Janus.Windows.EditControls.UIButton cmdSave;
	}
}
