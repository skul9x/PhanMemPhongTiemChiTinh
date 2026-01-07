using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text;
using GemBox.Spreadsheet;

// Token: 0x02000046 RID: 70
internal class bd
{
	// Token: 0x06000281 RID: 641 RVA: 0x00013F84 File Offset: 0x00012F84
	private bool d()
	{
		bool result = false;
		for (int i = 0; i < this.j.Worksheets.Count; i++)
		{
			if (this.j.Worksheets[i].HasShape)
			{
				result = true;
				break;
			}
		}
		return result;
	}

	// Token: 0x06000283 RID: 643 RVA: 0x00014344 File Offset: 0x00013344
	public bd(ExcelFile A_0, string A_1)
	{
		this.j = A_0;
		this.q = A_1;
		c7 c = new c7(this.j.DefaultFontName, this.j.DefaultFontSize);
		c.a = bd.f.Length;
		bd.e = new en[]
		{
			bd.a(c),
			bd.a(c),
			bd.a(c),
			bd.a(c)
		};
	}

	// Token: 0x06000284 RID: 644 RVA: 0x000143C0 File Offset: 0x000133C0
	public static byte[] b(bx A_0)
	{
		MemoryStream memoryStream2;
		MemoryStream memoryStream = memoryStream2 = new MemoryStream();
		try
		{
			using (BinaryWriter binaryWriter = new BinaryWriter(memoryStream, new UnicodeEncoding()))
			{
				A_0.a(binaryWriter);
				memoryStream.Capacity = (int)memoryStream.Length;
			}
		}
		finally
		{
			if (memoryStream2 != null)
			{
				((IDisposable)memoryStream2).Dispose();
			}
		}
		return memoryStream.GetBuffer();
	}

	// Token: 0x06000285 RID: 645 RVA: 0x00014430 File Offset: 0x00013430
	public bx e()
	{
		this.c();
		this.j.CellStyleCache.a();
		this.b();
		this.k.a();
		return this.k;
	}

	// Token: 0x06000286 RID: 646 RVA: 0x00014460 File Offset: 0x00013460
	private static void a(bx A_0, ArrayList A_1, ref bm A_2, g A_3)
	{
		foreach (object obj in A_1)
		{
			en a_ = (en)obj;
			A_0.a(a_);
		}
		A_1.Clear();
		A_0.a(A_2);
		A_3.d.Add(A_2);
		A_2 = new bm();
	}

	// Token: 0x06000287 RID: 647 RVA: 0x000144DC File Offset: 0x000134DC
	private static CellStyle a(CellStyle A_0, CellStyle A_1)
	{
		if (A_0 == null)
		{
			return A_1;
		}
		if (A_1 == null)
		{
			return A_0;
		}
		CellStyle cellStyle;
		if (A_0.Element.d())
		{
			cellStyle = new CellStyle(A_0, A_0.Element.b());
		}
		else
		{
			cellStyle = A_0;
		}
		cellStyle.a(A_1);
		return cellStyle;
	}

	// Token: 0x06000288 RID: 648 RVA: 0x00014520 File Offset: 0x00013520
	private static uint a(int A_0)
	{
		uint num = (uint)((uint)A_0 << 2);
		return num | 2U;
	}

	// Token: 0x06000289 RID: 649 RVA: 0x00014538 File Offset: 0x00013538
	private static uint a(float A_0)
	{
		uint num;
		using (MemoryStream memoryStream = new MemoryStream())
		{
			using (BinaryWriter binaryWriter = new BinaryWriter(memoryStream))
			{
				binaryWriter.Write((double)A_0);
				memoryStream.Position = 0L;
				using (BinaryReader binaryReader = new BinaryReader(memoryStream))
				{
					binaryReader.ReadUInt32();
					num = binaryReader.ReadUInt32();
				}
			}
		}
		num &= 4294967292U;
		return num;
	}

	// Token: 0x0600028A RID: 650 RVA: 0x000145CC File Offset: 0x000135CC
	public static object a(uint A_0)
	{
		double num;
		if ((A_0 & 2U) != 0U)
		{
			num = (double)((int)A_0 >> 2);
		}
		else
		{
			using (MemoryStream memoryStream = new MemoryStream())
			{
				using (BinaryWriter binaryWriter = new BinaryWriter(memoryStream))
				{
					binaryWriter.Write(0U);
					binaryWriter.Write(A_0 & 4294967292U);
					memoryStream.Position = 0L;
					using (BinaryReader binaryReader = new BinaryReader(memoryStream))
					{
						num = binaryReader.ReadDouble();
					}
				}
			}
		}
		if ((A_0 & 1U) != 0U)
		{
			num /= 100.0;
		}
		return cj.a(num);
	}

	// Token: 0x0600028B RID: 651 RVA: 0x0001467C File Offset: 0x0001367C
	internal static double a(DateTime A_0, bool A_1)
	{
		DateTime d = ExcelFile.a(A_1);
		double num = (double)(A_0 - d).Days;
		num += ((double)A_0.Hour * 3600.0 + (double)A_0.Minute * 60.0 + (double)A_0.Second) / 86400.0;
		if (A_0.Millisecond > 0)
		{
			num += (double)A_0.Millisecond / 86400000.0;
		}
		return num;
	}

	// Token: 0x0600028C RID: 652 RVA: 0x000146FC File Offset: 0x000136FC
	private static void a(bx A_0, ExcelFile A_1)
	{
		ez ez = new ez();
		ez.a((ushort)A_1.Worksheets.Count);
		A_0.a(ez);
		A_1.Worksheets.SheetIndexes.ToArray();
		eo eo = new eo();
		eo.a(A_1.Worksheets.SheetIndexes.ToArray());
		A_0.a(eo);
	}

