using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Janus.Windows.GridEX;
using VMS.HIS.HLC.ASTM;
using VNS.HIS.UCs;
using VNS.Libs;

namespace VNS.HIS.UI.Forms.CanLamSang
{
	// Token: 0x02000064 RID: 100
	public partial class Frm_ASTM_CreateResultFromOrder : Form
	{
		// Token: 0x060006C0 RID: 1728 RVA: 0x000F2FB8 File Offset: 0x000F11B8
		public Frm_ASTM_CreateResultFromOrder()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.txtFileName._OnEnterMe += this.txtFileName__OnEnterMe;
			base.Load += this.Frm_ASTM_CreateResultFromOrder_Load;
		}

		// Token: 0x060006C1 RID: 1729 RVA: 0x000F3019 File Offset: 0x000F1219
		private void Frm_ASTM_CreateResultFromOrder_Load(object sender, EventArgs e)
		{
			this.cmdRefresh_Click(this.cmdRefresh, e);
		}

		// Token: 0x060006C2 RID: 1730 RVA: 0x000F302C File Offset: 0x000F122C
		private void txtFileName__OnEnterMe()
		{
			try
			{
				if (this.txtFileName.myCode != "-1")
				{
					this.dt = RocheCommunication.ReadOrders(this.txtFileName.myCode);
					Utility.SetDataSourceForDataGridEx_Basic(this.grdList, this.dt, true, true, "1=1", "");
					Utility.focusCell(this.grdList, "KQ");
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060006C3 RID: 1731 RVA: 0x000F30B8 File Offset: 0x000F12B8
		private void cmdCreate_Click(object sender, EventArgs e)
		{
			RocheCommunication.WriteResultMessage(Utility.Laygiatrithamsohethong("ASTM_RESULTS_FOLDER", "\\\\192.168.1.254\\Results\\", false), this.dt);
		}

		// Token: 0x060006C4 RID: 1732 RVA: 0x000F30D8 File Offset: 0x000F12D8
		private void cmdRefresh_Click(object sender, EventArgs e)
		{
			try
			{
				string[] files = Directory.GetFiles(THU_VIEN_CHUNG.Laygiatrithamsohethong("ASTM_ORDERS_FOLDER", "\\\\192.168.1.254\\Orders", false));
				this.txtFileName.Init(files.ToList<string>());
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x04000D1C RID: 3356
		private DataTable dt = new DataTable();
	}
}
