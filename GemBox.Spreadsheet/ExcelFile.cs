using System;
using System.Collections;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading;
using System.Xml;

namespace GemBox.Spreadsheet
{
	// Token: 0x02000142 RID: 322
	public sealed class ExcelFile
	{
		// Token: 0x14000002 RID: 2
		// (add) Token: 0x06000A82 RID: 2690 RVA: 0x00041BE8 File Offset: 0x00040BE8
		// (remove) Token: 0x06000A83 RID: 2691 RVA: 0x00041C20 File Offset: 0x00040C20
		public event LimitEventHandler LimitNear
		{
			add
			{
				LimitEventHandler limitEventHandler = this.ai;
				LimitEventHandler limitEventHandler2;
				do
				{
					limitEventHandler2 = limitEventHandler;
					LimitEventHandler value2 = (LimitEventHandler)Delegate.Combine(limitEventHandler2, value);
					limitEventHandler = Interlocked.CompareExchange<LimitEventHandler>(ref this.ai, value2, limitEventHandler2);
				}
				while (limitEventHandler != limitEventHandler2);
			}
			remove
			{
				LimitEventHandler limitEventHandler = this.ai;
				LimitEventHandler limitEventHandler2;
				do
				{
					limitEventHandler2 = limitEventHandler;
					LimitEventHandler value2 = (LimitEventHandler)Delegate.Remove(limitEventHandler2, value);
					limitEventHandler = Interlocked.CompareExchange<LimitEventHandler>(ref this.ai, value2, limitEventHandler2);
				}
				while (limitEventHandler != limitEventHandler2);
			}
		}

		// Token: 0x14000003 RID: 3
		// (add) Token: 0x06000A84 RID: 2692 RVA: 0x00041C58 File Offset: 0x00040C58
		// (remove) Token: 0x06000A85 RID: 2693 RVA: 0x00041C90 File Offset: 0x00040C90
		public event LimitEventHandler LimitReached
		{
			add
			{
				LimitEventHandler limitEventHandler = this.aj;
				LimitEventHandler limitEventHandler2;
				do
				{
					limitEventHandler2 = limitEventHandler;
					LimitEventHandler value2 = (LimitEventHandler)Delegate.Combine(limitEventHandler2, value);
					limitEventHandler = Interlocked.CompareExchange<LimitEventHandler>(ref this.aj, value2, limitEventHandler2);
				}
				while (limitEventHandler != limitEventHandler2);
			}
			remove
			{
				LimitEventHandler limitEventHandler = this.aj;
				LimitEventHandler limitEventHandler2;
				do
				{
					limitEventHandler2 = limitEventHandler;
					LimitEventHandler value2 = (LimitEventHandler)Delegate.Remove(limitEventHandler2, value);
					limitEventHandler = Interlocked.CompareExchange<LimitEventHandler>(ref this.aj, value2, limitEventHandler2);
				}
				while (limitEventHandler != limitEventHandler2);
			}
		}

		// Token: 0x14000004 RID: 4
		// (add) Token: 0x06000A86 RID: 2694 RVA: 0x00041CC8 File Offset: 0x00040CC8
		// (remove) Token: 0x06000A87 RID: 2695 RVA: 0x00041D00 File Offset: 0x00040D00
		public event IoWarningEventHandler IoWarning
		{
			add
			{
				IoWarningEventHandler ioWarningEventHandler = this.ak;
				IoWarningEventHandler ioWarningEventHandler2;
				do
				{
					ioWarningEventHandler2 = ioWarningEventHandler;
					IoWarningEventHandler value2 = (IoWarningEventHandler)Delegate.Combine(ioWarningEventHandler2, value);
					ioWarningEventHandler = Interlocked.CompareExchange<IoWarningEventHandler>(ref this.ak, value2, ioWarningEventHandler2);
				}
				while (ioWarningEventHandler != ioWarningEventHandler2);
			}
			remove
			{
				IoWarningEventHandler ioWarningEventHandler = this.ak;
				IoWarningEventHandler ioWarningEventHandler2;
				do
				{
					ioWarningEventHandler2 = ioWarningEventHandler;
					IoWarningEventHandler value2 = (IoWarningEventHandler)Delegate.Remove(ioWarningEventHandler2, value);
					ioWarningEventHandler = Interlocked.CompareExchange<IoWarningEventHandler>(ref this.ak, value2, ioWarningEventHandler2);
				}
				while (ioWarningEventHandler != ioWarningEventHandler2);
			}
		}

		// Token: 0x06000A88 RID: 2696 RVA: 0x00041D38 File Offset: 0x00040D38
		public ExcelFile()
		{
			this.b();
		}

		// Token: 0x06000A89 RID: 2697 RVA: 0x00041DC4 File Offset: 0x00040DC4
		private void b()
		{
			SpreadsheetInfo.a(this);
			this.k = new ExcelWorksheetCollection(this);
			this.l = new be(this, ExcelFile.a(this.o));
			this.h = new DefinedNameCollection();
		}

		// Token: 0x06000A8A RID: 2698 RVA: 0x00041DFC File Offset: 0x00040DFC
		private void a()
		{
			this.k = new ExcelWorksheetCollection(this);
			this.j = null;
			this.l = new be(this, ExcelFile.a(this.o));
			this.n = false;
			this.t = null;
			this.u = null;
			this.v = null;
			this.w = null;
			this.p = false;
			this.ab = new fp(new fn());
			this.ClosePreservedXlsx();
			this.h = new DefinedNameCollection();
			this.ag.BuiltIn.Clear();
			this.ag.Custom.Clear();
		}

		// Token: 0x06000A8B RID: 2699 RVA: 0x00041E9E File Offset: 0x00040E9E
		public void ClosePreservedXlsx()
		{
			if (this.ah != null)
			{
				this.ah.Close();
				this.ah = null;
			}
		}

		// Token: 0x06000A8C RID: 2700 RVA: 0x00041EBC File Offset: 0x00040EBC
		public void SaveXls(string fileName)
		{
			bd a_ = new bd(this, fileName);
			using (FileStream fileStream = new FileStream(fileName, FileMode.Create))
			{
				this.a(fileStream, a_, fileName);
			}
		}