	// Token: 0x0600028D RID: 653 RVA: 0x00014760 File Offset: 0x00013760
	private static br[] a(ExcelFile A_0)
	{
		ArrayList arrayList = new ArrayList();
		for (int i = 0; i < A_0.Worksheets.Count; i++)
		{
			ExcelWorksheet excelWorksheet = A_0.Worksheets[i];
			for (int j = 0; j < excelWorksheet.NamedRanges.Count; j++)
			{
				NamedRange namedRange = excelWorksheet.NamedRanges[j];
				br br = new br(excelWorksheet);
				if (!namedRange.GlobalName)
				{
					br.a(excelWorksheet.Parent.c(excelWorksheet.Name) + 1);
				}
				else
				{
					br.a(0);
				}
				br.b(namedRange.Options);
				br.b(namedRange.Name);
				if (namedRange.Name.StartsWith("_xlnm.Print_"))
				{
					if (namedRange.Options != null && namedRange.Options.Length > 0)
					{
						br.l()[0] = (32 | (byte)namedRange.Options[0]);
					}
					else
					{
						br.b(new object[]
						{
							32,
							0,
							0
						});
					}
					if (namedRange.Name == "_xlnm.Print_Area")
					{
						br.b('\u0006'.ToString());
					}
					else if (namedRange.Name == "_xlnm.Print_Titles")
					{
						br.b('\a'.ToString());
					}
				}
				br.a(excelWorksheet.Parent);
				br.a(namedRange.Range);
				br.c(cj.b(br.a(excelWorksheet, namedRange.Range, excelWorksheet.Name, A_0.Worksheets)));
				arrayList.Add(br);
			}
		}
		return bd.a((br[])arrayList.ToArray(typeof(br)), A_0.Worksheets.f ?? new List<string>());
	}

	// Token: 0x0600028E RID: 654 RVA: 0x00014958 File Offset: 0x00013958
	private static br[] a(br[] A_0, List<string> A_1)
	{
		int num = 0;
		while (num < A_1.Count && A_0.Length > num)
		{
			if (!(A_0[num].f() == A_1[num]))
			{
				int num2 = bd.a(A_0, A_1[num]);
				if (num2 == -1)
				{
					break;
				}
				bd.a(A_0, num, num2);
			}
			num++;
		}
		return A_0;
	}

	// Token: 0x0600028F RID: 655 RVA: 0x000149B0 File Offset: 0x000139B0
	private static int a(br[] A_0, string A_1)
	{
		for (int i = 0; i < A_0.Length; i++)
		{
			if (A_0[i].f() == A_1)
			{
				return i;
			}
		}
		return -1;
	}

	// Token: 0x06000290 RID: 656 RVA: 0x000149E0 File Offset: 0x000139E0
	private static void a(br[] A_0, int A_1, int A_2)
	{
		br br = A_0[A_1];
		A_0[A_1] = A_0[A_2];
		A_0[A_2] = br;
	}

	// Token: 0x06000291 RID: 657 RVA: 0x000149FC File Offset: 0x000139FC
	private static en a(c7 A_0)
	{
		ex ex = (ex)0;
		if (A_0.f)
		{
			ex |= ex.a;
		}
		if (A_0.g)
		{
			ex |= ex.b;
		}
		return new d3("Font", new object[]
		{
			(ushort)A_0.c,
			ex,
			(ushort)A_0.a,
			(ushort)A_0.e,
			(ushort)A_0.h,
			(byte)A_0.i,
			new ExcelShortString(A_0.b)
		});
	}

	// Token: 0x06000292 RID: 658 RVA: 0x00014A9C File Offset: 0x00013A9C
	private static en b(d0 A_0)
	{
		fi fi = A_0.a;
		fd fd = (fd)0;
		if (A_0.i)
		{
			fd |= fd.a;
		}
		if (A_0.j)
		{
			fd |= fd.b;
		}
		byte b = (byte)((byte)A_0.c << 4);
		if (A_0.k)
		{
			b |= 8;
		}
		b |= (byte)A_0.b;
		int num = A_0.h % 256;
		if (num < 0)
		{
			num = 90 - num;
		}
		e1 e = (e1)A_0.g;
		if (A_0.l)
		{
			e |= e1.b;
		}
		e |= e1.d;
		ushort num2 = (ushort)A_0.p[1];
		num2 = (ushort)(num2 << 4);
		num2 |= (ushort)A_0.p[0];
		num2 = (ushort)(num2 << 4);
		num2 |= (ushort)A_0.p[3];
		num2 = (ushort)(num2 << 4);
		num2 |= (ushort)A_0.p[2];
		ushort num3 = (ushort)fi.e[3];
		num3 = (ushort)(num3 << 7);
		num3 |= (ushort)fi.e[2];
		if ((A_0.q & MultipleBorders.DiagonalDown) != MultipleBorders.None)
		{
			num3 |= 16384;
		}
		if ((A_0.q & MultipleBorders.DiagonalUp) != MultipleBorders.None)
		{
			num3 |= 32768;
		}
		uint num4 = (uint)A_0.d;
		num4 <<= 5;
		num4 |= (uint)A_0.p[4];
		num4 <<= 7;
		num4 |= (uint)fi.e[4];
		num4 <<= 7;
		num4 |= (uint)fi.e[1];
		num4 <<= 7;
		num4 |= (uint)fi.e[0];
		ushort num5 = (ushort)fi.c;
		num5 = (ushort)(num5 << 7);
		num5 += (ushort)fi.d;
		return new d3("XF", new object[]
		{
			(ushort)fi.b,
			(ushort)fi.f,
			fd,
			b,
			(byte)num,
			(ushort)e,
			num2,
			num3,
			num4,
			num5
		});
	}

	// Token: 0x06000293 RID: 659 RVA: 0x00014CC0 File Offset: 0x00013CC0
	private void c()
	{
		this.k = new bx();
		this.l = new ArrayList();
		this.m = new bd.a();
		foreach (Color color in bd.f)
		{
			this.m.b(color);
		}
		this.n = new dw(false);
		this.o = new cr();
		this.p = new cr();
		this.p.Add(new ExcelLongString(this.j.aa));
	}

