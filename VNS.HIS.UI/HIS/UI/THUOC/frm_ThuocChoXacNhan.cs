using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.UI;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.HIS.UI.THUOC
{
	// Token: 0x020000AD RID: 173
	public partial class frm_ThuocChoXacNhan : Form
	{
		// Token: 0x06000E26 RID: 3622 RVA: 0x001BF4C0 File Offset: 0x001BD6C0
		public frm_ThuocChoXacNhan()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			Utility.VisiableGridEx(this.grdList, "Id_ThuocKho", globalVariables.IsAdmin);
			this.cmdxoacho.Visible = Utility.Coquyen("thuoc_quyen_xoathuoccho");
		}

		// Token: 0x06000E27 RID: 3623 RVA: 0x001BF52C File Offset: 0x001BD72C
		private void frm_ThuocChoXacNhan_Load(object sender, EventArgs e)
		{
			this.m_dtChoXacNhan = SPs.ThuocLaydanhsachThuocchoxacnhan(new int?(this.id_ThuocKho), new int?(this.id_thuoc), new int?(this.id_kho)).GetDataSet().Tables[0];
			Utility.SetDataSourceForDataGridEx(this.grdList, this.m_dtChoXacNhan, true, true, "1=1", "");
		}

		// Token: 0x06000E28 RID: 3624 RVA: 0x001BF594 File Offset: 0x001BD794
		private void cmdthoat_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000E29 RID: 3625 RVA: 0x001BF5A0 File Offset: 0x001BD7A0
		private void cmdxoacho_Click(object sender, EventArgs e)
		{
			try
			{
				if (Utility.AcceptQuestion("Bạn có chắc chắn muốn xóa số lượng kê ảo này không?", "Thông báo", true))
				{
					foreach (GridEXRow gridEXRow in this.grdList.GetCheckedRows())
					{
						int num = Utility.Int32Dbnull(gridEXRow.Cells[TblKedonthuocTempt.Columns.IdThuoc].Value, -1);
						long num2 = Utility.Int64Dbnull(gridEXRow.Cells[TblKedonthuocTempt.Columns.IdChitietdonthuoc].Value, -1);
						long num3 = Utility.Int64Dbnull(gridEXRow.Cells[TblKedonthuocTempt.Columns.IdChitietdonthuoc].Value, -1);
						int num4 = Utility.Int32Dbnull(gridEXRow.Cells[TblKedonthuocTempt.Columns.LoaiPhieu].Value, -1);
						new Delete().From(TblKedonthuocTempt.Schema).Where(TblKedonthuocTempt.Columns.IdChitietdonthuoc).IsEqualTo(num2).And(TblKedonthuocTempt.Columns.LoaiPhieu).IsEqualTo(num4).Execute();
						gridEXRow.Delete();
						THU_VIEN_CHUNG.Log(base.Name, globalVariables.UserName, string.Format("Xóa chờ thuốc {0} của id phiếu chi tiết {1} - Loại phiếu {2}", num, num2, num4), action.Delete, "UI");
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x0400182D RID: 6189
		public int id_kho = -1;

		// Token: 0x0400182E RID: 6190
		public int id_ThuocKho = -1;

		// Token: 0x0400182F RID: 6191
		public int id_thuoc = -1;

		// Token: 0x04001830 RID: 6192
		public DataTable m_dtChoXacNhan;
	}
}