		// Token: 0x06000A8D RID: 2701 RVA: 0x00041F00 File Offset: 0x00040F00
		public void SaveXls(Stream stream)
		{
			bd a_ = new bd(this, "Stream");
			this.a(stream, a_, "Stream");
		}

		// Token: 0x06000A8E RID: 2702 RVA: 0x00041F28 File Offset: 0x00040F28
		private void a(Stream A_0, bd A_1, string A_2)
		{
			ExcelWorksheet excelWorksheet = this.a(A_2, IoOperation.XlsxWriting);
			r r = new r(this.DocumentProperties);
			byte[] array = r.e();
			byte[] array2 = r.f();
			bx a_ = A_1.e();
			using (fr fr = new fr())
			{
				bq bq = fr.e();
				bq.a("Workbook", bd.b(a_));
				if (this.t != null)
				{
					bq.a("Ctls", this.t.Length, new aj(this.a));
				}
				if (this.u != null)
				{
					bq.a("\u0001CompObj", this.u.Length, new aj(this.a));
				}
				if (array != null)
				{
					bq.a("\u0005SummaryInformation", array);
				}
				if (array2 != null)
				{
					bq.a("\u0005DocumentSummaryInformation", array2);
				}
				if (this.v != null)
				{
					bq.d("_VBA_PROJECT_CUR").a(this.v, true);
				}
				fr.a(A_0);
			}
			if (excelWorksheet != null)
			{
				excelWorksheet.Delete();
			}
		}

		// Token: 0x06000A8F RID: 2703 RVA: 0x00042048 File Offset: 0x00041048
		private byte[] a(b3 A_0)
		{
			string text;
			if ((text = A_0.e()) != null)
			{
				if (text == "Ctls")
				{
					return this.t;
				}
				if (text == "\u0001CompObj")
				{
					return this.u;
				}
			}
			throw new Exception("Internal: Bad call to GetStreamData.");
		}

		// Token: 0x06000A90 RID: 2704 RVA: 0x00042093 File Offset: 0x00041093
		public void SaveCsv(Stream stream, CsvType csvType)
		{
			this.SaveCsv(stream, ExcelFile.i[(int)csvType]);
		}

		// Token: 0x06000A91 RID: 2705 RVA: 0x000420A4 File Offset: 0x000410A4
		public void SaveCsv(Stream stream, char separator)
		{
			StreamWriter a_ = new StreamWriter(stream);
			this.a(a_, separator, "Stream");
		}

		// Token: 0x06000A92 RID: 2706 RVA: 0x000420C5 File Offset: 0x000410C5
		public void SaveCsv(TextWriter tw, CsvType csvType)
		{
			this.SaveCsv(tw, ExcelFile.i[(int)csvType]);
		}

		// Token: 0x06000A93 RID: 2707 RVA: 0x000420D5 File Offset: 0x000410D5
		public void SaveCsv(TextWriter tw, char separator)
		{
			this.a(tw, separator, "StreamWriter");
		}

		// Token: 0x06000A94 RID: 2708 RVA: 0x000420E4 File Offset: 0x000410E4
		public void SaveCsv(string fileName, CsvType csvType)
		{
			this.SaveCsv(fileName, ExcelFile.i[(int)csvType]);
		}

		// Token: 0x06000A95 RID: 2709 RVA: 0x000420F4 File Offset: 0x000410F4
		public void SaveCsv(string fileName, char separator)
		{
			using (StreamWriter streamWriter = new StreamWriter(fileName))
			{
				this.a(streamWriter, separator, fileName);
			}
		}

		// Token: 0x06000A96 RID: 2710 RVA: 0x00042130 File Offset: 0x00041130
		private void a(TextWriter A_0, char A_1, string A_2)
		{
			char[] anyOf = new char[]
			{
				A_1,
				'"',
				'\n'
			};
			ExcelWorksheet activeWorksheet = this.Worksheets.ActiveWorksheet;
			int num = -1;
			int num2 = -1;
			int num3 = 0;
			for (int i = 0; i < 2; i++)
			{
				if (i == 0)
				{
					num3 = activeWorksheet.Rows.Count;
				}
				else
				{
					num3 = num + 1;
				}
				int j = 0;
				while (j < num3)
				{
					int num4;
					if (i == 0)
					{
						num4 = activeWorksheet.Rows[j].AllocatedCells.Count;
						goto IL_8F;
					}
					num4 = num2 + 1;
					if (j < this.y - this.z)
					{
						goto IL_8F;
					}
					IL_1B2:
					j++;
					continue;
					IL_8F:
					for (int k = 0; k < num4; k++)
					{
						ExcelCell excelCell = activeWorksheet.Cells[j, k];
						object value = excelCell.Value;
						if (value != null && !(value is DBNull))
						{
							CellRange mergedRange = excelCell.MergedRange;
							if (mergedRange == null || (mergedRange.FirstRowIndex == j && mergedRange.FirstColumnIndex == k))
							{
								if (i == 0)
								{
									if (k > num2)
									{
										num2 = k;
									}
								}
								else
								{
									string text;
									if (value is double)
									{
										text = ((double)value).ToString("G17");
									}
									else
									{
										text = value.ToString();
									}
									if (this.r || text.IndexOfAny(anyOf) != -1)
									{
										StringBuilder stringBuilder = new StringBuilder(text);
										stringBuilder.Replace("\"", "\"\"");
										text = '"' + stringBuilder.ToString() + '"';
									}
									A_0.Write(text);
								}
							}
						}
						if (i == 1 && k + 1 < num4)
						{
							A_0.Write(A_1);
						}
					}
					if (i != 0)
					{
						A_0.WriteLine();
						goto IL_1B2;
					}
					if (j > num)
					{
						num = j;
						goto IL_1B2;
					}
					goto IL_1B2;
				}
			}
			if (num3 > this.y - this.z)
			{
				this.b(A_2, IoOperation.CsvWriting, num3, 1, false);
			}
			else if (num3 > (this.y - this.z) * 4 / 5)
			{
				this.a(A_2, IoOperation.CsvWriting, num3, 1, false);
			}
			A_0.Flush();
		}