	// Token: 0x06000294 RID: 660 RVA: 0x00014D60 File Offset: 0x00013D60
	private void b()
	{
		int count = this.j.Worksheets.Count;
		ArrayList arrayList = new ArrayList();
		ArrayList arrayList2 = new ArrayList();
		int num = 0;
		while (num < count && num < 6)
		{
			ExcelWorksheet excelWorksheet = this.j.Worksheets[num];
			bx bx = new bx();
			this.c(bx, excelWorksheet);
			arrayList.Add(bx);
			arrayList2.Add(excelWorksheet);
			num++;
		}
		this.a(this.k, arrayList, arrayList2);
		foreach (object obj in arrayList)
		{
			bx bx2 = (bx)obj;
			using (IEnumerator enumerator2 = bx2.b())
			{
				while (enumerator2.MoveNext())
				{
					object obj2 = enumerator2.Current;
					en a_ = (en)obj2;
					this.k.a(a_);
				}
			}
		}
	}

	// Token: 0x06000295 RID: 661 RVA: 0x00014E7C File Offset: 0x00013E7C
	private void c(bx A_0, ExcelWorksheet A_1)
	{
		du t = A_1.t;
		A_0.a(new d3("BOF", new object[]
		{
			d6.c
		}));
		g g = new g();
		A_0.a(g);
		ushort num = (ushort)(A_1.Rows.a + 1);
		ushort num2 = (ushort)(A_1.Columns.a + 1);
		if (t != null)
		{
			t.a(A_0, "CALCCOUNT");
			t.a(A_0, "CALCMODE");
			t.a(A_0, "REFMODE");
			t.a(A_0, "DELTA");
			t.a(A_0, "ITERATION");
			t.a(A_0, "SAVERECALC");
			t.a(A_0, "PRINTHEADERS");
			t.a(A_0, "PRINTGRIDLINES");
			t.a(A_0, "GRIDSET");
		}
		A_0.a(new d3("Guts", new object[]
		{
			29,
			29,
			num,
			num2
		}));
		A_0.a(new d3("DefaultRowHeight", new object[]
		{
			ea.a,
			255
		}));
		A_0.a(new d3("WSBool", new object[]
		{
			A_1.WSBoolOpt
		}));
		A_0.a(new em(A_1.HorizontalPageBreaks.a()));
		A_0.a(new bj(A_1.VerticalPageBreaks.a()));
		if (A_1.HasHeadersFooters)
		{
			SheetHeaderFooter headersFooters = A_1.HeadersFooters;
			if (headersFooters.Header != null)
			{
				A_0.a(new e4(new ExcelLongString(headersFooters.Header)));
			}
			if (headersFooters.Footer != null)
			{
				A_0.a(new fb(new ExcelLongString(headersFooters.Footer)));
			}
		}
		if (t != null)
		{
			t.a(A_0, "HCENTER");
			t.a(A_0, "VCENTER");
			t.a(A_0, "LEFTMARGIN");
			t.a(A_0, "RIGHTMARGIN");
			t.a(A_0, "TOPMARGIN");
			t.a(A_0, "BOTTOMMARGIN");
		}
		ExcelPrintOptions printOptions = A_1.PrintOptions;
		A_0.a(new d3("SETUP", new object[]
		{
			printOptions.b,
			(ushort)printOptions.c,
			printOptions.d,
			printOptions.e,
			printOptions.f,
			printOptions.a,
			printOptions.g,
			printOptions.h,
			printOptions.i,
			printOptions.j,
			printOptions.k
		}));
		A_0.a(new d3("Protect", new object[]
		{
			A_1.Protected ? 1 : 0
		}));
		if (t != null)
		{
			t.a(A_0, "WINDOWPROTECT");
			t.a(A_0, "OBJECTPROTECT");
			t.a(A_0, "SCENPROTECT");
			t.a(A_0, "PASSWORD");
		}
		A_0.a(new d3("DefaultColumnWidth", new object[]
		{
			(ushort)(A_1.DefaultColumnWidth / 256)
		}));
		int count = A_1.Columns.Count;
		if (count > 256)
		{
			throw new SpreadsheetException(string.Concat(new object[]
			{
				"Maximum number of columns in XLS file is ",
				256,
				" and your file uses ",
				count,
				" columns."
			}));
		}
		int i;
		for (i = 0; i < count; i++)
		{
			this.a(A_0, A_1, i);
		}
		if (t != null)
		{
			t.a(A_0, "SORT");
		}
		d3 d = new d3("Dimensions", null);
		A_0.a(d);
		i = count - 1;
		while (i >= 0 && A_1.Columns[i].IsStyleDefault)
		{
			i--;
		}
		int num3 = i;
		int num4 = -1;
		int num5 = -1;
		int num6 = int.MaxValue;
		int num7 = int.MinValue;
		bm bm = new bm();
		ArrayList arrayList = new ArrayList();
		int num8 = A_1.Rows.Count;
		if (num8 > 65536)
		{
			throw new SpreadsheetException(string.Concat(new object[]
			{
				"Maximum number of rows in XLS file is ",
				65536,
				" and your file uses ",
				num8,
				" rows."
			}));
		}
		num8 = Math.Min(num8, this.j.y - this.j.z);
		for (int j = 0; j < num8; j++)
		{
			if (num4 != -1 && (j - num4) % 32 == 0)
			{
				bd.a(A_0, arrayList, ref bm, g);
			}
			int num9 = 0;
			int num10 = -1;
			int count2 = A_1.Rows[j].AllocatedCells.Count;
			en value = null;
			if (count2 > 256)
			{
				throw new SpreadsheetException(string.Concat(new object[]
				{
					"Maximum number of columns in XLS file is ",
					256,
					" and your file uses ",
					count2,
					" columns."
				}));
			}
			i = 0;
			while (i < count2 || i <= num3)
			{
				ArrayList arrayList2;
				en en = this.a(A_1, j, i, count2, out arrayList2);
				if (en != null)
				{
					arrayList.Add(en);
					if (arrayList2 != null)
					{
						foreach (object obj in arrayList2)
						{
							d3 value2 = (d3)obj;
							arrayList.Add(value2);
						}
					}
					if (num10 == -1)
					{
						num9 = i;
						value = en;
					}
					num10 = i;
				}
				i++;
			}
			en en2 = this.a(A_1, j, num9, num10);
			if (en2 != null)
			{
				A_0.a(en2);
				if (bm.b == null)
				{
					bm.b = en2;
				}
				bm.c.Add(value);
				if (num4 == -1)
				{
					num4 = j;
				}
				num5 = j;
			}
			if (num10 != -1)
			{
				if (num9 < num6)
				{
					num6 = num9;
				}
				if (num10 > num7)
				{
					num7 = num10;
				}
			}
		}
		if (bm.b != null || bm.c.Count > 0)
		{
			bd.a(A_0, arrayList, ref bm, g);
		}
		if (num4 == -1)
		{
			num5 = (num4 = (num6 = (num7 = 0)));
		}
		g.b = num4;
		g.c = num5 + 1;
		if (num6 == 2147483647)
		{
			d.e(new object[]
			{
				(uint)num4,
				(uint)(num5 + 1),
				0,
				0
			});
		}
		else
		{
			d.e(new object[]
			{
				(uint)num4,
				(uint)(num5 + 1),
				(ushort)num6,
				(ushort)(num7 + 1)
			});
		}
		A_1.Shapes.b(A_0);
		bd.b(A_0, A_1);
		ushort num11;
		if (A_1.ViewOptions.ShowInPageBreakPreview)
		{
			num11 = (ushort)A_1.l;
		}
		else
		{
			num11 = (ushort)A_1.m;
		}
		A_0.a(new d3("SCL", new object[]
		{
			num11,
			100
		}));
		bd.a(A_0, A_1);
		if (t != null)
		{
			t.a(A_0, "SELECTION");
		}
		A_0.a(new d3("STANDARDWIDTH", new object[]
		{
			(ushort)A_1.DefaultColumnWidth
		}));
		ArrayList arrayList3 = new ArrayList();
		foreach (object obj2 in A_1.MergedRanges.a())
		{
			d5 d2 = (d5)obj2;
			arrayList3.AddRange(new object[]
			{
				(ushort)d2.FirstRowIndex,
				(ushort)d2.LastRowIndex,
				(ushort)d2.FirstColumnIndex,
				(ushort)d2.LastColumnIndex
			});
			if (arrayList3.Count == 4096)
			{
				A_0.a(new cn(new object[]
				{
					1024,
					(object[])arrayList3.ToArray(typeof(object))
				}));
				arrayList3.Clear();
			}
		}
		if (arrayList3.Count > 0)
		{
			A_0.a(new cn(new object[]
			{
				(ushort)(arrayList3.Count / 4),
				(object[])arrayList3.ToArray(typeof(object))
			}));
		}
		if (t != null)
		{
			t.a(A_0, "LABELRANGES");
			t.a(A_0, -11);
			t.a(A_0, "HLINK");
			t.a(A_0, "QUICKTIP");
			t.a(A_0, "DVAL");
			t.a(A_0, "DV");
			t.a(A_0, "SHEETLAYOUT");
			t.a(A_0, "SHEETPROTECTION");
			t.a(A_0, "RANGEPROTECTION");
		}
		A_0.a(new d3("EOF"));
	}

