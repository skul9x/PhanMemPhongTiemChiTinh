using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.UI.Dock;
using Janus.Windows.UI.Tab;
using VNS.HIS.DAL;
using VNS.HIS.NGHIEPVU.THUOC;
using VNS.Libs;

namespace VNS.HIS.UI.THUOC
{
	// Token: 0x0200008D RID: 141
	public partial class frm_DanhSachLoThuoc : Form
	{
		// Token: 0x060009D5 RID: 2517 RVA: 0x0013E8C8 File Offset: 0x0013CAC8
		public frm_DanhSachLoThuoc()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
		}

		// Token: 0x060009D6 RID: 2518 RVA: 0x0013E968 File Offset: 0x0013CB68
		private void cmdChoXacNhan_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.grdList.CurrentRow != null)
				{
					int id_ThuocKho = Utility.Int32Dbnull(this.grdList.GetValue(TThuockho.Columns.IdThuockho));
					int num = Utility.Int32Dbnull(this.grdList.GetValue(TThuockho.Columns.IdKho));
					int num2 = -1;
					new frm_ThuocChoXacNhan
					{
						id_ThuocKho = id_ThuocKho,
						id_kho = num,
						id_thuoc = num2
					}.ShowDialog();
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x060009D7 RID: 2519 RVA: 0x0013EA04 File Offset: 0x0013CC04
		private void cmdSave_Click(object sender, EventArgs e)
		{
			try
			{
				int num = Utility.Int32Dbnull(this.grdList.GetValue(TThuockho.Columns.IdThuockho), -1);
				if (num > 0)
				{
					string empty = string.Empty;
					ActionResult actionResult = new XuatThuoc().ThayTheLoThuoc_KeNgoaiTru(this.objPrescriptiond, this.objPrescriptiondetail, num, ref empty, base.Name);
					ActionResult actionResult2 = actionResult;
					if (actionResult2 != ActionResult.Success)
					{
						if (actionResult2 == ActionResult.PresIsConfirmed)
						{
							Utility.ShowMsg("Không có dữ liệu update", "Thông báo lỗi", MessageBoxIcon.Hand);
						}
					}
					else
					{
						Utility.ShowMsg("Chuyển thuốc thành công", "Thông báo", MessageBoxIcon.Asterisk);
						THU_VIEN_CHUNG.Log(base.Name, globalVariables.UserName, string.Format("Chuyển ID thuốc kho từ: {0}, sang ID thuốc kho :{1} , Tên thuốc :{2},  ID đơn thuốc : {3}, Mã lần khám: {4}", new object[]
						{
							this.id_thuockho,
							num,
							this.tenthuoc,
							this.objPrescriptiond.IdDonthuoc,
							this.objPrescriptiond.MaLuotkham
						}), action.Update, "UI");
						base.Close();
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x060009D8 RID: 2520 RVA: 0x0013EB50 File Offset: 0x0013CD50
		private void frm_DanhSachLoThuoc_Load(object sender, EventArgs e)
		{
			this.m_dtKhothuoc = SPs.ThuocLaythongtinTonkhoThuocthaythe(new int?(Utility.Int32Dbnull(this.id_kho, -1)), new int?(this.id_thuoc), new int?(this.id_thuockho), new decimal?(Utility.DecimaltoDbnull(this.dongia, -1)), new decimal?(Utility.DecimaltoDbnull(this.phuthu, -1)), new decimal?(Utility.DecimaltoDbnull(this.sl_ke, -1)), new int?(1), new int?(1)).GetDataSet().Tables[0];
			Utility.AddColumToDataTable(ref this.m_dtKhothuoc, "IsHetHan", typeof(int));
			Utility.SetDataSourceForDataGridEx(this.grdList, this.m_dtKhothuoc, true, true, "1=1", "");
		}

		// Token: 0x040011DD RID: 4573
		public double dongia = -1.0;

		// Token: 0x040011DE RID: 4574
		public int id_kho = -1;

		// Token: 0x040011DF RID: 4575
		public int id_thuoc = -1;

		// Token: 0x040011E0 RID: 4576
		public int id_thuockho = -1;

		// Token: 0x040011E1 RID: 4577
		public int iddonthuocct = -1;

		// Token: 0x040011E2 RID: 4578
		private DataTable m_dtDataKho = new DataTable();

		// Token: 0x040011E3 RID: 4579
		private DataTable m_dtKhothuoc = new DataTable();

		// Token: 0x040011E4 RID: 4580
		public KcbDonthuoc objPrescriptiond;

		// Token: 0x040011E5 RID: 4581
		public KcbDonthuocChitiet objPrescriptiondetail;

		// Token: 0x040011E6 RID: 4582
		public string patient_code = "-1";

		// Token: 0x040011E7 RID: 4583
		public double phuthu = -1.0;

		// Token: 0x040011E8 RID: 4584
		public double sl_ke = -1.0;

		// Token: 0x040011E9 RID: 4585
		public string tenthuoc = "";
	}
}