		// Token: 0x06000A97 RID: 2711 RVA: 0x00042354 File Offset: 0x00041354
		private static void a(bx A_0, string A_1, string A_2)
		{
			StreamWriter streamWriter = new StreamWriter(A_1);
			if (A_2 != null)
			{
				streamWriter.WriteLine("<!-- FileName: {0} -->", A_2);
			}
			streamWriter.WriteLine("<ExcelFile>");
			string text = null;
			int num = 0;
			using (IEnumerator enumerator = A_0.b())
			{
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					en en = (en)obj;
					if (en.h() == text)
					{
						num++;
					}
					else
					{
						num = 0;
						text = en.h();
					}
					streamWriter.WriteLine(en.k(num));
				}
			}
			streamWriter.Write("</ExcelFile>");
			streamWriter.Close();
		}

		// Token: 0x06000A98 RID: 2712 RVA: 0x00042408 File Offset: 0x00041408
		public void SaveXlsx(string fileName)
		{
			this.SaveXlsx(fileName, null);
		}

		// Token: 0x06000A99 RID: 2713 RVA: 0x00042412 File Offset: 0x00041412
		public void SaveXlsx(Stream stream)
		{
			this.SaveXlsx(stream, null);
		}

		// Token: 0x06000A9A RID: 2714 RVA: 0x0004241C File Offset: 0x0004141C
		public void SaveXlsx(string fileName, XlsxSaveOptions options)
		{
			using (Stream stream = new FileStream(fileName, FileMode.Create))
			{
				using (b0 b = new ee(stream, FileAccess.Write))
				{
					this.a(b, fileName, options);
				}
			}
		}

		// Token: 0x06000A9B RID: 2715 RVA: 0x00042478 File Offset: 0x00041478
		public void SaveXlsx(Stream stream, XlsxSaveOptions options)
		{
			using (b0 b = new ee(stream, FileAccess.Write))
			{
				this.a(b, "Stream", options);
			}
		}

		// Token: 0x06000A9C RID: 2716 RVA: 0x000424B8 File Offset: 0x000414B8
		public void SaveOds(string fileName)
		{
			using (Stream stream = new FileStream(fileName, FileMode.Create))
			{
				this.a(fileName, stream);
			}
		}

		// Token: 0x06000A9D RID: 2717 RVA: 0x000424F4 File Offset: 0x000414F4
		public void SaveOds(Stream stream)
		{
			this.a("Stream", stream);
		}

		// Token: 0x06000A9E RID: 2718 RVA: 0x00042504 File Offset: 0x00041504
		private void a(string A_0, Stream A_1)
		{
			using (b0 b = new ce(A_1, FileAccess.Write))
			{
				this.a(b, A_0);
			}
		}

		// Token: 0x06000A9F RID: 2719 RVA: 0x00042540 File Offset: 0x00041540
		public void SaveOdsToDirectory(string path)
		{
			using (b0 b = new ai(path, FileAccess.Write, new q()))
			{
				this.a(b, path);
			}
		}

		// Token: 0x06000AA0 RID: 2720 RVA: 0x00042580 File Offset: 0x00041580
		private void a(b0 A_0, string A_1)
		{
			ExcelWorksheet excelWorksheet = this.a(A_1, IoOperation.OdsWriting);
			using (a3 a = new a3(A_0, this))
			{
				a.a();
			}
			if (excelWorksheet != null)
			{
				excelWorksheet.Delete();
			}
		}

		// Token: 0x06000AA1 RID: 2721 RVA: 0x000425CC File Offset: 0x000415CC
		public void SaveXlsxToDirectory(string path)
		{
			this.SaveXlsxToDirectory(path, null);
		}

		// Token: 0x06000AA2 RID: 2722 RVA: 0x000425D8 File Offset: 0x000415D8
		public void SaveXlsxToDirectory(string path, XlsxSaveOptions options)
		{
			using (b0 b = new ai(path, FileAccess.Write, new fn()))
			{
				this.a(b, path, options);
			}
		}

		// Token: 0x06000AA3 RID: 2723 RVA: 0x00042618 File Offset: 0x00041618
		private void a(b0 A_0, string A_1, XlsxSaveOptions A_2)
		{
			ExcelWorksheet excelWorksheet = this.a(A_1, IoOperation.XlsxWriting);
			eu eu = new o(A_0, this, XlsxSaveOptions.a(A_2, A_1));
			eu.a();
			if (excelWorksheet != null)
			{
				excelWorksheet.Delete();
			}
		}