	// Token: 0x06000296 RID: 662 RVA: 0x00015888 File Offset: 0x00014888
	private static void b(bx A_0, ExcelWorksheet A_1)
	{
		WorksheetWindowOptions worksheetWindowOptions = A_1.u;
		if (A_1.Parent.ActiveWorksheet == A_1)
		{
			worksheetWindowOptions |= (WorksheetWindowOptions.SheetSelected | WorksheetWindowOptions.SheetVisible);
		}
		if (A_1.HasSplitOrFreezePanes)
		{
			switch (A_1.Panes.State)
			{
			case PanesState.Frozen:
				worksheetWindowOptions |= WorksheetWindowOptions.FrozenPanes;
				worksheetWindowOptions |= WorksheetWindowOptions.FrozenNoSplit;
				break;
			case PanesState.FrozenSplit:
				worksheetWindowOptions |= WorksheetWindowOptions.FrozenPanes;
				break;
			}
		}
		ushort num = (ushort)A_1.l;
		if (num == 60)
		{
			num = 0;
		}
		ushort num2 = (ushort)A_1.m;
		if (num2 == 60)
		{
			num2 = 0;
		}
		A_0.a(new c(worksheetWindowOptions, A_1.j, A_1.k, (int)num, (int)num2));
	}

	// Token: 0x06000297 RID: 663 RVA: 0x00015928 File Offset: 0x00014928
	private void a(bx A_0, ExcelWorksheet A_1, int A_2)
	{
		ExcelColumn excelColumn = A_1.Columns[A_2];
		if (excelColumn.Width != A_1.DefaultColumnWidth || excelColumn.Collapsed || excelColumn.OutlineLevel != 0 || !excelColumn.IsStyleDefault || excelColumn.Hidden)
		{
			b2 b = (b2)0;
			if (excelColumn.Hidden)
			{
				b |= b2.a;
			}
			if (excelColumn.Collapsed)
			{
				b |= b2.d;
			}
			if (excelColumn.Width != A_1.DefaultColumnWidth)
			{
				b |= b2.b;
			}
			b |= (b2)(excelColumn.OutlineLevel << 8);
			ushort num;
			if (excelColumn.IsStyleDefault)
			{
				num = (ushort)this.a(null);
			}
			else
			{
				num = (ushort)this.a(excelColumn.Style);
			}
			A_0.a(new d3("ColumnInfo", new object[]
			{
				(ushort)A_2,
				(ushort)A_2,
				(ushort)excelColumn.Width,
				num,
				b
			}));
		}
	}

	// Token: 0x06000298 RID: 664 RVA: 0x00015A24 File Offset: 0x00014A24
	private static void a(bx A_0, ExcelWorksheet A_1)
	{
		if (A_1.HasSplitOrFreezePanes)
		{
			WorksheetPanes panes = A_1.Panes;
			int num;
			int num2;
			CellRange.PositionToRowColumn(panes.TopLeftCell, out num, out num2);
			A_0.a(new d3("PANE", new object[]
			{
				(ushort)panes.XSplit,
				(ushort)panes.YSplit,
				(ushort)num,
				(ushort)num2,
				(ushort)panes.ActivePane
			}));
		}
	}

