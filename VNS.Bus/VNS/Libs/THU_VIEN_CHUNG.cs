using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Transactions;
using System.Windows.Forms;
using SubSonic;
using VNS.HIS.DAL;

namespace VNS.Libs
{
	// Token: 0x02000014 RID: 20
	public class THU_VIEN_CHUNG
	{
		// Token: 0x060000F5 RID: 245 RVA: 0x00010760 File Offset: 0x0000E960
		public static string Canhbaotamung(KcbLuotkham objLuotkham)
		{
			string result;
			try
			{
				DataTable dataTable = SPs.NoitruTimkiemlichsuNoptientamung(objLuotkham.MaLuotkham, new int?((int)objLuotkham.IdBenhnhan), new short?(0), new int?(-1), new byte?((objLuotkham.TrangthaiNoitru > 0) ? 1 : 0)).GetDataSet().Tables[0];
				DataSet dataSet = SPs.NoitruTongchiphi(objLuotkham.MaLuotkham, new int?((int)objLuotkham.IdBenhnhan)).GetDataSet();
				decimal d = Utility.DecimaltoDbnull(dataSet.Tables[0].Compute("SUM(TT_BN)", "1=1"));
				decimal d2 = Utility.DecimaltoDbnull(dataSet.Tables[1].Compute("SUM(TT_BN)", "1=1"));
				decimal d3 = Utility.DecimaltoDbnull(dataSet.Tables[2].Compute("SUM(TT_BN)", "1=1"));
				decimal d4 = Utility.DecimaltoDbnull(dataSet.Tables[3].Compute("SUM(TT_BN)", "1=1"));
				decimal d5 = Utility.DecimaltoDbnull(dataSet.Tables[4].Compute("SUM(TT_BN)", "1=1"));
				decimal d6 = Utility.DecimaltoDbnull(dataTable.Compute("SUM(so_tien)", "1=1"));
				decimal d7 = d + d2 + d4 + d5 + d3;
				decimal num = Utility.DecimaltoDbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("NOITRU_GIOIHAN_NOPTIENTAMUNG", "0", true), 0);
				if (d6 - d7 > num)
				{
					result = "";
				}
				else
				{
					string arg = string.Format(Utility.FormatDecimal(), num);
					string arg2 = string.Format(Utility.FormatDecimal(), string.Format(Utility.FormatDecimal(), Convert.ToDecimal((d6 - d7).ToString())));
					string text = string.Format("Giới hạn cảnh báo <={0}. Hiện tại, Tổng tạm ứng - Tổng chi phí = {1}", arg, arg2);
					result = text;
				}
			}
			catch (Exception ex)
			{
				result = ex.Message;
			}
			return result;
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x0001097C File Offset: 0x0000EB7C
		public static bool IsAddressAvailable(string address, int timeout)
		{
			Ping ping = new Ping();
			bool result;
			try
			{
				PingReply pingReply = ping.Send(address, timeout);
				result = (pingReply != null && pingReply.Status == IPStatus.Success);
			}
			catch
			{
				result = false;
			}
			return result;
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x000109C8 File Offset: 0x0000EBC8
		public static int SoNgayGiuong(KcbLuotkham objLuotkham)
		{
			StoredProcedure storedProcedure = SPs.NoitruTinhsongayGiuong(objLuotkham.MaLuotkham, new long?(objLuotkham.IdBenhnhan), new decimal?(0m));
			storedProcedure.Execute();
			return Utility.Int32Dbnull(storedProcedure.OutputValues[0], 0);
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x00010A1C File Offset: 0x0000EC1C
		public static int Songay(DateTime from, DateTime to)
		{
			int num = Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("NOITRU_NHOHON24H_TINH1NGAY", "1", false), 1);
			int num2 = Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("NOITRU_SOGIO_LAMTRONNGAY", "1", false), 1);
			double num3 = Math.Ceiling((to - from).TotalHours);
			int result;
			if (num3 < 24.0)
			{
				if (num == 1)
				{
					result = 1;
				}
				else if (num3 >= (double)num2)
				{
					result = 1;
				}
				else
				{
					result = 0;
				}
			}
			else
			{
				int num4 = (int)num3 / 24;
				int num5 = (int)num3 % 24;
				int num6 = 0;
				if (num5 >= num2)
				{
					num6 = 1;
				}
				result = num4 + num6;
			}
			return result;
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x00010AE0 File Offset: 0x0000ECE0
		public static int SongayChuaRaVien(DateTime from, DateTime to)
		{
			int num = Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("NOITRU_NHOHON24H_TINH1NGAY", "1", false), 1);
			int num2 = Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("NOITRU_SOGIO_LAMTRONNGAY", "1", false), 1);
			double num3 = Math.Ceiling((to - from).TotalHours);
			int result;
			if (num3 < 24.0)
			{
				if (num == 1)
				{
					result = 1;
				}
				else if (num3 >= (double)num2)
				{
					result = 1;
				}
				else
				{
					result = 0;
				}
			}
			else
			{
				int num4 = (int)num3 / 24;
				int num5 = (int)num3 % 24;
				int num6 = 0;
				if (num5 >= num2)
				{
					num6 = 1;
				}
				result = num4 + num6;
			}
			return result;
		}

		// Token: 0x060000FA RID: 250 RVA: 0x00010BA4 File Offset: 0x0000EDA4
		public static void Log(string functionName, string userName, string logInfo, action action = action.doNothing, string sourceName = "UI")
		{
			if (string.IsNullOrEmpty(functionName) | string.IsNullOrEmpty(functionName) | string.IsNullOrEmpty(functionName))
			{
				Utility.ShowMsg("Thông tin cơ bản của Log không đúng");
			}
			else
			{
				new TLog
				{
					LogSource = sourceName,
					LogFunctionName = functionName,
					LogActionId = new short?(Utility.Int16Dbnull(action)),
					LogUser = userName,
					LogInfo = logInfo,
					LogIp = Utility.GetIPAddress(),
					LogMacAddress = globalVariables.gv_strMacAddress,
					LogTime = globalVariables.SysDate
				}.Save();
			}
		}