		// Token: 0x06000AA4 RID: 2724 RVA: 0x0004264C File Offset: 0x0004164C
		public void LoadXlsx(string fileName, XlsxOptions xlsxOptions)
		{
			Stream stream = new FileStream(fileName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
			try
			{
				this.a(stream, fileName, xlsxOptions);
			}
			finally
			{
				if (xlsxOptions == XlsxOptions.PreserveKeepOpen)
				{
					this.ah = stream;
				}
				else
				{
					stream.Close();
				}
			}
		}

		// Token: 0x06000AA5 RID: 2725 RVA: 0x00042694 File Offset: 0x00041694
		public void LoadXlsx(Stream stream, XlsxOptions xlsxOptions)
		{
			if (stream == null)
			{
				throw new SpreadsheetException("Stream argument can't be null.");
			}
			this.a(stream, "Stream", xlsxOptions);
		}

		// Token: 0x06000AA6 RID: 2726 RVA: 0x000426B4 File Offset: 0x000416B4
		private void a(Stream A_0, string A_1, XlsxOptions A_2)
		{
			if (A_2 == XlsxOptions.PreserveMakeCopy)
			{
				int num = (int)A_0.Length;
				byte[] buffer = new byte[num];
				A_0.Read(buffer, 0, num);
				A_0 = new MemoryStream(buffer);
			}
			this.a(new ee(A_0, FileAccess.Read), A_1, A_2);
		}

		// Token: 0x06000AA7 RID: 2727 RVA: 0x000426F5 File Offset: 0x000416F5
		public void LoadXlsxFromDirectory(string path, XlsxOptions xlsxOptions)
		{
			if (!Directory.Exists(path))
			{
				throw new SpreadsheetException("Input directory \"" + path + "\" does not exist.");
			}
			if (xlsxOptions == XlsxOptions.PreserveMakeCopy)
			{
				throw new NotImplementedException();
			}
			this.a(new ai(path, FileAccess.Read, new fn()), path, xlsxOptions);
		}

		// Token: 0x06000AA8 RID: 2728 RVA: 0x00042734 File Offset: 0x00041734
		private void a(b0 A_0, string A_1, XlsxOptions A_2)
		{
			try
			{
				this.a();
				fm fm = new fm(A_0, this, A_2 != XlsxOptions.None);
				fm.a();
				this.a(A_1, IoOperation.XlsxReading, fm.l, fm.k);
			}
			finally
			{
				if (A_2 == XlsxOptions.PreserveKeepOpen || A_2 == XlsxOptions.PreserveMakeCopy)
				{
					this.ab = A_0;
				}
				else
				{
					A_0.d();
				}
			}
		}

		// Token: 0x06000AA9 RID: 2729 RVA: 0x0004279C File Offset: 0x0004179C
		public void LoadOds(string fileName, OdsOptions odsOptions)
		{
			Stream a_ = new FileStream(fileName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
			this.a(fileName, odsOptions, a_);
		}

		// Token: 0x06000AAA RID: 2730 RVA: 0x000427BC File Offset: 0x000417BC
		public void LoadOds(Stream stream, OdsOptions odsOptions)
		{
			if (stream == null)
			{
				throw new SpreadsheetException("Stream argument can't be null.");
			}
			this.a("Stream", odsOptions, stream);
		}

		// Token: 0x06000AAB RID: 2731 RVA: 0x000427DC File Offset: 0x000417DC
		private void a(string A_0, OdsOptions A_1, Stream A_2)
		{
			try
			{
				this.a(new ce(A_2, FileAccess.Read), A_0, A_1);
			}
			finally
			{
				A_2.Close();
			}
		}

		// Token: 0x06000AAC RID: 2732 RVA: 0x00042814 File Offset: 0x00041814
		public void LoadOdsFromDirectory(string path, OdsOptions odsOptions)
		{
			if (!Directory.Exists(path))
			{
				throw new SpreadsheetException("Input directory \"" + path + "\" does not exist.");
			}
			this.a(new ai(path, FileAccess.Read, new q()), path, odsOptions);
		}

		// Token: 0x06000AAD RID: 2733 RVA: 0x00042848 File Offset: 0x00041848
		private void a(b0 A_0, string A_1, OdsOptions A_2)
		{
			try
			{
				this.a();
				bool a_ = (A_2 & OdsOptions.PreserveKeepOpen) == OdsOptions.PreserveKeepOpen || (A_2 & OdsOptions.PreserveMakeCopy) == OdsOptions.PreserveMakeCopy;
				bool a_2 = (A_2 & OdsOptions.ReadDisplayValues) == OdsOptions.ReadDisplayValues;
				ck ck = new ck(A_0, this, a_, a_2);
				ck.a();
				this.a(A_1, IoOperation.OdsReading, ck.g, this.Worksheets.Count);
			}
			finally
			{
				A_0.d();
			}
		}

		// Token: 0x06000AAE RID: 2734 RVA: 0x000428B4 File Offset: 0x000418B4
		private ExcelWorksheet a(string A_0, IoOperation A_1)
		{
			ExcelWorksheet result = null;
			int num;
			int num2;
			this.a(out num, out num2);
			if (num2 > 5 || num > this.y - this.z)
			{
				LimitEventArgs limitEventArgs = this.b(A_0, A_1, num, num2, true);
				if (limitEventArgs.WriteWarningWorksheet)
				{
					result = this.a(num, num2, true);
				}
			}
			else if (num2 == 5 || num > (this.y - this.z) * 4 / 5)
			{
				LimitEventArgs limitEventArgs2 = this.a(A_0, A_1, num, num2, true);
				if (limitEventArgs2.WriteWarningWorksheet)
				{
					result = this.a(num, num2, false);
				}
			}
			return result;
		}

		// Token: 0x06000AAF RID: 2735 RVA: 0x0004293C File Offset: 0x0004193C
		private void a(out int A_0, out int A_1)
		{
			A_0 = 0;
			foreach (ExcelWorksheet excelWorksheet in this.Worksheets)
			{
				if (excelWorksheet.Rows.Count > A_0)
				{
					A_0 = excelWorksheet.Rows.Count;
				}
			}
			A_1 = this.Worksheets.Count;
		}

		// Token: 0x06000AB0 RID: 2736 RVA: 0x000429B0 File Offset: 0x000419B0
		private ExcelWorksheet a(int A_0, int A_1, bool A_2)
		{
			ExcelWorksheet excelWorksheet;
			if (A_1 < 6)
			{
				excelWorksheet = this.Worksheets.Add("GBSWarnings");
			}
			else
			{
				excelWorksheet = this.Worksheets[5].InsertEmpty("GBSWarnings");
			}
			string str;
			if (A_2)
			{
				str = "reached";
			}
			else
			{
				str = "is near";
			}
			excelWorksheet.Cells[0, 0].Value = "Size of this workbook " + str + " GemBox.Spreadsheet Free limit.";
			excelWorksheet.Cells[0, 0].Style.Font.Weight = 700;
			excelWorksheet.Cells[2, 0].Value = "GemBox.Spreadsheet Free is limited to 150 rows per sheet and 5 sheets per workbook.";
			excelWorksheet.Cells[4, 0].Value = string.Concat(new object[]
			{
				"This workbook has maximum of ",
				A_0,
				" rows per sheet and ",
				A_1,
				" sheets."
			});
			excelWorksheet.Cells[6, 0].Value = "Upgrade to full version (GemBox.Spreadsheet Professional) to avoid losing extra rows or sheets. See http://www.GemBoxSoftware.com for more information.";
			excelWorksheet.Cells[8, 0].Value = "To disable displaying of this warning worksheet (or add your own custom handlers) follow the steps below:";
			excelWorksheet.Cells[9, 0].Value = "1) Hook to ExcelFile.LimitNear and ExcelFile.LimitReached events.";
			excelWorksheet.Cells[10, 0].Value = "2) In event handlers set e.WriteWarningWorksheet property to false.";
			return excelWorksheet;
		}

		// Token: 0x06000AB1 RID: 2737 RVA: 0x00042B00 File Offset: 0x00041B00
		private void a(string A_0, IoOperation A_1, int A_2, int A_3)
		{
			if (A_3 > 5 || A_2 > this.y - this.z)
			{
				this.b(A_0, A_1, A_2, A_3, false);
				return;
			}
			if (A_3 == 5 || A_2 > (this.y - this.z) * 4 / 5)
			{
				this.a(A_0, A_1, A_2, A_3, false);
			}
		}

		// Token: 0x06000AB2 RID: 2738 RVA: 0x00042B56 File Offset: 0x00041B56
		public void LoadXls(string fileName)
		{
			this.LoadXls(fileName, XlsOptions.PreserveAll);
		}

		// Token: 0x06000AB3 RID: 2739 RVA: 0x00042B64 File Offset: 0x00041B64
		public void LoadXls(string fileName, XlsOptions xlsOptions)
		{
			this.a();
			bx a_ = null;
			byte[] a_2 = null;
			byte[] a_3 = null;
			using (FileStream fileStream = new FileStream(fileName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
			{
				a_ = ExcelFile.a(this, fileStream, (xlsOptions & XlsOptions.PreserveSummaries) != XlsOptions.None, ref a_2, ref a_3, (xlsOptions & XlsOptions.PreserveMacros) != XlsOptions.None, ref this.t, ref this.u, ref this.v, fileName);
			}
			ed ed = new ed(this.DocumentProperties);
			ed.a(a_2);
			ed.a(a_3);
			this.a(a_);
			d7 d = new d7(this, xlsOptions, fileName);
			d.a(a_);
			int a_4;
			int a_5;
			this.a(out a_4, out a_5);
			this.a(fileName, IoOperation.XlsReading, a_4, a_5);
		}

		// Token: 0x06000AB4 RID: 2740 RVA: 0x00042C20 File Offset: 0x00041C20
		public void LoadXls(Stream stream)
		{
			this.LoadXls(stream, XlsOptions.PreserveAll);
		}

		// Token: 0x06000AB5 RID: 2741 RVA: 0x00042C2C File Offset: 0x00041C2C
		public void LoadXls(Stream stream, XlsOptions xlsOptions)
		{
			if (stream == null)
			{
				throw new SpreadsheetException("Stream argument can't be null.");
			}
			this.a();
			byte[] a_ = null;
			byte[] a_2 = null;
			bx a_3 = ExcelFile.a(this, stream, (xlsOptions & XlsOptions.PreserveSummaries) != XlsOptions.None, ref a_, ref a_2, (xlsOptions & XlsOptions.PreserveMacros) != XlsOptions.None, ref this.t, ref this.u, ref this.v, "Stream");
			ed ed = new ed(this.DocumentProperties);
			ed.a(a_);
			ed.a(a_2);
			this.a(a_3);
			d7 d = new d7(this, xlsOptions, "Stream");
			d.a(a_3);
			int a_4;
			int a_5;
			this.a(out a_4, out a_5);
			this.a("Stream", IoOperation.XlsReading, a_4, a_5);
		}

		// Token: 0x06000AB6 RID: 2742 RVA: 0x00042CD8 File Offset: 0x00041CD8
		private void a(bx A_0)
		{
			IEnumerator enumerator = A_0.b();
			while (enumerator.MoveNext())
			{
				object obj = enumerator.Current;
				en en = obj as en;
				if (en.g() == 235)
				{
					e5 e = (e5)en;
					this.j = e.e;
					return;
				}
			}
		}

		// Token: 0x06000AB7 RID: 2743 RVA: 0x00042D24 File Offset: 0x00041D24
		private static bx a(ExcelFile A_0, Stream A_1, bool A_2, ref byte[] A_3, ref byte[] A_4, bool A_5, ref byte[] A_6, ref byte[] A_7, ref bq A_8, string A_9)
		{
			MemoryStream memoryStream = null;
			using (fr fr = new fr())
			{
				fr.a(A_1, true);
				using (IEnumerator enumerator = fr.e().a())
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						ct ct = (ct)obj;
						b3 b = ct as b3;
						if (b != null)
						{
							string text;
							if ((text = b.e()) != null)
							{
								if (!(text == "Workbook") && !(text == "WORKBOOK"))
								{
									if (!(text == "\u0005SummaryInformation"))
									{
										if (!(text == "\u0005DocumentSummaryInformation"))
										{
											if (!(text == "Ctls"))
											{
												if (text == "\u0001CompObj")
												{
													if (A_5)
													{
														A_7 = b.a();
													}
												}
											}
											else if (A_5)
											{
												A_6 = b.a();
											}
										}
										else if (A_2)
										{
											A_4 = b.a();
										}
									}
									else if (A_2)
									{
										A_3 = b.a();
									}
								}
								else
								{
									memoryStream = new MemoryStream(b.a());
								}
							}
						}
						else
						{
							bq bq = ct as bq;
							if (bq.e() == "_VBA_PROJECT_CUR" && A_5)
							{
								A_8 = bq;
								A_8.c();
							}
						}
					}
				}
			}
			if (memoryStream == null)
			{
				throw new Exception("Provided file is not a valid BIFF8 file. Only XLS files from Excel 97 and on are supported.");
			}
			bx bx = new bx();
			using (BinaryReader binaryReader = new BinaryReader(memoryStream, new UnicodeEncoding()))
			{
				bx.a(binaryReader, new bf(A_0, A_9, IoOperation.XlsReading));
			}
			memoryStream.Close();
			return bx;
		}

		// Token: 0x06000AB8 RID: 2744 RVA: 0x00042F0C File Offset: 0x00041F0C
		public void LoadCsv(Stream stream, CsvType csvType)
		{
			this.LoadCsv(stream, ExcelFile.i[(int)csvType]);
		}

		// Token: 0x06000AB9 RID: 2745 RVA: 0x00042F1C File Offset: 0x00041F1C
		public void LoadCsv(Stream stream, char separator)
		{
			using (StreamReader streamReader = new StreamReader(stream))
			{
				this.a(streamReader, separator, "Stream");
			}
		}

		// Token: 0x06000ABA RID: 2746 RVA: 0x00042F5C File Offset: 0x00041F5C
		public void LoadCsv(StreamReader sr, CsvType csvType)
		{
			this.LoadCsv(sr, ExcelFile.i[(int)csvType]);
		}

		// Token: 0x06000ABB RID: 2747 RVA: 0x00042F6C File Offset: 0x00041F6C
		public void LoadCsv(StreamReader sr, char separator)
		{
			this.a(sr, separator, "StreamReader");
		}

		// Token: 0x06000ABC RID: 2748 RVA: 0x00042F7B File Offset: 0x00041F7B
		public void LoadCsv(string fileName, CsvType csvType)
		{
			this.LoadCsv(fileName, ExcelFile.i[(int)csvType]);
		}

		// Token: 0x06000ABD RID: 2749 RVA: 0x00042F8C File Offset: 0x00041F8C
		public void LoadCsv(string fileName, char separator)
		{
			using (FileStream fileStream = new FileStream(fileName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
			{
				using (StreamReader streamReader = new StreamReader(fileStream))
				{
					this.a(streamReader, separator, fileName);
				}
			}
		}

		// Token: 0x06000ABE RID: 2750 RVA: 0x00042FE8 File Offset: 0x00041FE8
		private void a(StreamReader A_0, char A_1, string A_2)
		{
			this.a();
			ExcelWorksheet excelWorksheet = this.k.Add("Sheet1");
			int num = 0;
			string[] array;
			while (this.a(A_0, A_1, out array))
			{
				if (num < this.y - this.z)
				{
					for (int i = 0; i < array.Length; i++)
					{
						if (array[i].Length > 0)
						{
							object value;
							if (this.q)
							{
								value = ExcelFile.a(array[i]);
							}
							else
							{
								value = array[i];
							}
							excelWorksheet.Cells[num, i].Value = value;
						}
					}
				}
				num++;
			}
			if (num > this.y - this.z)
			{
				this.b(A_2, IoOperation.CsvReading, num, 1, false);
				return;
			}
			if (num > (this.y - this.z) * 4 / 5)
			{
				this.a(A_2, IoOperation.CsvReading, num, 1, false);
			}
		}

		// Token: 0x06000ABF RID: 2751 RVA: 0x000430B8 File Offset: 0x000420B8
		private bool a(StreamReader A_0, char A_1, out string[] A_2)
		{
			ArrayList arrayList = new ArrayList();
			StringBuilder stringBuilder = new StringBuilder();
			bool flag = true;
			char c = A_1;
			bool result = true;
			string str = null;
			for (;;)
			{
				string text = A_0.ReadLine();
				if (text == null)
				{
					break;
				}
				text = str + text;
				for (int i = 0; i < text.Length; i++)
				{
					char c2 = text[i];
					if (flag)
					{
						if (c2 == A_1)
						{
							arrayList.Add(stringBuilder.ToString());
							stringBuilder = new StringBuilder();
							c = c2;
						}
						else if (c2 == '"' && c == A_1)
						{
							flag = false;
							c = c2;
						}
						else
						{
							stringBuilder.Append(c2);
							if (!char.IsWhiteSpace(c2))
							{
								c = c2;
							}
						}
					}
					else if (c2 == '"')
					{
						if (i + 1 < text.Length && text[i + 1] == '"')
						{
							stringBuilder.Append('"');
							i++;
						}
						else
						{
							flag = true;
						}
					}
					else
					{
						stringBuilder.Append(c2);
					}
				}
				str = "\n";
				if (!this.s || flag)
				{
					goto IL_F9;
				}
			}
			result = false;
			IL_F9:
			arrayList.Add(stringBuilder.ToString());
			A_2 = (string[])arrayList.ToArray(typeof(string));
			return result;
		}

		// Token: 0x06000AC0 RID: 2752 RVA: 0x000431E4 File Offset: 0x000421E4
		private static object a(string A_0)
		{
			NumberStyles style = NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite | NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint | NumberStyles.AllowThousands | NumberStyles.AllowExponent;
			double num;
			if (double.TryParse(A_0, style, CultureInfo.CurrentCulture, out num))
			{
				return num;
			}
			return A_0;
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x06000AC1 RID: 2753 RVA: 0x0004320F File Offset: 0x0004220F
		public ExcelWorksheetCollection Worksheets
		{
			get
			{
				return this.k;
			}
		}

		// Token: 0x06000AC2 RID: 2754 RVA: 0x00043218 File Offset: 0x00042218
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static void DumpToLowLevelXml(string sourceFileName, string destinationFileName)
		{
			byte[] array = null;
			bx a_ = null;
			bq bq = null;
			using (FileStream fileStream = new FileStream(sourceFileName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
			{
				a_ = ExcelFile.a(null, fileStream, false, ref array, ref array, false, ref array, ref array, ref bq, sourceFileName);
			}
			ExcelFile.a(a_, destinationFileName, sourceFileName);
		}

		// Token: 0x06000AC3 RID: 2755 RVA: 0x00043270 File Offset: 0x00042270
		public static bool SupportsType(Type type)
		{
			if (type.IsEnum)
			{
				return true;
			}
			string fullName;
			switch (fullName = type.FullName)
			{
			case "System.DBNull":
			case "System.Byte":
			case "System.SByte":
			case "System.Int16":
			case "System.UInt16":
			case "System.Int64":
			case "System.UInt64":
			case "System.UInt32":
			case "System.Int32":
			case "System.Single":
			case "System.Double":
			case "System.Boolean":
			case "System.Char":
			case "System.Text.StringBuilder":
			case "System.Decimal":
			case "System.DateTime":
			case "System.String":
				return true;
			}
			return false;
		}

		// Token: 0x06000AC4 RID: 2756 RVA: 0x000433E2 File Offset: 0x000423E2
		internal static void a(Type A_0)
		{
			if (!ExcelFile.SupportsType(A_0))
			{
				throw new NotSupportedException("Type " + A_0.Name + " is not supported.");
			}
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x06000AC5 RID: 2757 RVA: 0x00043407 File Offset: 0x00042407
		// (set) Token: 0x06000AC6 RID: 2758 RVA: 0x0004340F File Offset: 0x0004240F
		public RowColumnResolutionMethod RowColumnResolutionMethod
		{
			get
			{
				return this.m;
			}
			set
			{
				this.m = value;
			}
		}

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x06000AC7 RID: 2759 RVA: 0x00043418 File Offset: 0x00042418
		// (set) Token: 0x06000AC8 RID: 2760 RVA: 0x00043420 File Offset: 0x00042420
		public bool Protected
		{
			get
			{
				return this.n;
			}
			set
			{
				this.n = value;
			}
		}

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x06000AC9 RID: 2761 RVA: 0x00043429 File Offset: 0x00042429
		// (set) Token: 0x06000ACA RID: 2762 RVA: 0x00043431 File Offset: 0x00042431
		public int GroupMethodsAffectedCellsLimit
		{
			get
			{
				return this.o;
			}
			set
			{
				if (value < 5)
				{
					throw new ArgumentOutOfRangeException("value", value, "GroupMethodsAffectedCellsLimit must be larger than 5.");
				}
				this.o = value;
				this.l.e = ExcelFile.a(value);
			}
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x06000ACB RID: 2763 RVA: 0x00043465 File Offset: 0x00042465
		// (set) Token: 0x06000ACC RID: 2764 RVA: 0x0004346D File Offset: 0x0004246D
		public bool Use1904DateSystem
		{
			get
			{
				return this.p;
			}
			set
			{
				this.p = value;
			}
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x06000ACD RID: 2765 RVA: 0x00043476 File Offset: 0x00042476
		// (set) Token: 0x06000ACE RID: 2766 RVA: 0x0004347E File Offset: 0x0004247E
		public bool CsvParseNumbersDuringLoad
		{
			get
			{
				return this.q;
			}
			set
			{
				this.q = value;
			}
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x06000ACF RID: 2767 RVA: 0x00043487 File Offset: 0x00042487
		// (set) Token: 0x06000AD0 RID: 2768 RVA: 0x0004348F File Offset: 0x0004248F
		public bool CsvAlwaysQuoteValues
		{
			get
			{
				return this.r;
			}
			set
			{
				this.r = value;
			}
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x06000AD1 RID: 2769 RVA: 0x00043498 File Offset: 0x00042498
		// (set) Token: 0x06000AD2 RID: 2770 RVA: 0x000434A0 File Offset: 0x000424A0
		public bool CsvAllowNewlineInQuotes
		{
			get
			{
				return this.s;
			}
			set
			{
				this.s = value;
			}
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x06000AD3 RID: 2771 RVA: 0x000434A9 File Offset: 0x000424A9
		// (set) Token: 0x06000AD4 RID: 2772 RVA: 0x000434B1 File Offset: 0x000424B1
		public string DefaultFontName
		{
			get
			{
				return this.ad;
			}
			set
			{
				this.ad = value;
				((d0)this.l.b()).n.b = value;
			}
		}

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x06000AD5 RID: 2773 RVA: 0x000434D5 File Offset: 0x000424D5
		// (set) Token: 0x06000AD6 RID: 2774 RVA: 0x000434DD File Offset: 0x000424DD
		public int DefaultFontSize
		{
			get
			{
				return this.ae;
			}
			set
			{
				this.ae = value;
				((d0)this.l.b()).n.c = value;
			}
		}

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x06000AD7 RID: 2775 RVA: 0x00043501 File Offset: 0x00042501
		// (set) Token: 0x06000AD8 RID: 2776 RVA: 0x00043509 File Offset: 0x00042509
		public bool DelayFormulaParse
		{
			get
			{
				return this.af;
			}
			set
			{
				this.af = value;
			}
		}

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x06000AD9 RID: 2777 RVA: 0x00043512 File Offset: 0x00042512
		public DocumentProperties DocumentProperties
		{
			get
			{
				return this.ag;
			}
		}

		// Token: 0x06000ADA RID: 2778 RVA: 0x0004351A File Offset: 0x0004251A
		internal static DateTime a(bool A_0)
		{
			if (A_0)
			{
				return new DateTime(1904, 1, 1);
			}
			return new DateTime(1899, 12, 30);
		}

		// Token: 0x06000ADB RID: 2779 RVA: 0x0004353C File Offset: 0x0004253C
		internal void a(int A_0, int A_1)
		{
			long num = (long)A_0 * (long)A_1;
			long num2 = (long)this.o;
			if (num > num2)
			{
				throw new InvalidOperationException(string.Concat(new object[]
				{
					"You are trying to modify ",
					num,
					" cells while ExcelFile.GroupMethodsAffectedCellsLimit is set to ",
					num2,
					". If you want to perform this operation, you need to change ExcelFile.GroupMethodsAffectedCellsLimit accordingly."
				}));
			}
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x06000ADC RID: 2780 RVA: 0x00043598 File Offset: 0x00042598
		internal be CellStyleCache
		{
			get
			{
				return this.l;
			}
		}

		// Token: 0x06000ADD RID: 2781 RVA: 0x000435A0 File Offset: 0x000425A0
		internal void a(ExcelFile A_0)
		{
			du du = A_0.w;
			if (du == null)
			{
				return;
			}
			if (this.w == null)
			{
				this.w = new du();
			}
			this.w.a(du, "MSODRAWINGGROUP");
		}

		// Token: 0x06000ADE RID: 2782 RVA: 0x000435DC File Offset: 0x000425DC
		private static int a(int A_0)
		{
			return Math.Min(2 * A_0, 50000);
		}

		// Token: 0x06000ADF RID: 2783 RVA: 0x000435EC File Offset: 0x000425EC
		internal LimitEventArgs a(string A_0, IoOperation A_1, int A_2, int A_3, bool A_4)
		{
			LimitEventArgs result = new LimitEventArgs(A_0, A_1, A_2, A_3, A_4);
			if (this.ai != null)
			{
				this.ai(this, result);
			}
			return result;
		}

		// Token: 0x06000AE0 RID: 2784 RVA: 0x0004361C File Offset: 0x0004261C
		internal LimitEventArgs b(string A_0, IoOperation A_1, int A_2, int A_3, bool A_4)
		{
			LimitEventArgs result = new LimitEventArgs(A_0, A_1, A_2, A_3, A_4);
			if (this.aj != null)
			{
				this.aj(this, result);
			}
			return result;
		}

		// Token: 0x06000AE1 RID: 2785 RVA: 0x0004364C File Offset: 0x0004264C
		internal static IoWarningEventArgs a(ExcelFile A_0, string A_1, IoOperation A_2, string A_3)
		{
			IoWarningEventArgs result = new IoWarningEventArgs(A_1, A_2, A_3);
			if (A_0 != null && A_0.ak != null)
			{
				A_0.ak(null, result);
			}
			return result;
		}

		// Token: 0x06000AE2 RID: 2786 RVA: 0x0004367C File Offset: 0x0004267C
		public void SaveHtml(string filePath, HtmlExporterOptions options, bool indented)
		{
			CellRange usedCellRange = this.Worksheets.ActiveWorksheet.GetUsedCellRange(false);
			CellRange.a(usedCellRange, filePath, options, indented);
		}

		// Token: 0x06000AE3 RID: 2787 RVA: 0x000436A4 File Offset: 0x000426A4
		public void SaveHtml(XmlTextWriter writer, HtmlExporterOptions options, bool entirePage)
		{
			CellRange usedCellRange = this.Worksheets.ActiveWorksheet.GetUsedCellRange(false);
			CellRange.a(usedCellRange, writer, options, entirePage);
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x06000AE4 RID: 2788 RVA: 0x000436CC File Offset: 0x000426CC
		public DefinedNameCollection DefinedNames
		{
			get
			{
				return this.h;
			}
		}

		// Token: 0x06000AE5 RID: 2789 RVA: 0x000436D4 File Offset: 0x000426D4
		public static char AutoDetectCsvSeparator(Stream stream)
		{
			return ExcelFile.AutoDetectCsvSeparator(new StreamReader(stream), 5, new char[]
			{
				',',
				';',
				'\t'
			});
		}

		// Token: 0x06000AE6 RID: 2790 RVA: 0x000436F4 File Offset: 0x000426F4
		public static char AutoDetectCsvSeparator(StreamReader sr, int rowsToTest, char[] possibleSeparators)
		{
			int[] array = new int[possibleSeparators.Length];
			bool flag = false;
			int num = 0;
			string text;
			while (num < rowsToTest && (text = sr.ReadLine()) != null)
			{
				for (int i = 0; i < text.Length; i++)
				{
					if (text[i] == '"')
					{
						flag = !flag;
					}
					else if (!flag)
					{
						for (int j = 0; j < array.Length; j++)
						{
							if (text[i] == possibleSeparators[j])
							{
								array[j]++;
								break;
							}
						}
					}
				}
				num++;
			}
			if (sr.BaseStream.CanSeek)
			{
				sr.BaseStream.Seek(0L, SeekOrigin.Begin);
			}
			int num2 = 0;
			for (int k = 1; k < array.Length; k++)
			{
				if (array[k] > array[num2])
				{
					num2 = k;
				}
			}
			if (array[num2] == 0)
			{
				return '\0';
			}
			return possibleSeparators[num2];
		}

		// Token: 0x0400072C RID: 1836
		private const string a = "Workbook";

		// Token: 0x0400072D RID: 1837
		private const string b = "WORKBOOK";

		// Token: 0x0400072E RID: 1838
		private const string c = "\u0005SummaryInformation";

		// Token: 0x0400072F RID: 1839
		private const string d = "\u0005DocumentSummaryInformation";

		// Token: 0x04000730 RID: 1840
		private const string e = "_VBA_PROJECT_CUR";

		// Token: 0x04000731 RID: 1841
		private const string f = "Ctls";

		// Token: 0x04000732 RID: 1842
		private const string g = "\u0001CompObj";

		// Token: 0x04000733 RID: 1843
		public const int MaxXlsColors = 56;

		// Token: 0x04000734 RID: 1844
		public const int MaxXlsCellStyles = 3979;

		// Token: 0x04000735 RID: 1845
		public const int MaxXlsRows = 65536;

		// Token: 0x04000736 RID: 1846
		public const int MaxXlsColumns = 256;

		// Token: 0x04000737 RID: 1847
		public const int MaxRows = 1048576;

		// Token: 0x04000738 RID: 1848
		public const int MaxColumns = 16384;

		// Token: 0x04000739 RID: 1849
		private DefinedNameCollection h;

		// Token: 0x0400073A RID: 1850
		private static readonly char[] i = new char[]
		{
			',',
			';',
			'\t'
		};

		// Token: 0x0400073B RID: 1851
		internal object[] j;

		// Token: 0x0400073C RID: 1852
		private ExcelWorksheetCollection k;

		// Token: 0x0400073D RID: 1853
		private be l;

		// Token: 0x0400073E RID: 1854
		private RowColumnResolutionMethod m;

		// Token: 0x0400073F RID: 1855
		private bool n;

		// Token: 0x04000740 RID: 1856
		private int o = 5000;

		// Token: 0x04000741 RID: 1857
		private bool p;

		// Token: 0x04000742 RID: 1858
		private bool q = true;

		// Token: 0x04000743 RID: 1859
		private bool r = true;

		// Token: 0x04000744 RID: 1860
		private bool s = true;

		// Token: 0x04000745 RID: 1861
		private byte[] t;

		// Token: 0x04000746 RID: 1862
		private byte[] u;

		// Token: 0x04000747 RID: 1863
		private bq v;

		// Token: 0x04000748 RID: 1864
		internal du w;

		// Token: 0x04000749 RID: 1865
		internal bool x;

		// Token: 0x0400074A RID: 1866
		internal int y = 101;

		// Token: 0x0400074B RID: 1867
		internal int z = 51;

		// Token: 0x0400074C RID: 1868
		internal string aa = "GemBox.Spreadsheet Free 3.5 for .NET 3.0, Version=35.1.30.1000";

		// Token: 0x0400074D RID: 1869
		internal b0 ab = new fp(new fn());

		// Token: 0x0400074E RID: 1870
		internal object ac;

		// Token: 0x0400074F RID: 1871
		private string ad = "Arial";

		// Token: 0x04000750 RID: 1872
		private int ae = 200;

		// Token: 0x04000751 RID: 1873
		private bool af = true;

		// Token: 0x04000752 RID: 1874
		private DocumentProperties ag = new DocumentProperties();

		// Token: 0x04000753 RID: 1875
		internal Stream ah;

		// Token: 0x04000754 RID: 1876
		private LimitEventHandler ai;

		// Token: 0x04000755 RID: 1877
		private LimitEventHandler aj;

		// Token: 0x04000756 RID: 1878
		private IoWarningEventHandler ak;
	}
}