	// Token: 0x06000299 RID: 665 RVA: 0x00015AAC File Offset: 0x00014AAC
	private int a(CellStyle A_0)
	{
		if (A_0 == null)
		{
			return 0;
		}
		d0 d = A_0.Element;
		if (d.a == null)
		{
			this.a(d);
		}
		return d.a.a;
	}

	// Token: 0x0600029A RID: 666 RVA: 0x00015AE0 File Offset: 0x00014AE0
	private void a(d0 A_0)
	{
		fi fi = new fi();
		fi.a = this.l.Add(A_0) + bd.h.Length;
		fi.b = this.o.Add(A_0.n);
		c7 c = (c7)this.o[fi.b];
		if (c.a == -1)
		{
			c.a = this.m.a(c.d);
		}
		fi.b += 5;
		fi.c = this.m.a(A_0.e);
		fi.d = this.m.a(A_0.f);
		for (int i = 0; i < 5; i++)
		{
			fi.e[i] = this.m.a(A_0.o[i]);
		}
		if (A_0.m.Length == 0)
		{
			fi.f = 0;
		}
		else
		{
			fi.f = this.n.Add(A_0.m);
		}
		A_0.a = fi;
	}

	// Token: 0x0600029B RID: 667 RVA: 0x00015BFC File Offset: 0x00014BFC
	private en a(ExcelWorksheet A_0, int A_1, int A_2, int A_3, out ArrayList A_4)
	{
		bool flag = false;
		d5 d;
		object obj;
		a1 a;
		CellStyle cellStyle;
		if (A_2 < A_3)
		{
			ExcelCell excelCell = A_0.Rows[A_1].AllocatedCells[A_2];
			if (excelCell.HasComment)
			{
				excelCell.Comment.b(A_1);
				excelCell.Comment.a(A_2);
			}
			d = (d5)excelCell.MergedRange;
			if (d != null)
			{
				flag = true;
				if (A_1 == d.FirstRowIndex && A_2 == d.FirstColumnIndex)
				{
					obj = d.Value;
					a = d.b();
				}
				else
				{
					obj = null;
					a = null;
				}
				cellStyle = d.c(A_1, A_2);
			}
			else
			{
				obj = excelCell.Value;
				if (obj != null)
				{
					flag = true;
				}
				a = excelCell.FormulaInternal;
				if (a != null)
				{
					flag = true;
				}
				if (!excelCell.IsStyleDefault)
				{
					flag = true;
					cellStyle = excelCell.Style;
				}
				else
				{
					cellStyle = null;
				}
			}
		}
		else
		{
			if (!A_0.Rows[A_1].IsStyleDefault && !A_0.Columns[A_2].IsStyleDefault)
			{
				flag = true;
			}
			d = null;
			obj = null;
			cellStyle = null;
			a = null;
		}
		if (!flag)
		{
			A_4 = null;
			return null;
		}
		cellStyle = CellStyle.a(A_0, A_1, A_2, d, obj, cellStyle);
		int num = this.a(cellStyle);
		return this.a((ushort)A_1, (ushort)A_2, (ushort)num, obj, a, out A_4);
	}

	// Token: 0x0600029C RID: 668 RVA: 0x00015D2C File Offset: 0x00014D2C
	private en a(ushort A_0, ushort A_1, ushort A_2, object A_3, a1 A_4, out ArrayList A_5)
	{
		CellRecordHeader cellRecordHeader = new CellRecordHeader(A_0, A_1, A_2);
		if (A_4 != null)
		{
			A_5 = A_4.d;
			A_4.g();
			return new @do(new object[]
			{
				cellRecordHeader,
				A_4.f,
				A_4.e,
				(ushort)A_4.h.Length,
				A_4.h
			});
		}
		A_5 = null;
		if (A_3 == null || A_3 is DBNull)
		{
			return new d3("Blank", new object[]
			{
				cellRecordHeader
			});
		}
		if (A_3 is Enum)
		{
			A_3 = A_3.ToString();
		}
		string fullName;
		if ((fullName = A_3.GetType().FullName) != null)
		{
			if (ep.p == null)
			{
				ep.p = new Dictionary<string, int>(16)
				{
					{
						"System.Byte",
						0
					},
					{
						"System.SByte",
						1
					},
					{
						"System.Int16",
						2
					},
					{
						"System.UInt16",
						3
					},
					{
						"System.Int64",
						4
					},
					{
						"System.UInt64",
						5
					},
					{
						"System.UInt32",
						6
					},
					{
						"System.Int32",
						7
					},
					{
						"System.Single",
						8
					},
					{
						"System.Double",
						9
					},
					{
						"System.Boolean",
						10
					},
					{
						"System.Char",
						11
					},
					{
						"System.Text.StringBuilder",
						12
					},
					{
						"System.Decimal",
						13
					},
					{
						"System.DateTime",
						14
					},
					{
						"System.String",
						15
					}
				};
			}
			int num;
			if (ep.p.TryGetValue(fullName, out num))
			{
				switch (num)
				{
				case 0:
				case 1:
				case 2:
				case 3:
					A_3 = Convert.ToInt32(A_3, CultureInfo.InvariantCulture);
					break;
				case 4:
				{
					long num2 = (long)A_3;
					if (num2 < -536870912L || num2 > 536870911L)
					{
						A_3 = num2.ToString(CultureInfo.InvariantCulture);
						goto IL_3CD;
					}
					A_3 = Convert.ToInt32(num2, CultureInfo.InvariantCulture);
					break;
				}
				case 5:
				{
					ulong num3 = (ulong)A_3;
					if (num3 > 536870911UL)
					{
						A_3 = num3.ToString(CultureInfo.InvariantCulture);
						goto IL_3CD;
					}
					A_3 = Convert.ToInt32(num3, CultureInfo.InvariantCulture);
					break;
				}
				case 6:
				{
					uint num4 = (uint)A_3;
					if (num4 > 536870911U)
					{
						A_3 = num4.ToString(CultureInfo.InvariantCulture);
						goto IL_3CD;
					}
					A_3 = Convert.ToInt32(num4, CultureInfo.InvariantCulture);
					break;
				}
				case 7:
					break;
				case 8:
					return new c6(cellRecordHeader, bd.a((float)A_3));
				case 9:
					goto IL_323;
				case 10:
					return new d3("BoolErr", new object[]
					{
						cellRecordHeader,
						((bool)A_3) ? 1 : 0,
						0
					});
				case 11:
				case 12:
					A_3 = A_3.ToString();
					goto IL_3CD;
				case 13:
					A_3 = Convert.ToDouble((decimal)A_3);
					goto IL_323;
				case 14:
					A_3 = bd.a((DateTime)A_3, this.j.Use1904DateSystem);
					goto IL_323;
				case 15:
					goto IL_3CD;
				default:
					goto IL_3E5;
				}
				int num5 = (int)A_3;
				if (num5 < -536870912 || num5 > 536870911)
				{
					A_3 = num5.ToString(CultureInfo.InvariantCulture);
					goto IL_3CD;
				}
				return new c6(cellRecordHeader, bd.a(num5));
				IL_323:
				return new d3("Number", new object[]
				{
					cellRecordHeader,
					(double)A_3
				});
				IL_3CD:
				string a_ = (string)A_3;
				return new bs(cellRecordHeader, this.a(a_));
			}
		}
		IL_3E5:
		throw new Exception("Internal error: Data type not supported as cell value.");
	}

