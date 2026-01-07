using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using Janus.Windows.UI;
using VNS.Libs;

namespace VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls
{
	// Token: 0x0200001C RID: 28
	public class BAOCAO_TIEUDE : UserControl
	{
		// Token: 0x06000261 RID: 609 RVA: 0x0000F3B4 File Offset: 0x0000D5B4
		public BAOCAO_TIEUDE()
		{
			this.InitializeComponent();
			this.txtTieuDe.LostFocus += this.txtTieuDe_LostFocus;
			this.txtTieuDe.GotFocus += this.txtTieuDe_GotFocus;
			this.txtTieuDe.KeyDown += this.txtTieuDe_KeyDown;
			this.cmdSave.Click += this.cmdSave_Click;
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x06000262 RID: 610 RVA: 0x0000F438 File Offset: 0x0000D638
		// (set) Token: 0x06000263 RID: 611 RVA: 0x0000F455 File Offset: 0x0000D655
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

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x06000264 RID: 612 RVA: 0x0000F468 File Offset: 0x0000D668
		// (set) Token: 0x06000265 RID: 613 RVA: 0x0000F485 File Offset: 0x0000D685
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

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x06000266 RID: 614 RVA: 0x0000F498 File Offset: 0x0000D698
		// (set) Token: 0x06000267 RID: 615 RVA: 0x0000F4B5 File Offset: 0x0000D6B5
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

		// Token: 0x170000AC RID: 172
		// (set) Token: 0x06000268 RID: 616 RVA: 0x0000F4C5 File Offset: 0x0000D6C5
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

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x06000269 RID: 617 RVA: 0x0000F4F8 File Offset: 0x0000D6F8
		// (set) Token: 0x0600026A RID: 618 RVA: 0x0000F515 File Offset: 0x0000D715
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

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x0600026B RID: 619 RVA: 0x0000F528 File Offset: 0x0000D728
		// (set) Token: 0x0600026C RID: 620 RVA: 0x0000F545 File Offset: 0x0000D745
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

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x0600026D RID: 621 RVA: 0x0000F558 File Offset: 0x0000D758
		// (set) Token: 0x0600026E RID: 622 RVA: 0x0000F575 File Offset: 0x0000D775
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

		// Token: 0x170000B0 RID: 176
		// (set) Token: 0x0600026F RID: 623 RVA: 0x0000F585 File Offset: 0x0000D785
		public Point ShortcutLocation
		{
			set
			{
				this.lblPhimtat.Location = value;
			}
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x06000270 RID: 624 RVA: 0x0000F598 File Offset: 0x0000D798
		// (set) Token: 0x06000271 RID: 625 RVA: 0x0000F5AF File Offset: 0x0000D7AF
		public string MA_BAOCAO { get; set; }

		// Token: 0x170000B2 RID: 178
		// (set) Token: 0x06000272 RID: 626 RVA: 0x0000F5B8 File Offset: 0x0000D7B8
		public bool ShowSaveCommand
		{
			set
			{
				this.cmdSave.Visible = value;
			}
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x06000273 RID: 627 RVA: 0x0000F5C8 File Offset: 0x0000D7C8
		// (set) Token: 0x06000274 RID: 628 RVA: 0x0000F5EA File Offset: 0x0000D7EA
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

		// Token: 0x06000275 RID: 629 RVA: 0x0000F5FC File Offset: 0x0000D7FC
		private void txtTieuDe_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return && this.cmdSave.Visible)
			{
				THU_VIEN_CHUNG.CapnhatgiatriTieudebaocao(this.MA_BAOCAO, Utility.DoTrim(this.txtTieuDe.Text));
			}
		}

		// Token: 0x06000276 RID: 630 RVA: 0x0000F646 File Offset: 0x0000D846
		private void cmdSave_Click(object sender, EventArgs e)
		{
			THU_VIEN_CHUNG.CapnhatgiatriTieudebaocao(this.MA_BAOCAO, Utility.DoTrim(this.txtTieuDe.Text));
		}

		// Token: 0x06000277 RID: 631 RVA: 0x0000F668 File Offset: 0x0000D868
		private void txtTieuDe_GotFocus(object sender, EventArgs e)
		{
			if (this.cmdSave.Visible)
			{
				this.txtTieuDe.ReadOnly = false;
			}
		}

		// Token: 0x06000278 RID: 632 RVA: 0x0000F698 File Offset: 0x0000D898
		private void txtTieuDe_LostFocus(object sender, EventArgs e)
		{
			if (this.cmdSave.Visible)
			{
				this.txtTieuDe.ReadOnly = true;
			}
		}

		// Token: 0x06000279 RID: 633 RVA: 0x0000F6C8 File Offset: 0x0000D8C8
		public void Init(string MA_BAOCAO)
		{
			this.MA_BAOCAO = MA_BAOCAO;
			this.txtTieuDe.Text = THU_VIEN_CHUNG.LaygiatriTieudebaocao(MA_BAOCAO, this.txtTieuDe.Text, true);
			this.cmdSave.Visible = (globalVariablesPrivate.objNhanvien != null && Utility.Coquyen("quyen_suatieudebaocao"));
		}

		// Token: 0x0600027A RID: 634 RVA: 0x0000F720 File Offset: 0x0000D920
		public void Init()
		{
			this.txtTieuDe.Text = THU_VIEN_CHUNG.LaygiatriTieudebaocao(this.MA_BAOCAO, this.txtTieuDe.Text, true);
			this.cmdSave.Visible = (globalVariablesPrivate.objNhanvien != null && Utility.Coquyen("quyen_suatieudebaocao"));
		}

		// Token: 0x0600027B RID: 635 RVA: 0x0000F774 File Offset: 0x0000D974
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600027C RID: 636 RVA: 0x0000F7AC File Offset: 0x0000D9AC
		private void InitializeComponent()
		{
			ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(BAOCAO_TIEUDE));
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
			base.Name = "BAOCAO_TIEUDE";
			base.Size = new Size(894, 54);
			this.pnlHeader.ResumeLayout(false);
			this.pnlHeader.PerformLayout();
			base.ResumeLayout(false);
		}

		// Token: 0x040000F2 RID: 242
		private IContainer components = null;

		// Token: 0x040000F3 RID: 243
		private Panel pnlHeader;

		// Token: 0x040000F4 RID: 244
		private Panel pnlImg;

		// Token: 0x040000F5 RID: 245
		private UIButton cmdSave;

		// Token: 0x040000F6 RID: 246
		public EditBox txtTieuDe;

		// Token: 0x040000F7 RID: 247
		private Label lblPhimtat;
	}
}
