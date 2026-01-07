using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.GridEX;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;

namespace CIS2008
{
	// Token: 0x02000010 RID: 16
	public partial class frm_Sysparams : Form
	{
		// Token: 0x06000098 RID: 152 RVA: 0x0000A3CC File Offset: 0x000085CC
		public frm_Sysparams()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			base.KeyDown += this.frm_Sysparams_KeyDown;
			base.Load += this.frm_Sysparams_Load;
			this.grdList.UpdatingCell += this.grdList_UpdatingCell;
			base.FormClosing += this.frm_Sysparams_FormClosing;
		}

		// Token: 0x06000099 RID: 153 RVA: 0x0000A448 File Offset: 0x00008648
		private void frm_Sysparams_FormClosing(object sender, FormClosingEventArgs e)
		{
			globalVariables.gv_dtSysparams = new Select().From(SysSystemParameter.Schema).ExecuteDataSet().Tables[0];
			globalVariables.gv_dtSysTieude = new Select().From(SysTieude.Schema).ExecuteDataSet().Tables[0];
			THU_VIEN_CHUNG.LoadThamSoHeThong();
		}

		// Token: 0x0600009A RID: 154 RVA: 0x0000A4A4 File Offset: 0x000086A4
		private void frm_Sysparams_Load(object sender, EventArgs e)
		{
			Utility.SetDataSourceForDataGridEx_Basic(this.grdList, globalVariables.gv_dtSysparams, true, true, "1=1", SysSystemParameter.Columns.SName);
		}

		// Token: 0x0600009B RID: 155 RVA: 0x0000A4C4 File Offset: 0x000086C4
		private void grdList_UpdatingCell(object sender, UpdatingCellEventArgs e)
		{
			try
			{
				if (e.Column.Key == SysSystemParameter.Columns.SValue)
				{
					int num = Utility.Int32Dbnull(this.grdList.CurrentRow.Cells[SysSystemParameter.Columns.Id].Value);
					new Update(SysSystemParameter.Schema).Set(SysSystemParameter.Columns.SValue).EqualTo(e.Value).Where(SysSystemParameter.Columns.Id).IsEqualTo(num).Execute();
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x0600009C RID: 156 RVA: 0x0000A578 File Offset: 0x00008778
		private void frm_Sysparams_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Escape)
			{
				base.Close();
			}
		}
	}
}
