using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Crownwood.Magic.Collections;
using Crownwood.Magic.Common;

namespace Crownwood.Magic.Controls
{
	// Token: 0x02000043 RID: 67
	[DefaultProperty("Profile")]
	[Designer(typeof(WizardControlDesigner))]
	[ToolboxBitmap(typeof(WizardControl))]
	public class WizardControl : UserControl
	{
		// Token: 0x1400001E RID: 30
		// (add) Token: 0x0600037F RID: 895 RVA: 0x000107D0 File Offset: 0x0000F7D0
		// (remove) Token: 0x06000380 RID: 896 RVA: 0x000107E9 File Offset: 0x0000F7E9
		public event WizardControl.WizardPageHandler WizardPageEnter;

		// Token: 0x1400001F RID: 31
		// (add) Token: 0x06000381 RID: 897 RVA: 0x00010802 File Offset: 0x0000F802
		// (remove) Token: 0x06000382 RID: 898 RVA: 0x0001081B File Offset: 0x0000F81B
		public event WizardControl.WizardPageHandler WizardPageLeave;

		// Token: 0x14000020 RID: 32
		// (add) Token: 0x06000383 RID: 899 RVA: 0x00010834 File Offset: 0x0000F834
		// (remove) Token: 0x06000384 RID: 900 RVA: 0x0001084D File Offset: 0x0000F84D
		public event EventHandler WizardCaptionTitleChanged;

		// Token: 0x14000021 RID: 33
		// (add) Token: 0x06000385 RID: 901 RVA: 0x00010866 File Offset: 0x0000F866
		// (remove) Token: 0x06000386 RID: 902 RVA: 0x0001087F File Offset: 0x0000F87F
		public event EventHandler SelectionChanged;

		// Token: 0x14000022 RID: 34
		// (add) Token: 0x06000387 RID: 903 RVA: 0x00010898 File Offset: 0x0000F898
		// (remove) Token: 0x06000388 RID: 904 RVA: 0x000108B1 File Offset: 0x0000F8B1
		public event EventHandler UpdateClick;

		// Token: 0x14000023 RID: 35
		// (add) Token: 0x06000389 RID: 905 RVA: 0x000108CA File Offset: 0x0000F8CA
		// (remove) Token: 0x0600038A RID: 906 RVA: 0x000108E3 File Offset: 0x0000F8E3
		public event EventHandler CancelClick;

		// Token: 0x14000024 RID: 36
		// (add) Token: 0x0600038B RID: 907 RVA: 0x000108FC File Offset: 0x0000F8FC
		// (remove) Token: 0x0600038C RID: 908 RVA: 0x00010915 File Offset: 0x0000F915
		public event EventHandler FinishClick;

		// Token: 0x14000025 RID: 37
		// (add) Token: 0x0600038D RID: 909 RVA: 0x0001092E File Offset: 0x0000F92E
		// (remove) Token: 0x0600038E RID: 910 RVA: 0x00010947 File Offset: 0x0000F947
		public event EventHandler CloseClick;

		// Token: 0x14000026 RID: 38
		// (add) Token: 0x0600038F RID: 911 RVA: 0x00010960 File Offset: 0x0000F960
		// (remove) Token: 0x06000390 RID: 912 RVA: 0x00010979 File Offset: 0x0000F979
		public event EventHandler HelpClick;

		// Token: 0x14000027 RID: 39
		// (add) Token: 0x06000391 RID: 913 RVA: 0x00010992 File Offset: 0x0000F992
		// (remove) Token: 0x06000392 RID: 914 RVA: 0x000109AB File Offset: 0x0000F9AB
		public event CancelEventHandler NextClick;

		// Token: 0x14000028 RID: 40
		// (add) Token: 0x06000393 RID: 915 RVA: 0x000109C4 File Offset: 0x0000F9C4
		// (remove) Token: 0x06000394 RID: 916 RVA: 0x000109DD File Offset: 0x0000F9DD
		public event CancelEventHandler BackClick;

		// Token: 0x06000396 RID: 918 RVA: 0x00010A14 File Offset: 0x0000FA14
		public WizardControl()
		{
			this.InitializeComponent();
			this._selectedPage = null;
			this._tabControl.SelectionChanged += this.OnTabSelectionChanged;
			this._wizardPages = new WizardPageCollection();
			this._wizardPages.Cleared += this.OnWizardCleared;
			this._wizardPages.Inserted += this.OnWizardInserted;
			this._wizardPages.Removed += this.OnWizardRemoved;
			this._panelTop.Resize += this.OnRepaintPanels;
			this._panelTop.Paint += this.OnPaintTopPanel;
			this._panelBottom.Resize += this.OnRepaintPanels;
			this._panelBottom.Paint += this.OnPaintBottomPanel;
			this._showUpdate = (this._enableUpdate = WizardControl.Status.Default);
			this._showCancel = (this._enableUpdate = WizardControl.Status.Default);
			this._showBack = (this._enableBack = WizardControl.Status.Default);
			this._showNext = (this._enableNext = WizardControl.Status.Default);
			this._showFinish = (this._enableFinish = WizardControl.Status.Default);
			this._showClose = (this._enableClose = WizardControl.Status.Default);
			this._showHelp = (this._enableHelp = WizardControl.Status.Default);
			this.ResetProfile();
			this.ResetTitle();
			this.ResetTitleFont();
			this.ResetTitleColor();
			this.ResetSubTitleFont();
			this.ResetSubTitleColor();
			this.ResetPicture();
			this.ResetAssignDefaultButton();
			this.UpdateControlButtons();
		}

