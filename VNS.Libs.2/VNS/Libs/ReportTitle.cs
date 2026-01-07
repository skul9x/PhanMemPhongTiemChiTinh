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
using VNS.HIS.DAL;

namespace VNS.Libs
{
	// Token: 0x02000002 RID: 2
	public class ReportTitle : UserControl
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public ReportTitle()
		{
			this.InitializeComponent();
			this.txtTieuDe.LostFocus += this.txtTieuDe_LostFocus;
			this.txtTieuDe.GotFocus += this.txtTieuDe_GotFocus;
			this.txtTieuDe.KeyDown += this.txtTieuDe_KeyDown;
			this.cmdSave.Visible = (this.cmdSave.Visible = (globalVariables.IsAdmin || (globalVariablesPrivate.objNhanvien != null && Utility.Coquyen("quyen_suatieudebaocao"))));
			this.cmdSave.Click += this.cmdSave_Click;
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000002 RID: 2 RVA: 0x00002110 File Offset: 0x00000310
		// (set) Token: 0x06000003 RID: 3 RVA: 0x0000212D File Offset: 0x0000032D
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

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000004 RID: 4 RVA: 0x00002140 File Offset: 0x00000340
		// (set) Token: 0x06000005 RID: 5 RVA: 0x0000215D File Offset: 0x0000035D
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

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000006 RID: 6 RVA: 0x00002170 File Offset: 0x00000370
		// (set) Token: 0x06000007 RID: 7 RVA: 0x0000218D File Offset: 0x0000038D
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

		// Token: 0x17000004 RID: 4
		// (set) Token: 0x06000008 RID: 8 RVA: 0x0000219D File Offset: 0x0000039D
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

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000009 RID: 9 RVA: 0x000021D0 File Offset: 0x000003D0
		// (set) Token: 0x0600000A RID: 10 RVA: 0x000021ED File Offset: 0x000003ED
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

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600000B RID: 11 RVA: 0x00002200 File Offset: 0x00000400
		// (set) Token: 0x0600000C RID: 12 RVA: 0x0000221D File Offset: 0x0000041D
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

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600000D RID: 13 RVA: 0x00002230 File Offset: 0x00000430
		// (set) Token: 0x0600000E RID: 14 RVA: 0x0000224D File Offset: 0x0000044D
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

		// Token: 0x17000008 RID: 8
		// (set) Token: 0x0600000F RID: 15 RVA: 0x0000225D File Offset: 0x0000045D
		public Point ShortcutLocation
		{
			set
			{
				this.lblPhimtat.Location = value;
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000010 RID: 16 RVA: 0x00002270 File Offset: 0x00000470
		// (set) Token: 0x06000011 RID: 17 RVA: 0x00002287 File Offset: 0x00000487
		public string MA_BAOCAO { get; set; }

		// Token: 0x1700000A RID: 10
		// (set) Token: 0x06000012 RID: 18 RVA: 0x00002290 File Offset: 0x00000490
		public bool ShowSaveCommand
		{
			set
			{
				this.cmdSave.Visible = value;
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000013 RID: 19 RVA: 0x000022A0 File Offset: 0x000004A0
		// (set) Token: 0x06000014 RID: 20 RVA: 0x000022C2 File Offset: 0x000004C2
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

		// Token: 0x06000015 RID: 21 RVA: 0x000022D4 File Offset: 0x000004D4
		private void txtTieuDe_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return && this.cmdSave.Visible)
			{
				this.CapnhatgiatriTieudebaocao(this.MA_BAOCAO, Utility.DoTrim(this.txtTieuDe.Text));
			}
		}

		// Token: 0x06000016 RID: 22 RVA: 0x0000231F File Offset: 0x0000051F
		private void cmdSave_Click(object sender, EventArgs e)
		{
			this.CapnhatgiatriTieudebaocao(this.MA_BAOCAO, Utility.DoTrim(this.txtTieuDe.Text));
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00002340 File Offset: 0x00000540
		private void txtTieuDe_GotFocus(object sender, EventArgs e)
		{
			if (this.cmdSave.Visible)
			{
				this.txtTieuDe.ReadOnly = false;
			}
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00002370 File Offset: 0x00000570
		private void txtTieuDe_LostFocus(object sender, EventArgs e)
		{
			if (this.cmdSave.Visible)
			{
				this.txtTieuDe.ReadOnly = true;
			}
		}

		// Token: 0x06000019 RID: 25 RVA: 0x0000239D File Offset: 0x0000059D
		public void Init(string MA_BAOCAO)
		{
			this.MA_BAOCAO = MA_BAOCAO;
			this.txtTieuDe.Text = this.LaygiatriTieudebaocao(MA_BAOCAO, this.txtTieuDe.Text, true);
		}

		// Token: 0x0600001A RID: 26 RVA: 0x000023C7 File Offset: 0x000005C7
		public void Init()
		{
			this.txtTieuDe.Text = this.LaygiatriTieudebaocao(this.MA_BAOCAO, this.txtTieuDe.Text, true);
		}

		// Token: 0x0600001B RID: 27 RVA: 0x000023F0 File Offset: 0x000005F0
		private void CapnhatgiatriTieudebaocao(string Matieude, string _value)
		{
			try
			{
				if (!(Utility.DoTrim(Matieude) == ""))
				{
					DataRow[] array = globalVariables.gv_dtSysTieude.Select(SysTieude.MaTieudeColumn.ColumnName + " ='" + Matieude + "'");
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

		// Token: 0x0600001C RID: 28 RVA: 0x000024F4 File Offset: 0x000006F4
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
					DataRow[] array = globalVariables.gv_dtSysTieude.Select(SysTieude.MaTieudeColumn.ColumnName + " ='" + Matieude + "'");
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

		// Token: 0x0600001D RID: 29 RVA: 0x000025B8 File Offset: 0x000007B8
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
					DataRow[] array = globalVariables.gv_dtSysTieude.Select(SysTieude.MaTieudeColumn.ColumnName + " ='" + Matieude + "'");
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

		// Token: 0x0600001E RID: 30 RVA: 0x00002684 File Offset: 0x00000884
		private void cmdSave_Click_1(object sender, EventArgs e)
		{
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00002688 File Offset: 0x00000888
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000020 RID: 32 RVA: 0x000026C0 File Offset: 0x000008C0
		private void InitializeComponent()
		{
			ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(ReportTitle));
			this.pnlHeader = new Panel();
			this.lblPhimtat = new Label();
			this.txtTieuDe = new EditBox();
			this.pnlImg = new Panel();
			this.cmdSave = new UIButton();
			this.pnlHeader.SuspendLayout();
			base.SuspendLayout();
			this.pnlHeader.BackColor = SystemColors.GradientActiveCaption;
			this.pnlHeader.Controls.Add(this.lblPhimtat);
			this.pnlHeader.Controls.Add(this.txtTieuDe);
			this.pnlHeader.Controls.Add(this.pnlImg);
			this.pnlHeader.Controls.Add(this.cmdSave);
			this.pnlHeader.Dock = DockStyle.Fill;
			this.pnlHeader.Location = new Point(0, 0);
			this.pnlHeader.Name = "pnlHeader";
			this.pnlHeader.Size = new Size(894, 51);
			this.pnlHeader.TabIndex = 121;
			this.lblPhimtat.Dock = DockStyle.Bottom;
			this.lblPhimtat.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.lblPhimtat.Location = new Point(67, 30);
			this.lblPhimtat.Name = "lblPhimtat";
			this.lblPhimtat.Size = new Size(827, 21);
			this.lblPhimtat.TabIndex = 362;
			this.lblPhimtat.Text = "Phím tắt";
			this.lblPhimtat.TextAlign = ContentAlignment.MiddleCenter;
			this.txtTieuDe.Anchor = (AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
			this.txtTieuDe.BackColor = SystemColors.GradientActiveCaption;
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
			this.pnlImg.Size = new Size(67, 51);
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
			this.cmdSave.VisualStyle = Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdSave.Click += this.cmdSave_Click_1;
			base.AutoScaleMode = AutoScaleMode.None;
			base.Controls.Add(this.pnlHeader);
			base.Name = "ReportTitle";
			base.Size = new Size(894, 51);
			this.pnlHeader.ResumeLayout(false);
			this.pnlHeader.PerformLayout();
			base.ResumeLayout(false);
		}

		// Token: 0x04000001 RID: 1
		private IContainer components = null;

		// Token: 0x04000002 RID: 2
		private Panel pnlHeader;

		// Token: 0x04000003 RID: 3
		private Panel pnlImg;

		// Token: 0x04000004 RID: 4
		private UIButton cmdSave;

		// Token: 0x04000005 RID: 5
		public EditBox txtTieuDe;

		// Token: 0x04000006 RID: 6
		private Label lblPhimtat;
	}
}
