using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.CalendarCombo;
using Janus.Windows.EditControls;
using VNS.Libs;
using VNS.Properties;

namespace VNS.HIS.UI.Forms.Cauhinh
{
	// Token: 0x02000076 RID: 118
	public partial class frm_ChonTrangthai : Form
	{
		// Token: 0x060007DA RID: 2010 RVA: 0x0010E2BC File Offset: 0x0010C4BC
		public frm_ChonTrangthai(LoaiphieuIn _kieuin)
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this._kieuin = _kieuin;
			this.optCahai.Checked = (_kieuin == 0);
			this.optChitiet.Checked = (_kieuin == 2);
			this.optTonghop.Checked = (_kieuin == 1);
			this.dtCreateDate.Value = globalVariables.SysDate;
		}

		// Token: 0x060007DB RID: 2011 RVA: 0x0010E34C File Offset: 0x0010C54C
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x060007DC RID: 2012 RVA: 0x0010E358 File Offset: 0x0010C558
		private void cmdAccept_Click(object sender, EventArgs e)
		{
			this.b_Cancel = true;
			this.pdt_InputDate = this.dtCreateDate.Value;
			if (this.optCahai.Checked)
			{
				this._kieuin = 0;
			}
			if (this.optChitiet.Checked)
			{
				this._kieuin = 2;
			}
			if (this.optTonghop.Checked)
			{
				this._kieuin = 1;
			}
			base.Close();
		}

		// Token: 0x060007DD RID: 2013 RVA: 0x0010E3D0 File Offset: 0x0010C5D0
		private void frm_ChonTrangthai_Load(object sender, EventArgs e)
		{
		}

		// Token: 0x060007DE RID: 2014 RVA: 0x0010E3D4 File Offset: 0x0010C5D4
		private void frm_ChonTrangthai_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Escape)
			{
				this.cmdExit.PerformClick();
			}
			if (e.Control && (e.KeyCode == Keys.A || e.KeyCode == Keys.S))
			{
				this.cmdAccept.PerformClick();
			}
		}

		// Token: 0x04000EEF RID: 3823
		public string v_Patient_Code = "";

		// Token: 0x04000EF0 RID: 3824
		public DateTime pdt_InputDate = globalVariables.SysDate;

		// Token: 0x04000EF1 RID: 3825
		public bool b_Cancel = false;

		// Token: 0x04000EF2 RID: 3826
		public LoaiphieuIn _kieuin;
	}
}
