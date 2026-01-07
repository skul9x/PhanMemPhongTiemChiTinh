using System;
using System.Data;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.HIS.BusRule.Classes
{
	// Token: 0x0200001D RID: 29
	public class KCB_PHIEUTHU
	{
		// Token: 0x060001EF RID: 495 RVA: 0x00023E44 File Offset: 0x00022044
		public void XuLyThongTinPhieu_DichVu(ref DataTable m_dtReportPhieuThu)
		{
			Utility.AddColumToDataTable(ref m_dtReportPhieuThu, "TONG_BN", typeof(decimal));
			Utility.AddColumToDataTable(ref m_dtReportPhieuThu, "PHU_THU", typeof(decimal));
			foreach (object obj in m_dtReportPhieuThu.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				dataRow["TotalSurcharge_Price"] = Utility.Int32Dbnull(dataRow[KcbThanhtoanChitiet.Columns.SoLuong], 0) * Utility.DecimaltoDbnull(dataRow[KcbThanhtoanChitiet.Columns.PhuThu], 0);
			}
			m_dtReportPhieuThu.AcceptChanges();
			foreach (object obj2 in m_dtReportPhieuThu.Rows)
			{
				DataRow dataRow = (DataRow)obj2;
				dataRow["TONG_BN"] = Utility.Int32Dbnull(dataRow[KcbThanhtoanChitiet.Columns.SoLuong], 0) * Utility.DecimaltoDbnull(dataRow[KcbThanhtoanChitiet.Columns.BnhanChitra], 0);
				dataRow["PHU_THU"] = Utility.Int32Dbnull(dataRow[KcbThanhtoanChitiet.Columns.SoLuong], 0) * Utility.DecimaltoDbnull(dataRow[KcbThanhtoanChitiet.Columns.PhuThu], 0);
			}
			m_dtReportPhieuThu.AcceptChanges();
		}

		// Token: 0x060001F0 RID: 496 RVA: 0x0002400C File Offset: 0x0002220C
		public DataTable GetDataInphieuDichvu(KcbThanhtoan objThanhtoan)
		{
			return SPs.KcbThanhtoanLaythongtinInphieuDichvu(new int?(Utility.Int32Dbnull(objThanhtoan.IdThanhtoan, -1)), objThanhtoan.MaLuotkham, new int?(Utility.Int32Dbnull(objThanhtoan.IdBenhnhan))).GetDataSet().Tables[0];
		}

		// Token: 0x060001F1 RID: 497 RVA: 0x0002406C File Offset: 0x0002226C
		public DataTable KYDONGGetDataInphieuDichvuAo(KcbThanhtoan objThanhtoan)
		{
			return SPs.KcbThanhtoanLaythongtinInphieuDichvu(new int?(Utility.Int32Dbnull(objThanhtoan.IdThanhtoan, -1)), objThanhtoan.MaLuotkham, new int?(Utility.Int32Dbnull(objThanhtoan.IdBenhnhan))).GetDataSet().Tables[0];
		}

		// Token: 0x060001F2 RID: 498 RVA: 0x000240CC File Offset: 0x000222CC
		public DataTable GetDataInphieuBH(KcbThanhtoan objThanhtoan, bool IsBH)
		{
			DataTable dataTable = SPs.BhytLaythongtinInphieubhyt(new int?(Utility.Int32Dbnull(objThanhtoan.IdThanhtoan, -1)), objThanhtoan.MaLuotkham, new int?(Utility.Int32Dbnull(objThanhtoan.IdBenhnhan))).GetDataSet().Tables[0];
			if (IsBH)
			{
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (dataRow[KcbThanhtoanChitiet.Columns.PhuThu].ToString() == "1")
					{
						dataRow.Delete();
					}
				}
				dataTable.AcceptChanges();
			}
			return dataTable;
		}

		// Token: 0x060001F3 RID: 499 RVA: 0x000241BC File Offset: 0x000223BC
		public DataTable GetDataInphieuBH(KcbThanhtoan objThanhtoan, bool IsBH, int KieuThanhToan)
		{
			DataTable dataTable = SPs.BhytLaythongtinInphieubhyt(new int?(Utility.Int32Dbnull(objThanhtoan.IdThanhtoan, -1)), objThanhtoan.MaLuotkham, new int?(Utility.Int32Dbnull(objThanhtoan.IdBenhnhan))).GetDataSet().Tables[0];
			if (IsBH)
			{
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (dataRow[KcbThanhtoanChitiet.Columns.PhuThu].ToString() == "1")
					{
						dataRow.Delete();
					}
				}
				dataTable.AcceptChanges();
			}
			return dataTable;
		}

		// Token: 0x060001F4 RID: 500 RVA: 0x000242AC File Offset: 0x000224AC
		public DataTable INPHIEUBH_CHOBENHNHAN(KcbThanhtoan objThanhtoan)
		{
			return SPs.BhytLaythongtinInphieubhytChobenhnhan(new int?(Utility.Int32Dbnull(objThanhtoan.IdThanhtoan, -1)), objThanhtoan.MaLuotkham, new int?(Utility.Int32Dbnull(objThanhtoan.IdBenhnhan))).GetDataSet().Tables[0];
		}
	}
}
