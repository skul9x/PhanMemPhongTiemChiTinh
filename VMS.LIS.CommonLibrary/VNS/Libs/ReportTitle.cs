using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using Janus.Windows.UI;
using SubSonic;
using VMS.LIS.CommonLibrary;
using VMS.LIS.Model;

namespace VNS.Libs
{
	// Token: 0x0200008B RID: 139
	public class ReportTitle : UserControl
	{
		// Token: 0x06000703 RID: 1795 RVA: 0x0002471C File Offset: 0x0002291C
		public ReportTitle()
		{
			this.InitializeComponent();
			this.txtTieuDe.LostFocus += this.txtTieuDe_LostFocus;
			this.txtTieuDe.GotFocus += this.txtTieuDe_GotFocus;
			this.txtTieuDe.KeyDown += this.txtTieuDe_KeyDown;
			this.cmdSave.Visible = (this.cmdSave.Visible = GlobalVariables.IsAdmin);
			this.cmdSave.Click += this.cmdSave_Click;
		}

		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x06000704 RID: 1796 RVA: 0x000247C0 File Offset: 0x000229C0
		// (set) Token: 0x06000705 RID: 1797 RVA: 0x000247DD File Offset: 0x000229DD
		public string Phimtat
		{
			get
			{
				return this.lblPhimtat.Text;
			}
			set
			{
				this.lblPhimtat.Text = value;
			}
		}

		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x06000706 RID: 1798 RVA: 0x000247F0 File Offset: 0x000229F0
		// (set) Token: 0x06000707 RID: 1799 RVA: 0x0002480D File Offset: 0x00022A0D
		public bool showHelp
		{
			get
			{
				return this.lblPhimtat.Visible;
			}
			set
			{
				this.lblPhimtat.Visible = false;
			}
		}

		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x06000708 RID: 1800 RVA: 0x00024820 File Offset: 0x00022A20
		// (set) Token: 0x06000709 RID: 1801 RVA: 0x0002483D File Offset: 0x00022A3D
		public Image PicImg
		{
			get
			{
				return this.pnlImg.BackgroundImage;
			}
			set
			{
				this.pnlImg.BackgroundImage = value;
			}
		}

		// Token: 0x170001E5 RID: 485
		// (set) Token: 0x0600070A RID: 1802 RVA: 0x0002484D File Offset: 0x00022A4D
		public Color BackGroundColor
		{
			set
			{
				this.BackColor = value;
				this.lblPhimtat.BackColor = value;
				this.txtTieuDe.BackColor = value;
				this.pnlImg.BackColor = value;
			}
		}

		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x0600070B RID: 1803 RVA: 0x00024880 File Offset: 0x00022A80
		// (set) Token: 0x0600070C RID: 1804 RVA: 0x0002489D File Offset: 0x00022A9D
		public Font TitleFont
		{
			get
			{
				return this.txtTieuDe.Font;
			}
			set
			{
				this.txtTieuDe.Font = value;
			}
		}

		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x0600070D RID: 1805 RVA: 0x000248B0 File Offset: 0x00022AB0
		// (set) Token: 0x0600070E RID: 1806 RVA: 0x000248CD File Offset: 0x00022ACD
		public Font ShortcutFont
		{
			get
			{
				return this.lblPhimtat.Font;
			}
			set
			{
				this.lblPhimtat.Font = value;
			}
		}

		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x0600070F RID: 1807 RVA: 0x000248E0 File Offset: 0x00022AE0
		// (set) Token: 0x06000710 RID: 1808 RVA: 0x000248FD File Offset: 0x00022AFD
		public ContentAlignment ShortcutAlignment
		{
			get
			{
				return this.lblPhimtat.TextAlign;
			}
			set
			{
				this.lblPhimtat.TextAlign = value;
			}
		}

		// Token: 0x170001E9 RID: 489
		// (set) Token: 0x06000711 RID: 1809 RVA: 0x0002490D File Offset: 0x00022B0D
		public Point ShortcutLocation
		{
			set
			{
				this.lblPhimtat.Location = value;
			}
		}

		// Token: 0x170001EA RID: 490
		// (get) Token: 0x06000712 RID: 1810 RVA: 0x00024920 File Offset: 0x00022B20
		// (set) Token: 0x06000713 RID: 1811 RVA: 0x00024937 File Offset: 0x00022B37
		public string MA_BAOCAO { get; set; }

		// Token: 0x170001EB RID: 491
		// (set) Token: 0x06000714 RID: 1812 RVA: 0x00024940 File Offset: 0x00022B40
		public bool ShowSaveCommand
		{
			set
			{
				this.cmdSave.Visible = value;
			}
		}

		// Token: 0x170001EC RID: 492
		// (get) Token: 0x06000715 RID: 1813 RVA: 0x00024950 File Offset: 0x00022B50
		// (set) Token: 0x06000716 RID: 1814 RVA: 0x00024972 File Offset: 0x00022B72
		public string TIEUDE
		{
			get
			{
				return Utility.DoTrim(this.txtTieuDe.Text);
			}
			set
			{
				this.txtTieuDe.Text = value;
			}
		}

