using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using SubSonic;
using VNS.HIS.DAL;

namespace VNS.Libs
{
	// Token: 0x02000007 RID: 7
	public class CommonLoadDuoc
	{
		// Token: 0x06000048 RID: 72 RVA: 0x00002FD0 File Offset: 0x000011D0
		public static DataTable LAYTHONGTIN_KHOTHUOC_TATCA()
		{
			DataTable dataTable = new DataTable();
			SqlQuery sqlQuery = new Select().From(TDmucKho.Schema);
			if (!globalVariables.IsAdmin)
			{
				sqlQuery.Where(TDmucKho.Columns.IdKho).In(new object[]
				{
					new Select(new string[]
					{
						QheNhanvienKho.Columns.IdKho
					}).From(QheNhanvienKho.Schema).Where(QheNhanvienKho.Columns.IdNhanvien).IsEqualTo(globalVariables.gv_intIDNhanvien)
				});
			}
			sqlQuery.And(TDmucKho.Columns.KhoThuocVt).In(CommonLoadDuoc.lstKhoThuocVT);
			sqlQuery.OrderAsc(new string[]
			{
				TDmucKho.Columns.SttHthi
			});
			return sqlQuery.ExecuteDataSet().Tables[0];
		}

		// Token: 0x06000049 RID: 73 RVA: 0x000030A0 File Offset: 0x000012A0
		public static DataTable LAYTHONGTIN_KHOTHUOC_DOITUONG(string doiTuong)
		{
			DataTable dataTable = new DataTable();
			SqlQuery sqlQuery = new Select().From(TDmucKho.Schema);
			if (!globalVariables.IsAdmin)
			{
				sqlQuery.Where(TDmucKho.Columns.IdKho).In(new object[]
				{
					new Select(new string[]
					{
						QheNhanvienKho.Columns.IdKho
					}).From(QheNhanvienKho.Schema).Where(QheNhanvienKho.Columns.IdNhanvien).IsEqualTo(globalVariables.gv_intIDNhanvien)
				});
			}
			sqlQuery.And(TDmucKho.Columns.IdKho).In(new object[]
			{
				new Select(new string[]
				{
					QheDoituongKho.Columns.IdKho
				}).From(QheDoituongKho.Schema).Where(QheDoituongKho.Columns.MaDoituongKcb).IsEqualTo(doiTuong)
			});
			sqlQuery.And(TDmucKho.Columns.KhoThuocVt).In(CommonLoadDuoc.lstKhoThuoc);
			sqlQuery.And(TDmucKho.Columns.LaTuthuoc).IsEqualTo(0);
			sqlQuery.And(TDmucKho.Columns.LoaiKho).IsEqualTo(0);
			sqlQuery.OrderAsc(new string[]
			{
				TDmucKho.Columns.SttHthi
			});
			return sqlQuery.ExecuteDataSet().Tables[0];
		}