	// Token: 0x0600029D RID: 669 RVA: 0x00016128 File Offset: 0x00015128
	private uint a(string A_0)
	{
		return (uint)this.p.Add(new ExcelLongString(A_0));
	}

	// Token: 0x0600029E RID: 670 RVA: 0x0001613C File Offset: 0x0001513C
	private en a(ExcelWorksheet A_0, int A_1, int A_2, int A_3)
	{
		ExcelRow excelRow = A_0.Rows[A_1];
		if (A_3 != -1 || excelRow.Height != A_0.DefaultRowHeight || excelRow.OutlineLevel != 0 || excelRow.Collapsed || !excelRow.IsStyleDefault || excelRow.Hidden)
		{
			ushort num = (ushort)excelRow.Height;
			al al = (al)256;
			if (excelRow.Height != A_0.DefaultRowHeight)
			{
				al |= al.d;
				num &= 32767;
			}
			else
			{
				num |= 32768;
			}
			if (excelRow.Collapsed)
			{
				al |= al.b;
			}
			if (excelRow.Height == 0 || excelRow.Hidden)
			{
				al |= al.c;
			}
			if (!excelRow.IsStyleDefault)
			{
				al |= al.e;
			}
			al |= (al)excelRow.OutlineLevel;
			ushort a_;
			if (excelRow.IsStyleDefault)
			{
				a_ = (ushort)this.a(null);
			}
			else
			{
				a_ = (ushort)this.a(excelRow.Style);
			}
			return new ax((ushort)A_1, (ushort)A_2, (ushort)(A_3 + 1), num, al, a_);
		}
		return null;
	}

	// Token: 0x0600029F RID: 671 RVA: 0x00016238 File Offset: 0x00015238
	private void a(bx A_0, ArrayList A_1, ArrayList A_2)
	{
		du w = this.j.w;
		A_0.a(new d3("BOF", new object[]
		{
			d6.a
		}));
		if (w != null)
		{
			w.a(A_0, "WRITEPROT");
			w.a(A_0, "WRITEACCESS");
			w.a(A_0, "FILESHARING");
			w.a(A_0, "CODEPAGE");
		}
		else
		{
			A_0.a(new d3("CODEPAGE", new object[]
			{
				176,
				4
			}));
		}
		if (w != null)
		{
			if (this.j.x)
			{
				A_0.a(new d3("HASBASIC"));
			}
			w.a(A_0, "WINDOWPROTECT");
		}
		A_0.a(new d3("Protect", new object[]
		{
			cj.b(this.j.Protected)
		}));
		if (w != null)
		{
			w.a(A_0, "OBJECTPROTECT");
		}
		A_0.a(new d3("Window1", new object[]
		{
			120,
			120,
			15135,
			9300,
			w.c | w.d | w.e,
			(ushort)this.j.Worksheets.d(),
			0,
			1,
			600
		}));
		if (w != null)
		{
			w.a(A_0, "HIDEOBJ");
		}
		ushort num;
		if (this.j.Use1904DateSystem)
		{
			num = 1;
		}
		else
		{
			num = 0;
		}
		A_0.a(new d3("DATEMODE", new object[]
		{
			num
		}));
		if (w != null)
		{
			w.a(A_0, "PRECISION");
			w.a(A_0, "REFRESHALL");
			w.a(A_0, "BOOKBOOL");
		}
		foreach (en a_ in bd.e)
		{
			A_0.a(a_);
		}
		foreach (object obj in this.o)
		{
			c7 c = (c7)obj;
			A_0.a(bd.a(c));
			c.a = -1;
		}
		foreach (en a_2 in bd.g)
		{
			A_0.a(a_2);
		}
		for (int k = 164; k < this.n.Count; k++)
		{
			string a_3 = (string)this.n[k];
			A_0.a(new d3("Format", new object[]
			{
				(ushort)k,
				new ExcelLongString(a_3)
			}));
		}
		foreach (en a_4 in bd.h)
		{
			A_0.a(a_4);
		}
		if (this.l.Count > 3979)
		{
			throw new Exception(string.Concat(new object[]
			{
				"Maximum number of cell styles in XLS file is ",
				3979,
				" and your file uses ",
				this.l.Count,
				" different cell styles."
			}));
		}
		foreach (object obj2 in this.l)
		{
			d0 d = (d0)obj2;
			A_0.a(bd.b(d));
			d.a = null;
		}
		foreach (en a_5 in bd.i)
		{
			A_0.a(a_5);
		}
		A_0.a(this.a());
		if (w != null)
		{
			w.a(A_0, "USESELFS");
		}
		for (int n = 0; n < A_1.Count; n++)
		{
			ExcelWorksheet excelWorksheet = (ExcelWorksheet)A_2[n];
			A_0.a(new eg(new ExcelShortString(excelWorksheet.Name), excelWorksheet.Visibility, ((bx)A_1[n]).a(0)));
		}
		if (w != null)
		{
			w.a(A_0, "COUNTRY");
			w.a(A_0, "MSODRAWINGGROUP");
		}
		br[] array5 = bd.a(this.j);
		bd.a(A_0, this.j);
		if (array5.Length > 0)
		{
			for (int num2 = 0; num2 < array5.Length; num2++)
			{
				A_0.a(array5[num2]);
			}
		}
		this.a(A_0);
		en a_6 = null;
		ExcelLongStrings excelLongStrings = new ExcelLongStrings();
		int num3 = 8;
		foreach (object obj3 in this.p)
		{
			ExcelLongString excelLongString = (ExcelLongString)obj3;
			ExcelLongString excelLongString2 = excelLongString;
			while (num3 + excelLongString2.e() > 8224)
			{
				ExcelLongString excelLongString3 = bd.a(ref excelLongString2, 8224 - num3);
				if (excelLongString3 != null)
				{
					excelLongStrings.a.Add(excelLongString3);
				}
				A_0.a(this.a(ref a_6, excelLongStrings));
				excelLongStrings = new ExcelLongStrings();
				num3 = 0;
			}
			excelLongStrings.a.Add(excelLongString2);
			num3 += excelLongString2.e();
		}
		if (num3 > 0)
		{
			A_0.a(this.a(ref a_6, excelLongStrings));
		}
		int count = this.p.Count;
		A_0.a(new b6((count < 8) ? 8 : count, 12, a_6));
		A_0.a(new d3("EOF"));
	}