		// Token: 0x06000717 RID: 1815 RVA: 0x00024984 File Offset: 0x00022B84
		private void txtTieuDe_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return && this.cmdSave.Visible)
			{
				this.CapnhatgiatriTieudebaocao(this.MA_BAOCAO, Utility.DoTrim(this.txtTieuDe.Text));
			}
		}

		// Token: 0x06000718 RID: 1816 RVA: 0x000249CF File Offset: 0x00022BCF
		private void cmdSave_Click(object sender, EventArgs e)
		{
			this.CapnhatgiatriTieudebaocao(this.MA_BAOCAO, Utility.DoTrim(this.txtTieuDe.Text));
		}

		// Token: 0x06000719 RID: 1817 RVA: 0x000249F0 File Offset: 0x00022BF0
		private void txtTieuDe_GotFocus(object sender, EventArgs e)
		{
			if (this.cmdSave.Visible)
			{
				this.txtTieuDe.ReadOnly = false;
			}
		}

		// Token: 0x0600071A RID: 1818 RVA: 0x00024A20 File Offset: 0x00022C20
		private void txtTieuDe_LostFocus(object sender, EventArgs e)
		{
			if (this.cmdSave.Visible)
			{
				this.txtTieuDe.ReadOnly = true;
			}
		}

		// Token: 0x0600071B RID: 1819 RVA: 0x00024A4D File Offset: 0x00022C4D
		public void Init(string MA_BAOCAO)
		{
			this.MA_BAOCAO = MA_BAOCAO;
			this.txtTieuDe.Text = this.LaygiatriTieudebaocao(MA_BAOCAO, this.txtTieuDe.Text, true);
		}

		// Token: 0x0600071C RID: 1820 RVA: 0x00024A77 File Offset: 0x00022C77
		public void Init()
		{
			this.txtTieuDe.Text = this.LaygiatriTieudebaocao(this.MA_BAOCAO, this.txtTieuDe.Text, true);
		}

		// Token: 0x0600071D RID: 1821 RVA: 0x00024AA0 File Offset: 0x00022CA0
		private void CapnhatgiatriTieudebaocao(string Matieude, string _value)
		{
			try
			{
				if (!(Utility.DoTrim(Matieude) == ""))
				{
					DataRow[] array = GlobalVariables.gv_dtSysTieude.Select(SysTieude.MaTieudeColumn.ColumnName + " ='" + Matieude + "'");
					SysReport sysReport = new Select().From(SysReport.Schema).Where(SysReport.Columns.MaBaocao).IsEqualTo(Matieude).ExecuteSingle<SysReport>();
					if (sysReport != null)
					{
						new Update(SysReport.Schema).Set(SysReport.TieuDeColumn).EqualTo(_value).Where(SysReport.MaBaocaoColumn).IsEqualTo(Matieude).Execute();
					}
					else
					{
						new SysReport
						{
							MaBaocao = Matieude,
							TieuDe = _value
						}.Save();
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi cập nhật giá trị tiêu đề báo cáo:\n" + ex.Message);
			}
		}

		// Token: 0x0600071E RID: 1822 RVA: 0x00024BA4 File Offset: 0x00022DA4
		private string LaygiatriTieudebaocao(string Matieude, string defaultval, bool fromDB)
		{
			string result;
			try
			{
				string text = defaultval;
				if (fromDB)
				{
					SqlQuery sqlQuery = new Select().From(SysReport.Schema).Where(SysReport.Columns.MaBaocao).IsEqualTo(Matieude);
					SysReport sysReport = sqlQuery.ExecuteSingle<SysReport>();
					if (sysReport != null)
					{
						text = sysReport.TieuDe;
					}
				}
				else
				{
					DataRow[] array = GlobalVariables.gv_dtSysTieude.Select(SysTieude.MaTieudeColumn.ColumnName + " ='" + Matieude + "'");
					if (array.Length > 0)
					{
						text = Utility.sDbnull(array[0][SysTieude.NoiDungColumn.ColumnName]);
					}
				}
				result = text;
			}
			catch
			{
				result = defaultval;
			}
			return result;
		}

		// Token: 0x0600071F RID: 1823 RVA: 0x00024C68 File Offset: 0x00022E68
		private string LaygiatriTieudeBaocao(string Matieude, bool fromDB)
		{
			string result;
			try
			{
				string text = "";
				if (fromDB)
				{
					SqlQuery sqlQuery = new Select().From(SysReport.Schema).Where(SysReport.Columns.MaBaocao).IsEqualTo(Matieude);
					SysReport sysReport = sqlQuery.ExecuteSingle<SysReport>();
					if (sysReport != null)
					{
						text = sysReport.TieuDe;
					}
				}
				else
				{
					DataRow[] array = GlobalVariables.gv_dtSysTieude.Select(SysTieude.MaTieudeColumn.ColumnName + " ='" + Matieude + "'");
					if (array.Length > 0)
					{
						text = Utility.sDbnull(array[0][SysTieude.NoiDungColumn.ColumnName]);
					}
				}
				result = text;
			}
			catch
			{
				result = "";
			}
			return result;
		}

		// Token: 0x06000720 RID: 1824 RVA: 0x00024D34 File Offset: 0x00022F34
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000721 RID: 1825 RVA: 0x00024D6C File Offset: 0x00022F6C
		private void InitializeComponent()
		{
			ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(ReportTitle));
			this.pnlHeader = new Panel();
			this.txtTieuDe = new EditBox();
			this.pnlImg = new Panel();
			this.cmdSave = new UIButton();
			this.lblPhimtat = new Label();
			this.pnlHeader.SuspendLayout();
			base.SuspendLayout();
			this.pnlHeader.Controls.Add(this.lblPhimtat);
			this.pnlHeader.Controls.Add(this.txtTieuDe);
			this.pnlHeader.Controls.Add(this.pnlImg);
			this.pnlHeader.Controls.Add(this.cmdSave);
			this.pnlHeader.Dock = DockStyle.Fill;
			this.pnlHeader.Location = new Point(0, 0);
			this.pnlHeader.Name = "pnlHeader";
			this.pnlHeader.Size = new Size(894, 54);
			this.pnlHeader.TabIndex = 121;
			this.txtTieuDe.Anchor = (AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
			this.txtTieuDe.BackColor = SystemColors.Control;
			this.txtTieuDe.BorderStyle = Janus.Windows.GridEX.BorderStyle.None;
			this.txtTieuDe.Font = new Font("Arial", 12f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.txtTieuDe.Location = new Point(73, 4);
			this.txtTieuDe.Name = "txtTieuDe";
			this.txtTieuDe.ReadOnly = true;
			this.txtTieuDe.Size = new Size(779, 24);
			this.txtTieuDe.TabIndex = 361;
			this.txtTieuDe.Text = "TIÊU ĐỀ BÁO CÁO";
			this.txtTieuDe.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center;
			this.pnlImg.BackgroundImage = (Image)componentResourceManager.GetObject("pnlImg.BackgroundImage");
			this.pnlImg.BackgroundImageLayout = ImageLayout.Zoom;
			this.pnlImg.Dock = DockStyle.Left;
			this.pnlImg.Location = new Point(0, 0);
			this.pnlImg.Name = "pnlImg";
			this.pnlImg.Size = new Size(67, 54);
			this.pnlImg.TabIndex = 360;
			this.cmdSave.Anchor = (AnchorStyles.Top | AnchorStyles.Right);
			this.cmdSave.ButtonStyle = Janus.Windows.EditControls.ButtonStyle.Button;
			this.cmdSave.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.cmdSave.Image = (Image)componentResourceManager.GetObject("cmdSave.Image");
			this.cmdSave.ImageSize = new Size(20, 20);
			this.cmdSave.Location = new Point(851, 3);
			this.cmdSave.Name = "cmdSave";
			this.cmdSave.Office2007ColorScheme = Janus.Windows.UI.Office2007ColorScheme.Custom;
			this.cmdSave.Office2007CustomColor = Color.WhiteSmoke;
			this.cmdSave.Size = new Size(38, 27);
			this.cmdSave.TabIndex = 359;
			this.cmdSave.Visible = false;
			this.cmdSave.VisualStyle = Janus.Windows.UI.VisualStyle.OfficeXP;
			this.lblPhimtat.Dock = DockStyle.Bottom;
			this.lblPhimtat.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.lblPhimtat.Location = new Point(67, 33);
			this.lblPhimtat.Name = "lblPhimtat";
			this.lblPhimtat.Size = new Size(827, 21);
			this.lblPhimtat.TabIndex = 362;
			this.lblPhimtat.Text = "Phím tắt";
			this.lblPhimtat.TextAlign = ContentAlignment.MiddleCenter;
			base.AutoScaleMode = AutoScaleMode.None;
			base.Controls.Add(this.pnlHeader);
			base.Name = "ReportTitle";
			base.Size = new Size(894, 54);
			this.pnlHeader.ResumeLayout(false);
			this.pnlHeader.PerformLayout();
			base.ResumeLayout(false);
		}

		// Token: 0x040003F5 RID: 1013
		private IContainer components = null;

		// Token: 0x040003F6 RID: 1014
		private Panel pnlHeader;

		// Token: 0x040003F7 RID: 1015
		private Panel pnlImg;

		// Token: 0x040003F8 RID: 1016
		private UIButton cmdSave;

		// Token: 0x040003F9 RID: 1017
		public EditBox txtTieuDe;

		// Token: 0x040003FA RID: 1018
		private Label lblPhimtat;
	}
}
