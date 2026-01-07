using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX.EditControls;
using Janus.Windows.UI.Dock;
using RicherTextBox;
using VMS.LIS.CommonLibrary;

namespace VNS.Libs
{
	// Token: 0x0200004A RID: 74
	public partial class frm_SignInfor : Form
	{
		// Token: 0x06000294 RID: 660 RVA: 0x00016707 File Offset: 0x00014907
		public frm_SignInfor()
		{
			this.InitializeComponent();
			this.InitializeEvents();
			this.cmdUpdateAllUser.Visible = GlobalVariables.IsAdmin;
		}

		// Token: 0x06000295 RID: 661 RVA: 0x0001673F File Offset: 0x0001493F
		private void cmdQuit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000296 RID: 662 RVA: 0x00016749 File Offset: 0x00014949
		private void cmdOK_Click(object sender, EventArgs e)
		{
			this.mv_bChapNhan = true;
			base.Close();
		}

		// Token: 0x06000297 RID: 663 RVA: 0x0001675C File Offset: 0x0001495C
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

		// Token: 0x06000298 RID: 664 RVA: 0x000167E0 File Offset: 0x000149E0
		private void InitializeEvents()
		{
			base.Load += this.frm_SignInfor_Load;
			this.cmdOK.Click += this.cmdOK_Click;
			this.cmdQuit.Click += this.cmdQuit_Click;
			this.chkPortrait.CheckedChanged += this.chkPortrait_CheckedChanged;
		}

		// Token: 0x06000299 RID: 665 RVA: 0x0001684C File Offset: 0x00014A4C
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

		// Token: 0x0600029A RID: 666 RVA: 0x00016888 File Offset: 0x00014A88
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

		// Token: 0x0600029B RID: 667 RVA: 0x000168DC File Offset: 0x00014ADC
		private void cmdUpdateAllUser_Click(object sender, EventArgs e)
		{
			new frm_SysUsers
			{
				TenBaoCao = this.txtBaoCao.Text
			}.ShowDialog();
		}

		// Token: 0x0600029C RID: 668 RVA: 0x0001690C File Offset: 0x00014B0C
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

		// Token: 0x0400010F RID: 271
		public bool mv_bChapNhan = false;

		// Token: 0x04000110 RID: 272
		public string mv_sFontName;

		// Token: 0x04000111 RID: 273
		public string mv_sFontSize;

		// Token: 0x04000112 RID: 274
		public string mv_sFontStyle;

		// Token: 0x04000113 RID: 275
		private int w;
	}
}