		// Token: 0x06000397 RID: 919 RVA: 0x00010BAA File Offset: 0x0000FBAA
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000398 RID: 920 RVA: 0x00010BCC File Offset: 0x0000FBCC
		private void InitializeComponent()
		{
			this._tabControl = new TabControl();
			this._panelTop = new Panel();
			this._panelBottom = new Panel();
			this._buttonUpdate = new Button();
			this._buttonBack = new Button();
			this._buttonNext = new Button();
			this._buttonCancel = new Button();
			this._buttonFinish = new Button();
			this._buttonClose = new Button();
			this._buttonHelp = new Button();
			this._panelBottom.SuspendLayout();
			base.SuspendLayout();
			this._tabControl.Anchor = (AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
			this._tabControl.Appearance = TabControl.VisualAppearance.MultiDocument;
			this._tabControl.IDEPixelBorder = false;
			this._tabControl.Location = new Point(0, 80);
			this._tabControl.Multiline = true;
			this._tabControl.MultilineFullWidth = true;
			this._tabControl.Name = "_tabControl";
			this._tabControl.ShowArrows = false;
			this._tabControl.ShowClose = false;
			this._tabControl.Size = new Size(424, 264);
			this._tabControl.TabIndex = 0;
			this._panelTop.BackColor = SystemColors.Window;
			this._panelTop.Dock = DockStyle.Top;
			this._panelTop.Name = "_panelTop";
			this._panelTop.Size = new Size(424, 80);
			this._panelTop.TabIndex = 1;
			this._panelBottom.Controls.AddRange(new Control[]
			{
				this._buttonUpdate,
				this._buttonBack,
				this._buttonNext,
				this._buttonCancel,
				this._buttonFinish,
				this._buttonClose,
				this._buttonHelp
			});
			this._panelBottom.Dock = DockStyle.Bottom;
			this._panelBottom.Location = new Point(0, 344);
			this._panelBottom.Name = "_panelBottom";
			this._panelBottom.Size = new Size(424, 48);
			this._panelBottom.TabIndex = 2;
			this._buttonUpdate.Anchor = (AnchorStyles.Top | AnchorStyles.Right);
			this._buttonUpdate.FlatStyle = FlatStyle.System;
			this._buttonUpdate.Location = new Point(8, 14);
			this._buttonUpdate.Name = "_buttonUpdate";
			this._buttonUpdate.TabIndex = 4;
			this._buttonUpdate.Text = "Update";
			this._buttonUpdate.Click += this.OnButtonUpdate;
			this._buttonBack.Anchor = (AnchorStyles.Top | AnchorStyles.Right);
			this._buttonBack.FlatStyle = FlatStyle.System;
			this._buttonBack.Location = new Point(56, 14);
			this._buttonBack.Name = "_buttonBack";
			this._buttonBack.TabIndex = 3;
			this._buttonBack.Text = "< Back";
			this._buttonBack.Click += this.OnButtonBack;
			this._buttonNext.Anchor = (AnchorStyles.Top | AnchorStyles.Right);
			this._buttonNext.FlatStyle = FlatStyle.System;
			this._buttonNext.Location = new Point(120, 14);
			this._buttonNext.Name = "_buttonNext";
			this._buttonNext.TabIndex = 2;
			this._buttonNext.Text = "Next >";
			this._buttonNext.Click += this.OnButtonNext;
			this._buttonCancel.Anchor = (AnchorStyles.Top | AnchorStyles.Right);
			this._buttonCancel.FlatStyle = FlatStyle.System;
			this._buttonCancel.Location = new Point(184, 14);
			this._buttonCancel.Name = "_buttonCancel";
			this._buttonCancel.TabIndex = 1;
			this._buttonCancel.Text = "Cancel";
			this._buttonCancel.Click += this.OnButtonCancel;
			this._buttonFinish.Anchor = (AnchorStyles.Top | AnchorStyles.Right);
			this._buttonFinish.FlatStyle = FlatStyle.System;
			this._buttonFinish.Location = new Point(248, 14);
			this._buttonFinish.Name = "_buttonFinish";
			this._buttonFinish.TabIndex = 0;
			this._buttonFinish.Text = "Finish";
			this._buttonFinish.Click += this.OnButtonFinish;
			this._buttonClose.Anchor = (AnchorStyles.Top | AnchorStyles.Right);
			this._buttonClose.FlatStyle = FlatStyle.System;
			this._buttonClose.Location = new Point(304, 14);
			this._buttonClose.Name = "_buttonClose";
			this._buttonClose.TabIndex = 0;
			this._buttonClose.Text = "Close";
			this._buttonClose.Click += this.OnButtonClose;
			this._buttonHelp.Anchor = (AnchorStyles.Top | AnchorStyles.Right);
			this._buttonHelp.FlatStyle = FlatStyle.System;
			this._buttonHelp.Location = new Point(360, 14);
			this._buttonHelp.Name = "_buttonHelp";
			this._buttonHelp.TabIndex = 0;
			this._buttonHelp.Text = "Help";
			this._buttonHelp.Click += this.OnButtonHelp;
			base.Controls.AddRange(new Control[]
			{
				this._tabControl,
				this._panelTop,
				this._panelBottom
			});
			base.Name = "WizardControl";
			base.Size = new Size(424, 392);
			this._panelBottom.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x06000399 RID: 921 RVA: 0x00011170 File Offset: 0x00010170
		[Description("Access to underlying TabControl instance")]
		[Category("Wizard")]
		public TabControl TabControl
		{
			get
			{
				return this._tabControl;
			}
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x0600039A RID: 922 RVA: 0x00011188 File Offset: 0x00010188
		[Description("Access to underlying header panel")]
		[Category("Wizard")]
		public Panel HeaderPanel
		{
			get
			{
				return this._panelTop;
			}
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x0600039B RID: 923 RVA: 0x000111A0 File Offset: 0x000101A0
		[Description("Access to underlying trailer panel")]
		[Category("Wizard")]
		public Panel TrailerPanel
		{
			get
			{
				return this._panelBottom;
			}
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x0600039C RID: 924 RVA: 0x000111B8 File Offset: 0x000101B8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Category("Wizard")]
		[Description("Collection of wizard pages")]
		public WizardPageCollection WizardPages
		{
			get
			{
				return this._wizardPages;
			}
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x0600039D RID: 925 RVA: 0x000111D0 File Offset: 0x000101D0
		// (set) Token: 0x0600039E RID: 926 RVA: 0x000111E8 File Offset: 0x000101E8
		[Description("Determine default operation of buttons")]
		[DefaultValue(typeof(WizardControl.Profiles), "Configure")]
		[Category("Wizard")]
		public WizardControl.Profiles Profile
		{
			get
			{
				return this._profile;
			}
			set
			{
				if (this._profile != value)
				{
					this._profile = value;
					switch (this._profile)
					{
					case WizardControl.Profiles.Install:
					case WizardControl.Profiles.Configure:
						if (this._tabControl.SelectedIndex != -1)
						{
							WizardPage wizardPage = this._wizardPages[this._tabControl.SelectedIndex];
							if (wizardPage.FullPage)
							{
								this.EnterFullPage();
							}
							else if (this._profile != WizardControl.Profiles.Controller)
							{
								this.LeaveFullPage();
							}
						}
						else
						{
							this.LeaveFullPage();
						}
						this._tabControl.HideTabsMode = TabControl.HideTabsModes.HideAlways;
						break;
					case WizardControl.Profiles.Controller:
						this.EnterFullPage();
						this._tabControl.HideTabsMode = TabControl.HideTabsModes.ShowAlways;
						break;
					}
					this.UpdateControlButtons();
				}
			}
		}

		// Token: 0x0600039F RID: 927 RVA: 0x00011297 File Offset: 0x00010297
		public void ResetProfile()
		{
			this.Profile = WizardControl.Profiles.Configure;
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x060003A0 RID: 928 RVA: 0x000112A0 File Offset: 0x000102A0
		// (set) Token: 0x060003A1 RID: 929 RVA: 0x000112B7 File Offset: 0x000102B7
		[Category("Wizard")]
		[Description("Main title text")]
		public Image Picture
		{
			get
			{
				return this._picture;
			}
			set
			{
				this._picture = value;
				this._panelTop.Invalidate();
			}
		}

		// Token: 0x060003A2 RID: 930 RVA: 0x000112CC File Offset: 0x000102CC
		protected bool ShouldSerializePicture()
		{
			return !this._picture.Equals(WizardControl._standardPicture);
		}

		// Token: 0x060003A3 RID: 931 RVA: 0x000112F0 File Offset: 0x000102F0
		public void ResetPicture()
		{
			this.Picture = WizardControl._standardPicture;
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x060003A4 RID: 932 RVA: 0x00011300 File Offset: 0x00010300
		// (set) Token: 0x060003A5 RID: 933 RVA: 0x00011317 File Offset: 0x00010317
		[Category("Wizard")]
		[Localizable(true)]
		[Description("Main title text")]
		public string Title
		{
			get
			{
				return this._title;
			}
			set
			{
				this._title = value;
				this._panelTop.Invalidate();
			}
		}

		// Token: 0x060003A6 RID: 934 RVA: 0x0001132B File Offset: 0x0001032B
		public void ResetTitle()
		{
			this.Title = "Welcome to the Wizard Control";
		}

		// Token: 0x060003A7 RID: 935 RVA: 0x00011338 File Offset: 0x00010338
		protected bool ShouldSerializeTitle()
		{
			return !this._title.Equals("Welcome to the Wizard Control");
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x060003A8 RID: 936 RVA: 0x0001135C File Offset: 0x0001035C
		// (set) Token: 0x060003A9 RID: 937 RVA: 0x00011373 File Offset: 0x00010373
		[Category("Wizard")]
		[Description("Font for drawing main title text")]
		public Font TitleFont
		{
			get
			{
				return this._fontTitle;
			}
			set
			{
				this._fontTitle = value;
				this._panelTop.Invalidate();
			}
		}

		// Token: 0x060003AA RID: 938 RVA: 0x00011387 File Offset: 0x00010387
		public void ResetTitleFont()
		{
			this.TitleFont = new Font("Tahoma", 10f, FontStyle.Bold);
		}

		// Token: 0x060003AB RID: 939 RVA: 0x000113A0 File Offset: 0x000103A0
		protected bool ShouldSerializeTitleFont()
		{
			return !this._fontTitle.Equals(new Font("Tahoma", 10f, FontStyle.Bold));
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x060003AC RID: 940 RVA: 0x000113D0 File Offset: 0x000103D0
		// (set) Token: 0x060003AD RID: 941 RVA: 0x000113E7 File Offset: 0x000103E7
		[Description("Font for drawing main sub-title text")]
		[Category("Wizard")]
		public Font SubTitleFont
		{
			get
			{
				return this._fontSubTitle;
			}
			set
			{
				this._fontSubTitle = value;
				this._panelTop.Invalidate();
			}
		}

		// Token: 0x060003AE RID: 942 RVA: 0x000113FB File Offset: 0x000103FB
		public void ResetSubTitleFont()
		{
			this._fontSubTitle = new Font("Tahoma", 8f, FontStyle.Regular);
		}

		// Token: 0x060003AF RID: 943 RVA: 0x00011414 File Offset: 0x00010414
		protected bool ShouldSerializeSubTitleFont()
		{
			return !this._fontSubTitle.Equals(new Font("Tahoma", 8f, FontStyle.Regular));
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x060003B0 RID: 944 RVA: 0x00011444 File Offset: 0x00010444
		// (set) Token: 0x060003B1 RID: 945 RVA: 0x0001145B File Offset: 0x0001045B
		[Description("Color for drawing main title text")]
		[Category("Wizard")]
		public Color TitleColor
		{
			get
			{
				return this._colorTitle;
			}
			set
			{
				this._colorTitle = value;
				this._panelTop.Invalidate();
			}
		}

		// Token: 0x060003B2 RID: 946 RVA: 0x0001146F File Offset: 0x0001046F
		public void ResetTitleColor()
		{
			this.TitleColor = base.ForeColor;
		}

		// Token: 0x060003B3 RID: 947 RVA: 0x00011480 File Offset: 0x00010480
		protected bool ShouldSerializeTitleColor()
		{
			return !this._colorTitle.Equals(base.ForeColor);
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x060003B4 RID: 948 RVA: 0x000114AC File Offset: 0x000104AC
		// (set) Token: 0x060003B5 RID: 949 RVA: 0x000114C3 File Offset: 0x000104C3
		[Category("Wizard")]
		[DefaultValue(false)]
		[Description("Determine is a default button should be auto-assigned")]
		public bool AssignDefaultButton
		{
			get
			{
				return this._assignDefault;
			}
			set
			{
				if (this._assignDefault != value)
				{
					this._assignDefault = value;
					this.AutoAssignDefaultButton();
				}
			}
		}

		// Token: 0x060003B6 RID: 950 RVA: 0x000114DB File Offset: 0x000104DB
		public void ResetAssignDefaultButton()
		{
			this.AssignDefaultButton = false;
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x060003B7 RID: 951 RVA: 0x000114E4 File Offset: 0x000104E4
		// (set) Token: 0x060003B8 RID: 952 RVA: 0x000114FB File Offset: 0x000104FB
		[Description("Color for drawing main sub-title text")]
		[Category("Wizard")]
		public Color SubTitleColor
		{
			get
			{
				return this._colorSubTitle;
			}
			set
			{
				this._colorSubTitle = value;
				this._panelTop.Invalidate();
			}
		}

		// Token: 0x060003B9 RID: 953 RVA: 0x0001150F File Offset: 0x0001050F
		public void ResetSubTitleColor()
		{
			this.SubTitleColor = base.ForeColor;
		}

		// Token: 0x060003BA RID: 954 RVA: 0x00011520 File Offset: 0x00010520
		protected bool ShouldSerializeSubTitleColor()
		{
			return !this._colorSubTitle.Equals(base.ForeColor);
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x060003BB RID: 955 RVA: 0x0001154C File Offset: 0x0001054C
		[Browsable(false)]
		[Category("Control Buttons")]
		[Description("Modify default button properties")]
		public Button UpdateButton
		{
			get
			{
				return this._buttonUpdate;
			}
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x060003BC RID: 956 RVA: 0x00011564 File Offset: 0x00010564
		// (set) Token: 0x060003BD RID: 957 RVA: 0x0001157B File Offset: 0x0001057B
		[Category("Control Buttons")]
		[DefaultValue(typeof(WizardControl.Status), "Default")]
		[Description("Define visibility of Update button")]
		public WizardControl.Status ShowUpdateButton
		{
			get
			{
				return this._showUpdate;
			}
			set
			{
				if (this._showUpdate != value)
				{
					this._showUpdate = value;
					this.UpdateControlButtons();
				}
			}
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x060003BE RID: 958 RVA: 0x00011594 File Offset: 0x00010594
		// (set) Token: 0x060003BF RID: 959 RVA: 0x000115AB File Offset: 0x000105AB
		[DefaultValue(typeof(WizardControl.Status), "Default")]
		[Category("Control Buttons")]
		[Description("Define selectability of Update button")]
		public WizardControl.Status EnableUpdateButton
		{
			get
			{
				return this._enableUpdate;
			}
			set
			{
				if (this._enableUpdate != value)
				{
					this._enableUpdate = value;
					this.UpdateControlButtons();
				}
			}
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x060003C0 RID: 960 RVA: 0x000115C4 File Offset: 0x000105C4
		// (set) Token: 0x060003C1 RID: 961 RVA: 0x000115E0 File Offset: 0x000105E0
		[Description("Modify the text for the Update control button")]
		[DefaultValue("Update")]
		[Category("Control Buttons")]
		[Localizable(true)]
		public string ButtonUpdateText
		{
			get
			{
				return this._buttonUpdate.Text;
			}
			set
			{
				this._buttonUpdate.Text = value;
			}
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x060003C2 RID: 962 RVA: 0x000115F0 File Offset: 0x000105F0
		[Browsable(false)]
		[Category("Control Buttons")]
		[Description("Modify default button properties")]
		public Button CancelButton
		{
			get
			{
				return this._buttonCancel;
			}
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x060003C3 RID: 963 RVA: 0x00011608 File Offset: 0x00010608
		// (set) Token: 0x060003C4 RID: 964 RVA: 0x0001161F File Offset: 0x0001061F
		[Category("Control Buttons")]
		[DefaultValue(typeof(WizardControl.Status), "Default")]
		[Description("Define visibility of Cancel button")]
		public WizardControl.Status ShowCancelButton
		{
			get
			{
				return this._showCancel;
			}
			set
			{
				if (this._showCancel != value)
				{
					this._showCancel = value;
					this.UpdateControlButtons();
				}
			}
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x060003C5 RID: 965 RVA: 0x00011638 File Offset: 0x00010638
		// (set) Token: 0x060003C6 RID: 966 RVA: 0x0001164F File Offset: 0x0001064F
		[Category("Control Buttons")]
		[DefaultValue(typeof(WizardControl.Status), "Default")]
		[Description("Define selectability of Cancel button")]
		public WizardControl.Status EnableCancelButton
		{
			get
			{
				return this._enableCancel;
			}
			set
			{
				if (this._enableCancel != value)
				{
					this._enableCancel = value;
					this.UpdateControlButtons();
				}
			}
		}

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x060003C7 RID: 967 RVA: 0x00011668 File Offset: 0x00010668
		// (set) Token: 0x060003C8 RID: 968 RVA: 0x00011684 File Offset: 0x00010684
		[Localizable(true)]
		[Category("Control Buttons")]
		[Description("Modify the text for the Cancel control button")]
		[DefaultValue("Cancel")]
		public string ButtonCancelText
		{
			get
			{
				return this._buttonCancel.Text;
			}
			set
			{
				this._buttonCancel.Text = value;
			}
		}

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x060003C9 RID: 969 RVA: 0x00011694 File Offset: 0x00010694
		[Browsable(false)]
		[Category("Control Buttons")]
		[Description("Modify default button properties")]
		public Button BackButton
		{
			get
			{
				return this._buttonBack;
			}
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x060003CA RID: 970 RVA: 0x000116AC File Offset: 0x000106AC
		// (set) Token: 0x060003CB RID: 971 RVA: 0x000116C3 File Offset: 0x000106C3
		[Category("Control Buttons")]
		[Description("Define visibility of Back button")]
		[DefaultValue(typeof(WizardControl.Status), "Default")]
		public WizardControl.Status ShowBackButton
		{
			get
			{
				return this._showBack;
			}
			set
			{
				if (this._showBack != value)
				{
					this._showBack = value;
					this.UpdateControlButtons();
				}
			}
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x060003CC RID: 972 RVA: 0x000116DC File Offset: 0x000106DC
		// (set) Token: 0x060003CD RID: 973 RVA: 0x000116F3 File Offset: 0x000106F3
		[Category("Control Buttons")]
		[DefaultValue(typeof(WizardControl.Status), "Default")]
		[Description("Define selectability of Back button")]
		public WizardControl.Status EnableBackButton
		{
			get
			{
				return this._enableBack;
			}
			set
			{
				if (this._enableBack != value)
				{
					this._enableBack = value;
					this.UpdateControlButtons();
				}
			}
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x060003CE RID: 974 RVA: 0x0001170C File Offset: 0x0001070C
		// (set) Token: 0x060003CF RID: 975 RVA: 0x00011728 File Offset: 0x00010728
		[DefaultValue("< Back")]
		[Description("Modify the text for the Back control button")]
		[Category("Control Buttons")]
		[Localizable(true)]
		public string ButtonBackText
		{
			get
			{
				return this._buttonBack.Text;
			}
			set
			{
				this._buttonBack.Text = value;
			}
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x060003D0 RID: 976 RVA: 0x00011738 File Offset: 0x00010738
		[Browsable(false)]
		[Category("Control Buttons")]
		[Description("Modify default button properties")]
		public Button NextButton
		{
			get
			{
				return this._buttonNext;
			}
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x060003D1 RID: 977 RVA: 0x00011750 File Offset: 0x00010750
		// (set) Token: 0x060003D2 RID: 978 RVA: 0x00011767 File Offset: 0x00010767
		[Category("Control Buttons")]
		[DefaultValue(typeof(WizardControl.Status), "Default")]
		[Description("Define visibility of Next button")]
		public WizardControl.Status ShowNextButton
		{
			get
			{
				return this._showNext;
			}
			set
			{
				if (this._showNext != value)
				{
					this._showNext = value;
					this.UpdateControlButtons();
				}
			}
		}

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x060003D3 RID: 979 RVA: 0x00011780 File Offset: 0x00010780
		// (set) Token: 0x060003D4 RID: 980 RVA: 0x00011797 File Offset: 0x00010797
		[Description("Define selectability of Next button")]
		[DefaultValue(typeof(WizardControl.Status), "Default")]
		[Category("Control Buttons")]
		public WizardControl.Status EnableNextButton
		{
			get
			{
				return this._enableBack;
			}
			set
			{
				if (this._enableNext != value)
				{
					this._enableNext = value;
					this.UpdateControlButtons();
				}
			}
		}

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x060003D5 RID: 981 RVA: 0x000117B0 File Offset: 0x000107B0
		// (set) Token: 0x060003D6 RID: 982 RVA: 0x000117CC File Offset: 0x000107CC
		[Category("Control Buttons")]
		[Description("Modify the text for the Next control button")]
		[DefaultValue("Next >")]
		[Localizable(true)]
		public string ButtonNextText
		{
			get
			{
				return this._buttonNext.Text;
			}
			set
			{
				this._buttonNext.Text = value;
			}
		}

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x060003D7 RID: 983 RVA: 0x000117DC File Offset: 0x000107DC
		[Description("Modify default button properties")]
		[Category("Control Buttons")]
		[Browsable(false)]
		public Button FinishButton
		{
			get
			{
				return this._buttonFinish;
			}
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x060003D8 RID: 984 RVA: 0x000117F4 File Offset: 0x000107F4
		// (set) Token: 0x060003D9 RID: 985 RVA: 0x0001180B File Offset: 0x0001080B
		[Description("Define visibility of Finish button")]
		[DefaultValue(typeof(WizardControl.Status), "Default")]
		[Category("Control Buttons")]
		public WizardControl.Status ShowFinishButton
		{
			get
			{
				return this._showFinish;
			}
			set
			{
				if (this._showFinish != value)
				{
					this._showFinish = value;
					this.UpdateControlButtons();
				}
			}
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x060003DA RID: 986 RVA: 0x00011824 File Offset: 0x00010824
		// (set) Token: 0x060003DB RID: 987 RVA: 0x0001183B File Offset: 0x0001083B
		[Category("Control Buttons")]
		[Description("Define selectability of Finish button")]
		[DefaultValue(typeof(WizardControl.Status), "Default")]
		public WizardControl.Status EnableFinishButton
		{
			get
			{
				return this._enableFinish;
			}
			set
			{
				if (this._enableFinish != value)
				{
					this._enableFinish = value;
					this.UpdateControlButtons();
				}
			}
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x060003DC RID: 988 RVA: 0x00011854 File Offset: 0x00010854
		// (set) Token: 0x060003DD RID: 989 RVA: 0x00011870 File Offset: 0x00010870
		[Localizable(true)]
		[Description("Modify the text for the Finish control button")]
		[DefaultValue("Finish")]
		[Category("Control Buttons")]
		public string ButtonFinishText
		{
			get
			{
				return this._buttonFinish.Text;
			}
			set
			{
				this._buttonFinish.Text = value;
			}
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x060003DE RID: 990 RVA: 0x00011880 File Offset: 0x00010880
		[Browsable(false)]
		[Description("Modify default button properties")]
		[Category("Control Buttons")]
		public Button CloseButton
		{
			get
			{
				return this._buttonClose;
			}
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x060003DF RID: 991 RVA: 0x00011898 File Offset: 0x00010898
		// (set) Token: 0x060003E0 RID: 992 RVA: 0x000118AF File Offset: 0x000108AF
		[DefaultValue(typeof(WizardControl.Status), "Default")]
		[Description("Define visibility of Close button")]
		[Category("Control Buttons")]
		public WizardControl.Status ShowCloseButton
		{
			get
			{
				return this._showClose;
			}
			set
			{
				if (this._showClose != value)
				{
					this._showClose = value;
					this.UpdateControlButtons();
				}
			}
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x060003E1 RID: 993 RVA: 0x000118C8 File Offset: 0x000108C8
		// (set) Token: 0x060003E2 RID: 994 RVA: 0x000118DF File Offset: 0x000108DF
		[Description("Define selectability of Close button")]
		[DefaultValue(typeof(WizardControl.Status), "Default")]
		[Category("Control Buttons")]
		public WizardControl.Status EnableCloseButton
		{
			get
			{
				return this._enableClose;
			}
			set
			{
				if (this._enableClose != value)
				{
					this._enableClose = value;
					this.UpdateControlButtons();
				}
			}
		}

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x060003E3 RID: 995 RVA: 0x000118F8 File Offset: 0x000108F8
		// (set) Token: 0x060003E4 RID: 996 RVA: 0x00011914 File Offset: 0x00010914
		[Localizable(true)]
		[Category("Control Buttons")]
		[Description("Modify the text for the Close control button")]
		[DefaultValue("Close")]
		public string ButtonCloseText
		{
			get
			{
				return this._buttonClose.Text;
			}
			set
			{
				this._buttonClose.Text = value;
			}
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x060003E5 RID: 997 RVA: 0x00011924 File Offset: 0x00010924
		[Description("Modify default button properties")]
		[Browsable(false)]
		[Category("Control Buttons")]
		public Button HelpButton
		{
			get
			{
				return this._buttonHelp;
			}
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x060003E6 RID: 998 RVA: 0x0001193C File Offset: 0x0001093C
		// (set) Token: 0x060003E7 RID: 999 RVA: 0x00011953 File Offset: 0x00010953
		[Category("Control Buttons")]
		[Description("Define visibility of Help button")]
		[DefaultValue(typeof(WizardControl.Status), "Default")]
		public WizardControl.Status ShowHelpButton
		{
			get
			{
				return this._showHelp;
			}
			set
			{
				if (this._showHelp != value)
				{
					this._showHelp = value;
					this.UpdateControlButtons();
				}
			}
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x060003E8 RID: 1000 RVA: 0x0001196C File Offset: 0x0001096C
		// (set) Token: 0x060003E9 RID: 1001 RVA: 0x00011983 File Offset: 0x00010983
		[Category("Control Buttons")]
		[Description("Define selectability of Help button")]
		[DefaultValue(typeof(WizardControl.Status), "Default")]
		public WizardControl.Status EnableHelpButton
		{
			get
			{
				return this._enableHelp;
			}
			set
			{
				if (this._enableHelp != value)
				{
					this._enableHelp = value;
					this.UpdateControlButtons();
				}
			}
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x060003EA RID: 1002 RVA: 0x0001199C File Offset: 0x0001099C
		// (set) Token: 0x060003EB RID: 1003 RVA: 0x000119B8 File Offset: 0x000109B8
		[Localizable(true)]
		[Description("Modify the text for the Help control button")]
		[Category("Control Buttons")]
		[DefaultValue("Help")]
		public string ButtonHelpText
		{
			get
			{
				return this._buttonHelp.Text;
			}
			set
			{
				this._buttonHelp.Text = value;
			}
		}

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x060003EC RID: 1004 RVA: 0x000119C8 File Offset: 0x000109C8
		// (set) Token: 0x060003ED RID: 1005 RVA: 0x000119E4 File Offset: 0x000109E4
		[Description("Index of currently selected WizardPage")]
		[Category("Wizard")]
		public int SelectedIndex
		{
			get
			{
				return this._tabControl.SelectedIndex;
			}
			set
			{
				this._tabControl.SelectedIndex = value;
			}
		}

		// Token: 0x060003EE RID: 1006 RVA: 0x000119F2 File Offset: 0x000109F2
		public virtual void OnWizardPageEnter(WizardPage wp)
		{
			if (this.WizardPageEnter != null)
			{
				this.WizardPageEnter(wp, this);
			}
		}

		// Token: 0x060003EF RID: 1007 RVA: 0x00011A09 File Offset: 0x00010A09
		public virtual void OnWizardPageLeave(WizardPage wp)
		{
			if (this.WizardPageLeave != null)
			{
				this.WizardPageLeave(wp, this);
			}
		}

		// Token: 0x060003F0 RID: 1008 RVA: 0x00011A20 File Offset: 0x00010A20
		public virtual void OnSelectionChanged(EventArgs e)
		{
			if (this.SelectionChanged != null)
			{
				this.SelectionChanged(this, e);
			}
		}

		// Token: 0x060003F1 RID: 1009 RVA: 0x00011A37 File Offset: 0x00010A37
		public virtual void OnCloseClick(EventArgs e)
		{
			if (this.CloseClick != null)
			{
				this.CloseClick(this, e);
			}
		}

		// Token: 0x060003F2 RID: 1010 RVA: 0x00011A4E File Offset: 0x00010A4E
		public virtual void OnFinishClick(EventArgs e)
		{
			if (this.FinishClick != null)
			{
				this.FinishClick(this, e);
			}
		}

		// Token: 0x060003F3 RID: 1011 RVA: 0x00011A65 File Offset: 0x00010A65
		public virtual void OnNextClick(CancelEventArgs e)
		{
			if (this.NextClick != null)
			{
				this.NextClick(this, e);
			}
		}

		// Token: 0x060003F4 RID: 1012 RVA: 0x00011A7C File Offset: 0x00010A7C
		public virtual void OnBackClick(CancelEventArgs e)
		{
			if (this.BackClick != null)
			{
				this.BackClick(this, e);
			}
		}

		// Token: 0x060003F5 RID: 1013 RVA: 0x00011A93 File Offset: 0x00010A93
		public virtual void OnCancelClick(EventArgs e)
		{
			if (this.CancelClick != null)
			{
				this.CancelClick(this, e);
			}
		}

		// Token: 0x060003F6 RID: 1014 RVA: 0x00011AAA File Offset: 0x00010AAA
		public virtual void OnUpdateClick(EventArgs e)
		{
			if (this.UpdateClick != null)
			{
				this.UpdateClick(this, e);
			}
		}

		// Token: 0x060003F7 RID: 1015 RVA: 0x00011AC1 File Offset: 0x00010AC1
		public virtual void OnHelpClick(EventArgs e)
		{
			if (this.HelpClick != null)
			{
				this.HelpClick(this, e);
			}
		}

		// Token: 0x060003F8 RID: 1016 RVA: 0x00011AD8 File Offset: 0x00010AD8
		protected void UpdateControlButtons()
		{
			int num = base.Width - 10 - this._buttonFinish.Width;
			bool flag = this.ShouldShowHelp();
			bool flag2 = this.ShouldShowClose();
			bool flag3 = this.ShouldShowFinish();
			bool flag4 = this.ShouldShowNext();
			bool flag5 = this.ShouldShowBack();
			bool flag6 = this.ShouldShowCancel();
			bool flag7 = this.ShouldShowUpdate();
			if (flag)
			{
				this._buttonHelp.Left = num;
				num -= this._buttonHelp.Width + 10;
				this._buttonHelp.Enabled = this.ShouldEnableHelp();
				this._buttonHelp.Show();
			}
			else
			{
				this._buttonHelp.Hide();
			}
			if (flag2)
			{
				this._buttonClose.Left = num;
				num -= this._buttonClose.Width + 10;
				this._buttonClose.Enabled = this.ShouldEnableClose();
				this._buttonClose.Show();
			}
			else
			{
				this._buttonClose.Hide();
			}
			if (flag3)
			{
				this._buttonFinish.Left = num;
				num -= this._buttonFinish.Width + 10;
				this._buttonFinish.Enabled = this.ShouldEnableFinish();
				this._buttonFinish.Show();
			}
			else
			{
				this._buttonFinish.Hide();
			}
			if (flag4)
			{
				this._buttonNext.Left = num;
				num -= this._buttonNext.Width + 10;
				this._buttonNext.Enabled = this.ShouldEnableNext();
				this._buttonNext.Show();
			}
			else
			{
				this._buttonNext.Hide();
			}
			if (flag5)
			{
				this._buttonBack.Left = num;
				num -= this._buttonBack.Width + 10;
				this._buttonBack.Enabled = this.ShouldEnableBack();
				this._buttonBack.Show();
			}
			else
			{
				this._buttonBack.Hide();
			}
			if (flag6)
			{
				this._buttonCancel.Left = num;
				num -= this._buttonCancel.Width + 10;
				this._buttonCancel.Enabled = this.ShouldEnableCancel();
				this._buttonCancel.Show();
			}
			else
			{
				this._buttonCancel.Hide();
			}
			if (flag7)
			{
				this._buttonUpdate.Left = num;
				num -= this._buttonUpdate.Width + 10;
				this._buttonUpdate.Enabled = this.ShouldEnableUpdate();
				this._buttonUpdate.Show();
			}
			else
			{
				this._buttonUpdate.Hide();
			}
			this.AutoAssignDefaultButton();
		}

		// Token: 0x060003F9 RID: 1017 RVA: 0x00011D3C File Offset: 0x00010D3C
		protected void AutoAssignDefaultButton()
		{
			Form form = base.FindForm();
			if (form != null)
			{
				if (this._assignDefault && this._tabControl.SelectedIndex >= 0)
				{
					switch (this._profile)
					{
					case WizardControl.Profiles.Install:
						if (this._tabControl.SelectedIndex == this._tabControl.TabPages.Count - 1)
						{
							form.AcceptButton = this._buttonClose;
						}
						else if (this._tabControl.SelectedIndex == this._tabControl.TabPages.Count - 2)
						{
							form.AcceptButton = this._buttonCancel;
						}
						else
						{
							form.AcceptButton = this._buttonNext;
						}
						break;
					case WizardControl.Profiles.Configure:
						if (this._tabControl.SelectedIndex == this._tabControl.TabPages.Count - 1)
						{
							form.AcceptButton = this._buttonFinish;
						}
						else
						{
							form.AcceptButton = this._buttonNext;
						}
						break;
					case WizardControl.Profiles.Controller:
						form.AcceptButton = this._buttonUpdate;
						break;
					}
				}
				else
				{
					form.AcceptButton = null;
				}
			}
		}

		// Token: 0x060003FA RID: 1018 RVA: 0x00011E4C File Offset: 0x00010E4C
		protected bool ShouldShowClose()
		{
			bool result = false;
			switch (this._showClose)
			{
			case WizardControl.Status.Default:
				switch (this._profile)
				{
				case WizardControl.Profiles.Install:
					if (this._tabControl.SelectedIndex != -1 && this._tabControl.SelectedIndex == this._tabControl.TabPages.Count - 1)
					{
						result = true;
					}
					break;
				}
				break;
			case WizardControl.Status.Yes:
				result = true;
				break;
			}
			return result;
		}

		// Token: 0x060003FB RID: 1019 RVA: 0x00011ED4 File Offset: 0x00010ED4
		protected bool ShouldEnableClose()
		{
			bool result = false;
			switch (this._enableClose)
			{
			case WizardControl.Status.Default:
				result = true;
				break;
			case WizardControl.Status.Yes:
				result = true;
				break;
			}
			return result;
		}

		// Token: 0x060003FC RID: 1020 RVA: 0x00011F10 File Offset: 0x00010F10
		protected bool ShouldShowFinish()
		{
			bool result = false;
			switch (this._showFinish)
			{
			case WizardControl.Status.Default:
				switch (this._profile)
				{
				case WizardControl.Profiles.Configure:
					result = true;
					break;
				}
				break;
			case WizardControl.Status.Yes:
				result = true;
				break;
			}
			return result;
		}

		// Token: 0x060003FD RID: 1021 RVA: 0x00011F6C File Offset: 0x00010F6C
		protected bool ShouldEnableFinish()
		{
			bool result = false;
			switch (this._enableFinish)
			{
			case WizardControl.Status.Default:
				result = true;
				break;
			case WizardControl.Status.Yes:
				result = true;
				break;
			}
			return result;
		}

		// Token: 0x060003FE RID: 1022 RVA: 0x00011FA8 File Offset: 0x00010FA8
		protected bool ShouldShowNext()
		{
			bool result = false;
			switch (this._showNext)
			{
			case WizardControl.Status.Default:
				switch (this._profile)
				{
				case WizardControl.Profiles.Install:
					if (this._tabControl.SelectedIndex != -1 && this._tabControl.SelectedIndex < this._tabControl.TabPages.Count - 2)
					{
						result = true;
					}
					break;
				case WizardControl.Profiles.Configure:
					result = true;
					break;
				}
				break;
			case WizardControl.Status.Yes:
				result = true;
				break;
			}
			return result;
		}

		// Token: 0x060003FF RID: 1023 RVA: 0x00012034 File Offset: 0x00011034
		protected bool ShouldEnableNext()
		{
			bool result = false;
			switch (this._enableNext)
			{
			case WizardControl.Status.Default:
				switch (this._profile)
				{
				case WizardControl.Profiles.Install:
					if (this._tabControl.SelectedIndex != -1 && this._tabControl.SelectedIndex < this._tabControl.TabPages.Count - 2)
					{
						result = true;
					}
					break;
				case WizardControl.Profiles.Configure:
				case WizardControl.Profiles.Controller:
					if (this._tabControl.SelectedIndex != -1 && this._tabControl.SelectedIndex < this._tabControl.TabPages.Count - 1)
					{
						result = true;
					}
					break;
				}
				break;
			case WizardControl.Status.Yes:
				result = true;
				break;
			}
			return result;
		}

		// Token: 0x06000400 RID: 1024 RVA: 0x000120F0 File Offset: 0x000110F0
		protected bool ShouldShowBack()
		{
			bool result = false;
			switch (this._showBack)
			{
			case WizardControl.Status.Default:
				switch (this._profile)
				{
				case WizardControl.Profiles.Install:
					if (this._tabControl.SelectedIndex > 0 && this._tabControl.SelectedIndex < this._tabControl.TabPages.Count - 2)
					{
						result = true;
					}
					break;
				case WizardControl.Profiles.Configure:
					result = true;
					break;
				}
				break;
			case WizardControl.Status.Yes:
				result = true;
				break;
			}
			return result;
		}

		// Token: 0x06000401 RID: 1025 RVA: 0x0001217C File Offset: 0x0001117C
		protected bool ShouldEnableBack()
		{
			bool result = false;
			switch (this._enableBack)
			{
			case WizardControl.Status.Default:
				if (this._tabControl.SelectedIndex > 0)
				{
					result = true;
				}
				break;
			case WizardControl.Status.Yes:
				result = true;
				break;
			}
			return result;
		}

		// Token: 0x06000402 RID: 1026 RVA: 0x000121C4 File Offset: 0x000111C4
		protected bool ShouldShowCancel()
		{
			bool result = false;
			switch (this._showCancel)
			{
			case WizardControl.Status.Default:
				switch (this._profile)
				{
				case WizardControl.Profiles.Install:
					if (this._tabControl.SelectedIndex != -1 && this._tabControl.SelectedIndex < this._tabControl.TabPages.Count - 1)
					{
						result = true;
					}
					break;
				case WizardControl.Profiles.Configure:
					result = true;
					break;
				case WizardControl.Profiles.Controller:
					result = true;
					break;
				}
				break;
			case WizardControl.Status.Yes:
				result = true;
				break;
			}
			return result;
		}

		// Token: 0x06000403 RID: 1027 RVA: 0x00012250 File Offset: 0x00011250
		protected bool ShouldEnableCancel()
		{
			bool result = false;
			switch (this._enableCancel)
			{
			case WizardControl.Status.Default:
				result = true;
				break;
			case WizardControl.Status.Yes:
				result = true;
				break;
			}
			return result;
		}

		// Token: 0x06000404 RID: 1028 RVA: 0x0001228C File Offset: 0x0001128C
		protected bool ShouldShowUpdate()
		{
			bool result = false;
			switch (this._showUpdate)
			{
			case WizardControl.Status.Default:
				switch (this._profile)
				{
				case WizardControl.Profiles.Controller:
					result = true;
					break;
				}
				break;
			case WizardControl.Status.Yes:
				result = true;
				break;
			}
			return result;
		}

		// Token: 0x06000405 RID: 1029 RVA: 0x000122E8 File Offset: 0x000112E8
		protected bool ShouldEnableUpdate()
		{
			bool result = false;
			switch (this._enableUpdate)
			{
			case WizardControl.Status.Default:
				result = true;
				break;
			case WizardControl.Status.Yes:
				result = true;
				break;
			}
			return result;
		}

		// Token: 0x06000406 RID: 1030 RVA: 0x00012324 File Offset: 0x00011324
		protected bool ShouldEnableHelp()
		{
			bool result = false;
			switch (this._enableCancel)
			{
			case WizardControl.Status.Default:
				result = true;
				break;
			case WizardControl.Status.Yes:
				result = true;
				break;
			}
			return result;
		}

		// Token: 0x06000407 RID: 1031 RVA: 0x00012360 File Offset: 0x00011360
		protected bool ShouldShowHelp()
		{
			bool result = false;
			switch (this._showUpdate)
			{
			case WizardControl.Status.Yes:
				result = true;
				break;
			}
			return result;
		}

		// Token: 0x06000408 RID: 1032 RVA: 0x00012398 File Offset: 0x00011398
		protected void LeaveFullPage()
		{
			this._panelTop.Show();
			this._tabControl.Top = this._panelTop.Height;
			this._tabControl.Height = this._panelBottom.Top - this._panelTop.Height - 1;
		}

		// Token: 0x06000409 RID: 1033 RVA: 0x000123EA File Offset: 0x000113EA
		protected void EnterFullPage()
		{
			this._panelTop.Hide();
			this._tabControl.Top = 0;
			this._tabControl.Height = this._panelBottom.Top - 1;
		}

		// Token: 0x0600040A RID: 1034 RVA: 0x0001241C File Offset: 0x0001141C
		protected void OnTabSelectionChanged(object sender, EventArgs e)
		{
			this.UpdateControlButtons();
			if (this._tabControl.SelectedIndex != -1)
			{
				WizardPage wizardPage = this._wizardPages[this._tabControl.SelectedIndex];
				if (wizardPage.FullPage)
				{
					this.EnterFullPage();
				}
				else if (this._profile != WizardControl.Profiles.Controller)
				{
					this.LeaveFullPage();
				}
			}
			else if (this._profile != WizardControl.Profiles.Controller)
			{
				this.LeaveFullPage();
			}
			this._panelTop.Invalidate();
			this.OnSelectionChanged(EventArgs.Empty);
			if (this._selectedPage != null)
			{
				this.OnWizardPageLeave(this._selectedPage);
				this._selectedPage = null;
			}
			if (this._tabControl.SelectedIndex != -1)
			{
				this._selectedPage = this._wizardPages[this._tabControl.SelectedIndex];
			}
			if (this._selectedPage != null)
			{
				this.OnWizardPageEnter(this._selectedPage);
			}
		}

		// Token: 0x0600040B RID: 1035 RVA: 0x000124F3 File Offset: 0x000114F3
		protected void OnButtonHelp(object sender, EventArgs e)
		{
			this.OnHelpClick(EventArgs.Empty);
		}

		// Token: 0x0600040C RID: 1036 RVA: 0x00012500 File Offset: 0x00011500
		protected void OnButtonClose(object sender, EventArgs e)
		{
			this.OnCloseClick(EventArgs.Empty);
		}

		// Token: 0x0600040D RID: 1037 RVA: 0x0001250D File Offset: 0x0001150D
		protected void OnButtonFinish(object sender, EventArgs e)
		{
			this.OnFinishClick(EventArgs.Empty);
		}

		// Token: 0x0600040E RID: 1038 RVA: 0x0001251C File Offset: 0x0001151C
		protected void OnButtonNext(object sender, EventArgs e)
		{
			CancelEventArgs cancelEventArgs = new CancelEventArgs(false);
			this.OnNextClick(cancelEventArgs);
			if (!cancelEventArgs.Cancel && this._tabControl.SelectedIndex < this._tabControl.TabPages.Count - 1)
			{
				this._tabControl.SelectedIndex++;
			}
		}

		// Token: 0x0600040F RID: 1039 RVA: 0x00012574 File Offset: 0x00011574
		protected void OnButtonBack(object sender, EventArgs e)
		{
			CancelEventArgs cancelEventArgs = new CancelEventArgs(false);
			this.OnBackClick(cancelEventArgs);
			if (!cancelEventArgs.Cancel && this._tabControl.SelectedIndex > 0)
			{
				this._tabControl.SelectedIndex--;
			}
		}

		// Token: 0x06000410 RID: 1040 RVA: 0x000125B8 File Offset: 0x000115B8
		protected void OnButtonCancel(object sender, EventArgs e)
		{
			this.OnCancelClick(EventArgs.Empty);
		}

		// Token: 0x06000411 RID: 1041 RVA: 0x000125C5 File Offset: 0x000115C5
		protected void OnButtonUpdate(object sender, EventArgs e)
		{
			this.OnUpdateClick(EventArgs.Empty);
		}

		// Token: 0x06000412 RID: 1042 RVA: 0x000125D4 File Offset: 0x000115D4
		protected void OnWizardCleared()
		{
			foreach (object obj in this._tabControl.TabPages)
			{
				WizardPage wizardPage = (WizardPage)obj;
				wizardPage.FullPageChanged -= this.OnWizardFullPageChanged;
				wizardPage.SubTitleChanged -= this.OnWizardSubTitleChanged;
				wizardPage.CaptionTitleChanged -= this.OnWizardCaptionTitleChanged;
			}
			this._tabControl.TabPages.Clear();
			this.UpdateControlButtons();
		}

		// Token: 0x06000413 RID: 1043 RVA: 0x00012684 File Offset: 0x00011684
		protected void OnWizardInserted(int index, object value)
		{
			WizardPage wizardPage = value as WizardPage;
			wizardPage.FullPageChanged += this.OnWizardFullPageChanged;
			wizardPage.SubTitleChanged += this.OnWizardSubTitleChanged;
			wizardPage.CaptionTitleChanged += this.OnWizardCaptionTitleChanged;
			this._tabControl.TabPages.Insert(index, wizardPage);
			this.UpdateControlButtons();
		}

		// Token: 0x06000414 RID: 1044 RVA: 0x000126E8 File Offset: 0x000116E8
		protected void OnWizardRemoved(int index, object value)
		{
			WizardPage wizardPage = this._tabControl.TabPages[index] as WizardPage;
			wizardPage.FullPageChanged -= this.OnWizardFullPageChanged;
			wizardPage.SubTitleChanged -= this.OnWizardSubTitleChanged;
			wizardPage.CaptionTitleChanged -= this.OnWizardCaptionTitleChanged;
			this._tabControl.TabPages.RemoveAt(index);
			this.UpdateControlButtons();
		}

		// Token: 0x06000415 RID: 1045 RVA: 0x0001275C File Offset: 0x0001175C
		protected void OnWizardFullPageChanged(object sender, EventArgs e)
		{
			WizardPage wizardPage = sender as WizardPage;
			if (this._tabControl.SelectedIndex == this._wizardPages.IndexOf(wizardPage))
			{
				if (wizardPage.FullPage)
				{
					this.EnterFullPage();
				}
				else if (this._profile != WizardControl.Profiles.Controller)
				{
					this.LeaveFullPage();
				}
			}
		}

		// Token: 0x06000416 RID: 1046 RVA: 0x000127A8 File Offset: 0x000117A8
		protected void OnWizardSubTitleChanged(object sender, EventArgs e)
		{
			WizardPage value = sender as WizardPage;
			if (this._tabControl.SelectedIndex == this._wizardPages.IndexOf(value))
			{
				this._panelTop.Invalidate();
			}
		}

		// Token: 0x06000417 RID: 1047 RVA: 0x000127E0 File Offset: 0x000117E0
		protected void OnWizardCaptionTitleChanged(object sender, EventArgs e)
		{
			if (this.WizardCaptionTitleChanged != null)
			{
				this.WizardCaptionTitleChanged(this, e);
			}
		}

		// Token: 0x06000418 RID: 1048 RVA: 0x000127F7 File Offset: 0x000117F7
		protected override void OnResize(EventArgs e)
		{
			base.PerformLayout();
		}

		// Token: 0x06000419 RID: 1049 RVA: 0x000127FF File Offset: 0x000117FF
		protected void OnRepaintPanels(object sender, EventArgs e)
		{
			this._panelTop.Invalidate();
			this._panelBottom.Invalidate();
		}

		// Token: 0x0600041A RID: 1050 RVA: 0x00012818 File Offset: 0x00011818
		protected void OnPaintTopPanel(object sender, PaintEventArgs pe)
		{
			int num = this._panelTop.Width;
			if (this._picture != null)
			{
				int num2 = (this._panelTop.Height - this._picture.Height) / 2;
				pe.Graphics.DrawImage(this._picture, this._panelTop.Width - this._picture.Width - num2, num2, this._picture.Width, this._picture.Height);
				num -= this._picture.Width + num2 + 10;
			}
			RectangleF layoutRectangle = new Rectangle(10, 10, num - 10, this._fontTitle.Height);
			StringFormat stringFormat = new StringFormat();
			stringFormat.Alignment = StringAlignment.Near;
			stringFormat.LineAlignment = StringAlignment.Center;
			stringFormat.Trimming = StringTrimming.EllipsisCharacter;
			stringFormat.FormatFlags = (StringFormatFlags.NoWrap | StringFormatFlags.NoClip);
			using (SolidBrush solidBrush = new SolidBrush(this._colorTitle))
			{
				pe.Graphics.DrawString(this._title, this._fontTitle, solidBrush, layoutRectangle, stringFormat);
			}
			if (this._tabControl.SelectedIndex != -1)
			{
				layoutRectangle.Y = layoutRectangle.Bottom + 5f;
				layoutRectangle.X += 10f;
				layoutRectangle.Width -= 10f;
				layoutRectangle.Height = (float)this._panelTop.Height - layoutRectangle.Y - 5f;
				stringFormat.LineAlignment = StringAlignment.Near;
				stringFormat.FormatFlags = StringFormatFlags.NoClip;
				WizardPage wizardPage = this._tabControl.TabPages[this._tabControl.SelectedIndex] as WizardPage;
				using (SolidBrush solidBrush2 = new SolidBrush(this._colorSubTitle))
				{
					pe.Graphics.DrawString(wizardPage.SubTitle, this._fontSubTitle, solidBrush2, layoutRectangle, stringFormat);
				}
			}
			using (Pen pen = new Pen(this._panelTop.BackColor))
			{
				using (Pen pen2 = new Pen(ControlPaint.Light(ControlPaint.Dark(this.BackColor))))
				{
					pe.Graphics.DrawLine(pen2, 0, this._panelTop.Height - 2, this._panelTop.Width, this._panelTop.Height - 2);
					pe.Graphics.DrawLine(pen, 0, this._panelTop.Height - 1, this._panelTop.Width, this._panelTop.Height - 1);
				}
			}
		}

		// Token: 0x0600041B RID: 1051 RVA: 0x00012B08 File Offset: 0x00011B08
		protected void OnPaintBottomPanel(object sender, PaintEventArgs pe)
		{
			using (Pen pen = new Pen(ControlPaint.Light(this.BackColor)))
			{
				using (Pen pen2 = new Pen(ControlPaint.Light(ControlPaint.Dark(this.BackColor))))
				{
					pe.Graphics.DrawLine(pen2, 0, 0, this._panelBottom.Width, 0);
					pe.Graphics.DrawLine(pen, 0, 1, this._panelBottom.Width, 1);
				}
			}
		}

		// Token: 0x04000144 RID: 324
		protected const int _panelGap = 10;

		// Token: 0x04000145 RID: 325
		protected const int _buttonGap = 10;

		// Token: 0x04000146 RID: 326
		protected static Image _standardPicture = ResourceHelper.LoadBitmap(Type.GetType("Crownwood.Magic.Controls.WizardControl"), "Crownwood.Magic.Resources.WizardPicture.bmp");

		// Token: 0x04000147 RID: 327
		protected Image _picture;

		// Token: 0x04000148 RID: 328
		protected string _title;

		// Token: 0x04000149 RID: 329
		protected Font _fontTitle;

		// Token: 0x0400014A RID: 330
		protected Font _fontSubTitle;

		// Token: 0x0400014B RID: 331
		protected Color _colorTitle;

		// Token: 0x0400014C RID: 332
		protected Color _colorSubTitle;

		// Token: 0x0400014D RID: 333
		protected WizardControl.Profiles _profile;

		// Token: 0x0400014E RID: 334
		protected bool _assignDefault;

		// Token: 0x0400014F RID: 335
		protected WizardPage _selectedPage;

		// Token: 0x04000150 RID: 336
		protected WizardControl.Status _showUpdate;

		// Token: 0x04000151 RID: 337
		protected WizardControl.Status _enableUpdate;

		// Token: 0x04000152 RID: 338
		protected WizardControl.Status _showCancel;

		// Token: 0x04000153 RID: 339
		protected WizardControl.Status _enableCancel;

		// Token: 0x04000154 RID: 340
		protected WizardControl.Status _showBack;

		// Token: 0x04000155 RID: 341
		protected WizardControl.Status _enableBack;

		// Token: 0x04000156 RID: 342
		protected WizardControl.Status _showNext;

		// Token: 0x04000157 RID: 343
		protected WizardControl.Status _enableNext;

		// Token: 0x04000158 RID: 344
		protected WizardControl.Status _showFinish;

		// Token: 0x04000159 RID: 345
		protected WizardControl.Status _enableFinish;

		// Token: 0x0400015A RID: 346
		protected WizardControl.Status _showClose;

		// Token: 0x0400015B RID: 347
		protected WizardControl.Status _enableClose;

		// Token: 0x0400015C RID: 348
		protected WizardControl.Status _showHelp;

		// Token: 0x0400015D RID: 349
		protected WizardControl.Status _enableHelp;

		// Token: 0x0400015E RID: 350
		protected WizardPageCollection _wizardPages;

		// Token: 0x0400015F RID: 351
		protected Panel _panelTop;

		// Token: 0x04000160 RID: 352
		protected Panel _panelBottom;

		// Token: 0x04000161 RID: 353
		protected Button _buttonUpdate;

		// Token: 0x04000162 RID: 354
		protected Button _buttonCancel;

		// Token: 0x04000163 RID: 355
		protected Button _buttonBack;

		// Token: 0x04000164 RID: 356
		protected Button _buttonNext;

		// Token: 0x04000165 RID: 357
		protected Button _buttonFinish;

		// Token: 0x04000166 RID: 358
		protected Button _buttonClose;

		// Token: 0x04000167 RID: 359
		protected Button _buttonHelp;

		// Token: 0x04000168 RID: 360
		protected TabControl _tabControl;

		// Token: 0x04000169 RID: 361
		protected Container components = null;

		// Token: 0x02000044 RID: 68
		public enum Status
		{
			// Token: 0x04000176 RID: 374
			Default,
			// Token: 0x04000177 RID: 375
			Yes,
			// Token: 0x04000178 RID: 376
			No
		}

		// Token: 0x02000045 RID: 69
		public enum Profiles
		{
			// Token: 0x0400017A RID: 378
			Install,
			// Token: 0x0400017B RID: 379
			Configure,
			// Token: 0x0400017C RID: 380
			Controller
		}

		// Token: 0x02000046 RID: 70
		// (Invoke) Token: 0x0600041D RID: 1053
		public delegate void WizardPageHandler(WizardPage wp, WizardControl wc);
	}
}
