using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using Janus.Windows.UI;
using Janus.Windows.UI.Tab;
using Microsoft.CSharp.RuntimeBinder;
using Microsoft.Office.Interop.Excel;
using NLog;
using SubSonic;
using VMS.HIS.HLC.ASTM;
using VMS.HIS.KSK.Classess;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.HIS.UCs;
using VNS.HIS.UI.NGOAITRU;
using VNS.Libs;
using VNS.Properties;

namespace VMS.HIS.KSK.Forms
{
	// Token: 0x02000006 RID: 6
	public partial class frm_ImportExcel : Form
	{
		// Token: 0x06000016 RID: 22 RVA: 0x0000355C File Offset: 0x0000175C
		public frm_ImportExcel()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000017 RID: 23 RVA: 0x00003684 File Offset: 0x00001884
		// (set) Token: 0x06000018 RID: 24 RVA: 0x0000369C File Offset: 0x0000189C
		public int Rownumber
		{
			get
			{
				return this.rowNumber;
			}
			set
			{
				this.rowNumber = value;
			}
		}

		// Token: 0x06000019 RID: 25 RVA: 0x000036A8 File Offset: 0x000018A8
		private void cmdConfig_Click(object sender, EventArgs e)
		{
			frm_Properties frm = new frm_Properties(PropertyLib._KCBProperties);
			frm.ShowDialog();
		}

		// Token: 0x0600001A RID: 26 RVA: 0x000036C8 File Offset: 0x000018C8
		private DataTable ProcessObjects(object[,] valueArray)
		{
			DataTable result;
			try
			{
				DataTable dt = new DataTable();
				for (int i = 1; i <= valueArray.GetLength(1); i++)
				{
					dt.Columns.Add((string)valueArray[1, i]);
				}
				object[] singleDValue = new object[valueArray.GetLength(1)];
				for (int j = 2; j <= valueArray.GetLength(0); j++)
				{
					for (int k = 0; k < valueArray.GetLength(1); k++)
					{
						if (valueArray[j, k + 1] != null)
						{
							singleDValue[k] = valueArray[j, k + 1].ToString();
						}
						else
						{
							singleDValue[k] = valueArray[j, k + 1];
						}
					}
					dt.LoadDataRow(singleDValue, LoadOption.PreserveChanges);
				}
				result = dt;
			}
			catch (Exception ex)
			{
				if (globalVariables.IsAdmin)
				{
					Utility.ShowMsg("Lỗi:" + ex.Message);
				}
				result = null;
			}
			return result;
		}

