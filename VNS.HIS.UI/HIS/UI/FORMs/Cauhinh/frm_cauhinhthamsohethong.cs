using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.EditControls;
using Janus.Windows.UI.Tab;
using VNS.Libs;
using VNS.UCs;

namespace VNS.HIS.UI.Forms.Cauhinh
{
	// Token: 0x02000077 RID: 119
	public partial class frm_cauhinhthamsohethong : Form
	{
		// Token: 0x060007E1 RID: 2017 RVA: 0x0010EE54 File Offset: 0x0010D054
		public frm_cauhinhthamsohethong()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.cmdClose.Click += this.cmdClose_Click;
			this.cmdSave.Click += this.cmdSave_Click;
			base.KeyDown += this.frm_cauhinhthamsohethong_KeyDown;
			base.Load += this.frm_cauhinhthamsohethong_Load;
		}

		// Token: 0x060007E2 RID: 2018 RVA: 0x0010EED8 File Offset: 0x0010D0D8
		private void frm_cauhinhthamsohethong_Load(object sender, EventArgs e)
		{
			try
			{
				this.InitNow(this.pnlBHYT);
				this.InitNow(this.pnlCLS);
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x060007E3 RID: 2019 RVA: 0x0010EF24 File Offset: 0x0010D124
		private void frm_cauhinhthamsohethong_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.ProcessTabKey(true);
			}
			else if (e.Control && e.KeyCode == Keys.S)
			{
				this.cmdSave.PerformClick();
			}
		}

		// Token: 0x060007E4 RID: 2020 RVA: 0x0010EF7C File Offset: 0x0010D17C
		private void cmdSave_Click(object sender, EventArgs e)
		{
			try
			{
				this.SaveNow(this.pnlBHYT);
				this.SaveNow(this.pnlCLS);
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x060007E5 RID: 2021 RVA: 0x0010EFC8 File Offset: 0x0010D1C8
		private void InitNow(Panel pnlParent)
		{
			foreach (object obj in pnlParent.Controls)
			{
				ucTextSysparam ucTextSysparam = (ucTextSysparam)obj;
				ucTextSysparam.Init();
			}
		}

		// Token: 0x060007E6 RID: 2022 RVA: 0x0010F030 File Offset: 0x0010D230
		private void SaveNow(Panel pnlParent)
		{
			foreach (object obj in pnlParent.Controls)
			{
				ucTextSysparam ucTextSysparam = (ucTextSysparam)obj;
				ucTextSysparam.Save();
			}
		}

		// Token: 0x060007E7 RID: 2023 RVA: 0x0010F098 File Offset: 0x0010D298
		private void cmdClose_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x060007E8 RID: 2024 RVA: 0x0010F0A2 File Offset: 0x0010D2A2
		private void cmdSave_Click_1(object sender, EventArgs e)
		{
		}
	}
}