	// Token: 0x060002A0 RID: 672 RVA: 0x0001686C File Offset: 0x0001586C
	private static ExcelLongString a(ref ExcelLongString A_0, int A_1)
	{
		string text = A_0.a;
		int num;
		int a_;
		if (A_0.a == -1)
		{
			num = (A_1 - 1) / 2;
			a_ = -1;
		}
		else
		{
			num = (A_1 - 3) / 2;
			a_ = text.Length;
		}
		if (num < 1)
		{
			return null;
		}
		A_0 = new ExcelLongString(text.Substring(num), -1);
		return new ExcelLongString(text.Substring(0, num), a_);
	}

	// Token: 0x060002A1 RID: 673 RVA: 0x000168C8 File Offset: 0x000158C8
	private void a(bx A_0)
	{
		if (!this.d())
		{
			return;
		}
		e5 e = new e5();
		ev ev = fj.a(a4.b);
		cm cm = new cm();
		cm.Parent = ev;
		ev.a(cm);
		cm.a(this.j.Worksheets);
		ev ev2 = fj.a(a4.h);
		ev2.Parent = ev;
		ev.a(ev2);
		foreach (fc a_ in this.j.Worksheets.Pictures)
		{
			ev2.a(a_);
		}
		e.a(ev);
		A_0.a(e);
	}

	// Token: 0x060002A2 RID: 674 RVA: 0x00016990 File Offset: 0x00015990
	private d3 a()
	{
		object[] array = new object[this.m.Count * 4];
		for (int i = 0; i < this.m.Count; i++)
		{
			int num = i * 4;
			array[num] = ((Color)this.m[i]).R;
			array[num + 1] = ((Color)this.m[i]).G;
			array[num + 2] = ((Color)this.m[i]).B;
			array[num + 3] = 0;
		}
		return new fk(new object[]
		{
			(ushort)this.m.Count,
			array
		});
	}

	// Token: 0x060002A3 RID: 675 RVA: 0x00016A6C File Offset: 0x00015A6C
	private en a(ref en A_0, ExcelLongStrings A_1)
	{
		if (A_0 == null)
		{
			uint count = (uint)this.p.Count;
			A_0 = new bc(new object[]
			{
				count,
				count,
				A_1
			});
			return A_0;
		}
		return new co(A_1);
	}

	// Token: 0x040001F1 RID: 497
	private const int a = 5;

	// Token: 0x040001F2 RID: 498
	public const int b = 164;

	// Token: 0x040001F3 RID: 499
	private const int c = 536870911;

	// Token: 0x040001F4 RID: 500
	private const int d = -536870912;

	// Token: 0x040001F5 RID: 501
	private static en[] e;

	// Token: 0x040001F6 RID: 502
	private static readonly Color[] f = new Color[]
	{
		Color.FromArgb(0, 0, 0),
		Color.FromArgb(255, 255, 255),
		Color.FromArgb(255, 0, 0),
		Color.FromArgb(0, 255, 0),
		Color.FromArgb(0, 0, 255),
		Color.FromArgb(255, 255, 0),
		Color.FromArgb(255, 0, 255),
		Color.FromArgb(0, 255, 255)
	};

