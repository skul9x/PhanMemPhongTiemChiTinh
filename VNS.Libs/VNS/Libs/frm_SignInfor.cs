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
	// Token: 0x02000067 RID: 103
	public partial class frm_SignInfor : Form
	{
		// Token: 0x060002BF RID: 703 RVA: 0x0001882A File Offset: 0x00016A2A
		private void cmdQuit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x060002C0 RID: 704 RVA: 0x00018834 File Offset: 0x00016A34
		private void cmdOK_Click(object sender, EventArgs e)
		{
			this.mv_bChapNhan = true;
			base.Close();
		}

		// Token: 0x060002C1 RID: 705 RVA: 0x00018848 File Offset: 0x00016A48
		private void frm_SignInfor_Load(object sender, EventArgs e)
		{
			try
			{
				this.sysColor.BackColor = globalVariables.SystemColor;
				this.PricTure.BackColor = globalVariables.SystemColor;
				this.txtBaoCao.Enabled = false;
				this.txtBaoCao.BackColor = Color.WhiteSmoke;
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060002C2 RID: 706 RVA: 0x000188B0 File Offset: 0x00016AB0
		public frm_SignInfor()
		{
			this.InitializeComponent();
			Utility.loadIconToForm(this);
			this.InitializeEvents();
			this.cmdUpdateAllUser.Visible = globalVariables.IsAdmin;
			try
			{
				Utility.GetResizeForm(this);
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x060002C3 RID: 707 RVA: 0x0001891C File Offset: 0x00016B1C
		private void InitializeEvents()
		{
			base.Load += this.frm_SignInfor_Load;
			this.cmdOK.Click += this.cmdOK_Click;
			this.cmdQuit.Click += this.cmdQuit_Click;
		}

		// Token: 0x060002C4 RID: 708 RVA: 0x0001896D File Offset: 0x00016B6D
		private void cmdOK_Click_1(object sender, EventArgs e)
		{
		}

		// Token: 0x060002C5 RID: 709 RVA: 0x00018970 File Offset: 0x00016B70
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

		// Token: 0x060002C6 RID: 710 RVA: 0x000189C1 File Offset: 0x00016BC1
		private void cmdOK_Click_2(object sender, EventArgs e)
		{
		}

		// Token: 0x060002C7 RID: 711 RVA: 0x000189C4 File Offset: 0x00016BC4
		private void cmdUpdateAllUser_Click(object sender, EventArgs e)
		{
			new frm_SysUsers
			{
				TenBaoCao = this.txtBaoCao.Text
			}.ShowDialog();
		}

		// Token: 0x060002C8 RID: 712 RVA: 0x000189F4 File Offset: 0x00016BF4
		private void frm_SignInfor_ResizeEnd(object sender, EventArgs e)
		{
			try
			{
				Utility.SetResize(this);
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x04000160 RID: 352
		public bool mv_bChapNhan = false;

		// Token: 0x04000161 RID: 353
		public string mv_sFontName;

		// Token: 0x04000162 RID: 354
		public string mv_sFontStyle;

		// Token: 0x04000163 RID: 355
		public string mv_sFontSize;
	}
}
