using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX.EditControls;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.HIS.UI.Forms.HinhAnh
{
	// Token: 0x020000B5 RID: 181
	public partial class frm_KetLuan : Form
	{
		// Token: 0x06000EE1 RID: 3809 RVA: 0x001D1DD3 File Offset: 0x001CFFD3
		public frm_KetLuan()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
		}

		// Token: 0x06000EE2 RID: 3810 RVA: 0x001D1E05 File Offset: 0x001D0005
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000EE3 RID: 3811 RVA: 0x001D1E10 File Offset: 0x001D0010
		private void cmdNhapKetLuan_Click(object sender, EventArgs e)
		{
			int num = new Update(KcbChidinhclsChitiet.Schema).Set(KcbChidinhclsChitiet.Columns.NguoiThuchien).EqualTo(globalVariables.UserName).Set(KcbChidinhclsChitiet.Columns.IdBacsiThuchien).EqualTo(globalVariables.gv_intIDNhanvien).Set(KcbChidinhclsChitiet.Columns.NgayThuchien).EqualTo(globalVariables.SysDate).Where(KcbChidinhclsChitiet.Columns.IdChitietchidinh).IsEqualTo(this.AssignDetail_ID).Execute();
			if (num > 0)
			{
				DataRow[] array = this.P_dtDataTable.Select("AssignDetail_ID=" + this.AssignDetail_ID);
				if (array.GetLength(0) > 0)
				{
					array[0][KcbChidinhclsChitiet.Columns.NgayThuchien] = globalVariables.SysDate;
					array[0][KcbChidinhclsChitiet.Columns.NguoiThuchien] = globalVariables.UserName;
					array[0][KcbChidinhclsChitiet.Columns.IdBacsiThuchien] = globalVariables.gv_intIDNhanvien;
				}
				this.P_dtDataTable.AcceptChanges();
				Utility.ShowMsg("Bạn thực hiện thành công", "Thông báo");
			}
		}

		// Token: 0x06000EE4 RID: 3812 RVA: 0x001D1F34 File Offset: 0x001D0134
		private void frm_KetLuan_Load(object sender, EventArgs e)
		{
			KcbChidinhclsChitiet kcbChidinhclsChitiet = ReadOnlyRecord<KcbChidinhclsChitiet>.FetchByID(this.AssignDetail_ID);
			if (kcbChidinhclsChitiet != null)
			{
			}
		}

		// Token: 0x0400192C RID: 6444
		public int AssignDetail_ID = -1;

		// Token: 0x0400192D RID: 6445
		public DataTable P_dtDataTable = new DataTable();
	}
}