		// Token: 0x0600004A RID: 74 RVA: 0x000031F0 File Offset: 0x000013F0
		public static DataTable LAYTHONGTIN_KHOTHUOC_NOITRU()
		{
			DataTable dataTable = new DataTable();
			SqlQuery sqlQuery = new Select().From(TDmucKho.Schema);
			if (!globalVariables.IsAdmin)
			{
				sqlQuery.Where(TDmucKho.Columns.IdKho).In(new object[]
				{
					new Select(new string[]
					{
						QheNhanvienKho.Columns.IdKho
					}).From(QheNhanvienKho.Schema).Where(QheNhanvienKho.Columns.IdNhanvien).IsEqualTo(globalVariables.gv_intIDNhanvien)
				});
			}
			sqlQuery.And(TDmucKho.Columns.LaTuthuoc).IsEqualTo(0);
			sqlQuery.And(TDmucKho.Columns.LoaiBnhan).In(CommonLoadDuoc.lstKhoNoitru);
			sqlQuery.And(TDmucKho.Columns.KhoThuocVt).In(CommonLoadDuoc.lstKhoThuoc);
			sqlQuery.And(TDmucKho.Columns.LoaiKho).IsEqualTo(0);
			sqlQuery.OrderAsc(new string[]
			{
				TDmucKho.Columns.SttHthi
			});
			return sqlQuery.ExecuteDataSet().Tables[0];
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00003304 File Offset: 0x00001504
		public static DataTable LAYTHONGTIN_KHOTHUOC_NGOAITRU()
		{
			DataTable dataTable = new DataTable();
			SqlQuery sqlQuery = new Select().From(TDmucKho.Schema);
			if (!globalVariables.IsAdmin)
			{
				sqlQuery.Where(TDmucKho.Columns.IdKho).In(new object[]
				{
					new Select(new string[]
					{
						QheNhanvienKho.Columns.IdKho
					}).From(QheNhanvienKho.Schema).Where(QheNhanvienKho.Columns.IdNhanvien).IsEqualTo(globalVariables.gv_intIDNhanvien)
				});
			}
			sqlQuery.And(TDmucKho.Columns.KhoThuocVt).In(CommonLoadDuoc.lstKhoThuoc);
			sqlQuery.And(TDmucKho.Columns.LaTuthuoc).IsEqualTo(0).And(TDmucKho.Columns.LoaiBnhan).In(CommonLoadDuoc.lstKhoNgoaitru);
			sqlQuery.And(TDmucKho.Columns.LoaiKho).IsEqualTo(0);
			sqlQuery.OrderAsc(new string[]
			{
				TDmucKho.Columns.SttHthi
			});
			return sqlQuery.ExecuteDataSet().Tables[0];
		}

		// Token: 0x0600004C RID: 76 RVA: 0x00003418 File Offset: 0x00001618
		public static DataTable LAYTHONGTIN_KHOTHUOCVaTuThuoc()
		{
			DataTable dataTable = new DataTable();
			SqlQuery sqlQuery = new Select().From(TDmucKho.Schema);
			if (!globalVariables.IsAdmin)
			{
				sqlQuery.Where(TDmucKho.Columns.IdKho).In(new object[]
				{
					new Select(new string[]
					{
						QheNhanvienKho.Columns.IdKho
					}).From(QheNhanvienKho.Schema).Where(QheNhanvienKho.Columns.IdNhanvien).IsEqualTo(globalVariables.gv_intIDNhanvien)
				}).Or(TDmucKho.Columns.NguoiTao).IsEqualTo(globalVariables.UserName);
			}
			sqlQuery.And(TDmucKho.Columns.KhoThuocVt).In(CommonLoadDuoc.lstKhoThuocVT);
			sqlQuery.OrderAsc(new string[]
			{
				TDmucKho.Columns.SttHthi
			});
			return sqlQuery.ExecuteDataSet().Tables[0];
		}

		// Token: 0x0600004D RID: 77 RVA: 0x000034FC File Offset: 0x000016FC
		public static DataTable LAYTHONGTIN_KHOTHUOC(string loaikho)
		{
			DataTable dataTable = new DataTable();
			SqlQuery sqlQuery = new Select().From(TDmucKho.Schema);
			if (!globalVariables.IsAdmin)
			{
				sqlQuery.Where(TDmucKho.Columns.IdKho).In(new object[]
				{
					new Select(new string[]
					{
						QheNhanvienKho.Columns.IdKho
					}).From(QheNhanvienKho.Schema).Where(QheNhanvienKho.Columns.IdNhanvien).IsEqualTo(globalVariables.gv_intIDNhanvien)
				}).And(TDmucKho.Columns.LaTuthuoc).IsEqualTo(0);
			}
			if (sqlQuery.HasWhere)
			{
				sqlQuery.And(TDmucKho.Columns.KieuKho).IsEqualTo(loaikho);
			}
			else
			{
				sqlQuery.Where(TDmucKho.Columns.KieuKho).IsEqualTo(loaikho);
			}
			sqlQuery.And(TDmucKho.Columns.KhoThuocVt).In(CommonLoadDuoc.lstKhoThuoc);
			sqlQuery.And(TDmucKho.Columns.LoaiKho).IsEqualTo(0);
			sqlQuery.OrderAsc(new string[]
			{
				TDmucKho.Columns.SttHthi
			});
			return sqlQuery.ExecuteDataSet().Tables[0];
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00003630 File Offset: 0x00001830
		public static DataTable LAYTHONGTIN_QUAYTHUOC()
		{
			DataTable dataTable = new DataTable();
			SqlQuery sqlQuery = new Select().From(TDmucKho.Schema).Where(TDmucKho.Columns.LaQuaythuoc).IsEqualTo(1);
			if (!globalVariables.IsAdmin)
			{
				sqlQuery.And(TDmucKho.Columns.IdKho).In(new object[]
				{
					new Select(new string[]
					{
						QheNhanvienKho.Columns.IdKho
					}).From(QheNhanvienKho.Schema).Where(QheNhanvienKho.Columns.IdNhanvien).IsEqualTo(globalVariables.gv_intIDNhanvien)
				});
			}
			sqlQuery.And(TDmucKho.Columns.KhoThuocVt).In(CommonLoadDuoc.lstKhoThuoc);
			sqlQuery.And(TDmucKho.Columns.LoaiKho).IsEqualTo(0);
			sqlQuery.OrderAsc(new string[]
			{
				TDmucKho.Columns.SttHthi
			});
			return sqlQuery.ExecuteDataSet().Tables[0];
		}

		// Token: 0x0600004F RID: 79 RVA: 0x0000372C File Offset: 0x0000192C
		public static DataTable LAYTHONGTIN_KHOAO_THUOC()
		{
			DataTable result;
			try
			{
				DataTable dataTable = new DataTable();
				SqlQuery sqlQuery = new Select().From(TDmucKho.Schema);
				if (!globalVariables.IsAdmin)
				{
					sqlQuery.And(TDmucKho.Columns.IdKho).In(new object[]
					{
						new Select(new string[]
						{
							QheNhanvienKho.Columns.IdKho
						}).From(QheNhanvienKho.Schema).Where(QheNhanvienKho.Columns.IdNhanvien).IsEqualTo(globalVariables.gv_intIDNhanvien)
					});
				}
				sqlQuery.And(TDmucKho.Columns.KhoThuocVt).In(CommonLoadDuoc.lstKhoThuoc);
				sqlQuery.And(TDmucKho.Columns.LoaiKho).IsEqualTo(1);
				sqlQuery.OrderAsc(new string[]
				{
					TDmucKho.Columns.SttHthi
				});
				dataTable = sqlQuery.ExecuteDataSet().Tables[0];
				result = dataTable;
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
				result = null;
			}
			return result;
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00003844 File Offset: 0x00001A44
		public static DataTable LAYTHONGTIN_KHOAO_VT()
		{
			DataTable result;
			try
			{
				DataTable dataTable = new DataTable();
				SqlQuery sqlQuery = new Select().From(TDmucKho.Schema);
				if (!globalVariables.IsAdmin)
				{
					sqlQuery.And(TDmucKho.Columns.IdKho).In(new object[]
					{
						new Select(new string[]
						{
							QheNhanvienKho.Columns.IdKho
						}).From(QheNhanvienKho.Schema).Where(QheNhanvienKho.Columns.IdNhanvien).IsEqualTo(globalVariables.gv_intIDNhanvien)
					});
				}
				sqlQuery.And(TDmucKho.Columns.KhoThuocVt).In(CommonLoadDuoc.lstKhoVT);
				sqlQuery.And(TDmucKho.Columns.LoaiKho).IsEqualTo(1);
				sqlQuery.OrderAsc(new string[]
				{
					TDmucKho.Columns.SttHthi
				});
				dataTable = sqlQuery.ExecuteDataSet().Tables[0];
				result = dataTable;
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
				result = null;
			}
			return result;
		}

		// Token: 0x06000051 RID: 81 RVA: 0x0000395C File Offset: 0x00001B5C
		public static DataTable LAYTHONGTIN_KHOTHUOC_CHAN()
		{
			DataTable dataTable = new DataTable();
			SqlQuery sqlQuery = new Select().From(TDmucKho.Schema);
			if (!globalVariables.IsAdmin)
			{
				sqlQuery.Where(TDmucKho.Columns.IdKho).In(new object[]
				{
					new Select(new string[]
					{
						QheNhanvienKho.Columns.IdKho
					}).From(QheNhanvienKho.Schema).Where(QheNhanvienKho.Columns.IdNhanvien).IsEqualTo(globalVariables.gv_intIDNhanvien)
				}).Or(TDmucKho.Columns.NguoiTao).IsEqualTo(globalVariables.UserName);
			}
			if (sqlQuery.HasWhere)
			{
				sqlQuery.And(TDmucKho.Columns.KieuKho).In(CommonLoadDuoc.lstKhochan);
			}
			else
			{
				sqlQuery.Where(TDmucKho.Columns.KieuKho).In(CommonLoadDuoc.lstKhochan);
			}
			sqlQuery.And(TDmucKho.Columns.KhoThuocVt).In(CommonLoadDuoc.lstKhoThuoc);
			sqlQuery.And(TDmucKho.Columns.LaTuthuoc).IsEqualTo(0);
			sqlQuery.And(TDmucKho.Columns.LoaiKho).IsEqualTo(0);
			sqlQuery.OrderAsc(new string[]
			{
				TDmucKho.Columns.SttHthi
			});
			return sqlQuery.ExecuteDataSet().Tables[0];
		}

		// Token: 0x06000052 RID: 82 RVA: 0x00003AAC File Offset: 0x00001CAC
		public static DataTable LAYTHONGTIN_KHOTHUOC_LE()
		{
			DataTable dataTable = new DataTable();
			SqlQuery sqlQuery = new Select().From(TDmucKho.Schema);
			if (!globalVariables.IsAdmin)
			{
				sqlQuery.Where(TDmucKho.Columns.IdKho).In(new object[]
				{
					new Select(new string[]
					{
						QheNhanvienKho.Columns.IdKho
					}).From(QheNhanvienKho.Schema).Where(QheNhanvienKho.Columns.IdNhanvien).IsEqualTo(globalVariables.gv_intIDNhanvien)
				}).Or(TDmucKho.Columns.NguoiTao).IsEqualTo(globalVariables.UserName);
			}
			if (sqlQuery.HasWhere)
			{
				sqlQuery.And(TDmucKho.Columns.KieuKho).In(CommonLoadDuoc.lstKhole);
			}
			else
			{
				sqlQuery.Where(TDmucKho.Columns.KieuKho).In(CommonLoadDuoc.lstKhole);
			}
			sqlQuery.And(TDmucKho.Columns.KhoThuocVt).In(CommonLoadDuoc.lstKhoThuoc);
			sqlQuery.And(TDmucKho.Columns.LaTuthuoc).IsEqualTo(0);
			sqlQuery.And(TDmucKho.Columns.LoaiKho).IsEqualTo(0);
			sqlQuery.OrderAsc(new string[]
			{
				TDmucKho.Columns.SttHthi
			});
			return sqlQuery.ExecuteDataSet().Tables[0];
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00003BFC File Offset: 0x00001DFC
		public static DataTable LAYTHONGTIN_KHOTHUOC_LE_ALL()
		{
			DataTable dataTable = new DataTable();
			SqlQuery sqlQuery = new Select().From(TDmucKho.Schema);
			if (!globalVariables.IsAdmin)
			{
				sqlQuery.Where(TDmucKho.Columns.IdKho).In(new object[]
				{
					new Select(new string[]
					{
						QheNhanvienKho.Columns.IdKho
					}).From(QheNhanvienKho.Schema).Where(QheNhanvienKho.Columns.IdNhanvien).IsEqualTo(globalVariables.gv_intIDNhanvien)
				}).Or(TDmucKho.Columns.NguoiTao).IsEqualTo(globalVariables.UserName);
			}
			if (sqlQuery.HasWhere)
			{
				sqlQuery.And(TDmucKho.Columns.KieuKho).In(CommonLoadDuoc.lstKhole);
			}
			else
			{
				sqlQuery.Where(TDmucKho.Columns.KieuKho).In(CommonLoadDuoc.lstKhole);
			}
			sqlQuery.And(TDmucKho.Columns.KhoThuocVt).In(CommonLoadDuoc.lstKhoThuoc);
			sqlQuery.And(TDmucKho.Columns.LaTuthuoc).IsEqualTo(0);
			sqlQuery.OrderAsc(new string[]
			{
				TDmucKho.Columns.SttHthi
			});
			return sqlQuery.ExecuteDataSet().Tables[0];
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00003D34 File Offset: 0x00001F34
		public static DataTable LAYTHONGTIN_KHOTHUOC_AO()
		{
			DataTable dataTable = new DataTable();
			SqlQuery sqlQuery = new Select().From(TDmucKho.Schema);
			if (!globalVariables.IsAdmin)
			{
				sqlQuery.Where(TDmucKho.Columns.IdKho).In(new object[]
				{
					new Select(new string[]
					{
						QheNhanvienKho.Columns.IdKho
					}).From(QheNhanvienKho.Schema).Where(QheNhanvienKho.Columns.IdNhanvien).IsEqualTo(globalVariables.gv_intIDNhanvien)
				});
			}
			if (sqlQuery.HasWhere)
			{
				sqlQuery.And(TDmucKho.Columns.KhoThuocVt).In(CommonLoadDuoc.lstKhoThuoc);
			}
			else
			{
				sqlQuery.Where(TDmucKho.Columns.KhoThuocVt).In(CommonLoadDuoc.lstKhoThuoc);
			}
			sqlQuery.And(TDmucKho.Columns.LaTuthuoc).IsEqualTo(0);
			sqlQuery.And(TDmucKho.Columns.LoaiKho).IsEqualTo(1);
			sqlQuery.And(TDmucKho.Columns.LoaiBnhan).In(CommonLoadDuoc.lstKhoNgoaitru);
			sqlQuery.OrderAsc(new string[]
			{
				TDmucKho.Columns.SttHthi
			});
			return sqlQuery.ExecuteDataSet().Tables[0];
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00003E70 File Offset: 0x00002070
		public static DataTable LAYTHONGTIN_TUTRUC_AO()
		{
			DataTable dataTable = new DataTable();
			SqlQuery sqlQuery = new Select().From(TDmucKho.Schema);
			if (!globalVariables.IsAdmin)
			{
				sqlQuery.Where(TDmucKho.Columns.IdKho).In(new object[]
				{
					new Select(new string[]
					{
						QheNhanvienKho.Columns.IdKho
					}).From(QheNhanvienKho.Schema).Where(QheNhanvienKho.Columns.IdNhanvien).IsEqualTo(globalVariables.gv_intIDNhanvien)
				});
			}
			if (sqlQuery.HasWhere)
			{
				sqlQuery.And(TDmucKho.Columns.KhoThuocVt).In(CommonLoadDuoc.lstKhoThuoc);
			}
			else
			{
				sqlQuery.Where(TDmucKho.Columns.KhoThuocVt).In(CommonLoadDuoc.lstKhoThuoc);
			}
			sqlQuery.And(TDmucKho.Columns.LaTuthuoc).IsEqualTo(1);
			sqlQuery.And(TDmucKho.Columns.LoaiKho).IsEqualTo(1);
			sqlQuery.And(TDmucKho.Columns.LoaiBnhan).In(CommonLoadDuoc.lstKhoNoitru);
			sqlQuery.OrderAsc(new string[]
			{
				TDmucKho.Columns.SttHthi
			});
			return sqlQuery.ExecuteDataSet().Tables[0];
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00003FAC File Offset: 0x000021AC
		public static DataTable LAYTHONGTIN_KHOTHUOCLE_TUTRUC(string KIEU_THUOC_VT)
		{
			DataTable dataTable = new DataTable();
			SqlQuery sqlQuery = new Select().From(TDmucKho.Schema);
			if (!globalVariables.IsAdmin)
			{
				sqlQuery.Where(TDmucKho.Columns.IdKho).In(new object[]
				{
					new Select(new string[]
					{
						QheNhanvienKho.Columns.IdKho
					}).From(QheNhanvienKho.Schema).Where(QheNhanvienKho.Columns.IdNhanvien).IsEqualTo(globalVariables.gv_intIDNhanvien)
				});
			}
			if (sqlQuery.HasWhere)
			{
				sqlQuery.And(TDmucKho.Columns.KieuKho).In(CommonLoadDuoc.lstKhole);
			}
			else
			{
				sqlQuery.Where(TDmucKho.Columns.KieuKho).In(CommonLoadDuoc.lstKhole);
			}
			sqlQuery.And(TDmucKho.Columns.KhoThuocVt).In(CommonLoadDuoc.lstKhoThuoc);
			sqlQuery.And(TDmucKho.Columns.LoaiKho).IsEqualTo(0);
			sqlQuery.OrderAsc(new string[]
			{
				TDmucKho.Columns.SttHthi
			});
			return sqlQuery.ExecuteDataSet().Tables[0];
		}

		// Token: 0x06000057 RID: 87 RVA: 0x000040D0 File Offset: 0x000022D0
		public static DataTable LAYTHONGTIN_KHOVATTU_TATCA()
		{
			DataTable dataTable = new DataTable();
			SqlQuery sqlQuery = new Select().From(TDmucKho.Schema);
			if (!globalVariables.IsAdmin)
			{
				sqlQuery.Where(TDmucKho.Columns.IdKho).In(new object[]
				{
					new Select(new string[]
					{
						QheNhanvienKho.Columns.IdKho
					}).From(QheNhanvienKho.Schema).Where(QheNhanvienKho.Columns.IdNhanvien).IsEqualTo(globalVariables.gv_intIDNhanvien)
				});
			}
			if (sqlQuery.HasWhere)
			{
				sqlQuery.And(TDmucKho.Columns.KhoThuocVt).In(CommonLoadDuoc.lstKhoVT);
			}
			else
			{
				sqlQuery.Where(TDmucKho.Columns.KhoThuocVt).In(CommonLoadDuoc.lstKhoVT);
			}
			sqlQuery.And(TDmucKho.Columns.LoaiKho).IsEqualTo(0);
			sqlQuery.OrderAsc(new string[]
			{
				TDmucKho.Columns.SttHthi
			});
			return sqlQuery.ExecuteDataSet().Tables[0];
		}

		// Token: 0x06000058 RID: 88 RVA: 0x000041E0 File Offset: 0x000023E0
		public static DataTable LAYTHONGTIN_KHOVATTU_CHAN()
		{
			DataTable dataTable = new DataTable();
			SqlQuery sqlQuery = new Select().From(TDmucKho.Schema);
			if (!globalVariables.IsAdmin)
			{
				sqlQuery.Where(TDmucKho.Columns.IdKho).In(new object[]
				{
					new Select(new string[]
					{
						QheNhanvienKho.Columns.IdKho
					}).From(QheNhanvienKho.Schema).Where(QheNhanvienKho.Columns.IdNhanvien).IsEqualTo(globalVariables.gv_intIDNhanvien)
				});
			}
			if (sqlQuery.HasWhere)
			{
				sqlQuery.And(TDmucKho.Columns.KhoThuocVt).In(CommonLoadDuoc.lstKhoVT);
			}
			else
			{
				sqlQuery.Where(TDmucKho.Columns.KhoThuocVt).In(CommonLoadDuoc.lstKhoVT);
			}
			sqlQuery.And(TDmucKho.Columns.KieuKho).In(CommonLoadDuoc.lstKhochan);
			sqlQuery.And(TDmucKho.Columns.LoaiKho).IsEqualTo(0);
			sqlQuery.OrderAsc(new string[]
			{
				TDmucKho.Columns.SttHthi
			});
			return sqlQuery.ExecuteDataSet().Tables[0];
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00004304 File Offset: 0x00002504
		public static DataTable LAYTHONGTIN_KHOVATTU_LE(List<string> lstLoaiBN)
		{
			DataTable dataTable = new DataTable();
			SqlQuery sqlQuery = new Select().From(TDmucKho.Schema);
			if (!globalVariables.IsAdmin)
			{
				sqlQuery.Where(TDmucKho.Columns.IdKho).In(new object[]
				{
					new Select(new string[]
					{
						QheNhanvienKho.Columns.IdKho
					}).From(QheNhanvienKho.Schema).Where(QheNhanvienKho.Columns.IdNhanvien).IsEqualTo(globalVariables.gv_intIDNhanvien)
				});
			}
			if (sqlQuery.HasWhere)
			{
				sqlQuery.And(TDmucKho.Columns.KhoThuocVt).In(CommonLoadDuoc.lstKhoVT);
			}
			else
			{
				sqlQuery.Where(TDmucKho.Columns.KhoThuocVt).In(CommonLoadDuoc.lstKhoVT);
			}
			sqlQuery.And(TDmucKho.Columns.KieuKho).In(CommonLoadDuoc.lstKhole);
			sqlQuery.And(TDmucKho.Columns.LoaiBnhan).In(lstLoaiBN);
			sqlQuery.And(TDmucKho.Columns.LaTuthuoc).IsEqualTo(0);
			sqlQuery.And(TDmucKho.Columns.LoaiKho).IsEqualTo(0);
			sqlQuery.OrderAsc(new string[]
			{
				TDmucKho.Columns.SttHthi
			});
			return sqlQuery.ExecuteDataSet().Tables[0];
		}

		// Token: 0x0600005A RID: 90 RVA: 0x00004454 File Offset: 0x00002654
		public static DataTable LAYTHONGTIN_KHOVATTU_LE_TUTRUC()
		{
			DataTable dataTable = new DataTable();
			SqlQuery sqlQuery = new Select().From(TDmucKho.Schema);
			if (!globalVariables.IsAdmin)
			{
				sqlQuery.Where(TDmucKho.Columns.IdKho).In(new object[]
				{
					new Select(new string[]
					{
						QheNhanvienKho.Columns.IdKho
					}).From(QheNhanvienKho.Schema).Where(QheNhanvienKho.Columns.IdNhanvien).IsEqualTo(globalVariables.gv_intIDNhanvien)
				});
			}
			if (sqlQuery.HasWhere)
			{
				sqlQuery.And(TDmucKho.Columns.KhoThuocVt).In(CommonLoadDuoc.lstKhoVT);
			}
			else
			{
				sqlQuery.Where(TDmucKho.Columns.KhoThuocVt).In(CommonLoadDuoc.lstKhoVT);
			}
			sqlQuery.And(TDmucKho.Columns.KieuKho).In(CommonLoadDuoc.lstKhole);
			sqlQuery.OrderAsc(new string[]
			{
				TDmucKho.Columns.SttHthi
			});
			return sqlQuery.ExecuteDataSet().Tables[0];
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00004564 File Offset: 0x00002764
		public static DataTable LAYTHONGTIN_KHOTHUOC_TOANBO_LE()
		{
			DataTable dataTable = new DataTable();
			SqlQuery sqlQuery = new Select().From(TDmucKho.Schema);
			sqlQuery.Where(TDmucKho.Columns.KieuKho).In(CommonLoadDuoc.lstKhole);
			sqlQuery.And(TDmucKho.Columns.LaTuthuoc).IsEqualTo(0);
			sqlQuery.And(TDmucKho.Columns.LoaiKho).IsEqualTo(0);
			sqlQuery.And(TDmucKho.Columns.KhoThuocVt).In(CommonLoadDuoc.lstKhoThuoc);
			sqlQuery.OrderAsc(new string[]
			{
				TDmucKho.Columns.SttHthi
			});
			return sqlQuery.ExecuteDataSet().Tables[0];
		}

		// Token: 0x0600005C RID: 92 RVA: 0x00004610 File Offset: 0x00002810
		public static DataTable LAYTHONGTIN_KHOTHUOC_LE_NGOAI_TRU_KEDON(string MA_DTUONG)
		{
			DataTable dataTable = new DataTable();
			SqlQuery sqlQuery = new Select().From(TDmucKho.Schema);
			if (!globalVariables.IsAdmin)
			{
				sqlQuery.Where(TDmucKho.Columns.IdKho).In(new object[]
				{
					new Select(new string[]
					{
						QheNhanvienKho.Columns.IdKho
					}).From(QheNhanvienKho.Schema).Where(QheNhanvienKho.Columns.IdNhanvien).IsEqualTo(globalVariables.gv_intIDNhanvien)
				});
			}
			if (sqlQuery.HasWhere)
			{
				sqlQuery.And(TDmucKho.Columns.KieuKho).In(CommonLoadDuoc.lstKhole);
			}
			else
			{
				sqlQuery.Where(TDmucKho.Columns.KieuKho).In(CommonLoadDuoc.lstKhole);
			}
			if (MA_DTUONG.Trim().ToUpper() != "ALL")
			{
				sqlQuery.And(TDmucKho.Columns.IdKho).In(new object[]
				{
					new Select(new TableSchema.TableColumn[]
					{
						QheDoituongKho.IdKhoColumn
					}).From(QheDoituongKho.Schema).Where(QheDoituongKho.MaDoituongKcbColumn).IsEqualTo(MA_DTUONG)
				});
			}
			sqlQuery.And(TDmucKho.Columns.KhoThuocVt).In(CommonLoadDuoc.lstKhoThuoc);
			sqlQuery.And(TDmucKho.Columns.LaTuthuoc).IsEqualTo(0).And(TDmucKho.Columns.LoaiBnhan).In(CommonLoadDuoc.lstKhoNgoaitru);
			sqlQuery.And(TDmucKho.Columns.LoaiKho).IsEqualTo(0);
			sqlQuery.OrderAsc(new string[]
			{
				TDmucKho.Columns.SttHthi
			});
			return sqlQuery.ExecuteDataSet().Tables[0];
		}

		// Token: 0x0600005D RID: 93 RVA: 0x000047D0 File Offset: 0x000029D0
		public static DataTable LAYTHONGTIN_TUTHUOC()
		{
			DataTable dataTable = new DataTable();
			SqlQuery sqlQuery = new Select().From(TDmucKho.Schema);
			if (!globalVariables.IsAdmin)
			{
				sqlQuery.Where(TDmucKho.Columns.IdKho).In(new object[]
				{
					new Select(new string[]
					{
						QheNhanvienKho.Columns.IdKho
					}).From(QheNhanvienKho.Schema).Where(QheNhanvienKho.Columns.IdNhanvien).IsEqualTo(globalVariables.gv_intIDNhanvien)
				});
			}
			if (sqlQuery.HasWhere)
			{
				sqlQuery.And(TDmucKho.Columns.KieuKho).In(CommonLoadDuoc.lstKhole);
			}
			else
			{
				sqlQuery.Where(TDmucKho.Columns.KieuKho).In(CommonLoadDuoc.lstKhole);
			}
			sqlQuery.And(TDmucKho.Columns.KhoThuocVt).In(CommonLoadDuoc.lstKhoThuoc);
			sqlQuery.And(TDmucKho.Columns.LaTuthuoc).IsEqualTo(1);
			sqlQuery.And(TDmucKho.Columns.LoaiKho).IsEqualTo(0);
			sqlQuery.OrderAsc(new string[]
			{
				TDmucKho.Columns.SttHthi
			});
			return sqlQuery.ExecuteDataSet().Tables[0];
		}

		// Token: 0x0600005E RID: 94 RVA: 0x0000490C File Offset: 0x00002B0C
		public static DataTable LAYTHONGTIN_TUTHUOC_KHOA(int ID_KHOA)
		{
			DataTable dataTable = new DataTable();
			SqlQuery sqlQuery = new Select().From(TDmucKho.Schema);
			if (!globalVariables.IsAdmin)
			{
				sqlQuery.Where(TDmucKho.Columns.IdKho).In(new object[]
				{
					new Select(new string[]
					{
						QheNhanvienKho.Columns.IdKho
					}).From(QheNhanvienKho.Schema).Where(QheNhanvienKho.Columns.IdNhanvien).IsEqualTo(globalVariables.gv_intIDNhanvien)
				});
			}
			if (sqlQuery.HasWhere)
			{
				sqlQuery.And(TDmucKho.Columns.KieuKho).In(CommonLoadDuoc.lstKhole);
			}
			else
			{
				sqlQuery.Where(TDmucKho.Columns.KieuKho).In(CommonLoadDuoc.lstKhole);
			}
			sqlQuery.And(TDmucKho.Columns.KhoThuocVt).In(CommonLoadDuoc.lstKhoThuoc);
			sqlQuery.And(TDmucKho.Columns.LaTuthuoc).IsEqualTo(1);
			sqlQuery.And(TDmucKho.Columns.LoaiKho).IsEqualTo(0);
			sqlQuery.And(TDmucKho.Columns.IdKhoaphong).IsEqualTo(ID_KHOA);
			sqlQuery.OrderAsc(new string[]
			{
				TDmucKho.Columns.SttHthi
			});
			return sqlQuery.ExecuteDataSet().Tables[0];
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00004A60 File Offset: 0x00002C60
		public static DataTable LAYTHONGTIN_KHOTHUOC_LE_NOITRU()
		{
			DataTable dataTable = new DataTable();
			SqlQuery sqlQuery = new Select().From(TDmucKho.Schema);
			if (!globalVariables.IsAdmin)
			{
				sqlQuery.Where(TDmucKho.Columns.IdKho).In(new object[]
				{
					new Select(new string[]
					{
						QheNhanvienKho.Columns.IdKho
					}).From(QheNhanvienKho.Schema).Where(QheNhanvienKho.Columns.IdNhanvien).IsEqualTo(globalVariables.gv_intIDNhanvien)
				});
			}
			if (sqlQuery.HasWhere)
			{
				sqlQuery.And(TDmucKho.Columns.KieuKho).In(CommonLoadDuoc.lstKhole);
			}
			else
			{
				sqlQuery.Where(TDmucKho.Columns.KieuKho).In(CommonLoadDuoc.lstKhole);
			}
			sqlQuery.And(TDmucKho.Columns.LaTuthuoc).IsEqualTo(0).And(TDmucKho.Columns.LoaiBnhan).In(CommonLoadDuoc.lstKhoNoitru);
			sqlQuery.And(TDmucKho.Columns.LoaiKho).IsEqualTo(0);
			sqlQuery.And(TDmucKho.Columns.KhoThuocVt).In(CommonLoadDuoc.lstKhoThuoc);
			sqlQuery.OrderAsc(new string[]
			{
				TDmucKho.Columns.SttHthi
			});
			return sqlQuery.ExecuteDataSet().Tables[0];
		}

		// Token: 0x06000060 RID: 96 RVA: 0x00004BB0 File Offset: 0x00002DB0
		public static DataTable LAYTHONGTIN_KHOTHUOC_LE_TUTRUC_NOITRU()
		{
			DataTable dataTable = new DataTable();
			SqlQuery sqlQuery = new Select().From(TDmucKho.Schema);
			if (!globalVariables.IsAdmin)
			{
				sqlQuery.Where(TDmucKho.Columns.IdKho).In(new object[]
				{
					new Select(new string[]
					{
						QheNhanvienKho.Columns.IdKho
					}).From(QheNhanvienKho.Schema).Where(QheNhanvienKho.Columns.IdNhanvien).IsEqualTo(globalVariables.gv_intIDNhanvien)
				});
			}
			if (sqlQuery.HasWhere)
			{
				sqlQuery.And(TDmucKho.Columns.KieuKho).In(CommonLoadDuoc.lstKhole);
			}
			else
			{
				sqlQuery.Where(TDmucKho.Columns.KieuKho).In(CommonLoadDuoc.lstKhole);
			}
			sqlQuery.And(TDmucKho.Columns.LoaiBnhan).In(CommonLoadDuoc.lstKhoNoitru);
			sqlQuery.And(TDmucKho.Columns.KhoThuocVt).In(CommonLoadDuoc.lstKhoThuoc);
			sqlQuery.And(TDmucKho.Columns.LoaiKho).IsEqualTo(0);
			sqlQuery.OrderAsc(new string[]
			{
				TDmucKho.Columns.SttHthi
			});
			return sqlQuery.ExecuteDataSet().Tables[0];
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00004CEC File Offset: 0x00002EEC
		public static DataTable LAYTHONGTIN_KHOTHUOC_TUTHUOC_NOITRU_THEOKHOA(int ID_KHOA)
		{
			DataTable dataTable = new DataTable();
			SqlQuery sqlQuery = new Select().From(TDmucKho.Schema);
			if (!globalVariables.IsAdmin)
			{
				sqlQuery.Where(TDmucKho.Columns.IdKho).In(new object[]
				{
					new Select(new string[]
					{
						QheNhanvienKho.Columns.IdKho
					}).From(QheNhanvienKho.Schema).Where(QheNhanvienKho.Columns.IdNhanvien).IsEqualTo(globalVariables.gv_intIDNhanvien)
				});
			}
			if (sqlQuery.HasWhere)
			{
				sqlQuery.And(TDmucKho.Columns.KieuKho).In(CommonLoadDuoc.lstKhole);
			}
			else
			{
				sqlQuery.Where(TDmucKho.Columns.KieuKho).In(CommonLoadDuoc.lstKhole);
			}
			sqlQuery.And(TDmucKho.Columns.LaTuthuoc).IsEqualTo(0).And(TDmucKho.Columns.LoaiBnhan).In(CommonLoadDuoc.lstKhoNoitru);
			sqlQuery.And(TDmucKho.Columns.KhoThuocVt).In(CommonLoadDuoc.lstKhoThuocVT);
			sqlQuery.And(TDmucKho.Columns.LoaiKho).IsEqualTo(0);
			sqlQuery.OrderAsc(new string[]
			{
				TDmucKho.Columns.SttHthi
			});
			dataTable = sqlQuery.ExecuteDataSet().Tables[0];
			DataTable dataTable2 = CommonLoadDuoc.LAYTHONGTIN_TUTHUOC_KHOA(ID_KHOA);
			if (dataTable2 != null)
			{
				foreach (object obj in dataTable2.Rows)
				{
					DataRow row = (DataRow)obj;
					dataTable.ImportRow(row);
				}
			}
			return dataTable;
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00004EB8 File Offset: 0x000030B8
		public static DataTable LAYTHONGTIN_KHOTHUOC_VATTU_NOITRU_THEOKHOA(int ID_KHOA)
		{
			DataTable dataTable = new DataTable();
			SqlQuery sqlQuery = new Select().From(TDmucKho.Schema);
			if (!globalVariables.IsAdmin)
			{
				sqlQuery.Where(TDmucKho.Columns.IdKho).In(new object[]
				{
					new Select(new string[]
					{
						QheNhanvienKho.Columns.IdKho
					}).From(QheNhanvienKho.Schema).Where(QheNhanvienKho.Columns.IdNhanvien).IsEqualTo(globalVariables.gv_intIDNhanvien)
				});
			}
			if (sqlQuery.HasWhere)
			{
				sqlQuery.And(TDmucKho.Columns.KieuKho).In(CommonLoadDuoc.lstKhole);
			}
			else
			{
				sqlQuery.Where(TDmucKho.Columns.KieuKho).In(CommonLoadDuoc.lstKhole);
			}
			sqlQuery.And(TDmucKho.Columns.LaTuthuoc).IsEqualTo(0).And(TDmucKho.Columns.LoaiBnhan).In(CommonLoadDuoc.lstKhoNoitru);
			sqlQuery.And(TDmucKho.Columns.KhoThuocVt).In(CommonLoadDuoc.lstKhoThuocVT);
			sqlQuery.And(TDmucKho.Columns.LoaiKho).IsEqualTo(0);
			sqlQuery.OrderAsc(new string[]
			{
				TDmucKho.Columns.SttHthi
			});
			dataTable = sqlQuery.ExecuteDataSet().Tables[0];
			DataTable dataTable2 = CommonLoadDuoc.LAYTHONGTIN_VATTU_KHOA(ID_KHOA);
			if (dataTable2 != null)
			{
				foreach (object obj in dataTable2.Rows)
				{
					DataRow row = (DataRow)obj;
					dataTable.ImportRow(row);
				}
			}
			return dataTable;
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00005084 File Offset: 0x00003284
		public static DataTable LAYTHONGTIN_VATTU_KHOA(int ID_KHOA)
		{
			DataTable dataTable = new DataTable();
			SqlQuery sqlQuery = new Select().From(TDmucKho.Schema);
			if (!globalVariables.IsAdmin)
			{
				sqlQuery.Where(TDmucKho.Columns.IdKho).In(new object[]
				{
					new Select(new string[]
					{
						QheNhanvienKho.Columns.IdKho
					}).From(QheNhanvienKho.Schema).Where(QheNhanvienKho.Columns.IdNhanvien).IsEqualTo(globalVariables.gv_intIDNhanvien)
				});
			}
			if (sqlQuery.HasWhere)
			{
				sqlQuery.And(TDmucKho.Columns.KhoThuocVt).In(CommonLoadDuoc.lstKhoVT);
			}
			else
			{
				sqlQuery.Where(TDmucKho.Columns.KhoThuocVt).In(CommonLoadDuoc.lstKhoVT);
			}
			sqlQuery.And(TDmucKho.Columns.KieuKho).In(CommonLoadDuoc.lstKhole);
			sqlQuery.And(TDmucKho.Columns.LoaiKho).IsEqualTo(0);
			sqlQuery.And(TDmucKho.Columns.IdKhoaphong).IsEqualTo(ID_KHOA);
			sqlQuery.OrderAsc(new string[]
			{
				TDmucKho.Columns.SttHthi
			});
			return sqlQuery.ExecuteDataSet().Tables[0];
		}

		// Token: 0x06000064 RID: 100 RVA: 0x000051C0 File Offset: 0x000033C0
		public static DataTable LAYTHONGTIN_KHOTHUOC_NOITRU_THEOKHOA(int ID_KHOA)
		{
			DataTable dataTable = new DataTable();
			SqlQuery sqlQuery = new Select().From(TDmucKho.Schema);
			if (!globalVariables.IsAdmin)
			{
				sqlQuery.Where(TDmucKho.Columns.IdKho).In(new object[]
				{
					new Select(new string[]
					{
						QheNhanvienKho.Columns.IdKho
					}).From(QheNhanvienKho.Schema).Where(QheNhanvienKho.Columns.IdNhanvien).IsEqualTo(globalVariables.gv_intIDNhanvien)
				});
			}
			if (sqlQuery.HasWhere)
			{
				sqlQuery.And(TDmucKho.Columns.KieuKho).In(CommonLoadDuoc.lstKhole);
			}
			else
			{
				sqlQuery.Where(TDmucKho.Columns.KieuKho).In(CommonLoadDuoc.lstKhole);
			}
			sqlQuery.And(TDmucKho.Columns.LaTuthuoc).IsEqualTo(0).And(TDmucKho.Columns.LoaiBnhan).In(CommonLoadDuoc.lstKhoNoitru);
			sqlQuery.And(TDmucKho.Columns.KhoThuocVt).In(CommonLoadDuoc.lstKhoThuoc);
			sqlQuery.And(TDmucKho.Columns.LoaiKho).IsEqualTo(0);
			sqlQuery.OrderAsc(new string[]
			{
				TDmucKho.Columns.SttHthi
			});
			return sqlQuery.ExecuteDataSet().Tables[0];
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00005310 File Offset: 0x00003510
		public static DataTable LAYTHONGTIN_KHOTHUOC_LE_NGOAITRU()
		{
			DataTable dataTable = new DataTable();
			SqlQuery sqlQuery = new Select().From(TDmucKho.Schema);
			if (!globalVariables.IsAdmin)
			{
				sqlQuery.Where(TDmucKho.Columns.IdKho).In(new object[]
				{
					new Select(new string[]
					{
						QheNhanvienKho.Columns.IdKho
					}).From(QheNhanvienKho.Schema).Where(QheNhanvienKho.Columns.IdNhanvien).IsEqualTo(globalVariables.gv_intIDNhanvien)
				});
			}
			if (sqlQuery.HasWhere)
			{
				sqlQuery.And(TDmucKho.Columns.KieuKho).In(CommonLoadDuoc.lstKhole);
			}
			else
			{
				sqlQuery.Where(TDmucKho.Columns.KieuKho).In(CommonLoadDuoc.lstKhole);
			}
			sqlQuery.And(TDmucKho.Columns.LaTuthuoc).IsEqualTo(0).And(TDmucKho.Columns.LoaiBnhan).In(CommonLoadDuoc.lstKhoNgoaitru);
			sqlQuery.And(TDmucKho.Columns.KhoThuocVt).In(CommonLoadDuoc.lstKhoThuoc);
			sqlQuery.And(TDmucKho.Columns.LoaiKho).IsEqualTo(0);
			sqlQuery.OrderAsc(new string[]
			{
				TDmucKho.Columns.SttHthi
			});
			return sqlQuery.ExecuteDataSet().Tables[0];
		}

		// Token: 0x06000066 RID: 102 RVA: 0x00005460 File Offset: 0x00003660
		public static DataTable LAYTHONGTIN_KHOXUATTHUOC_XAHUYEN()
		{
			DataTable dataTable = new DataTable();
			SqlQuery sqlQuery = new Select().From(TDmucKho.Schema);
			if (!globalVariables.IsAdmin)
			{
				sqlQuery.Where(TDmucKho.Columns.IdKho).In(new object[]
				{
					new Select(new string[]
					{
						QheNhanvienKho.Columns.IdKho
					}).From(QheNhanvienKho.Schema).Where(QheNhanvienKho.Columns.IdNhanvien).IsEqualTo(globalVariables.gv_intIDNhanvien)
				});
			}
			if (sqlQuery.HasWhere)
			{
				sqlQuery.And(TDmucKho.Columns.KhoThuocVt).In(CommonLoadDuoc.lstKhoThuoc);
			}
			else
			{
				sqlQuery.Where(TDmucKho.Columns.KhoThuocVt).In(CommonLoadDuoc.lstKhoThuoc);
			}
			sqlQuery.And(TDmucKho.Columns.LaTuthuoc).IsEqualTo(0);
			sqlQuery.And(TDmucKho.Columns.LoaiKho).IsEqualTo(0);
			sqlQuery.OrderAsc(new string[]
			{
				TDmucKho.Columns.SttHthi
			});
			return sqlQuery.ExecuteDataSet().Tables[0];
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00005588 File Offset: 0x00003788
		public static DataTable LAYTHONGTIN_KHOXUATVT_XAHUYEN()
		{
			DataTable dataTable = new DataTable();
			SqlQuery sqlQuery = new Select().From(TDmucKho.Schema);
			if (!globalVariables.IsAdmin)
			{
				sqlQuery.Where(TDmucKho.Columns.IdKho).In(new object[]
				{
					new Select(new string[]
					{
						QheNhanvienKho.Columns.IdKho
					}).From(QheNhanvienKho.Schema).Where(QheNhanvienKho.Columns.IdNhanvien).IsEqualTo(globalVariables.gv_intIDNhanvien)
				});
			}
			if (sqlQuery.HasWhere)
			{
				sqlQuery.And(TDmucKho.Columns.KhoThuocVt).In(CommonLoadDuoc.lstKhoVT);
			}
			else
			{
				sqlQuery.Where(TDmucKho.Columns.KhoThuocVt).In(CommonLoadDuoc.lstKhoVT);
			}
			sqlQuery.And(TDmucKho.Columns.LaTuthuoc).IsEqualTo(0);
			sqlQuery.And(TDmucKho.Columns.LoaiKho).IsEqualTo(0);
			sqlQuery.OrderAsc(new string[]
			{
				TDmucKho.Columns.SttHthi
			});
			return sqlQuery.ExecuteDataSet().Tables[0];
		}

		// Token: 0x06000068 RID: 104 RVA: 0x000056B0 File Offset: 0x000038B0
		public static DataTable LAYTHONGTIN_KHOTHUOC_XAHUYEN()
		{
			DataTable dataTable = new DataTable();
			SqlQuery sqlQuery = new Select().From(TDmucKho.Schema);
			if (!globalVariables.IsAdmin)
			{
				sqlQuery.Where(TDmucKho.Columns.IdKho).In(new object[]
				{
					new Select(new string[]
					{
						QheNhanvienKho.Columns.IdKho
					}).From(QheNhanvienKho.Schema).Where(QheNhanvienKho.Columns.IdNhanvien).IsEqualTo(globalVariables.gv_intIDNhanvien)
				});
			}
			if (sqlQuery.HasWhere)
			{
				sqlQuery.And(TDmucKho.Columns.KhoThuocVt).In(CommonLoadDuoc.lstKhoThuoc);
			}
			else
			{
				sqlQuery.Where(TDmucKho.Columns.KhoThuocVt).In(CommonLoadDuoc.lstKhoThuoc);
			}
			sqlQuery.And(TDmucKho.Columns.LaTuthuoc).IsEqualTo(0);
			sqlQuery.And(TDmucKho.Columns.LoaiKho).IsEqualTo(1);
			sqlQuery.OrderAsc(new string[]
			{
				TDmucKho.Columns.SttHthi
			});
			return sqlQuery.ExecuteDataSet().Tables[0];
		}

		// Token: 0x06000069 RID: 105 RVA: 0x000057D8 File Offset: 0x000039D8
		public static DataTable LAYTHONGTIN_KHOVT_XAHUYEN()
		{
			DataTable dataTable = new DataTable();
			SqlQuery sqlQuery = new Select().From(TDmucKho.Schema);
			if (!globalVariables.IsAdmin)
			{
				sqlQuery.Where(TDmucKho.Columns.IdKho).In(new object[]
				{
					new Select(new string[]
					{
						QheNhanvienKho.Columns.IdKho
					}).From(QheNhanvienKho.Schema).Where(QheNhanvienKho.Columns.IdNhanvien).IsEqualTo(globalVariables.gv_intIDNhanvien)
				});
			}
			if (sqlQuery.HasWhere)
			{
				sqlQuery.And(TDmucKho.Columns.KhoThuocVt).In(CommonLoadDuoc.lstKhoVT);
			}
			else
			{
				sqlQuery.Where(TDmucKho.Columns.KhoThuocVt).In(CommonLoadDuoc.lstKhoVT);
			}
			sqlQuery.And(TDmucKho.Columns.LaTuthuoc).IsEqualTo(0);
			sqlQuery.And(TDmucKho.Columns.LoaiKho).IsEqualTo(1);
			sqlQuery.OrderAsc(new string[]
			{
				TDmucKho.Columns.SttHthi
			});
			return sqlQuery.ExecuteDataSet().Tables[0];
		}

		// Token: 0x0600006A RID: 106 RVA: 0x0000591C File Offset: 0x00003B1C
		public static List<string> LAYDSACH_MAKHOTHUOC_LE()
		{
			DataTable dataTable = new DataTable();
			SqlQuery sqlQuery = new Select().From(TDmucKho.Schema);
			if (!globalVariables.IsAdmin)
			{
				sqlQuery.Where(TDmucKho.Columns.IdKho).In(new object[]
				{
					new Select(new string[]
					{
						QheNhanvienKho.Columns.IdKho
					}).From(QheNhanvienKho.Schema).Where(QheNhanvienKho.Columns.IdNhanvien).IsEqualTo(globalVariables.gv_intIDNhanvien)
				});
			}
			if (sqlQuery.HasWhere)
			{
				sqlQuery.And(TDmucKho.Columns.KieuKho).In(CommonLoadDuoc.lstKhole);
			}
			else
			{
				sqlQuery.Where(TDmucKho.Columns.KieuKho).In(CommonLoadDuoc.lstKhole);
			}
			sqlQuery.And(TDmucKho.Columns.LaTuthuoc).IsEqualTo(0);
			sqlQuery.And(TDmucKho.Columns.LoaiKho).IsEqualTo(0);
			sqlQuery.And(TDmucKho.Columns.KhoThuocVt).In(CommonLoadDuoc.lstKhoThuoc);
			sqlQuery.OrderAsc(new string[]
			{
				TDmucKho.Columns.SttHthi
			});
			dataTable = sqlQuery.ExecuteDataSet().Tables[0];
			List<string> result;
			if (dataTable.Rows.Count <= 0)
			{
				result = new List<string>();
			}
			else
			{
				result = (from c in dataTable.AsEnumerable()
				select c.Field(TDmucKho.Columns.MaKho)).ToList<string>();
			}
			return result;
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00005ABC File Offset: 0x00003CBC
		public static string LAYDSACH_MAKHOTHUOC_LE(string dauphancach)
		{
			DataTable dataTable = new DataTable();
			SqlQuery sqlQuery = new Select().From(TDmucKho.Schema);
			if (!globalVariables.IsAdmin)
			{
				sqlQuery.Where(TDmucKho.Columns.IdKho).In(new object[]
				{
					new Select(new string[]
					{
						QheNhanvienKho.Columns.IdKho
					}).From(QheNhanvienKho.Schema).Where(QheNhanvienKho.Columns.IdNhanvien).IsEqualTo(globalVariables.gv_intIDNhanvien)
				});
			}
			if (sqlQuery.HasWhere)
			{
				sqlQuery.And(TDmucKho.Columns.KieuKho).In(CommonLoadDuoc.lstKhole);
			}
			else
			{
				sqlQuery.Where(TDmucKho.Columns.KieuKho).In(CommonLoadDuoc.lstKhole);
			}
			sqlQuery.And(TDmucKho.Columns.LaTuthuoc).IsEqualTo(0);
			sqlQuery.And(TDmucKho.Columns.KhoThuocVt).In(CommonLoadDuoc.lstKhoThuoc);
			sqlQuery.And(TDmucKho.Columns.LoaiKho).IsEqualTo(0);
			sqlQuery.OrderAsc(new string[]
			{
				TDmucKho.Columns.SttHthi
			});
			dataTable = sqlQuery.ExecuteDataSet().Tables[0];
			string result;
			if (dataTable.Rows.Count <= 0)
			{
				result = "";
			}
			else
			{
				result = string.Join(dauphancach, (from c in dataTable.AsEnumerable()
				select c.Field(TDmucKho.Columns.MaKho)).ToList<string>().ToArray());
			}
			return result;
		}

		// Token: 0x0600006C RID: 108 RVA: 0x00005C68 File Offset: 0x00003E68
		public static List<string> LAYDSACH_MAKHOTHUOC_LE_NGOAITRU()
		{
			DataTable dataTable = new DataTable();
			SqlQuery sqlQuery = new Select().From(TDmucKho.Schema);
			if (!globalVariables.IsAdmin)
			{
				sqlQuery.Where(TDmucKho.Columns.IdKho).In(new object[]
				{
					new Select(new string[]
					{
						QheNhanvienKho.Columns.IdKho
					}).From(QheNhanvienKho.Schema).Where(QheNhanvienKho.Columns.IdNhanvien).IsEqualTo(globalVariables.gv_intIDNhanvien)
				});
			}
			if (sqlQuery.HasWhere)
			{
				sqlQuery.And(TDmucKho.Columns.KieuKho).In(CommonLoadDuoc.lstKhole);
			}
			else
			{
				sqlQuery.Where(TDmucKho.Columns.KieuKho).In(CommonLoadDuoc.lstKhole);
			}
			sqlQuery.And(TDmucKho.Columns.KhoThuocVt).In(CommonLoadDuoc.lstKhoThuoc);
			sqlQuery.And(TDmucKho.Columns.LaTuthuoc).IsEqualTo(0).And(TDmucKho.Columns.LoaiBnhan).In(CommonLoadDuoc.lstKhoNgoaitru);
			sqlQuery.And(TDmucKho.Columns.LoaiKho).IsEqualTo(0);
			sqlQuery.OrderAsc(new string[]
			{
				TDmucKho.Columns.SttHthi
			});
			dataTable = sqlQuery.ExecuteDataSet().Tables[0];
			List<string> result;
			if (dataTable.Rows.Count <= 0)
			{
				result = new List<string>();
			}
			else
			{
				result = (from c in dataTable.AsEnumerable()
				select c.Field(TDmucKho.Columns.MaKho)).ToList<string>();
			}
			return result;
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00005E1C File Offset: 0x0000401C
		public static string LAYDSACH_MAKHOTHUOC_LE_NGOAITRU(string dauphancach)
		{
			DataTable dataTable = new DataTable();
			SqlQuery sqlQuery = new Select().From(TDmucKho.Schema);
			if (!globalVariables.IsAdmin)
			{
				sqlQuery.Where(TDmucKho.Columns.IdKho).In(new object[]
				{
					new Select(new string[]
					{
						QheNhanvienKho.Columns.IdKho
					}).From(QheNhanvienKho.Schema).Where(QheNhanvienKho.Columns.IdNhanvien).IsEqualTo(globalVariables.gv_intIDNhanvien)
				});
			}
			if (sqlQuery.HasWhere)
			{
				sqlQuery.And(TDmucKho.Columns.KieuKho).In(CommonLoadDuoc.lstKhole);
			}
			else
			{
				sqlQuery.Where(TDmucKho.Columns.KieuKho).In(CommonLoadDuoc.lstKhole);
			}
			sqlQuery.And(TDmucKho.Columns.KhoThuocVt).In(CommonLoadDuoc.lstKhoThuoc);
			sqlQuery.And(TDmucKho.Columns.LaTuthuoc).IsEqualTo(0).And(TDmucKho.Columns.LoaiBnhan).In(CommonLoadDuoc.lstKhoNgoaitru);
			sqlQuery.And(TDmucKho.Columns.LoaiKho).IsEqualTo(0);
			sqlQuery.OrderAsc(new string[]
			{
				TDmucKho.Columns.SttHthi
			});
			dataTable = sqlQuery.ExecuteDataSet().Tables[0];
			string result;
			if (dataTable.Rows.Count <= 0)
			{
				result = "";
			}
			else
			{
				result = string.Join(dauphancach, (from c in dataTable.AsEnumerable()
				select c.Field(TDmucKho.Columns.MaKho)).ToList<string>().ToArray());
			}
			return result;
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00005FDC File Offset: 0x000041DC
		public static List<string> LAYDSACH_MAKHOTHUOC_LE_NOITRU()
		{
			DataTable dataTable = new DataTable();
			SqlQuery sqlQuery = new Select().From(TDmucKho.Schema);
			if (!globalVariables.IsAdmin)
			{
				sqlQuery.Where(TDmucKho.Columns.IdKho).In(new object[]
				{
					new Select(new string[]
					{
						QheNhanvienKho.Columns.IdKho
					}).From(QheNhanvienKho.Schema).Where(QheNhanvienKho.Columns.IdNhanvien).IsEqualTo(globalVariables.gv_intIDNhanvien)
				});
			}
			if (sqlQuery.HasWhere)
			{
				sqlQuery.And(TDmucKho.Columns.KieuKho).In(CommonLoadDuoc.lstKhole);
			}
			else
			{
				sqlQuery.Where(TDmucKho.Columns.KieuKho).In(CommonLoadDuoc.lstKhole);
			}
			sqlQuery.And(TDmucKho.Columns.KhoThuocVt).In(CommonLoadDuoc.lstKhoThuoc);
			sqlQuery.And(TDmucKho.Columns.LaTuthuoc).IsEqualTo(0).And(TDmucKho.Columns.LoaiBnhan).In(CommonLoadDuoc.lstKhoNoitru);
			sqlQuery.And(TDmucKho.Columns.LoaiKho).IsEqualTo(0);
			sqlQuery.OrderAsc(new string[]
			{
				TDmucKho.Columns.SttHthi
			});
			dataTable = sqlQuery.ExecuteDataSet().Tables[0];
			List<string> result;
			if (dataTable.Rows.Count <= 0)
			{
				result = new List<string>();
			}
			else
			{
				result = (from c in dataTable.AsEnumerable()
				select c.Field(TDmucKho.Columns.MaKho)).ToList<string>();
			}
			return result;
		}

		// Token: 0x0600006F RID: 111 RVA: 0x00006190 File Offset: 0x00004390
		public static string LAYDSACH_MAKHOTHUOC_LE_NOITRU(string dauphancach)
		{
			DataTable dataTable = new DataTable();
			SqlQuery sqlQuery = new Select().From(TDmucKho.Schema);
			if (!globalVariables.IsAdmin)
			{
				sqlQuery.Where(TDmucKho.Columns.IdKho).In(new object[]
				{
					new Select(new string[]
					{
						QheNhanvienKho.Columns.IdKho
					}).From(QheNhanvienKho.Schema).Where(QheNhanvienKho.Columns.IdNhanvien).IsEqualTo(globalVariables.gv_intIDNhanvien)
				});
			}
			if (sqlQuery.HasWhere)
			{
				sqlQuery.And(TDmucKho.Columns.KieuKho).In(CommonLoadDuoc.lstKhole);
			}
			else
			{
				sqlQuery.Where(TDmucKho.Columns.KieuKho).In(CommonLoadDuoc.lstKhole);
			}
			sqlQuery.And(TDmucKho.Columns.KhoThuocVt).In(CommonLoadDuoc.lstKhoThuoc);
			sqlQuery.And(TDmucKho.Columns.LoaiKho).IsEqualTo(0);
			sqlQuery.And(TDmucKho.Columns.LaTuthuoc).IsEqualTo(0).And(TDmucKho.Columns.LoaiBnhan).In(CommonLoadDuoc.lstKhoNoitru);
			sqlQuery.OrderAsc(new string[]
			{
				TDmucKho.Columns.SttHthi
			});
			dataTable = sqlQuery.ExecuteDataSet().Tables[0];
			string result;
			if (dataTable.Rows.Count <= 0)
			{
				result = "";
			}
			else
			{
				result = string.Join(dauphancach, (from c in dataTable.AsEnumerable()
				select c.Field(TDmucKho.Columns.MaKho)).ToList<string>().ToArray());
			}
			return result;
		}

		// Token: 0x06000070 RID: 112 RVA: 0x00006350 File Offset: 0x00004550
		public static List<string> LAYDSACH_MAKHOTHUOC_CHAN()
		{
			DataTable dataTable = new DataTable();
			SqlQuery sqlQuery = new Select().From(TDmucKho.Schema);
			if (!globalVariables.IsAdmin)
			{
				sqlQuery.Where(TDmucKho.Columns.IdKho).In(new object[]
				{
					new Select(new string[]
					{
						QheNhanvienKho.Columns.IdKho
					}).From(QheNhanvienKho.Schema).Where(QheNhanvienKho.Columns.IdNhanvien).IsEqualTo(globalVariables.gv_intIDNhanvien)
				});
			}
			if (sqlQuery.HasWhere)
			{
				sqlQuery.And(TDmucKho.Columns.KieuKho).In(CommonLoadDuoc.lstKhochan);
			}
			else
			{
				sqlQuery.Where(TDmucKho.Columns.KieuKho).In(CommonLoadDuoc.lstKhochan);
			}
			sqlQuery.And(TDmucKho.Columns.KhoThuocVt).In(CommonLoadDuoc.lstKhoThuoc);
			sqlQuery.And(TDmucKho.Columns.LoaiKho).IsEqualTo(0);
			sqlQuery.And(TDmucKho.Columns.LaTuthuoc).IsEqualTo(0);
			sqlQuery.OrderAsc(new string[]
			{
				TDmucKho.Columns.SttHthi
			});
			dataTable = sqlQuery.ExecuteDataSet().Tables[0];
			List<string> result;
			if (dataTable.Rows.Count <= 0)
			{
				result = new List<string>();
			}
			else
			{
				result = (from c in dataTable.AsEnumerable()
				select c.Field(TDmucKho.Columns.MaKho)).ToList<string>();
			}
			return result;
		}

		// Token: 0x06000071 RID: 113 RVA: 0x000064F0 File Offset: 0x000046F0
		public static string LAYDSACH_MAKHOTHUOC_CHAN(string dauphancach)
		{
			DataTable dataTable = new DataTable();
			SqlQuery sqlQuery = new Select().From(TDmucKho.Schema);
			if (!globalVariables.IsAdmin)
			{
				sqlQuery.Where(TDmucKho.Columns.IdKho).In(new object[]
				{
					new Select(new string[]
					{
						QheNhanvienKho.Columns.IdKho
					}).From(QheNhanvienKho.Schema).Where(QheNhanvienKho.Columns.IdNhanvien).IsEqualTo(globalVariables.gv_intIDNhanvien)
				});
			}
			if (sqlQuery.HasWhere)
			{
				sqlQuery.And(TDmucKho.Columns.KieuKho).In(CommonLoadDuoc.lstKhochan);
			}
			else
			{
				sqlQuery.Where(TDmucKho.Columns.KieuKho).In(CommonLoadDuoc.lstKhochan);
			}
			sqlQuery.And(TDmucKho.Columns.KhoThuocVt).In(CommonLoadDuoc.lstKhoThuoc);
			sqlQuery.And(TDmucKho.Columns.LoaiKho).IsEqualTo(0);
			sqlQuery.And(TDmucKho.Columns.LaTuthuoc).IsEqualTo(0);
			sqlQuery.OrderAsc(new string[]
			{
				TDmucKho.Columns.SttHthi
			});
			dataTable = sqlQuery.ExecuteDataSet().Tables[0];
			string result;
			if (dataTable.Rows.Count <= 0)
			{
				result = "";
			}
			else
			{
				result = string.Join(dauphancach, (from c in dataTable.AsEnumerable()
				select c.Field(TDmucKho.Columns.MaKho)).ToList<string>().ToArray());
			}
			return result;
		}

		// Token: 0x06000072 RID: 114 RVA: 0x0000669C File Offset: 0x0000489C
		public static List<string> LAYDSACH_IDKHOTHUOC_LE()
		{
			DataTable dataTable = new DataTable();
			SqlQuery sqlQuery = new Select().From(TDmucKho.Schema);
			if (!globalVariables.IsAdmin)
			{
				sqlQuery.Where(TDmucKho.Columns.IdKho).In(new object[]
				{
					new Select(new string[]
					{
						QheNhanvienKho.Columns.IdKho
					}).From(QheNhanvienKho.Schema).Where(QheNhanvienKho.Columns.IdNhanvien).IsEqualTo(globalVariables.gv_intIDNhanvien)
				});
			}
			if (sqlQuery.HasWhere)
			{
				sqlQuery.And(TDmucKho.Columns.KieuKho).In(CommonLoadDuoc.lstKhole);
			}
			else
			{
				sqlQuery.Where(TDmucKho.Columns.KieuKho).In(CommonLoadDuoc.lstKhole);
			}
			sqlQuery.And(TDmucKho.Columns.KhoThuocVt).In(CommonLoadDuoc.lstKhoThuoc);
			sqlQuery.And(TDmucKho.Columns.LaTuthuoc).IsEqualTo(0);
			sqlQuery.And(TDmucKho.Columns.LoaiKho).IsEqualTo(0);
			sqlQuery.OrderAsc(new string[]
			{
				TDmucKho.Columns.SttHthi
			});
			dataTable = sqlQuery.ExecuteDataSet().Tables[0];
			List<string> result;
			if (dataTable.Rows.Count <= 0)
			{
				result = new List<string>();
			}
			else
			{
				result = (from c in dataTable.AsEnumerable()
				select c.Field(TDmucKho.Columns.IdKho)).ToList<string>();
			}
			return result;
		}

		// Token: 0x06000073 RID: 115 RVA: 0x0000683C File Offset: 0x00004A3C
		public static string LAYDSACH_IDKHOTHUOC_LE(string dauphancach)
		{
			DataTable dataTable = new DataTable();
			SqlQuery sqlQuery = new Select().From(TDmucKho.Schema);
			if (!globalVariables.IsAdmin)
			{
				sqlQuery.Where(TDmucKho.Columns.IdKho).In(new object[]
				{
					new Select(new string[]
					{
						QheNhanvienKho.Columns.IdKho
					}).From(QheNhanvienKho.Schema).Where(QheNhanvienKho.Columns.IdNhanvien).IsEqualTo(globalVariables.gv_intIDNhanvien)
				});
			}
			if (sqlQuery.HasWhere)
			{
				sqlQuery.And(TDmucKho.Columns.KieuKho).In(CommonLoadDuoc.lstKhole);
			}
			else
			{
				sqlQuery.Where(TDmucKho.Columns.KieuKho).In(CommonLoadDuoc.lstKhole);
			}
			sqlQuery.And(TDmucKho.Columns.KhoThuocVt).In(CommonLoadDuoc.lstKhoThuoc);
			sqlQuery.And(TDmucKho.Columns.LaTuthuoc).IsEqualTo(0);
			sqlQuery.And(TDmucKho.Columns.LoaiKho).IsEqualTo(0);
			sqlQuery.OrderAsc(new string[]
			{
				TDmucKho.Columns.SttHthi
			});
			dataTable = sqlQuery.ExecuteDataSet().Tables[0];
			string result;
			if (dataTable.Rows.Count <= 0)
			{
				result = "";
			}
			else
			{
				result = string.Join(dauphancach, (from c in dataTable.AsEnumerable()
				select c.Field(TDmucKho.Columns.IdKho)).ToList<string>().ToArray());
			}
			return result;
		}

		// Token: 0x06000074 RID: 116 RVA: 0x000069E8 File Offset: 0x00004BE8
		public static List<string> LAYDSACH_IDKHOTHUOC_CHAN()
		{
			DataTable dataTable = new DataTable();
			SqlQuery sqlQuery = new Select().From(TDmucKho.Schema);
			if (!globalVariables.IsAdmin)
			{
				sqlQuery.Where(TDmucKho.Columns.IdKho).In(new object[]
				{
					new Select(new string[]
					{
						QheNhanvienKho.Columns.IdKho
					}).From(QheNhanvienKho.Schema).Where(QheNhanvienKho.Columns.IdNhanvien).IsEqualTo(globalVariables.gv_intIDNhanvien)
				});
			}
			if (sqlQuery.HasWhere)
			{
				sqlQuery.And(TDmucKho.Columns.KieuKho).In(CommonLoadDuoc.lstKhochan);
			}
			else
			{
				sqlQuery.Where(TDmucKho.Columns.KieuKho).In(CommonLoadDuoc.lstKhochan);
			}
			sqlQuery.And(TDmucKho.Columns.KhoThuocVt).In(CommonLoadDuoc.lstKhoThuoc);
			sqlQuery.And(TDmucKho.Columns.LaTuthuoc).IsEqualTo(0);
			sqlQuery.And(TDmucKho.Columns.LoaiKho).IsEqualTo(0);
			sqlQuery.OrderAsc(new string[]
			{
				TDmucKho.Columns.SttHthi
			});
			dataTable = sqlQuery.ExecuteDataSet().Tables[0];
			List<string> result;
			if (dataTable.Rows.Count <= 0)
			{
				result = new List<string>();
			}
			else
			{
				result = (from c in dataTable.AsEnumerable()
				select c.Field(TDmucKho.Columns.IdKho)).ToList<string>();
			}
			return result;
		}

		// Token: 0x06000075 RID: 117 RVA: 0x00006B88 File Offset: 0x00004D88
		public static string LAYDSACH_IDKHOTHUOC_CHAN(string dauphancach)
		{
			DataTable dataTable = new DataTable();
			SqlQuery sqlQuery = new Select().From(TDmucKho.Schema);
			if (!globalVariables.IsAdmin)
			{
				sqlQuery.Where(TDmucKho.Columns.IdKho).In(new object[]
				{
					new Select(new string[]
					{
						QheNhanvienKho.Columns.IdKho
					}).From(QheNhanvienKho.Schema).Where(QheNhanvienKho.Columns.IdNhanvien).IsEqualTo(globalVariables.gv_intIDNhanvien)
				});
			}
			if (sqlQuery.HasWhere)
			{
				sqlQuery.And(TDmucKho.Columns.KieuKho).In(CommonLoadDuoc.lstKhochan);
			}
			else
			{
				sqlQuery.Where(TDmucKho.Columns.KieuKho).In(CommonLoadDuoc.lstKhochan);
			}
			sqlQuery.And(TDmucKho.Columns.KhoThuocVt).In(CommonLoadDuoc.lstKhoThuoc);
			sqlQuery.And(TDmucKho.Columns.LaTuthuoc).IsEqualTo(0);
			sqlQuery.And(TDmucKho.Columns.LoaiKho).IsEqualTo(0);
			sqlQuery.OrderAsc(new string[]
			{
				TDmucKho.Columns.SttHthi
			});
			dataTable = sqlQuery.ExecuteDataSet().Tables[0];
			string result;
			if (dataTable.Rows.Count <= 0)
			{
				result = "";
			}
			else
			{
				result = string.Join(dauphancach, (from c in dataTable.AsEnumerable()
				select c.Field(TDmucKho.Columns.IdKho)).ToList<string>().ToArray());
			}
			return result;
		}

		// Token: 0x06000076 RID: 118 RVA: 0x00006D18 File Offset: 0x00004F18
		public static DataTable LAYTHONGTIN_NHA_CCAP()
		{
			return THU_VIEN_CHUNG.LayDulieuDanhmucChung("NHACUNGCAP", true);
		}

		// Token: 0x06000077 RID: 119 RVA: 0x00006D38 File Offset: 0x00004F38
		public static DataTable LAYTHONGTIN_DonViTinh()
		{
			return THU_VIEN_CHUNG.LayDulieuDanhmucChung("DONVITINH", true);
		}

		// Token: 0x06000078 RID: 120 RVA: 0x00006D58 File Offset: 0x00004F58
		public static DataTable LAYTHONGTIN_NHANVIEN()
		{
			return new Select().From(VDmucNhanvien.Schema).OrderAsc(new string[]
			{
				VDmucNhanvien.Columns.TenNhanvien
			}).ExecuteDataSet().Tables[0];
		}

		// Token: 0x06000079 RID: 121 RVA: 0x00006DA0 File Offset: 0x00004FA0
		public static DataTable LayThongTinThuoc(string KieuThuocVT)
		{
			return new Select().From(VDmucThuoc.Schema).Where(VDmucThuoc.Columns.KieuThuocvattu).IsEqualTo(KieuThuocVT).ExecuteDataSet().Tables[0];
		}

		// Token: 0x0600007A RID: 122 RVA: 0x00006DE4 File Offset: 0x00004FE4
		public static DataTable LayThongTinThuoc(int id_kho, string KieuThuocVT)
		{
			DataTable dataTable = SPs.DmucLaydanhsachthuoctrongkho(new int?(id_kho), KieuThuocVT).GetDataSet().Tables[0];
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				dataRow[DmucThuoc.Columns.TenThuoc] = string.Format("{0}-{1}", Utility.sDbnull(dataRow[DmucThuoc.Columns.IdThuoc]), Utility.sDbnull(dataRow[DmucThuoc.Columns.TenThuoc]));
			}
			dataTable.AcceptChanges();
			return dataTable;
		}

		// Token: 0x0600007B RID: 123 RVA: 0x00006EAC File Offset: 0x000050AC
		public static void LayThongTinLyDo()
		{
			globalVariables.gv_LyDoNhapKho = THU_VIEN_CHUNG.LayDulieuDanhmucChung("LYDONHAPKHO", true);
		}

		// Token: 0x0600007C RID: 124 RVA: 0x00006EC0 File Offset: 0x000050C0
		public static DataTable LayThongTinChiDanThem()
		{
			return THU_VIEN_CHUNG.LayDulieuDanhmucChung("CDDT", true);
		}

		// Token: 0x0600007D RID: 125 RVA: 0x00006EE0 File Offset: 0x000050E0
		public static DataTable LayThongTinCachDung()
		{
			return THU_VIEN_CHUNG.LayDulieuDanhmucChung("CACHDUNG", true);
		}

		// Token: 0x0600007E RID: 126 RVA: 0x00006F00 File Offset: 0x00005100
		public static DataTable LaythongtinQuanheDoituongKho(string MaDoiTuong)
		{
			SqlQuery sqlQuery = new Select().From(TDmucKho.Schema);
			if (!globalVariables.IsAdmin)
			{
				sqlQuery.Where(TDmucKho.Columns.IdKho).In(new object[]
				{
					new Select(new string[]
					{
						QheDoituongKho.Columns.IdKho
					}).From(QheDoituongKho.Schema).Where(QheDoituongKho.Columns.MaDoituongKcb).IsEqualTo(MaDoiTuong)
				});
			}
			return sqlQuery.ExecuteDataSet().Tables[0];
		}

		// Token: 0x0600007F RID: 127 RVA: 0x00006F8C File Offset: 0x0000518C
		public static DataTable LaythongtinQuanheDoituongKhoBanTaiQuay(string MaDoiTuong)
		{
			SqlQuery sqlQuery = new Select().From(TDmucKho.Schema);
			sqlQuery.Where(TDmucKho.Columns.IdKho).In(new object[]
			{
				new Select(new string[]
				{
					QheDoituongKho.Columns.IdKho
				}).From(QheDoituongKho.Schema).Where(QheDoituongKho.Columns.MaDoituongKcb).IsEqualTo(MaDoiTuong)
			}).And(TDmucKho.Columns.LaQuaythuoc).IsEqualTo(1);
			if (!globalVariables.IsAdmin)
			{
				sqlQuery.And(TDmucKho.Columns.IdKho).In(new object[]
				{
					new Select(new string[]
					{
						QheNhanvienKho.Columns.IdKho
					}).From(QheNhanvienKho.Schema).Where(QheNhanvienKho.Columns.IdNhanvien).IsEqualTo(globalVariables.gv_intIDNhanvien)
				});
			}
			sqlQuery.And(TDmucKho.Columns.LoaiKho).IsEqualTo(0);
			sqlQuery.And(TDmucKho.Columns.LaTuthuoc).IsEqualTo(0);
			return sqlQuery.ExecuteDataSet().Tables[0];
		}

		// Token: 0x06000080 RID: 128 RVA: 0x000070B0 File Offset: 0x000052B0
		public static DataTable LayThongTinQuanHeKHoTheoNhanVien()
		{
			SqlQuery sqlQuery = new Select().From(TDmucKho.Schema);
			if (!globalVariables.IsAdmin)
			{
				sqlQuery.Where(TDmucKho.Columns.IdKho).In(new object[]
				{
					new Select(new string[]
					{
						QheNhanvienKho.Columns.IdKho
					}).From(QheNhanvienKho.Schema).Where(QheNhanvienKho.Columns.IdNhanvien).IsEqualTo(globalVariables.gv_intIDNhanvien)
				});
			}
			return sqlQuery.ExecuteDataSet().Tables[0];
		}

		// Token: 0x06000081 RID: 129 RVA: 0x00007148 File Offset: 0x00005348
		public static bool IsKiemTraTonKho(int IdKho)
		{
			TDmucKho tdmucKho = ReadOnlyRecord<TDmucKho>.FetchByID(IdKho);
			return tdmucKho != null && Utility.Int32Dbnull(tdmucKho.KtraTon) == 1;
		}

		// Token: 0x06000082 RID: 130 RVA: 0x00007190 File Offset: 0x00005390
		public static decimal SoLuongTonTrongKho(long id_donthuoc, int idkho, int id_thuoc, long id_thuockho, int? Kiemtrachoxacnhan, byte noitru)
		{
			int value = 0;
			StoredProcedure storedProcedure = SPs.ThuocKiemtrasoluongTonkho(new long?(id_donthuoc), new int?(id_thuoc), new long?((long)idkho), new long?(id_thuockho), Kiemtrachoxacnhan, new byte?(noitru), new int?(value));
			storedProcedure.Execute();
			value = Utility.Int32Dbnull(storedProcedure.OutputValues[0], 0);
			return value;
		}

		// Token: 0x04000003 RID: 3
		private static List<string> lstKhoNoitru = new List<string>
		{
			"TATCA",
			"NOITRU"
		};

		// Token: 0x04000004 RID: 4
		private static List<string> lstKhoNgoaitru = new List<string>
		{
			"TATCA",
			"NGOAITRU"
		};

		// Token: 0x04000005 RID: 5
		private static List<string> lstKhoThuoc = new List<string>
		{
			"THUOC",
			"THUOCVT"
		};

		// Token: 0x04000006 RID: 6
		private static List<string> lstKhoThuocVT = new List<string>
		{
			"THUOC",
			"THUOCVT",
			"VT"
		};

		// Token: 0x04000007 RID: 7
		private static List<string> lstKhoVT = new List<string>
		{
			"VT",
			"THUOCVT"
		};

		// Token: 0x04000008 RID: 8
		private static List<string> lstKhole = new List<string>
		{
			"LE",
			"CHANLE"
		};

		// Token: 0x04000009 RID: 9
		private static List<string> lstKhochan = new List<string>
		{
			"CHAN",
			"CHANLE"
		};
	}
}
