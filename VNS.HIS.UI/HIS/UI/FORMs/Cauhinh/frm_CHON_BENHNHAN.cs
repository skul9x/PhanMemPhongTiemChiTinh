using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.GridEX;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.HIS.UI.Forms.Cauhinh
{
	// Token: 0x020000ED RID: 237
	public partial class frm_CHON_BENHNHAN : Form
	{
		// Token: 0x060016DF RID: 5855 RVA: 0x002D1208 File Offset: 0x002CF408
		public frm_CHON_BENHNHAN()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			base.Load += this.frm_CHON_BENHNHAN_Load;
			base.KeyDown += this.frm_CHON_BENHNHAN_KeyDown;
			this.grdPatientList.DoubleClick += this.grdPatientList_DoubleClick;
		}

		// Token: 0x060016E0 RID: 5856 RVA: 0x002D1284 File Offset: 0x002CF484
		private void grdPatientList_DoubleClick(object sender, EventArgs e)
		{
			if (Utility.isValidGrid(this.grdPatientList))
			{
				if (this.grdPatientList.CurrentRow != null && this.grdPatientList.CurrentRow.RowType == RowType.Record)
				{
					DataRow row = ((DataRowView)this.grdPatientList.CurrentRow.DataRow).Row;
					this.Patient_ID = row[KcbDanhsachBenhnhan.Columns.IdBenhnhan].ToString();
					this.mv_bCancel = false;
					base.Close();
				}
				else
				{
					Utility.ShowMsg("Bạn cần chọn một Bệnh nhân trên lưới dữ liệu trước khi nhấn Enter");
				}
			}
		}

		// Token: 0x060016E1 RID: 5857 RVA: 0x002D1320 File Offset: 0x002CF520
		private void frm_CHON_BENHNHAN_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Escape)
			{
				base.Close();
			}
			if (this.grdPatientList.RowCount > 0)
			{
				if (e.KeyCode == Keys.Return)
				{
					if (Utility.isValidGrid(this.grdPatientList))
					{
						if (this.grdPatientList.CurrentRow != null && this.grdPatientList.CurrentRow.RowType == RowType.Record)
						{
							DataRow row = ((DataRowView)this.grdPatientList.CurrentRow.DataRow).Row;
							this.Patient_ID = row[KcbDanhsachBenhnhan.Columns.IdBenhnhan].ToString();
							this.mv_bCancel = true;
							base.Close();
						}
						else
						{
							Utility.ShowMsg("Bạn cần chọn một Bệnh nhân trên lưới dữ liệu trước khi nhấn Enter");
						}
					}
				}
			}
		}

		// Token: 0x060016E2 RID: 5858 RVA: 0x002D13FF File Offset: 0x002CF5FF
		private void frm_CHON_BENHNHAN_Load(object sender, EventArgs e)
		{
			Utility.SetDataSourceForDataGridEx(this.grdPatientList, this.temdt, true, true, "", "");
		}

		// Token: 0x0400269C RID: 9884
		public DataTable temdt;

		// Token: 0x0400269D RID: 9885
		public bool mv_bCancel = false;

		// Token: 0x0400269E RID: 9886
		public string Patient_ID = "0";
	}
}
