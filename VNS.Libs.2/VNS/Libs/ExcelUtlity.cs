using System;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.Export;
using Microsoft.CSharp.RuntimeBinder;
using Microsoft.Office.Interop.Excel;
using NLog;
using NPOI.HPSF;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using VNS.Properties;

namespace VNS.Libs
{
	// Token: 0x0200002E RID: 46
	public class ExcelUtlity
	{
		// Token: 0x0600039C RID: 924 RVA: 0x0000881D File Offset: 0x00006A1D
		public ExcelUtlity()
		{
			this.log = LogManager.GetCurrentClassLogger();
		}

		// Token: 0x0600039D RID: 925 RVA: 0x0000884C File Offset: 0x00006A4C
		public bool WriteDataTableToExcel_SoTamTra(DataTable dataTable, string worksheetName, string saveAsLocation, string ReporType, string tenkhoa, string ngaylinh)
		{
			Utility.CreateFolder(saveAsLocation);
			bool result;
			try
			{
				Microsoft.Office.Interop.Excel.Application application = (Microsoft.Office.Interop.Excel.Application)Activator.CreateInstance(Type.GetTypeFromCLSID(new Guid("00024500-0000-0000-C000-000000000046")));
				application.Visible = false;
				application.DisplayAlerts = false;
				Microsoft.Office.Interop.Excel.Workbook workbook = application.Workbooks.Add(Type.Missing);
				if (ExcelUtlity.<WriteDataTableToExcel_SoTamTra>o__SiteContainer0.<>p__Site1 == null)
				{
					ExcelUtlity.<WriteDataTableToExcel_SoTamTra>o__SiteContainer0.<>p__Site1 = CallSite<Func<CallSite, object, Worksheet>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(Worksheet), typeof(ExcelUtlity)));
				}
				Worksheet worksheet = ExcelUtlity.<WriteDataTableToExcel_SoTamTra>o__SiteContainer0.<>p__Site1.Target(ExcelUtlity.<WriteDataTableToExcel_SoTamTra>o__SiteContainer0.<>p__Site1, workbook.ActiveSheet);
				worksheet.Name = worksheetName;
				worksheet.get_Range("C1", "T1").Merge(true);
				Range range = worksheet.get_Range("C1", "T1");
				range.Font.FontStyle = new System.Drawing.Font("Times New Roman", 20f, FontStyle.Bold);
				if (PropertyLib._DuocNoitruProperties != null)
				{
					range.Font.Size = PropertyLib._DuocNoitruProperties.TitleFont.Size;
					range.FormulaR1C1 = string.Format("{0}:{1}", PropertyLib._DuocNoitruProperties.tieudebaocao, ReporType);
				}
				else
				{
					range.Font.Size = 18;
					range.FormulaR1C1 = string.Format("{0}:{1}", "SỔ TỔNG HỢP THUỐC HÀNG NGÀY", ReporType);
				}
				range.HorizontalAlignment = 3;
				range.VerticalAlignment = System.Windows.Forms.VisualStyles.VerticalAlignment.Center;
				range.Font.Bold = true;
				worksheet.get_Range("C2", "T2").Merge(true);
				range = worksheet.get_Range("C2", "T2");
				range.Font.FontStyle = new System.Drawing.Font("Times New Roman", 14f, FontStyle.Bold);
				range.Font.Size = 14;
				range.FormulaR1C1 = string.Format("{0}:{1}", "Tên khoa", tenkhoa);
				range.HorizontalAlignment = 3;
				range.VerticalAlignment = System.Windows.Forms.VisualStyles.VerticalAlignment.Center;
				range.Font.Bold = true;
				worksheet.Cells[3, 2] = "Ngày lĩnh : " + ngaylinh;
				int num = 4;
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					num++;
					for (int i = 1; i <= dataTable.Columns.Count; i++)
					{
						if (num == 5)
						{
							bool flag = false;
							worksheet.Cells[num, i] = this.GetCapTion(dataTable.Columns[i - 1].ColumnName, ref flag);
							worksheet.Cells.Font.Color = ColorTranslator.ToOle(Color.Black);
							if (ExcelUtlity.<WriteDataTableToExcel_SoTamTra>o__SiteContainer0.<>p__Site2 == null)
							{
								ExcelUtlity.<WriteDataTableToExcel_SoTamTra>o__SiteContainer0.<>p__Site2 = CallSite<Func<CallSite, object, Range>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.Convert(CSharpBinderFlags.None, typeof(Range), typeof(ExcelUtlity)));
							}
							Func<CallSite, object, Range> target = ExcelUtlity.<WriteDataTableToExcel_SoTamTra>o__SiteContainer0.<>p__Site2.Target;
							CallSite <>p__Site = ExcelUtlity.<WriteDataTableToExcel_SoTamTra>o__SiteContainer0.<>p__Site2;
							if (ExcelUtlity.<WriteDataTableToExcel_SoTamTra>o__SiteContainer0.<>p__Site3 == null)
							{
								ExcelUtlity.<WriteDataTableToExcel_SoTamTra>o__SiteContainer0.<>p__Site3 = CallSite<Func<CallSite, object, object, object, object>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.GetIndex(CSharpBinderFlags.None, typeof(ExcelUtlity), new CSharpArgumentInfo[]
								{
									CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
									CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
									CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
								}));
							}
							Func<CallSite, object, object, object, object> target2 = ExcelUtlity.<WriteDataTableToExcel_SoTamTra>o__SiteContainer0.<>p__Site3.Target;
							CallSite <>p__Site2 = ExcelUtlity.<WriteDataTableToExcel_SoTamTra>o__SiteContainer0.<>p__Site3;
							if (ExcelUtlity.<WriteDataTableToExcel_SoTamTra>o__SiteContainer0.<>p__Site4 == null)
							{
								ExcelUtlity.<WriteDataTableToExcel_SoTamTra>o__SiteContainer0.<>p__Site4 = CallSite<Func<CallSite, object, object>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.GetMember(CSharpBinderFlags.ResultIndexed, "Range", typeof(ExcelUtlity), new CSharpArgumentInfo[]
								{
									CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
								}));
							}
							range = target(<>p__Site, target2(<>p__Site2, ExcelUtlity.<WriteDataTableToExcel_SoTamTra>o__SiteContainer0.<>p__Site4.Target(ExcelUtlity.<WriteDataTableToExcel_SoTamTra>o__SiteContainer0.<>p__Site4, worksheet), worksheet.Cells[num, i], worksheet.Cells[num, dataTable.Columns.Count]));
							range.Font.Bold = flag;
							if (PropertyLib._DuocNoitruProperties != null)
							{
								range.Font.Size = PropertyLib._DuocNoitruProperties.ContentFont.Size;
							}
							else
							{
								range.Font.Size = 8;
							}
							range.Orientation = ((i >= 8) ? 90 : 0);
							this.BorderCellRange(range);
						}
						worksheet.Cells[num + 1, i] = dataRow[i - 1].ToString();
						if (ExcelUtlity.<WriteDataTableToExcel_SoTamTra>o__SiteContainer0.<>p__Site5 == null)
						{
							ExcelUtlity.<WriteDataTableToExcel_SoTamTra>o__SiteContainer0.<>p__Site5 = CallSite<Func<CallSite, object, Range>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.Convert(CSharpBinderFlags.None, typeof(Range), typeof(ExcelUtlity)));
						}
						Func<CallSite, object, Range> target3 = ExcelUtlity.<WriteDataTableToExcel_SoTamTra>o__SiteContainer0.<>p__Site5.Target;
						CallSite <>p__Site3 = ExcelUtlity.<WriteDataTableToExcel_SoTamTra>o__SiteContainer0.<>p__Site5;
						if (ExcelUtlity.<WriteDataTableToExcel_SoTamTra>o__SiteContainer0.<>p__Site6 == null)
						{
							ExcelUtlity.<WriteDataTableToExcel_SoTamTra>o__SiteContainer0.<>p__Site6 = CallSite<Func<CallSite, object, object, object, object>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.GetIndex(CSharpBinderFlags.None, typeof(ExcelUtlity), new CSharpArgumentInfo[]
							{
								CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
								CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
								CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
							}));
						}
						Func<CallSite, object, object, object, object> target4 = ExcelUtlity.<WriteDataTableToExcel_SoTamTra>o__SiteContainer0.<>p__Site6.Target;
						CallSite <>p__Site4 = ExcelUtlity.<WriteDataTableToExcel_SoTamTra>o__SiteContainer0.<>p__Site6;
						if (ExcelUtlity.<WriteDataTableToExcel_SoTamTra>o__SiteContainer0.<>p__Site7 == null)
						{
							ExcelUtlity.<WriteDataTableToExcel_SoTamTra>o__SiteContainer0.<>p__Site7 = CallSite<Func<CallSite, object, object>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.GetMember(CSharpBinderFlags.ResultIndexed, "Range", typeof(ExcelUtlity), new CSharpArgumentInfo[]
							{
								CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
							}));
						}
						range = target3(<>p__Site3, target4(<>p__Site4, ExcelUtlity.<WriteDataTableToExcel_SoTamTra>o__SiteContainer0.<>p__Site7.Target(ExcelUtlity.<WriteDataTableToExcel_SoTamTra>o__SiteContainer0.<>p__Site7, worksheet), worksheet.Cells[num + 1, 1], worksheet.Cells[num + 1, dataTable.Columns.Count]));
						if (PropertyLib._DuocNoitruProperties != null)
						{
							range.Font.Size = PropertyLib._DuocNoitruProperties.ContentFont.Size;
						}
						else
						{
							range.Font.Size = 8;
						}
						this.BorderCellRange(range);
					}
				}
				if (ExcelUtlity.<WriteDataTableToExcel_SoTamTra>o__SiteContainer0.<>p__Site8 == null)
				{
					ExcelUtlity.<WriteDataTableToExcel_SoTamTra>o__SiteContainer0.<>p__Site8 = CallSite<Func<CallSite, object, Range>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.Convert(CSharpBinderFlags.None, typeof(Range), typeof(ExcelUtlity)));
				}
				Func<CallSite, object, Range> target5 = ExcelUtlity.<WriteDataTableToExcel_SoTamTra>o__SiteContainer0.<>p__Site8.Target;
				CallSite <>p__Site5 = ExcelUtlity.<WriteDataTableToExcel_SoTamTra>o__SiteContainer0.<>p__Site8;
				if (ExcelUtlity.<WriteDataTableToExcel_SoTamTra>o__SiteContainer0.<>p__Site9 == null)
				{
					ExcelUtlity.<WriteDataTableToExcel_SoTamTra>o__SiteContainer0.<>p__Site9 = CallSite<Func<CallSite, object, object, object, object>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.GetIndex(CSharpBinderFlags.None, typeof(ExcelUtlity), new CSharpArgumentInfo[]
					{
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
					}));
				}
				Func<CallSite, object, object, object, object> target6 = ExcelUtlity.<WriteDataTableToExcel_SoTamTra>o__SiteContainer0.<>p__Site9.Target;
				CallSite <>p__Site6 = ExcelUtlity.<WriteDataTableToExcel_SoTamTra>o__SiteContainer0.<>p__Site9;
				if (ExcelUtlity.<WriteDataTableToExcel_SoTamTra>o__SiteContainer0.<>p__Sitea == null)
				{
					ExcelUtlity.<WriteDataTableToExcel_SoTamTra>o__SiteContainer0.<>p__Sitea = CallSite<Func<CallSite, object, object>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.GetMember(CSharpBinderFlags.ResultIndexed, "Range", typeof(ExcelUtlity), new CSharpArgumentInfo[]
					{
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
					}));
				}
				range = target5(<>p__Site5, target6(<>p__Site6, ExcelUtlity.<WriteDataTableToExcel_SoTamTra>o__SiteContainer0.<>p__Sitea.Target(ExcelUtlity.<WriteDataTableToExcel_SoTamTra>o__SiteContainer0.<>p__Sitea, worksheet), worksheet.Cells[6, 1], worksheet.Cells[6, dataTable.Columns.Count]));
				range.EntireColumn.AutoFit();
				this.BorderCellRange(range);
				if (File.Exists(saveAsLocation))
				{
					File.Delete(saveAsLocation);
				}
				workbook.SaveAs(saveAsLocation, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, XlSaveAsAccessMode.xlNoChange, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value);
				if (PropertyLib._DuocNoitruProperties.isInThangMayin)
				{
					this.PrintMyExcelFile(saveAsLocation);
				}
				else
				{
					Process.Start(saveAsLocation);
				}
				workbook.Close(Missing.Value, Missing.Value, Missing.Value);
				application.Application.Quit();
				GC.Collect();
				GC.WaitForPendingFinalizers();
				Marshal.FinalReleaseComObject(worksheet);
				Marshal.FinalReleaseComObject(workbook);
				application.Quit();
				Marshal.FinalReleaseComObject(application);
				result = true;
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
				result = false;
			}
			finally
			{
				GC.Collect();
				Worksheet worksheet = null;
				Microsoft.Office.Interop.Excel.Workbook workbook = null;
			}
			return result;
		}

		// Token: 0x0600039E RID: 926 RVA: 0x00009170 File Offset: 0x00007370
		private void setvalue(Worksheet excelSheet, Range excelCellrange, string vitri, string value)
		{
			excelSheet.get_Range(vitri, Missing.Value).Merge(true);
			excelCellrange = excelSheet.get_Range(vitri, Missing.Value);
			excelCellrange.Font.FontStyle = new System.Drawing.Font("Times New Roman", 11f, FontStyle.Bold);
			excelCellrange.Font.Size = 11;
			excelCellrange.FormulaR1C1 = value;
			excelCellrange.HorizontalAlignment = 3;
			excelCellrange.VerticalAlignment = System.Windows.Forms.VisualStyles.VerticalAlignment.Center;
			excelCellrange.Font.Bold = true;
		}

		// Token: 0x0600039F RID: 927 RVA: 0x00009208 File Offset: 0x00007408
		private void PrintMyExcelFile(string sFileName)
		{
			Microsoft.Office.Interop.Excel.Application application = (Microsoft.Office.Interop.Excel.Application)Activator.CreateInstance(Type.GetTypeFromCLSID(new Guid("00024500-0000-0000-C000-000000000046")));
			Microsoft.Office.Interop.Excel.Workbook workbook = application.Workbooks.Open(sFileName, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing);
			if (ExcelUtlity.<PrintMyExcelFile>o__SiteContainerb.<>p__Sitec == null)
			{
				ExcelUtlity.<PrintMyExcelFile>o__SiteContainerb.<>p__Sitec = CallSite<Func<CallSite, object, Worksheet>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(Worksheet), typeof(ExcelUtlity)));
			}
			Worksheet worksheet = ExcelUtlity.<PrintMyExcelFile>o__SiteContainerb.<>p__Sitec.Target(ExcelUtlity.<PrintMyExcelFile>o__SiteContainerb.<>p__Sitec, workbook.Worksheets[1]);
			PageSetup pageSetup = worksheet.PageSetup;
			pageSetup.PaperSize = XlPaperSize.xlPaperA4;
			pageSetup.Orientation = XlPageOrientation.xlLandscape;
			pageSetup.FitToPagesWide = 1;
			pageSetup.FitToPagesTall = 1;
			pageSetup.LeftMargin = application.InchesToPoints(0.7);
			pageSetup.RightMargin = application.InchesToPoints(0.7);
			pageSetup.TopMargin = application.InchesToPoints(0.75);
			pageSetup.BottomMargin = application.InchesToPoints(0.75);
			pageSetup.HeaderMargin = application.InchesToPoints(0.3);
			pageSetup.FooterMargin = application.InchesToPoints(0.3);
			object value = Missing.Value;
			worksheet.PrintOut(Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing);
			GC.Collect();
			GC.WaitForPendingFinalizers();
			Marshal.FinalReleaseComObject(worksheet);
			workbook.Close(false, Type.Missing, Type.Missing);
			Marshal.FinalReleaseComObject(workbook);
			application.Quit();
			Marshal.FinalReleaseComObject(application);
		}

		// Token: 0x060003A0 RID: 928 RVA: 0x00009404 File Offset: 0x00007604
		public void ExportToExcel(DataTable dt, string saveAsLocation)
		{
			Microsoft.Office.Interop.Excel.Application application = (Microsoft.Office.Interop.Excel.Application)Activator.CreateInstance(Type.GetTypeFromCLSID(new Guid("00024500-0000-0000-C000-000000000046")));
			application.Visible = false;
			application.DisplayAlerts = false;
			Microsoft.Office.Interop.Excel.Workbook workbook = application.Workbooks.Add(Type.Missing);
			if (ExcelUtlity.<ExportToExcel>o__SiteContainerd.<>p__Sitee == null)
			{
				ExcelUtlity.<ExportToExcel>o__SiteContainerd.<>p__Sitee = CallSite<Func<CallSite, object, Worksheet>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(Worksheet), typeof(ExcelUtlity)));
			}
			Worksheet worksheet = ExcelUtlity.<ExportToExcel>o__SiteContainerd.<>p__Sitee.Target(ExcelUtlity.<ExportToExcel>o__SiteContainerd.<>p__Sitee, workbook.ActiveSheet);
			worksheet.Name = "Sheet1";
			object[,] array = new object[dt.Rows.Count + 1, dt.Columns.Count];
			this.log.Trace("chay de tao ten cot");
			for (int i = 0; i < dt.Columns.Count; i++)
			{
				array[0, i] = dt.Columns[i].ColumnName;
			}
			for (int i = 0; i < dt.Columns.Count; i++)
			{
				for (int j = 0; j < dt.Rows.Count; j++)
				{
					object obj = dt.Rows[j].ItemArray[i];
					array[j + 1, i] = obj;
				}
			}
			string cell = string.Format("A1:{0}{1}", this.LastCoulmLetter(dt.Columns.Count), dt.Rows.Count + 1);
			worksheet.get_Range(cell, Type.Missing).Value2 = array;
			workbook.SaveAs(saveAsLocation, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, XlSaveAsAccessMode.xlNoChange, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value);
			workbook.Close(Missing.Value, Missing.Value, Missing.Value);
			application.Quit();
		}

		// Token: 0x060003A1 RID: 929 RVA: 0x00009614 File Offset: 0x00007814
		public string LastCoulmLetter(int coulmnCount)
		{
			string str = string.Empty;
			string text = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
			int length = text.Length;
			if (coulmnCount > length)
			{
				str = text.Substring((coulmnCount - 1) / length - 1, 1);
			}
			return str + text.Substring((coulmnCount - 1) % length, 1);
		}

		// Token: 0x060003A2 RID: 930 RVA: 0x0000966C File Offset: 0x0000786C
		private string GetCapTion(string colName, ref bool isBold)
		{
			string result;
			switch (colName)
			{
			case "ten_benhnhan":
				isBold = true;
				return "Họ và tên BN";
			case "Tuoi":
				result = "Tuổi";
				isBold = true;
				return result;
			case "ten_doituong_kcb":
				result = "Đối tượng";
				isBold = true;
				return result;
			case "ten_giuong":
				result = "Giường";
				isBold = true;
				return result;
			case "ten_buong":
				result = "Buồng";
				isBold = true;
				return result;
			case "ten_khoanoitru":
				result = "Khoa nội trú";
				isBold = true;
				return result;
			}
			result = colName;
			isBold = false;
			return result;
		}

		// Token: 0x060003A3 RID: 931 RVA: 0x00009768 File Offset: 0x00007968
		private void BorderCellRange(Range excelCellrange)
		{
			Borders borders = excelCellrange.Borders;
			borders.LineStyle = XlLineStyle.xlContinuous;
			borders[XlBordersIndex.xlEdgeLeft].LineStyle = XlLineStyle.xlContinuous;
			borders[XlBordersIndex.xlEdgeTop].LineStyle = XlLineStyle.xlContinuous;
			borders[XlBordersIndex.xlEdgeBottom].LineStyle = XlLineStyle.xlContinuous;
			borders[XlBordersIndex.xlEdgeRight].LineStyle = XlLineStyle.xlContinuous;
		}

		// Token: 0x060003A4 RID: 932 RVA: 0x000097D8 File Offset: 0x000079D8
		public void FormattingExcelCells(Range range, string HTMLcolorCode, Color fontColor, bool IsFontbool)
		{
			range.Interior.Color = ColorTranslator.FromHtml(HTMLcolorCode);
			range.Font.Color = ColorTranslator.ToOle(fontColor);
			if (IsFontbool)
			{
				range.Font.Bold = IsFontbool;
			}
		}

		// Token: 0x060003A5 RID: 933 RVA: 0x00009834 File Offset: 0x00007A34
		private static void WriteToFile(string fileName)
		{
			FileStream fileStream = new FileStream(fileName, FileMode.Create);
			ExcelUtlity.hssfworkbook.Write(fileStream);
			fileStream.Close();
		}

		// Token: 0x060003A6 RID: 934 RVA: 0x00009860 File Offset: 0x00007A60
		private static void InitializeWorkbook()
		{
			ExcelUtlity.hssfworkbook = new HSSFWorkbook();
			DocumentSummaryInformation documentSummaryInformation = PropertySetFactory.CreateDocumentSummaryInformation();
			documentSummaryInformation.Company = globalVariables.Branch_Name;
			ExcelUtlity.hssfworkbook.DocumentSummaryInformation = documentSummaryInformation;
			SummaryInformation summaryInformation = PropertySetFactory.CreateSummaryInformation();
			summaryInformation.Subject = "bhyt";
			ExcelUtlity.hssfworkbook.SummaryInformation = summaryInformation;
		}

		// Token: 0x060003A7 RID: 935 RVA: 0x000098B4 File Offset: 0x00007AB4
		public static void ExportGridEx(GridEX gridEx)
		{
			Stream stream = null;
			try
			{
				SaveFileDialog saveFileDialog = new SaveFileDialog
				{
					Filter = "Excel File (*.xml)|*.xml"
				};
				if (saveFileDialog.ShowDialog() == DialogResult.OK)
				{
					stream = new FileStream(saveFileDialog.FileName, FileMode.Create);
					new GridEXExporter
					{
						IncludeExcelProcessingInstruction = true,
						IncludeFormatStyle = true,
						IncludeHeaders = true,
						GridEX = gridEx
					}.Export(stream);
					Utility.ShowMsg("Xuất dữ liệu thành công");
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
			finally
			{
				if (stream != null)
				{
					stream.Flush();
					stream.Close();
					stream.Dispose();
				}
			}
		}

		// Token: 0x060003A8 RID: 936 RVA: 0x00009990 File Offset: 0x00007B90
		public static void ExportToExcel_HSS(DataTable m_dtExportExcel, string filesave)
		{
			ExcelUtlity.InitializeWorkbook();
			try
			{
				Sheet sheet = ExcelUtlity.hssfworkbook.CreateSheet("Sheet1");
				int num = 0;
				int num2 = 0;
				Row row = sheet.CreateRow(num);
				for (int i = 0; i < m_dtExportExcel.Columns.Count; i++)
				{
					Cell cell = row.CreateCell(i);
					string cellValue = m_dtExportExcel.Columns[i].ToString();
					cell.SetCellValue(cellValue);
				}
				num++;
				foreach (object obj in m_dtExportExcel.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					row = sheet.CreateRow(num);
					foreach (object obj2 in m_dtExportExcel.Columns)
					{
						DataColumn column = (DataColumn)obj2;
						Cell cell = row.CreateCell(num2);
						string cellValue2 = Utility.sDbnull(dataRow[column]);
						sheet.GetRow(num).GetCell(num2).SetCellValue(cellValue2);
						num2++;
					}
					num2 = 0;
					num++;
				}
				ExcelUtlity.WriteToFile(filesave);
			}
			catch (Exception ex)
			{
				MessageBox.Show("error: " + ex.Message);
			}
		}

		// Token: 0x040001DA RID: 474
		private string sStartCell = "C";

		// Token: 0x040001DB RID: 475
		private string sEndCell = "T";

		// Token: 0x040001DC RID: 476
		private readonly Logger log;

		// Token: 0x040001DD RID: 477
		private static HSSFWorkbook hssfworkbook;

		// Token: 0x020000A7 RID: 167
		[CompilerGenerated]
		private static class <WriteDataTableToExcel_SoTamTra>o__SiteContainer0
		{
			// Token: 0x040004EC RID: 1260
			public static CallSite<Func<CallSite, object, Worksheet>> <>p__Site1;

			// Token: 0x040004ED RID: 1261
			public static CallSite<Func<CallSite, object, Range>> <>p__Site2;

			// Token: 0x040004EE RID: 1262
			public static CallSite<Func<CallSite, object, object, object, object>> <>p__Site3;

			// Token: 0x040004EF RID: 1263
			public static CallSite<Func<CallSite, object, object>> <>p__Site4;

			// Token: 0x040004F0 RID: 1264
			public static CallSite<Func<CallSite, object, Range>> <>p__Site5;

			// Token: 0x040004F1 RID: 1265
			public static CallSite<Func<CallSite, object, object, object, object>> <>p__Site6;

			// Token: 0x040004F2 RID: 1266
			public static CallSite<Func<CallSite, object, object>> <>p__Site7;

			// Token: 0x040004F3 RID: 1267
			public static CallSite<Func<CallSite, object, Range>> <>p__Site8;

			// Token: 0x040004F4 RID: 1268
			public static CallSite<Func<CallSite, object, object, object, object>> <>p__Site9;

			// Token: 0x040004F5 RID: 1269
			public static CallSite<Func<CallSite, object, object>> <>p__Sitea;
		}

		// Token: 0x020000B0 RID: 176
		[CompilerGenerated]
		private static class <PrintMyExcelFile>o__SiteContainerb
		{
			// Token: 0x040004FA RID: 1274
			public static CallSite<Func<CallSite, object, Worksheet>> <>p__Sitec;
		}

		// Token: 0x020000B5 RID: 181
		[CompilerGenerated]
		private static class <ExportToExcel>o__SiteContainerd
		{
			// Token: 0x04000529 RID: 1321
			public static CallSite<Func<CallSite, object, Worksheet>> <>p__Sitee;
		}
	}
}