	// Token: 0x040001F7 RID: 503
	private static readonly en[] g = new en[]
	{
		new d3("Format", "05 00 17 00 00 22 24 22 23 2c 23 23 30 5f 29 3b 5c 28 22 24 22 23 2c 23 23 30 5c 29"),
		new d3("Format", "06 00 1c 00 00 22 24 22 23 2c 23 23 30 5f 29 3b 5b 52 65 64 5d 5c 28 22 24 22 23 2c 23 23 30 5c 29"),
		new d3("Format", "07 00 1d 00 00 22 24 22 23 2c 23 23 30 2e 30 30 5f 29 3b 5c 28 22 24 22 23 2c 23 23 30 2e 30 30 5c 29"),
		new d3("Format", "08 00 22 00 00 22 24 22 23 2c 23 23 30 2e 30 30 5f 29 3b 5b 52 65 64 5d 5c 28 22 24 22 23 2c 23 23 30 2e 30 30 5c 29"),
		new d3("Format", "2a 00 32 00 00 5f 28 22 24 22 2a 20 23 2c 23 23 30 5f 29 3b 5f 28 22 24 22 2a 20 5c 28 23 2c 23 23 30 5c 29 3b 5f 28 22 24 22 2a 20 22 2d 22 5f 29 3b 5f 28 40 5f 29"),
		new d3("Format", "29 00 29 00 00 5f 28 2a 20 23 2c 23 23 30 5f 29 3b 5f 28 2a 20 5c 28 23 2c 23 23 30 5c 29 3b 5f 28 2a 20 22 2d 22 5f 29 3b 5f 28 40 5f 29"),
		new d3("Format", "2c 00 3a 00 00 5f 28 22 24 22 2a 20 23 2c 23 23 30 2e 30 30 5f 29 3b 5f 28 22 24 22 2a 20 5c 28 23 2c 23 23 30 2e 30 30 5c 29 3b 5f 28 22 24 22 2a 20 22 2d 22 3f 3f 5f 29 3b 5f 28 40 5f 29"),
		new d3("Format", "2b 00 31 00 00 5f 28 2a 20 23 2c 23 23 30 2e 30 30 5f 29 3b 5f 28 2a 20 5c 28 23 2c 23 23 30 2e 30 30 5c 29 3b 5f 28 2a 20 22 2d 22 3f 3f 5f 29 3b 5f 28 40 5f 29")
	};

	// Token: 0x040001F8 RID: 504
	private static readonly en[] h = new en[]
	{
		new d3("XF", "00 00 00 00 f5 ff 20 00 00 00 00 00 00 00 00 00 00 00 c0 20"),
		new d3("XF", "01 00 00 00 f5 ff 20 00 00 f4 00 00 00 00 00 00 00 00 c0 20"),
		new d3("XF", "01 00 00 00 f5 ff 20 00 00 f4 00 00 00 00 00 00 00 00 c0 20"),
		new d3("XF", "02 00 00 00 f5 ff 20 00 00 f4 00 00 00 00 00 00 00 00 c0 20"),
		new d3("XF", "02 00 00 00 f5 ff 20 00 00 f4 00 00 00 00 00 00 00 00 c0 20"),
		new d3("XF", "00 00 00 00 f5 ff 20 00 00 f4 00 00 00 00 00 00 00 00 c0 20"),
		new d3("XF", "00 00 00 00 f5 ff 20 00 00 f4 00 00 00 00 00 00 00 00 c0 20"),
		new d3("XF", "00 00 00 00 f5 ff 20 00 00 f4 00 00 00 00 00 00 00 00 c0 20"),
		new d3("XF", "00 00 00 00 f5 ff 20 00 00 f4 00 00 00 00 00 00 00 00 c0 20"),
		new d3("XF", "00 00 00 00 f5 ff 20 00 00 f4 00 00 00 00 00 00 00 00 c0 20"),
		new d3("XF", "00 00 00 00 f5 ff 20 00 00 f4 00 00 00 00 00 00 00 00 c0 20"),
		new d3("XF", "00 00 00 00 f5 ff 20 00 00 f4 00 00 00 00 00 00 00 00 c0 20"),
		new d3("XF", "00 00 00 00 f5 ff 20 00 00 f4 00 00 00 00 00 00 00 00 c0 20"),
		new d3("XF", "00 00 00 00 f5 ff 20 00 00 f4 00 00 00 00 00 00 00 00 c0 20"),
		new d3("XF", "00 00 00 00 f5 ff 20 00 00 f4 00 00 00 00 00 00 00 00 c0 20"),
		new d3("XF", "00 00 00 00 01 00 20 00 00 00 00 00 00 00 00 00 00 00 c0 20"),
		new d3("XF", "01 00 2b 00 f5 ff 20 00 00 f8 00 00 00 00 00 00 00 00 c0 20"),
		new d3("XF", "01 00 29 00 f5 ff 20 00 00 f8 00 00 00 00 00 00 00 00 c0 20"),
		new d3("XF", "01 00 2c 00 f5 ff 20 00 00 f8 00 00 00 00 00 00 00 00 c0 20"),
		new d3("XF", "01 00 2a 00 f5 ff 20 00 00 f8 00 00 00 00 00 00 00 00 c0 20"),
		new d3("XF", "01 00 09 00 f5 ff 20 00 00 f8 00 00 00 00 00 00 00 00 c0 20")
	};

	// Token: 0x040001F9 RID: 505
	private static readonly en[] i = new en[]
	{
		new di("10 80 03 ff"),
		new di("11 80 06 ff"),
		new di("12 80 04 ff"),
		new di("13 80 07 ff"),
		new di("00 80 00 ff"),
		new di("14 80 05 ff")
	};

	// Token: 0x040001FA RID: 506
	private ExcelFile j;

	// Token: 0x040001FB RID: 507
	private bx k;

	// Token: 0x040001FC RID: 508
	private ArrayList l;

	// Token: 0x040001FD RID: 509
	private bd.a m;

	// Token: 0x040001FE RID: 510
	private dw n;

	// Token: 0x040001FF RID: 511
	private cr o;

	// Token: 0x04000200 RID: 512
	private cr p;

	// Token: 0x04000201 RID: 513
	private string q;

	// Token: 0x02000047 RID: 71
	private class a : cr
	{
		// Token: 0x060002A4 RID: 676 RVA: 0x00016AB8 File Offset: 0x00015AB8
		public int a(Color A_0)
		{
			if (A_0.ToArgb() == Color.Black.ToArgb())
			{
				return bd.f.Length;
			}
			int num = base.Add(A_0);
			if (num > 56)
			{
				throw new Exception("Maximum number of colors in XLS file is: " + 56);
			}
			return num + bd.f.Length;
		}

		// Token: 0x060002A5 RID: 677 RVA: 0x00016B15 File Offset: 0x00015B15
		public virtual int a(object A_0)
		{
			throw new Exception("Internal error: use AddColor() instead.");
		}
	}
}
