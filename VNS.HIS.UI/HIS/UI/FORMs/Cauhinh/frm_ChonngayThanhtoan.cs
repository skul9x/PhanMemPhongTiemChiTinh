using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.CalendarCombo;
using Janus.Windows.EditControls;
using Janus.Windows.UI;
using Janus.Windows.UI.Dock;
using VNS.Libs;

namespace VNS.HIS.UI.Forms.Cauhinh
{
	// Token: 0x02000124 RID: 292
	public partial class frm_ChonngayThanhtoan : Form
	{
		// Token: 0x06001F28 RID: 7976 RVA: 0x003D0D18 File Offset: 0x003CEF18
		public frm_ChonngayThanhtoan()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.radCurrentDate.CheckedChanged += this.radCurrentDate_CheckedChanged;
			this.radEditDate.CheckedChanged += this.radEditDate_CheckedChanged;
			this.radRegisterDate.CheckedChanged += this.radRegisterDate_CheckedChanged;
			this.dtCreateDate.Value = globalVariables.SysDate;
		}

		// Token: 0x06001F29 RID: 7977 RVA: 0x003D0DB9 File Offset: 0x003CEFB9
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06001F2A RID: 7978 RVA: 0x003D0DC3 File Offset: 0x003CEFC3
		private void cmdAccept_Click(object sender, EventArgs e)
		{
			this.b_Cancel = true;
			this.pdt_InputDate = this.dtCreateDate.Value;
			base.Close();
		}

		// Token: 0x06001F2B RID: 7979 RVA: 0x003D0DE5 File Offset: 0x003CEFE5
		private void frm_ChonngayThanhtoan_Load(object sender, EventArgs e)
		{
		}

		// Token: 0x06001F2C RID: 7980 RVA: 0x003D0DE8 File Offset: 0x003CEFE8
		private void radRegisterDate_CheckedChanged(object sender, EventArgs e)
		{
			this.dtCreateDate.Value = this.pdt_InputDate;
		}

		// Token: 0x06001F2D RID: 7981 RVA: 0x003D0E00 File Offset: 0x003CF000
		private void frm_ChonngayThanhtoan_KeyDown(object sender, KeyEventArgs e)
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

		// Token: 0x06001F2E RID: 7982 RVA: 0x003D0E62 File Offset: 0x003CF062
		private void radEditDate_CheckedChanged(object sender, EventArgs e)
		{
			this.dtCreateDate.ReadOnly = !this.radEditDate.Checked;
			this.dtCreateDate.Focus();
		}

		// Token: 0x06001F2F RID: 7983 RVA: 0x003D0E8B File Offset: 0x003CF08B
		private void radCurrentDate_CheckedChanged(object sender, EventArgs e)
		{
			this.dtCreateDate.Value = globalVariables.SysDate;
		}

		// Token: 0x06001F30 RID: 7984 RVA: 0x003D0E9F File Offset: 0x003CF09F
		private void dtCreateDate_ValueChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x040032B7 RID: 12983
		public string v_Patient_Code = "";

		// Token: 0x040032B8 RID: 12984
		public DateTime pdt_InputDate = globalVariables.SysDate;

		// Token: 0x040032B9 RID: 12985
		public bool b_Cancel = false;
	}
}