		// Token: 0x0600001B RID: 27 RVA: 0x000037E8 File Offset: 0x000019E8
		private void LoadDataFromFileExcelToGrid(string Path)
		{
			Microsoft.Office.Interop.Excel.Application excelApp = null;
			Workbook workbook = null;
			DataTable dtaTable = new DataTable();
			try
			{
				excelApp = (Microsoft.Office.Interop.Excel.Application)Activator.CreateInstance(Type.GetTypeFromCLSID(new Guid("00024500-0000-0000-C000-000000000046")));
				workbook = excelApp.Workbooks.Open(Path, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value);
				if (frm_ImportExcel.<LoadDataFromFileExcelToGrid>o__SiteContainer0.<>p__Site1 == null)
				{
					frm_ImportExcel.<LoadDataFromFileExcelToGrid>o__SiteContainer0.<>p__Site1 = CallSite<Func<CallSite, object, Worksheet>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(Worksheet), typeof(frm_ImportExcel)));
				}
				Worksheet ws = frm_ImportExcel.<LoadDataFromFileExcelToGrid>o__SiteContainer0.<>p__Site1.Target(frm_ImportExcel.<LoadDataFromFileExcelToGrid>o__SiteContainer0.<>p__Site1, workbook.Sheets.get_Item("Data"));
				Range excelRange = ws.UsedRange;
				if (frm_ImportExcel.<LoadDataFromFileExcelToGrid>o__SiteContainer0.<>p__Site2 == null)
				{
					frm_ImportExcel.<LoadDataFromFileExcelToGrid>o__SiteContainer0.<>p__Site2 = CallSite<Func<CallSite, object, object[,]>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(object[,]), typeof(frm_ImportExcel)));
				}
				object[,] valueArray = frm_ImportExcel.<LoadDataFromFileExcelToGrid>o__SiteContainer0.<>p__Site2.Target(frm_ImportExcel.<LoadDataFromFileExcelToGrid>o__SiteContainer0.<>p__Site2, excelRange.get_Value(XlRangeValueDataType.xlRangeValueDefault));
				this.dt_Excel = this.ProcessObjects(valueArray);
				Utility.AddColumToDataTable(ref this.dt_Excel, "chon", typeof(bool));
				Utility.AddColumToDataTable(ref this.dt_Excel, "_Error", typeof(int));
				Utility.AddColumToDataTable(ref this.dt_Excel, "id_benhnhan", typeof(int));
				Utility.AddColumToDataTable(ref this.dt_Excel, "ten_benhnhan", typeof(string));
				Utility.AddColumToDataTable(ref this.dt_Excel, "ma_luotkham", typeof(string));
				Utility.AddColumToDataTable(ref this.dt_Excel, "id_chidinh", typeof(int));
				Utility.AddColumToDataTable(ref this.dt_Excel, "ma_chidinh", typeof(string));
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
			finally
			{
				if (workbook != null)
				{
					workbook.Close(false, Path, Missing.Value);
					Marshal.ReleaseComObject(workbook);
				}
				workbook = null;
				if (excelApp != null)
				{
					excelApp.Quit();
				}
				excelApp = null;
			}
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00003A78 File Offset: 0x00001C78
		private void cmdChooseFile_Click(object sender, EventArgs e)
		{
			OpenFileDialog ofd = new OpenFileDialog();
			ofd.Filter = "Excel File (*.xls;*.xlsx)|*.xls;*.xlsx|All Files (*.*)|*.*";
			ofd.FilterIndex = 1;
			ofd.RestoreDirectory = true;
			if (ofd.ShowDialog() == DialogResult.OK)
			{
				DataTable m_chidinhbandau = new DataTable();
				this.dtKSK_CSDL = new DataTable();
				this.dt_Excel = new DataTable();
				this.txtSourceFile.Text = ofd.FileName;
				this.LoadDataFromFileExcelToGrid(ofd.FileName);
				this.dtKSK_CSDL = frm_ImportExcel.KSK_LayThongTinBenhNhanTheoSoLo(this.txtSolo.Text).GetDataSet().Tables[0];
				this.GhepDuLieuExcel();
				this.cmdDeletebyLo.Enabled = false;
				this.grdList.DataSource = this.dt_Excel;
			}
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00003BA8 File Offset: 0x00001DA8
		private void GhepDuLieuExcel()
		{
			try
			{
				using (IEnumerator enumerator = this.dt_Excel.Rows.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						DataRow drExcel = (DataRow)enumerator.Current;
						DataRow drCSDL = (from dr in this.dtKSK_CSDL.AsEnumerable()
						where Utility.sDbnull(dr.Field("manv")) == Utility.sDbnull(drExcel["manv"]) && Utility.sDbnull(dr.Field("manv")) != ""
						select dr).FirstOrDefault<DataRow>();
						if (drCSDL != null)
						{
							drExcel["id_benhnhan"] = drCSDL["id_benhnhan"];
							drExcel["ma_luotkham"] = drCSDL["ma_luotkham"];
							drExcel["id_chidinh"] = drCSDL["id_chidinh"];
							drExcel["ma_chidinh"] = drCSDL["ma_chidinh"];
							if (drCSDL["Barcode"] != null)
							{
								drExcel["Barcode"] = drCSDL["Barcode"];
							}
						}
					}
				}
				this.dt_Excel.AcceptChanges();
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00003D48 File Offset: 0x00001F48
		public static StoredProcedure KSK_LayThongTinBenhNhanTheoSoLo(string SoLo)
		{
			StoredProcedure sp = new StoredProcedure("KSK_LayThongTinBenhNhan_TheoSoLo", DataService.GetInstance("ORM"), "dbo");
			sp.Command.AddParameter("@SoLo", SoLo, DbType.String, null, null);
			return sp;
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00003D9C File Offset: 0x00001F9C
		private void LaydanhsachdangkyKcb()
		{
			this.m_dtDangkyPhongkham = SPs.SpLaythongtinkhamTheosolo(Utility.sDbnull(this.txtSolo.Text)).GetDataSet().Tables[0];
			Utility.SetDataSourceForDataGridEx(this.grdPhongkham, this.m_dtDangkyPhongkham, false, true, "", "Id_kham desc");
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00003DF4 File Offset: 0x00001FF4
		private void LayThongTin_Chitiet_CLS()
		{
			this._mDtChitietPhieuCls = SPs.SpLayThongTinChiDinhTheoSoLo(Utility.sDbnull(this.txtSolo.Text, "")).GetDataSet().Tables[0];
			Utility.SetDataSourceForDataGridEx(this.grdChiDinh, this._mDtChitietPhieuCls, false, true, "1=1", "stt_hthi_dichvu,stt_hthi_chitiet," + DmucDichvuclsChitiet.Columns.TenChitietdichvu);
			this.grdChiDinh.MoveFirst();
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00003E68 File Offset: 0x00002068
		private void frm_ImportExcel_Load(object sender, EventArgs e)
		{
			try
			{
				this.dtpNgayNhap.Value = globalVariables.SysDate;
				this.LoadDanhmucchidinh();
				this.NapThongtinDichvuKcb();
				this.LaydanhsachdangkyKcb();
				this.LayThongTin_Chitiet_CLS();
				this.dtDmucKhachHang = new Select().From(KskDmucKhachhang.Schema).ExecuteDataSet().Tables[0];
				this.txtDoanhNghiep.Init(this.dtDmucKhachHang, new List<string>
				{
					KskDmucKhachhang.Columns.IdKhachHang,
					KskDmucKhachhang.Columns.MaKhachHang,
					KskDmucKhachhang.Columns.TenKhachHang
				});
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00003F38 File Offset: 0x00002138
		private void LoadChiDinh()
		{
			try
			{
				this._dtServiceExxcel = new DataTable();
				this._dtPhongKhamExcel = new DataTable();
				if (this._dtServiceExxcel.Columns.Count <= 0)
				{
					this._dtServiceExxcel.Columns.Add("id_chitietdichvu", typeof(int));
					this._dtServiceExxcel.Columns.Add("don_gia", typeof(int));
				}
				if (this._dtPhongKhamExcel.Columns.Count <= 0)
				{
					this._dtPhongKhamExcel.Columns.Add("id_khoaphong", typeof(int));
					this._dtPhongKhamExcel.Columns.Add("ten_phongkham", typeof(string));
					this._dtPhongKhamExcel.Columns.Add("gia_kham", typeof(decimal));
				}
				string path = this.txtSourceFile.Text.Trim();
				frm_ImportExcel._oXl = (Microsoft.Office.Interop.Excel.Application)Activator.CreateInstance(Type.GetTypeFromCLSID(new Guid("00024500-0000-0000-C000-000000000046")));
				frm_ImportExcel._oXl.Visible = false;
				frm_ImportExcel._oXl.DisplayAlerts = false;
				frm_ImportExcel._mWorkBook = frm_ImportExcel._oXl.Workbooks.Open(path, 0, false, 5, "", "", false, XlPlatform.xlWindows, "", true, false, 0, true, false, false);
				frm_ImportExcel._mWorkSheets = frm_ImportExcel._mWorkBook.Worksheets;
				if (frm_ImportExcel.<LoadChiDinh>o__SiteContainer8.<>p__Site9 == null)
				{
					frm_ImportExcel.<LoadChiDinh>o__SiteContainer8.<>p__Site9 = CallSite<Func<CallSite, object, Worksheet>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(Worksheet), typeof(frm_ImportExcel)));
				}
				frm_ImportExcel._mWSheet1 = frm_ImportExcel.<LoadChiDinh>o__SiteContainer8.<>p__Site9.Target(frm_ImportExcel.<LoadChiDinh>o__SiteContainer8.<>p__Site9, frm_ImportExcel._mWorkSheets.get_Item("chidinh"));
				int rowIndex = 2;
				for (;;)
				{
					if (frm_ImportExcel.<LoadChiDinh>o__SiteContainer8.<>p__Site10 == null)
					{
						frm_ImportExcel.<LoadChiDinh>o__SiteContainer8.<>p__Site10 = CallSite<Func<CallSite, object, bool>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(frm_ImportExcel), new CSharpArgumentInfo[]
						{
							CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
						}));
					}
					Func<CallSite, object, bool> target = frm_ImportExcel.<LoadChiDinh>o__SiteContainer8.<>p__Site10.Target;
					CallSite <>p__Site = frm_ImportExcel.<LoadChiDinh>o__SiteContainer8.<>p__Site10;
					if (frm_ImportExcel.<LoadChiDinh>o__SiteContainer8.<>p__Site11 == null)
					{
						frm_ImportExcel.<LoadChiDinh>o__SiteContainer8.<>p__Site11 = CallSite<Func<CallSite, object, int, object>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.BinaryOperation(CSharpBinderFlags.None, ExpressionType.GreaterThan, typeof(frm_ImportExcel), new CSharpArgumentInfo[]
						{
							CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
							CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
						}));
					}
					Func<CallSite, object, int, object> target2 = frm_ImportExcel.<LoadChiDinh>o__SiteContainer8.<>p__Site11.Target;
					CallSite <>p__Site2 = frm_ImportExcel.<LoadChiDinh>o__SiteContainer8.<>p__Site11;
					if (frm_ImportExcel.<LoadChiDinh>o__SiteContainer8.<>p__Site12 == null)
					{
						frm_ImportExcel.<LoadChiDinh>o__SiteContainer8.<>p__Site12 = CallSite<Func<CallSite, Type, object, object>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.InvokeMember(CSharpBinderFlags.None, "Int16Dbnull", null, typeof(frm_ImportExcel), new CSharpArgumentInfo[]
						{
							CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.IsStaticType, null),
							CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
						}));
					}
					if (!target(<>p__Site, target2(<>p__Site2, frm_ImportExcel.<LoadChiDinh>o__SiteContainer8.<>p__Site12.Target(frm_ImportExcel.<LoadChiDinh>o__SiteContainer8.<>p__Site12, typeof(Utility), (frm_ImportExcel._mWSheet1.Cells[rowIndex, 1] as Range).get_Value(Missing.Value)), 0)))
					{
						break;
					}
					if (frm_ImportExcel.<LoadChiDinh>o__SiteContainer8.<>p__Sitea == null)
					{
						frm_ImportExcel.<LoadChiDinh>o__SiteContainer8.<>p__Sitea = CallSite<Func<CallSite, object, int>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.Convert(CSharpBinderFlags.None, typeof(int), typeof(frm_ImportExcel)));
					}
					Func<CallSite, object, int> target3 = frm_ImportExcel.<LoadChiDinh>o__SiteContainer8.<>p__Sitea.Target;
					CallSite <>p__Sitea = frm_ImportExcel.<LoadChiDinh>o__SiteContainer8.<>p__Sitea;
					if (frm_ImportExcel.<LoadChiDinh>o__SiteContainer8.<>p__Siteb == null)
					{
						frm_ImportExcel.<LoadChiDinh>o__SiteContainer8.<>p__Siteb = CallSite<Func<CallSite, Type, object, object>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.InvokeMember(CSharpBinderFlags.None, "Int16Dbnull", null, typeof(frm_ImportExcel), new CSharpArgumentInfo[]
						{
							CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.IsStaticType, null),
							CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
						}));
					}
					int serviceDetailID = target3(<>p__Sitea, frm_ImportExcel.<LoadChiDinh>o__SiteContainer8.<>p__Siteb.Target(frm_ImportExcel.<LoadChiDinh>o__SiteContainer8.<>p__Siteb, typeof(Utility), (frm_ImportExcel._mWSheet1.Cells[rowIndex, 1] as Range).get_Value(Missing.Value)));
					if (frm_ImportExcel.<LoadChiDinh>o__SiteContainer8.<>p__Sitec == null)
					{
						frm_ImportExcel.<LoadChiDinh>o__SiteContainer8.<>p__Sitec = CallSite<Func<CallSite, object, decimal>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.Convert(CSharpBinderFlags.None, typeof(decimal), typeof(frm_ImportExcel)));
					}
					Func<CallSite, object, decimal> target4 = frm_ImportExcel.<LoadChiDinh>o__SiteContainer8.<>p__Sitec.Target;
					CallSite <>p__Sitec = frm_ImportExcel.<LoadChiDinh>o__SiteContainer8.<>p__Sitec;
					if (frm_ImportExcel.<LoadChiDinh>o__SiteContainer8.<>p__Sited == null)
					{
						frm_ImportExcel.<LoadChiDinh>o__SiteContainer8.<>p__Sited = CallSite<Func<CallSite, Type, object, object>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.InvokeMember(CSharpBinderFlags.None, "DecimaltoDbnull", null, typeof(frm_ImportExcel), new CSharpArgumentInfo[]
						{
							CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.IsStaticType, null),
							CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
						}));
					}
					decimal Price = target4(<>p__Sitec, frm_ImportExcel.<LoadChiDinh>o__SiteContainer8.<>p__Sited.Target(frm_ImportExcel.<LoadChiDinh>o__SiteContainer8.<>p__Sited, typeof(Utility), (frm_ImportExcel._mWSheet1.Cells[rowIndex, 3] as Range).get_Value(Missing.Value)));
					if (frm_ImportExcel.<LoadChiDinh>o__SiteContainer8.<>p__Sitee == null)
					{
						frm_ImportExcel.<LoadChiDinh>o__SiteContainer8.<>p__Sitee = CallSite<Func<CallSite, object, string>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.Convert(CSharpBinderFlags.None, typeof(string), typeof(frm_ImportExcel)));
					}
					Func<CallSite, object, string> target5 = frm_ImportExcel.<LoadChiDinh>o__SiteContainer8.<>p__Sitee.Target;
					CallSite <>p__Sitee = frm_ImportExcel.<LoadChiDinh>o__SiteContainer8.<>p__Sitee;
					if (frm_ImportExcel.<LoadChiDinh>o__SiteContainer8.<>p__Sitef == null)
					{
						frm_ImportExcel.<LoadChiDinh>o__SiteContainer8.<>p__Sitef = CallSite<Func<CallSite, Type, object, object>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.InvokeMember(CSharpBinderFlags.None, "sDbnull", null, typeof(frm_ImportExcel), new CSharpArgumentInfo[]
						{
							CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.IsStaticType, null),
							CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
						}));
					}
					string ten_phongkham = target5(<>p__Sitee, frm_ImportExcel.<LoadChiDinh>o__SiteContainer8.<>p__Sitef.Target(frm_ImportExcel.<LoadChiDinh>o__SiteContainer8.<>p__Sitef, typeof(Utility), (frm_ImportExcel._mWSheet1.Cells[rowIndex, 2] as Range).get_Value(Missing.Value)));
					DataRow row_servicedetail = this._dtServiceExxcel.NewRow();
					row_servicedetail["id_chitietdichvu"] = serviceDetailID.ToString();
					row_servicedetail["don_gia"] = Price.ToString();
					this._dtServiceExxcel.Rows.Add(row_servicedetail);
					rowIndex++;
				}
				int rowindexpk = 2;
				for (;;)
				{
					if (frm_ImportExcel.<LoadChiDinh>o__SiteContainer8.<>p__Site19 == null)
					{
						frm_ImportExcel.<LoadChiDinh>o__SiteContainer8.<>p__Site19 = CallSite<Func<CallSite, object, bool>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(frm_ImportExcel), new CSharpArgumentInfo[]
						{
							CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
						}));
					}
					Func<CallSite, object, bool> target6 = frm_ImportExcel.<LoadChiDinh>o__SiteContainer8.<>p__Site19.Target;
					CallSite <>p__Site3 = frm_ImportExcel.<LoadChiDinh>o__SiteContainer8.<>p__Site19;
					if (frm_ImportExcel.<LoadChiDinh>o__SiteContainer8.<>p__Site1a == null)
					{
						frm_ImportExcel.<LoadChiDinh>o__SiteContainer8.<>p__Site1a = CallSite<Func<CallSite, object, int, object>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.BinaryOperation(CSharpBinderFlags.None, ExpressionType.GreaterThan, typeof(frm_ImportExcel), new CSharpArgumentInfo[]
						{
							CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
							CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
						}));
					}
					Func<CallSite, object, int, object> target7 = frm_ImportExcel.<LoadChiDinh>o__SiteContainer8.<>p__Site1a.Target;
					CallSite <>p__Site1a = frm_ImportExcel.<LoadChiDinh>o__SiteContainer8.<>p__Site1a;
					if (frm_ImportExcel.<LoadChiDinh>o__SiteContainer8.<>p__Site1b == null)
					{
						frm_ImportExcel.<LoadChiDinh>o__SiteContainer8.<>p__Site1b = CallSite<Func<CallSite, Type, object, object>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.InvokeMember(CSharpBinderFlags.None, "Int16Dbnull", null, typeof(frm_ImportExcel), new CSharpArgumentInfo[]
						{
							CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.IsStaticType, null),
							CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
						}));
					}
					if (!target6(<>p__Site3, target7(<>p__Site1a, frm_ImportExcel.<LoadChiDinh>o__SiteContainer8.<>p__Site1b.Target(frm_ImportExcel.<LoadChiDinh>o__SiteContainer8.<>p__Site1b, typeof(Utility), (frm_ImportExcel._mWSheet1.Cells[rowindexpk, 5] as Range).get_Value(Missing.Value)), 0)))
					{
						break;
					}
					if (frm_ImportExcel.<LoadChiDinh>o__SiteContainer8.<>p__Site13 == null)
					{
						frm_ImportExcel.<LoadChiDinh>o__SiteContainer8.<>p__Site13 = CallSite<Func<CallSite, object, int>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.Convert(CSharpBinderFlags.None, typeof(int), typeof(frm_ImportExcel)));
					}
					Func<CallSite, object, int> target8 = frm_ImportExcel.<LoadChiDinh>o__SiteContainer8.<>p__Site13.Target;
					CallSite <>p__Site4 = frm_ImportExcel.<LoadChiDinh>o__SiteContainer8.<>p__Site13;
					if (frm_ImportExcel.<LoadChiDinh>o__SiteContainer8.<>p__Site14 == null)
					{
						frm_ImportExcel.<LoadChiDinh>o__SiteContainer8.<>p__Site14 = CallSite<Func<CallSite, Type, object, object>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.InvokeMember(CSharpBinderFlags.None, "Int16Dbnull", null, typeof(frm_ImportExcel), new CSharpArgumentInfo[]
						{
							CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.IsStaticType, null),
							CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
						}));
					}
					int departmentID = target8(<>p__Site4, frm_ImportExcel.<LoadChiDinh>o__SiteContainer8.<>p__Site14.Target(frm_ImportExcel.<LoadChiDinh>o__SiteContainer8.<>p__Site14, typeof(Utility), (frm_ImportExcel._mWSheet1.Cells[rowindexpk, 5] as Range).get_Value(Missing.Value)));
					if (frm_ImportExcel.<LoadChiDinh>o__SiteContainer8.<>p__Site15 == null)
					{
						frm_ImportExcel.<LoadChiDinh>o__SiteContainer8.<>p__Site15 = CallSite<Func<CallSite, object, decimal>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.Convert(CSharpBinderFlags.None, typeof(decimal), typeof(frm_ImportExcel)));
					}
					Func<CallSite, object, decimal> target9 = frm_ImportExcel.<LoadChiDinh>o__SiteContainer8.<>p__Site15.Target;
					CallSite <>p__Site5 = frm_ImportExcel.<LoadChiDinh>o__SiteContainer8.<>p__Site15;
					if (frm_ImportExcel.<LoadChiDinh>o__SiteContainer8.<>p__Site16 == null)
					{
						frm_ImportExcel.<LoadChiDinh>o__SiteContainer8.<>p__Site16 = CallSite<Func<CallSite, Type, object, object>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.InvokeMember(CSharpBinderFlags.None, "DecimaltoDbnull", null, typeof(frm_ImportExcel), new CSharpArgumentInfo[]
						{
							CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.IsStaticType, null),
							CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
						}));
					}
					decimal giakham = target9(<>p__Site5, frm_ImportExcel.<LoadChiDinh>o__SiteContainer8.<>p__Site16.Target(frm_ImportExcel.<LoadChiDinh>o__SiteContainer8.<>p__Site16, typeof(Utility), (frm_ImportExcel._mWSheet1.Cells[rowindexpk, 7] as Range).get_Value(Missing.Value)));
					if (frm_ImportExcel.<LoadChiDinh>o__SiteContainer8.<>p__Site17 == null)
					{
						frm_ImportExcel.<LoadChiDinh>o__SiteContainer8.<>p__Site17 = CallSite<Func<CallSite, object, string>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.Convert(CSharpBinderFlags.None, typeof(string), typeof(frm_ImportExcel)));
					}
					Func<CallSite, object, string> target10 = frm_ImportExcel.<LoadChiDinh>o__SiteContainer8.<>p__Site17.Target;
					CallSite <>p__Site6 = frm_ImportExcel.<LoadChiDinh>o__SiteContainer8.<>p__Site17;
					if (frm_ImportExcel.<LoadChiDinh>o__SiteContainer8.<>p__Site18 == null)
					{
						frm_ImportExcel.<LoadChiDinh>o__SiteContainer8.<>p__Site18 = CallSite<Func<CallSite, Type, object, object>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.InvokeMember(CSharpBinderFlags.None, "sDbnull", null, typeof(frm_ImportExcel), new CSharpArgumentInfo[]
						{
							CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.IsStaticType, null),
							CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
						}));
					}
					string ten_phongkham = target10(<>p__Site6, frm_ImportExcel.<LoadChiDinh>o__SiteContainer8.<>p__Site18.Target(frm_ImportExcel.<LoadChiDinh>o__SiteContainer8.<>p__Site18, typeof(Utility), (frm_ImportExcel._mWSheet1.Cells[rowindexpk, 6] as Range).get_Value(Missing.Value)));
					DataRow row_phongkham = this._dtPhongKhamExcel.NewRow();
					row_phongkham["id_khoaphong"] = departmentID.ToString();
					row_phongkham["ten_phongkham"] = ten_phongkham;
					row_phongkham["gia_kham"] = giakham.ToString();
					this._dtPhongKhamExcel.Rows.Add(row_phongkham);
					rowindexpk++;
				}
				Control control = this.txtSolo;
				if (frm_ImportExcel.<LoadChiDinh>o__SiteContainer8.<>p__Site1c == null)
				{
					frm_ImportExcel.<LoadChiDinh>o__SiteContainer8.<>p__Site1c = CallSite<Func<CallSite, object, string>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.Convert(CSharpBinderFlags.None, typeof(string), typeof(frm_ImportExcel)));
				}
				Func<CallSite, object, string> target11 = frm_ImportExcel.<LoadChiDinh>o__SiteContainer8.<>p__Site1c.Target;
				CallSite <>p__Site1c = frm_ImportExcel.<LoadChiDinh>o__SiteContainer8.<>p__Site1c;
				if (frm_ImportExcel.<LoadChiDinh>o__SiteContainer8.<>p__Site1d == null)
				{
					frm_ImportExcel.<LoadChiDinh>o__SiteContainer8.<>p__Site1d = CallSite<Func<CallSite, frm_ImportExcel, object, object>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.InvokeMember(CSharpBinderFlags.InvokeSimpleName, "ExcellCellToString", null, typeof(frm_ImportExcel), new CSharpArgumentInfo[]
					{
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
					}));
				}
				control.Text = target11(<>p__Site1c, frm_ImportExcel.<LoadChiDinh>o__SiteContainer8.<>p__Site1d.Target(frm_ImportExcel.<LoadChiDinh>o__SiteContainer8.<>p__Site1d, this, frm_ImportExcel._mWSheet1.Cells[2, 4]));
			}
			catch (Exception exception)
			{
				Utility.ShowMsg("Lỗi:" + exception.Message);
			}
			finally
			{
				frm_ImportExcel._mWorkBook.Close(Missing.Value, Missing.Value, Missing.Value);
				frm_ImportExcel._oXl.Quit();
				GC.WaitForPendingFinalizers();
				GC.Collect();
				GC.WaitForPendingFinalizers();
				GC.Collect();
			}
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00004AE8 File Offset: 0x00002CE8
		private string ExcellCellToString(object objCell)
		{
			string result;
			try
			{
				Range range = objCell as Range;
				if (frm_ImportExcel.<ExcellCellToString>o__SiteContainer1e.<>p__Site1f == null)
				{
					frm_ImportExcel.<ExcellCellToString>o__SiteContainer1e.<>p__Site1f = CallSite<Func<CallSite, object, string>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.Convert(CSharpBinderFlags.None, typeof(string), typeof(frm_ImportExcel)));
				}
				Func<CallSite, object, string> target = frm_ImportExcel.<ExcellCellToString>o__SiteContainer1e.<>p__Site1f.Target;
				CallSite <>p__Site1f = frm_ImportExcel.<ExcellCellToString>o__SiteContainer1e.<>p__Site1f;
				if (frm_ImportExcel.<ExcellCellToString>o__SiteContainer1e.<>p__Site20 == null)
				{
					frm_ImportExcel.<ExcellCellToString>o__SiteContainer1e.<>p__Site20 = CallSite<Func<CallSite, object, object>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.InvokeMember(CSharpBinderFlags.None, "ToString", null, typeof(frm_ImportExcel), new CSharpArgumentInfo[]
					{
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
					}));
				}
				result = target(<>p__Site1f, frm_ImportExcel.<ExcellCellToString>o__SiteContainer1e.<>p__Site20.Target(frm_ImportExcel.<ExcellCellToString>o__SiteContainer1e.<>p__Site20, range.get_Value(Missing.Value)));
			}
			catch (Exception)
			{
				result = string.Empty;
			}
			return result;
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00004BB8 File Offset: 0x00002DB8
		private string ChuanHoaChuoi(string sValue)
		{
			sValue = sValue.Trim();
			sValue = sValue.Replace("'", "");
			return sValue;
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00004BE8 File Offset: 0x00002DE8
		private KcbDanhsachBenhnhan TaoBenhnhan(GridEXRow row)
		{
			int namsinh = DateTime.Now.Year;
			DateTime ngay_sinh = DateTime.Now;
			this.objBenhnhan = new KcbDanhsachBenhnhan();
			this.objBenhnhan.IdBenhnhan = Utility.Int64Dbnull(row.Cells["id_benhnhan"].Value, -1);
			this.objBenhnhan.TenBenhnhan = Utility.sDbnull(row.Cells["ten_benhnhan"].Value, "");
			this.objBenhnhan.DiaChi = Utility.sDbnull(row.Cells["DIACHI"].Value, "");
			this.objBenhnhan.DiachiBhyt = Utility.sDbnull(row.Cells["DIACHI"].Value, "");
			this.objBenhnhan.DienThoai = Utility.sDbnull(row.Cells["SDT"].Value, "").Trim();
			this.objBenhnhan.Email = "";
			this.objBenhnhan.SoTiemchungQg = "";
			this.objBenhnhan.NguoiLienhe = "";
			this.objBenhnhan.NgayTao = new DateTime?(globalVariables.SysDate);
			this.objBenhnhan.NguoiTao = globalVariables.UserName;
			this.objBenhnhan.NguonGoc = "KSK";
			this.objBenhnhan.Cmt = Utility.sDbnull(row.Cells["CMT"].Value, "");
			this.objBenhnhan.CoQuan = Utility.sDbnull(row.Cells["CO_QUAN"].Value, "");
			this.objBenhnhan.NgheNghiep = "";
			this.objBenhnhan.GioiTinh = ((Utility.sDbnull(row.Cells["GIOI_TINH"].Value, "").Trim() == "F") ? "Nữ" : "Nam");
			this.objBenhnhan.IdGioitinh = new byte?(Utility.ByteDbnull((Utility.sDbnull(row.Cells["GIOI_TINH"].Value, "") == "Nam") ? 1 : 0));
			this.objBenhnhan.KieuBenhnhan = new byte?(3);
			string sNgaySinh = Utility.sDbnull(row.Cells["nam_sinh"].Value, "");
			this.objBenhnhan.SoLo = Utility.sDbnull(this.txtSolo.Text.Trim());
			this.objBenhnhan.MaBenhnhan = Utility.sDbnull(row.Cells["MaNV"].Value, "");
			if (!string.IsNullOrEmpty(sNgaySinh))
			{
				if (sNgaySinh.TrimStart(new char[0]).TrimEnd(new char[0]) == "")
				{
					namsinh = globalVariables.SysDate.Year;
					ngay_sinh = new DateTime(namsinh, 1, 1);
				}
				if (sNgaySinh.TrimStart(new char[0]).TrimEnd(new char[0]).Length == 4)
				{
					namsinh = Utility.Int32Dbnull(sNgaySinh, globalVariables.SysDate.Year);
					ngay_sinh = new DateTime(namsinh, 1, 1);
				}
				else
				{
					ngay_sinh = Convert.ToDateTime(sNgaySinh);
					namsinh = ngay_sinh.Year;
				}
			}
			this.objBenhnhan.NgaySinh = new DateTime?(ngay_sinh);
			this.objBenhnhan.NamSinh = new short?(Utility.Int16Dbnull(namsinh));
			if (this.m_enAction == action.Insert)
			{
				this.objBenhnhan.NgayTiepdon = this.dtpNgayNhap.Value;
				this.objBenhnhan.NguoiTao = globalVariables.UserName;
				this.objBenhnhan.IpMaytao = globalVariables.gv_strIPAddress;
				this.objBenhnhan.TenMaytao = globalVariables.gv_strComputerName;
			}
			if (this.m_enAction == action.Update)
			{
				this.objBenhnhan.NgaySua = new DateTime?(globalVariables.SysDate);
				this.objBenhnhan.NguoiSua = globalVariables.UserName;
				this.objBenhnhan.NgayTiepdon = this.dtpNgayNhap.Value;
				this.objBenhnhan.IpMaysua = globalVariables.gv_strIPAddress;
				this.objBenhnhan.TenMaysua = globalVariables.gv_strComputerName;
			}
			this.objBenhnhan.DanToc = "01";
			return this.objBenhnhan;
		}

		// Token: 0x06000026 RID: 38 RVA: 0x000050A4 File Offset: 0x000032A4
		private KcbLuotkham TaoLuotkham(GridEXRow row)
		{
			KcbLuotkham result;
			try
			{
				this.objLuotkham = new KcbLuotkham();
				this.objLuotkham.MaLuotkham = Utility.sDbnull(row.Cells["ma_luotkham"].Value, "");
				this.objLuotkham.KieuKham = "KDN";
				this.objLuotkham.MaKhoaThuchien = globalVariables.MA_KHOA_THIEN;
				this.objLuotkham.Noitru = new byte?(0);
				this.objLuotkham.IdDoituongKcb = 3;
				this.objLuotkham.IdLoaidoituongKcb = new byte?(2);
				this.objLuotkham.MaDoituongKcb = "KSK";
				this.objLuotkham.Locked = 0;
				this.objLuotkham.HienthiBaocao = 1;
				this.objLuotkham.TrangthaiCapcuu = new int?(0);
				this.objLuotkham.IdKhoatiepnhan = new short?(globalVariables.idKhoatheoMay);
				this.objLuotkham.NguoiTao = globalVariables.UserName;
				this.objLuotkham.NgayTao = globalVariables.SysDate;
				this.objLuotkham.Cmt = Utility.sDbnull(row.Cells["CMT"].Value, "").Trim();
				this.objLuotkham.DiaChi = Utility.sDbnull(row.Cells["DIACHI"].Value, "").Trim();
				this.objLuotkham.CachTao = new byte?(0);
				this.objLuotkham.SoBenhAn = "";
				this.objLuotkham.Email = "";
				this.objLuotkham.NoiGioithieu = Utility.sDbnull(this.txtDoanhNghiep.Text);
				this.objLuotkham.NhomBenhnhan = "KSK";
				this.objLuotkham.GiayBhyt = new byte?(0);
				this.objLuotkham.DungTuyen = new byte?(0);
				this.objLuotkham.IdBenhvienDen = new short?(-1);
				this.objLuotkham.TthaiChuyenden = new byte?(1);
				this.objLuotkham.SolanKham = new short?(1);
				this.objLuotkham.TrieuChung = "";
				this.objLuotkham.ChandoanChuyenden = "";
				this.objLuotkham.MaLuotkham = Utility.sDbnull(row.Cells["ma_luotkham"].Value, "");
				this.objLuotkham.IdBenhnhan = Utility.Int64Dbnull(this.objBenhnhan.IdBenhnhan, -1);
				DmucDoituongkcb objectType = ReadOnlyRecord<DmucDoituongkcb>.FetchByID((int)this.objLuotkham.IdDoituongKcb);
				if (objectType != null)
				{
					this.objLuotkham.MaDoituongKcb = Utility.sDbnull(objectType.MaDoituongKcb, "");
				}
				if (this.m_enAction == action.Update)
				{
					this.objLuotkham.NgayTiepdon = this.dtpNgayNhap.Value;
					this.objLuotkham.NguoiSua = globalVariables.UserName;
					this.objLuotkham.NgaySua = new DateTime?(globalVariables.SysDate);
					this.objLuotkham.IpMaysua = globalVariables.gv_strIPAddress;
					this.objLuotkham.TenMaysua = globalVariables.gv_strComputerName;
				}
				if (this.m_enAction == action.Add || this.m_enAction == action.Insert)
				{
					this.objLuotkham.NgayTiepdon = this.dtpNgayNhap.Value;
					this.objLuotkham.NguoiTiepdon = globalVariables.UserName;
					this.objLuotkham.IpMaytao = globalVariables.gv_strIPAddress;
					this.objLuotkham.TenMaytao = globalVariables.gv_strComputerName;
				}
				this.objLuotkham.PtramBhytGoc = new decimal?(0m);
				this.objLuotkham.PtramBhyt = new decimal?(0m);
				result = this.objLuotkham;
			}
			catch (Exception ex)
			{
				Utility.CatchException("Lỗi khi tạo thông tin lượt khám", ex);
				result = null;
			}
			return result;
		}

		// Token: 0x06000027 RID: 39 RVA: 0x000054BC File Offset: 0x000036BC
		private KcbChidinhcl Taophieuchidinh(GridEXRow row)
		{
			this.objphieuchidinh = new KcbChidinhcl();
			this.objphieuchidinh.IdChidinh = (long)Utility.Int32Dbnull(row.Cells["id_chidinh"].Value.ToString());
			this.objphieuchidinh.MaChidinh = Utility.sDbnull(row.Cells["ma_chidinh"].Value.ToString());
			this.objphieuchidinh.IdKham = new long?(-1L);
			this.objphieuchidinh.IdBuongGiuong = new long?(-1L);
			this.objphieuchidinh.IdDieutri = new long?(-1L);
			this.objphieuchidinh.MaLuotkham = this.objLuotkham.MaLuotkham;
			this.objphieuchidinh.IdBenhnhan = this.objLuotkham.IdBenhnhan;
			this.objphieuchidinh.Barcode = row.Cells["Barcode"].Value.ToString();
			this.objphieuchidinh.NgayChidinh = this.dtpNgayNhap.Value;
			this.objphieuchidinh.TrangthaiThanhtoan = 0;
			this.objphieuchidinh.NguoiTao = globalVariables.UserName;
			this.objphieuchidinh.NgayTao = new DateTime?(globalVariables.SysDate);
			this.objphieuchidinh.IpMaytao = globalVariables.gv_strIPAddress;
			this.objphieuchidinh.IdDoituongKcb = new short?(this.objLuotkham.IdDoituongKcb);
			this.objphieuchidinh.MaDoituongKcb = this.objLuotkham.MaDoituongKcb;
			this.objphieuchidinh.MaKhoaChidinh = this.objLuotkham.MaKhoaThuchien;
			this.objphieuchidinh.TrangThai = new byte?(0);
			this.objphieuchidinh.Noitru = new byte?(0);
			this.objphieuchidinh.KieuChidinh = new byte?(5);
			return this.objphieuchidinh;
		}

		// Token: 0x06000028 RID: 40 RVA: 0x000056A0 File Offset: 0x000038A0
		private KcbChidinhclsChitiet[] TaoChitietchidinh(GridEXRow row)
		{
			int i = 0;
			foreach (GridEXRow gridExRow in this.grdChiDinh.GetDataRows())
			{
				if (gridExRow.RowType == RowType.Record)
				{
					i++;
				}
			}
			int idx = 0;
			KcbChidinhclsChitiet[] arrAssignDetail = new KcbChidinhclsChitiet[i];
			foreach (GridEXRow gridExRow in this.grdChiDinh.GetDataRows())
			{
				if (gridExRow.RowType == RowType.Record)
				{
					arrAssignDetail[idx] = new KcbChidinhclsChitiet();
					if (Utility.Int64Dbnull(gridExRow.Cells[KcbChidinhclsChitiet.Columns.IdChitietchidinh].Value, -1) > 0L)
					{
						arrAssignDetail[idx].IsLoaded = true;
						arrAssignDetail[idx].IsNew = false;
						arrAssignDetail[idx].MarkOld();
						arrAssignDetail[idx].IdChitietchidinh = Utility.Int64Dbnull(gridExRow.Cells[KcbChidinhclsChitiet.Columns.IdChitietchidinh].Value, -1);
					}
					else
					{
						arrAssignDetail[idx].IsNew = true;
					}
					arrAssignDetail[idx].IdChidinh = (long)Utility.Int32Dbnull(row.Cells["id_chidinh"], -1);
					arrAssignDetail[idx].NguoiTao = globalVariables.UserName;
					arrAssignDetail[idx].IdDichvu = new short?(Utility.Int16Dbnull(gridExRow.Cells[KcbChidinhclsChitiet.Columns.IdDichvu].Value, -1));
					arrAssignDetail[idx].IdChitietdichvu = (int)Utility.Int16Dbnull(gridExRow.Cells[KcbChidinhclsChitiet.Columns.IdChitietdichvu].Value, -1);
					arrAssignDetail[idx].SoLuong = new decimal?(Utility.Int16Dbnull(gridExRow.Cells[KcbChidinhclsChitiet.Columns.SoLuong].Value, 1));
					arrAssignDetail[idx].DonGia = new decimal?(Utility.DecimaltoDbnull(gridExRow.Cells[KcbChidinhclsChitiet.Columns.DonGia].Value, 0));
					arrAssignDetail[idx].PhuThu = new decimal?(Utility.DecimaltoDbnull(gridExRow.Cells[KcbChidinhclsChitiet.Columns.PhuThu].Value, 0));
					arrAssignDetail[idx].HienthiBaocao = 0;
					arrAssignDetail[idx].TrangthaiBhyt = new byte?(0);
					arrAssignDetail[idx].TrangthaiHuy = new byte?(0);
					arrAssignDetail[idx].IdLoaichidinh = new byte?(0);
					arrAssignDetail[idx].LoaiChietkhau = new byte?(0);
					arrAssignDetail[idx].TrangThai = new byte?(0);
					arrAssignDetail[idx].TrangthaiThanhtoan = new byte?(Utility.ByteDbnull(gridExRow.Cells[KcbChidinhclsChitiet.Columns.TrangthaiThanhtoan].Value, 0));
					arrAssignDetail[idx].NgayTao = new DateTime?(globalVariables.SysDate);
					arrAssignDetail[idx].TuTuc = new byte?(Utility.ByteDbnull(gridExRow.Cells[KcbChidinhclsChitiet.Columns.TuTuc].Value, 0));
					arrAssignDetail[idx].MadoituongGia = Utility.sDbnull(gridExRow.Cells[KcbChidinhclsChitiet.Columns.MadoituongGia].Value, this.objLuotkham.MaDoituongKcb);
					arrAssignDetail[idx].IdThanhtoan = new long?((long)Utility.Int32Dbnull(gridExRow.Cells[KcbChidinhclsChitiet.Columns.IdThanhtoan].Value, -1));
					arrAssignDetail[idx].PtramBhyt = new decimal?(0m);
					arrAssignDetail[idx].PtramBhytGoc = new decimal?(0m);
					arrAssignDetail[idx].BhytChitra = new decimal?(0m);
					arrAssignDetail[idx].BnhanChitra = new decimal?(Utility.DecimaltoDbnull(gridExRow.Cells[KcbChidinhclsChitiet.Columns.DonGia].Value, 0));
					arrAssignDetail[idx].IpMaysua = globalVariables.gv_strIPAddress;
					arrAssignDetail[idx].TenMaysua = globalVariables.gv_strComputerName;
					arrAssignDetail[idx].IpMaytao = globalVariables.gv_strIPAddress;
					arrAssignDetail[idx].TenMaytao = globalVariables.gv_strComputerName;
					idx++;
				}
			}
			return arrAssignDetail;
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00005AE8 File Offset: 0x00003CE8
		private bool CheckValiData()
		{
			bool bRet = true;
			try
			{
				List<string> lstBarCode = (from e in this.grdList.GetCheckedRows()
				select e.Cells[KcbChidinhcl.Columns.Barcode].Value.ToString()).ToList<string>();
				if (this.grdList.RowCount == 0)
				{
					Utility.ShowMsg("Không có thông tin bệnh nhân", "Thông báo");
					this.tabKSK.SelectedIndex = 0;
					this.txtSourceFile.Focus();
					bRet = false;
				}
				else if (this.grdChiDinh.RowCount == 0)
				{
					Utility.ShowMsg("Không có thông tin chỉ định. Kiểm tra lại");
					this.tabKSK.SelectedIndex = 1;
					bRet = false;
				}
				if (!this.grdList.GetCheckedRows().Any<GridEXRow>())
				{
					Utility.ShowMsg("Bạn cần chọn các bệnh nhân đẩy vào hệ thống", "Thông báo");
					this.tabKSK.SelectedIndex = 0;
					this.grdList.Focus();
					bRet = false;
				}
				SqlQuery solo = new Select().From(KcbDanhsachBenhnhan.Schema).Where(KcbDanhsachBenhnhan.Columns.SoLo).IsEqualTo(this.txtSolo.Text.Trim());
				if (this.txtSolo.Text.Trim() == "")
				{
					Utility.ShowMsg("Bạn cần chọn các bệnh nhân đẩy vào hệ thống", "Thông báo");
					this.tabKSK.SelectedIndex = 0;
					this.grdList.Focus();
					bRet = false;
				}
			}
			catch (Exception)
			{
				bRet = false;
			}
			return bRet;
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00005CA4 File Offset: 0x00003EA4
		private KcbDangkyKcb TaoDangkyKCB()
		{
			KcbDangkyKcb objRegExam = new KcbDangkyKcb();
			DmucDichvukcb objDichvuKcb = ReadOnlyRecord<DmucDichvukcb>.FetchByID(Utility.Int32Dbnull(this.cboKieuKham.Value, -1));
			DmucKhoaphong objdepartment = new Select().From(DmucKhoaphong.Schema).Where(DmucKhoaphong.IdKhoaphongColumn).IsEqualTo(Utility.Int32Dbnull(this.txtIDPkham, -1)).ExecuteSingle<DmucKhoaphong>();
			if (objDichvuKcb != null)
			{
				objRegExam.IdDichvuKcb = new short?(Utility.Int16Dbnull(objDichvuKcb.IdDichvukcb, -1));
				objRegExam.IdKieukham = new int?(10);
				objRegExam.NhomBaocao = "KSK";
				objRegExam.DonGia = Utility.DecimaltoDbnull(objDichvuKcb.DonGia, 0);
				objRegExam.MadoituongGia = "KSK";
				objRegExam.NguoiTao = globalVariables.UserName;
				objRegExam.LaPhidichvukemtheo = new byte?(0);
				objRegExam.SttKham = new short?(-1);
				objRegExam.SttKham = new short?(THU_VIEN_CHUNG.LaySothutuKCB(Utility.Int32Dbnull(objDichvuKcb.IdPhongkham, -1)));
				objRegExam.IdCha = new long?(-1L);
				if (objdepartment != null)
				{
					objRegExam.IdKhoakcb = new short?(objdepartment.IdKhoaphong);
					objRegExam.MaPhongStt = objdepartment.MaPhongStt;
				}
				objRegExam.IdLoaidoituongkcb = new byte?(3);
				objRegExam.MaDoituongkcb = "KSK";
				objRegExam.IdDoituongkcb = new short?(3);
				if (Utility.Int16Dbnull(objDichvuKcb.IdPhongkham, -1) > -1)
				{
					objRegExam.IdPhongkham = new short?(Utility.Int16Dbnull(objDichvuKcb.IdPhongkham, -1));
				}
				else
				{
					objRegExam.IdPhongkham = new short?(Utility.Int16Dbnull(this.txtIDPkham.Text, -1));
				}
				objRegExam.PhuThu = new decimal?(0m);
				if (!THU_VIEN_CHUNG.IsBaoHiem(objRegExam.IdLoaidoituongkcb))
				{
					objRegExam.PhuThu = new decimal?(0m);
				}
				objRegExam.NgayDangky = new DateTime?(globalVariables.SysDate);
				objRegExam.IdBenhnhan = Utility.Int64Dbnull(this.objLuotkham.IdBenhnhan);
				objRegExam.TrangthaiThanhtoan = 0;
				objRegExam.TrangthaiHuy = new byte?(0);
				objRegExam.Noitru = new byte?(0);
				objRegExam.TrangthaiIn = new byte?(0);
				objRegExam.TrangThai = new byte?(0);
				objRegExam.IpMaytao = globalVariables.gv_strIPAddress;
				objRegExam.TenMaytao = globalVariables.gv_strComputerName;
				objRegExam.TuTuc = new byte?(0);
				objRegExam.MaKhoaThuchien = globalVariables.MA_KHOA_THIEN;
				objRegExam.TenDichvuKcb = objDichvuKcb.TenDichvukcb;
				objRegExam.NgayTiepdon = new DateTime?(globalVariables.SysDate);
				objRegExam.MaLuotkham = Utility.sDbnull(this.objLuotkham.MaLuotkham, "");
				if (THU_VIEN_CHUNG.IsNgoaiGio())
				{
					objRegExam.KhamNgoaigio = new byte?(1);
					objRegExam.DonGia = Utility.DecimaltoDbnull(objDichvuKcb.DongiaNgoaigio, 0);
					objRegExam.PhuThu = new decimal?(0m);
				}
				else
				{
					objRegExam.KhamNgoaigio = new byte?(0);
				}
			}
			else
			{
				objRegExam = null;
			}
			return objRegExam;
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00006008 File Offset: 0x00004208
		public void LogText(string sLogText, Color sActionColor)
		{
			try
			{
				if (base.InvokeRequired)
				{
					base.Invoke(new frm_ImportExcel.AddLog(this.LogText), new object[]
					{
						sLogText,
						sActionColor
					});
				}
				else
				{
					this.AddAction(sLogText, sActionColor);
					this.rtxtLogs.AppendText("\r\n");
				}
			}
			catch
			{
			}
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00006088 File Offset: 0x00004288
		private void AddAction(string sLogText, Color color)
		{
			if (sLogText.Length > 0)
			{
				Color oldColor = this.rtxtLogs.SelectionColor;
				this.rtxtLogs.SelectionLength = 0;
				this.rtxtLogs.SelectionStart = this.rtxtLogs.Text.Length;
				this.rtxtLogs.SelectionColor = color;
				this.rtxtLogs.SelectionFont = new Font(this.rtxtLogs.SelectionFont, FontStyle.Bold);
				this.rtxtLogs.AppendText(sLogText);
				this.rtxtLogs.SelectionColor = oldColor;
			}
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00006124 File Offset: 0x00004324
		private void cmdImportToHis_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.CheckValiData())
				{
					this.tabKSK.SelectedIndex = 0;
					string errMsg = "";
					Utility.ResetProgressBar(this.prgBar, this.grdList.GetCheckedRows().Count<GridEXRow>(), true);
					foreach (GridEXRow row in this.grdList.GetCheckedRows())
					{
						if (Utility.sDbnull(row.Cells["ma_luotkham"].Value, "") != "")
						{
							this.LogText(string.Format("{0}. Thông tin bệnh nhân {1} đã có trong hệ thống!", row.RowIndex + 1, Utility.sDbnull(row.Cells["ma_luotkham"].Value, "")), Color.Red);
						}
						else
						{
							this.m_enAction = action.Insert;
							KcbDanhsachBenhnhan objdanhsachbenhnhan = this.TaoBenhnhan(row);
							KcbLuotkham objluotkham = this.TaoLuotkham(row);
							KcbChidinhcl objchidinh = this.Taophieuchidinh(row);
							KcbChidinhclsChitiet[] objchidinhchitiet = this.TaoChitietchidinh(row);
							KcbDangkyKcb objDangkyKcb = this.TaoDangkyKCB();
							ActionResult actionResult = BussinessKSK.Thembenhnhan(objdanhsachbenhnhan, objluotkham, objchidinh, objDangkyKcb, objchidinhchitiet, ref errMsg);
							ActionResult actionResult2 = actionResult;
							if (actionResult2 != ActionResult.Error)
							{
								if (actionResult2 == ActionResult.Success)
								{
									if (objchidinh != null)
									{
										row.BeginEdit();
										row.Cells["id_chidinh"].Value = Utility.sDbnull(objchidinh.IdChidinh);
										row.Cells["ma_chidinh"].Value = Utility.sDbnull(objchidinh.MaChidinh);
										row.Cells["ma_luotkham"].Value = Utility.sDbnull(objchidinh.MaLuotkham);
										row.Cells["id_benhnhan"].Value = Utility.sDbnull(objchidinh.IdBenhnhan);
										row.EndEdit();
									}
									this.LogText(string.Format("{0}. {1}   - - - Có mã lần khám là {2}  - - -   có mã chỉ định là: {3}", new object[]
									{
										row.RowIndex + 1,
										errMsg,
										Utility.sDbnull(objchidinh.MaLuotkham),
										Utility.sDbnull(objchidinh.MaChidinh)
									}), Color.DarkBlue);
								}
							}
							else
							{
								this.LogText(errMsg, Color.Red);
							}
						}
						this.SetValue4Prg(this.prgBar, 1);
						System.Windows.Forms.Application.DoEvents();
						row.IsChecked = false;
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Import dữ liệu không thành công" + ex.Message);
			}
		}

		// Token: 0x0600002E RID: 46 RVA: 0x000063F0 File Offset: 0x000045F0
		private void SetValue4Prg(ProgressBar Prg, int _Value)
		{
			try
			{
				if (Prg.InvokeRequired)
				{
					Prg.Invoke(new frm_ImportExcel.SetPrgValue(this.SetValue4Prg), new object[]
					{
						Prg,
						_Value
					});
				}
				else
				{
					if (Prg.Value + _Value <= Prg.Maximum)
					{
						Prg.Value += _Value;
					}
					Prg.Refresh();
					Thread.Sleep(10);
				}
			}
			catch (Exception ex)
			{
				if (globalVariables.IsAdmin)
				{
					Utility.ShowMsg("Lỗi:" + ex.Message);
				}
			}
		}

		// Token: 0x0600002F RID: 47 RVA: 0x000064D0 File Offset: 0x000046D0
		private void cmdSentToLis_Click(object sender, EventArgs e)
		{
			try
			{
				List<string> lstIdchidinhchitiet = new List<string>();
				Utility.ResetProgressBar(this.prgBar, this.grdList.GetCheckedRows().Count<GridEXRow>(), true);
				foreach (GridEXRow row in this.grdList.GetDataRows())
				{
					SubSonic.Constraint constraint = new Update(KcbChidinhclsChitiet.Schema).Set(KcbChidinhclsChitiet.Columns.NgaySua).EqualTo(globalVariables.SysDate).Set(KcbChidinhclsChitiet.Columns.NguoiSua).EqualTo(globalVariables.UserName).Set(KcbChidinhclsChitiet.Columns.TrangThai).EqualTo(1).Where(KcbChidinhclsChitiet.Columns.TrangThai);
					object[] array = new object[2];
					array[0] = 0;
					int result = constraint.In(array).And(KcbChidinhclsChitiet.Columns.IdBenhnhan).IsEqualTo(row.Cells["id_benhnhan"].Value).And(KcbChidinhclsChitiet.Columns.MaLuotkham).IsEqualTo(row.Cells["ma_luotkham"].Value).And(KcbChidinhclsChitiet.Columns.IdChidinh).IsEqualTo(row.Cells["id_chidinh"].Value).Execute();
					this.log.Trace("");
					DataSet dsData = SPs.HisLisLaydulieuchuyensangLisKsk(this.dtpNgayNhap.Value.ToString("dd/MM/yyyy"), new long?(Utility.Int64Dbnull(row.Cells["id_benhnhan"].Value)), Utility.sDbnull(row.Cells["ma_luotkham"].Value)).GetDataSet();
					DataTable dt2Lis = dsData.Tables[1].Copy();
					int recoder = RocheCommunication.WriteOrderMessage(THU_VIEN_CHUNG.Laygiatrithamsohethong("ASTM_ORDERS_FOLDER", "\\\\192.168.1.254\\Orders", false), dt2Lis);
					if (recoder == 0)
					{
						this.log.Trace(string.Concat(new object[]
						{
							" Thuc hien day thanh cong cho benh nhan co ma luot kham:",
							row.Cells["ma_luotkham"].Value,
							"voi barcode la :",
							row.Cells["Barcode"].Value
						}));
					}
					this.SetValue4Prg(this.prgBar, 1);
					lstIdchidinhchitiet = (from p in dsData.Tables[1].AsEnumerable()
					select Utility.sDbnull(p[KcbChidinhclsChitiet.Columns.IdChitietchidinh], 0)).ToList<string>();
					SPs.HisLisCapnhatdulieuchuyensangLis(string.Join(",", lstIdchidinhchitiet.ToArray()), new byte?(2), new byte?(1)).Execute();
				}
			}
			catch (Exception ex)
			{
				this.log.Trace("Thuc hien day khong thanh cong chi dinh cho benh nhan");
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x06000030 RID: 48 RVA: 0x000067E0 File Offset: 0x000049E0
		private void _BussinessImportExcel__OnDoing(int value)
		{
			this.SetValue4Prg(this.prgBar, 1);
		}

		// Token: 0x06000031 RID: 49 RVA: 0x000067F4 File Offset: 0x000049F4
		private void cmdDeletebyLo_Click(object sender, EventArgs e)
		{
			try
			{
				if (Utility.AcceptQuestion("Bạn có chắc chắn muốn xóa dữ liệu lô vừa chọn", "Cảnh báo", true))
				{
					string eMessage = "";
					this.log.Trace("Bắt đầu xóa dữ liệu của lô: " + this.txtSolo.Text);
					this._bussinessImportExcel = new BussinessKSK();
					this._bussinessImportExcel._OnDoing += this._BussinessImportExcel__OnDoing;
					this._value = 0;
					List<int> lstId = new List<int>();
					this.prgBar.Maximum = this.grdList.GetCheckedRows().Length;
					this.prgBar.Value = 0;
					foreach (GridEXRow row in this.grdList.GetCheckedRows())
					{
						int idBenhnhan = Utility.Int32Dbnull(row.Cells["id_benhnhan"].Value, -1);
						lstId.Add(idBenhnhan);
						row.Delete();
					}
					bool _reval = this._bussinessImportExcel.DeleteData(lstId, true, ref eMessage);
					if (_reval)
					{
						this.log.Trace("Xóa thành công dữ liệu của lô:" + this.txtSolo.Text);
						this.LogText("Xóa thành công", Color.DarkBlue);
						THU_VIEN_CHUNG.Log(base.Name, globalVariables.UserName, string.Format("Thực hiện xóa lô khám sức khỏe có số lô {0}", this.txtSolo.Text), action.Delete, "UI");
						Utility.ShowMsg("Đã xóa xong dữ liệu. Nhấn OK để kết thúc");
					}
					else
					{
						this.LogText("Xóa không thành công", Color.Red);
					}
				}
			}
			catch (Exception ex)
			{
				this.LogText("Xóa không thành công", Color.Red);
				Utility.ShowMsg("Lỗi trong quá trình xóa thông tin theo số lô: " + ex.Message);
			}
		}

		// Token: 0x06000032 RID: 50 RVA: 0x000069E8 File Offset: 0x00004BE8
		private void cmdSeachByLo_Click(object sender, EventArgs e)
		{
			if (string.IsNullOrEmpty(this.txtSolo.Text.Trim()))
			{
				Utility.ShowMsg("Đề nghị nhập số lô");
			}
			else
			{
				this.dt_Excel = frm_ImportExcel.KSK_GetPatientListByBatch(this.txtSolo.Text).GetDataSet().Tables[0];
				this.grdList.DataSource = this.dt_Excel;
				this.LayThongTin_Chitiet_CLS();
				this.LaydanhsachdangkyKcb();
				this.grdList.CheckAllRecords();
				this.cmdDeletebyLo.Enabled = true;
			}
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00006A80 File Offset: 0x00004C80
		public static StoredProcedure KSK_GetPatientListByBatch(string SoLo)
		{
			StoredProcedure sp = new StoredProcedure("KSK_LayThongTinBenhNhan_TheoSoLo", DataService.GetInstance("ORM"), "dbo");
			sp.Command.AddParameter("@SoLo", SoLo, DbType.String, null, null);
			return sp;
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00006AD3 File Offset: 0x00004CD3
		private void mnuDelLog_Click(object sender, EventArgs e)
		{
			this.rtxtLogs.Clear();
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00006AE2 File Offset: 0x00004CE2
		private void cmdThoat_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00006AEC File Offset: 0x00004CEC
		private void grdServiceDetail_KeyDown(object sender, KeyEventArgs e)
		{
			if (this.grdServiceDetail.Focused)
			{
				if (e.KeyCode == Keys.Return)
				{
					this.cmdAddChiDinh.PerformClick();
					this.txtFilterName.SelectAll();
					this.txtFilterName.Focus();
				}
				else if (e.KeyCode == Keys.Space && this.grdServiceDetail.CurrentColumn != null && Utility.sDbnull(this.grdServiceDetail.CurrentColumn.Key, "") != "colCHON")
				{
					this.grdServiceDetail.CurrentRow.IsChecked = !this.grdServiceDetail.CurrentRow.IsChecked;
					if (this.chkChiDinhNhanh.Checked)
					{
						if (this.grdServiceDetail.CurrentRow.IsChecked)
						{
							this.AddOneRow_ServiceDetail();
						}
					}
				}
			}
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00006BEB File Offset: 0x00004DEB
		private void cmdAddChiDinh_Click(object sender, EventArgs e)
		{
			this.AddOneRow_ServiceDetail();
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00006BF5 File Offset: 0x00004DF5
		private void grdServiceDetail_CellValueChanged(object sender, ColumnActionEventArgs e)
		{
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00006BF8 File Offset: 0x00004DF8
		private void cmdThemMoiKH_Click(object sender, EventArgs e)
		{
			FrmDanhMucKhachHang frm = new FrmDanhMucKhachHang();
			frm.ShowDialog();
			this.dtDmucKhachHang = new Select().From(KskDmucKhachhang.Schema).ExecuteDataSet().Tables[0];
			this.txtDoanhNghiep.Init(this.dtDmucKhachHang, new List<string>
			{
				KskDmucKhachhang.Columns.IdKhachHang,
				KskDmucKhachhang.Columns.MaKhachHang,
				KskDmucKhachhang.Columns.TenKhachHang
			});
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00006CB0 File Offset: 0x00004EB0
		private void AddOneRow_ServiceDetail()
		{
			try
			{
				string errMsg = string.Empty;
				string errMsg_temp = string.Empty;
				GridEXRow[] arrCheckList = this.grdServiceDetail.GetCheckedRows();
				GridEXRow[] array = arrCheckList;
				for (int i = 0; i < array.Length; i++)
				{
					GridEXRow gridExRow = array[i];
					this.resetNewItem();
					int idChitietdichvu = Utility.Int32Dbnull(gridExRow.Cells[KcbChidinhclsChitiet.Columns.IdChitietdichvu].Value, -1);
					EnumerableRowCollection<DataRow> query = from DataRow loz in this._mDtChitietPhieuCls.AsEnumerable()
					where Utility.Int32Dbnull(loz[KcbChidinhclsChitiet.Columns.IdChitietdichvu], -1) == idChitietdichvu
					select loz;
					if (query.Count<DataRow>() <= 0)
					{
						DataRow newDr = this._mDtChitietPhieuCls.NewRow();
						newDr[KcbChidinhclsChitiet.Columns.IdChitietchidinh] = -1;
						newDr["stt_hthi_dichvu"] = Utility.Int32Dbnull(gridExRow.Cells["stt_hthi_dichvu"].Value, -1);
						newDr["stt_hthi_chitiet"] = Utility.Int32Dbnull(gridExRow.Cells["stt_hthi_chitiet"].Value, -1);
						newDr[KcbChidinhclsChitiet.Columns.IdChidinh] = this.v_AssignId;
						newDr[KcbChidinhclsChitiet.Columns.IdDichvu] = Utility.Int32Dbnull(gridExRow.Cells[DmucDichvuclsChitiet.Columns.IdDichvu].Value, -1);
						newDr[KcbChidinhclsChitiet.Columns.IdChitietdichvu] = Utility.Int32Dbnull(gridExRow.Cells[DmucDichvuclsChitiet.Columns.IdChitietdichvu].Value, -1);
						newDr[KcbChidinhclsChitiet.Columns.PtramBhyt] = 0;
						newDr[KcbChidinhclsChitiet.Columns.DonGia] = Utility.DecimaltoDbnull(gridExRow.Cells[KcbChidinhclsChitiet.Columns.DonGia].Value, 0);
						newDr[KcbChidinhclsChitiet.Columns.GiaDanhmuc] = Utility.DecimaltoDbnull(gridExRow.Cells[KcbChidinhclsChitiet.Columns.GiaDanhmuc].Value, 0);
						newDr[KcbChidinhclsChitiet.Columns.LoaiChietkhau] = Utility.ByteDbnull(gridExRow.Cells[KcbChidinhclsChitiet.Columns.LoaiChietkhau].Value);
						newDr[DmucDichvuclsChitiet.Columns.TenChitietdichvu] = Utility.sDbnull(gridExRow.Cells[DmucDichvuclsChitiet.Columns.TenChitietdichvu].Value, "");
						newDr["IsNew"] = 1;
						newDr["IsLocked"] = 0;
						newDr["NoSave"] = 1;
						newDr[DmucDoituongkcb.Columns.IdDoituongKcb] = 1;
						newDr[KcbChidinhclsChitiet.Columns.HienthiBaocao] = 1;
						newDr[KcbChidinhclsChitiet.Columns.SoLuong] = Utility.Int32Dbnull(gridExRow.Cells[KcbChidinhclsChitiet.Columns.SoLuong].Value, 1);
						newDr[KcbChidinhclsChitiet.Columns.TuTuc] = 0;
						newDr[DmucDichvucl.Columns.TenDichvu] = Utility.sDbnull(gridExRow.Cells[DmucDichvucl.Columns.TenDichvu].Value, "");
						newDr[KcbChidinhclsChitiet.Columns.PhuThu] = Utility.DecimaltoDbnull(gridExRow.Cells[KcbChidinhclsChitiet.Columns.PhuThu].Value, 0);
						errMsg_temp = this.KiemtraCamchidinhchungphieu(Utility.Int32Dbnull(newDr[KcbChidinhclsChitiet.Columns.IdChitietdichvu], 0), Utility.sDbnull(newDr[DmucDichvuclsChitiet.Columns.TenChitietdichvu], ""));
						if (errMsg_temp != string.Empty)
						{
							errMsg += errMsg_temp;
						}
						else
						{
							this._mDtChitietPhieuCls.Rows.Add(newDr);
							Utility.GonewRowJanus(this.grdDanhSachCLS, KcbChidinhclsChitiet.Columns.IdChitietdichvu, Utility.sDbnull(newDr[KcbChidinhclsChitiet.Columns.IdChitietdichvu], "0"));
							this.m_dtDanhsachDichvuCLS.AcceptChanges();
						}
					}
				}
				if (errMsg != string.Empty)
				{
					if (errMsg.Contains("Single-Service:"))
					{
						Utility.ShowMsg("Dịch vụ sau được đánh dấu không được phép kê chung với bất kỳ dịch vụ nào. Đề nghị bạn kiểm tra lại:\n" + Utility.DoTrim(errMsg.Replace("Single-Service:", "")));
					}
					else
					{
						Utility.ShowMsg("Các cặp dịch vụ sau đã được thiết lập chống chỉ định chung phiếu. Đề nghị bạn kiểm tra lại:\n" + errMsg);
					}
				}
				this.m_dtDanhsachDichvuCLS.AcceptChanges();
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x0600003B RID: 59 RVA: 0x0000718C File Offset: 0x0000538C
		private void Get_KIEUKHAM(string MA_DTUONG)
		{
			this.m_kieuKham = THU_VIEN_CHUNG.Get_KIEUKHAM(MA_DTUONG, -1m);
		}

		// Token: 0x0600003C RID: 60 RVA: 0x000071A1 File Offset: 0x000053A1
		private void Get_PHONGKHAM(string MA_DTUONG)
		{
			this.m_PhongKham = THU_VIEN_CHUNG.Get_PHONGKHAM(MA_DTUONG);
		}

		// Token: 0x0600003D RID: 61 RVA: 0x000071C4 File Offset: 0x000053C4
		private void NapThongtinDichvuKcb()
		{
			bool oldStatus = this._allowTextChanged;
			try
			{
				this.cboKieuKham.DataSource = null;
				string objecttype_code = "KSK";
				DmucDoituongkcb objectType = ReadOnlyRecord<DmucDoituongkcb>.FetchByID(3);
				if (objectType != null)
				{
					objecttype_code = Utility.sDbnull(objectType.MaDoituongKcb);
				}
				this._maDtuong = objecttype_code;
				this.m_dtDanhsachDichvuKCB = THU_VIEN_CHUNG.LayDsach_Dvu_KCB(objecttype_code, "KSK", -1m);
				this.Get_KIEUKHAM(objecttype_code);
				this.Get_PHONGKHAM(objecttype_code);
				this.m_dtDanhsachDichvuKCB.AcceptChanges();
				this.cboKieuKham.DataSource = this.m_dtDanhsachDichvuKCB;
				this.cboKieuKham.DataMember = DmucDichvukcb.Columns.IdDichvukcb;
				this.cboKieuKham.ValueMember = DmucDichvukcb.Columns.IdDichvukcb;
				this.cboKieuKham.DisplayMember = DmucDichvukcb.Columns.TenDichvukcb;
				if (this.m_dtDanhsachDichvuKCB != null && this.m_dtDanhsachDichvuKCB.Columns.Count > 0)
				{
					this._allowTextChanged = true;
					if (this.m_dtDanhsachDichvuKCB.Rows.Count == 1 && this.MEnAction != action.Update)
					{
						this.cboKieuKham.SelectedIndex = 0;
						DataRow idKieukham = (from s in this.m_dtDanhsachDichvuKCB.AsEnumerable()
						select s).FirstOrDefault<DataRow>();
						if (idKieukham != null)
						{
							this.txtIDPkham.Text = Utility.sDbnull(idKieukham["id_phongkham"]);
							this.txtIDKieuKham.Text = Utility.sDbnull(idKieukham["id_kieukham"]);
						}
						this.AutoLoadKieuKham();
					}
					this._allowTextChanged = oldStatus;
				}
			}
			catch
			{
				this._allowTextChanged = oldStatus;
			}
		}

		// Token: 0x0600003E RID: 62 RVA: 0x000073A8 File Offset: 0x000055A8
		private void AutoLoadKieuKham()
		{
			try
			{
				if (Utility.Int32Dbnull(this.txtIDKieuKham.Text, -1) == -1 || Utility.Int32Dbnull(this.txtIDPkham.Text, -1) == -1)
				{
					this.cboKieuKham.Text = "CHỌN PHÒNG KHÁM";
					this.cboKieuKham.SelectedIndex = -1;
				}
				else
				{
					DataRow[] arrDr = this.m_dtDanhsachDichvuKCB.Select(string.Concat(new string[]
					{
						"(ma_doituong_kcb='ALL' OR ma_doituong_kcb='",
						this._maDtuong,
						"') AND id_kieukham=",
						this.txtIDKieuKham.Text.Trim(),
						" AND  id_phongkham=",
						this.txtIDPkham.Text.Trim()
					}));
					if (arrDr.Length <= 0)
					{
						arrDr = this.m_dtDanhsachDichvuKCB.Select(string.Concat(new string[]
						{
							"(ma_doituong_kcb='ALL' OR ma_doituong_kcb='",
							this._maDtuong,
							"') AND id_kieukham=",
							this.txtIDKieuKham.Text.Trim(),
							" AND id_phongkham=-1 "
						}));
					}
					if (arrDr.Length <= 0)
					{
						this.cboKieuKham.Text = "CHỌN PHÒNG KHÁM";
						this.cboKieuKham.SelectedIndex = -1;
					}
					else
					{
						this.cboKieuKham.Text = arrDr[0][DmucDichvukcb.Columns.TenDichvukcb].ToString();
						this.txtIDPkham.Text = arrDr[0][DmucDichvukcb.Columns.IdPhongkham].ToString();
					}
				}
			}
			catch (Exception exception)
			{
				Utility.ShowMsg("Lỗi:" + exception.Message);
			}
			finally
			{
				this.AutoLoad = false;
			}
		}

		// Token: 0x0600003F RID: 63 RVA: 0x0000761C File Offset: 0x0000581C
		private string KiemtraCamchidinhchungphieu(int idDichvuchitiet, string tenChitiet)
		{
			string reval = "";
			List<string> lstKey = new List<string>();
			DataRow[] arrSingle = this.m_dtDanhsachDichvuCLS.Select(string.Concat(new object[]
			{
				DmucDichvuclsChitiet.Columns.SingleService,
				"=1 AND ",
				DmucDichvuclsChitiet.Columns.IdChitietdichvu,
				"=",
				idDichvuchitiet
			}));
			string result;
			if (arrSingle.Length > 0 && this._mDtChitietPhieuCls.Select(KcbChidinhclsChitiet.Columns.IdChitietdichvu + "<>" + idDichvuchitiet).Length > 0)
			{
				result = string.Format("Single-Service: {0}", tenChitiet);
			}
			else
			{
				List<int> lstID = (from c in this._mDtChitietPhieuCls.AsEnumerable()
				select Utility.Int32Dbnull(c[KcbChidinhclsChitiet.Columns.IdChitietdichvu], 0)).Distinct<int>().ToList<int>();
				EnumerableRowCollection<DataRow> q = from p in this.m_dtDanhsachDichvuCLS.AsEnumerable()
				where Utility.ByteDbnull(p[DmucDichvuclsChitiet.Columns.SingleService], 0) == 1 && lstID.Contains(Utility.Int32Dbnull(p[DmucDichvuclsChitiet.Columns.IdChitietdichvu], 0))
				select p;
				if (q.Any<DataRow>())
				{
					result = string.Format("Single-Service: {0}", Utility.sDbnull(q.FirstOrDefault<DataRow>()[DmucDichvuclsChitiet.Columns.TenChitietdichvu], ""));
				}
				else
				{
					DataRow[] arrDr = this.m_dtqheCamchidinhCLSChungphieu.Select(QheCamchidinhChungphieu.Columns.IdDichvu + "=" + idDichvuchitiet);
					DataRow[] arrDr2 = this.m_dtqheCamchidinhCLSChungphieu.Select(QheCamchidinhChungphieu.Columns.IdDichvuCamchidinhchung + "=" + idDichvuchitiet);
					foreach (DataRow dr in arrDr)
					{
						DataRow[] arrtemp = this._mDtChitietPhieuCls.Select(KcbChidinhclsChitiet.Columns.IdChitietdichvu + "=" + Utility.sDbnull(dr[QheCamchidinhChungphieu.Columns.IdDichvuCamchidinhchung]));
						if (arrtemp.Length > 0)
						{
							foreach (DataRow dr2 in arrtemp)
							{
								string tempt = string.Empty;
								string key = idDichvuchitiet + "-" + Utility.sDbnull(dr2[KcbChidinhclsChitiet.Columns.IdChitietdichvu], "");
								if (!lstKey.Contains(key))
								{
									lstKey.Add(key);
									tempt = string.Format("{0} - {1}", tenChitiet, Utility.sDbnull(dr2[DmucDichvuclsChitiet.Columns.TenChitietdichvu], ""));
								}
								if (tempt != string.Empty)
								{
									reval = reval + tempt + "\n";
								}
							}
						}
					}
					foreach (DataRow dr in arrDr2)
					{
						DataRow[] arrtemp = this._mDtChitietPhieuCls.Select(KcbChidinhclsChitiet.Columns.IdChitietdichvu + "=" + Utility.sDbnull(dr[QheCamchidinhChungphieu.Columns.IdDichvu]));
						if (arrtemp.Length > 0)
						{
							foreach (DataRow dr2 in arrtemp)
							{
								string tempt = string.Empty;
								string key = idDichvuchitiet + "-" + Utility.sDbnull(dr2[KcbChidinhclsChitiet.Columns.IdChitietdichvu], "");
								if (!lstKey.Contains(key))
								{
									lstKey.Add(key);
									tempt = string.Format("{0} - {1}", tenChitiet, Utility.sDbnull(dr2[DmucDichvuclsChitiet.Columns.TenChitietdichvu], ""));
								}
								if (tempt != string.Empty)
								{
									reval = reval + tempt + "\n";
								}
							}
						}
					}
					result = reval;
				}
			}
			return result;
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00007A08 File Offset: 0x00005C08
		private void txtFilterName_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return || e.KeyCode == Keys.Down)
			{
				if (this.grdDanhSachCLS.GetDataRows().Length == 1)
				{
					foreach (GridEXRow _row in this.grdDanhSachCLS.GetDataRows())
					{
						if (_row.RowType == RowType.Record)
						{
							_row.IsChecked = true;
							if (_row.IsChecked)
							{
								Utility.focusCell(this.grdDanhSachCLS, DmucDichvucl.Columns.TenDichvu);
								this.AddOneRow_ServiceDetail();
								this.txtFilterName.SelectAll();
								this.txtFilterName.Focus();
							}
						}
					}
				}
				else
				{
					Utility.focusCell(this.grdDanhSachCLS, DmucDichvucl.Columns.TenDichvu);
				}
			}
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00007AE8 File Offset: 0x00005CE8
		private void LoadDanhmucchidinh()
		{
			try
			{
				string MA_KHOA_THIEN = globalVariables.MA_KHOA_THIEN;
				this.nhomchidinh = "-GOI,-TIEN,-CHIPHITHEM";
				this._mDtPhongkham = new Select(new string[]
				{
					"*"
				}).From(DmucDichvukcb.Schema).ExecuteDataSet().Tables[0];
				this.m_dtqheCamchidinhCLSChungphieu = new Select().From(QheCamchidinhChungphieu.Schema).Where(QheCamchidinhChungphieu.Columns.Loai).IsEqualTo(0).ExecuteDataSet().Tables[0];
				this.m_dtDanhsachDichvuCLS = this._chidinhCanlamsang.LaydanhsachCLS_chidinh("DV", 0, 0, -1, 0, MA_KHOA_THIEN, this.nhomchidinh);
				if (!this.m_dtDanhsachDichvuCLS.Columns.Contains(KcbChidinhclsChitiet.Columns.SoLuong))
				{
					this.m_dtDanhsachDichvuCLS.Columns.Add(KcbChidinhclsChitiet.Columns.SoLuong, typeof(int));
				}
				if (!this.m_dtDanhsachDichvuCLS.Columns.Contains("ten_donvitinh"))
				{
					this.m_dtDanhsachDichvuCLS.Columns.Add("ten_donvitinh", typeof(string));
				}
				this.m_dtDanhsachDichvuCLS.AcceptChanges();
				Utility.SetDataSourceForDataGridEx(this.grdServiceDetail, this.m_dtDanhsachDichvuCLS, false, true, "", "");
				GridEXColumn gridExColumnGroupIntOrder = this.grdServiceDetail.RootTable.Columns["stt_hthi_dichvu"];
				GridEXColumn gridExColumnIntOrder = this.grdServiceDetail.RootTable.Columns["stt_hthi_chitiet"];
				Utility.SetGridEXSortKey(this.grdServiceDetail, gridExColumnGroupIntOrder, Janus.Windows.GridEX.SortOrder.Ascending);
				Utility.SetGridEXSortKey(this.grdServiceDetail, gridExColumnIntOrder, Janus.Windows.GridEX.SortOrder.Ascending);
				this.m_dtDanhsachDichvuCLS_org = this.m_dtDanhsachDichvuCLS.Copy();
				this.txtFilterName.Focus();
				this.txtFilterName.SelectAll();
			}
			catch (Exception exception)
			{
				Utility.ShowMsg("Lỗi trong quá trình load thông tin :" + exception.Message);
			}
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00007CF4 File Offset: 0x00005EF4
		private void cmdTaonhom_Click(object sender, EventArgs e)
		{
			frm_quanlynhomchidinh_cls _quanlynhomchidinh_cls = new frm_quanlynhomchidinh_cls(this.nhomchidinh);
			_quanlynhomchidinh_cls.ShowDialog();
			this.txtNhomCD.Init(new Select().From(DmucNhomcanlamsang.Schema).Where(DmucNhomcanlamsang.Columns.NguoiTao).IsEqualTo(globalVariables.UserName).Or(globalVariables.UserName).IsEqualTo("ADMIN").ExecuteDataSet().Tables[0], new List<string>
			{
				DmucNhomcanlamsang.Columns.Id,
				DmucNhomcanlamsang.Columns.MaNhom,
				DmucNhomcanlamsang.Columns.TenNhom
			});
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00007D93 File Offset: 0x00005F93
		private void txtFilterName_TextChanged(object sender, EventArgs e)
		{
			this.FilterCLS();
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00007DA0 File Offset: 0x00005FA0
		private void FilterCLS()
		{
			try
			{
				this.rowFilter = "1=1";
				if (!string.IsNullOrEmpty(this.txtFilterName.Text))
				{
					string _value = Utility.DoTrim(this.txtFilterName.Text.ToUpper());
					int rowcount = this.m_dtDanhsachDichvuCLS.Select(DmucDichvucl.Columns.MaDichvu + " ='" + _value + "'").GetLength(0);
					if (rowcount > 0)
					{
						this.rowFilter = DmucDichvucl.Columns.MaDichvu + " ='" + _value + "'";
					}
					else
					{
						this.rowFilter = string.Concat(new string[]
						{
							DmucDichvuclsChitiet.Columns.TenChitietdichvu,
							" like '%",
							_value,
							"%'  OR  ",
							DmucDichvuclsChitiet.Columns.MaChitietdichvu,
							" like '",
							_value,
							"%'"
						});
					}
				}
				this.m_dtDanhsachDichvuCLS.DefaultView.RowFilter = this.rowFilter;
				this.grdDanhSachCLS.Refresh();
				System.Windows.Forms.Application.DoEvents();
			}
			catch (Exception exception)
			{
				Utility.ShowMsg("Lỗi:" + exception.Message);
				this.rowFilter = "1=2";
			}
			finally
			{
			}
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00007F20 File Offset: 0x00006120
		private void resetNewItem()
		{
			if (this._mDtChitietPhieuCls != null && this._mDtChitietPhieuCls.Columns.Contains("isnew"))
			{
				foreach (object obj in this._mDtChitietPhieuCls.Rows)
				{
					DataRow dr = (DataRow)obj;
					dr["isnew"] = 0;
				}
				this._mDtChitietPhieuCls.AcceptChanges();
			}
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00007FC8 File Offset: 0x000061C8
		private void grdDanhSachCLS_CellValueChanged(object sender, ColumnActionEventArgs e)
		{
			if (this.grdDanhSachCLS.CurrentRow.IsChecked)
			{
				this.AddOneRow_ServiceDetail();
			}
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00007FF6 File Offset: 0x000061F6
		private void gridEX2_FormattingRow(object sender, RowLoadEventArgs e)
		{
		}

		// Token: 0x0400000F RID: 15
		private const string SNewline = "\r\n";

		// Token: 0x04000010 RID: 16
		private static Microsoft.Office.Interop.Excel.Application _oXl;

		// Token: 0x04000011 RID: 17
		private static Workbook _mWorkBook;

		// Token: 0x04000012 RID: 18
		private static Sheets _mWorkSheets;

		// Token: 0x04000013 RID: 19
		private static Worksheet _mWSheet1;

		// Token: 0x04000014 RID: 20
		private readonly KCB_CHIDINH_CANLAMSANG _chidinhCanlamsang = new KCB_CHIDINH_CANLAMSANG();

		// Token: 0x04000015 RID: 21
		private readonly Logger log = LogManager.GetCurrentClassLogger();

		// Token: 0x04000016 RID: 22
		private bool _allowTextChanged;

		// Token: 0x04000017 RID: 23
		public bool AutoAddAfterCheck = false;

		// Token: 0x04000018 RID: 24
		private bool AutoLoad;

		// Token: 0x04000019 RID: 25
		private KSKProperties HisKSKProperties;

		// Token: 0x0400001A RID: 26
		private string _maDtuong = "DV";

		// Token: 0x0400001B RID: 27
		public action MEnAction = action.Insert;

		// Token: 0x0400001C RID: 28
		private short _IdDoituongKcb = 1;

		// Token: 0x0400001D RID: 29
		private string _MaDoituongKcb = "DV";

		// Token: 0x0400001E RID: 30
		private BussinessKSK _bussinessImportExcel = new BussinessKSK();

		// Token: 0x0400001F RID: 31
		private DataTable _dtPhongKhamExcel;

		// Token: 0x04000020 RID: 32
		private DataTable _dtServiceExxcel;

		// Token: 0x04000021 RID: 33
		private DataTable _mDtChitietPhieuCls = new DataTable();

		// Token: 0x04000022 RID: 34
		private DataTable _mDtPhongkham = new DataTable();

		// Token: 0x04000023 RID: 35
		private string _rowFilter = "1=1";

		// Token: 0x04000024 RID: 36
		private int _value;

		// Token: 0x04000025 RID: 37
		private DataTable dtDmucKhachHang = new DataTable();

		// Token: 0x04000026 RID: 38
		private DataTable dtKSK_CSDL = new DataTable();

		// Token: 0x04000027 RID: 39
		private DataTable dt_Excel = new DataTable();

		// Token: 0x04000028 RID: 40
		private DataTable m_PhongKham = new DataTable();

		// Token: 0x04000029 RID: 41
		private DataTable m_dtDangkyPhongkham = new DataTable();

		// Token: 0x0400002A RID: 42
		public DataTable m_dtDanhsachDichvuCLS = new DataTable();

		// Token: 0x0400002B RID: 43
		public DataTable m_dtDanhsachDichvuCLS_org = new DataTable();

		// Token: 0x0400002C RID: 44
		private DataTable m_dtDanhsachDichvuKCB = new DataTable();

		// Token: 0x0400002D RID: 45
		private DataTable m_dtqheCamchidinhCLSChungphieu = new DataTable();

		// Token: 0x0400002E RID: 46
		public action m_enAction = action.Insert;

		// Token: 0x0400002F RID: 47
		private DataTable m_kieuKham;

		// Token: 0x04000030 RID: 48
		private Microsoft.Office.Interop.Excel.Application myExcelApplication;

		// Token: 0x04000031 RID: 49
		private Worksheet myExcelWorkSheet;

		// Token: 0x04000032 RID: 50
		private Workbook myExcelWorkbook;

		// Token: 0x04000033 RID: 51
		private string nhomchidinh = "";

		// Token: 0x04000034 RID: 52
		private KcbDanhsachBenhnhan objBenhnhan;

		// Token: 0x04000035 RID: 53
		private KcbLuotkham objLuotkham;

		// Token: 0x04000036 RID: 54
		private KcbChidinhcl objphieuchidinh;

		// Token: 0x04000037 RID: 55
		private string rowFilter = "1=1";

		// Token: 0x04000038 RID: 56
		private int rowNumber = 1;

		// Token: 0x04000039 RID: 57
		private int v_AssignId = -1;

		// Token: 0x02000007 RID: 7
		// (Invoke) Token: 0x0600004F RID: 79
		public delegate void AddLog(string logText, Color sActionColor);

		// Token: 0x02000008 RID: 8
		// (Invoke) Token: 0x06000053 RID: 83
		private delegate void SetPrgValue(ProgressBar Prg, int _Value);

		// Token: 0x02000010 RID: 16
		[CompilerGenerated]
		private static class <LoadDataFromFileExcelToGrid>o__SiteContainer0
		{
			// Token: 0x040000A1 RID: 161
			public static CallSite<Func<CallSite, object, Worksheet>> <>p__Site1;

			// Token: 0x040000A2 RID: 162
			public static CallSite<Func<CallSite, object, object[,]>> <>p__Site2;
		}

		// Token: 0x02000018 RID: 24
		[CompilerGenerated]
		private static class <LoadChiDinh>o__SiteContainer8
		{
			// Token: 0x040000A8 RID: 168
			public static CallSite<Func<CallSite, object, Worksheet>> <>p__Site9;

			// Token: 0x040000A9 RID: 169
			public static CallSite<Func<CallSite, object, int>> <>p__Sitea;

			// Token: 0x040000AA RID: 170
			public static CallSite<Func<CallSite, Type, object, object>> <>p__Siteb;

			// Token: 0x040000AB RID: 171
			public static CallSite<Func<CallSite, object, decimal>> <>p__Sitec;

			// Token: 0x040000AC RID: 172
			public static CallSite<Func<CallSite, Type, object, object>> <>p__Sited;

			// Token: 0x040000AD RID: 173
			public static CallSite<Func<CallSite, object, string>> <>p__Sitee;

			// Token: 0x040000AE RID: 174
			public static CallSite<Func<CallSite, Type, object, object>> <>p__Sitef;

			// Token: 0x040000AF RID: 175
			public static CallSite<Func<CallSite, object, bool>> <>p__Site10;

			// Token: 0x040000B0 RID: 176
			public static CallSite<Func<CallSite, object, int, object>> <>p__Site11;

			// Token: 0x040000B1 RID: 177
			public static CallSite<Func<CallSite, Type, object, object>> <>p__Site12;

			// Token: 0x040000B2 RID: 178
			public static CallSite<Func<CallSite, object, int>> <>p__Site13;

			// Token: 0x040000B3 RID: 179
			public static CallSite<Func<CallSite, Type, object, object>> <>p__Site14;

			// Token: 0x040000B4 RID: 180
			public static CallSite<Func<CallSite, object, decimal>> <>p__Site15;

			// Token: 0x040000B5 RID: 181
			public static CallSite<Func<CallSite, Type, object, object>> <>p__Site16;

			// Token: 0x040000B6 RID: 182
			public static CallSite<Func<CallSite, object, string>> <>p__Site17;

			// Token: 0x040000B7 RID: 183
			public static CallSite<Func<CallSite, Type, object, object>> <>p__Site18;

			// Token: 0x040000B8 RID: 184
			public static CallSite<Func<CallSite, object, bool>> <>p__Site19;

			// Token: 0x040000B9 RID: 185
			public static CallSite<Func<CallSite, object, int, object>> <>p__Site1a;

			// Token: 0x040000BA RID: 186
			public static CallSite<Func<CallSite, Type, object, object>> <>p__Site1b;

			// Token: 0x040000BB RID: 187
			public static CallSite<Func<CallSite, object, string>> <>p__Site1c;

			// Token: 0x040000BC RID: 188
			public static CallSite<Func<CallSite, frm_ImportExcel, object, object>> <>p__Site1d;
		}

		// Token: 0x0200001A RID: 26
		[CompilerGenerated]
		private static class <ExcellCellToString>o__SiteContainer1e
		{
			// Token: 0x040000C1 RID: 193
			public static CallSite<Func<CallSite, object, string>> <>p__Site1f;

			// Token: 0x040000C2 RID: 194
			public static CallSite<Func<CallSite, object, object>> <>p__Site20;
		}
	}
}