		// Token: 0x060000FB RID: 251 RVA: 0x00010C44 File Offset: 0x0000EE44
		public static string Canhbaotamung(KcbLuotkham objLuotkham, DataSet dsData, DataTable dtTamung)
		{
			string result;
			try
			{
				decimal d = Utility.DecimaltoDbnull(dsData.Tables[0].Compute("SUM(TT_BN)", "1=1"));
				decimal d2 = Utility.DecimaltoDbnull(dsData.Tables[1].Compute("SUM(TT_BN)", "1=1"));
				decimal d3 = Utility.DecimaltoDbnull(dsData.Tables[2].Compute("SUM(TT_BN)", "1=1"));
				decimal d4 = Utility.DecimaltoDbnull(dsData.Tables[3].Compute("SUM(TT_BN)", "1=1"));
				decimal d5 = Utility.DecimaltoDbnull(dsData.Tables[4].Compute("SUM(TT_BN)", "1=1"));
				decimal d6 = Utility.DecimaltoDbnull(dtTamung.Compute("SUM(so_tien)", "1=1"));
				decimal d7 = d + d2 + d4 + d5 + d3;
				decimal num = Utility.DecimaltoDbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("NOITRU_GIOIHAN_NOPTIENTAMUNG", "0", true), 0);
				if (d6 - d7 > num)
				{
					result = "";
				}
				else
				{
					string arg = string.Format(Utility.FormatDecimal(), num);
					string arg2 = string.Format(Utility.FormatDecimal(), string.Format(Utility.FormatDecimal(), Convert.ToDecimal((d6 - d7).ToString())));
					string arg3 = string.Format(Utility.FormatDecimal(), num - (d6 - d7));
					string text = string.Format("Giới hạn cảnh báo <={0}. Hiện tại, Tổng tạm ứng - Tổng chi phí = {1}(Cần đóng thêm: {2})", arg, arg2, arg3);
					result = text;
				}
			}
			catch (Exception ex)
			{
				result = ex.Message;
			}
			return result;
		}

		// Token: 0x060000FC RID: 252 RVA: 0x00010E1C File Offset: 0x0000F01C
		public static string thamkham_soluong_khambenh_theobacsy(DateTime ngaykham, int idNhanvien)
		{
			string result;
			try
			{
				DataTable dataTable = SPs.KcbThamkhamKiemtraluotkham(new DateTime?(ngaykham), new int?(idNhanvien)).GetDataSet().Tables[0];
				int num = Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong_off("THAMKHAM_SOLUONGKHAM_TOIDA", "65", false));
				int num2 = Utility.Int32Dbnull(dataTable.Rows[0]["soluong"]);
				if (num2 > num)
				{
					result = string.Format("Số lượt bác sỹ khám trong ngày là {0} lượt. Đã vượt quá theo quy định BHYT", num2);
				}
				else
				{
					result = "";
				}
			}
			catch (Exception ex)
			{
				result = ex.Message;
			}
			return result;
		}

		// Token: 0x060000FD RID: 253 RVA: 0x00010ED4 File Offset: 0x0000F0D4
		public static string Laygiatrithamsohethong(string paramName, bool fromDB)
		{
			string result;
			try
			{
				string text = null;
				if (fromDB)
				{
					SqlQuery sqlQuery = new Select().From(SysSystemParameter.Schema).Where(SysSystemParameter.Columns.SName).IsEqualTo(paramName);
					SysSystemParameter sysSystemParameter = sqlQuery.ExecuteSingle<SysSystemParameter>();
					if (sysSystemParameter != null)
					{
						text = sysSystemParameter.SValue;
					}
				}
				else
				{
					DataRow[] array = globalVariables.gv_dtSysparams.Select(SysSystemParameter.SNameColumn.ColumnName + " ='" + paramName + "'");
					if (array.Length > 0)
					{
						text = Utility.sDbnull(array[0][SysSystemParameter.SValueColumn.ColumnName]);
					}
				}
				result = text;
			}
			catch
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060000FE RID: 254 RVA: 0x00010F98 File Offset: 0x0000F198
		public static SysSystemParameter Laythamsohethong(string ParamName)
		{
			SysSystemParameter result;
			try
			{
				SqlQuery sqlQuery = new Select().From(SysSystemParameter.Schema).Where(SysSystemParameter.Columns.SName).IsEqualTo(ParamName);
				SysSystemParameter sysSystemParameter = sqlQuery.ExecuteSingle<SysSystemParameter>();
				result = sysSystemParameter;
			}
			catch
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060000FF RID: 255 RVA: 0x00010FEC File Offset: 0x0000F1EC
		public static QheDoituongDichvucl LayQheDoituongCLS(string madoituong, int IdChitietdichvu, string makhoathuchien, bool CLS_GIATHEO_KHOAKCB)
		{
			SqlQuery sqlQuery = new Select().From(QheDoituongDichvucl.Schema).Where(QheDoituongDichvucl.Columns.IdChitietdichvu).IsEqualTo(IdChitietdichvu).And(QheDoituongDichvucl.Columns.MaDoituongKcb).IsEqualTo(madoituong);
			if (CLS_GIATHEO_KHOAKCB)
			{
				sqlQuery.And(QheDoituongDichvucl.Columns.MaKhoaThuchien).IsEqualTo(makhoathuchien);
			}
			return sqlQuery.ExecuteSingle<QheDoituongDichvucl>();
		}

		// Token: 0x06000100 RID: 256 RVA: 0x00011058 File Offset: 0x0000F258
		public static QheDoituongThuoc LayQheDoituongThuoc(string madoituong, int idthuoc, string makhoathuchien, bool THUOC_GIATHEO_KHOAKCB)
		{
			SqlQuery sqlQuery = new Select().From(QheDoituongThuoc.Schema).Where(QheDoituongThuoc.Columns.IdThuoc).IsEqualTo(idthuoc).And(QheDoituongThuoc.Columns.MaDoituongKcb).IsEqualTo(madoituong);
			if (THUOC_GIATHEO_KHOAKCB)
			{
				sqlQuery.And(QheDoituongThuoc.Columns.MaKhoaThuchien).IsEqualTo(makhoathuchien);
			}
			return sqlQuery.ExecuteSingle<QheDoituongThuoc>();
		}

		// Token: 0x06000101 RID: 257 RVA: 0x000110C4 File Offset: 0x0000F2C4
		public static void CapnhatgiatriTieudebaocao(string Matieude, string _value)
		{
			try
			{
				if (!(Utility.DoTrim(Matieude) == ""))
				{
					DataRow[] array = globalVariables.gv_dtSysTieude.Select(SysTieude.MaTieudeColumn.ColumnName + " ='" + Matieude + "'");
					SysReport sysReport = new Select().From(SysReport.Schema).Where(SysReport.Columns.MaBaocao).IsEqualTo(Matieude).ExecuteSingle<SysReport>();
					if (sysReport != null)
					{
						new Update(SysReport.Schema).Set(SysReport.TieuDeColumn).EqualTo(_value).Where(SysReport.MaBaocaoColumn).IsEqualTo(Matieude).Execute();
					}
					else
					{
						new SysReport
						{
							MaBaocao = Matieude,
							TieuDe = _value
						}.Save();
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi cập nhật giá trị tiêu đề báo cáo:\n" + ex.Message);
			}
		}

		// Token: 0x06000102 RID: 258 RVA: 0x000111C8 File Offset: 0x0000F3C8
		public static string LaygiatriTieudebaocao(string Matieude, string defaultval, bool fromDB)
		{
			string result;
			try
			{
				string text = defaultval;
				if (fromDB)
				{
					SqlQuery sqlQuery = new Select().From(SysReport.Schema).Where(SysReport.Columns.MaBaocao).IsEqualTo(Matieude);
					SysReport sysReport = sqlQuery.ExecuteSingle<SysReport>();
					if (sysReport != null)
					{
						text = sysReport.TieuDe;
					}
				}
				else
				{
					DataRow[] array = globalVariables.gv_dtSysTieude.Select(SysTieude.MaTieudeColumn.ColumnName + " ='" + Matieude + "'");
					if (array.Length > 0)
					{
						text = Utility.sDbnull(array[0][SysTieude.NoiDungColumn.ColumnName]);
					}
				}
				result = text;
			}
			catch
			{
				result = defaultval;
			}
			return result;
		}

		// Token: 0x06000103 RID: 259 RVA: 0x0001128C File Offset: 0x0000F48C
		public static string LaygiatriTieudeBaocao(string Matieude, bool fromDB)
		{
			string result;
			try
			{
				string text = "";
				if (fromDB)
				{
					SqlQuery sqlQuery = new Select().From(SysReport.Schema).Where(SysReport.Columns.MaBaocao).IsEqualTo(Matieude);
					SysReport sysReport = sqlQuery.ExecuteSingle<SysReport>();
					if (sysReport != null)
					{
						text = sysReport.TieuDe;
					}
				}
				else
				{
					DataRow[] array = globalVariables.gv_dtSysTieude.Select(SysTieude.MaTieudeColumn.ColumnName + " ='" + Matieude + "'");
					if (array.Length > 0)
					{
						text = Utility.sDbnull(array[0][SysTieude.NoiDungColumn.ColumnName]);
					}
				}
				result = text;
			}
			catch
			{
				result = "";
			}
			return result;
		}

		// Token: 0x06000104 RID: 260 RVA: 0x00011358 File Offset: 0x0000F558
		public static void Capnhatgiatrithamsohethong(string paramName, string value)
		{
			try
			{
				if (!(Utility.DoTrim(paramName) == ""))
				{
					DataRow[] array = globalVariables.gv_dtSysparams.Select(SysSystemParameter.SNameColumn.ColumnName + " ='" + paramName + "'");
					if (array.Length > 0)
					{
						array[0][SysSystemParameter.SValueColumn.ColumnName] = value;
						globalVariables.gv_dtSysparams.AcceptChanges();
						new Update(SysSystemParameter.Schema).Set(SysSystemParameter.SValueColumn).EqualTo(value).Where(SysSystemParameter.SNameColumn).IsEqualTo(paramName).Execute();
					}
					else
					{
						new SysSystemParameter
						{
							FpSBranchID = globalVariables.Branch_ID,
							SName = paramName,
							SValue = value,
							IMonth = 0,
							IYear = 0,
							IStatus = 1,
							IsNew = true
						}.Save();
						DataRow dataRow = globalVariables.gv_dtSysparams.NewRow();
						dataRow[SysSystemParameter.FpSBranchIDColumn.ColumnName] = globalVariables.Branch_ID;
						dataRow[SysSystemParameter.SNameColumn.ColumnName] = paramName;
						dataRow[SysSystemParameter.SValueColumn.ColumnName] = value;
						dataRow[SysSystemParameter.IYearColumn.ColumnName] = 0;
						dataRow[SysSystemParameter.IMonthColumn.ColumnName] = 0;
						dataRow[SysSystemParameter.IStatusColumn.ColumnName] = 1;
						globalVariables.gv_dtSysparams.Rows.Add(dataRow);
						globalVariables.gv_dtSysparams.AcceptChanges();
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi cập nhật giá trị tham số hệ thống:\n" + ex.Message);
			}
		}

		// Token: 0x06000105 RID: 261 RVA: 0x0001153C File Offset: 0x0000F73C
		public static void Capnhatgiatrithamsohethong(string paramName, string value, string sdesc)
		{
			try
			{
				if (!(Utility.DoTrim(paramName) == ""))
				{
					DataRow[] array = globalVariables.gv_dtSysparams.Select(SysSystemParameter.SNameColumn.ColumnName + " ='" + paramName + "'");
					if (array.Length > 0)
					{
						array[0][SysSystemParameter.SValueColumn.ColumnName] = value;
						array[0][SysSystemParameter.SDescColumn.ColumnName] = sdesc;
						globalVariables.gv_dtSysparams.AcceptChanges();
						new Update(SysSystemParameter.Schema).Set(SysSystemParameter.SValueColumn).EqualTo(value).Set(SysSystemParameter.SDescColumn).EqualTo(sdesc).Where(SysSystemParameter.SNameColumn).IsEqualTo(paramName).Execute();
					}
					else
					{
						new SysSystemParameter
						{
							FpSBranchID = globalVariables.Branch_ID,
							SName = paramName,
							SDesc = sdesc,
							SValue = value,
							IMonth = 0,
							IYear = 0,
							IStatus = 1,
							IsNew = true
						}.Save();
						DataRow dataRow = globalVariables.gv_dtSysparams.NewRow();
						dataRow[SysSystemParameter.FpSBranchIDColumn.ColumnName] = globalVariables.Branch_ID;
						dataRow[SysSystemParameter.SNameColumn.ColumnName] = paramName;
						dataRow[SysSystemParameter.SDescColumn.ColumnName] = sdesc;
						dataRow[SysSystemParameter.SValueColumn.ColumnName] = value;
						dataRow[SysSystemParameter.IYearColumn.ColumnName] = 0;
						dataRow[SysSystemParameter.IMonthColumn.ColumnName] = 0;
						dataRow[SysSystemParameter.IStatusColumn.ColumnName] = 1;
						globalVariables.gv_dtSysparams.Rows.Add(dataRow);
						globalVariables.gv_dtSysparams.AcceptChanges();
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi cập nhật giá trị tham số hệ thống:\n" + ex.Message);
			}
		}

		// Token: 0x06000106 RID: 262 RVA: 0x00011760 File Offset: 0x0000F960
		public static string Laygiatrithamsohethong_off(string paramName, string defaultval, bool fromDb)
		{
			string result;
			try
			{
				string text = defaultval;
				if (fromDb)
				{
					SqlQuery sqlQuery = new Select().From(SysSystemParameter.Schema).Where(SysSystemParameter.Columns.SName).IsEqualTo(paramName);
					SysSystemParameter sysSystemParameter = sqlQuery.ExecuteSingle<SysSystemParameter>();
					if (sysSystemParameter != null)
					{
						text = sysSystemParameter.SValue;
					}
				}
				else
				{
					DataRow[] array = globalVariables.gv_dtSysparams.Select(SysSystemParameter.SNameColumn.ColumnName + " ='" + paramName + "'");
					if (array.Length > 0)
					{
						text = Utility.sDbnull(array[0][SysSystemParameter.SValueColumn.ColumnName]);
					}
				}
				result = text;
			}
			catch
			{
				result = defaultval;
			}
			return result;
		}

		// Token: 0x06000107 RID: 263 RVA: 0x00011824 File Offset: 0x0000FA24
		public static string Laygiatrithamsohethong(string paramName, string defaultval, bool fromDb)
		{
			string result;
			try
			{
				string text = defaultval;
				if (fromDb)
				{
					SqlQuery sqlQuery = new Select().From(SysSystemParameter.Schema).Where(SysSystemParameter.Columns.SName).IsEqualTo(paramName);
					SysSystemParameter sysSystemParameter = sqlQuery.ExecuteSingle<SysSystemParameter>();
					if (sysSystemParameter != null)
					{
						text = sysSystemParameter.SValue;
					}
				}
				else
				{
					DataRow[] array = globalVariables.gv_dtSysparams.Select(SysSystemParameter.SNameColumn.ColumnName + " ='" + paramName + "'");
					if (array.Length > 0)
					{
						text = Utility.sDbnull(array[0][SysSystemParameter.SValueColumn.ColumnName]);
					}
				}
				result = text;
			}
			catch
			{
				result = defaultval;
			}
			return result;
		}

		// Token: 0x06000108 RID: 264 RVA: 0x00011918 File Offset: 0x0000FB18
		public static DataTable LayDulieuDanhmucChung(List<string> lstLoai, bool fromDB)
		{
			DataTable result;
			try
			{
				DataTable dataTable = new DataTable();
				if (fromDB)
				{
					dataTable = new Select().From(DmucChung.Schema).Where(DmucChung.Columns.Loai).In(lstLoai).OrderAsc(new string[]
					{
						DmucChung.Columns.SttHthi
					}).ExecuteDataSet().Tables[0];
				}
				else
				{
					EnumerableRowCollection<DataRow> source = from p in globalVariables.gv_dtDmucChung.AsEnumerable()
					where lstLoai.Contains(p.Field(DmucChung.Columns.Loai))
					select p;
					if (source.Count<DataRow>() <= 0)
					{
						dataTable = new Select().From(DmucChung.Schema).Where(DmucChung.Columns.Loai).In("-1").ExecuteDataSet().Tables[0];
					}
					else
					{
						dataTable = source.CopyToDataTable<DataRow>();
					}
				}
				result = dataTable;
			}
			catch (Exception ex)
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000109 RID: 265 RVA: 0x00011A2C File Offset: 0x0000FC2C
		public static DataTable LaydanhsachDoituongKcb()
		{
			DataTable result;
			try
			{
				DataTable dataTable = new DataTable();
				dataTable = new Select().From(DmucDoituongkcb.Schema).OrderAsc(new string[]
				{
					DmucDoituongkcb.Columns.SttHthi
				}).ExecuteDataSet().Tables[0];
				result = dataTable;
			}
			catch (Exception ex)
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600010A RID: 266 RVA: 0x00011A94 File Offset: 0x0000FC94
		public static DataTable LaydanhsachDoituongKcb(List<string> lstDoituong)
		{
			DataTable result;
			try
			{
				DataTable dataTable = new DataTable();
				dataTable = new Select().From(DmucDoituongkcb.Schema).Where(DmucDoituongkcb.Columns.MaDoituongKcb).In(lstDoituong).OrderAsc(new string[]
				{
					DmucDoituongkcb.Columns.SttHthi
				}).ExecuteDataSet().Tables[0];
				result = dataTable;
			}
			catch (Exception ex)
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600010B RID: 267 RVA: 0x00011B0C File Offset: 0x0000FD0C
		public static DataTable LaydanhsachBacsi(int departmentID, int noitru)
		{
			DataTable result;
			try
			{
				DataTable dataTable = new DataTable();
				dataTable = SPs.DmucLaydanhsachBacsi(new int?(departmentID), new int?(noitru)).GetDataSet().Tables[0];
				result = dataTable;
			}
			catch (Exception ex)
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600010C RID: 268 RVA: 0x00011B60 File Offset: 0x0000FD60
		public static DataTable LaydanhsachThunganvien()
		{
			DataTable result;
			try
			{
				DataTable dataTable = new DataTable();
				dataTable = SPs.DmucLaydanhsachTnv().GetDataSet().Tables[0];
				result = dataTable;
			}
			catch (Exception ex)
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600010D RID: 269 RVA: 0x00011BA8 File Offset: 0x0000FDA8
		public static DataTable Laydanhsachnhanvien(string ma_loainv)
		{
			DataTable result;
			try
			{
				DataTable dataTable = new DataTable();
				dataTable = SPs.DmucLaydanhsachNhanvien(ma_loainv).GetDataSet().Tables[0];
				result = dataTable;
			}
			catch (Exception ex)
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600010E RID: 270 RVA: 0x00011BF0 File Offset: 0x0000FDF0
		public static DataTable LayThongTinDichVuCLS()
		{
			DataTable result;
			try
			{
				DataTable dataTable = new DataTable();
				dataTable = new Select().From(DmucDichvucl.Schema).OrderAsc(new string[]
				{
					DmucDichvucl.Columns.SttHthi
				}).ExecuteDataSet().Tables[0];
				result = dataTable;
			}
			catch (Exception ex)
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600010F RID: 271 RVA: 0x00011C58 File Offset: 0x0000FE58
		public static DataTable LayThongTinDichVuCLS(string nhomchidinh)
		{
			DataTable result;
			try
			{
				result = SPs.DmucLaydanhmucDichvucls(nhomchidinh).GetDataSet().Tables[0];
			}
			catch (Exception ex)
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000110 RID: 272 RVA: 0x00011C98 File Offset: 0x0000FE98
		public static DmucChung LaydoituongDmucChung(string Loai, string MA)
		{
			DmucChung result;
			try
			{
				result = new Select().From(DmucChung.Schema).Where(DmucChung.Columns.Loai).IsEqualTo(Loai).And(DmucChung.Columns.Ma).IsEqualTo(MA).ExecuteSingle<DmucChung>();
			}
			catch (Exception ex)
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000111 RID: 273 RVA: 0x00011D28 File Offset: 0x0000FF28
		public static DataTable LayDulieuDanhmucChung(string Loaidmuc, bool fromDB)
		{
			DataTable result;
			try
			{
				DataTable dataTable = new DataTable();
				if (fromDB)
				{
					dataTable = new Select().From(DmucChung.Schema).Where(DmucChung.Columns.Loai).IsEqualTo(Loaidmuc).OrderAsc(new string[]
					{
						DmucChung.Columns.SttHthi
					}).ExecuteDataSet().Tables[0];
				}
				else
				{
					EnumerableRowCollection<DataRow> source = from p in globalVariables.gv_dtDmucChung.AsEnumerable()
					where p.Field(DmucChung.Columns.Loai) == Loaidmuc
					select p;
					if (source.Count<DataRow>() <= 0)
					{
						dataTable = new Select().From(DmucChung.Schema).Where(DmucChung.Columns.Loai).In("-1").ExecuteDataSet().Tables[0];
					}
					else
					{
						dataTable = source.CopyToDataTable<DataRow>();
					}
				}
				result = dataTable;
			}
			catch (Exception ex)
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000112 RID: 274 RVA: 0x00011E54 File Offset: 0x00010054
		public static string SinhMaBenhAn(string loaibenhan)
		{
			string MaxMaBenhAN = "";
			StoredProcedure storedProcedure = SPs.KcbSinhmaBenhanBacninh(loaibenhan, MaxMaBenhAN);
			storedProcedure.Execute();
			storedProcedure.OutputValues.ForEach(delegate(object objOutput)
			{
				MaxMaBenhAN = (string)objOutput;
			});
			return MaxMaBenhAN;
		}

		// Token: 0x06000113 RID: 275 RVA: 0x00011EC0 File Offset: 0x000100C0
		public static string SinhMaBenhAnSanKhoa(string loaibenhan)
		{
			string MaxMaBenhAN = "";
			StoredProcedure storedProcedure = SPs.KcbSinhmaBenhanSankhoa(loaibenhan, MaxMaBenhAN);
			storedProcedure.Execute();
			storedProcedure.OutputValues.ForEach(delegate(object objOutput)
			{
				MaxMaBenhAN = (string)objOutput;
			});
			return MaxMaBenhAN;
		}

		// Token: 0x06000114 RID: 276 RVA: 0x00011F18 File Offset: 0x00010118
		public static DataTable Laydanhsachcacphongthamkham(string ma_khoa_thien, string ma_phong_thien)
		{
			return SPs.KcbThamkhamLaydanhsachcacphongkham(ma_khoa_thien, ma_phong_thien).GetDataSet().Tables[0];
		}

		// Token: 0x06000115 RID: 277 RVA: 0x00011F44 File Offset: 0x00010144
		public static DataTable LaydanhsachKhoanoitruTheoBacsi(string username, byte isAdmin, byte noitru)
		{
			DataTable dataTable = SPs.DmucLaydanhsachCackhoaKCBtheoBacsi(username, new byte?(isAdmin), new byte?(noitru)).GetDataSet().Tables[0];
			DataTable result = dataTable.Clone();
			if (!Utility.Byte2Bool(isAdmin) && THU_VIEN_CHUNG.Laygiatrithamsohethong("NOITRU_NAPKHOANOITRU_THEOKHOADANGNHAP", "0", true) == "1")
			{
				DataRow[] array = dataTable.Select(DmucKhoaphong.Columns.IdKhoaphong + "=" + globalVariables.idKhoatheoMay.ToString());
				if (array.Length > 0)
				{
					result = array.CopyToDataTable<DataRow>();
				}
			}
			else
			{
				result = dataTable.Copy();
			}
			return result;
		}

		// Token: 0x06000116 RID: 278 RVA: 0x00011FF4 File Offset: 0x000101F4
		public static DataTable LaydanhsachKhoaKhidangnhap(string username, byte isAdmin)
		{
			DataTable dataTable = SPs.DmucLaydanhsachCackhoaKCBtheoBacsi(username, new byte?(isAdmin), new byte?(2)).GetDataSet().Tables[0];
			DataTable dataTable2 = dataTable.Clone();
			return dataTable;
		}

		// Token: 0x06000117 RID: 279 RVA: 0x00012034 File Offset: 0x00010234
		public static DataTable DmucLaydanhsachCacphongkhamTheoBacsi(string UserName, short? Idkhoa, byte? IsAdmin, byte? Noitru, string makieukham)
		{
			return SPs.DmucLaydanhsachCacphongkhamTheoBacsi(UserName, Idkhoa, IsAdmin, Noitru, makieukham).GetDataSet().Tables[0];
		}

		// Token: 0x06000118 RID: 280 RVA: 0x00012064 File Offset: 0x00010264
		public static DateTime GetSysDateTime()
		{
			DateTime result;
			try
			{
				DataTable dataTable = new DataTable();
				DateTime dateTime = default(DateTime);
				dateTime = DateTime.Now;
				DateTime dateTime2 = new InlineQuery().ExecuteScalar<DateTime>("select getdate()");
				result = dateTime2;
			}
			catch
			{
				result = DateTime.Now;
			}
			return result;
		}

		// Token: 0x06000119 RID: 281 RVA: 0x000120B8 File Offset: 0x000102B8
		public static int LayIDPhongbanTheoUser(string sUserName)
		{
			int result = -1;
			try
			{
				SqlQuery sqlQuery = new Select().From(DmucNhanvien.Schema).Where(DmucNhanvien.Columns.UserName).IsEqualTo(sUserName);
				DmucNhanvien dmucNhanvien = sqlQuery.ExecuteSingle<DmucNhanvien>();
				if (dmucNhanvien != null)
				{
					result = Utility.Int32Dbnull(dmucNhanvien.IdKhoa, -1);
					globalVariables.gv_intIDNhanvien = dmucNhanvien.IdNhanvien;
					globalVariables.gv_strTenNhanvien = Utility.sDbnull(dmucNhanvien.TenNhanvien);
					globalVariables.gv_intIDNhanvien = Utility.Int16Dbnull(dmucNhanvien.IdNhanvien);
					globalVariables.gv_intPhongNhanvien = Utility.Int16Dbnull(dmucNhanvien.IdPhong);
				}
			}
			catch (Exception ex)
			{
				result = -1;
			}
			return result;
		}

		// Token: 0x0600011A RID: 282 RVA: 0x000122A0 File Offset: 0x000104A0
		public static void Sapxepthutuin(ref DataTable dataTable, bool BHYT)
		{
			Utility.AddColumToDataTable(ref dataTable, "stt_in", typeof(int));
			List<DmucChung> source = new Select().From(DmucChung.Schema).Where(DmucChung.Columns.Loai).IsEqualTo(BHYT ? THU_VIEN_CHUNG.Laygiatrithamsohethong("BHYT_STT_INPHOI", false) : THU_VIEN_CHUNG.Laygiatrithamsohethong("DICHVU_STT_IN", false)).ExecuteAsCollection<DmucChungCollection>().ToList<DmucChung>();
			using (IEnumerator enumerator = dataTable.Rows.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					DataRow dr = (DataRow)enumerator.Current;
					List<DmucChung> source2 = new List<DmucChung>();
					if (Utility.sDbnull(dr["id_loaithanhtoan"]) != "2")
					{
						if (Utility.sDbnull(dr["id_loaidichvu"]) == "VTTH")
						{
							source2 = (from p in source
							where p.MotaThem == "VTTH"
							select p).ToList<DmucChung>();
						}
						else
						{
							source2 = (from p in source
							where p.MotaThem == Utility.sDbnull(dr["id_loaithanhtoan"])
							select p).ToList<DmucChung>();
						}
					}
					else
					{
						source2 = (from p in source
						where p.MotaThem == Utility.sDbnull(dr["id_loaithanhtoan"]) && p.Ma == Utility.sDbnull(dr["nhom_inphoiBHYT"])
						select p).ToList<DmucChung>();
					}
					if (source2.Any<DmucChung>())
					{
						DmucChung dmucChung = source2.FirstOrDefault<DmucChung>();
						if (dmucChung != null)
						{
							dr["stt_in"] = Utility.Int32Dbnull(dmucChung.SttHthi);
							dr["id_loaithanhtoan"] = Utility.Int32Dbnull(dmucChung.Ma);
							dr["ten_loaithanhtoan"] = Utility.sDbnull(dmucChung.Ten);
						}
					}
				}
			}
			int num = (from c in dataTable.AsEnumerable()
			select c.Field("stt_in")).Max();
			int i;
			for (i = 1; i <= num; i++)
			{
				if (dataTable.Select("stt_in=" + i).Length <= 0)
				{
					EnumerableRowCollection<DataRow> source3 = from p in dataTable.AsEnumerable()
					where Utility.Int32Dbnull(p["stt_in"]) > i
					select p;
					if (source3.Any<DataRow>())
					{
						int num2 = (from c in source3
						select c.Field("stt_in")).Min();
						if (num2 != i)
						{
							DataRow[] array = dataTable.Select("stt_in=" + num2);
							foreach (DataRow dataRow in array)
							{
								dataRow["stt_in"] = i;
							}
						}
					}
				}
			}
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				dataRow["ten_loaithanhtoan"] = dataRow["stt_in"] + ". " + dataRow["ten_loaithanhtoan"];
				if (dataRow["id_loaithanhtoan"].ToString() == "3" || Utility.sDbnull(dataRow["id_loaidichvu"]) == "VTTH")
				{
					dataRow["ten_loaidichvu"] = dataRow["stt_in"] + ".1 Trong danh mục BHYT ";
				}
			}
			dataTable.AcceptChanges();
		}

		// Token: 0x0600011B RID: 283 RVA: 0x00012888 File Offset: 0x00010A88
		public static void NoiTru_Sapxepthutuin(ref DataTable dataTable, bool BHYT)
		{
			Utility.AddColumToDataTable(ref dataTable, "stt_in", typeof(int));
			List<DmucChung> source = new Select().From(DmucChung.Schema).Where(DmucChung.Columns.Loai).IsEqualTo(BHYT ? THU_VIEN_CHUNG.Laygiatrithamsohethong("NOITRU_BHYT_STT_INPHOI", false) : THU_VIEN_CHUNG.Laygiatrithamsohethong("DICHVU_STT_IN", false)).ExecuteAsCollection<DmucChungCollection>().ToList<DmucChung>();
			using (IEnumerator enumerator = dataTable.Rows.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					DataRow dr = (DataRow)enumerator.Current;
					List<DmucChung> list = new List<DmucChung>();
					if (Utility.sDbnull(dr["id_loaithanhtoan"]) != "2")
					{
						if (Utility.sDbnull(dr["id_loaidichvu"]) == "VTTH")
						{
							list = (from p in source
							where p.MotaThem == "VTTH"
							select p).ToList<DmucChung>();
						}
						else
						{
							list = (from p in source
							where p.MotaThem == Utility.sDbnull(dr["id_loaithanhtoan"])
							select p).ToList<DmucChung>();
						}
					}
					else
					{
						list = (from p in source
						where p.MotaThem == Utility.sDbnull(dr["id_loaithanhtoan"]) && p.Ma == Utility.sDbnull(dr["nhom_inphoiBHYT"])
						select p).ToList<DmucChung>();
					}
					if (list != null && list.Any<DmucChung>())
					{
						dr["stt_in"] = Utility.Int32Dbnull(list.FirstOrDefault<DmucChung>().SttHthi);
						dr["id_loaithanhtoan"] = Utility.Int32Dbnull(list.FirstOrDefault<DmucChung>().MotaThem);
						dr["ten_loaithanhtoan"] = Utility.sDbnull(list.FirstOrDefault<DmucChung>().Ten);
					}
				}
			}
			int num = (from c in dataTable.AsEnumerable()
			select c.Field("stt_in")).Max();
			int i;
			for (i = 1; i <= num; i++)
			{
				if (dataTable.Select("stt_in=" + i).Length <= 0)
				{
					EnumerableRowCollection<DataRow> source2 = from p in dataTable.AsEnumerable()
					where Utility.Int32Dbnull(p["stt_in"]) > i
					select p;
					if (source2.Any<DataRow>())
					{
						int num2 = (from c in source2
						select c.Field("stt_in")).Min();
						if (num2 != i)
						{
							DataRow[] array = dataTable.Select("stt_in=" + num2);
							foreach (DataRow dataRow in array)
							{
								dataRow["stt_in"] = i;
							}
						}
					}
				}
			}
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				dataRow["ten_loaithanhtoan"] = dataRow["stt_in"] + ". " + dataRow["ten_loaithanhtoan"];
				if (dataRow["id_loaithanhtoan"].ToString() == "3" || Utility.sDbnull(dataRow["id_loaidichvu"]) == "VTTH")
				{
					dataRow["ten_loaidichvu"] = dataRow["stt_in"] + ".1 Trong danh mục BHYT ";
				}
			}
			dataTable.AcceptChanges();
		}

		// Token: 0x0600011C RID: 284 RVA: 0x00012D4C File Offset: 0x00010F4C
		public static int LayIdPhongbanTheoMay(string Code)
		{
			int result;
			try
			{
				DmucKhoaphong dmucKhoaphong = new Select().From(DmucKhoaphong.Schema).Where(DmucKhoaphong.Columns.MaKhoaphong).IsEqualTo(Code).ExecuteSingle<DmucKhoaphong>();
				if (dmucKhoaphong != null)
				{
					result = (int)dmucKhoaphong.IdKhoaphong;
				}
				else
				{
					result = (int)globalVariables.IdKhoaNhanvien;
				}
			}
			catch (Exception ex)
			{
				result = (int)globalVariables.IdKhoaNhanvien;
			}
			return result;
		}

		// Token: 0x0600011D RID: 285 RVA: 0x00012DBC File Offset: 0x00010FBC
		public static void LoadThamSoHeThong()
		{
			globalVariables.FORMTITLE = THU_VIEN_CHUNG.Laygiatrithamsohethong("FORMTITLE", false);
			globalVariables.LUONGCOBAN = Utility.DecimaltoDbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("BHYT_LUONGCOBAN", "83000", false), 83000);
			globalVariables.gv_strNoiDKKCBBD = THU_VIEN_CHUNG.Laygiatrithamsohethong("BHYT_NOIDANGKY_KCBBD", "016", false);
			globalVariables.gv_strDiadiem = THU_VIEN_CHUNG.Laygiatrithamsohethong("DIA_DIEM", "Hà Nội", false);
			globalVariables.gv_strNoicapBHYT = THU_VIEN_CHUNG.Laygiatrithamsohethong("BHYT_NOICAP_BHYT", "01", false);
			globalVariables.gv_intChophepchongiathuoc = Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("CHONGIATHUOC", "0", false), 0);
			globalVariables.gv_blnApdungChedoDuyetBHYT = (THU_VIEN_CHUNG.Laygiatrithamsohethong("BHYT_TUDONGDUYET", "1", false) == "1");
			globalVariables.gv_GiathuoctheoGiatrongKho = (THU_VIEN_CHUNG.Laygiatrithamsohethong("GIATHUOCKHO", "1", false) == "1");
			globalVariables.ChophepNhapkhoLe = Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("ChophepNhapkhoLe", "0", false));
			globalVariables.gv_strTuyenBHYT = THU_VIEN_CHUNG.Laygiatrithamsohethong("BHYT_TUYEN", "TW", false);
			globalVariables.TrongGio = THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_TRONGGIO", "0:00-23:59", false);
			globalVariables.TrongNgay = THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_TRONGNGAY", "2,3,4,5,6,7,CN", false);
			globalVariables.gv_intKT_TT_ChuyenCLS_DV = Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("KT_TT_ChuyenCLS_DV", "0", false), 0);
			globalVariables.gv_strBHYT_MAQUYENLOI_UUTIEN = THU_VIEN_CHUNG.Laygiatrithamsohethong("BHYT_MAQUYENLOI_UUTIEN", "", false);
			globalVariables.gv_intKT_TT_ChuyenCLS_BHYT = Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("KT_TT_ChuyenCLS_BHYT", "0", false), 0);
			globalVariables.gv_strICD_BENH_AN_NGOAI_TRU = THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_ICD_BENH_AN_NGOAI_TRU", "", false);
			globalVariables.gv_intSO_BENH_AN_BATDAU = Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_SO_BENH_AN", "-1", false), -1);
			globalVariables.gv_strMA_BHYT_KT = THU_VIEN_CHUNG.Laygiatrithamsohethong("MA_BHYT_KT", "", false);
			globalVariables.gv_strMaQuyenLoiHuongBHYT100Phantram = THU_VIEN_CHUNG.Laygiatrithamsohethong("BHYT_MAQUYENLOI_HUONG100PHANTRAM", "1,2", false);
			globalVariables.gv_intCHARACTERCASING = Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_CHARACTERCASING", "0", false), 0);
			globalVariables.gv_intKIEMTRAMATHEBHYT = Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("BHYT_KIEMTRAMATHE", "0", false), 0);
			globalVariables.gv_intBHYT_TUDONGCHECKTRAITUYEN = Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("BHYT_TUDONGCHECKTRAITUYEN", "0", false), 0);
			globalVariables.gv_strBOTENDIACHINH = THU_VIEN_CHUNG.Laygiatrithamsohethong("BOTENDIACHINH", "", false);
			if (globalVariablesPrivate.objNhanvien != null)
			{
				globalVariables.gv_strTenNhanvien = globalVariablesPrivate.objNhanvien.TenNhanvien;
				globalVariables.gv_intIDNhanvien = globalVariablesPrivate.objNhanvien.IdNhanvien;
			}
			else
			{
				globalVariables.gv_strTenNhanvien = globalVariables.UserName;
				globalVariables.gv_intIDNhanvien = -1;
			}
			globalVariables.gv_dtQuyenNhanvien = new Select().From(QheNhanvienQuyensudung.Schema).Where(QheNhanvienQuyensudung.Columns.IdNhanvien).IsEqualTo(globalVariables.gv_intIDNhanvien).ExecuteDataSet().Tables[0];
			globalVariables.gv_dtQuyenNhanvien_Dmuc = new Select().From(QheNhanvienDanhmuc.Schema).Where(QheNhanvienDanhmuc.Columns.IdNhanvien).IsEqualTo(globalVariables.gv_intIDNhanvien).ExecuteDataSet().Tables[0];
		}

		// Token: 0x0600011E RID: 286 RVA: 0x000130D8 File Offset: 0x000112D8
		public static string GetIP4Address()
		{
			string result;
			try
			{
				if (string.IsNullOrEmpty(globalVariables.gv_strIPAddress))
				{
					string gv_strIPAddress = string.Empty;
					foreach (IPAddress ipaddress in Dns.GetHostAddresses(Dns.GetHostName()))
					{
						if (ipaddress.AddressFamily == AddressFamily.InterNetwork)
						{
							gv_strIPAddress = ipaddress.ToString();
							break;
						}
					}
					globalVariables.gv_strIPAddress = gv_strIPAddress;
				}
				result = globalVariables.gv_strIPAddress;
			}
			catch
			{
				result = "NO-IP";
			}
			return result;
		}

		// Token: 0x0600011F RID: 287 RVA: 0x00013170 File Offset: 0x00011370
		public static string GetMACAddress()
		{
			string result;
			try
			{
				if (string.IsNullOrEmpty(globalVariables.gv_strMacAddress))
				{
					NetworkInterface[] allNetworkInterfaces = NetworkInterface.GetAllNetworkInterfaces();
					string text = string.Empty;
					foreach (NetworkInterface networkInterface in allNetworkInterfaces)
					{
						if (text == string.Empty)
						{
							IPInterfaceProperties ipproperties = networkInterface.GetIPProperties();
							text = networkInterface.GetPhysicalAddress().ToString();
							globalVariables.gv_strMacAddress = text;
						}
					}
				}
				result = globalVariables.gv_strMacAddress;
			}
			catch
			{
				result = "NO-ADDRESS";
			}
			return result;
		}

		// Token: 0x06000120 RID: 288 RVA: 0x0001321C File Offset: 0x0001141C
		public static DataTable Laydanhsachnhanvienthuockhoa(int id_khoa)
		{
			DataTable dataTable = new DataTable();
			SqlQuery sqlQuery = new Select().From(DmucNhanvien.Schema).Where(DmucNhanvien.Columns.IdKhoa).IsEqualTo(id_khoa);
			return sqlQuery.ExecuteDataSet().Tables[0];
		}

		// Token: 0x06000121 RID: 289 RVA: 0x0001326C File Offset: 0x0001146C
		public static DataTable Laydanhsachphongthuockhoa(int id_khoa, int PhongChucnang)
		{
			DataTable dataTable = new DataTable();
			SqlQuery sqlQuery = new Select().From(VDmucKhoaphong.Schema).Where(VDmucKhoaphong.Columns.MaCha).IsEqualTo(id_khoa);
			if (PhongChucnang > -1)
			{
				sqlQuery.And(VDmucKhoaphong.Columns.PhongChucnang).IsEqualTo(PhongChucnang);
			}
			sqlQuery.And(VDmucKhoaphong.Columns.KieuKhoaphong).IsEqualTo("PHONG");
			return sqlQuery.ExecuteDataSet().Tables[0];
		}

		// Token: 0x06000122 RID: 290 RVA: 0x000132F4 File Offset: 0x000114F4
		public static DataTable Laydanhsachphongthuockhoa(string ma_khoa, int PhongChucnang)
		{
			int num = -1;
			DataTable dataTable = new DataTable();
			DmucKhoaphong dmucKhoaphong = new Select().From(DmucKhoaphong.Schema).Where(DmucKhoaphong.Columns.MaKhoaphong).IsEqualTo(ma_khoa).ExecuteSingle<DmucKhoaphong>();
			if (dmucKhoaphong != null)
			{
				num = (int)dmucKhoaphong.IdKhoaphong;
			}
			SqlQuery sqlQuery = new Select().From(VDmucKhoaphong.Schema).Where(VDmucKhoaphong.Columns.MaCha).IsEqualTo(num);
			if (PhongChucnang > -1)
			{
				sqlQuery.And(VDmucKhoaphong.Columns.PhongChucnang).IsEqualTo(PhongChucnang);
			}
			sqlQuery.And(VDmucKhoaphong.Columns.KieuKhoaphong).IsEqualTo("PHONG");
			return sqlQuery.ExecuteDataSet().Tables[0];
		}

		// Token: 0x06000123 RID: 291 RVA: 0x000133B8 File Offset: 0x000115B8
		public static DataTable NoitruTimkiembuongTheokhoa(int id_khoa)
		{
			return SPs.NoitruTimkiembuongTheokhoa(new int?(id_khoa)).GetDataSet().Tables[0];
		}

		// Token: 0x06000124 RID: 292 RVA: 0x000133E8 File Offset: 0x000115E8
		public static DataTable NoitruTimkiemgiuongTheobuong(int id_khoa, int id_buong)
		{
			return SPs.NoitruTimkiemgiuongTheobuong(new int?(id_khoa), new int?(id_buong)).GetDataSet().Tables[0];
		}

		// Token: 0x06000125 RID: 293 RVA: 0x0001341C File Offset: 0x0001161C
		public static DataTable Laydanhmuckhoa(string NoitruNgoaitru, int PhongChucnang)
		{
			DataTable result;
			try
			{
				SqlQuery sqlQuery = new Select().From(VDmucKhoaphong.Schema).Where(VDmucKhoaphong.Columns.KieuKhoaphong).IsEqualTo("KHOA");
				if (PhongChucnang > -1)
				{
					sqlQuery.And(VDmucKhoaphong.Columns.PhongChucnang).IsEqualTo(PhongChucnang);
				}
				if (NoitruNgoaitru != "ALL")
				{
					sqlQuery.And(VDmucKhoaphong.Columns.NoitruNgoaitru).IsEqualTo(NoitruNgoaitru);
				}
				result = sqlQuery.ExecuteDataSet().Tables[0];
			}
			catch
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000126 RID: 294 RVA: 0x000134C4 File Offset: 0x000116C4
		public static DataTable Laydanhmuckhoa(string NoitruNgoaitru, int PhongChucnang, int idkhoa_loaibo)
		{
			DataTable result;
			try
			{
				SqlQuery sqlQuery = new Select().From(VDmucKhoaphong.Schema).Where(VDmucKhoaphong.Columns.KieuKhoaphong).IsEqualTo("KHOA");
				if (PhongChucnang > -1)
				{
					sqlQuery.And(VDmucKhoaphong.Columns.PhongChucnang).IsEqualTo(PhongChucnang);
				}
				if (idkhoa_loaibo > -1)
				{
					sqlQuery.And(VDmucKhoaphong.Columns.IdKhoaphong).IsNotEqualTo(idkhoa_loaibo);
				}
				if (NoitruNgoaitru != "ALL")
				{
					sqlQuery.And(VDmucKhoaphong.Columns.NoitruNgoaitru).IsEqualTo(NoitruNgoaitru);
				}
				result = sqlQuery.ExecuteDataSet().Tables[0];
			}
			catch
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000127 RID: 295 RVA: 0x0001358C File Offset: 0x0001178C
		public static DataTable Laydanhmuckhoa(int idkhoa)
		{
			DataTable result;
			try
			{
				SqlQuery sqlQuery = new Select().From(VDmucKhoaphong.Schema).Where(VDmucKhoaphong.Columns.KieuKhoaphong).IsEqualTo("KHOA");
				sqlQuery.And(VDmucKhoaphong.Columns.IdKhoaphong).IsEqualTo(idkhoa);
				result = sqlQuery.ExecuteDataSet().Tables[0];
			}
			catch
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000128 RID: 296 RVA: 0x00013604 File Offset: 0x00011804
		public static DataTable LaydanhmucPhong(int PhongChucnang)
		{
			DataTable result;
			try
			{
				SqlQuery sqlQuery = new Select().From(VDmucKhoaphong.Schema).Where(VDmucKhoaphong.Columns.KieuKhoaphong).IsEqualTo("PHONG");
				if (PhongChucnang > -1)
				{
					sqlQuery.And(VDmucKhoaphong.Columns.PhongChucnang).IsEqualTo(PhongChucnang);
				}
				result = sqlQuery.ExecuteDataSet().Tables[0];
			}
			catch
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000129 RID: 297 RVA: 0x00013688 File Offset: 0x00011888
		public static string MaNhapKho(int LoaiPhieu)
		{
			string result = "";
			DataTable dataTable = SPs.ThuocTaomaphieu(new int?(LoaiPhieu)).GetDataSet().Tables[0];
			if (dataTable.Rows.Count > 0)
			{
				result = Utility.sDbnull(dataTable.Rows[0][0]);
			}
			return result;
		}

		// Token: 0x0600012A RID: 298 RVA: 0x000136EC File Offset: 0x000118EC
		public static string MaXuatKhoTuyenHuyen(int LoaiPhieu)
		{
			string result = "";
			DataTable dataTable = SPs.ThuocTaomaphieu(new int?(LoaiPhieu)).GetDataSet().Tables[0];
			if (dataTable.Rows.Count > 0)
			{
				result = Utility.sDbnull(dataTable.Rows[0][0]);
			}
			return result;
		}

		// Token: 0x0600012B RID: 299 RVA: 0x00013750 File Offset: 0x00011950
		public static string MaTraLaiKho()
		{
			string result = "";
			DataTable dataTable = SPs.TaoMaphieuTraKhoLeVeKhoChan().GetDataSet().Tables[0];
			if (dataTable.Rows.Count > 0)
			{
				result = Utility.sDbnull(dataTable.Rows[0][0]);
			}
			return result;
		}

		// Token: 0x0600012C RID: 300 RVA: 0x000137B0 File Offset: 0x000119B0
		public static string MaPhieuXuatBN()
		{
			string result = "";
			DataTable dataTable = SPs.TaoMaphieuXuatthuocBN().GetDataSet().Tables[0];
			if (dataTable.Rows.Count > 0)
			{
				result = Utility.sDbnull(dataTable.Rows[0][0]);
			}
			return result;
		}

		// Token: 0x0600012D RID: 301 RVA: 0x00013810 File Offset: 0x00011A10
		public static string BottomCondition()
		{
			return string.Format("Hệ thống quản lý bệnh viện HIS, Phiếu in lúc : {0} in bởi : {1}", globalVariables.SysDate, (!string.IsNullOrEmpty(globalVariables.gv_strTenNhanvien)) ? globalVariables.gv_strTenNhanvien : globalVariables.UserName);
		}

		// Token: 0x0600012E RID: 302 RVA: 0x00013850 File Offset: 0x00011A50
		public static string TaoTenDonthuoc(string v_PatientCode, int v_Patient_Id)
		{
			return Utility.sDbnull(SPs.TaoTenDonthuoc(v_PatientCode, new int?(v_Patient_Id)).ExecuteScalar(), "");
		}

		// Token: 0x0600012F RID: 303 RVA: 0x00013888 File Offset: 0x00011A88
		public static void CreateXML(DataTable dt)
		{
			try
			{
				if (!dt.Columns.Contains("Logo"))
				{
					dt.Columns.Add(new DataColumn("Logo", typeof(byte[])));
				}
				if (!dt.Columns.Contains("barcode"))
				{
					dt.Columns.Add(new DataColumn("barcode", typeof(byte[])));
				}
				bool flag = THU_VIEN_CHUNG.Laygiatrithamsohethong("XML", "0", false) == "1";
				string text = "newXML.xml";
				if (!text.Contains("\\"))
				{
					text = Application.StartupPath + "\\Xml4Reports\\newXML.xml";
				}
				if (flag)
				{
					DataTable dataTable = dt.Copy();
					if (dataTable.DataSet != null)
					{
						dataTable.DataSet.WriteXml(text, XmlWriteMode.WriteSchema);
					}
					else
					{
						new DataSet
						{
							Tables = 
							{
								dataTable
							}
						}.WriteXml(text, XmlWriteMode.WriteSchema);
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x06000130 RID: 304 RVA: 0x000139C8 File Offset: 0x00011BC8
		public static void CreateXML(DataSet ds)
		{
			try
			{
				if (!ds.Tables[0].Columns.Contains("Logo"))
				{
					ds.Tables[0].Columns.Add(new DataColumn("Logo", typeof(byte[])));
				}
				if (!ds.Tables[0].Columns.Contains("barcode"))
				{
					ds.Tables[0].Columns.Add(new DataColumn("barcode", typeof(byte[])));
				}
				bool flag = THU_VIEN_CHUNG.Laygiatrithamsohethong("XML", "0", false) == "1";
				string text = "newXML.xml";
				if (!text.Contains("\\"))
				{
					text = Application.StartupPath + "\\Xml4Reports\\newXML.xml";
				}
				if (flag)
				{
					ds.WriteXml(text, XmlWriteMode.WriteSchema);
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x06000131 RID: 305 RVA: 0x00013AE4 File Offset: 0x00011CE4
		public static void CreateXML(DataTable dt, string xmlfile)
		{
			try
			{
				if (!dt.Columns.Contains("Logo"))
				{
					dt.Columns.Add(new DataColumn("Logo", typeof(byte[])));
				}
				if (!dt.Columns.Contains("barcode"))
				{
					dt.Columns.Add(new DataColumn("barcode", typeof(byte[])));
				}
				bool flag = THU_VIEN_CHUNG.Laygiatrithamsohethong("XML", "0", false) == "1";
				string text = xmlfile;
				if (!text.ToUpper().Contains(".XML"))
				{
					text += ".xml";
				}
				if (!text.Contains("\\"))
				{
					text = Application.StartupPath + "\\Xml4Reports\\" + text;
				}
				Utility.CreateFolder(text);
				if (flag)
				{
					DataTable dataTable = dt.Copy();
					if (dataTable.DataSet != null)
					{
						dataTable.DataSet.WriteXml(text, XmlWriteMode.WriteSchema);
					}
					else
					{
						new DataSet
						{
							Tables = 
							{
								dataTable
							}
						}.WriteXml(text, XmlWriteMode.WriteSchema);
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x06000132 RID: 306 RVA: 0x00013C4C File Offset: 0x00011E4C
		public static void CreateXML(DataSet ds, string xmlfile)
		{
			try
			{
				if (!ds.Tables[0].Columns.Contains("Logo"))
				{
					ds.Tables[0].Columns.Add(new DataColumn("Logo", typeof(byte[])));
				}
				if (!ds.Tables[0].Columns.Contains("barcode"))
				{
					ds.Tables[0].Columns.Add(new DataColumn("barcode", typeof(byte[])));
				}
				bool flag = THU_VIEN_CHUNG.Laygiatrithamsohethong("XML", "0", false) == "1";
				string text = xmlfile;
				if (!text.ToUpper().Contains(".XML"))
				{
					text += ".xml";
				}
				if (!text.Contains("\\"))
				{
					text = Application.StartupPath + "\\Xml4Reports\\" + text;
				}
				Utility.CreateFolder(text);
				if (flag)
				{
					ds.WriteXml(text, XmlWriteMode.WriteSchema);
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x06000133 RID: 307 RVA: 0x00013D98 File Offset: 0x00011F98
		public static decimal TinhPtramBhyt(KcbLuotkham ObjPatientExam)
		{
			decimal num = 0m;
			try
			{
				int num2 = Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("BHYT_LUATTRAITUYEN_2015", "1", false), 1);
				int num3 = Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("BHYT_PTRAM_TRAITUYENNOITRU", "-1", false), -1);
				int num4 = Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("BHYT_TRAITUYEN_GIAYBHYT_100", "-1", false), -1);
				int num5 = Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("BHYT_TRAIQUYEN_MAQUYENLOI_100", "-1", false), -1);
				int value = Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("BHYT_GIAYBHYT_PHANTRAM", "-1", false), -1);
				if (string.IsNullOrEmpty(ObjPatientExam.MatheBhyt))
				{
					return num;
				}
				DmucDoituongkcb dmucDoituongkcb = ReadOnlyRecord<DmucDoituongkcb>.FetchByID((int)ObjPatientExam.IdDoituongKcb);
				if (!string.IsNullOrEmpty(ObjPatientExam.MaKcbbd))
				{
					SqlQuery sqlQuery = new Select().From(DmucDoituongbhyt.Schema).Where(DmucDoituongbhyt.Columns.MaDoituongbhyt).IsEqualTo(Utility.sDbnull(ObjPatientExam.MaDoituongBhyt));
					DmucDoituongbhyt dmucDoituongbhyt = sqlQuery.ExecuteSingle<DmucDoituongbhyt>();
					QheDautheQloiBhyt qheDautheQloiBhyt = new Select().From(QheDautheQloiBhyt.Schema).Where(QheDautheQloiBhyt.Columns.MaDoituongbhyt).IsEqualTo(ObjPatientExam.MaDoituongBhyt).And(QheDautheQloiBhyt.Columns.MaQloi).IsEqualTo(ObjPatientExam.MaQuyenloi).ExecuteSingle<QheDautheQloiBhyt>();
					if (ObjPatientExam.DungTuyen == 1)
					{
						if (dmucDoituongkcb != null)
						{
							if (Utility.Byte2Bool(ObjPatientExam.GiayBhyt))
							{
								num = 100m;
								ObjPatientExam.PtramBhyt = new decimal?(value);
								ObjPatientExam.PtramBhytGoc = new decimal?(value);
							}
							else if (globalVariables.gv_strMaQuyenLoiHuongBHYT100Phantram.Contains(ObjPatientExam.MaQuyenloi.ToString()))
							{
								num = 100m;
								ObjPatientExam.PtramBhyt = new decimal?(100m);
								ObjPatientExam.PtramBhytGoc = new decimal?(100m);
							}
							else if (dmucDoituongbhyt != null)
							{
								if (Utility.Byte2Bool(dmucDoituongbhyt.LaygiaChung))
								{
									num = Utility.DecimaltoDbnull(dmucDoituongbhyt.PhantramBhyt, 0);
									ObjPatientExam.PtramBhyt = new decimal?(num);
									ObjPatientExam.PtramBhytGoc = new decimal?(num);
								}
								else
								{
									if (qheDautheQloiBhyt != null)
									{
										num = Utility.DecimaltoDbnull(qheDautheQloiBhyt.PhantramBhyt, 0);
									}
									else
									{
										num = 0m;
									}
									ObjPatientExam.PtramBhyt = new decimal?(num);
									ObjPatientExam.PtramBhytGoc = new decimal?(num);
								}
							}
							else
							{
								num = 0m;
								ObjPatientExam.PtramBhyt = new decimal?(0m);
								ObjPatientExam.PtramBhytGoc = new decimal?(0m);
							}
						}
						else
						{
							num = 0m;
						}
					}
					else if (Utility.Byte2Bool(ObjPatientExam.GiayBhyt))
					{
						num = 100m;
						if (num4 == 1)
						{
							ObjPatientExam.PtramBhyt = new decimal?(100m);
						}
						else
						{
							ObjPatientExam.PtramBhyt = new decimal?(0m);
						}
						ObjPatientExam.PtramBhytGoc = new decimal?(100m);
					}
					else if (globalVariables.gv_strMaQuyenLoiHuongBHYT100Phantram.Contains(ObjPatientExam.MaQuyenloi.ToString()))
					{
						num = 100m;
						if (num5 == 1)
						{
							ObjPatientExam.PtramBhyt = new decimal?(100m);
						}
						else
						{
							ObjPatientExam.PtramBhyt = new decimal?(0m);
						}
						ObjPatientExam.PtramBhytGoc = new decimal?(100m);
					}
					else if (dmucDoituongkcb != null)
					{
						if (num2 == 0 || num3 == -1)
						{
							num = Utility.DecimaltoDbnull(dmucDoituongkcb.PhantramTraituyen, 0);
							ObjPatientExam.PtramBhyt = new decimal?(num);
							ObjPatientExam.PtramBhytGoc = new decimal?(num);
						}
						else if (dmucDoituongbhyt != null)
						{
							if (Utility.Byte2Bool(dmucDoituongbhyt.LaygiaChung))
							{
								num = Utility.DecimaltoDbnull(dmucDoituongbhyt.PhantramBhyt, 0);
								ObjPatientExam.PtramBhyt = new decimal?(0m);
								ObjPatientExam.PtramBhytGoc = new decimal?(num);
							}
							else if (qheDautheQloiBhyt != null)
							{
								num = Utility.DecimaltoDbnull(qheDautheQloiBhyt.PhantramBhyt, 0);
								ObjPatientExam.PtramBhyt = new decimal?(0m);
								ObjPatientExam.PtramBhytGoc = new decimal?(num);
							}
							else
							{
								num = Utility.DecimaltoDbnull(dmucDoituongkcb.PhantramTraituyen, 0);
								ObjPatientExam.PtramBhyt = new decimal?(0m);
								ObjPatientExam.PtramBhytGoc = new decimal?(num);
							}
						}
						else
						{
							num = 0m;
							ObjPatientExam.PtramBhyt = new decimal?(0m);
							ObjPatientExam.PtramBhytGoc = new decimal?(0m);
						}
					}
					else
					{
						num = 0m;
						ObjPatientExam.PtramBhyt = new decimal?(0m);
						ObjPatientExam.PtramBhytGoc = new decimal?(0m);
					}
				}
				else if (dmucDoituongkcb != null)
				{
					num = Utility.DecimaltoDbnull(dmucDoituongkcb.PhantramDungtuyen);
				}
				else
				{
					num = 0m;
				}
			}
			catch (Exception ex)
			{
				num = 0m;
				ObjPatientExam.PtramBhyt = new decimal?(0m);
				ObjPatientExam.PtramBhytGoc = new decimal?(0m);
			}
			return num;
		}

		// Token: 0x06000134 RID: 308 RVA: 0x000143CC File Offset: 0x000125CC
		public static KcbThanhtoanChitiet[] TinhPhamTramBHYT(KcbThanhtoanChitiet[] arrPaymentDetail, KcbLuotkham objPatientExam, decimal v_BhytChitra)
		{
			string val = "DT";
			DmucDoituongkcb dmucDoituongkcb = ReadOnlyRecord<DmucDoituongkcb>.FetchByID((int)objPatientExam.IdDoituongKcb);
			if (dmucDoituongkcb != null)
			{
				string maDoituongKcb = dmucDoituongkcb.MaDoituongKcb;
				if (maDoituongKcb != null)
				{
					if (maDoituongKcb == "BHYT")
					{
						if (Utility.Int32Dbnull(objPatientExam.DungTuyen, "0") == 1)
						{
							val = "DT";
						}
						else
						{
							val = "TT";
						}
						goto IL_75;
					}
				}
				val = "KHAC";
				IL_75:;
			}
			foreach (KcbThanhtoanChitiet kcbThanhtoanChitiet in arrPaymentDetail)
			{
				if (kcbThanhtoanChitiet.TuTuc == 0)
				{
					SqlQuery sqlQuery = new Select().From(DmucBhytChitraDacbiet.Schema).Where(DmucBhytChitraDacbiet.Columns.IdDichvuChitiet).IsEqualTo(kcbThanhtoanChitiet.IdChitietdichvu).And(DmucBhytChitraDacbiet.Columns.MaLoaithanhtoan).IsEqualTo(kcbThanhtoanChitiet.IdLoaithanhtoan).And(DmucBhytChitraDacbiet.Columns.DungtuyenTraituyen).IsEqualTo(val).And(DmucBhytChitraDacbiet.Columns.MaDoituongKcb).IsEqualTo(objPatientExam.MaDoituongKcb);
					DmucBhytChitraDacbiet dmucBhytChitraDacbiet = sqlQuery.ExecuteSingle<DmucBhytChitraDacbiet>();
					if (dmucBhytChitraDacbiet != null)
					{
						kcbThanhtoanChitiet.MaDoituongKcb = Utility.sDbnull(objPatientExam.MaDoituongKcb);
						kcbThanhtoanChitiet.PtramBhyt = dmucBhytChitraDacbiet.TileGiam;
						kcbThanhtoanChitiet.BhytChitra = THU_VIEN_CHUNG.TinhBhytChitra(dmucBhytChitraDacbiet.TileGiam, Utility.DecimaltoDbnull(kcbThanhtoanChitiet.DonGia, 0));
						kcbThanhtoanChitiet.BnhanChitra = THU_VIEN_CHUNG.TinhBnhanChitra(dmucBhytChitraDacbiet.TileGiam, Utility.DecimaltoDbnull(kcbThanhtoanChitiet.DonGia, 0));
					}
					else
					{
						kcbThanhtoanChitiet.MaDoituongKcb = Utility.sDbnull(objPatientExam.MaDoituongKcb);
						kcbThanhtoanChitiet.PtramBhyt = v_BhytChitra;
						kcbThanhtoanChitiet.BhytChitra = THU_VIEN_CHUNG.TinhBhytChitra(v_BhytChitra, Utility.DecimaltoDbnull(kcbThanhtoanChitiet.DonGia, 0));
						kcbThanhtoanChitiet.BnhanChitra = THU_VIEN_CHUNG.TinhBnhanChitra(v_BhytChitra, Utility.DecimaltoDbnull(kcbThanhtoanChitiet.DonGia, 0));
					}
				}
				else
				{
					kcbThanhtoanChitiet.MaDoituongKcb = "DV";
					kcbThanhtoanChitiet.BhytChitra = 0m;
					kcbThanhtoanChitiet.BnhanChitra = kcbThanhtoanChitiet.DonGia;
				}
			}
			return arrPaymentDetail;
		}

		// Token: 0x06000135 RID: 309 RVA: 0x00014618 File Offset: 0x00012818
		public static void TinhToanKhamPtramBHYT(KcbLuotkham objPatientExam, KcbDangkyKcb objRegExam)
		{
			decimal num = Utility.DecimaltoDbnull(objPatientExam.PtramBhyt, 0);
			objRegExam.MaKhoaThuchien = globalVariables.MA_KHOA_THIEN;
			objRegExam.BhytChitra = new decimal?(Utility.DecimaltoDbnull(objRegExam.DonGia) * Utility.DecimaltoDbnull(num) / 100m);
			objRegExam.BnhanChitra = new decimal?(Utility.DecimaltoDbnull(objRegExam.DonGia, 0) - Utility.DecimaltoDbnull(objRegExam.BhytChitra, 0));
		}

		// Token: 0x06000136 RID: 310 RVA: 0x000146C0 File Offset: 0x000128C0
		public static void TinhPhamTramBHYT(KcbLuotkham objLuotkham, DataTable m_dtData, decimal PtramBHYT)
		{
			if (m_dtData != null)
			{
				foreach (object obj in m_dtData.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (PtramBHYT == 100m)
					{
						if (Utility.Int32Dbnull(dataRow["tu_tuc"], 0) == 0)
						{
							dataRow["bhyt_chitra"] = Utility.DecimaltoDbnull(dataRow["don_gia"], 0) * (Utility.DecimaltoDbnull(dataRow[KcbChidinhclsChitiet.Columns.TyleTt], 0) / 100m);
							dataRow["bnhan_chitra"] = 0;
						}
						else
						{
							dataRow["bhyt_chitra"] = 0;
							dataRow["bnhan_chitra"] = Utility.DecimaltoDbnull(dataRow["don_gia"], 0) * (Utility.DecimaltoDbnull(dataRow[KcbChidinhclsChitiet.Columns.TyleTt], 0) / 100m);
						}
					}
					else if (Utility.Int32Dbnull(dataRow["tinh_chiphi"], 0) == 0)
					{
						dataRow["bhyt_chitra"] = 0;
						dataRow["bnhan_chitra"] = 0;
					}
					else if (Utility.Int32Dbnull(dataRow["tu_tuc"], 0) == 0)
					{
						decimal num;
						if (objLuotkham.DungTuyen == 1)
						{
							num = Utility.DecimaltoDbnull(dataRow["don_gia"], 0) * (Utility.DecimaltoDbnull(dataRow[KcbChidinhclsChitiet.Columns.TyleTt], 0) / 100m) * (Utility.DecimaltoDbnull(objLuotkham.PtramBhyt, 0) / 100m);
						}
						else if (objLuotkham.TrangthaiNoitru <= 0)
						{
							num = Utility.DecimaltoDbnull(dataRow["don_gia"], 0) * (Utility.DecimaltoDbnull(dataRow[KcbChidinhclsChitiet.Columns.TyleTt], 0) / 100m) * (Utility.DecimaltoDbnull(objLuotkham.PtramBhyt, 0) / 100m);
						}
						else
						{
							num = Utility.DecimaltoDbnull(dataRow["don_gia"], 0) * (Utility.DecimaltoDbnull(dataRow[KcbChidinhclsChitiet.Columns.TyleTt], 0) / 100m) * (Utility.DecimaltoDbnull(objLuotkham.PtramBhytGoc, 0) / 100m) * (Utility.DecimaltoDbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("BHYT_PTRAM_TRAITUYENNOITRU", "0", false), 0) / 100m);
						}
						dataRow["bhyt_chitra"] = num;
						dataRow["bnhan_chitra"] = Utility.DecimaltoDbnull(dataRow["don_gia"], 0) * (Utility.DecimaltoDbnull(dataRow[KcbChidinhclsChitiet.Columns.TyleTt], 0) / 100m) - num;
					}
					else if (Utility.Int32Dbnull(dataRow["tu_tuc"], 0) == 1)
					{
						dataRow["bhyt_chitra"] = 0;
						dataRow["bnhan_chitra"] = dataRow["don_gia"];
					}
					dataRow["TT_BHYT"] = Utility.DecimaltoDbnull(dataRow[KcbChidinhclsChitiet.Columns.BhytChitra], 0) * Utility.DecimaltoDbnull(dataRow[KcbChidinhclsChitiet.Columns.SoLuong], 0);
					dataRow["TT_BN"] = (Utility.DecimaltoDbnull(dataRow[KcbChidinhclsChitiet.Columns.BnhanChitra], 0) + Utility.DecimaltoDbnull(dataRow[KcbChidinhclsChitiet.Columns.PhuThu], 0)) * Utility.DecimaltoDbnull(dataRow[KcbChidinhclsChitiet.Columns.SoLuong], 0);
					dataRow["TT"] = (Utility.DecimaltoDbnull(dataRow[KcbChidinhclsChitiet.Columns.DonGia], 0) * (Utility.DecimaltoDbnull(dataRow[KcbChidinhclsChitiet.Columns.TyleTt], 0) / 100m) + Utility.DecimaltoDbnull(dataRow[KcbChidinhclsChitiet.Columns.PhuThu], 0)) * Utility.DecimaltoDbnull(dataRow[KcbChidinhclsChitiet.Columns.SoLuong], 0);
					dataRow["TT_PHUTHU"] = Utility.DecimaltoDbnull(dataRow[KcbChidinhclsChitiet.Columns.PhuThu], 0) * Utility.DecimaltoDbnull(dataRow[KcbChidinhclsChitiet.Columns.SoLuong], 0);
					dataRow["TT_KHONG_PHUTHU"] = Utility.DecimaltoDbnull(dataRow[KcbChidinhclsChitiet.Columns.DonGia], 0) * (Utility.DecimaltoDbnull(dataRow[KcbChidinhclsChitiet.Columns.TyleTt], 0) / 100m) * Utility.DecimaltoDbnull(dataRow[KcbChidinhclsChitiet.Columns.SoLuong], 0);
					dataRow["TT_BN_KHONG_PHUTHU"] = Utility.DecimaltoDbnull(dataRow[KcbChidinhclsChitiet.Columns.BnhanChitra], 0) * Utility.DecimaltoDbnull(dataRow[KcbChidinhclsChitiet.Columns.SoLuong], 0);
					if (Utility.Int32Dbnull(dataRow["tu_tuc"], 0) == 1)
					{
						dataRow["TT_TUTUC"] = Utility.DecimaltoDbnull(dataRow[KcbChidinhclsChitiet.Columns.BnhanChitra], 0) * Utility.DecimaltoDbnull(dataRow[KcbChidinhclsChitiet.Columns.SoLuong], 0);
						dataRow["TT_BN_KHONG_TUTUC"] = 0;
					}
					else
					{
						dataRow["TT_TUTUC"] = 0;
						dataRow["TT_BN_KHONG_TUTUC"] = Utility.DecimaltoDbnull(dataRow[KcbChidinhclsChitiet.Columns.BnhanChitra], 0) * Utility.DecimaltoDbnull(dataRow[KcbChidinhclsChitiet.Columns.SoLuong], 0);
					}
				}
			}
		}

		// Token: 0x06000137 RID: 311 RVA: 0x00014DEC File Offset: 0x00012FEC
		public static void TinhPhamTramBHYT(KcbLuotkham objLuotkham, ref List<KcbThanhtoanChitiet> lstPaymentDetail, ref List<KcbThanhtoanChitiet> lstKcbThanhtoanChitiet_truocdo, decimal PtramBHYT)
		{
			if (lstKcbThanhtoanChitiet_truocdo != null)
			{
				foreach (KcbThanhtoanChitiet kcbThanhtoanChitiet in lstKcbThanhtoanChitiet_truocdo)
				{
					if (PtramBHYT == 100m)
					{
						if (kcbThanhtoanChitiet.TuTuc == 0)
						{
							kcbThanhtoanChitiet.PtramBhyt = 100m;
							kcbThanhtoanChitiet.BhytChitra = Utility.DecimaltoDbnull(kcbThanhtoanChitiet.DonGia, 0) * Utility.DecimaltoDbnull(kcbThanhtoanChitiet.TyleTt, 0) / 100m;
							kcbThanhtoanChitiet.BnhanChitra = 0m;
						}
						else
						{
							kcbThanhtoanChitiet.PtramBhyt = 0m;
							kcbThanhtoanChitiet.BhytChitra = 0m;
							kcbThanhtoanChitiet.BnhanChitra = Utility.DecimaltoDbnull(kcbThanhtoanChitiet.DonGia, 0) * Utility.DecimaltoDbnull(kcbThanhtoanChitiet.TyleTt, 0) / 100m;
						}
					}
					else if (kcbThanhtoanChitiet.TinhChiphi == 0)
					{
						kcbThanhtoanChitiet.PtramBhyt = 0m;
						kcbThanhtoanChitiet.BhytChitra = 0m;
						kcbThanhtoanChitiet.BnhanChitra = 0m;
					}
					else if (kcbThanhtoanChitiet.TuTuc == 0)
					{
						decimal ptramBhyt;
						decimal num;
						if (objLuotkham.DungTuyen == 1)
						{
							ptramBhyt = Utility.DecimaltoDbnull(objLuotkham.PtramBhyt, 0);
							num = Utility.DecimaltoDbnull(kcbThanhtoanChitiet.DonGia, 0) * Utility.DecimaltoDbnull(kcbThanhtoanChitiet.TyleTt, 0) / 100m * (Utility.DecimaltoDbnull(objLuotkham.PtramBhyt, 0) / 100m);
						}
						else if (objLuotkham.TrangthaiNoitru <= 0)
						{
							ptramBhyt = Utility.DecimaltoDbnull(objLuotkham.PtramBhyt, 0);
							num = Utility.DecimaltoDbnull(kcbThanhtoanChitiet.DonGia, 0) * Utility.DecimaltoDbnull(kcbThanhtoanChitiet.TyleTt, 0) / 100m * (Utility.DecimaltoDbnull(objLuotkham.PtramBhyt, 0) / 100m);
						}
						else
						{
							ptramBhyt = Utility.DecimaltoDbnull(objLuotkham.PtramBhytGoc, 0) * Utility.DecimaltoDbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("BHYT_PTRAM_TRAITUYENNOITRU", "0", false), 0) / 100m;
							num = Utility.DecimaltoDbnull(kcbThanhtoanChitiet.DonGia, 0) * Utility.DecimaltoDbnull(kcbThanhtoanChitiet.TyleTt, 0) / 100m * (Utility.DecimaltoDbnull(objLuotkham.PtramBhytGoc, 0) / 100m) * (Utility.DecimaltoDbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("BHYT_PTRAM_TRAITUYENNOITRU", "0", false), 0) / 100m);
						}
						kcbThanhtoanChitiet.PtramBhyt = ptramBhyt;
						kcbThanhtoanChitiet.BhytChitra = num;
						kcbThanhtoanChitiet.BnhanChitra = kcbThanhtoanChitiet.DonGia * Utility.DecimaltoDbnull(kcbThanhtoanChitiet.TyleTt, 0) / 100m - num;
					}
					else if (kcbThanhtoanChitiet.TuTuc == 1)
					{
						kcbThanhtoanChitiet.PtramBhyt = 0m;
						kcbThanhtoanChitiet.BhytChitra = 0m;
						kcbThanhtoanChitiet.BnhanChitra = kcbThanhtoanChitiet.DonGia;
					}
				}
			}
			if (lstPaymentDetail != null)
			{
				foreach (KcbThanhtoanChitiet kcbThanhtoanChitiet in lstPaymentDetail)
				{
					if (PtramBHYT == 100m)
					{
						if (kcbThanhtoanChitiet.TuTuc == 0)
						{
							kcbThanhtoanChitiet.PtramBhyt = 100m;
							kcbThanhtoanChitiet.BhytChitra = kcbThanhtoanChitiet.DonGia * Utility.DecimaltoDbnull(kcbThanhtoanChitiet.TyleTt, 0) / 100m;
							kcbThanhtoanChitiet.BnhanChitra = 0m;
						}
						else
						{
							kcbThanhtoanChitiet.PtramBhyt = 0m;
							kcbThanhtoanChitiet.BhytChitra = 0m;
							kcbThanhtoanChitiet.BnhanChitra = kcbThanhtoanChitiet.DonGia;
						}
					}
					else if (kcbThanhtoanChitiet.TinhChiphi == 0)
					{
						kcbThanhtoanChitiet.PtramBhyt = 0m;
						kcbThanhtoanChitiet.BhytChitra = 0m;
						kcbThanhtoanChitiet.BnhanChitra = 0m;
					}
					else if (kcbThanhtoanChitiet.TuTuc == 0)
					{
						decimal ptramBhyt;
						decimal num;
						if (objLuotkham.DungTuyen == 1)
						{
							ptramBhyt = Utility.DecimaltoDbnull(objLuotkham.PtramBhyt, 0);
							num = Utility.DecimaltoDbnull(kcbThanhtoanChitiet.DonGia, 0) * Utility.DecimaltoDbnull(kcbThanhtoanChitiet.TyleTt, 0) / 100m * (Utility.DecimaltoDbnull(objLuotkham.PtramBhyt, 0) / 100m);
						}
						else if (objLuotkham.TrangthaiNoitru <= 0)
						{
							ptramBhyt = Utility.DecimaltoDbnull(objLuotkham.PtramBhyt, 0);
							num = Utility.DecimaltoDbnull(kcbThanhtoanChitiet.DonGia, 0) * Utility.DecimaltoDbnull(kcbThanhtoanChitiet.TyleTt, 0) / 100m * (Utility.DecimaltoDbnull(objLuotkham.PtramBhyt, 0) / 100m);
						}
						else
						{
							ptramBhyt = Utility.DecimaltoDbnull(objLuotkham.PtramBhytGoc, 0) * Utility.DecimaltoDbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("BHYT_PTRAM_TRAITUYENNOITRU", "0", false), 0) / 100m;
							num = Utility.DecimaltoDbnull(kcbThanhtoanChitiet.DonGia, 0) * Utility.DecimaltoDbnull(kcbThanhtoanChitiet.TyleTt, 0) / 100m * (Utility.DecimaltoDbnull(objLuotkham.PtramBhytGoc, 0) / 100m) * (Utility.DecimaltoDbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("BHYT_PTRAM_TRAITUYENNOITRU", "0", false), 0) / 100m);
						}
						kcbThanhtoanChitiet.PtramBhyt = ptramBhyt;
						kcbThanhtoanChitiet.BhytChitra = num;
						kcbThanhtoanChitiet.BnhanChitra = kcbThanhtoanChitiet.DonGia * Utility.DecimaltoDbnull(kcbThanhtoanChitiet.TyleTt, 0) / 100m - num;
					}
					else if (kcbThanhtoanChitiet.TuTuc == 1)
					{
						kcbThanhtoanChitiet.PtramBhyt = 0m;
						kcbThanhtoanChitiet.BhytChitra = 0m;
						kcbThanhtoanChitiet.BnhanChitra = kcbThanhtoanChitiet.DonGia;
					}
				}
			}
		}

		// Token: 0x06000138 RID: 312 RVA: 0x00015674 File Offset: 0x00013874
		public static ActionResult UpdatePtramBhyt(KcbLuotkham objLuotKham, int option)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						decimal num = Utility.DecimaltoDbnull(objLuotKham.PtramBhyt, 0m);
						decimal num2 = Utility.DecimaltoDbnull(objLuotKham.PtramBhytGoc, 0m);
						decimal num3 = 0m;
						if (option == 1 || option == -1)
						{
							KcbDangkyKcbCollection kcbDangkyKcbCollection = new Select().From(KcbDangkyKcb.Schema).Where(KcbDangkyKcb.Columns.MaLuotkham).IsEqualTo(objLuotKham.MaLuotkham).And(KcbDangkyKcb.Columns.LaPhidichvukemtheo).IsNotEqualTo(1).ExecuteAsCollection<KcbDangkyKcbCollection>();
							foreach (KcbDangkyKcb kcbDangkyKcb in kcbDangkyKcbCollection)
							{
								if (kcbDangkyKcb.TrangthaiThanhtoan != 0)
								{
									return ActionResult.Cancel;
								}
								num3 = kcbDangkyKcb.DonGia;
								decimal num4;
								decimal num5;
								if (kcbDangkyKcb.TuTuc == 0)
								{
									num4 = THU_VIEN_CHUNG.TinhBhytChitra(num, num3);
									num5 = num3 - num4;
								}
								else
								{
									num4 = 0m;
									num5 = num3;
								}
								new Update(KcbDangkyKcb.Schema).Set(KcbDangkyKcb.Columns.BnhanChitra).EqualTo(num5).Set(KcbDangkyKcb.Columns.BhytChitra).EqualTo(num4).Set(KcbDangkyKcb.Columns.PtramBhyt).EqualTo(num).Set(KcbDangkyKcb.Columns.PtramBhytGoc).EqualTo(num2).Where(KcbDangkyKcb.Columns.IdKham).IsEqualTo(kcbDangkyKcb.IdKham).Execute();
							}
						}
						if (option == 2 || option == -1)
						{
							KcbChidinhclsChitietCollection kcbChidinhclsChitietCollection = new Select().From(KcbChidinhclsChitiet.Schema).Where(KcbChidinhclsChitiet.Columns.MaLuotkham).IsEqualTo(objLuotKham.MaLuotkham).ExecuteAsCollection<KcbChidinhclsChitietCollection>();
							foreach (KcbChidinhclsChitiet kcbChidinhclsChitiet in kcbChidinhclsChitietCollection)
							{
								if (!(kcbChidinhclsChitiet.TrangthaiThanhtoan == 0))
								{
									return ActionResult.Cancel;
								}
								if (kcbChidinhclsChitiet.DonGia != null)
								{
									num3 = kcbChidinhclsChitiet.DonGia.Value;
								}
								decimal num4;
								decimal num5;
								if (kcbChidinhclsChitiet.TuTuc == 0)
								{
									num4 = THU_VIEN_CHUNG.TinhBhytChitra(num, num3) * Utility.DecimaltoDbnull(kcbChidinhclsChitiet.TyleTt, 0) / 100m;
									num5 = num3 * Utility.DecimaltoDbnull(kcbChidinhclsChitiet.TyleTt, 0) / 100m - num4;
								}
								else
								{
									num4 = 0m;
									num5 = num3;
								}
								new Update(KcbChidinhclsChitiet.Schema).Set(KcbChidinhclsChitiet.Columns.BnhanChitra).EqualTo(num5).Set(KcbChidinhclsChitiet.Columns.BhytChitra).EqualTo(num4).Set(KcbChidinhclsChitiet.Columns.PtramBhyt).EqualTo(num).Set(KcbChidinhclsChitiet.Columns.PtramBhytGoc).EqualTo(num2).Where(KcbChidinhclsChitiet.Columns.IdChitietchidinh).IsEqualTo(kcbChidinhclsChitiet.IdChitietchidinh).Execute();
							}
						}
						if (option == 3 || option == -1)
						{
							KcbDonthuocChitietCollection kcbDonthuocChitietCollection = new Select().From(KcbDonthuocChitiet.Schema).Where(KcbDonthuocChitiet.Columns.MaLuotkham).IsEqualTo(objLuotKham.MaLuotkham).ExecuteAsCollection<KcbDonthuocChitietCollection>();
							foreach (KcbDonthuocChitiet kcbDonthuocChitiet in kcbDonthuocChitietCollection)
							{
								if (!(kcbDonthuocChitiet.TrangthaiThanhtoan == 0))
								{
									return ActionResult.Cancel;
								}
								num3 = kcbDonthuocChitiet.DonGia;
								decimal num4;
								decimal num5;
								if (kcbDonthuocChitiet.TuTuc == 0)
								{
									num4 = THU_VIEN_CHUNG.TinhBhytChitra(num, num3);
									num5 = num3 - num4;
								}
								else
								{
									num4 = 0m;
									num5 = num3;
								}
								new Update(KcbDonthuocChitiet.Schema).Set(KcbDonthuocChitiet.Columns.BnhanChitra).EqualTo(num5).Set(KcbDonthuocChitiet.Columns.BhytChitra).EqualTo(num4).Set(KcbDonthuocChitiet.Columns.PtramBhyt).EqualTo(num).Set(KcbDonthuocChitiet.Columns.PtramBhytGoc).EqualTo(num2).Where(KcbDonthuocChitiet.Columns.IdChitietdonthuoc).IsEqualTo(kcbDonthuocChitiet.IdChitietdonthuoc).Execute();
							}
						}
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch
			{
				result = ActionResult.Exception;
			}
			return result;
		}

		// Token: 0x06000139 RID: 313 RVA: 0x00015CEC File Offset: 0x00013EEC
		public static decimal TinhBhytChitra(decimal phanTramBh, decimal originPrice)
		{
			return phanTramBh * originPrice / 100m;
		}

		// Token: 0x0600013A RID: 314 RVA: 0x00015D14 File Offset: 0x00013F14
		public static decimal TinhBhytChitra(decimal phanTramBh, decimal originPrice, int isPayment)
		{
			decimal result;
			if (isPayment == 0)
			{
				result = phanTramBh * originPrice / 100m;
			}
			else
			{
				result = 0m;
			}
			return result;
		}

		// Token: 0x0600013B RID: 315 RVA: 0x00015D50 File Offset: 0x00013F50
		public static decimal TinhBnhanChitra(decimal PhanTramBH, decimal Origin_Price)
		{
			return (100m - PhanTramBH) * Origin_Price / 100m;
		}

		// Token: 0x0600013C RID: 316 RVA: 0x00015D84 File Offset: 0x00013F84
		public static decimal TinhBnhanChitra(decimal PhanTramBH, decimal Origin_Price, int IsPayment)
		{
			decimal result;
			if (IsPayment == 0)
			{
				result = (100m - PhanTramBH) * Origin_Price / 100m;
			}
			else
			{
				result = Origin_Price;
			}
			return result;
		}

		// Token: 0x0600013D RID: 317 RVA: 0x00015DC8 File Offset: 0x00013FC8
		public static string SinhMaChidinhCLS()
		{
			string result = "";
			DataTable dataTable = new DataTable();
			dataTable = SPs.KcbThamkhamSinhmachidinhcls(new DateTime?(globalVariables.SysDate), globalVariables.MA_KHOA_THIEN, new int?(globalVariables.MIN_STT), new int?(globalVariables.MAX_STT)).GetDataSet().Tables[0];
			if (dataTable.Rows.Count > 0)
			{
				result = Utility.sDbnull(dataTable.Rows[0]["BARCODE"], "");
			}
			return result;
		}

		// Token: 0x0600013E RID: 318 RVA: 0x00015E58 File Offset: 0x00014058
		public static string SinhMaChidinhKiemNghiem()
		{
			string result = "";
			DataTable dataTable = new DataTable();
			dataTable = SPs.KnSinhmachidinhcls(new DateTime?(globalVariables.SysDate), globalVariables.MA_KHOA_THIEN, new int?(globalVariables.MIN_STT), new int?(globalVariables.MAX_STT)).GetDataSet().Tables[0];
			if (dataTable.Rows.Count > 0)
			{
				result = Utility.sDbnull(dataTable.Rows[0]["BARCODE"], "");
			}
			return result;
		}

		// Token: 0x0600013F RID: 319 RVA: 0x00015EE8 File Offset: 0x000140E8
		public static string SinhMaChidinhCLSKSK()
		{
			string result = "";
			DataTable dataTable = new DataTable();
			dataTable = SPs.KcbThamkhamSinhmachidinhclsKsk(new DateTime?(globalVariables.SysDate), globalVariables.MA_KHOA_THIEN, new int?(globalVariables.MIN_STT), new int?(globalVariables.MAX_STT)).GetDataSet().Tables[0];
			if (dataTable.Rows.Count > 0)
			{
				result = Utility.sDbnull(dataTable.Rows[0]["BARCODE"], "");
			}
			return result;
		}

		// Token: 0x06000140 RID: 320 RVA: 0x00015F78 File Offset: 0x00014178
		public static string SinhLaiMaChidinhCLS()
		{
			string result = "";
			DataTable dataTable = new DataTable();
			dataTable = SPs.KcbThamkhamSinhlaimachidinhcls(new DateTime?(globalVariables.SysDate), globalVariables.MA_KHOA_THIEN, new int?(globalVariables.MIN_STT), new int?(globalVariables.MAX_STT)).GetDataSet().Tables[0];
			if (dataTable.Rows.Count > 0)
			{
				result = Utility.sDbnull(dataTable.Rows[0]["BARCODE"], "");
			}
			return result;
		}

		// Token: 0x06000141 RID: 321 RVA: 0x00016008 File Offset: 0x00014208
		public static void TinhlaiGiaChiphiKcb(DataTable dtdangkyKcb, ref KcbDangkyKcb objDangky)
		{
			try
			{
				if (dtdangkyKcb != null && objDangky != null)
				{
					DataRow[] array = dtdangkyKcb.Select("1=1", KcbDangkyKcb.Columns.IdKham);
					decimal num = Utility.DecimaltoDbnull(dtdangkyKcb.Compute("SUM(TT_KPT)", "1=1"), 0);
					if (array.Length > 0)
					{
						decimal d = Utility.DecimaltoDbnull(array[0][KcbDangkyKcb.Columns.DonGia], 0);
						if (num < d * 2m)
						{
							decimal d2 = d * 2m - num;
							decimal d3 = d * 0.3m;
							if (d3 > d2)
							{
								objDangky.TyleTt = new decimal?(10m);
								objDangky.BnhanChitra = d * objDangky.TyleTt / 100m;
							}
							else
							{
								objDangky.TyleTt = new decimal?(30m);
								objDangky.BnhanChitra = d * objDangky.TyleTt / 100m;
							}
						}
						else
						{
							objDangky.TyleTt = new decimal?(0m);
							objDangky.BnhanChitra = d * objDangky.TyleTt / 100m;
						}
					}
					else
					{
						objDangky.TyleTt = new decimal?(100m);
						objDangky.BnhanChitra = new decimal?(0m);
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x06000142 RID: 322 RVA: 0x000162E0 File Offset: 0x000144E0
		public static bool IsNgoaiGio()
		{
			bool result;
			try
			{
				THU_VIEN_CHUNG.GetTrongNgayTrongGio();
				if (THU_VIEN_CHUNG.KT_TRONGNGAY())
				{
					if (!Utility.IsBetweenManyTimeranges(globalVariables.SysDate, globalVariables.TrongGio))
					{
						result = true;
					}
					else
					{
						result = false;
					}
				}
				else
				{
					result = true;
				}
			}
			catch (Exception)
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06000143 RID: 323 RVA: 0x0001633C File Offset: 0x0001453C
		public static void GetTrongNgayTrongGio()
		{
			globalVariables.TrongGio = THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_TRONGGIO", "0:00-23:59", false);
			globalVariables.TrongNgay = THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_TRONGNGAY", "2,3,4,5,6,7,CN", false);
		}

		// Token: 0x06000144 RID: 324 RVA: 0x0001636C File Offset: 0x0001456C
		private static bool KT_TRONGNGAY()
		{
			bool result;
			try
			{
				string[] array = globalVariables.TrongNgay.Split(new char[]
				{
					','
				});
				if (array.Length > 0)
				{
					foreach (string text in array)
					{
						string text2 = text;
						switch (text2)
						{
						case "2":
							if (THU_VIEN_CHUNG._SoSanhNgay(1))
							{
								return true;
							}
							break;
						case "3":
							if (THU_VIEN_CHUNG._SoSanhNgay(2))
							{
								return true;
							}
							break;
						case "4":
							if (THU_VIEN_CHUNG._SoSanhNgay(3))
							{
								return true;
							}
							break;
						case "5":
							if (THU_VIEN_CHUNG._SoSanhNgay(4))
							{
								return true;
							}
							break;
						case "6":
							if (THU_VIEN_CHUNG._SoSanhNgay(5))
							{
								return true;
							}
							break;
						case "7":
							if (THU_VIEN_CHUNG._SoSanhNgay(6))
							{
								return true;
							}
							break;
						case "CN":
							if (THU_VIEN_CHUNG._SoSanhNgay(0))
							{
								return true;
							}
							break;
						}
					}
					result = false;
				}
				else
				{
					result = true;
				}
			}
			catch (Exception)
			{
				result = true;
			}
			return result;
		}

		// Token: 0x06000145 RID: 325 RVA: 0x00016554 File Offset: 0x00014754
		private static bool _SoSanhNgay(int Ngay)
		{
			bool result;
			try
			{
				result = (THU_VIEN_CHUNG.GetSysDateTime().DayOfWeek == (DayOfWeek)Ngay);
			}
			catch (Exception)
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06000146 RID: 326 RVA: 0x00016590 File Offset: 0x00014790
		public static DataTable Get_PHONGKHAM(string MA_DTUONG)
		{
			return SPs.DmucLaydsachPhongkham(MA_DTUONG, new int?((int)globalVariables.idKhoatheoMay)).GetDataSet().Tables[0];
		}

		// Token: 0x06000147 RID: 327 RVA: 0x000165C4 File Offset: 0x000147C4
		public static DataTable Get_KIEUKHAM(string MA_DTUONG, decimal dongia)
		{
			return SPs.DmucLaydsachKieukham(MA_DTUONG, new int?((int)globalVariables.idKhoatheoMay), new decimal?(dongia)).GetDataSet().Tables[0];
		}

		// Token: 0x06000148 RID: 328 RVA: 0x000165FC File Offset: 0x000147FC
		public static DataTable LayDsach_Dvu_KCB(string MA_DTUONG, string madichvukcb, decimal dongia)
		{
			return SPs.DmucLaythongtinDvuKcb(MA_DTUONG, globalVariables.MA_KHOA_THIEN, madichvukcb, new decimal?(dongia)).GetDataSet().Tables[0];
		}

		// Token: 0x06000149 RID: 329 RVA: 0x00016630 File Offset: 0x00014830
		public static int LaySTTKhamTheoDoituong(short ObjectTypeType)
		{
			DataTable dataTable = new DataTable();
			dataTable = SPs.LaySTTKham(new DateTime?(globalVariables.SysDate), new int?(Utility.Int32Dbnull(ObjectTypeType, -1)), THU_VIEN_CHUNG.GetThamSo_ThuTu()).GetDataSet().Tables[0];
			int result;
			if (dataTable.Rows.Count > 0)
			{
				result = Utility.Int32Dbnull(dataTable.Rows[0]["STT"], 0) + 1;
			}
			else
			{
				result = 1;
			}
			return result;
		}

		// Token: 0x0600014A RID: 330 RVA: 0x000166C8 File Offset: 0x000148C8
		public static string GetThamSo_ThuTu()
		{
			string result = "THANG";
			SqlQuery sqlQuery = new Select().From(SysSystemParameter.Schema).Where(SysSystemParameter.Columns.SName).IsEqualTo("STT_KHAM");
			SysSystemParameter sysSystemParameter = sqlQuery.ExecuteSingle<SysSystemParameter>();
			if (sysSystemParameter != null)
			{
				result = sysSystemParameter.SValue;
			}
			return result;
		}

		// Token: 0x0600014B RID: 331 RVA: 0x00016720 File Offset: 0x00014920
		public static string GetMaPhieuThu(DateTime dateTime, int LoaiPhieu)
		{
			return Utility.sDbnull(SPs.TaoMaPhieuthu(new DateTime?(dateTime), new int?(LoaiPhieu)).ExecuteScalar<string>(), "");
		}

		// Token: 0x0600014C RID: 332 RVA: 0x00016754 File Offset: 0x00014954
		public static short LaySothutuKCB(int Department_ID)
		{
			DataTable dataTable = new DataTable();
			dataTable = SPs.KcbTiepdonLaysothutuKcb(new int?(Department_ID), new DateTime?(globalVariables.SysDate)).GetDataSet().Tables[0];
			short result;
			if (dataTable.Rows.Count > 0)
			{
				result = Utility.Int16Dbnull(dataTable.Rows[0]["So_Kham"], 0);
			}
			else
			{
				result = 1;
			}
			return result;
		}

		// Token: 0x0600014D RID: 333 RVA: 0x000167D4 File Offset: 0x000149D4
		public static string LayMaDviLamViec()
		{
			return "NO";
		}

		// Token: 0x0600014E RID: 334 RVA: 0x000167EC File Offset: 0x000149EC
		public static bool IsBaoHiem(byte IdLoaidoituongKcb)
		{
			return IdLoaidoituongKcb == 0;
		}

		// Token: 0x0600014F RID: 335 RVA: 0x00016804 File Offset: 0x00014A04
		public static bool IsBaoHiem(byte? IdLoaidoituongKcb)
		{
			return Utility.ByteDbnull(IdLoaidoituongKcb, 1) == 0;
		}

		// Token: 0x06000150 RID: 336 RVA: 0x0001682C File Offset: 0x00014A2C
		public static string LaySoBenhAn()
		{
			string result = "";
			DataTable dataTable = SPs.TaoBenhAn(new DateTime?(globalVariables.SysDate)).GetDataSet().Tables[0];
			if (dataTable.Rows.Count > 0)
			{
				result = Utility.sDbnull(dataTable.Rows[0]["SoBA"], string.Empty);
			}
			return result;
		}

		// Token: 0x06000151 RID: 337 RVA: 0x0001689C File Offset: 0x00014A9C
		public static string Laysoravien()
		{
			string result = "";
			DataTable dataTable = SPs.NoitruTaosoravien().GetDataSet().Tables[0];
			if (dataTable.Rows.Count > 0)
			{
				result = Utility.sDbnull(dataTable.Rows[0]["Soravien"], string.Empty);
			}
			return result;
		}

		// Token: 0x06000152 RID: 338 RVA: 0x00016918 File Offset: 0x00014B18
		public static string KCB_SINH_MALANKHAM(byte loai)
		{
			string MaxPatientCode = "";
			StoredProcedure storedProcedure = SPs.KcbSinhMalankham(globalVariables.UserName, new int?(Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_SOLUONGSINH_MALUOTKHAM", "200", false))), new int?(Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_GIOIHAN_TUDONGSINH_MALUOTKHAM", "100", false))), new byte?(loai), MaxPatientCode);
			storedProcedure.Execute();
			storedProcedure.OutputValues.ForEach(delegate(object objOutput)
			{
				MaxPatientCode = (string)objOutput;
			});
			return MaxPatientCode;
		}

		// Token: 0x06000153 RID: 339 RVA: 0x000169C4 File Offset: 0x00014BC4
		public static string KN_SINH_MADANGKY(byte loai)
		{
			string MaxPatientCode = "";
			StoredProcedure storedProcedure = SPs.KnSinhMadangky(globalVariables.UserName, new int?(Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_SOLUONGSINH_MALUOTKHAM", "200", false))), new int?(Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_GIOIHAN_TUDONGSINH_MALUOTKHAM", "100", false))), new byte?(loai), MaxPatientCode);
			storedProcedure.Execute();
			storedProcedure.OutputValues.ForEach(delegate(object objOutput)
			{
				MaxPatientCode = (string)objOutput;
			});
			return MaxPatientCode;
		}

		// Token: 0x06000154 RID: 340 RVA: 0x00016A58 File Offset: 0x00014C58
		public static string GetThanhToan_TraiTuyen()
		{
			string result = "";
			SqlQuery sqlQuery = new Select().From(SysSystemParameter.Schema).Where(SysSystemParameter.Columns.SName).IsEqualTo("TRAITUYEN");
			SysSystemParameter sysSystemParameter = sqlQuery.ExecuteSingle<SysSystemParameter>();
			if (sysSystemParameter != null)
			{
				result = sysSystemParameter.SValue;
			}
			return result;
		}

		// Token: 0x06000155 RID: 341 RVA: 0x00016AB0 File Offset: 0x00014CB0
		public static string TaoMathanhtoan(DateTime dateTime)
		{
			DataTable dataTable = new DataTable();
			dataTable = SPs.TaoMathanhtoan(new DateTime?(dateTime)).GetDataSet().Tables[0];
			string result;
			if (dataTable.Rows.Count > 0)
			{
				result = dataTable.Rows[0][KcbThanhtoan.Columns.MaThanhtoan].ToString();
			}
			else
			{
				result = "";
			}
			return result;
		}

		// Token: 0x06000156 RID: 342 RVA: 0x00016B20 File Offset: 0x00014D20
		public static string TaomaDongChiTra(DateTime dateTime)
		{
			DataTable dataTable = new DataTable();
			dataTable = SPs.TaoMadongchitra(new DateTime?(dateTime)).GetDataSet().Tables[0];
			string result;
			if (dataTable.Rows.Count > 0)
			{
				result = dataTable.Rows[0][KcbPhieuDct.Columns.MaPhieuDct].ToString();
			}
			else
			{
				result = "";
			}
			return result;
		}

		// Token: 0x06000157 RID: 343 RVA: 0x00016B90 File Offset: 0x00014D90
		public static string MaKieuThanhToan(int PaymentType_ID)
		{
			string result = "";
			switch (PaymentType_ID)
			{
			case 0:
				result = "PHI_DVYC";
				break;
			case 1:
				result = "KHAM";
				break;
			case 2:
				result = "CLS";
				break;
			case 3:
				result = "THUOC";
				break;
			case 4:
				result = "GIUONG";
				break;
			case 5:
				result = "VT";
				break;
			case 6:
				result = "TAMUNG";
				break;
			case 7:
				result = "PHIEU_AN";
				break;
			case 8:
				result = "GOIDV";
				break;
			case 9:
				result = "CPTHEM";
				break;
			case 10:
				result = "SO_KHAM";
				break;
			case 11:
				result = "CONG_TIEM";
				break;
			}
			return result;
		}

		// Token: 0x06000158 RID: 344 RVA: 0x00016C44 File Offset: 0x00014E44
		public static bool KiemtraDungtuyenTraituyen(string vClinicCode)
		{
			DataTable dataTable = new DataTable();
			dataTable = SPs.DmucLaydanhsachNoikcbbd(vClinicCode).GetDataSet().Tables[0];
			bool result;
			if (dataTable.Rows.Count > 0)
			{
				SqlQuery sqlQuery = new SqlQuery().From(SysSystemParameter.Schema).Where(SysSystemParameter.Columns.SName).IsEqualTo("BHYT_NOIDANGKY_KCBBD");
				if (sqlQuery.GetRecordCount() > 0)
				{
					SysSystemParameter sysSystemParameter = sqlQuery.ExecuteSingle<SysSystemParameter>();
					result = sysSystemParameter.SValue.Contains(vClinicCode);
				}
				else
				{
					result = false;
				}
			}
			else
			{
				result = true;
			}
			return result;
		}

		// Token: 0x06000159 RID: 345 RVA: 0x00016CF0 File Offset: 0x00014EF0
		public static DataTable LayDanhSachBenhVien()
		{
			return new Select().From(DmucBenhvien.Schema).ExecuteDataSet().Tables[0];
		}
	}
}
