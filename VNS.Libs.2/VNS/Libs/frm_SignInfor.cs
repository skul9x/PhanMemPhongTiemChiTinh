using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX.EditControls;
using Janus.Windows.UI.Dock;
using RicherTextBox;

namespace VNS.Libs
{
	// Token: 0x020000A0 RID: 160
	public partial class frm_SignInfor : Form
	{
		// Token: 0x060006E2 RID: 1762 RVA: 0x00025B9C File Offset: 0x00023D9C
		public frm_SignInfor()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.InitializeEvents();
			this.cmdUpdateAllUser.Visible = globalVariables.IsAdmin;
		}

		// Token: 0x060006E3 RID: 1763 RVA: 0x00025BDB File Offset: 0x00023DDB
		private void cmdQuit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x060006E4 RID: 1764 RVA: 0x00025BE5 File Offset: 0x00023DE5
		private void cmdOK_Click(object sender, EventArgs e)
		{
			this.mv_bChapNhan = true;
			base.Close();
		}

		// Token: 0x060006E5 RID: 1765 RVA: 0x00025BF8 File Offset: 0x00023DF8
		private void frm_SignInfor_Load(object sender, EventArgs e)
		{
			try
			{
				this.w = base.Width;
				this.txtBaoCao.Enabled = false;
				this.txtBaoCao.BackColor = Color.WhiteSmoke;
				this.txtTrinhky.Font = new Font("Arial", 10f, FontStyle.Regular);
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x060006E6 RID: 1766 RVA: 0x00025C7C File Offset: 0x00023E7C
		private void InitializeEvents()
		{
			base.Load += this.frm_SignInfor_Load;
			this.cmdOK.Click += this.cmdOK_Click;
			this.cmdQuit.Click += this.cmdQuit_Click;
			this.chkPortrait.CheckedChanged += this.chkPortrait_CheckedChanged;
		}

		// Token: 0x060006E7 RID: 1767 RVA: 0x00025CE8 File Offset: 0x00023EE8
		private void chkPortrait_CheckedChanged(object sender, EventArgs e)
		{
			if (this.chkPortrait.Checked)
			{
				base.Width = 943;
			}
			else
			{
				base.Width = this.w;
			}
		}

		// Token: 0x060006E8 RID: 1768 RVA: 0x00025D24 File Offset: 0x00023F24
		private void frm_SignInfor_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Escape)
			{
				this.cmdQuit.PerformClick();
			}
			if (e.KeyCode == Keys.A && e.Control)
			{
				this.cmdOK.PerformClick();
			}
		}

		// Token: 0x060006E9 RID: 1769 RVA: 0x00025D78 File Offset: 0x00023F78
		private void cmdUpdateAllUser_Click(object sender, EventArgs e)
		{
			new frm_SysUsers
			{
				TenBaoCao = this.txtBaoCao.Text
			}.ShowDialog();
		}

		// Token: 0x060006EA RID: 1770 RVA: 0x00025DA8 File Offset: 0x00023FA8
		private void frm_SignInfor_ResizeEnd(object sender, EventArgs e)
		{
			try
			{
				Utility.SetResize(this);
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x040003B7 RID: 951
		public bool mv_bChapNhan = false;

		// Token: 0x040003B8 RID: 952
		public string mv_sFontName;

		// Token: 0x040003B9 RID: 953
		public string mv_sFontSize;

		// Token: 0x040003BA RID: 954
		public string mv_sFontStyle;

		// Token: 0x040003BB RID: 955
		private int w;
	}
}
