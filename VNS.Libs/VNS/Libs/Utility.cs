using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Printing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Reflection;
using System.ServiceProcess;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.Xml;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using Janus.Windows.UI.StatusBar;
using Mabry.Windows.Forms.Barcode;
using Microsoft.VisualBasic;
using Microsoft.Win32;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Properties;

namespace VNS.Libs
{
	// Token: 0x02000028 RID: 40
	public class Utility
	{
		// Token: 0x06000002 RID: 2 RVA: 0x000021B0 File Offset: 0x000003B0
		public static void OpenProcess(string appName)
		{
			try
			{
				Process.Start(appName);
			}
			catch
			{
			}
		}

		// Token: 0x06000003 RID: 3 RVA: 0x000021E0 File Offset: 0x000003E0
		public static void KillProcess(string appName)
		{
			try
			{
				appName = Path.GetFileNameWithoutExtension(appName);
				Process[] processesByName = Process.GetProcessesByName(appName);
				if (processesByName.Length > 0)
				{
					processesByName[0].Kill();
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002230 File Offset: 0x00000430
		public static bool ExistsProcess(string processName)
		{
			bool result;
			try
			{
				Process[] processesByName = Process.GetProcessesByName(processName);
				result = (processesByName.Length > 0);
			}
			catch
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00002268 File Offset: 0x00000468
		public static void CatchException(Exception ex)
		{
			if (globalVariables.IsAdmin)
			{
				Utility.ShowMsg(ex.ToString());
			}
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002294 File Offset: 0x00000494
		public static void CatchException(string warning, Exception ex)
		{
			if (globalVariables.IsAdmin)
			{
				Utility.ShowMsg(warning + "\n" + ex.ToString());
			}
		}

		// Token: 0x06000007 RID: 7 RVA: 0x000022CC File Offset: 0x000004CC
		public static string getTenloaiDiachinh(int _type)
		{
			return (_type == 0) ? "Tỉnh/Thành phố" : ((_type == 1) ? "Quận/huyện" : "Xã/Phường");
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00002320 File Offset: 0x00000520
		public static string SumOfTotal(DataTable dataTable, string FieldName)
		{
			decimal num = (from x in dataTable.AsEnumerable()
			select x.Field(FieldName)).Sum();
			return Utility.sDbnull(num);
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002368 File Offset: 0x00000568
		public static string DoTrim(string value)
		{
			return value.TrimStart(new char[0]).TrimEnd(new char[0]);
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002394 File Offset: 0x00000594
		public static object getValueOfGridCell(GridEX grd, string FieldName)
		{
			object result;
			try
			{
				if (!Utility.isValidGrid(grd))
				{
					result = null;
				}
				else
				{
					DataRow row = ((DataRowView)grd.CurrentRow.DataRow).Row;
					result = Utility.sDbnull(row[FieldName], "");
				}
			}
			catch
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600000B RID: 11 RVA: 0x000023F4 File Offset: 0x000005F4
		public static DataRow getCurrentDataRow(GridEX grd)
		{
			DataRow result;
			try
			{
				if (!Utility.isValidGrid(grd))
				{
					result = null;
				}
				else
				{
					DataRow row = ((DataRowView)grd.CurrentRow.DataRow).Row;
					result = row;
				}
			}
			catch
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00002444 File Offset: 0x00000644
		public static bool isValidDatatable(DataTable dtData, bool checkColumns)
		{
			bool result;
			try
			{
				if (dtData != null && (!checkColumns || dtData.Columns.Count > 0))
				{
					result = true;
				}
				else
				{
					result = false;
				}
			}
			catch
			{
				result = false;
			}
			return result;
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00002494 File Offset: 0x00000694
		public static bool isValidGrid(GridEX grd)
		{
			bool result;
			try
			{
				if (grd != null && grd.RowCount > 0 && grd.SelectedItems != null && grd.CurrentRow != null && grd.CurrentRow.RowType == RowType.Record)
				{
					result = true;
				}
				else
				{
					result = false;
				}
			}
			catch
			{
				result = false;
			}
			return result;
		}

		// Token: 0x0600000E RID: 14 RVA: 0x000024F8 File Offset: 0x000006F8
		public static void CleanTemporaryFolders()
		{
			try
			{
				string folderName = Environment.ExpandEnvironmentVariables("%TEMP%");
				Utility.EmptyFolderContents(folderName);
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00002534 File Offset: 0x00000734
		private static void EmptyFolderContents(string folderName)
		{
			foreach (string path in Directory.GetDirectories(folderName))
			{
				try
				{
					Directory.Delete(path, true);
				}
				catch (Exception value)
				{
					Debug.WriteLine(value);
				}
			}
			foreach (string path2 in Directory.GetFiles(folderName))
			{
				try
				{
					File.Delete(path2);
				}
				catch (Exception value)
				{
					Debug.WriteLine(value);
				}
			}
		}

		// Token: 0x06000010 RID: 16 RVA: 0x000025E0 File Offset: 0x000007E0
		public static void CreateFolder(string fileName)
		{
			try
			{
				if (!Directory.Exists(Path.GetDirectoryName(fileName)))
				{
					Directory.CreateDirectory(Path.GetDirectoryName(fileName));
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00002624 File Offset: 0x00000824
		public static bool IsBetweenManyTimeranges(DateTime t, string timerange)
		{
			string[] array = timerange.Split(new char[]
			{
				';'
			});
			foreach (string timerange2 in array)
			{
				bool flag = Utility.IsBetweenTimerange(t, timerange2);
				if (flag)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000012 RID: 18 RVA: 0x0000268C File Offset: 0x0000088C
		public static bool IsBetweenTimerange(DateTime t, string timerange)
		{
			DateTime dateTime = Convert.ToDateTime(timerange.Split(new char[]
			{
				'-'
			})[0]);
			DateTime dateTime2 = Convert.ToDateTime(timerange.Split(new char[]
			{
				'-'
			})[1]);
			TimeSpan timeOfDay = t.TimeOfDay;
			TimeSpan timeOfDay2 = dateTime.TimeOfDay;
			TimeSpan timeOfDay3 = dateTime2.TimeOfDay;
			bool result;
			if (timeOfDay2 <= timeOfDay3)
			{
				result = (timeOfDay2 <= timeOfDay && timeOfDay <= timeOfDay3);
			}
			else
			{
				result = (timeOfDay2 <= timeOfDay || timeOfDay <= timeOfDay3);
			}
			return result;
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002734 File Offset: 0x00000934
		public static bool TimeOfDayIsBetween(DateTime t, DateTime start, DateTime end)
		{
			TimeSpan timeOfDay = t.TimeOfDay;
			TimeSpan timeOfDay2 = start.TimeOfDay;
			TimeSpan timeOfDay3 = end.TimeOfDay;
			bool result;
			if (timeOfDay2 <= timeOfDay3)
			{
				result = (timeOfDay2 <= timeOfDay && timeOfDay <= timeOfDay3);
			}
			else
			{
				result = (timeOfDay2 <= timeOfDay || timeOfDay <= timeOfDay3);
			}
			return result;
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00002798 File Offset: 0x00000998
		public static string TenLoaiPhieu(LoaiPhieu _loaiphieu)
		{
			string result;
			if (_loaiphieu == LoaiPhieu.PhieuXuatKhoLeTraKhoChan)
			{
				result = "PXKTL";
			}
			else if (_loaiphieu == LoaiPhieu.PhieuNhapKho)
			{
				result = "PNK";
			}
			else if (_loaiphieu == LoaiPhieu.PhieuXuatKhoa)
			{
				result = "PXKHOA";
			}
			else if (_loaiphieu == LoaiPhieu.PhieuXuatKho)
			{
				result = "PXK";
			}
			else if (_loaiphieu == LoaiPhieu.PhieuXuatKhoBenhNhan)
			{
				result = "PXKBN";
			}
			else if (_loaiphieu == LoaiPhieu.PhieuNhapTraLaiKhoLeVeKhoChan)
			{
				result = "PNTL";
			}
			else if (_loaiphieu == LoaiPhieu.PhieuNhapTraKhoLe)
			{
				result = "PNTKL";
			}
			else if (_loaiphieu == LoaiPhieu.PhieuHuy)
			{
				result = "PHUY";
			}
			else if (_loaiphieu == LoaiPhieu.PhieuThanhly)
			{
				result = "PTL";
			}
			else if (_loaiphieu == LoaiPhieu.PhieuTraNCC)
			{
				result = "PTNCC";
			}
			else
			{
				result = "PNK";
			}
			return result;
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00002878 File Offset: 0x00000A78
		public static void VisiableGridEx(GridEX gridEx, string colName, bool b_ColVisiable)
		{
			if (gridEx.RootTable.Columns.Contains(colName))
			{
				gridEx.RootTable.Columns[colName].Visible = b_ColVisiable;
			}
		}

		// Token: 0x06000016 RID: 22 RVA: 0x000028B8 File Offset: 0x00000AB8
		public static void EnableCellGridEx(GridEX gridEx, string colName, bool b_ColVisiable)
		{
			if (gridEx.RootTable.Columns.Contains(colName))
			{
				gridEx.RootTable.Columns[colName].Selectable = b_ColVisiable;
			}
		}

		// Token: 0x06000017 RID: 23 RVA: 0x000028F8 File Offset: 0x00000AF8
		public static bool isPrintPreview(string printerName, bool _PrintPreview)
		{
			bool result;
			if (_PrintPreview)
			{
				result = true;
			}
			else if (Utility.DoTrim(printerName) == "")
			{
				result = true;
			}
			else
			{
				for (int i = 0; i < PrinterSettings.InstalledPrinters.Count; i++)
				{
					string value = PrinterSettings.InstalledPrinters[i];
					if (Utility.DoTrim(value).ToUpper() == Utility.DoTrim(printerName).ToUpper())
					{
						return false;
					}
				}
				result = true;
			}
			return result;
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00002980 File Offset: 0x00000B80
		public static void SetControlProperty(Control control, string propertyName, object propertyValue)
		{
			if (control.InvokeRequired)
			{
				control.Invoke(new Utility.SetControlPropertyDelegate(Utility.SetControlProperty), new object[]
				{
					control,
					propertyName,
					propertyValue
				});
			}
			else
			{
				control.GetType().InvokeMember(propertyName, BindingFlags.SetProperty, null, control, new object[]
				{
					propertyValue
				});
			}
		}

		// Token: 0x06000019 RID: 25 RVA: 0x000029E8 File Offset: 0x00000BE8
		public static void AddDataColInDataTable(ref DataTable dataTable, DataRow drv, string filedName, object value)
		{
			if (dataTable.Columns.Contains(filedName))
			{
				drv[filedName] = value;
			}
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00002A18 File Offset: 0x00000C18
		public static object InvokeMethod(Control control, string methodName, params object[] paramValues)
		{
			if (control != null && !string.IsNullOrEmpty(methodName))
			{
				object result;
				if (control.InvokeRequired)
				{
					result = control.Invoke(new Utility.MethodInvoker(Utility.InvokeMethod), new object[]
					{
						control,
						methodName,
						paramValues
					});
				}
				else
				{
					MethodInfo method;
					if (paramValues != null && paramValues.Length > 0)
					{
						Type[] array = new Type[paramValues.Length - 1];
						for (int i = 0; i <= paramValues.Length - 1; i++)
						{
							if (paramValues[i] != null)
							{
								array[i] = paramValues[i].GetType();
							}
						}
						method = control.GetType().GetMethod(methodName, array);
					}
					else
					{
						method = control.GetType().GetMethod(methodName);
					}
					if (!(method != null))
					{
						throw new InvalidOperationException();
					}
					result = method.Invoke(control, paramValues);
				}
				return result;
			}
			throw new ArgumentNullException();
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00002B20 File Offset: 0x00000D20
		private static PropertyInfo GetProperty(Control control, string propertyName)
		{
			if (control == null || string.IsNullOrEmpty(propertyName))
			{
				throw new ArgumentNullException();
			}
			PropertyInfo property = control.GetType().GetProperty(propertyName);
			if (property == null)
			{
				throw new Exception(control.GetType().ToString() + " does not contain '" + propertyName + "' property.");
			}
			return property;
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00002B88 File Offset: 0x00000D88
		public static void SetPropertyValue(Control control, string propertyName, object value)
		{
			if (control != null && !string.IsNullOrEmpty(propertyName))
			{
				if (control.InvokeRequired)
				{
					control.Invoke(new Utility.PropertySetInvoker(Utility.SetPropertyValue), new object[]
					{
						control,
						propertyName,
						value
					});
				}
				else
				{
					PropertyInfo property = Utility.GetProperty(control, propertyName);
					if (property != null)
					{
						if (!property.CanWrite)
						{
							throw new Exception(control.GetType().ToString() + "." + propertyName + " is read-only property.");
						}
						property.SetValue(control, value, null);
					}
				}
				return;
			}
			throw new ArgumentNullException();
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00002C44 File Offset: 0x00000E44
		public static object GetPropertyValue(Control control, string propertyName)
		{
			if (control != null && !string.IsNullOrEmpty(propertyName))
			{
				object result;
				if (control.InvokeRequired)
				{
					result = control.Invoke(new Utility.PropertyGetInvoker(Utility.GetPropertyValue), new object[]
					{
						control,
						propertyName
					});
				}
				else
				{
					PropertyInfo property = Utility.GetProperty(control, propertyName);
					if (property != null)
					{
						if (!property.CanRead)
						{
							throw new Exception(control.GetType().ToString() + "." + propertyName + " is write-only property.");
						}
						result = property.GetValue(control, null);
					}
					else
					{
						result = null;
					}
				}
				return result;
			}
			throw new ArgumentNullException();
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00002EC4 File Offset: 0x000010C4
		public static void GonewRowJanus(GridEX grdList, string ColumnName, string sValue)
		{
			GridEXRow row2 = (from row in grdList.GetDataRows()
			let loz2 = row.Cells[ColumnName].Value
			where loz2 != null && loz2.ToString().Equals(sValue)
			select row).FirstOrDefault<GridEXRow>();
			grdList.MoveTo(row2);
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00002F44 File Offset: 0x00001144
		public static bool TryToSetBindData(object objectToBind, string propertyName, object sourceData, string memberName)
		{
			bool result;
			try
			{
				try
				{
					((Control)objectToBind).DataBindings.Clear();
				}
				catch (Exception ex)
				{
				}
				((Control)objectToBind).DataBindings.Add(new Binding(propertyName, sourceData, memberName, true, DataSourceUpdateMode.OnPropertyChanged));
				result = true;
			}
			catch (Exception ex)
			{
				throw;
			}
			return result;
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00002FB0 File Offset: 0x000011B0
		public static string Bodau(string s)
		{
			if (!string.IsNullOrEmpty(s.Trim()))
			{
				for (int i = 1; i <= s.Length; i++)
				{
					string text = Strings.Mid(s, i, 1);
					string text2 = text;
					switch (text2)
					{
					case "â":
					case "ă":
					case "ấ":
					case "ầ":
					case "ậ":
					case "ẫ":
					case "ẩ":
					case "ắ":
					case "ằ":
					case "ẵ":
					case "ẳ":
					case "ặ":
					case "á":
					case "à":
					case "ả":
					case "ã":
					case "ạ":
						s = s.Replace(text, "a");
						break;
					case "Â":
					case "Ă":
					case "Ấ":
					case "Ầ":
					case "Ậ":
					case "Ẫ":
					case "Ẩ":
					case "Ắ":
					case "Ằ":
					case "Ẵ":
					case "Ẳ":
					case "Ặ":
					case "Á":
					case "À":
					case "Ả":
					case "Ã":
					case "Ạ":
						s = s.Replace(text, "A");
						break;
					case "ó":
					case "ò":
					case "ỏ":
					case "õ":
					case "ọ":
					case "ô":
					case "ố":
					case "ồ":
					case "ổ":
					case "ỗ":
					case "ộ":
					case "ơ":
					case "ớ":
					case "ờ":
					case "ợ":
					case "ở":
					case "ỡ":
						s = s.Replace(text, "o");
						break;
					case "Ó":
					case "Ò":
					case "Ỏ":
					case "Õ":
					case "Ọ":
					case "Ô":
					case "Ố":
					case "Ồ":
					case "Ổ":
					case "Ỗ":
					case "Ộ":
					case "Ơ":
					case "Ớ":
					case "Ờ":
					case "Ợ":
					case "Ở":
					case "Ỡ":
						s = s.Replace(text, "O");
						break;
					case "ư":
					case "ứ":
					case "ừ":
					case "ự":
					case "ử":
					case "ữ":
					case "ù":
					case "ú":
					case "ủ":
					case "ũ":
					case "ụ":
						s = s.Replace(text, "u");
						break;
					case "Ư":
					case "Ứ":
					case "Ừ":
					case "Ự":
					case "Ử":
					case "Ữ":
					case "Ù":
					case "Ú":
					case "Ủ":
					case "Ũ":
					case "Ụ":
						s = s.Replace(text, "U");
						break;
					case "ê":
					case "ế":
					case "ề":
					case "ệ":
					case "ể":
					case "ễ":
					case "è":
					case "é":
					case "ẻ":
					case "ẽ":
					case "ẹ":
						s = s.Replace(text, "e");
						break;
					case "Ê":
					case "Ế":
					case "Ề":
					case "Ệ":
					case "Ể":
					case "Ễ":
					case "È":
					case "É":
					case "Ẻ":
					case "Ẽ":
					case "Ẹ":
						s = s.Replace(text, "E");
						break;
					case "í":
					case "ì":
					case "ị":
					case "ỉ":
					case "ĩ":
						s = s.Replace(text, "i");
						break;
					case "Í":
					case "Ì":
					case "Ỉ":
					case "Ĩ":
					case "Ị":
						s = s.Replace(text, "I");
						break;
					case "ý":
					case "ỳ":
					case "ỵ":
					case "ỷ":
					case "ỹ":
						s = s.Replace(text, "y");
						break;
					case "Ý":
					case "Ỳ":
					case "Ỵ":
					case "Ỷ":
					case "Ỹ":
						s = s.Replace(text, "Y");
						break;
					case "đ":
						s = s.Replace(text, "d");
						break;
					case "Đ":
						s = s.Replace(text, "D");
						break;
					}
				}
			}
			return s;
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00003A30 File Offset: 0x00001C30
		public Image GetThumbnail(Image imgToResize, Size size)
		{
			int width = imgToResize.Width;
			int height = imgToResize.Height;
			float num = (float)size.Width / (float)width;
			float num2 = (float)size.Height / (float)height;
			float num3;
			if (num2 < num)
			{
				num3 = num2;
			}
			else
			{
				num3 = num;
			}
			int width2 = (int)((float)width * num3);
			int height2 = (int)((float)height * num3);
			Bitmap bitmap = new Bitmap(width2, height2);
			Graphics graphics = Graphics.FromImage(bitmap);
			graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
			graphics.SmoothingMode = SmoothingMode.HighQuality;
			graphics.CompositingQuality = CompositingQuality.HighQuality;
			graphics.DrawImage(imgToResize, 0, 0, width2, height2);
			graphics.Dispose();
			return bitmap;
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00003AEC File Offset: 0x00001CEC
		public static void grdExVisiableColName(GridEX grdList, string colName, bool b_Visiable)
		{
			if (grdList.RootTable.Columns.Contains(colName))
			{
				grdList.RootTable.Columns[colName].Visible = b_Visiable;
			}
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00003B2C File Offset: 0x00001D2C
		public static void SetGridEXSortKey(GridEX grdList, GridEXColumn gridExColumn, Janus.Windows.GridEX.SortOrder sortOrder)
		{
			try
			{
				GridEXSortKey sortKey = new GridEXSortKey(gridExColumn, sortOrder);
				grdList.RootTable.SortKeys.Add(sortKey);
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00003B70 File Offset: 0x00001D70
		public static void SetGridEXSortKey(GridEX grdList, string gridExColumnName, Janus.Windows.GridEX.SortOrder sortOrder)
		{
			try
			{
				if (grdList.RootTable.Columns.Contains(gridExColumnName))
				{
					GridEXColumn column = grdList.RootTable.Columns[gridExColumnName];
					GridEXSortKey sortKey = new GridEXSortKey(column, sortOrder);
					grdList.RootTable.SortKeys.Add(sortKey);
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00003BE0 File Offset: 0x00001DE0
		public static object GetValueDatatableColụmn(DataTable dt, string SearchColumn, string ValueColumn, object sValue)
		{
			object result;
			try
			{
				foreach (object obj in dt.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (dataRow[SearchColumn].ToString() == sValue.ToString())
					{
						return dataRow[ValueColumn];
					}
				}
				result = null;
			}
			catch (Exception)
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00003C84 File Offset: 0x00001E84
		public static object GetValueOfDataRowFields(DataRow dr, string fieldName, object defaultVal)
		{
			object result;
			try
			{
				if (!dr.Table.Columns.Contains(fieldName))
				{
					result = defaultVal;
				}
				else
				{
					result = dr[fieldName];
				}
			}
			catch (Exception)
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00003CD0 File Offset: 0x00001ED0
		public static string ConvertDayVietnamese(string DayEn)
		{
			string result = "";
			switch (DayEn)
			{
			case "Monday":
				result = "Thứ 2";
				break;
			case "Tuesday":
				result = "Thứ 3";
				break;
			case "Wednesday":
				result = "Thứ 4";
				break;
			case "Thursday":
				result = "Thứ 5";
				break;
			case "Friday":
				result = "Thứ 6";
				break;
			case "Saturday":
				result = "Thứ 7";
				break;
			case "Sunday":
				result = "Chủ nhật";
				break;
			}
			return result;
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00003DC8 File Offset: 0x00001FC8
		public static string GetPatientSex(int PatientSex)
		{
			string result = "Nam";
			switch (PatientSex)
			{
			case 0:
				result = "Nam";
				break;
			case 1:
				result = "Nữ";
				break;
			case 2:
				result = "Khác";
				break;
			}
			return result;
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00003E10 File Offset: 0x00002010
		public static string UpperCaseFirstLetter(string str)
		{
			string result;
			try
			{
				string text = str;
				if (!string.IsNullOrEmpty(str))
				{
					string[] array = str.Split(new char[]
					{
						' '
					});
					for (int i = 0; i < array.Length; i++)
					{
						string text2 = array[i].ToLower();
						if (text2.Trim().Length > 0)
						{
							array[i] = text2[0].ToString().ToUpper() + text2.Substring(1);
						}
					}
					text = string.Join(" ", array);
				}
				result = text;
			}
			catch
			{
				result = str;
			}
			return result;
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00003ED0 File Offset: 0x000020D0
		public static bool IsCheckConnected(string strservers, string DbName, string users, string password)
		{
			string text = "";
			bool result = false;
			text = text + "packet size=4096;workstation id=" + strservers;
			text = text + ";data source=" + strservers;
			text = text + " ;persist security info=False;initial catalog=" + DbName;
			text = text + ";uid=" + users;
			text = text + ";pwd=" + password;
			SqlConnection sqlConnection = new SqlConnection(text);
			try
			{
				sqlConnection.Open();
				sqlConnection.Close();
				sqlConnection.Dispose();
				result = true;
			}
			catch
			{
				result = false;
			}
			return result;
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00003F68 File Offset: 0x00002168
		public static string RemoveSpecialCharacters(string str)
		{
			string text = "~`!@#$%^&)([]{}|+-;'\"?><\\";
			string text2 = "";
			for (int i = 0; i <= str.Length - 1; i++)
			{
				string text3 = str.Substring(i, 1);
				if (text.Contains(text3))
				{
					text3 = "";
				}
				text2 += text3;
			}
			return text2;
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00003FD0 File Offset: 0x000021D0
		public static void InitSubSonic(string SqlConnstr, string ProviderName)
		{
			DataService.Providers = new DataProviderCollection();
			CustomSqlProvider provider = new CustomSqlProvider(SqlConnstr);
			if (DataService.Providers[ProviderName] == null)
			{
				DataService.Providers.Add(provider);
				DataService.Provider = provider;
			}
			else
			{
				DataService.Provider.DefaultConnectionString = SqlConnstr;
			}
		}

		// Token: 0x0600002D RID: 45 RVA: 0x0000402C File Offset: 0x0000222C
		public static void AddColumnAlltoDataTable(ref DataTable dt, string SelectedValueName, string DisplayValueName, string FirstValueToDisplay)
		{
			if (dt != null)
			{
				DataRow dataRow = dt.NewRow();
				dataRow[SelectedValueName] = -1;
				dataRow[DisplayValueName] = FirstValueToDisplay;
				if (dt.Columns.Contains(DmucDoituongkcb.Columns.SttHthi))
				{
					dataRow[DmucDoituongkcb.Columns.SttHthi] = 0;
				}
				if (dt.Columns.Contains(SysRole.Columns.IParentRole))
				{
					dataRow[SysRole.Columns.IParentRole] = 1;
				}
				if (dt.Columns.Contains(SysRole.Columns.FpSBranchID))
				{
					dataRow[SysRole.Columns.FpSBranchID] = globalVariables.Branch_ID;
				}
				if (dt.Columns.Contains(DmucNhanvien.Columns.MaLoainhanvien))
				{
					dataRow[DmucNhanvien.Columns.MaLoainhanvien] = 1;
				}
				if (dt.Columns.Contains(DmucKhoaphong.Columns.IdKhoaphong))
				{
					dataRow[DmucKhoaphong.Columns.IdKhoaphong] = -1;
				}
				if (dt.Columns.Contains(DmucChung.Columns.TrangThai))
				{
					dataRow[DmucChung.Columns.TrangThai] = 1;
				}
				if (dt.Columns.Contains(DmucKhoaphong.Columns.PhongChucnang))
				{
					dataRow[DmucKhoaphong.Columns.PhongChucnang] = 1;
				}
				if (dt.Columns.Contains(DmucKhoaphong.Columns.KieuKhoaphong))
				{
					dataRow[DmucKhoaphong.Columns.KieuKhoaphong] = 0;
				}
				if (dt.Columns.Contains(DmucKhoaphong.Columns.MaCha))
				{
					dataRow[DmucKhoaphong.Columns.MaCha] = 0;
				}
				if (dt.Columns.Contains(TDmucKho.Columns.MaKho))
				{
					dataRow[TDmucKho.Columns.MaKho] = "";
				}
				if (dt.Columns.Contains(DmucDoituongkcb.Columns.SttHthi))
				{
					dataRow[DmucDoituongkcb.Columns.SttHthi] = 0;
				}
				if (dt.Columns.Contains(DmucDoituongkcb.Columns.PhantramDungtuyen))
				{
					dataRow[DmucDoituongkcb.Columns.PhantramDungtuyen] = 0;
				}
				if (dt.Columns.Contains(DmucDoituongkcb.Columns.IdLoaidoituongKcb))
				{
					dataRow[DmucDoituongkcb.Columns.IdLoaidoituongKcb] = 0;
				}
				dt.Rows.Add(dataRow);
				dt.AcceptChanges();
			}
		}

		// Token: 0x0600002E RID: 46 RVA: 0x000042A0 File Offset: 0x000024A0
		public static void AddColumnAlltoUserDataTable(ref DataTable dt, string SelectedValueName, string FirstValueToDisplay)
		{
			if (dt != null)
			{
				DataRow dataRow = dt.NewRow();
				dataRow[SelectedValueName] = FirstValueToDisplay;
				if (dt.Columns.Contains(SysRole.Columns.FpSBranchID))
				{
					dataRow[SysRole.Columns.FpSBranchID] = "";
				}
				dt.Rows.Add(dataRow);
				dt.AcceptChanges();
			}
		}

		// Token: 0x0600002F RID: 47 RVA: 0x0000430C File Offset: 0x0000250C
		public static int GetItemsChecked(DataTable dt, string CheckColumnName)
		{
			int num = 0;
			foreach (object obj in dt.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				if (dataRow[CheckColumnName] != DBNull.Value && dataRow[CheckColumnName] != null && Convert.ToInt16(dataRow[CheckColumnName]) == 1)
				{
					num++;
				}
			}
			return num;
		}

		// Token: 0x06000030 RID: 48 RVA: 0x000043B0 File Offset: 0x000025B0
		public static void SetMsg(Label lblMsg, string Message, bool isErr)
		{
			if (isErr)
			{
				lblMsg.ForeColor = Color.Red;
			}
			else
			{
				lblMsg.ForeColor = Color.DarkBlue;
			}
			lblMsg.Text = Message;
			Application.DoEvents();
		}

		// Token: 0x06000031 RID: 49 RVA: 0x000043F2 File Offset: 0x000025F2
		public static void SetColor(Label lblMsg, Color _color)
		{
			lblMsg.ForeColor = _color;
			Application.DoEvents();
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00004404 File Offset: 0x00002604
		public static void SetMsg(ToolStripStatusLabel lblMsg, string Message, bool isErr)
		{
			if (isErr)
			{
				lblMsg.ForeColor = Color.Red;
			}
			else
			{
				lblMsg.ForeColor = Color.DarkBlue;
			}
			lblMsg.Text = Message;
			Application.DoEvents();
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00004448 File Offset: 0x00002648
		public static void SetMsg(UIStatusBarPanel lblMsg, string Message, bool isErr)
		{
			if (isErr)
			{
				lblMsg.FormatStyle.ForeColor = Color.Red;
			}
			else
			{
				lblMsg.FormatStyle.ForeColor = Color.DarkBlue;
			}
			lblMsg.Text = Message;
			Application.DoEvents();
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00004494 File Offset: 0x00002694
		public static void SetMsg(UIStatusBarPanel lblMsg, string Message)
		{
			lblMsg.Text = Message;
			Application.DoEvents();
		}

		// Token: 0x06000035 RID: 53 RVA: 0x000044A8 File Offset: 0x000026A8
		public static byte Bool2byte(bool obj)
		{
			return obj ? Convert.ToByte(1) : Convert.ToByte(0);
		}

		// Token: 0x06000036 RID: 54 RVA: 0x000044CC File Offset: 0x000026CC
		public static bool Byte2Bool(byte obj)
		{
			return obj == 1;
		}

		// Token: 0x06000037 RID: 55 RVA: 0x000044E4 File Offset: 0x000026E4
		public static bool Byte2Bool(byte? obj)
		{
			byte? b = obj;
			int? num = (b != null) ? new int?((int)b.GetValueOrDefault()) : null;
			return num != null && obj.Value == 1;
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00004530 File Offset: 0x00002730
		public static byte ByteDbnull(object obj)
		{
			byte result;
			if (obj == null || obj == DBNull.Value || !Utility.IsNumeric(obj))
			{
				result = 0;
			}
			else
			{
				result = Convert.ToByte(obj);
			}
			return result;
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00004568 File Offset: 0x00002768
		public static int Songay(DateTime from, DateTime to)
		{
			double num = Math.Ceiling((to - from).TotalHours);
			int result;
			if (num < 24.0)
			{
				if (PropertyLib._NoitruProperties.Tinh1Ngayneunhohon24h)
				{
					result = 1;
				}
				else if (num >= (double)PropertyLib._NoitruProperties.Sogiotinh)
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
				int num2 = (int)num / 24;
				int num3 = (int)num % 24;
				int num4 = 0;
				if (num3 >= PropertyLib._NoitruProperties.Sogiotinh)
				{
					num4 = 1;
				}
				result = num2 + num4;
			}
			return result;
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00004604 File Offset: 0x00002804
		public static byte ByteDbnull(object obj, object DefaultVal)
		{
			byte result;
			if (obj == null || obj == DBNull.Value || !Utility.IsNumeric(obj))
			{
				result = Convert.ToByte(DefaultVal);
			}
			else
			{
				result = Convert.ToByte(obj);
			}
			return result;
		}

		// Token: 0x0600003B RID: 59 RVA: 0x00004640 File Offset: 0x00002840
		public static byte isTrue(byte _value, byte truevalue, byte falsevalue)
		{
			byte result;
			if (Utility.ByteDbnull(_value, 0) == 1)
			{
				result = truevalue;
			}
			else
			{
				result = falsevalue;
			}
			return result;
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00004674 File Offset: 0x00002874
		public static byte isTrue(byte? _value, byte truevalue, byte falsevalue)
		{
			byte result;
			if (Utility.ByteDbnull(_value, 0) == 1)
			{
				result = truevalue;
			}
			else
			{
				result = falsevalue;
			}
			return result;
		}

		// Token: 0x0600003D RID: 61 RVA: 0x000046A8 File Offset: 0x000028A8
		public static bool isTrue(byte _value)
		{
			return Utility.ByteDbnull(_value, 0) == 1;
		}

		// Token: 0x0600003E RID: 62 RVA: 0x000046D0 File Offset: 0x000028D0
		public static bool isTrue(byte? _value)
		{
			return Utility.ByteDbnull(_value, 0) == 1;
		}

		// Token: 0x0600003F RID: 63 RVA: 0x000046F8 File Offset: 0x000028F8
		public static void TryToFilter(DataView dv, string RowFilter)
		{
			try
			{
				dv.RowFilter = RowFilter;
			}
			catch
			{
				dv.RowFilter = "1=1";
			}
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00004734 File Offset: 0x00002934
		public static int GetItemsChecked(DataView dtv, string CheckColumnName)
		{
			int num = 0;
			foreach (object obj in dtv)
			{
				DataRowView dataRowView = (DataRowView)obj;
				if (dataRowView[CheckColumnName] != DBNull.Value && dataRowView[CheckColumnName] != null && Convert.ToInt16(dataRowView[CheckColumnName]) == 1)
				{
					num++;
				}
			}
			return num;
		}

		// Token: 0x06000041 RID: 65 RVA: 0x000047D4 File Offset: 0x000029D4
		public static bool NumbersOnly(char pstrChar, TextBox oTextBox)
		{
			return pstrChar.ToString() != "\b" && (!Utility.IsNumeric(pstrChar) && !Utility.IsNumeric(pstrChar.ToString() + oTextBox.Text));
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00004830 File Offset: 0x00002A30
		public static DataRow FetchOnebyCondition(DataTable dt, string filterExpression)
		{
			DataRow result;
			try
			{
				DataRow[] array = dt.Select(filterExpression);
				if (array.GetLength(0) > 0)
				{
					result = array[0];
				}
				else
				{
					result = null;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
				result = null;
			}
			return result;
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00004888 File Offset: 0x00002A88
		private static string GetStaffRowFilter(string StaffType)
		{
			string text = "";
			string[] array = StaffType.Split(new char[]
			{
				','
			});
			for (int i = 0; i <= array.Length - 1; i++)
			{
				if (!Utility.IsNumeric(array[i]))
				{
					return "1=1";
				}
				text = text + " StaffType_ID=" + array[i] + " OR ";
			}
			return text.Substring(0, text.LastIndexOf(" OR "));
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00004910 File Offset: 0x00002B10
		public static string GetOnlyGuardians()
		{
			return Utility.GetStaffRowFilter(globalVariables.Guardian);
		}

		// Token: 0x06000045 RID: 69 RVA: 0x0000492C File Offset: 0x00002B2C
		public static string GetOnlyClerks()
		{
			return Utility.GetStaffRowFilter(globalVariables.Clerk);
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00004948 File Offset: 0x00002B48
		public static string GetOnlyAssistants()
		{
			return Utility.GetStaffRowFilter(globalVariables.Assistant);
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00004964 File Offset: 0x00002B64
		public static string GetOnlyReceptionists()
		{
			return Utility.GetStaffRowFilter(globalVariables.Receptionist);
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00004980 File Offset: 0x00002B80
		public static string GetOnlyDiagnosticDoctors()
		{
			return Utility.GetStaffRowFilter(globalVariables.DiagnosticDoctor);
		}

		// Token: 0x06000049 RID: 73 RVA: 0x0000499C File Offset: 0x00002B9C
		public static string GetOnlyAssignDoctors()
		{
			return Utility.GetStaffRowFilter(globalVariables.AssignDoctor);
		}

		// Token: 0x0600004A RID: 74 RVA: 0x000049B8 File Offset: 0x00002BB8
		public static string GetOnlyAccountants()
		{
			return Utility.GetStaffRowFilter(globalVariables.Accountant);
		}

		// Token: 0x0600004B RID: 75 RVA: 0x000049D4 File Offset: 0x00002BD4
		public static string GetOnlyDruggists()
		{
			return Utility.GetStaffRowFilter(globalVariables.Druggist);
		}

		// Token: 0x0600004C RID: 76 RVA: 0x000049F0 File Offset: 0x00002BF0
		public static string GetOnlyDoctors()
		{
			return Utility.GetStaffRowFilter(globalVariables.Doctors);
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00004A0C File Offset: 0x00002C0C
		public static string GetOnlyStoreKeepers()
		{
			return Utility.GetStaffRowFilter(globalVariables.StoreKeepers);
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00004A28 File Offset: 0x00002C28
		public static DataRow[] FetchAllsbyCondition(DataTable dt, string filterExpression)
		{
			DataRow[] result;
			try
			{
				DataRow[] array = dt.Select(filterExpression);
				if (array.GetLength(0) > 0)
				{
					result = array;
				}
				else
				{
					result = null;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
				result = null;
			}
			return result;
		}

		// Token: 0x0600004F RID: 79 RVA: 0x00004A7C File Offset: 0x00002C7C
		public static void FromObjectToDatarow(object obj, ref DataRow dr)
		{
			try
			{
				if (dr != null && obj != null)
				{
					foreach (object obj2 in dr.Table.Columns)
					{
						DataColumn dataColumn = (DataColumn)obj2;
						foreach (PropertyInfo propertyInfo in obj.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
						{
							if (propertyInfo.Name.ToUpper() == dataColumn.ColumnName.ToUpper() || propertyInfo.Name.Replace("_", "").ToUpper() == dataColumn.ColumnName.Replace("_", "").ToUpper())
							{
								try
								{
									dr[dataColumn.ColumnName] = ((propertyInfo.GetValue(obj, null) == null) ? DBNull.Value : propertyInfo.GetValue(obj, null));
								}
								catch
								{
								}
								break;
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.ToString());
			}
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00004C20 File Offset: 0x00002E20
		public static void MapValueFromEntityIntoObjectInfor(object ObjectInfo, DataTable Entity)
		{
			try
			{
				if (Entity != null && ObjectInfo != null && Entity.Rows.Count > 0)
				{
					foreach (object obj in Entity.Columns)
					{
						DataColumn dataColumn = (DataColumn)obj;
						foreach (FieldInfo fieldInfo in ObjectInfo.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
						{
							if (fieldInfo.Name.ToUpper() == dataColumn.ColumnName.ToUpper())
							{
								if (Entity.Rows[0][dataColumn.ColumnName] == DBNull.Value || Entity.Rows[0][dataColumn.ColumnName] == null)
								{
									fieldInfo.SetValue(ObjectInfo, null);
								}
								else
								{
									fieldInfo.SetValue(ObjectInfo, Entity.Rows[0][dataColumn.ColumnName]);
								}
								break;
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.ToString());
			}
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00004DAC File Offset: 0x00002FAC
		public static void MapValueFromEntityIntoObjectInfor(object ObjectInfo, DataRowView DRV)
		{
			try
			{
				if (DRV != null && ObjectInfo != null)
				{
					foreach (object obj in DRV.DataView.Table.Columns)
					{
						DataColumn dataColumn = (DataColumn)obj;
						foreach (FieldInfo fieldInfo in ObjectInfo.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
						{
							if (fieldInfo.Name.ToUpper() == dataColumn.ColumnName.ToUpper())
							{
								if (DRV[dataColumn.ColumnName] == DBNull.Value || DRV[dataColumn.ColumnName] == null)
								{
									fieldInfo.SetValue(ObjectInfo, null);
								}
								else
								{
									fieldInfo.SetValue(ObjectInfo, DRV[dataColumn.ColumnName]);
								}
								break;
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.ToString());
			}
		}

		// Token: 0x06000052 RID: 82 RVA: 0x00004F14 File Offset: 0x00003114
		public static void MapValueFromEntityIntoObjectInfor(object ObjectInfo, DataRow Entity)
		{
			try
			{
				if (Entity != null && ObjectInfo != null)
				{
					foreach (object obj in Entity.Table.Columns)
					{
						DataColumn dataColumn = (DataColumn)obj;
						foreach (FieldInfo fieldInfo in ObjectInfo.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
						{
							if (fieldInfo.Name.ToUpper() == dataColumn.ColumnName.ToUpper())
							{
								if (Entity[dataColumn.ColumnName] == DBNull.Value || Entity[dataColumn.ColumnName] == null)
								{
									fieldInfo.SetValue(ObjectInfo, null);
								}
								else
								{
									fieldInfo.SetValue(ObjectInfo, Entity[dataColumn.ColumnName]);
								}
								break;
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.ToString());
			}
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00005078 File Offset: 0x00003278
		public static string GetIPAddress()
		{
			string result;
			try
			{
				result = Dns.Resolve(Dns.GetHostName()).AddressList[0].ToString();
			}
			catch (Exception ex)
			{
				result = "127.0.0.1";
			}
			return result;
		}

		// Token: 0x06000054 RID: 84 RVA: 0x000050BC File Offset: 0x000032BC
		public static string GetComputerName()
		{
			return Environment.MachineName;
		}

		// Token: 0x06000055 RID: 85 RVA: 0x000050D4 File Offset: 0x000032D4
		public static string GetAccountName()
		{
			return Environment.UserName;
		}

		// Token: 0x06000056 RID: 86 RVA: 0x000050EC File Offset: 0x000032EC
		public static ActionResult SaveTrace(TraceInfor trace, SqlTransaction Trans)
		{
			ActionResult result;
			if (trace == null)
			{
				result = ActionResult.Success;
			}
			else
			{
				result = new TraceController(trace).Save(Trans);
			}
			return result;
		}

		// Token: 0x06000057 RID: 87 RVA: 0x0000511C File Offset: 0x0000331C
		public static TraceInfor GetTraceObjectFromHeader(DataTable Header)
		{
			TraceInfor traceInfor = new TraceInfor();
			TraceInfor result;
			try
			{
				if (Header.Equals(null))
				{
					result = null;
				}
				else
				{
					traceInfor.pID = Utility.Int32Dbnull(Header.Rows[0]["ID"], 0);
					traceInfor.pBranchID = Utility.CorrectStringValue(Utility.sDbnull(Header.Rows[0]["BranchID"]));
					traceInfor.pUserName = Utility.CorrectStringValue(Utility.sDbnull(Header.Rows[0]["UserName"]));
					traceInfor.pCreatedDate = Utility.CorrectStringValue(Utility.sDbnull(Header.Rows[0]["CreatedDate"]));
					traceInfor.pIPAddress = Utility.CorrectStringValue(Utility.sDbnull(Header.Rows[0]["IPAddress"]));
					traceInfor.ComputerName = Utility.CorrectStringValue(Utility.sDbnull(Header.Rows[0]["ComputerName"]));
					traceInfor.AccountName = Utility.CorrectStringValue(Utility.sDbnull(Header.Rows[0]["AccountName"]));
					traceInfor.DLLName = Utility.CorrectStringValue(Utility.sDbnull(Header.Rows[0]["DLLName"]));
					traceInfor.pSubSystemName = Utility.CorrectStringValue(Utility.sDbnull(Header.Rows[0]["SubSystemName"]));
					traceInfor.pFunctionID = (int)Utility.Int16Dbnull(Header.Rows[0]["FunctionID"]);
					traceInfor.FunctionName = Utility.CorrectStringValue(Utility.sDbnull(Header.Rows[0]["FunctionName"]));
					traceInfor.pTableName = Utility.CorrectStringValue(Utility.sDbnull(Header.Rows[0]["TableName"]));
					traceInfor.pDesc = Utility.CorrectStringValue(Utility.sDbnull(Header.Rows[0]["Desc"]));
					traceInfor.pLO = Utility.Int16Dbnull(Header.Rows[0]["LOT"], 0);
					result = traceInfor;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi lấy đối tượng vết từ Header:\n" + ex.Message);
				result = null;
			}
			return result;
		}

		// Token: 0x06000058 RID: 88 RVA: 0x000053A0 File Offset: 0x000035A0
		public static TraceInfor GetTraceObjectFromHeader(DataSet Header)
		{
			TraceInfor traceInfor = new TraceInfor();
			TraceInfor result;
			try
			{
				if (Header.Equals(null) || Header.Tables.Count <= 0 || Header.Tables["Header"].Rows.Count <= 0)
				{
					result = null;
				}
				else
				{
					traceInfor.pID = Utility.Int32Dbnull(Header.Tables["Header"].Rows[0]["ID"], 0);
					traceInfor.pBranchID = Utility.CorrectStringValue(Utility.sDbnull(Header.Tables["Header"].Rows[0]["BranchID"]));
					traceInfor.pUserName = Utility.CorrectStringValue(Utility.sDbnull(Header.Tables["Header"].Rows[0]["UserName"]));
					traceInfor.pCreatedDate = Utility.CorrectStringValue(Utility.sDbnull(Header.Tables["Header"].Rows[0]["CreatedDate"]));
					traceInfor.pIPAddress = Utility.CorrectStringValue(Utility.sDbnull(Header.Tables["Header"].Rows[0]["IPAddress"]));
					traceInfor.ComputerName = Utility.CorrectStringValue(Utility.sDbnull(Header.Tables["Header"].Rows[0]["ComputerName"]));
					traceInfor.AccountName = Utility.CorrectStringValue(Utility.sDbnull(Header.Tables["Header"].Rows[0]["AccountName"]));
					traceInfor.DLLName = Utility.CorrectStringValue(Utility.sDbnull(Header.Tables["Header"].Rows[0]["DLLName"]));
					traceInfor.pSubSystemName = Utility.CorrectStringValue(Utility.sDbnull(Header.Tables["Header"].Rows[0]["SubSystemName"]));
					traceInfor.pFunctionID = (int)Utility.Int16Dbnull(Header.Tables["Header"].Rows[0]["FunctionID"]);
					traceInfor.FunctionName = Utility.CorrectStringValue(Utility.sDbnull(Header.Tables["Header"].Rows[0]["FunctionName"]));
					traceInfor.pTableName = Utility.CorrectStringValue(Utility.sDbnull(Header.Tables["Header"].Rows[0]["TableName"]));
					traceInfor.pDesc = Utility.CorrectStringValue(Utility.sDbnull(Header.Tables["Header"].Rows[0]["Desc"]));
					traceInfor.pLO = Utility.Int16Dbnull(Header.Tables["Header"].Rows[0]["LOT"], 0);
					result = traceInfor;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi lấy đối tượng vết từ Header:\n" + ex.Message);
				result = null;
			}
			return result;
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00005724 File Offset: 0x00003924
		public static object DateTimeToNUll(DateTime dt)
		{
			object result;
			if (dt.ToShortDateString() == DateTime.MinValue.ToShortDateString())
			{
				result = null;
			}
			else
			{
				result = dt;
			}
			return result;
		}

		// Token: 0x0600005A RID: 90 RVA: 0x00005760 File Offset: 0x00003960
		public static bool IsNumeric(object Value)
		{
			return Information.IsNumeric(Value);
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00005778 File Offset: 0x00003978
		public static bool NumbersOnly(char newChar, string CurrentString)
		{
			return newChar.ToString() != "\b" && (!Utility.IsNumeric(newChar.ToString()) && !Utility.IsNumeric(newChar.ToString() + CurrentString));
		}

		// Token: 0x0600005C RID: 92 RVA: 0x000057D0 File Offset: 0x000039D0
		public static void SetDataSourceForDataGridView(DataGridView varDataGridView, DataTable DataSource, bool AutogeneratedColumns, bool UseDefaultViewAsDataSource, string RowFilterExpression, string DefaultViewSort)
		{
			try
			{
				if (DataSource != null && DataSource.Columns.Count > 0)
				{
					varDataGridView.DataSource = null;
					varDataGridView.AutoGenerateColumns = false;
					if (UseDefaultViewAsDataSource)
					{
						if (DefaultViewSort.Trim() != "" && DefaultViewSort.Trim() != string.Empty)
						{
							DataSource.DefaultView.Sort = DefaultViewSort;
						}
						if (RowFilterExpression.Trim() != "" && RowFilterExpression.Trim() != string.Empty)
						{
							DataSource.DefaultView.RowFilter = RowFilterExpression;
						}
						varDataGridView.DataSource = DataSource.DefaultView;
					}
					else
					{
						varDataGridView.DataSource = DataSource;
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x0600005D RID: 93 RVA: 0x000058D0 File Offset: 0x00003AD0
		public static void SetCurrentCellOfDataGridView(DataGridView grd)
		{
			if (grd.RowCount > 0)
			{
				string firstColumnVisibleOfDataGridView = Utility.GetFirstColumnVisibleOfDataGridView(grd);
				if (firstColumnVisibleOfDataGridView != "")
				{
					grd.CurrentCell = grd[firstColumnVisibleOfDataGridView, 0];
				}
			}
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00005918 File Offset: 0x00003B18
		public static string GetFirstColumnVisibleOfDataGridView(DataGridView grd)
		{
			foreach (object obj in grd.Columns)
			{
				DataGridViewColumn dataGridViewColumn = (DataGridViewColumn)obj;
				if (dataGridViewColumn.Visible)
				{
					return dataGridViewColumn.Name;
				}
			}
			return "";
		}

		// Token: 0x0600005F RID: 95 RVA: 0x0000599C File Offset: 0x00003B9C
		public static void SetValue(ref object obj, string EqualValue, string WantedValue)
		{
			if (obj == null || obj == DBNull.Value)
			{
				obj = EqualValue;
			}
			if (obj.ToString() == EqualValue)
			{
				obj = WantedValue;
			}
		}

		// Token: 0x06000060 RID: 96 RVA: 0x000059E0 File Offset: 0x00003BE0
		public static void SetValue(object Compareobj, string EqualValue, ref object ObjectValueChanged, string ChangedValue)
		{
			if (Compareobj == null)
			{
				Compareobj = EqualValue;
			}
			if (Compareobj.ToString() == EqualValue)
			{
				ObjectValueChanged = ChangedValue;
			}
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00005A18 File Offset: 0x00003C18
		public static void CopyData(DataTable SourceTable, DataTable DesTable, bool ClearAllRowsBeforeCopy)
		{
			try
			{
				if (SourceTable == null || DesTable == null)
				{
					Utility.ShowMsg("Bạn chưa khởi tạo bảng nguồn và bảng đích! Một trong 2 bảng này đang có giá trị null.");
				}
				else
				{
					if (ClearAllRowsBeforeCopy)
					{
						DesTable.Rows.Clear();
					}
					foreach (object obj in SourceTable.Rows)
					{
						DataRow row = (DataRow)obj;
						DesTable.ImportRow(row);
					}
					DesTable.AcceptChanges();
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00005AD0 File Offset: 0x00003CD0
		public static void CopyData(DataRow SourceRow, ref DataRow DesRow)
		{
			try
			{
				if (SourceRow == null || DesRow == null)
				{
					Utility.ShowMsg("Bạn chưa khởi tạo Datarow nguồn và Datarow đích! Một trong 2 Datarow này đang có giá trị null.");
				}
				foreach (object obj in SourceRow.Table.Columns)
				{
					DataColumn dataColumn = (DataColumn)obj;
					if (DesRow.Table.Columns.Contains(dataColumn.ColumnName) && DesRow.Table.Columns[dataColumn.ColumnName].GetType().Equals(SourceRow.Table.Columns[dataColumn.ColumnName].GetType()))
					{
						DesRow[dataColumn.ColumnName] = SourceRow[dataColumn.ColumnName];
					}
				}
				DesRow.AcceptChanges();
			}
			catch
			{
			}
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00005BF0 File Offset: 0x00003DF0
		public static DataRow CopyData(DataRow SourceRow, DataTable DesTable)
		{
			DataRow dataRow = DesTable.NewRow();
			DataRow result;
			try
			{
				if (SourceRow == null || dataRow == null)
				{
					Utility.ShowMsg("Bạn chưa khởi tạo Datarow nguồn và Datarow đích! Một trong 2 Datarow này đang có giá trị null.");
					result = null;
				}
				else
				{
					foreach (object obj in SourceRow.Table.Columns)
					{
						DataColumn dataColumn = (DataColumn)obj;
						dataRow[dataColumn.ColumnName] = SourceRow[dataColumn.ColumnName];
					}
					result = dataRow;
				}
			}
			catch
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00005CB8 File Offset: 0x00003EB8
		public static DataRow GetDataRow(DataTable SourceTable, string[] fieldName, object[] Value)
		{
			DataRow result;
			try
			{
				foreach (object obj in SourceTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					bool flag = true;
					for (int i = 0; i <= fieldName.Length - 1; i++)
					{
						flag = (flag && dataRow[fieldName[i]].ToString() == Value[i].ToString());
					}
					if (flag)
					{
						return dataRow;
					}
				}
				result = null;
			}
			catch
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00005D88 File Offset: 0x00003F88
		public static DataRow GetDataRow(DataTable SourceTable, string fieldName, object Value)
		{
			DataRow result;
			try
			{
				foreach (object obj in SourceTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (dataRow[fieldName].ToString() == Value.ToString())
					{
						return dataRow;
					}
				}
				result = null;
			}
			catch
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000066 RID: 102 RVA: 0x00005E28 File Offset: 0x00004028
		public static Exception NewException(string ExMsg)
		{
			return new Exception(ExMsg);
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00005E40 File Offset: 0x00004040
		public static string GetValue(string OriginVal, bool RevalCanbeNull)
		{
			string result;
			if (RevalCanbeNull && string.IsNullOrEmpty(OriginVal.Trim()))
			{
				result = null;
			}
			else
			{
				result = Utility.NotEmptyStrValue(Utility.CorrectStringValue(OriginVal), " ");
			}
			return result;
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00005E80 File Offset: 0x00004080
		public static object FromDBNullToNull(object value)
		{
			object result;
			if (value == DBNull.Value)
			{
				result = null;
			}
			else
			{
				result = value;
			}
			return result;
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00005EA8 File Offset: 0x000040A8
		public static object FromNullToDBNull(object value)
		{
			object result;
			if (value == null)
			{
				result = DBNull.Value;
			}
			else
			{
				result = value;
			}
			return result;
		}

		// Token: 0x0600006A RID: 106 RVA: 0x00005ED0 File Offset: 0x000040D0
		public static string ChangeEmptyStringToNull(string OriginVal)
		{
			string result;
			if (string.IsNullOrEmpty(OriginVal.Trim()))
			{
				result = null;
			}
			else
			{
				result = OriginVal;
			}
			return result;
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00005EFC File Offset: 0x000040FC
		public static string NotEmptyStrValue(string OriginVal, string ReplaceVal)
		{
			string result;
			if (string.IsNullOrEmpty(OriginVal.Trim()))
			{
				result = ReplaceVal;
			}
			else
			{
				result = OriginVal;
			}
			return result;
		}

		// Token: 0x0600006C RID: 108 RVA: 0x00005F28 File Offset: 0x00004128
		public static string CorrectStringValue(string obj)
		{
			return obj.Replace("'", "''");
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00005F4C File Offset: 0x0000414C
		public static bool AcceptQuestion(string msg, string title, bool YesNoOrOKCancel)
		{
			return MessageBox.Show(msg, title, YesNoOrOKCancel ? MessageBoxButtons.YesNo : MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == (YesNoOrOKCancel ? DialogResult.Yes : DialogResult.OK);
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00005F83 File Offset: 0x00004183
		public static void ShowMsg(string Message)
		{
			MessageBox.Show(Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}

		// Token: 0x0600006F RID: 111 RVA: 0x00005F95 File Offset: 0x00004195
		public static void ShowMsg(string Message, string Title)
		{
			MessageBox.Show(Message, Title, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}

		// Token: 0x06000070 RID: 112 RVA: 0x00005FA3 File Offset: 0x000041A3
		public static void ShowMsg(string Message, string Title, MessageBoxIcon Icon)
		{
			MessageBox.Show(Message, Title, MessageBoxButtons.OK, Icon);
		}

		// Token: 0x06000071 RID: 113 RVA: 0x00005FB0 File Offset: 0x000041B0
		public static string sDbnull(object obj, bool NotAllowedEmptyString)
		{
			string result;
			if (obj == null || obj == DBNull.Value)
			{
				if (NotAllowedEmptyString)
				{
					result = " ";
				}
				else
				{
					result = "";
				}
			}
			else
			{
				result = Utility.DoTrim(obj.ToString());
			}
			return result;
		}

		// Token: 0x06000072 RID: 114 RVA: 0x00005FFC File Offset: 0x000041FC
		public static string GetPaymentStatus(int PaymentStatus)
		{
			string result = "Chưa thanh toán";
			switch (PaymentStatus)
			{
			case 0:
				result = "Chưa thanh toán";
				break;
			case 1:
				result = "Đã thanh toán";
				break;
			}
			return result;
		}

		// Token: 0x06000073 RID: 115 RVA: 0x00006038 File Offset: 0x00004238
		public static string sDbnull(object obj, object DefaultVal)
		{
			string result;
			if (obj == null || obj == DBNull.Value)
			{
				result = DefaultVal.ToString();
			}
			else
			{
				result = Utility.DoTrim(obj.ToString());
			}
			return result;
		}

		// Token: 0x06000074 RID: 116 RVA: 0x00006078 File Offset: 0x00004278
		public static string EmptytoDefaultValue(string obj, string DefaultVal)
		{
			string result;
			if (string.IsNullOrEmpty(obj.Trim()))
			{
				result = DefaultVal;
			}
			else
			{
				result = Utility.GetValue(obj, false);
			}
			return result;
		}

		// Token: 0x06000075 RID: 117 RVA: 0x000060AC File Offset: 0x000042AC
		public static string FormatDecimal()
		{
			return "{0:#,#.##}";
		}

		// Token: 0x06000076 RID: 118 RVA: 0x000060C4 File Offset: 0x000042C4
		public static string FormatDecimal1()
		{
			return "{0:#,#.00}";
		}

		// Token: 0x06000077 RID: 119 RVA: 0x000060DC File Offset: 0x000042DC
		public static string FormatDigit()
		{
			return "{0:#,#}";
		}

		// Token: 0x06000078 RID: 120 RVA: 0x000060F4 File Offset: 0x000042F4
		public static string sDbnull(object obj)
		{
			string result;
			if (obj == null || obj == DBNull.Value)
			{
				result = string.Empty;
			}
			else
			{
				result = Utility.DoTrim(obj.ToString());
			}
			return result;
		}

		// Token: 0x06000079 RID: 121 RVA: 0x00006130 File Offset: 0x00004330
		public static double fDbnull(object obj)
		{
			double result;
			if (obj == null || obj == DBNull.Value)
			{
				result = 0.0;
			}
			else
			{
				result = Convert.ToDouble(obj);
			}
			return result;
		}

		// Token: 0x0600007A RID: 122 RVA: 0x0000616B File Offset: 0x0000436B
		public static void FocusAndSelectAll(TextBox txt)
		{
			txt.Focus();
			txt.SelectAll();
		}

		// Token: 0x0600007B RID: 123 RVA: 0x0000617C File Offset: 0x0000437C
		public static string GetYYYYMMDDHHMMSS(DateTime dtp)
		{
			return string.Concat(new string[]
			{
				dtp.Year.ToString(),
				dtp.Month.ToString().PadLeft(2, '0'),
				dtp.Day.ToString().PadLeft(2, '0'),
				dtp.Hour.ToString().PadLeft(2, '0'),
				dtp.Minute.ToString().PadLeft(2, '0'),
				dtp.Second.ToString().PadLeft(2, '0')
			});
		}

		// Token: 0x0600007C RID: 124 RVA: 0x00006230 File Offset: 0x00004430
		public static string GetYYMMDDHHMMSS(DateTime dtp)
		{
			return dtp.ToString("yyMMddHHmmss");
		}

		// Token: 0x0600007D RID: 125 RVA: 0x00006250 File Offset: 0x00004450
		public static string GetFormatDateTime(DateTime dtp, string sFormatDateTime)
		{
			string result = "";
			try
			{
				result = dtp.ToString(sFormatDateTime);
			}
			catch (Exception)
			{
				result = dtp.ToString();
			}
			return result;
		}

		// Token: 0x0600007E RID: 126 RVA: 0x0000629C File Offset: 0x0000449C
		public static void CreateHeader(ref DataTable Header, action action, TraceInfor trace)
		{
			try
			{
				if (Header == null)
				{
					Utility.ShowMsg("Header chưa được khởi tạo. Đề nghị LTV khai báo Header=new Header() trước khi sử dụng thủ tục này!");
				}
				else if (trace != null)
				{
					DataRow dataRow = Header.NewRow();
					dataRow["action"] = action;
					dataRow["ID"] = trace.pID;
					dataRow["BranchID"] = Utility.CorrectStringValue(Utility.sDbnull(trace.pBranchID));
					dataRow["UserName"] = Utility.CorrectStringValue(Utility.sDbnull(trace.pUserName));
					dataRow["CreatedDate"] = Utility.CorrectStringValue(Utility.sDbnull(trace.pCreatedDate));
					dataRow["IPAddress"] = Utility.CorrectStringValue(Utility.sDbnull(trace.pIPAddress));
					dataRow["ComputerName"] = Utility.CorrectStringValue(Utility.sDbnull(trace.ComputerName));
					dataRow["AccountName"] = Utility.CorrectStringValue(Utility.sDbnull(trace.AccountName));
					dataRow["DLLName"] = Utility.CorrectStringValue(Utility.sDbnull(trace.DLLName));
					dataRow["SubSystemName"] = Utility.CorrectStringValue(Utility.sDbnull(trace.pSubSystemName));
					dataRow["FunctionID"] = Utility.CorrectStringValue(Utility.sDbnull(trace.pFunctionID));
					dataRow["FunctionName"] = Utility.CorrectStringValue(Utility.sDbnull(trace.FunctionName));
					dataRow["TableName"] = Utility.CorrectStringValue(Utility.sDbnull(trace.pTableName));
					dataRow["Desc"] = Utility.CorrectStringValue(Utility.sDbnull(trace.pDesc));
					dataRow["LOT"] = Utility.Int32Dbnull(trace.pLO, 0);
					Header.Rows.Add(dataRow);
					Header.AcceptChanges();
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi tạo Header từ Trace:\n" + ex.Message);
			}
		}

		// Token: 0x0600007F RID: 127 RVA: 0x000064D8 File Offset: 0x000046D8
		public static void CreateHeader(ref DataTable Header, action action, string BranchID, string UserName, string CreatedDate, string IPAddress, string SubSystemName, string FunctionID)
		{
			if (Header == null)
			{
				Utility.ShowMsg("Header chưa được khởi tạo. Đề nghị LTV khai báo Header=new Header() trước khi sử dụng thủ tục này!");
			}
			else
			{
				Header.Rows.Clear();
				DataRow dataRow = Header.NewRow();
				dataRow["action"] = action;
				dataRow["BranchID"] = BranchID;
				dataRow["UserName"] = UserName;
				dataRow["CreatedDate"] = CreatedDate;
				dataRow["IPAddress"] = IPAddress;
				dataRow["SubSystemName"] = SubSystemName;
				dataRow["FunctionID"] = FunctionID;
				Header.Rows.Add(dataRow);
				Header.AcceptChanges();
			}
		}

		// Token: 0x06000080 RID: 128 RVA: 0x00006594 File Offset: 0x00004794
		public static void CreateHeader(ref DataTable Header, action action, string BranchID, string UserName, string CreatedDate, string IPAddress, string SubSystemName, string FunctionID, string TableName, string Desc, short LO)
		{
			if (Header == null)
			{
				Utility.ShowMsg("Header chưa được khởi tạo. Đề nghị LTV khai báo Header=new Header() trước khi sử dụng thủ tục này!");
			}
			else
			{
				Header.Rows.Clear();
				DataRow dataRow = Header.NewRow();
				dataRow["action"] = action;
				dataRow["BranchID"] = BranchID;
				dataRow["UserName"] = UserName;
				dataRow["CreatedDate"] = CreatedDate;
				dataRow["IPAddress"] = IPAddress;
				dataRow["SubSystemName"] = SubSystemName;
				dataRow["FunctionID"] = FunctionID;
				dataRow["TableName"] = TableName;
				dataRow["Desc"] = Desc;
				dataRow["LO"] = LO;
				Header.Rows.Add(dataRow);
				Header.AcceptChanges();
			}
		}

		// Token: 0x06000081 RID: 129 RVA: 0x00006680 File Offset: 0x00004880
		public static void MergeHeader(ref DataSet Entity, DataTable Header)
		{
			try
			{
				if (Entity.Equals(null))
				{
					Utility.ShowMsg("Bạn phải khởi tạo Entity trước khi thực hiện hàm này");
				}
				else if (Header.Equals(null))
				{
					Utility.ShowMsg("Bạn phải khởi tạo Header trước khi thực hiện hàm này");
				}
				else if (Entity.Tables.Contains(Header.TableName))
				{
					Entity.Tables.Remove(Header.TableName);
					Entity.AcceptChanges();
					Entity.Merge(Header);
					Entity.AcceptChanges();
				}
				else
				{
					Entity.Merge(Header);
					Entity.AcceptChanges();
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi gắn Header vào Entity:\n" + ex.Message);
			}
		}

		// Token: 0x06000082 RID: 130 RVA: 0x00006758 File Offset: 0x00004958
		public static void ResetEntity(ref DataTable Entity)
		{
			if (Entity != null)
			{
				Entity.Rows.Clear();
			}
		}

		// Token: 0x06000083 RID: 131 RVA: 0x00006780 File Offset: 0x00004980
		public static void ResetEntity(ref DataSet Entity)
		{
			if (Entity != null)
			{
				Entity.Tables.Clear();
			}
		}

		// Token: 0x06000084 RID: 132 RVA: 0x000067A8 File Offset: 0x000049A8
		public static string FormatCurrecy()
		{
			return "{0:#,#.##}";
		}

		// Token: 0x06000085 RID: 133 RVA: 0x000067C0 File Offset: 0x000049C0
		public static string FormatCurrecy_zero()
		{
			return "{0:0,0.0}";
		}

		// Token: 0x06000086 RID: 134 RVA: 0x000067D8 File Offset: 0x000049D8
		public static void FormatCurrencyHIS(TextBox txtBox)
		{
			if (txtBox.Text != null && txtBox.Text.Trim() != "")
			{
				if (Utility.DecimaltoDbnull(txtBox.Text, 0) > 0m)
				{
					txtBox.Text = string.Format(Utility.FormatCurrecy(), Convert.ToDouble(txtBox.Text));
				}
				else
				{
					txtBox.Text = string.Format(Utility.FormatCurrecy_zero(), Convert.ToDouble(txtBox.Text));
				}
			}
			if (txtBox.Text != null)
			{
				txtBox.Select(txtBox.Text.Length, 0);
			}
		}

		// Token: 0x06000087 RID: 135 RVA: 0x00006894 File Offset: 0x00004A94
		public static void FormatCurrencyHISofWindow(TextBox txtBox)
		{
			if (txtBox.Text != null && txtBox.Text.Trim() != "")
			{
				txtBox.Text = string.Format(Utility.FormatCurrecy(), Convert.ToDouble(txtBox.Text));
			}
			if (txtBox.Text != null)
			{
				txtBox.Select(txtBox.Text.Length, 0);
			}
		}

		// Token: 0x06000088 RID: 136 RVA: 0x0000690C File Offset: 0x00004B0C
		public static void FormatCurrencyHIS(EditBox txtBox)
		{
			if (Utility.IsNumeric(txtBox.Text))
			{
				if (txtBox.Text != null && txtBox.Text.Trim() != "")
				{
					if (Utility.DecimaltoDbnull(txtBox.Text, 0) > 0m)
					{
						txtBox.Text = string.Format(Utility.FormatCurrecy(), Convert.ToDouble(txtBox.Text));
					}
					else
					{
						txtBox.Text = string.Format(Utility.FormatCurrecy_zero(), Convert.ToDouble(txtBox.Text));
					}
				}
				if (txtBox.Text != null)
				{
					txtBox.Select(txtBox.Text.Length, 0);
				}
			}
		}

		// Token: 0x06000089 RID: 137 RVA: 0x000069DC File Offset: 0x00004BDC
		public static void FormatCurrencyHIS(Label lbl)
		{
			if (lbl.Text != null && lbl.Text.Trim() != "")
			{
				lbl.Text = string.Format(Utility.FormatCurrecy(), Convert.ToDouble(lbl.Text));
			}
		}

		// Token: 0x0600008A RID: 138 RVA: 0x00006A34 File Offset: 0x00004C34
		public static void FormatCurrencyHIS(ToolStripStatusLabel lbl)
		{
			if (lbl.Text != null && lbl.Text.Trim() != "")
			{
				lbl.Text = string.Format(Utility.FormatCurrecy(), Convert.ToDouble(lbl.Text));
			}
		}

		// Token: 0x0600008B RID: 139 RVA: 0x00006A8C File Offset: 0x00004C8C
		public static void FormatCurrencyHIS(ToolStripLabel lbl)
		{
			if (lbl.Text != null && lbl.Text.Trim() != "")
			{
				lbl.Text = string.Format(Utility.FormatCurrecy(), Convert.ToDouble(lbl.Text));
			}
		}

		// Token: 0x0600008C RID: 140 RVA: 0x00006AE4 File Offset: 0x00004CE4
		public static void FormatCurrencyHIS(MaskedEditBox txtBox)
		{
			if (txtBox.Text != null && txtBox.Text.Trim() != "")
			{
				if (Utility.DecimaltoDbnull(txtBox.Text, 0) > 0m)
				{
					txtBox.Text = string.Format(Utility.FormatCurrecy(), Convert.ToDouble(txtBox.Text));
				}
				else
				{
					txtBox.Text = string.Format(Utility.FormatCurrecy_zero(), Convert.ToDouble(txtBox.Text));
				}
			}
			if (txtBox.Text != null)
			{
				txtBox.Select(txtBox.Text.Length, 0);
			}
		}

		// Token: 0x0600008D RID: 141 RVA: 0x00006BA0 File Offset: 0x00004DA0
		public static action Getaction(DataTable DT)
		{
			action result;
			try
			{
				if (DT.Rows.Count > 0)
				{
					if (DT.Rows[0]["action"].ToString() == "-1" || DT.Rows[0]["action"] == null)
					{
						result = action.Error;
					}
					else
					{
						string text = DT.Rows[0]["action"].ToString();
						if (text != null)
						{
							if (text == "0")
							{
								return action.Insert;
							}
							if (text == "1")
							{
								return action.Update;
							}
							if (text == "2")
							{
								return action.Delete;
							}
							if (text == "3")
							{
								return action.Select;
							}
						}
						result = action.Error;
					}
				}
				else
				{
					result = action.Error;
				}
			}
			catch (Exception ex)
			{
				result = action.Error;
			}
			return result;
		}

		// Token: 0x0600008E RID: 142 RVA: 0x00006CA0 File Offset: 0x00004EA0
		public static string CorrectParameterNameOfSQLServer(string ParameterName)
		{
			string result;
			if (ParameterName.Substring(0, 1) != "@")
			{
				ParameterName = (result = "@" + ParameterName);
			}
			else
			{
				result = ParameterName;
			}
			return result;
		}

		// Token: 0x0600008F RID: 143 RVA: 0x00006CE0 File Offset: 0x00004EE0
		public static string CorrectParameterNameOfOracleServer(string ParameterName)
		{
			string result;
			if (ParameterName.Substring(0, 1) == "@")
			{
				result = ParameterName.Substring(1);
			}
			else
			{
				result = ParameterName;
			}
			return result;
		}

		// Token: 0x06000090 RID: 144 RVA: 0x00006D18 File Offset: 0x00004F18
		public static void StartMSDTC()
		{
			ProcessStartInfo processStartInfo = new ProcessStartInfo();
			processStartInfo.FileName = "sc.exe";
			processStartInfo.Arguments = "start msdtc";
			processStartInfo.CreateNoWindow = true;
			processStartInfo.UseShellExecute = false;
			try
			{
				Utility.ExecuteProcess(processStartInfo);
			}
			catch (Exception ex)
			{
				Utility.CatchException("Could not start MSDTC\n", ex);
			}
		}

		// Token: 0x06000091 RID: 145 RVA: 0x00006D84 File Offset: 0x00004F84
		private static void ExecuteProcess(ProcessStartInfo startInfo)
		{
			using (Process process = new Process())
			{
				process.StartInfo = startInfo;
				process.Start();
				if (!process.WaitForExit(60000))
				{
					Utility.ShowMsg("Quá trình khởi tạo MSDTC không thành công. Các giao dịch của bạn không được theo dõi bởi Transaction và không được đảm bảo tính toàn vẹn dữ liệu");
				}
			}
		}

		// Token: 0x06000092 RID: 146 RVA: 0x00006DEC File Offset: 0x00004FEC
		public static void DisabledTextBox(TextBox t, Color BackGroundColor)
		{
			t.Enabled = false;
			t.BackColor = BackGroundColor;
		}

		// Token: 0x06000093 RID: 147 RVA: 0x00006DFF File Offset: 0x00004FFF
		public static void EnabledTextBox(TextBox t, Color BackGroundColor)
		{
			t.Enabled = true;
			t.BackColor = BackGroundColor;
		}

		// Token: 0x06000094 RID: 148 RVA: 0x00006E12 File Offset: 0x00005012
		public static void DisabledTextBox(TextBox t)
		{
			t.Enabled = false;
			t.BackColor = Color.WhiteSmoke;
		}

		// Token: 0x06000095 RID: 149 RVA: 0x00006E29 File Offset: 0x00005029
		public static void DisabledTextBox(MaskedEditBox t)
		{
			t.Enabled = false;
			t.BackColor = Color.WhiteSmoke;
		}

		// Token: 0x06000096 RID: 150 RVA: 0x00006E40 File Offset: 0x00005040
		public static void DisabledTextBox(EditBox t)
		{
			t.Enabled = false;
			t.BackColor = Color.WhiteSmoke;
		}

		// Token: 0x06000097 RID: 151 RVA: 0x00006E57 File Offset: 0x00005057
		public static void EnabledTextBox(TextBox t)
		{
			t.Enabled = true;
			t.BackColor = Color.White;
		}

		// Token: 0x06000098 RID: 152 RVA: 0x00006E6E File Offset: 0x0000506E
		public static void EnabledTextBox(MaskedEditBox t)
		{
			t.Enabled = true;
			t.BackColor = Color.White;
		}

		// Token: 0x06000099 RID: 153 RVA: 0x00006E85 File Offset: 0x00005085
		public static void EnabledTextBox(EditBox t)
		{
			t.Enabled = true;
			t.BackColor = Color.White;
		}

		// Token: 0x0600009A RID: 154 RVA: 0x00006E9C File Offset: 0x0000509C
		public static void DisabledComboBox(ComboBox t)
		{
			t.Enabled = false;
			t.BackColor = Color.WhiteSmoke;
		}

		// Token: 0x0600009B RID: 155 RVA: 0x00006EB3 File Offset: 0x000050B3
		public static void EnabledComboBox(ComboBox t)
		{
			t.Enabled = true;
			t.BackColor = Color.White;
		}

		// Token: 0x0600009C RID: 156 RVA: 0x00006ECA File Offset: 0x000050CA
		public static void EnabledComboBox(UIComboBox t)
		{
			t.Enabled = true;
			t.BackColor = Color.White;
		}

		// Token: 0x0600009D RID: 157 RVA: 0x00006EE4 File Offset: 0x000050E4
		public static string GetDiscountType(int discountType_ID)
		{
			string result = "Khấu trừ %";
			if (discountType_ID == 1)
			{
				result = "Khấu trừ số lượng";
			}
			if (discountType_ID == 2)
			{
				result = "Khấu trừ tiền";
			}
			return result;
		}

		// Token: 0x0600009E RID: 158 RVA: 0x00006F20 File Offset: 0x00005120
		public static short Int16Dbnull(object obj)
		{
			short result;
			if (obj == null || obj == DBNull.Value || !Utility.IsNumeric(obj))
			{
				result = 0;
			}
			else
			{
				result = Convert.ToInt16(obj);
			}
			return result;
		}

		// Token: 0x0600009F RID: 159 RVA: 0x00006F58 File Offset: 0x00005158
		public static long Int64Dbnull(object obj)
		{
			long result;
			if (obj == null || obj == DBNull.Value || !Utility.IsNumeric(obj))
			{
				result = 0L;
			}
			else
			{
				result = Convert.ToInt64(obj);
			}
			return result;
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x00006F90 File Offset: 0x00005190
		public static long Int64Dbnull(object obj, object DefaultVal)
		{
			long result;
			if (obj == null || obj == DBNull.Value || !Utility.IsNumeric(obj))
			{
				result = Convert.ToInt64(DefaultVal);
			}
			else
			{
				result = Convert.ToInt64(obj);
			}
			return result;
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x00006FCC File Offset: 0x000051CC
		public static short Int16Dbnull(object obj, object DefaultVal)
		{
			short result;
			if (obj == null || obj == DBNull.Value || !Utility.IsNumeric(obj))
			{
				result = Convert.ToInt16(DefaultVal);
			}
			else
			{
				result = Convert.ToInt16(obj);
			}
			return result;
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x00007008 File Offset: 0x00005208
		public static int Int32Dbnull(object obj, object DefaultVal)
		{
			int result;
			if (obj == null || obj == DBNull.Value || !Utility.IsNumeric(obj))
			{
				result = Convert.ToInt32(DefaultVal);
			}
			else
			{
				result = Convert.ToInt32(obj);
			}
			return result;
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x00007044 File Offset: 0x00005244
		public static object null2DBNull(object obj, object reval)
		{
			object result;
			if (obj == null)
			{
				result = reval;
			}
			else
			{
				result = obj;
			}
			return result;
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x00007068 File Offset: 0x00005268
		public static string GetDefaultPrinter()
		{
			string empty;
			try
			{
				PrinterSettings printerSettings = new PrinterSettings();
				foreach (object obj in PrinterSettings.InstalledPrinters)
				{
					string text = (string)obj;
					printerSettings.PrinterName = text;
					if (printerSettings.IsDefaultPrinter)
					{
						return text;
					}
				}
				empty = string.Empty;
			}
			catch (Exception ex)
			{
				Utility.CatchException("Bạn cần kiểm tra services PrintSpooler.ex và đặt service ở chế độ tự động(Automatic)\nNội dung lỗi:\n", ex);
				empty = string.Empty;
			}
			return empty;
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x00007120 File Offset: 0x00005320
		public static void autoStartWServices(List<string> lstWServiceNames)
		{
			try
			{
				ServiceController[] services = ServiceController.GetServices();
				foreach (ServiceController serviceController in services)
				{
					if (lstWServiceNames.Contains(serviceController.ServiceName) && (serviceController.Status == ServiceControllerStatus.Stopped || serviceController.Status == ServiceControllerStatus.Paused))
					{
						try
						{
							serviceController.Start();
							break;
						}
						catch
						{
							break;
						}
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x000071B8 File Offset: 0x000053B8
		public static int Int32Dbnull(object obj)
		{
			int result;
			if (obj == null || obj == DBNull.Value || !Utility.IsNumeric(obj))
			{
				result = Convert.ToInt32("0");
			}
			else
			{
				result = Convert.ToInt32(obj);
			}
			return result;
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x000071F8 File Offset: 0x000053F8
		public static decimal DecimaltoDbnull(object obj)
		{
			decimal result;
			if (obj == null || obj == DBNull.Value || !Utility.IsNumeric(obj))
			{
				result = Convert.ToDecimal("0");
			}
			else
			{
				result = Convert.ToDecimal(obj);
			}
			return result;
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x00007238 File Offset: 0x00005438
		public static void LoadProperties()
		{
			PropertyLib._FTPProperties = PropertyLib.GetFTPProperties();
			PropertyLib._HisDuocCapphatnoitruProperties = PropertyLib.GetHisDuocCapphatnoitruProperties();
			PropertyLib._HisDuocProperties = PropertyLib.GetHisDuocProperties();
			PropertyLib._HISQMSProperties = PropertyLib.GetHISQMSProperties();
			PropertyLib._NoitruProperties = PropertyLib.GetNoitruProperties();
			PropertyLib._QMSPrintProperties = PropertyLib.GetQMSPrintProperties();
			PropertyLib._KCBProperties = PropertyLib.GetKCBProperties();
			PropertyLib._ThamKhamProperties = PropertyLib.GetThamKhamProperties();
			PropertyLib._ThanhtoanProperties = PropertyLib.GetThanhtoanProperties();
			PropertyLib._MayInProperties = PropertyLib.GetMayInProperties();
			PropertyLib._HISCLSProperties = PropertyLib.GetHISCLSProperties();
			PropertyLib._QheGiaCLSProperties = PropertyLib.GetQheGiaCLSProperties();
			PropertyLib._ThuocProperties = PropertyLib.GetThuocProperties();
			PropertyLib._QheGiaThuocProperties = PropertyLib.GetQheGiaThuocProperties();
			PropertyLib._NhapkhoProperties = PropertyLib.GetNhapkhoProperties();
			PropertyLib._ChuyenkhoProperties = PropertyLib.GetChuyenkhoProperties();
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x000072E8 File Offset: 0x000054E8
		public static double DoubletoDbnull(object obj)
		{
			double result;
			if (obj == null || obj == DBNull.Value || !Utility.IsNumeric(obj))
			{
				result = Convert.ToDouble("0");
			}
			else
			{
				result = Convert.ToDouble(obj);
			}
			return result;
		}

		// Token: 0x060000AA RID: 170 RVA: 0x00007328 File Offset: 0x00005528
		public static double DoubletoDbnull(object obj, object DefaultVal)
		{
			double result;
			if (obj == null || obj == DBNull.Value || !Utility.IsNumeric(obj))
			{
				result = Convert.ToDouble(DefaultVal);
			}
			else
			{
				result = Convert.ToDouble(obj);
			}
			return result;
		}

		// Token: 0x060000AB RID: 171 RVA: 0x00007364 File Offset: 0x00005564
		public static decimal DecimaltoDbnull(object obj, object DefaultVal)
		{
			decimal result;
			if (obj == null || obj == DBNull.Value || !Utility.IsNumeric(obj))
			{
				result = Convert.ToDecimal(DefaultVal);
			}
			else
			{
				result = Convert.ToDecimal(obj);
			}
			return result;
		}

		// Token: 0x060000AC RID: 172 RVA: 0x000073A0 File Offset: 0x000055A0
		public static int GetMinute(DateTime _time)
		{
			return _time.Hour * 60 + _time.Minute;
		}

		// Token: 0x060000AD RID: 173 RVA: 0x000073C4 File Offset: 0x000055C4
		public static string sGetCurrentDay()
		{
			return string.Concat(new object[]
			{
				"Ngày ",
				Strings.Right("0" + DateTime.Now.Day, 2),
				" tháng ",
				Strings.Right("0" + DateTime.Now.Month, 2),
				" năm ",
				DateTime.Now.Year
			});
		}

		// Token: 0x060000AE RID: 174 RVA: 0x0000745A File Offset: 0x0000565A
		public static void SetValueForGridColumn(DataGridView grdList, string ColumnName, int RowIndex, object objValue)
		{
			grdList[ColumnName, RowIndex].Value = objValue;
		}

		// Token: 0x060000AF RID: 175 RVA: 0x0000746C File Offset: 0x0000566C
		public static string GetValueFromGridColumn(DataGridView grdList, string ColumnName, int RowIndex)
		{
			return Utility.sDbnull(grdList[ColumnName, RowIndex].Value);
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x00007490 File Offset: 0x00005690
		public static string GetValueFromGridColumn(GridEX grdList, string ColumnName)
		{
			string result;
			try
			{
				result = Utility.sDbnull(grdList.CurrentRow.Cells[ColumnName].Value);
			}
			catch (Exception)
			{
				result = "null";
			}
			return result;
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x000074DC File Offset: 0x000056DC
		public static object GetObjectValueFromGridColumn(DataGridView grdList, string ColumnName, int RowIndex)
		{
			return grdList[ColumnName, RowIndex].Value;
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x000074FC File Offset: 0x000056FC
		public static int GetSelectedIndex(ComboBox cbo, string Value)
		{
			int result;
			if (cbo.Items.Count <= 0)
			{
				result = -1;
			}
			else
			{
				for (int i = 0; i <= cbo.Items.Count - 1; i++)
				{
					cbo.SelectedIndex = i;
					if (cbo.SelectedValue != null && cbo.SelectedValue.ToString() == Value)
					{
						return i;
					}
				}
				result = -1;
			}
			return result;
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x00007578 File Offset: 0x00005778
		public static int GetSelectedIndex(ComboBox cbo, string Value, int defaultval)
		{
			int result;
			if (cbo.Items.Count <= 0)
			{
				result = -1;
			}
			else
			{
				for (int i = 0; i <= cbo.Items.Count - 1; i++)
				{
					cbo.SelectedIndex = i;
					if (cbo.SelectedValue != null && cbo.SelectedValue.ToString() == Value)
					{
						return i;
					}
				}
				result = defaultval;
			}
			return result;
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x000075F4 File Offset: 0x000057F4
		public static int GetSelectedIndex(UIComboBox cbo, string Value)
		{
			int result;
			if (cbo.Items.Count <= 0)
			{
				result = -1;
			}
			else
			{
				for (int i = 0; i <= cbo.Items.Count - 1; i++)
				{
					cbo.SelectedIndex = i;
					if (cbo.SelectedValue.ToString() == Value)
					{
						return i;
					}
				}
				result = -1;
			}
			return result;
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x00007664 File Offset: 0x00005864
		public static int GetSelectedIndex(ComboBox cbo, string Value, bool SourceAsDataView)
		{
			int result;
			if (!SourceAsDataView)
			{
				result = Utility.GetSelectedIndex(cbo, Value);
			}
			else if (cbo.Items.Count <= 0)
			{
				result = -1;
			}
			else
			{
				for (int i = 0; i <= cbo.Items.Count - 1; i++)
				{
					cbo.SelectedIndex = i;
					if (cbo.SelectedValue.ToString() == Value)
					{
						return i;
					}
				}
				result = -1;
			}
			return result;
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x000076E4 File Offset: 0x000058E4
		public static int GetSelectedIndex(ComboBox cbo, string Value, char Seperator, int idx)
		{
			int result;
			if (Value == "-1")
			{
				result = -1;
			}
			else if (cbo.Items.Count <= 0)
			{
				result = -1;
			}
			else
			{
				for (int i = 0; i <= cbo.Items.Count - 1; i++)
				{
					if (cbo.Items[i].ToString().Split(new char[]
					{
						Seperator
					})[idx].ToUpper() == Value.ToUpper())
					{
						return i;
					}
				}
				result = -1;
			}
			return result;
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x00007783 File Offset: 0x00005983
		public static void CreateMessage(Label obj, string Text, bool Visible)
		{
			obj.Text = Text;
			obj.Visible = Visible;
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x00007798 File Offset: 0x00005998
		public static void GotoNewRow(DataGridView grdList, string ColumnName, string Value)
		{
			for (int i = 0; i <= grdList.RowCount - 1; i++)
			{
				if (Utility.sDbnull(grdList[ColumnName, i].Value).Trim() == Value.Trim())
				{
					foreach (object obj in grdList.Columns)
					{
						DataGridViewColumn dataGridViewColumn = (DataGridViewColumn)obj;
						if (dataGridViewColumn.Visible)
						{
							grdList.CurrentCell = grdList[dataGridViewColumn.Name, i];
							break;
						}
					}
					break;
				}
			}
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x000078F0 File Offset: 0x00005AF0
		public static void GotoNewRowJanus(GridEX grdList, string ColumnName, string value)
		{
			try
			{
				GridEXRow gridEXRow = (from row in grdList.GetDataRows()
				let loz2 = row.Cells[ColumnName].Value
				where loz2 != null && loz2.ToString().Equals(value)
				select row).FirstOrDefault<GridEXRow>();
				if (gridEXRow != null)
				{
					grdList.MoveTo(gridEXRow);
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060000BA RID: 186 RVA: 0x000079A8 File Offset: 0x00005BA8
		public static bool CompareDate(string pv_sDate1, string pv_sDate2)
		{
			return DateTime.Parse(pv_sDate2, new CultureInfo("vi-VN")) >= DateTime.Parse(pv_sDate1, new CultureInfo("vi-VN"));
		}

		// Token: 0x060000BB RID: 187 RVA: 0x000079F0 File Offset: 0x00005BF0
		public static bool CompareToDate(string pv_sDate1, string pv_sDate2)
		{
			return DateTime.Compare(Convert.ToDateTime(pv_sDate1), Convert.ToDateTime(pv_sDate2)) > 0;
		}

		// Token: 0x060000BC RID: 188 RVA: 0x00007A1C File Offset: 0x00005C1C
		public static bool isValidNumber(int fromNum, int toNum)
		{
			return toNum >= fromNum;
		}

		// Token: 0x060000BD RID: 189 RVA: 0x00007A38 File Offset: 0x00005C38
		public static bool isValidDate(DateTime fromDate, DateTime toDate)
		{
			return Utility.Int32Dbnull(Utility.GetYYMMDD(toDate)) >= Utility.Int32Dbnull(Utility.GetYYMMDD(fromDate));
		}

		// Token: 0x060000BE RID: 190 RVA: 0x00007A68 File Offset: 0x00005C68
		public static bool CompareEqualToDate(string pv_sDate1, string pv_sDate2)
		{
			return DateTime.Compare(Convert.ToDateTime(pv_sDate1), Convert.ToDateTime(pv_sDate2)) >= 0;
		}

		// Token: 0x060000BF RID: 191 RVA: 0x00007A94 File Offset: 0x00005C94
		public static bool CompareDateUsingDateTimePicker(string pv_sDate1, string pv_sDate2)
		{
			DateTimePicker dateTimePicker = new DateTimePicker();
			DateTimePicker dateTimePicker2 = new DateTimePicker();
			bool result;
			try
			{
				dateTimePicker.Text = pv_sDate1;
				dateTimePicker2.Text = pv_sDate2;
				if (dateTimePicker.Value > dateTimePicker2.Value)
				{
					result = true;
				}
				else
				{
					result = false;
				}
			}
			catch (Exception ex)
			{
				result = false;
			}
			return result;
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x00007AFC File Offset: 0x00005CFC
		public static string ToShortDateString(DateTime _Date)
		{
			if (_Date.ToString().Contains("AM"))
			{
			}
			return string.Concat(new string[]
			{
				Strings.Right("0" + _Date.Day.ToString(), 2),
				"/",
				Strings.Right("0" + _Date.Month.ToString(), 2),
				"/",
				_Date.Year.ToString(),
				" ",
				_Date.ToLongTimeString()
			});
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x00007BCC File Offset: 0x00005DCC
		public static DateTime ConvertDate(string pv_sDate)
		{
			return DateTime.ParseExact(pv_sDate, "dd/MM/yyyy", new CultureInfo("vi-VN", false));
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x00007BF4 File Offset: 0x00005DF4
		public static void WaitNow(Form _me)
		{
			_me.Cursor = Cursors.WaitCursor;
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x00007C03 File Offset: 0x00005E03
		public static void DefaultNow(Form _me)
		{
			_me.Cursor = Cursors.Default;
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x00007C14 File Offset: 0x00005E14
		public static string GetYYYYMMDD(DateTime tDate)
		{
			return tDate.Year.ToString() + Strings.Right("0" + tDate.Month.ToString(), 2) + Strings.Right("0" + tDate.Day.ToString(), 2);
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x00007C78 File Offset: 0x00005E78
		public static bool isNullValue(object obj)
		{
			return obj.Equals(DBNull.Value);
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x00007C98 File Offset: 0x00005E98
		public static string FormatNumberToString(int iNumber, string Format)
		{
			return Strings.Right(Format + iNumber.ToString(), Format.Length);
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x00007CC4 File Offset: 0x00005EC4
		public static void focusCell(GridEX grdList, string ColName)
		{
			try
			{
				GridEXColumn gridEXColumn = grdList.RootTable.Columns[ColName];
				grdList.Col = gridEXColumn.Position;
			}
			catch
			{
			}
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x00007D0C File Offset: 0x00005F0C
		public static string AutoFullPatientCode(string _value)
		{
			string result;
			if (Utility.DoTrim(_value).Length == 0)
			{
				result = _value;
			}
			else if (!Utility.IsNumeric(_value))
			{
				Utility.ShowMsg("Mã lượt khám phải là chữ số");
				result = _value;
			}
			else if (Utility.DoTrim(_value).Length <= 6)
			{
				result = Utility.GetYY(globalVariables.SysDate) + Utility.FormatNumberToString(Utility.Int32Dbnull(_value, 0), "000000");
			}
			else
			{
				result = _value;
			}
			return result;
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x00007D8C File Offset: 0x00005F8C
		public static string GetYYMMDD(DateTime tDate)
		{
			return Strings.Right(tDate.Year.ToString(), 2) + Strings.Right("0" + tDate.Month.ToString(), 2) + Strings.Right("0" + tDate.Day.ToString(), 2);
		}

		// Token: 0x060000CA RID: 202 RVA: 0x00007DF8 File Offset: 0x00005FF8
		public static string GetYY(DateTime tDate)
		{
			return Strings.Right(tDate.Year.ToString(), 2);
		}

		// Token: 0x060000CB RID: 203 RVA: 0x00007E20 File Offset: 0x00006020
		public static string GetHHMM(DateTime tDate)
		{
			return Strings.Right("0" + tDate.Hour.ToString(), 2) + ":" + Strings.Right("0" + tDate.Minute.ToString(), 2);
		}

		// Token: 0x060000CC RID: 204 RVA: 0x00007E7C File Offset: 0x0000607C
		public static byte[] bytGetImage(string pv_sImgPath)
		{
			byte[] result;
			try
			{
				if (File.Exists(pv_sImgPath))
				{
					FileStream fileStream = new FileStream(pv_sImgPath, FileMode.Open);
					BinaryReader binaryReader = new BinaryReader(fileStream);
					byte[] array = binaryReader.ReadBytes((int)fileStream.Length);
					fileStream.Flush();
					fileStream.Close();
					result = array;
				}
				else
				{
					result = null;
				}
			}
			catch (Exception ex)
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060000CD RID: 205 RVA: 0x00007EF0 File Offset: 0x000060F0
		private static void objGetCurrentDataGridView(Control objMain, string pv_sName)
		{
			foreach (object obj in objMain.Controls)
			{
				Control control = (Control)obj;
				if (control.Name == pv_sName)
				{
					globalVariables.CurrDtGridView = (DataGridView)control;
				}
				else
				{
					Utility.objGetCurrentDataGridView(control, pv_sName);
				}
			}
		}

		// Token: 0x060000CE RID: 206 RVA: 0x00007F7C File Offset: 0x0000617C
		public static void ResetProgressBar(ProgressBar prgb, int Max, bool visi)
		{
			prgb.Step = 1;
			prgb.Visible = visi;
			prgb.Maximum = Max;
			prgb.Minimum = 0;
			prgb.Value = 0;
		}

		// Token: 0x060000CF RID: 207 RVA: 0x00007FA7 File Offset: 0x000061A7
		public static void ResetProgressBarJanus(UIProgressBar prgb, int Max, bool visi)
		{
			prgb.Visible = visi;
			prgb.Maximum = Max;
			prgb.Minimum = 0;
			prgb.Value = 0;
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x00007FCC File Offset: 0x000061CC
		public static void UpdateOrderInDataTable(ref DataTable dataTable, string ColumnName)
		{
			int num = 1;
			if (!dataTable.Columns.Contains(ColumnName))
			{
				dataTable.Columns.Add(ColumnName, typeof(int));
			}
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				dataRow[ColumnName] = num;
				num++;
			}
			dataTable.AcceptChanges();
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x00008074 File Offset: 0x00006274
		public static void UpdateOrderInDataTable(ref DataTable dataTable)
		{
			int num = 1;
			if (!dataTable.Columns.Contains("STT"))
			{
				dataTable.Columns.Add("STT", typeof(int));
			}
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				dataRow["STT"] = num;
				num++;
			}
			dataTable.AcceptChanges();
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x00008128 File Offset: 0x00006328
		public static void ResetProgressBarHavePercent(ProgressBar prgb, int Max, bool visi)
		{
			prgb.Step = 1;
			prgb.Visible = visi;
			prgb.Maximum = Max;
			prgb.Minimum = 0;
			int num = (int)((double)prgb.Value / (double)prgb.Maximum * 100.0);
			prgb.CreateGraphics().DrawString("Đang cập nhập :" + num.ToString() + "%", new Font("Arial", 8.25f, FontStyle.Regular), Brushes.Black, new PointF((float)(prgb.Width / 2 - 10), (float)(prgb.Height / 2 - 7)));
			prgb.Value = 0;
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x000081CC File Offset: 0x000063CC
		public static void ResetToolTipProgressBar(ToolStripProgressBar prgb, int Max, bool visi)
		{
			prgb.Step = 1;
			prgb.Visible = visi;
			prgb.Maximum = Max;
			prgb.Minimum = 0;
			prgb.Value = 0;
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x000081F8 File Offset: 0x000063F8
		public static string TranslateSex(string Sex)
		{
			string result;
			if (Sex.ToUpper() == "M")
			{
				result = "Nam";
			}
			else
			{
				result = "Nữ";
			}
			return result;
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x00008230 File Offset: 0x00006430
		public static string TranslateSex(int PatientSex)
		{
			string result;
			if (PatientSex.ToString().ToUpper() == "0")
			{
				result = "Nam";
			}
			else
			{
				result = "Nữ";
			}
			return result;
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x00008270 File Offset: 0x00006470
		public static int intGetCoboVal(ComboBox cbo)
		{
			int result;
			if (cbo.Items.Count <= 0)
			{
				result = -1;
			}
			else if (cbo.Text.Trim().ToUpper() == "Tất cả".ToUpper())
			{
				result = -1;
			}
			else
			{
				result = Utility.Int32Dbnull(cbo.Text.Split(new char[]
				{
					'-'
				})[0]);
			}
			return result;
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x000082E4 File Offset: 0x000064E4
		public static void SetField(Type t, string FieldName, object FieldValue)
		{
			try
			{
				t.InvokeMember(FieldName.Trim(), BindingFlags.SetField, null, t, new object[]
				{
					FieldValue
				});
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x0000832C File Offset: 0x0000652C
		public static string FromArrayListToString(ArrayList ArrDelegateUser)
		{
			string text = "";
			for (int i = 0; i <= ArrDelegateUser.Count - 1; i++)
			{
				text = text + ArrDelegateUser[i].ToString() + ",";
			}
			if (text != "")
			{
				text = text.Substring(0, text.Length - 1);
			}
			return text;
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x0000839C File Offset: 0x0000659C
		public static void ShowMsgBox(string MsgCode)
		{
			if (!File.Exists(Application.StartupPath + "\\HISLinkMessage.XML"))
			{
				Utility.ShowMsg("Chưa tồn tại file HISLinkMessage.XML để hiển thị các thông báo trong hệ thống. Đề nghị liên hệ với Admin để có file này!");
			}
			else
			{
				DataSet dataSet = new DataSet();
				dataSet.ReadXml(Application.StartupPath + "\\HISLinkMessage.XML");
				if (dataSet == null || dataSet.Tables.Count <= 0 || dataSet.Tables[0].Rows.Count <= 0)
				{
					Utility.ShowMsg("Nội dung Message chưa có gì. Đề nghị liên hệ với Admin để có file HISLinkMessage.XML");
				}
				else
				{
					DataRow[] array = dataSet.Tables[0].Select("Msg_Code='" + MsgCode + "'");
					if (array.GetLength(0) <= 0)
					{
						Utility.ShowMsg("Không tồn tại Message có mã: " + MsgCode.ToString() + "\n.Đề nghị bạn xem lại");
					}
					else
					{
						string text = Utility.sDbnull(array[0]["VnMsg_Content"], "Không có nội dung Message. Liên hệ với Admin");
						string text2 = Utility.sDbnull(array[0]["EnMsg_Content"], "There is no Message contents. Plz contact with your Admin");
						string msgType = Utility.sDbnull(array[0]["Msg_Type"], "Infor");
						string title = Utility.sDbnull(array[0]["VnMsg_Title"], "");
						string title2 = Utility.sDbnull(array[0]["EnMsg_Title"], "");
						string displayLanguage = globalVariables.DisplayLanguage;
						if (displayLanguage != null)
						{
							if (displayLanguage == "VN")
							{
								MessageBox.Show(text, Utility.GetTitle(msgType, title), Utility.GetMsgButton(msgType), Utility.GetMsgIcon(msgType));
								return;
							}
							if (displayLanguage == "EN")
							{
								MessageBox.Show(text2, Utility.GetTitle(msgType, title2), Utility.GetMsgButton(msgType), Utility.GetMsgIcon(msgType));
								return;
							}
						}
						Utility.ShowMsg("Không xác định được loại ngôn ngữ hiển thị trên giao diện của bạn. Đề nghị liên hệ với đơn vị cung cấp phần mềm để được giải đáp");
					}
				}
			}
		}

		// Token: 0x060000DA RID: 218 RVA: 0x0000857C File Offset: 0x0000677C
		public static bool AcceptQuestion(string MsgCode)
		{
			bool result;
			if (!File.Exists(Application.StartupPath + "\\HISLinkMessage.XML"))
			{
				Utility.ShowMsg("Chưa tồn tại file HISLinkMessage.XML để hiển thị các thông báo trong hệ thống. Đề nghị liên hệ với Admin để có file này!");
				result = false;
			}
			else
			{
				DataSet dataSet = new DataSet();
				dataSet.ReadXml(Application.StartupPath + "\\HISLinkMessage.XML");
				if (dataSet == null || dataSet.Tables.Count <= 0 || dataSet.Tables[0].Rows.Count <= 0)
				{
					Utility.ShowMsg("Nội dung Message chưa có gì. Đề nghị liên hệ với Admin để có file Message.XML");
					result = false;
				}
				else
				{
					DataRow[] array = dataSet.Tables[0].Select("Msg_Code='" + MsgCode + "'");
					if (array.GetLength(0) <= 0)
					{
						Utility.ShowMsg("Không tồn tại Message có mã: " + MsgCode.ToString() + "\n.Đề nghị bạn xem lại");
						result = false;
					}
					else
					{
						string text = Utility.sDbnull(array[0]["VnMsg_Content"], "Không có nội dung Message. Liên hệ với Admin");
						string text2 = Utility.sDbnull(array[0]["EnMsg_Content"], "There is no Message contents. Plz contact with Admin");
						string msgType = Utility.sDbnull(array[0]["Msg_Type"], "Infor");
						string title = Utility.sDbnull(array[0]["VnMsg_Title"], "");
						string title2 = Utility.sDbnull(array[0]["EnMsg_Title"], "");
						string displayLanguage = globalVariables.DisplayLanguage;
						if (displayLanguage != null)
						{
							if (displayLanguage == "VN")
							{
								DialogResult dialogResult = MessageBox.Show(text, Utility.GetTitle(msgType, title), Utility.GetMsgButton(msgType), Utility.GetMsgIcon(msgType));
								return dialogResult == DialogResult.OK || dialogResult == DialogResult.Yes;
							}
							if (displayLanguage == "EN")
							{
								DialogResult dialogResult = MessageBox.Show(text2, Utility.GetTitle(msgType, title2), Utility.GetMsgButton(msgType), Utility.GetMsgIcon(msgType));
								return dialogResult == DialogResult.OK || dialogResult == DialogResult.Yes;
							}
						}
						Utility.ShowMsg("Không xác định được loại ngôn ngữ hiển thị trên giao diện của bạn. ");
						result = false;
					}
				}
			}
			return result;
		}

		// Token: 0x060000DB RID: 219 RVA: 0x0000878C File Offset: 0x0000698C
		private static string GetTitle(string MsgType, string Title)
		{
			string result;
			if (Title.Trim() != "")
			{
				result = Title;
			}
			else
			{
				string text = globalVariables.DisplayLanguage;
				if (text != null)
				{
					if (text == "VN")
					{
						text = MsgType.ToUpper();
						if (text != null)
						{
							if (text == "INFOR")
							{
								return "Thông báo";
							}
							if (text == "WARN")
							{
								return "Cảnh báo";
							}
							if (text == "YESN")
							{
								return "Xác nhận";
							}
							if (text == "OKC")
							{
								return "Xác nhận";
							}
						}
						return "Thông báo";
					}
					if (text == "EN")
					{
						text = MsgType.ToUpper();
						if (text != null)
						{
							if (text == "INFOR")
							{
								return "Information";
							}
							if (text == "WARN")
							{
								return "Warning";
							}
							if (text == "YESN")
							{
								return "Confirm";
							}
							if (text == "OKC")
							{
								return "Confirm";
							}
						}
						return "Information";
					}
				}
				result = "";
			}
			return result;
		}

		// Token: 0x060000DC RID: 220 RVA: 0x000088C8 File Offset: 0x00006AC8
		private static MessageBoxIcon GetMsgIcon(string MsgType)
		{
			string text = MsgType.ToUpper();
			if (text != null)
			{
				if (text == "ERR")
				{
					return MessageBoxIcon.Hand;
				}
				if (text == "INFOR")
				{
					return MessageBoxIcon.Asterisk;
				}
				if (text == "WARN")
				{
					return MessageBoxIcon.Exclamation;
				}
				if (text == "YESN")
				{
					return MessageBoxIcon.Question;
				}
				if (text == "OKC")
				{
					return MessageBoxIcon.Question;
				}
			}
			return MessageBoxIcon.Asterisk;
		}

		// Token: 0x060000DD RID: 221 RVA: 0x00008944 File Offset: 0x00006B44
		private static MessageBoxButtons GetMsgButton(string MsgType)
		{
			string text = MsgType.ToUpper();
			if (text != null)
			{
				if (text == "ERR")
				{
					return MessageBoxButtons.OK;
				}
				if (text == "INFOR")
				{
					return MessageBoxButtons.OK;
				}
				if (text == "WARN")
				{
					return MessageBoxButtons.OK;
				}
				if (text == "YESN")
				{
					return MessageBoxButtons.YesNo;
				}
				if (text == "OKC")
				{
					return MessageBoxButtons.OKCancel;
				}
			}
			return MessageBoxButtons.OK;
		}

		// Token: 0x060000DE RID: 222 RVA: 0x000089B8 File Offset: 0x00006BB8
		private static DialogResult GetMsgDialogResult(string MsgType)
		{
			string text = MsgType.ToUpper();
			if (text != null)
			{
				if (text == "YESN")
				{
					return DialogResult.Yes;
				}
				if (text == "OKC")
				{
					return DialogResult.OK;
				}
			}
			return DialogResult.OK;
		}

		// Token: 0x060000DF RID: 223 RVA: 0x000089FC File Offset: 0x00006BFC
		public static string sGetConditionFromDelegate(string sDelegateUser)
		{
			string text = "";
			string[] array = sDelegateUser.Split(new char[]
			{
				','
			});
			for (int i = 0; i <= array.Length - 1; i++)
			{
				text = text + " upper(CreatedBy)=N'" + array[i].ToString().ToUpper() + "' OR ";
			}
			if (text != "")
			{
				text = text.Substring(0, text.LastIndexOf("OR "));
				text = " AND ( " + text + " ) ";
			}
			return text;
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x00008AA0 File Offset: 0x00006CA0
		public static string sGetConditionFromDelegate(ArrayList ArrDelegateUser)
		{
			string text = "";
			for (int i = 0; i <= ArrDelegateUser.Count - 1; i++)
			{
				text = text + " upper(CreatedBy)=N'" + ArrDelegateUser[i].ToString().ToUpper() + "' OR ";
			}
			if (text != "")
			{
				text = text.Substring(0, text.LastIndexOf("OR "));
				text = " AND ( " + text + " ) ";
			}
			return text;
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x00008B30 File Offset: 0x00006D30
		public static ArrayList FromStringToArrayList(string DelegateUser)
		{
			ArrayList arrayList = new ArrayList();
			string[] array = DelegateUser.Split(new char[]
			{
				','
			});
			for (int i = 0; i <= array.Length - 1; i++)
			{
				arrayList.Add(array[i].ToString());
			}
			return arrayList;
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x00008B8C File Offset: 0x00006D8C
		public static string sGetDelegateUser(DataTable dtDelegate)
		{
			string text = "";
			foreach (object obj in dtDelegate.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				text = text + dataRow["MainUser"].ToString() + ",";
			}
			if (text != "")
			{
				text = text.Substring(0, text.Length - 1);
			}
			return text;
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x00008C40 File Offset: 0x00006E40
		public static string sGetName(string pv_sTableName, string FieldToTake, string pv_sFieldName, int pv_ID)
		{
			string result;
			try
			{
				SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(string.Concat(new object[]
				{
					"SELECT ",
					FieldToTake,
					" FROM ",
					pv_sTableName,
					" WHERE ",
					pv_sFieldName,
					"=",
					pv_ID
				}), globalVariables.SqlConn);
				DataTable dataTable = new DataTable();
				sqlDataAdapter.Fill(dataTable);
				if (dataTable.Rows.Count > 0)
				{
					result = Utility.sDbnull(dataTable.Rows[0][FieldToTake]);
				}
				else
				{
					result = "";
				}
			}
			catch (Exception ex)
			{
				result = "";
			}
			return result;
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x00008D0C File Offset: 0x00006F0C
		public static string GetHosStatus(byte HosStatus)
		{
			string result = "Ngoại trú";
			if (Convert.ToInt32(HosStatus) == 2)
			{
				result = "Chờ ra viện";
			}
			if (Convert.ToInt32(HosStatus) == 3)
			{
				result = "Đã xuất viện";
			}
			if (Convert.ToInt32(HosStatus) == 0)
			{
				result = "Ngoại trú";
			}
			if (Convert.ToInt32(HosStatus) == 1)
			{
				result = "Nội trú";
			}
			return result;
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x00008D80 File Offset: 0x00006F80
		public static DateTime getSysDate()
		{
			DateTime result;
			try
			{
				SqlDataAdapter sqlDataAdapter = new SqlDataAdapter("SELECT GETDATE()", globalVariables.SqlConn);
				DataTable dataTable = new DataTable();
				sqlDataAdapter.Fill(dataTable);
				result = Convert.ToDateTime(dataTable.Rows[0][0]);
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi lấy thời gian của hệ thống");
				result = DateTime.Now;
			}
			return result;
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x00008DF0 File Offset: 0x00006FF0
		public static void CreateMessage(ToolStripStatusLabel obj, string Text, bool Visible)
		{
			obj.Text = Text;
			obj.Visible = Visible;
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x00008E04 File Offset: 0x00007004
		public static string sGetFieldValue(string pv_sTableName, string pv_sFieldName, string pv_sCondition)
		{
			string result;
			try
			{
				SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(string.Concat(new string[]
				{
					"SELECT ",
					pv_sFieldName,
					" FROM ",
					pv_sTableName,
					" WHERE ",
					pv_sCondition
				}), globalVariables.SqlConn);
				DataTable dataTable = new DataTable();
				sqlDataAdapter.Fill(dataTable);
				if (dataTable.Rows.Count > 0)
				{
					result = Utility.sDbnull(dataTable.Rows[0][0]);
				}
				else
				{
					result = "";
				}
			}
			catch (Exception ex)
			{
				result = "";
			}
			return result;
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x00008EBC File Offset: 0x000070BC
		public static DataRow drGetDatarow(string pv_sTableName, string pv_sFieldName, string pv_sCondition)
		{
			DataRow result;
			try
			{
				SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(string.Concat(new string[]
				{
					"SELECT ",
					pv_sFieldName,
					" FROM ",
					pv_sTableName,
					" WHERE ",
					pv_sCondition
				}), globalVariables.SqlConn);
				DataTable dataTable = new DataTable();
				sqlDataAdapter.Fill(dataTable);
				if (dataTable.Rows.Count > 0)
				{
					result = dataTable.Rows[0];
				}
				else
				{
					result = null;
				}
			}
			catch (Exception ex)
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x00008F64 File Offset: 0x00007164
		public static void FillComboBox(DataSet pv_ds, string sDisplaymember, string sValueMember, ComboBox pv_oCboBox)
		{
			try
			{
				pv_oCboBox.DataSource = null;
				pv_oCboBox.DataSource = pv_ds.Tables[0].DefaultView;
				pv_oCboBox.DisplayMember = sDisplaymember;
				pv_oCboBox.ValueMember = sValueMember;
				if (pv_oCboBox.Items.Count > 0)
				{
					pv_oCboBox.SelectedIndex = 0;
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060000EA RID: 234 RVA: 0x00008FE0 File Offset: 0x000071E0
		public static void FillComboBox(DataSet pv_ds, ComboBox pv_oCboBox)
		{
			try
			{
				pv_oCboBox.DataSource = null;
				pv_oCboBox.DataSource = pv_ds.Tables[0].DefaultView;
				pv_oCboBox.DisplayMember = "SNAME";
				pv_oCboBox.ValueMember = "ID";
				if (pv_oCboBox.Items.Count > 0)
				{
					pv_oCboBox.SelectedIndex = 0;
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060000EB RID: 235 RVA: 0x00009064 File Offset: 0x00007264
		public static void FillComboBoxNoUsingValueMember(DataSet pv_ds, ComboBox pv_oCboBox)
		{
			try
			{
				pv_oCboBox.Items.Clear();
				foreach (object obj in pv_ds.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					pv_oCboBox.Items.Add(dataRow["ID"] + "-" + dataRow["sName"]);
				}
				if (pv_oCboBox.Items.Count > 0)
				{
					pv_oCboBox.SelectedIndex = 0;
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060000EC RID: 236 RVA: 0x00009140 File Offset: 0x00007340
		public static void FillComboBoxNoUsingValueMember(DataSet pv_ds, ComboBox pv_oCboBox, string FirstItem)
		{
			try
			{
				pv_oCboBox.Items.Clear();
				pv_oCboBox.Items.Add(FirstItem);
				foreach (object obj in pv_ds.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					pv_oCboBox.Items.Add(dataRow["ID"] + "-" + dataRow["sName"]);
				}
				if (pv_oCboBox.Items.Count > 0)
				{
					pv_oCboBox.SelectedIndex = 0;
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060000ED RID: 237 RVA: 0x00009228 File Offset: 0x00007428
		public static void FillComboBoxHavingOrderData(DataSet pv_ds, ComboBox pv_oCboBox, string sDisplaymember, string sValueMember, string OrderExpression)
		{
			try
			{
				pv_oCboBox.Items.Clear();
				pv_oCboBox.DataSource = null;
				pv_ds.Tables[0].DefaultView.Sort = OrderExpression;
				pv_oCboBox.DataSource = pv_ds.Tables[0].DefaultView;
				pv_oCboBox.DisplayMember = sDisplaymember;
				pv_oCboBox.ValueMember = sValueMember;
				if (pv_oCboBox.Items.Count > 0)
				{
					pv_oCboBox.SelectedIndex = 0;
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060000EE RID: 238 RVA: 0x000092C8 File Offset: 0x000074C8
		public static void FillComboBox(string pv_sTableName, string sDisplaymember, string sValueMember, ComboBox pv_oCboBox)
		{
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter("SELECT * FROM " + pv_sTableName, globalVariables.SqlConn);
			DataTable dataTable = new DataTable();
			try
			{
				sqlDataAdapter.Fill(dataTable);
				pv_oCboBox.Items.Clear();
				pv_oCboBox.DataSource = null;
				pv_oCboBox.DataSource = dataTable.DefaultView;
				pv_oCboBox.DisplayMember = sDisplaymember;
				pv_oCboBox.ValueMember = sValueMember;
				if (pv_oCboBox.Items.Count > 0)
				{
					pv_oCboBox.SelectedIndex = 0;
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060000EF RID: 239 RVA: 0x00009368 File Offset: 0x00007568
		public static void FillComboBoxNoUsingValueMember(string pv_sTableName, string sDisplaymember, string sValueMember, ComboBox pv_oCboBox, string FirstItem)
		{
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter("SELECT * FROM " + pv_sTableName, globalVariables.SqlConn);
			DataTable dataTable = new DataTable();
			try
			{
				sqlDataAdapter.Fill(dataTable);
				pv_oCboBox.Items.Clear();
				pv_oCboBox.Items.Add(FirstItem);
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					pv_oCboBox.Items.Add(dataRow[sValueMember] + "-" + dataRow[sDisplaymember]);
				}
				if (pv_oCboBox.Items.Count > 0)
				{
					pv_oCboBox.SelectedIndex = 0;
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x0000946C File Offset: 0x0000766C
		public static void FillComboBoxNoUsingValueMember(string pv_sTableName, string sDisplaymember, string sValueMember, ComboBox pv_oCboBox)
		{
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter("SELECT * FROM " + pv_sTableName, globalVariables.SqlConn);
			DataTable dataTable = new DataTable();
			try
			{
				sqlDataAdapter.Fill(dataTable);
				pv_oCboBox.Items.Clear();
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					pv_oCboBox.Items.Add(dataRow[sValueMember] + "-" + dataRow[sDisplaymember]);
				}
				if (pv_oCboBox.Items.Count > 0)
				{
					pv_oCboBox.SelectedIndex = 0;
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x00009564 File Offset: 0x00007764
		public static void FillComboBox(string pv_sTableName, ComboBox pv_oCboBox)
		{
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter("SELECT * FROM " + pv_sTableName + " ORDER BY intSTT ASC", globalVariables.SqlConn);
			DataTable dataTable = new DataTable();
			try
			{
				sqlDataAdapter.Fill(dataTable);
				pv_oCboBox.Items.Clear();
				pv_oCboBox.DataSource = null;
				pv_oCboBox.DataSource = dataTable.DefaultView;
				pv_oCboBox.DisplayMember = "SNAME";
				pv_oCboBox.ValueMember = "ID";
				if (pv_oCboBox.Items.Count > 0)
				{
					pv_oCboBox.SelectedIndex = 0;
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x00009610 File Offset: 0x00007810
		public static int getNextMaxID(string pv_sFieldName, string pv_sTableName)
		{
			DataTable dataTable = new DataTable();
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter("SELECT MAX(" + pv_sFieldName + ") FROM " + pv_sTableName, globalVariables.SqlConn);
			int result;
			try
			{
				sqlDataAdapter.Fill(dataTable);
				if (dataTable.Rows.Count > 0)
				{
					result = (Information.IsDBNull(dataTable.Rows[0][0]) ? 1 : Utility.Int32Dbnull(dataTable.Rows[0][0])) + 1;
				}
				else
				{
					result = 1;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
				result = 1;
			}
			return result;
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x000096C4 File Offset: 0x000078C4
		public static int getNextMaxID(string pv_sFieldName, string pv_sTableName, short Val)
		{
			DataTable dataTable = new DataTable();
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(string.Concat(new object[]
			{
				"SELECT MAX(",
				pv_sFieldName,
				") FROM ",
				pv_sTableName,
				" where Parent_ID=",
				Val
			}), globalVariables.SqlConn);
			int result;
			try
			{
				sqlDataAdapter.Fill(dataTable);
				if (dataTable.Rows.Count > 0)
				{
					result = (Information.IsDBNull(dataTable.Rows[0][0]) ? 1 : Utility.Int32Dbnull(dataTable.Rows[0][0])) + 1;
				}
				else
				{
					result = 1;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
				result = 1;
			}
			return result;
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x000097A4 File Offset: 0x000079A4
		public static int getCurrentMaxID(string pv_sFieldName, string pv_sTableName)
		{
			DataTable dataTable = new DataTable();
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter("SELECT MAX(" + pv_sFieldName + ") FROM " + pv_sTableName, globalVariables.SqlConn);
			int result;
			try
			{
				sqlDataAdapter.Fill(dataTable);
				if (dataTable.Rows.Count > 0)
				{
					result = (Information.IsDBNull(dataTable.Rows[0][0]) ? 1 : Utility.Int32Dbnull(dataTable.Rows[0][0]));
				}
				else
				{
					result = 1;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
				result = 1;
			}
			return result;
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x00009854 File Offset: 0x00007A54
		public static double dblgetExchangeRate(int pv_MoneyID, string pv_sMoneyName)
		{
			SqlDataAdapter sqlDataAdapter;
			if (pv_MoneyID != -1)
			{
				sqlDataAdapter = new SqlDataAdapter("SELECT fRate FROM TBL_MONEYUNIT WHERE ID=" + pv_MoneyID, globalVariables.SqlConn);
			}
			else
			{
				sqlDataAdapter = new SqlDataAdapter("SELECT fRate FROM TBL_MONEYUNIT WHERE sName=N'" + pv_sMoneyName + "'", globalVariables.SqlConn);
			}
			DataSet dataSet = new DataSet();
			double result;
			try
			{
				sqlDataAdapter.Fill(dataSet, "TBL_MONEYUNIT");
				if (dataSet.Tables[0].Rows.Count > 0)
				{
					result = (double)dataSet.Tables[0].Rows[0][0];
				}
				else
				{
					result = 0.0;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
				result = 0.0;
			}
			return result;
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x00009940 File Offset: 0x00007B40
		public static bool bIsExisted(string pv_sTableName, string pv_sFieldName, object pv_objValue, bool pv_bIsDigit)
		{
			bool result;
			try
			{
				SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(string.Concat(new string[]
				{
					"SELECT * FROM ",
					pv_sTableName,
					" WHERE ",
					pv_sFieldName,
					Utility.sGetCondition(pv_objValue, pv_bIsDigit)
				}), globalVariables.SqlConn);
				DataSet dataSet = new DataSet();
				sqlDataAdapter.Fill(dataSet, pv_sTableName);
				if (dataSet.Tables[0].Rows.Count > 0)
				{
					result = true;
				}
				else
				{
					result = false;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
				result = false;
			}
			return result;
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x000099F0 File Offset: 0x00007BF0
		public static bool bIsExisted(string pv_sTableName, string sCondition)
		{
			bool result;
			try
			{
				SqlDataAdapter sqlDataAdapter = new SqlDataAdapter("SELECT 1 FROM " + pv_sTableName + " WHERE " + sCondition, globalVariables.SqlConn);
				DataSet dataSet = new DataSet();
				sqlDataAdapter.Fill(dataSet, pv_sTableName);
				if (dataSet.Tables[0].Rows.Count > 0)
				{
					result = true;
				}
				else
				{
					result = false;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
				result = false;
			}
			return result;
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x00009A7C File Offset: 0x00007C7C
		public static string sGetCondition(object pv_objValue, bool pv_bIsDigit)
		{
			string result;
			if (pv_bIsDigit)
			{
				result = " =" + Utility.Int32Dbnull(pv_objValue);
			}
			else
			{
				result = " =N'" + Utility.sDbnull(pv_objValue) + "'";
			}
			return result;
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x00009AC8 File Offset: 0x00007CC8
		public static DataTable ImportDataRowToDatatable(DataTable dt, DataRow[] arrDr)
		{
			DataTable dataTable = new DataTable();
			dataTable = dt.Clone();
			foreach (DataRow row in arrDr)
			{
				dataTable.ImportRow(row);
			}
			dataTable.AcceptChanges();
			return dataTable;
		}

		// Token: 0x060000FA RID: 250 RVA: 0x00009B1C File Offset: 0x00007D1C
		public static string GetCheckedID(DataTable dt, string colFilter, string colID)
		{
			string text = "-1";
			foreach (DataRow dataRow in dt.Select(colFilter))
			{
				text = text + "," + dataRow[colID].ToString();
			}
			return text;
		}

		// Token: 0x060000FB RID: 251 RVA: 0x00009B78 File Offset: 0x00007D78
		public static void InsertValueToDatatable(ref DataTable dataTable, string FiledName, string FiledValue)
		{
			if (!dataTable.Columns.Contains("CHON"))
			{
				dataTable.Columns.Add("CHON", typeof(int));
			}
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				dataRow[FiledName] = FiledValue;
			}
			dataTable.AcceptChanges();
		}

		// Token: 0x060000FC RID: 252 RVA: 0x00009C1C File Offset: 0x00007E1C
		public static string findFirstCharacter(string yymmdd)
		{
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter("select max(Left(RegNo+'0',1)) from TBL_REGSERVICE where RIGHT('000'+REGNO,3)<='999' AND RIGHT(LEFT(REGNO+'0000000',7),6)='" + yymmdd + "'", globalVariables.SqlConn);
			DataTable dataTable = new DataTable();
			string result;
			try
			{
				sqlDataAdapter.Fill(dataTable);
				if (dataTable.Rows.Count > 0)
				{
					if (Information.IsDBNull(dataTable.Rows[0][0]))
					{
						result = "A";
					}
					else if (Strings.InStr("ABCDEFGHIJKNMLOPQSRTVWZX", Utility.sDbnull(dataTable.Rows[0][0]), CompareMethod.Text) > 0)
					{
						result = Utility.CharacterFound(Utility.sDbnull(dataTable.Rows[0][0]), Utility.sDbnull(dataTable.Rows[0][0]) + yymmdd);
					}
					else
					{
						result = "A";
					}
				}
				else
				{
					result = "A";
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
				result = "A";
			}
			return result;
		}

		// Token: 0x060000FD RID: 253 RVA: 0x00009D40 File Offset: 0x00007F40
		private static string CharacterFound(string C, string CYYMMDD)
		{
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter("select 1 from TBL_REGSERVICE where RIGHT('000'+REGNO,3)='999' AND LEFT(REGNO+'0000000',7)='" + CYYMMDD + "'", globalVariables.SqlConn);
			DataTable dataTable = new DataTable();
			string result;
			try
			{
				sqlDataAdapter.Fill(dataTable);
				if (dataTable.Rows.Count > 0)
				{
					string[] array = "A,B,C,D,E,F,G,H,I,J,K,N,M,L,O,P,Q,S,R,T,V,W,X,Y,Z".Split(new char[]
					{
						','
					});
					int num = 0;
					for (int i = 0; i <= array.GetLength(0) - 1; i++)
					{
						if (array[i] == C)
						{
							num = i;
							break;
						}
					}
					if (num < array.GetLength(0) - 1)
					{
						result = array[num + 1];
					}
					else
					{
						Utility.ShowMsg("Hệ thống sinh mã đã đạt tới giới hạn trong ngày Z_YYMMDD_999\r\nBạn cần phải xem lại hệ thống trước khi tiếp tục sử dụng chương trình.");
						result = "-A";
					}
				}
				else
				{
					result = C;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
				result = C;
			}
			return result;
		}

		// Token: 0x060000FE RID: 254 RVA: 0x00009E50 File Offset: 0x00008050
		public static object GetFieldValue(string pv_sTableName, string pv_sFieldName, string pv_sCondition)
		{
			string selectCommandText = string.Concat(new string[]
			{
				"SELECT ",
				pv_sFieldName,
				" FROM ",
				pv_sTableName,
				" WHERE ",
				pv_sCondition
			});
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, globalVariables.SqlConn);
			DataTable dataTable = new DataTable();
			object result;
			try
			{
				sqlDataAdapter.Fill(dataTable);
				if (dataTable.Rows.Count > 0)
				{
					result = dataTable.Rows[0][0];
				}
				else
				{
					result = null;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
				result = null;
			}
			return result;
		}

		// Token: 0x060000FF RID: 255 RVA: 0x00009F14 File Offset: 0x00008114
		public static AutoCompleteStringCollection GetAutoCompleteStringCollection(DataTable datasource, string FieldName)
		{
			AutoCompleteStringCollection result;
			try
			{
				AutoCompleteStringCollection autoCompleteStringCollection = new AutoCompleteStringCollection();
				foreach (object obj in datasource.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					string text = "";
					text += dataRow[FieldName].ToString();
					autoCompleteStringCollection.Add(text);
				}
				result = autoCompleteStringCollection;
			}
			catch
			{
				result = new AutoCompleteStringCollection();
			}
			return result;
		}

		// Token: 0x06000100 RID: 256 RVA: 0x00009FC4 File Offset: 0x000081C4
		public static AutoCompleteStringCollection GetAutoCompleteStringCollection(DataView datasource, string FieldName)
		{
			AutoCompleteStringCollection result;
			try
			{
				AutoCompleteStringCollection autoCompleteStringCollection = new AutoCompleteStringCollection();
				foreach (object obj in datasource)
				{
					DataRowView dataRowView = (DataRowView)obj;
					string text = "";
					text += dataRowView[FieldName].ToString();
					autoCompleteStringCollection.Add(text);
				}
				result = autoCompleteStringCollection;
			}
			catch
			{
				result = new AutoCompleteStringCollection();
			}
			return result;
		}

		// Token: 0x06000101 RID: 257 RVA: 0x0000A070 File Offset: 0x00008270
		public static AutoCompleteStringCollection GetAutoCompleteStringCollection(DataTable datasource, ArrayList arrField, ArrayList Seperator)
		{
			AutoCompleteStringCollection result;
			try
			{
				AutoCompleteStringCollection autoCompleteStringCollection = new AutoCompleteStringCollection();
				if (arrField.Count != Seperator.Count)
				{
					result = autoCompleteStringCollection;
				}
				else
				{
					foreach (object obj in datasource.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						string text = "";
						for (int i = 0; i <= arrField.Count - 1; i++)
						{
							text = text + dataRow[arrField[i].ToString()].ToString() + Seperator[i].ToString();
						}
						text = text.Substring(0, text.LastIndexOf(Seperator[Seperator.Count - 1].ToString()));
						autoCompleteStringCollection.Add(text);
					}
					result = autoCompleteStringCollection;
				}
			}
			catch
			{
				result = new AutoCompleteStringCollection();
			}
			return result;
		}

		// Token: 0x06000102 RID: 258 RVA: 0x0000A19C File Offset: 0x0000839C
		public static AutoCompleteStringCollection GetAutoCompleteStringCollection(DataView datasource, ArrayList arrField, ArrayList Seperator)
		{
			AutoCompleteStringCollection result;
			try
			{
				AutoCompleteStringCollection autoCompleteStringCollection = new AutoCompleteStringCollection();
				if (arrField.Count != Seperator.Count)
				{
					result = autoCompleteStringCollection;
				}
				else
				{
					foreach (object obj in datasource)
					{
						DataRowView dataRowView = (DataRowView)obj;
						string text = "";
						for (int i = 0; i <= arrField.Count - 1; i++)
						{
							text = text + dataRowView[arrField[i].ToString()].ToString() + Seperator[i].ToString();
						}
						text = text.Substring(0, text.LastIndexOf(Seperator[Seperator.Count - 1].ToString()));
						autoCompleteStringCollection.Add(text);
					}
					result = autoCompleteStringCollection;
				}
			}
			catch
			{
				result = new AutoCompleteStringCollection();
			}
			return result;
		}

		// Token: 0x06000103 RID: 259 RVA: 0x0000A2C0 File Offset: 0x000084C0
		public static DataRow[] ArrGetFieldValue(string pv_sTableName, string pv_sFieldName, string pv_sCondition)
		{
			string selectCommandText = string.Concat(new string[]
			{
				"SELECT ",
				pv_sFieldName,
				" FROM ",
				pv_sTableName,
				" WHERE ",
				pv_sCondition
			});
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, globalVariables.SqlConn);
			DataTable dataTable = new DataTable();
			DataRow[] result;
			try
			{
				sqlDataAdapter.Fill(dataTable);
				if (dataTable.Rows.Count > 0)
				{
					result = dataTable.Select("1=1");
				}
				else
				{
					result = null;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
				result = null;
			}
			return result;
		}

		// Token: 0x06000104 RID: 260 RVA: 0x0000A37C File Offset: 0x0000857C
		public static void LoadParamsValues(Assembly pv_objAss)
		{
			try
			{
				foreach (Type type in pv_objAss.GetTypes())
				{
					Type type2 = type;
					FieldInfo[] fields = type2.GetFields(BindingFlags.IgnoreCase | BindingFlags.Static | BindingFlags.Public);
					int j = 0;
					while (j <= fields.Length - 1)
					{
						FieldInfo fieldInfo = fields[j];
						string name = fieldInfo.Name;
						switch (name)
						{
						case "Branch_Name":
							Utility.SetField(type2, "Branch_Name", globalVariables.Branch_Name);
							break;
						case "gv_StaffID":
							Utility.SetField(type2, "gv_StaffID", globalVariables.gv_intIDNhanvien);
							break;
						case "Branch_Address":
							Utility.SetField(type2, "Branch_Address", globalVariables.Branch_Address);
							break;
						case "IsAdmin":
							Utility.SetField(type2, "IsAdmin", globalVariables.IsAdminLogin);
							break;
						case "gv_sStaffName":
							Utility.SetField(type2, "gv_sStaffName", globalVariables.gv_strTenNhanvien);
							break;
						case "gv_intServiceType_ID":
							Utility.SetField(type2, "gv_intServiceType_ID", globalVariables.gv_intServiceType_ID);
							break;
						case "Branch_Phone":
							Utility.SetField(type2, "Branch_Phone", globalVariables.Branch_Phone);
							break;
						case "Branch_Email":
							Utility.SetField(type2, "Branch_Email", globalVariables.Branch_Email);
							break;
						case "Branch_Website":
							Utility.SetField(type2, "Branch_Website", globalVariables.Branch_Website);
							break;
						case "globalVariables.SqlConn":
							Utility.SetField(type2, "globalVariables.SqlConn", globalVariables.SqlConn);
							break;
						case "Branch_ID":
							Utility.SetField(type2, "Branch_ID", globalVariables.Branch_ID);
							break;
						case "gv_intCurrMonth":
							Utility.SetField(type2, "gv_intCurrMonth", globalVariables.gv_intCurrMonth);
							break;
						case "gv_intCurrYear":
							Utility.SetField(type2, "gv_intCurrYear", globalVariables.gv_intCurrYear);
							break;
						case "UserName":
							Utility.SetField(type2, "UserName", globalVariables.UserName);
							break;
						case "ParentBranch_Name":
							Utility.SetField(type2, "ParentBranch_Name", globalVariables.ParentBranch_Name);
							break;
						case "DisplayLanguage":
							Utility.SetField(type2, "DisplayLanguage", globalVariables.DisplayLanguage);
							break;
						}
						IL_2F3:
						j++;
						continue;
						goto IL_2F3;
					}
				}
			}
			catch (Exception ex)
			{
				Interaction.MsgBox(ex.ToString(), MsgBoxStyle.Exclamation, "DVC");
			}
		}

		// Token: 0x06000105 RID: 261 RVA: 0x0000A714 File Offset: 0x00008914
		public static bool HasNull(DataTable table)
		{
			DataColumn column;
			foreach (object obj in table.Columns)
			{
				column = (DataColumn)obj;
				if (table.Rows.OfType<DataRow>().Any((DataRow r) => r.IsNull(column)))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000106 RID: 262 RVA: 0x0000A7C0 File Offset: 0x000089C0
		public DataTable ConvertTableRowToColumn(DataTable inputTable)
		{
			DataTable dataTable = new DataTable();
			dataTable.Columns.Add(inputTable.Columns[0].ColumnName.ToString());
			foreach (object obj in inputTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				string columnName = dataRow[0].ToString();
				dataTable.Columns.Add(columnName);
			}
			for (int i = 1; i <= inputTable.Columns.Count - 1; i++)
			{
				DataRow dataRow2 = dataTable.NewRow();
				dataRow2[0] = inputTable.Columns[i].ColumnName.ToString();
				for (int j = 0; j <= inputTable.Rows.Count - 1; j++)
				{
					string value = inputTable.Rows[j][i].ToString();
					dataRow2[j + 1] = value;
				}
				dataTable.Rows.Add(dataRow2);
			}
			return dataTable;
		}

		// Token: 0x06000107 RID: 263 RVA: 0x0000A920 File Offset: 0x00008B20
		public static void loadIconToForm(Form frm)
		{
			string text = "hospital.ico";
			if (File.Exists(text))
			{
				frm.ShowIcon = true;
				Icon icon = new Icon(text);
				frm.Icon = icon;
			}
		}

		// Token: 0x06000108 RID: 264 RVA: 0x0000A960 File Offset: 0x00008B60
		public void Try2CreateFolder(string file)
		{
			try
			{
				if (!Directory.Exists(Path.GetDirectoryName(file)))
				{
					Directory.CreateDirectory(Path.GetDirectoryName(file));
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000109 RID: 265 RVA: 0x0000A9A4 File Offset: 0x00008BA4
		public static string chuanhoachuoi(string chuoi)
		{
			string text = Strings.StrConv(chuoi, VbStrConv.ProperCase, 0);
			text = text.Trim();
			while (Strings.InStr(text, "  ", CompareMethod.Binary) > 0)
			{
				text = text.Replace("  ", " ");
			}
			return text;
		}

		// Token: 0x0600010A RID: 266 RVA: 0x0000A9F1 File Offset: 0x00008BF1
		public static void FormatSystemDateTime(string sFormatDate)
		{
			Registry.SetValue("HKEY_CURRENT_USER\\Control Panel\\International", "sShortDate", sFormatDate);
			Registry.SetValue("HKEY_CURRENT_USER\\Control Panel\\International", "sLongDate", sFormatDate);
		}

		// Token: 0x0600010B RID: 267 RVA: 0x0000AA18 File Offset: 0x00008C18
		public static void UpdateDataInColWhenValueIsNull(ref DataTable dataTable, string sFieldName, string sValue)
		{
			if (dataTable.Columns.Contains(sFieldName))
			{
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (Utility.Int32Dbnull(dataRow[sFieldName], -1) < 0)
					{
						dataRow[sFieldName] = sValue;
					}
				}
			}
			dataTable.AcceptChanges();
		}

		// Token: 0x0600010C RID: 268 RVA: 0x0000AAC0 File Offset: 0x00008CC0
		public static void AddDataInColumnToDatatable(ref DataTable dataTable, string FieldName, string sValues)
		{
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				dataRow[FieldName] = sValues;
			}
			dataTable.AcceptChanges();
		}

		// Token: 0x0600010D RID: 269 RVA: 0x0000AB34 File Offset: 0x00008D34
		public static void AddColumToDataTable(ref DataTable dataTable, string FieldName, Type type)
		{
			if (!dataTable.Columns.Contains(FieldName))
			{
				dataTable.Columns.Add(FieldName, type);
			}
			dataTable.AcceptChanges();
		}

		// Token: 0x0600010E RID: 270 RVA: 0x0000AB6C File Offset: 0x00008D6C
		public static void InsertValueIdentity(ref DataTable dt, string colFieldName)
		{
			if (!dt.Columns.Contains(colFieldName))
			{
				dt.Columns.Add(colFieldName, typeof(int));
			}
			int num = 1;
			foreach (object obj in dt.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				dataRow[colFieldName] = num;
				num++;
			}
			dt.AcceptChanges();
		}

		// Token: 0x0600010F RID: 271 RVA: 0x0000AC14 File Offset: 0x00008E14
		public static Bitmap LoadBitmap(string path)
		{
			Bitmap result;
			using (FileStream fileStream = new FileStream(path, FileMode.Open, FileAccess.Read))
			{
				using (BinaryReader binaryReader = new BinaryReader(fileStream))
				{
					MemoryStream stream = new MemoryStream(binaryReader.ReadBytes((int)fileStream.Length));
					fileStream.Dispose();
					binaryReader.Close();
					result = new Bitmap(stream);
				}
			}
			return result;
		}

		// Token: 0x06000110 RID: 272 RVA: 0x0000ACA0 File Offset: 0x00008EA0
		public static void CreateFileName(string sFathName, string sValue)
		{
			if (!Directory.Exists(globalVariables.sFolderName))
			{
				Directory.CreateDirectory(globalVariables.sFolderName);
			}
			if (File.Exists(sFathName))
			{
				File.WriteAllText(sFathName, sValue);
			}
			else
			{
				File.WriteAllText(sFathName, sValue);
			}
		}

		// Token: 0x06000111 RID: 273 RVA: 0x0000ACEC File Offset: 0x00008EEC
		public static void SetResize(Form vForm)
		{
			if (!Directory.Exists(globalVariables.sFolderName))
			{
				Directory.CreateDirectory(globalVariables.sFolderName);
			}
			string path = globalVariables.sFolderName + vForm.Name + ".txt";
			string[] contents = new string[]
			{
				vForm.Width.ToString(),
				vForm.Height.ToString()
			};
			if (File.Exists(path))
			{
				File.WriteAllLines(path, contents);
			}
			else
			{
				File.WriteAllLines(path, contents);
			}
		}

		// Token: 0x06000112 RID: 274 RVA: 0x0000AD7C File Offset: 0x00008F7C
		public static string[] ReadFileName(string sFathName)
		{
			string[] result = new string[]
			{
				"100",
				"100"
			};
			if (File.Exists(sFathName))
			{
				result = File.ReadAllLines(sFathName);
			}
			return result;
		}

		// Token: 0x06000113 RID: 275 RVA: 0x0000ADC0 File Offset: 0x00008FC0
		public static void GetResizeForm(Form vForm)
		{
			string text = globalVariables.sFolderName + vForm.Name + ".txt";
			if (!File.Exists(text))
			{
				Utility.SetResize(vForm);
			}
			Size size = vForm.Size;
			try
			{
				string[] array = Utility.ReadFileName(text);
				if (array.GetLength(0) > 0)
				{
					Point pt = new Point(Utility.Int32Dbnull(array[0]), Utility.Int32Dbnull(array[1]));
					Size size2 = new Size(pt);
					vForm.Size = size2;
				}
			}
			catch (Exception)
			{
				vForm.Size = size;
			}
		}

		// Token: 0x06000114 RID: 276 RVA: 0x0000AE68 File Offset: 0x00009068
		public static void UpdateColumnToDefultValueIsnull(ref DataTable dataTable, string sColName, string sValue)
		{
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				if (string.IsNullOrEmpty(dataRow[sColName].ToString()))
				{
					dataRow[sColName] = sValue;
				}
			}
			dataTable.AcceptChanges();
		}

		// Token: 0x06000115 RID: 277 RVA: 0x0000AEF4 File Offset: 0x000090F4
		public static Image resizeImage(Image imgToResize, Size size)
		{
			int width = imgToResize.Width;
			int height = imgToResize.Height;
			float num = (float)size.Width / (float)width;
			float num2 = (float)size.Height / (float)height;
			float num3;
			if (num2 < num)
			{
				num3 = num2;
			}
			else
			{
				num3 = num;
			}
			int width2 = (int)((float)width * num3);
			int height2 = (int)((float)height * num3);
			Bitmap bitmap = new Bitmap(width2, height2);
			Graphics graphics = Graphics.FromImage(bitmap);
			graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
			graphics.DrawImage(imgToResize, 0, 0, width2, height2);
			graphics.Dispose();
			return bitmap;
		}

		// Token: 0x06000116 RID: 278 RVA: 0x0000AF9C File Offset: 0x0000919C
		public static void LoadImageLogo()
		{
			if (globalVariables.SysLogo == null)
			{
				string text = Application.StartupPath + "\\logo\\logo.jpg";
				byte[] sysLogo;
				if (File.Exists(text))
				{
					sysLogo = Utility.ConvertImageToByteArray(Image.FromFile(text), System.Drawing.Imaging.ImageFormat.Jpeg);
				}
				else
				{
					text = Application.StartupPath + "\\logo\\logo.bmp";
					if (File.Exists(text))
					{
						sysLogo = Utility.ConvertImageToByteArray(Image.FromFile(text), System.Drawing.Imaging.ImageFormat.Bmp);
					}
					else
					{
						text = Application.StartupPath + "\\logo\\logo.png";
						sysLogo = Utility.ConvertImageToByteArray(Image.FromFile(text), System.Drawing.Imaging.ImageFormat.Bmp);
					}
				}
				globalVariables.SysLogo = sysLogo;
			}
		}

		// Token: 0x06000117 RID: 279 RVA: 0x0000B04C File Offset: 0x0000924C
		public static void SetParameterValue(ReportDocument crpt, string pName, object pVal)
		{
			try
			{
				foreach (object obj in crpt.ParameterFields)
				{
					ParameterField parameterField = (ParameterField)obj;
					if (parameterField.Name.ToUpper() == pName.ToUpper())
					{
						crpt.SetParameterValue(pName, pVal);
						break;
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000118 RID: 280 RVA: 0x0000B0EC File Offset: 0x000092EC
		public static void UpdateLogotoDatatable(ref DataTable dataTable)
		{
			Utility.LoadImageLogo();
			if (!dataTable.Columns.Contains("LOGO"))
			{
				dataTable.Columns.Add("LOGO", typeof(byte[]));
			}
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				dataRow["LOGO"] = globalVariables.SysLogo;
			}
			dataTable.AcceptChanges();
		}

		// Token: 0x06000119 RID: 281 RVA: 0x0000B19C File Offset: 0x0000939C
		public static void CreateBarcodeData(ref DataTable dt, string _value)
		{
			try
			{
				if (!dt.Columns.Contains("BarCode"))
				{
					dt.Columns.Add("BarCode", typeof(byte[]));
				}
				byte[] value = Utility.GenerateBarCode(new Barcode
				{
					BackColor = Color.White,
					BarColor = Color.Black,
					BarRatio = 2f,
					Name = "barcode",
					Size = new Size(140, 60),
					Symbology = Barcode.BarcodeSymbologies.Code128,
					Data = _value,
					Font = new Font("Arial", 10f, FontStyle.Bold, GraphicsUnit.Point, 0)
				});
				foreach (object obj in dt.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					dataRow["BarCode"] = value;
				}
			}
			catch
			{
			}
		}

		// Token: 0x0600011A RID: 282 RVA: 0x0000B2EC File Offset: 0x000094EC
		public static string ConvertDataTableToXML(DataTable dtData)
		{
			DataSet dataSet = new DataSet();
			string result;
			try
			{
				StringBuilder stringBuilder = new StringBuilder();
				StringWriter writer = new StringWriter(stringBuilder);
				dataSet.Merge(dtData, true, MissingSchemaAction.AddWithKey);
				dataSet.Tables[0].TableName = "SampleDataTable";
				foreach (object obj in dataSet.Tables[0].Columns)
				{
					DataColumn dataColumn = (DataColumn)obj;
					dataColumn.ColumnMapping = MappingType.Attribute;
				}
				dataSet.WriteXml(writer, XmlWriteMode.WriteSchema);
				string text = stringBuilder.ToString();
				result = text;
			}
			catch (Exception ex)
			{
				throw ex;
			}
			return result;
		}

		// Token: 0x0600011B RID: 283 RVA: 0x0000B3CC File Offset: 0x000095CC
		public static string TotaltoDataTable(DataTable dt, string DataField)
		{
			decimal num = 0m;
			if (dt.Rows.Count > 0)
			{
				num = Utility.DecimaltoDbnull(dt.Compute("Sum(" + DataField + ")", "1=1"), 0);
			}
			return num.ToString();
		}

		// Token: 0x0600011C RID: 284 RVA: 0x0000B42C File Offset: 0x0000962C
		public static string ConvertDate(DateTime dt)
		{
			return dt.ToShortDateString();
		}

		// Token: 0x0600011D RID: 285 RVA: 0x0000B448 File Offset: 0x00009648
		public static byte[] imageToByteArray(Image imageIn)
		{
			MemoryStream memoryStream = new MemoryStream();
			imageIn.Save(memoryStream, System.Drawing.Imaging.ImageFormat.Gif);
			return memoryStream.ToArray();
		}

		// Token: 0x0600011E RID: 286 RVA: 0x0000B474 File Offset: 0x00009674
		public static Image byteArrayToImage(byte[] byteArrayIn)
		{
			MemoryStream stream = new MemoryStream(byteArrayIn);
			return Image.FromStream(stream);
		}

		// Token: 0x0600011F RID: 287 RVA: 0x0000B498 File Offset: 0x00009698
		public static byte[] GenerateBarCode(Barcode barcode)
		{
			MemoryStream memoryStream = new MemoryStream();
			barcode.Size = new Size(140, 60);
			barcode.Font = new Font("Arial", 10f, FontStyle.Bold, GraphicsUnit.Point, 0);
			barcode.Image().Save(memoryStream, System.Drawing.Imaging.ImageFormat.Jpeg);
			byte[] array = new byte[memoryStream.Length];
			memoryStream.Position = 0L;
			memoryStream.Read(array, 0, (int)memoryStream.Length);
			return array;
		}

		// Token: 0x06000120 RID: 288 RVA: 0x0000B518 File Offset: 0x00009718
		public static void OnlyDigit(KeyPressEventArgs e)
		{
			if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
			{
				e.Handled = true;
			}
			else if (char.IsControl(e.KeyChar))
			{
				int keyChar = (int)e.KeyChar;
				if (keyChar == 26 || keyChar == 24 || keyChar == 3 || keyChar == 22 || keyChar == 1)
				{
					e.Handled = true;
				}
			}
		}

		// Token: 0x06000121 RID: 289 RVA: 0x0000B593 File Offset: 0x00009793
		public static void EnableButton(UIButton cmdControl, bool b_ColVisiable)
		{
			cmdControl.Enabled = b_ColVisiable;
		}

		// Token: 0x06000122 RID: 290 RVA: 0x0000B59E File Offset: 0x0000979E
		public static void EnableButton(Button cmdControl, bool b_ColVisiable)
		{
			cmdControl.Enabled = b_ColVisiable;
		}

		// Token: 0x06000123 RID: 291 RVA: 0x0000B5A9 File Offset: 0x000097A9
		public static void EnableButton(ToolStripButton cmdControl, bool b_ColVisiable)
		{
			cmdControl.Enabled = b_ColVisiable;
		}

		// Token: 0x06000124 RID: 292 RVA: 0x0000B5B4 File Offset: 0x000097B4
		public static void VisiableButton(UIButton cmdControl, bool b_ColVisiable)
		{
			cmdControl.Visible = b_ColVisiable;
		}

		// Token: 0x06000125 RID: 293 RVA: 0x0000B5BF File Offset: 0x000097BF
		public static void VisiableToolStripButton(ToolStripButton control, bool b_ColVisiable)
		{
			control.Visible = b_ColVisiable;
		}

		// Token: 0x06000126 RID: 294 RVA: 0x0000B5CA File Offset: 0x000097CA
		public static void VisiableToolStripSeparator(ToolStripSeparator control, bool b_ColVisiable)
		{
			control.Visible = b_ColVisiable;
		}

		// Token: 0x06000127 RID: 295 RVA: 0x0000B5D8 File Offset: 0x000097D8
		public static void OnlyDigit(object sender, KeyPressEventArgs e)
		{
			if (!Regex.IsMatch(e.KeyChar.ToString(), "\\d+"))
			{
				e.Handled = true;
			}
		}

		// Token: 0x06000128 RID: 296 RVA: 0x0000B60C File Offset: 0x0000980C
		public static void OnlyDigitNative(KeyPressEventArgs e)
		{
			if (e.KeyChar < '0' || e.KeyChar > '9')
			{
				e.Handled = true;
			}
		}

		// Token: 0x06000129 RID: 297 RVA: 0x0000B640 File Offset: 0x00009840
		public static string FormatDateTime(DateTime dt)
		{
			string text = "Ngày ";
			text += Strings.Right("0" + dt.Day.ToString(), 2);
			text += " Tháng ";
			text += Strings.Right("0" + dt.Month.ToString(), 2);
			text += " Năm ";
			return text + dt.Year;
		}

		// Token: 0x0600012A RID: 298 RVA: 0x0000B6D0 File Offset: 0x000098D0
		public static string FormatDateTimeWithLocation(DateTime dt, string location)
		{
			string text = location + ", Ngày ";
			text += Strings.Right("0" + dt.Day.ToString(), 2);
			text += " Tháng ";
			text += Strings.Right("0" + dt.Month.ToString(), 2);
			text += " Năm ";
			return text + dt.Year;
		}

		// Token: 0x0600012B RID: 299 RVA: 0x0000B768 File Offset: 0x00009968
		public static string GetCityCode()
		{
			string result = "";
			SqlQuery sqlQuery = new Select().From(DmucDiachinh.Schema).Where(DmucDiachinh.Columns.MaDiachinh).IsEqualTo(globalVariables.gv_strNoicapBHYT);
			DmucDiachinh dmucDiachinh = sqlQuery.ExecuteSingle<DmucDiachinh>();
			if (dmucDiachinh != null)
			{
				result = dmucDiachinh.TenDiachinh;
			}
			return result;
		}

		// Token: 0x0600012C RID: 300 RVA: 0x0000B7C0 File Offset: 0x000099C0
		public static string FormatDateTimeWithThanhPho(DateTime dt)
		{
			string text = Utility.GetCityCode();
			text += ", Ngày ";
			text += Strings.Right("0" + dt.Day.ToString(), 2);
			text += " Tháng ";
			text += Strings.Right("0" + dt.Month.ToString(), 2);
			text += " Năm ";
			return text + dt.Year;
		}

		// Token: 0x0600012D RID: 301 RVA: 0x0000B85C File Offset: 0x00009A5C
		public static void SetDataSourceForDataGridEx(GridEX varDataGridView, DataTable DataSource, bool FilterColumn, bool UseDefaultViewAsDataSource, string RowFilterExpression, string DefaultViewSort)
		{
			try
			{
				if (DataSource == null || DataSource.Columns.Count <= 0)
				{
					varDataGridView.DataSource = null;
				}
				else
				{
					varDataGridView.DataSource = null;
					if (FilterColumn)
					{
						varDataGridView.FilterMode = FilterMode.Automatic;
						varDataGridView.FilterRowButtonStyle = FilterRowButtonStyle.ConditionOperatorDropDown;
						varDataGridView.DefaultFilterRowComparison = FilterConditionOperator.Contains;
						varDataGridView.FilterRowUpdateMode = FilterRowUpdateMode.WhenValueChanges;
					}
					else
					{
						varDataGridView.FilterMode = FilterMode.None;
					}
					if (globalVariables.IsAdmin)
					{
						if (DataSource.Columns.Contains("IP_MAY_TAO"))
						{
							if (!varDataGridView.RootTable.Columns.Contains("IP_MAY_TAO"))
							{
								varDataGridView.RootTable.Columns.Add("IP_MAY_TAO", ColumnType.Text);
							}
						}
						if (DataSource.Columns.Contains("IP_MAC_TAO"))
						{
							if (!varDataGridView.RootTable.Columns.Contains("IP_MAC_TAO"))
							{
								varDataGridView.RootTable.Columns.Add("IP_MAC_TAO", ColumnType.Text);
							}
						}
						if (DataSource.Columns.Contains("IP_MAC_SUA"))
						{
							if (!varDataGridView.RootTable.Columns.Contains("IP_MAC_SUA"))
							{
								varDataGridView.RootTable.Columns.Add("IP_MAC_SUA", ColumnType.Text);
							}
						}
						if (DataSource.Columns.Contains("IP_MAY_SUA"))
						{
							if (!varDataGridView.RootTable.Columns.Contains("IP_MAY_SUA"))
							{
								varDataGridView.RootTable.Columns.Add("IP_MAY_SUA", ColumnType.Text);
							}
						}
					}
					if (UseDefaultViewAsDataSource)
					{
						if (DefaultViewSort.Trim() != "" && DefaultViewSort.Trim() != string.Empty)
						{
							DataSource.DefaultView.Sort = DefaultViewSort;
						}
						if (RowFilterExpression.Trim() != "" && RowFilterExpression.Trim() != string.Empty)
						{
							DataSource.DefaultView.RowFilter = RowFilterExpression;
						}
						varDataGridView.DataSource = DataSource.DefaultView;
					}
					else
					{
						varDataGridView.DataSource = DataSource;
					}
					varDataGridView.BackColor = Color.Silver;
					varDataGridView.GroupRowFormatStyle.ForeColor = Color.Black;
					varDataGridView.GroupRowFormatStyle.FontBold = Janus.Windows.GridEX.TriState.True;
					varDataGridView.MoveFirst();
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600012E RID: 302 RVA: 0x0000BB00 File Offset: 0x00009D00
		public static void SetDataSourceForDataGridEx_Basic(GridEX varDataGridView, DataTable DataSource, bool FilterColumn, bool UseDefaultViewAsDataSource, string RowFilterExpression, string DefaultViewSort)
		{
			try
			{
				if (DataSource != null && DataSource.Columns.Count > 0)
				{
					varDataGridView.DataSource = null;
					if (FilterColumn)
					{
						varDataGridView.FilterMode = FilterMode.Automatic;
						varDataGridView.FilterRowButtonStyle = FilterRowButtonStyle.ConditionOperatorDropDown;
						varDataGridView.DefaultFilterRowComparison = FilterConditionOperator.Contains;
						varDataGridView.FilterRowUpdateMode = FilterRowUpdateMode.WhenValueChanges;
					}
					else
					{
						varDataGridView.FilterMode = FilterMode.None;
					}
					if (UseDefaultViewAsDataSource)
					{
						if (DefaultViewSort.Trim() != "" && DefaultViewSort.Trim() != string.Empty)
						{
							DataSource.DefaultView.Sort = DefaultViewSort;
						}
						if (RowFilterExpression.Trim() != "" && RowFilterExpression.Trim() != string.Empty)
						{
							DataSource.DefaultView.RowFilter = RowFilterExpression;
						}
						varDataGridView.DataSource = DataSource.DefaultView;
					}
					else
					{
						varDataGridView.DataSource = DataSource;
					}
					if (varDataGridView.GetDataRows().Length > 0)
					{
						varDataGridView.MoveFirst();
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600012F RID: 303 RVA: 0x0000BC4C File Offset: 0x00009E4C
		public static void SetDataSourceForDataGridEx_BasicNofilter(GridEX varDataGridView, DataTable DataSource, bool FilterColumn, bool UseDefaultViewAsDataSource, string RowFilterExpression, string DefaultViewSort)
		{
			try
			{
				if (DataSource != null && DataSource.Columns.Count > 0)
				{
					varDataGridView.DataSource = null;
					if (UseDefaultViewAsDataSource)
					{
						if (DefaultViewSort.Trim() != "" && DefaultViewSort.Trim() != string.Empty)
						{
							DataSource.DefaultView.Sort = DefaultViewSort;
						}
						if (RowFilterExpression.Trim() != "" && RowFilterExpression.Trim() != string.Empty)
						{
							DataSource.DefaultView.RowFilter = RowFilterExpression;
						}
						varDataGridView.DataSource = DataSource.DefaultView;
					}
					else
					{
						varDataGridView.DataSource = DataSource;
					}
					if (varDataGridView.GetDataRows().Length > 0)
					{
						varDataGridView.MoveFirst();
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000130 RID: 304 RVA: 0x0000BD58 File Offset: 0x00009F58
		public static ReportDocument GetReport(string mabaocao, ref string tieude, ref string fileName)
		{
			ReportDocument result;
			try
			{
				tieude = "";
				ReportDocument reportDocument = new ReportDocument();
				SysReport sysReport = new Select().From(SysReport.Schema).Where(SysReport.Columns.MaBaocao).IsEqualTo(mabaocao).ExecuteSingle<SysReport>();
				if (sysReport == null)
				{
					Utility.ShowMsg("Không tồn tại báo cáo có mã:" + mabaocao + "\nKiểm tra lại chức năng khai báo");
					result = null;
				}
				else
				{
					string text = Utility.DoTrim(sysReport.FileChuan);
					if (Utility.DoTrim(sysReport.FileRieng) != "")
					{
						text = Utility.DoTrim(sysReport.FileRieng);
					}
					fileName = text.ToUpper().Replace(".RPT", "") + ".RPT";
					tieude = sysReport.TieuDe;
					string text2 = Application.StartupPath + "\\reports\\" + text.ToUpper().Replace(".RPT", "") + ".RPT";
					if (File.Exists(text2))
					{
						reportDocument.Load(text2);
						result = reportDocument;
					}
					else
					{
						Utility.ShowMsg("Không tồn tại file báo cáo tại đường dẫn sau\n" + text2, "thông báo");
						result = null;
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi nạp báo cáo " + mabaocao + "-->\n" + ex.Message);
				result = null;
			}
			return result;
		}

		// Token: 0x06000131 RID: 305 RVA: 0x0000BED0 File Offset: 0x0000A0D0
		public static void SetDataSourceForDataGridEx(GridEX varDataGridView, DataTable DataSource, bool FilterColumn, bool UseDefaultViewAsDataSource, string RowFilterExpression, string DefaultViewSort, bool AutoColumnRezie)
		{
			try
			{
				if (DataSource != null && DataSource.Columns.Count > 0)
				{
					varDataGridView.DataSource = null;
					if (FilterColumn)
					{
						varDataGridView.FilterMode = FilterMode.Automatic;
						varDataGridView.FilterRowButtonStyle = FilterRowButtonStyle.ConditionOperatorDropDown;
						varDataGridView.DefaultFilterRowComparison = FilterConditionOperator.Contains;
						varDataGridView.FilterRowUpdateMode = FilterRowUpdateMode.WhenValueChanges;
					}
					else
					{
						varDataGridView.FilterMode = FilterMode.None;
					}
					if (globalVariables.IsAdmin)
					{
						if (DataSource.Columns.Contains("IP_MAY_TAO"))
						{
							if (!varDataGridView.RootTable.Columns.Contains("IP_MAY_TAO"))
							{
								varDataGridView.RootTable.Columns.Add("IP_MAY_TAO", ColumnType.Text);
							}
						}
						if (DataSource.Columns.Contains("IP_MAC_TAO"))
						{
							if (!varDataGridView.RootTable.Columns.Contains("IP_MAC_TAO"))
							{
								varDataGridView.RootTable.Columns.Add("IP_MAC_TAO", ColumnType.Text);
							}
						}
						if (DataSource.Columns.Contains("IP_MAC_SUA"))
						{
							if (!varDataGridView.RootTable.Columns.Contains("IP_MAC_SUA"))
							{
								varDataGridView.RootTable.Columns.Add("IP_MAC_SUA", ColumnType.Text);
							}
						}
						if (DataSource.Columns.Contains("IP_MAY_SUA"))
						{
							if (!varDataGridView.RootTable.Columns.Contains("IP_MAY_SUA"))
							{
								varDataGridView.RootTable.Columns.Add("IP_MAY_SUA", ColumnType.Text);
							}
						}
					}
					if (UseDefaultViewAsDataSource)
					{
						if (DefaultViewSort.Trim() != "" && DefaultViewSort.Trim() != string.Empty)
						{
							DataSource.DefaultView.Sort = DefaultViewSort;
						}
						if (RowFilterExpression.Trim() != "" && RowFilterExpression.Trim() != string.Empty)
						{
							DataSource.DefaultView.RowFilter = RowFilterExpression;
						}
						varDataGridView.DataSource = DataSource.DefaultView;
					}
					else
					{
						varDataGridView.DataSource = DataSource;
					}
					varDataGridView.BackColor = Color.Silver;
					varDataGridView.GroupRowFormatStyle.ForeColor = Color.Black;
					varDataGridView.GroupRowFormatStyle.FontBold = Janus.Windows.GridEX.TriState.True;
					varDataGridView.MoveFirst();
					if (AutoColumnRezie)
					{
						varDataGridView.AutoSizeColumns();
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000132 RID: 306 RVA: 0x0000C178 File Offset: 0x0000A378
		public static void SetDataSourceForDataGridEx_NochangeBackColor(GridEX varDataGridView, DataTable DataSource, bool FilterColumn, bool UseDefaultViewAsDataSource, string RowFilterExpression, string DefaultViewSort, bool AutoColumnRezie)
		{
			try
			{
				if (DataSource != null && DataSource.Columns.Count > 0)
				{
					varDataGridView.DataSource = null;
					if (FilterColumn)
					{
						varDataGridView.FilterMode = FilterMode.Automatic;
						varDataGridView.FilterRowButtonStyle = FilterRowButtonStyle.ConditionOperatorDropDown;
						varDataGridView.DefaultFilterRowComparison = FilterConditionOperator.Contains;
						varDataGridView.FilterRowUpdateMode = FilterRowUpdateMode.WhenValueChanges;
					}
					else
					{
						varDataGridView.FilterMode = FilterMode.None;
					}
					if (globalVariables.IsAdmin)
					{
						if (DataSource.Columns.Contains("IP_MAY_TAO"))
						{
							if (!varDataGridView.RootTable.Columns.Contains("IP_MAY_TAO"))
							{
								varDataGridView.RootTable.Columns.Add("IP_MAY_TAO", ColumnType.Text);
							}
						}
						if (DataSource.Columns.Contains("IP_MAC_TAO"))
						{
							if (!varDataGridView.RootTable.Columns.Contains("IP_MAC_TAO"))
							{
								varDataGridView.RootTable.Columns.Add("IP_MAC_TAO", ColumnType.Text);
							}
						}
						if (DataSource.Columns.Contains("IP_MAC_SUA"))
						{
							if (!varDataGridView.RootTable.Columns.Contains("IP_MAC_SUA"))
							{
								varDataGridView.RootTable.Columns.Add("IP_MAC_SUA", ColumnType.Text);
							}
						}
						if (DataSource.Columns.Contains("IP_MAY_SUA"))
						{
							if (!varDataGridView.RootTable.Columns.Contains("IP_MAY_SUA"))
							{
								varDataGridView.RootTable.Columns.Add("IP_MAY_SUA", ColumnType.Text);
							}
						}
					}
					if (UseDefaultViewAsDataSource)
					{
						if (DefaultViewSort.Trim() != "" && DefaultViewSort.Trim() != string.Empty)
						{
							DataSource.DefaultView.Sort = DefaultViewSort;
						}
						if (RowFilterExpression.Trim() != "" && RowFilterExpression.Trim() != string.Empty)
						{
							DataSource.DefaultView.RowFilter = RowFilterExpression;
						}
						varDataGridView.DataSource = DataSource.DefaultView;
					}
					else
					{
						varDataGridView.DataSource = DataSource;
					}
					if (varDataGridView.GetDataRows().Length > 0)
					{
						varDataGridView.MoveFirst();
					}
					if (AutoColumnRezie)
					{
						varDataGridView.AutoSizeColumns();
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000133 RID: 307 RVA: 0x0000C408 File Offset: 0x0000A608
		public static string FormatHour(DateTime dt)
		{
			string str = Strings.Right("0" + dt.Hour.ToString(), 2) + " Giờ ";
			str += Strings.Right("0" + dt.Minute.ToString(), 2);
			return str + " Phút ";
		}

		// Token: 0x06000134 RID: 308 RVA: 0x0000C478 File Offset: 0x0000A678
		public static string FromToDateTime(string FromDate, string Todate)
		{
			string str = "Từ ngày ";
			str += FromDate;
			str += " đến ngày ";
			return str + Todate;
		}

		// Token: 0x06000135 RID: 309 RVA: 0x0000C4B0 File Offset: 0x0000A6B0
		public static string GetYear(DateTime dt)
		{
			return dt.Year.ToString();
		}

		// Token: 0x06000136 RID: 310 RVA: 0x0000C4D4 File Offset: 0x0000A6D4
		public static DataTable ReadXMLtoDatatable(string xmlPath, string DataTableName)
		{
			DataSet dataSet = new DataSet();
			dataSet.ReadXml(xmlPath);
			return dataSet.Tables[DataTableName];
		}

		// Token: 0x06000137 RID: 311 RVA: 0x0000C500 File Offset: 0x0000A700
		public static byte[] ToByteArray(string str)
		{
			ASCIIEncoding asciiencoding = new ASCIIEncoding();
			return asciiencoding.GetBytes(str);
		}

		// Token: 0x06000138 RID: 312 RVA: 0x0000C520 File Offset: 0x0000A720
		public static decimal ConvertObjectToDecimal(object obj)
		{
			decimal result = 0m;
			try
			{
				result = Convert.ToDecimal(obj);
			}
			catch (Exception ex)
			{
			}
			return result;
		}

		// Token: 0x06000139 RID: 313 RVA: 0x0000C55C File Offset: 0x0000A75C
		public static bool CompareToDate(DateTime dt1, DateTime dt2)
		{
			return DateTime.Compare(dt1, dt2) > 0;
		}

		// Token: 0x0600013A RID: 314 RVA: 0x0000C57C File Offset: 0x0000A77C
		public static bool IsLocalIpAddress(string host)
		{
			try
			{
				IPAddress[] hostAddresses = Dns.GetHostAddresses(host);
				IPAddress[] hostAddresses2 = Dns.GetHostAddresses(Dns.GetHostName());
				foreach (IPAddress ipaddress in hostAddresses)
				{
					if (IPAddress.IsLoopback(ipaddress))
					{
						return true;
					}
					foreach (IPAddress obj in hostAddresses2)
					{
						if (ipaddress.Equals(obj))
						{
							return true;
						}
					}
				}
			}
			catch
			{
				return false;
			}
			return false;
		}

		// Token: 0x0600013B RID: 315 RVA: 0x0000C634 File Offset: 0x0000A834
		public static byte[] ConvertImageToByteArray(Image imageToConvert, System.Drawing.Imaging.ImageFormat formatOfImage)
		{
			byte[] result;
			if (imageToConvert == null || imageToConvert.Equals(DBNull.Value))
			{
				result = null;
			}
			else
			{
				byte[] array;
				try
				{
					using (MemoryStream memoryStream = new MemoryStream())
					{
						imageToConvert.Save(memoryStream, formatOfImage);
						array = memoryStream.ToArray();
					}
				}
				catch (Exception)
				{
					throw;
				}
				result = array;
			}
			return result;
		}

		// Token: 0x0600013C RID: 316 RVA: 0x0000C6B4 File Offset: 0x0000A8B4
		public static List<int> FindIndex(object source, List<int> values)
		{
			List<int> list = new List<int>();
			DataTable dataTable = source as DataTable;
			if (dataTable != null)
			{
				for (int i = 0; i < dataTable.Rows.Count; i++)
				{
					foreach (int num in values)
					{
						if (dataTable.Rows[i][0].ToString().Equals(num.ToString()))
						{
							list.Add(i);
						}
					}
				}
			}
			return list;
		}

		// Token: 0x0600013D RID: 317 RVA: 0x0000C780 File Offset: 0x0000A980
		public static List<int> FindIndex(object source, DataTable values)
		{
			List<int> list = new List<int>();
			DataTable dataTable = source as DataTable;
			if (dataTable != null)
			{
				for (int i = 0; i < dataTable.Rows.Count; i++)
				{
					foreach (object obj in values.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						if (dataTable.Rows[i][0].ToString().Equals(dataRow.ToString()))
						{
							list.Add(i);
						}
					}
				}
			}
			return list;
		}

		// Token: 0x0600013E RID: 318 RVA: 0x0000C864 File Offset: 0x0000AA64
		public static void XMLtoDataTable(string Address, string DataBaseName, string User_ID, string Password, string MutiServiceType, string ConnectLab, string strBranchID)
		{
			XmlDocument xmlDocument = new XmlDocument();
			XmlDeclaration newChild = xmlDocument.CreateXmlDeclaration("1.0", "utf-8", null);
			XmlElement newChild2 = xmlDocument.CreateElement("NewDataSet");
			xmlDocument.InsertBefore(newChild, xmlDocument.DocumentElement);
			xmlDocument.AppendChild(newChild2);
			XmlElement xmlElement = xmlDocument.CreateElement("Config");
			xmlDocument.DocumentElement.PrependChild(xmlElement);
			XmlElement xmlElement2 = xmlDocument.CreateElement("SERVERADDRESS");
			XmlElement xmlElement3 = xmlDocument.CreateElement("DATABASE_ID");
			XmlElement xmlElement4 = xmlDocument.CreateElement("USERNAME");
			XmlElement xmlElement5 = xmlDocument.CreateElement("PASSWORD");
			XmlElement xmlElement6 = xmlDocument.CreateElement("MUTISERVICETYPE");
			XmlElement xmlElement7 = xmlDocument.CreateElement("CONNECTLAB");
			XmlElement xmlElement8 = xmlDocument.CreateElement("BranchID");
			xmlElement.AppendChild(xmlElement2);
			xmlElement.AppendChild(xmlElement3);
			xmlElement.AppendChild(xmlElement4);
			xmlElement.AppendChild(xmlElement5);
			xmlElement.AppendChild(xmlElement6);
			xmlElement.AppendChild(xmlElement7);
			xmlElement.AppendChild(xmlElement8);
			XmlText newChild3 = xmlDocument.CreateTextNode(Address);
			XmlText newChild4 = xmlDocument.CreateTextNode(DataBaseName);
			XmlText newChild5 = xmlDocument.CreateTextNode(User_ID);
			XmlText newChild6 = xmlDocument.CreateTextNode(Password);
			XmlText newChild7 = xmlDocument.CreateTextNode(MutiServiceType);
			XmlText newChild8 = xmlDocument.CreateTextNode(ConnectLab);
			XmlText newChild9 = xmlDocument.CreateTextNode(strBranchID);
			xmlElement2.AppendChild(newChild3);
			xmlElement3.AppendChild(newChild4);
			xmlElement4.AppendChild(newChild5);
			xmlElement5.AppendChild(newChild6);
			xmlElement6.AppendChild(newChild7);
			xmlElement7.AppendChild(newChild8);
			xmlElement8.AppendChild(newChild9);
			xmlDocument.Save("LABLinkConfig.XML");
		}

		// Token: 0x0600013F RID: 319 RVA: 0x0000C9F4 File Offset: 0x0000ABF4
		public static bool IsValidEmailAddress(string email)
		{
			bool result;
			try
			{
				MailAddress mailAddress = new MailAddress(email);
				result = true;
			}
			catch
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06000140 RID: 320 RVA: 0x0000CA28 File Offset: 0x0000AC28
		public static string Chuanhoa(string str)
		{
			string text = str.Trim().ToLower();
			string text2 = null;
			string result = "";
			if (!string.IsNullOrEmpty(str))
			{
				while (text.Trim().Length != 0)
				{
					text += " ";
					int num = text.IndexOf(" ");
					string text3 = text.Substring(0, num);
					text3 = char.ToUpper(text3[0]) + text3.Substring(1);
					text = text.Substring(num + 1).Trim();
					text2 = text2 + text3.Trim() + " ";
				}
				result = text2.TrimEnd(new char[0]);
			}
			return result;
		}

		// Token: 0x06000141 RID: 321 RVA: 0x0000CAF0 File Offset: 0x0000ACF0
		public static string UpperCharacter(string str)
		{
			return str.Trim().ToUpper();
		}

		// Token: 0x06000142 RID: 322 RVA: 0x0000CB10 File Offset: 0x0000AD10
		public static bool valiEmail(string str)
		{
			Regex regex = new Regex("^[\\w\\-\\.\\+]+\\@[a-zA-Z0-9\\.\\-]+\\.[a-zA-z0-9]{2,4}$");
			return regex.IsMatch(str);
		}

		// Token: 0x06000143 RID: 323 RVA: 0x0000CB40 File Offset: 0x0000AD40
		public static string Trim(string value)
		{
			return (value == null) ? null : value.Trim();
		}

		// Token: 0x06000144 RID: 324 RVA: 0x0000CB60 File Offset: 0x0000AD60
		public static bool IsTrimmedNullOrEmpty(string value)
		{
			return string.IsNullOrEmpty(Utility.Trim(value));
		}

		// Token: 0x06000145 RID: 325 RVA: 0x0000CB80 File Offset: 0x0000AD80
		public static bool IsEmpty(string s)
		{
			bool flag = false;
			bool result;
			try
			{
				flag = string.IsNullOrEmpty(s);
				result = flag;
			}
			catch (Exception)
			{
				result = flag;
			}
			return result;
		}

		// Token: 0x06000146 RID: 326 RVA: 0x0000CBB4 File Offset: 0x0000ADB4
		public static void DeleteFetchDataRow(ref DataTable dt_Datatable, string FieldName, string Condition)
		{
			foreach (object obj in dt_Datatable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				if (dataRow[FieldName].ToString().Equals(Condition))
				{
					dataRow.Delete();
					break;
				}
			}
			dt_Datatable.AcceptChanges();
		}

		// Token: 0x06000147 RID: 327 RVA: 0x0000CC40 File Offset: 0x0000AE40
		public static bool IsDigit(object obj)
		{
			bool flag = false;
			bool result;
			try
			{
				Convert.ToDecimal(obj);
				flag = true;
				result = flag;
			}
			catch (Exception)
			{
				result = flag;
			}
			return result;
		}

		// Token: 0x06000148 RID: 328 RVA: 0x0000CC78 File Offset: 0x0000AE78
		public static bool ValiNumber(string str)
		{
			Regex regex = new Regex("^\\d*[0-9]?$");
			return regex.IsMatch(str);
		}

		// Token: 0x06000149 RID: 329 RVA: 0x0000CCA8 File Offset: 0x0000AEA8
		public static bool AllowDelete(SqlQuery q)
		{
			int recordCount = q.GetRecordCount();
			return recordCount <= 0;
		}

		// Token: 0x0600014A RID: 330 RVA: 0x0000CCD4 File Offset: 0x0000AED4
		public static DataGridViewTextBoxColumn createTextColumn(string psName, string psHeaderText, string psDataPropertyName, bool pbVisible, bool pbReadOnly)
		{
			return Utility.createTextColumn(psName, psHeaderText, psDataPropertyName, 0, pbVisible, pbReadOnly);
		}

		// Token: 0x0600014B RID: 331 RVA: 0x0000CCF4 File Offset: 0x0000AEF4
		public static DataGridViewTextBoxColumn createTextColumn(string psName, string psHeaderText, string psDataPropertyName, int piColumnWidth, bool pbVisible, bool pbReadOnly)
		{
			DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
			DataGridViewTextBoxColumn dataGridViewTextBoxColumn = dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn
			{
				Name = psName,
				HeaderText = psHeaderText,
				DataPropertyName = psDataPropertyName,
				Visible = pbVisible,
				ReadOnly = pbReadOnly
			};
			try
			{
				if (piColumnWidth != 0)
				{
					dataGridViewTextBoxColumn.Width = piColumnWidth;
				}
			}
			finally
			{
				if (dataGridViewTextBoxColumn2 != null)
				{
					((IDisposable)dataGridViewTextBoxColumn2).Dispose();
				}
			}
			return dataGridViewTextBoxColumn;
		}

		// Token: 0x0600014C RID: 332 RVA: 0x0000CD74 File Offset: 0x0000AF74
		public static DataGridViewTextBoxColumn createTextColumn(string psName, string psHeaderText, string psDataPropertyName, bool pbVisible, bool pbReadOnly, string hidden)
		{
			return Utility.createTextColumn(psName, psHeaderText, psDataPropertyName, 0, pbVisible, pbReadOnly, hidden);
		}

		// Token: 0x0600014D RID: 333 RVA: 0x0000CD94 File Offset: 0x0000AF94
		public static DataGridViewTextBoxColumn createTextColumn(string psName, string psHeaderText, string psDataPropertyName, int piColumnWidth, bool pbVisible, bool pbReadOnly, string hidden)
		{
			DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
			DataGridViewTextBoxColumn dataGridViewTextBoxColumn = dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn
			{
				Name = psName,
				HeaderText = psHeaderText,
				ToolTipText = hidden,
				DataPropertyName = psDataPropertyName,
				Visible = pbVisible,
				ReadOnly = pbReadOnly
			};
			try
			{
				if (piColumnWidth != 0)
				{
					dataGridViewTextBoxColumn.Width = piColumnWidth;
				}
			}
			finally
			{
				if (dataGridViewTextBoxColumn2 != null)
				{
					((IDisposable)dataGridViewTextBoxColumn2).Dispose();
				}
			}
			return dataGridViewTextBoxColumn;
		}

		// Token: 0x0600014E RID: 334 RVA: 0x0000CE20 File Offset: 0x0000B020
		public static DataGridViewCheckBoxColumn createCheckBoxColumn(string psName, string psHeaderText, string psDataPropertyName, bool pbVisible, bool pbReadOnly)
		{
			return Utility.createCheckBoxColumn(psName, psHeaderText, psDataPropertyName, 0, pbVisible, pbReadOnly);
		}

		// Token: 0x0600014F RID: 335 RVA: 0x0000CE40 File Offset: 0x0000B040
		public static DataGridViewCheckBoxColumn createCheckBoxColumn(string psName, string psHeaderText, string psDataPropertyName, int piColumnWidth, bool pbVisible, bool pbReadOnly)
		{
			DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn2;
			DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn = dataGridViewCheckBoxColumn2 = new DataGridViewCheckBoxColumn
			{
				Name = psName,
				HeaderText = psHeaderText,
				DataPropertyName = psDataPropertyName,
				Visible = pbVisible,
				ReadOnly = pbReadOnly
			};
			try
			{
				if (piColumnWidth != 0)
				{
					dataGridViewCheckBoxColumn.Width = piColumnWidth;
				}
			}
			finally
			{
				if (dataGridViewCheckBoxColumn2 != null)
				{
					((IDisposable)dataGridViewCheckBoxColumn2).Dispose();
				}
			}
			return dataGridViewCheckBoxColumn;
		}

		// Token: 0x06000150 RID: 336 RVA: 0x0000CEC0 File Offset: 0x0000B0C0
		public static string ReplaceStr(string mystring)
		{
			return mystring.Replace(Environment.NewLine, string.Empty);
		}

		// Token: 0x06000151 RID: 337 RVA: 0x0000CEE4 File Offset: 0x0000B0E4
		public static DataGridViewCheckBoxColumn createCheckBoxColumn(string psName, string psHeaderText, string psDataPropertyName, bool pbVisible, bool pbReadOnly, string hidden)
		{
			return Utility.createCheckBoxColumn(psName, psHeaderText, psDataPropertyName, 0, pbVisible, pbReadOnly, hidden);
		}

		// Token: 0x06000152 RID: 338 RVA: 0x0000CF04 File Offset: 0x0000B104
		public static string GenerateInt(SqlQuery q)
		{
			int num = q.ExecuteScalar<int>();
			return (num + 1).ToString();
		}

		// Token: 0x06000153 RID: 339 RVA: 0x0000CF28 File Offset: 0x0000B128
		public static DataGridViewCheckBoxColumn createCheckBoxColumn(string psName, string psHeaderText, string psDataPropertyName, int piColumnWidth, bool pbVisible, bool pbReadOnly, string hidden)
		{
			DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn2;
			DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn = dataGridViewCheckBoxColumn2 = new DataGridViewCheckBoxColumn
			{
				Name = psName,
				HeaderText = psHeaderText,
				ToolTipText = hidden,
				DataPropertyName = psDataPropertyName,
				Visible = pbVisible,
				ReadOnly = pbReadOnly
			};
			try
			{
				if (piColumnWidth != 0)
				{
					dataGridViewCheckBoxColumn.Width = piColumnWidth;
				}
			}
			finally
			{
				if (dataGridViewCheckBoxColumn2 != null)
				{
					((IDisposable)dataGridViewCheckBoxColumn2).Dispose();
				}
			}
			return dataGridViewCheckBoxColumn;
		}

		// Token: 0x06000154 RID: 340 RVA: 0x0000CFB4 File Offset: 0x0000B1B4
		public static string ReadXMLtoString(string FileName, string FieldName, string ChildName)
		{
			string text = null;
			try
			{
				if (File.Exists(FileName))
				{
					XmlDocument xmlDocument = new XmlDocument();
					xmlDocument.Load(FileName);
					XmlNodeList elementsByTagName = xmlDocument.GetElementsByTagName(FieldName);
					foreach (object obj in elementsByTagName)
					{
						XmlNode xmlNode = (XmlNode)obj;
						XmlElement xmlElement = (XmlElement)xmlNode;
						text = xmlElement.GetElementsByTagName(ChildName)[0].InnerText;
						text = text;
					}
				}
			}
			catch (Exception ex)
			{
				return null;
			}
			return text;
		}

		// Token: 0x06000155 RID: 341 RVA: 0x0000D084 File Offset: 0x0000B284
		public static int Config()
		{
			int result;
			try
			{
				result = Convert.ToInt32(Utility.ReadXMLtoString("LABLinkConfig.XML", "Config", "MUTISERVICETYPE"));
			}
			catch (Exception ex)
			{
				result = 0;
			}
			return result;
		}

		// Token: 0x06000156 RID: 342 RVA: 0x0000D0C8 File Offset: 0x0000B2C8
		public static int SysParamenterStatus()
		{
			int result;
			try
			{
				result = Convert.ToInt32(Utility.ReadXMLtoString("LABLinkConfig.XML", "Config", "CONNECTLAB"));
			}
			catch (Exception ex)
			{
				result = 0;
			}
			return result;
		}

		// Token: 0x06000157 RID: 343 RVA: 0x0000D10C File Offset: 0x0000B30C
		public static void CompareToCombox(ComboBox FillCombox, string Value, int ValueToCompare)
		{
			try
			{
				if (FillCombox.Items.Count > 0)
				{
					for (int i = 0; i < FillCombox.Items.Count; i++)
					{
						DataRowView dataRowView = (DataRowView)FillCombox.Items[i];
						if ((int)Convert.ToInt16(dataRowView[Value].ToString()) == ValueToCompare)
						{
							FillCombox.SelectedIndex = i;
							break;
						}
					}
				}
			}
			catch (Exception ex)
			{
				FillCombox.SelectedIndex = -1;
			}
		}

		// Token: 0x06000158 RID: 344 RVA: 0x0000D1A8 File Offset: 0x0000B3A8
		public static decimal TotalToDatatable(DataTable dataTable, string FieldName, string Filter)
		{
			decimal result = 0m;
			try
			{
				result = Utility.DecimaltoDbnull(dataTable.Compute("SUM(" + FieldName + ")", Filter), 0);
			}
			catch (Exception ex)
			{
			}
			return result;
		}

		// Token: 0x06000159 RID: 345 RVA: 0x0000D200 File Offset: 0x0000B400
		public static void CompareToCombox(ComboBox FillCombox, string Value, string ValueToCompare)
		{
			try
			{
				if (FillCombox.Items.Count > 0)
				{
					for (int i = 0; i < FillCombox.Items.Count; i++)
					{
						DataRowView dataRowView = (DataRowView)FillCombox.Items[i];
						if (dataRowView[Value].ToString().Equals(ValueToCompare))
						{
							FillCombox.SelectedIndex = i;
							break;
						}
					}
				}
			}
			catch (Exception ex)
			{
				FillCombox.SelectedIndex = -1;
			}
		}

		// Token: 0x0600015A RID: 346 RVA: 0x0000D29C File Offset: 0x0000B49C
		public static bool ValiFloat(string str)
		{
			Regex regex = new Regex("^\\d*[0-9](|,\\d*[0-9]|.\\d*[0-9])?$");
			return regex.IsMatch(str);
		}

		// Token: 0x0600015B RID: 347 RVA: 0x0000D2CB File Offset: 0x0000B4CB
		public static void SetMsgError(ErrorProvider errorProvider, Control objValidate, string messageError)
		{
			errorProvider.SetError(objValidate, messageError);
		}

		// Token: 0x0600015C RID: 348 RVA: 0x0000D2D7 File Offset: 0x0000B4D7
		public static void ResetMessageError(ErrorProvider errorProvider)
		{
			errorProvider.Clear();
		}

		// Token: 0x0600015D RID: 349 RVA: 0x0000D2E4 File Offset: 0x0000B4E4
		public static string ReplaceString(string yourString)
		{
			return yourString.Replace("\r\n", "\n").Replace("\r", "\n");
		}

		// Token: 0x0600015E RID: 350 RVA: 0x0000D318 File Offset: 0x0000B518
		public static string UnSignedCharacter(string s)
		{
			if (!string.IsNullOrEmpty(s.Trim()))
			{
				for (int i = 1; i <= s.Length; i++)
				{
					string text = Strings.Mid(s, i, 1);
					string text2 = text;
					switch (text2)
					{
					case "â":
					case "ă":
					case "ấ":
					case "ầ":
					case "ậ":
					case "ẫ":
					case "ẩ":
					case "ắ":
					case "ằ":
					case "ẵ":
					case "ẳ":
					case "ặ":
					case "á":
					case "à":
					case "ả":
					case "ã":
					case "ạ":
						s = s.Replace(text, "a");
						break;
					case "Â":
					case "Ă":
					case "Ấ":
					case "Ầ":
					case "Ậ":
					case "Ẫ":
					case "Ẩ":
					case "Ắ":
					case "Ằ":
					case "Ẵ":
					case "Ẳ":
					case "Ặ":
					case "Á":
					case "À":
					case "Ả":
					case "Ã":
					case "Ạ":
						s = s.Replace(text, "A");
						break;
					case "ó":
					case "ò":
					case "ỏ":
					case "õ":
					case "ọ":
					case "ô":
					case "ố":
					case "ồ":
					case "ổ":
					case "ỗ":
					case "ộ":
					case "ơ":
					case "ớ":
					case "ờ":
					case "ợ":
					case "ở":
					case "ỡ":
						s = s.Replace(text, "o");
						break;
					case "Ó":
					case "Ò":
					case "Ỏ":
					case "Õ":
					case "Ọ":
					case "Ô":
					case "Ố":
					case "Ồ":
					case "Ổ":
					case "Ỗ":
					case "Ộ":
					case "Ơ":
					case "Ớ":
					case "Ờ":
					case "Ợ":
					case "Ở":
					case "Ỡ":
						s = s.Replace(text, "O");
						break;
					case "ư":
					case "ứ":
					case "ừ":
					case "ự":
					case "ử":
					case "ữ":
					case "ù":
					case "ú":
					case "ủ":
					case "ũ":
					case "ụ":
						s = s.Replace(text, "u");
						break;
					case "Ư":
					case "Ứ":
					case "Ừ":
					case "Ự":
					case "Ử":
					case "Ữ":
					case "Ù":
					case "Ú":
					case "Ủ":
					case "Ũ":
					case "Ụ":
						s = s.Replace(text, "U");
						break;
					case "ê":
					case "ế":
					case "ề":
					case "ệ":
					case "ể":
					case "ễ":
					case "è":
					case "é":
					case "ẻ":
					case "ẽ":
					case "ẹ":
						s = s.Replace(text, "e");
						break;
					case "Ê":
					case "Ế":
					case "Ề":
					case "Ệ":
					case "Ể":
					case "Ễ":
					case "È":
					case "É":
					case "Ẻ":
					case "Ẽ":
					case "Ẹ":
						s = s.Replace(text, "E");
						break;
					case "í":
					case "ì":
					case "ị":
					case "ỉ":
					case "ĩ":
						s = s.Replace(text, "i");
						break;
					case "Í":
					case "Ì":
					case "Ỉ":
					case "Ĩ":
					case "Ị":
						s = s.Replace(text, "I");
						break;
					case "ý":
					case "ỳ":
					case "ỵ":
					case "ỷ":
					case "ỹ":
						s = s.Replace(text, "y");
						break;
					case "Ý":
					case "Ỳ":
					case "Ỵ":
					case "Ỷ":
					case "Ỹ":
						s = s.Replace(text, "Y");
						break;
					case "đ":
						s = s.Replace(text, "d");
						break;
					case "Đ":
						s = s.Replace(text, "D");
						break;
					}
				}
			}
			return s;
		}

		// Token: 0x0600015F RID: 351 RVA: 0x0000DD98 File Offset: 0x0000BF98
		public static byte GetPaymentType(string VoteName)
		{
			byte result = 0;
			if (VoteName != null)
			{
				if (!(VoteName == "REG"))
				{
					if (!(VoteName == "ASSIGN"))
					{
						if (!(VoteName == "DRUG"))
						{
							if (!(VoteName == "VT"))
							{
								if (VoteName == "BED")
								{
									result = 4;
								}
							}
							else
							{
								result = 5;
							}
						}
						else
						{
							result = 3;
						}
					}
					else
					{
						result = 2;
					}
				}
				else
				{
					result = 1;
				}
			}
			return result;
		}

		// Token: 0x06000160 RID: 352 RVA: 0x0000DE0C File Offset: 0x0000C00C
		public static DataTable LoadExcelDataIntoTable(string fileName, string SheetName)
		{
			DataTable dataTable = new DataTable();
			DataTable result;
			try
			{
				SheetName = SheetName.Replace("[", "").Replace("]", "").Replace("(", "").Replace(")", "").Replace("$", "");
				string connectionString = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + fileName + ";Extended Properties=Excel 8.0;";
				OleDbConnection oleDbConnection = new OleDbConnection(connectionString);
				oleDbConnection.Open();
				OleDbCommand selectCommand = new OleDbCommand("SELECT * FROM [" + SheetName + "$]", oleDbConnection);
				new OleDbDataAdapter
				{
					SelectCommand = selectCommand
				}.Fill(dataTable);
				dataTable.TableName = SheetName;
				result = dataTable;
			}
			catch (Exception ex)
			{
				result = null;
			}
			return result;
		}

		// Token: 0x02000029 RID: 41
		// (Invoke) Token: 0x06000165 RID: 357
		private delegate void SetControlPropertyDelegate(Control control, string propertyName, object propertyValue);

		// Token: 0x0200002A RID: 42
		// (Invoke) Token: 0x06000169 RID: 361
		private delegate object MethodInvoker(Control control, string methodName, object[] paramValues);

		// Token: 0x0200002B RID: 43
		// (Invoke) Token: 0x0600016D RID: 365
		private delegate object PropertyGetInvoker(Control control, string propertyName);

		// Token: 0x0200002C RID: 44
		// (Invoke) Token: 0x06000171 RID: 369
		private delegate void PropertySetInvoker(Control control, string propertyName, object value);

		// Token: 0x0200002D RID: 45
		public enum LoadingStatus
		{
			// Token: 0x040000BA RID: 186
			PreparingSearchCondition,
			// Token: 0x040000BB RID: 187
			RequestingData,
			// Token: 0x040000BC RID: 188
			PustDataIntoDataGrid,
			// Token: 0x040000BD RID: 189
			ProcessingDataBeforeUsing,
			// Token: 0x040000BE RID: 190
			PustDataIntoCrystalReport,
			// Token: 0x040000BF RID: 191
			WritetoFile
		}
	}
}
