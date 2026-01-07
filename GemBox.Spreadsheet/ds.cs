using System;
using System.Text;
using GemBox.Spreadsheet;

// Token: 0x0200002C RID: 44
internal abstract class ds : ah
{
	// Token: 0x060001D2 RID: 466 RVA: 0x0000E91F File Offset: 0x0000D91F
	protected ds(b0 A_0, ExcelFile A_1) : base(A_0, A_1)
	{
	}

	// Token: 0x060001D3 RID: 467 RVA: 0x0000E92C File Offset: 0x0000D92C
	protected new static string a(string A_0, char A_1, ref int A_2)
	{
		if (A_2 == A_0.Length)
		{
			return "";
		}
		if (A_0[A_2] == '$')
		{
			A_2++;
		}
		StringBuilder stringBuilder = new StringBuilder(A_0.Length);
		bool flag = false;
		while (A_2 < A_0.Length)
		{
			char c = A_0[A_2];
			if (c == '\'')
			{
				if (!flag)
				{
					flag = true;
				}
				else if (A_2 + 1 < A_0.Length)
				{
					if (A_0[A_2 + 1] != '\'')
					{
						flag = false;
					}
					else
					{
						A_2++;
						stringBuilder.Append(A_0[A_2]);
					}
				}
			}
			else
			{
				if (c == A_1 && !flag)
				{
					break;
				}
				stringBuilder.Append(c);
			}
			A_2++;
		}
		return stringBuilder.ToString();
	}

	// Token: 0x060001D4 RID: 468 RVA: 0x0000E9DC File Offset: 0x0000D9DC
	protected new static string a(ds.d A_0)
	{
		switch (A_0)
		{
		case ds.d.b:
			return "table";
		case ds.d.c:
			return "table-column";
		case ds.d.d:
			return "table-row";
		case ds.d.e:
			return "table-cell";
		default:
			throw new SpreadsheetException("Error: Unknown style family type!");
		}
	}

	// Token: 0x060001D5 RID: 469 RVA: 0x0000EA28 File Offset: 0x0000DA28
	protected new static ds.d a(string A_0)
	{
		if (A_0 != null)
		{
			if (A_0 == "table")
			{
				return ds.d.b;
			}
			if (A_0 == "table-column")
			{
				return ds.d.c;
			}
			if (A_0 == "table-row")
			{
				return ds.d.d;
			}
			if (A_0 == "table-cell")
			{
				return ds.d.e;
			}
		}
		return ds.d.a;
	}

	// Token: 0x04000172 RID: 370
	public new const string a = "/META-INF/manifest.xml";

	// Token: 0x04000173 RID: 371
	public new const string b = "urn:oasis:names:tc:opendocument:xmlns:";

	// Token: 0x04000174 RID: 372
	public const string c = "urn:oasis:names:tc:opendocument:xmlns:manifest:1.0";

	// Token: 0x04000175 RID: 373
	protected const string d = "urn:oasis:names:tc:opendocument:xmlns:meta:1.0";

	// Token: 0x04000176 RID: 374
	public const string e = "application/vnd.oasis.opendocument.spreadsheet";

	// Token: 0x04000177 RID: 375
	public const string f = "/";

	// Token: 0x04000178 RID: 376
	public const string g = "/content.xml";

	// Token: 0x04000179 RID: 377
	public const string h = "/styles.xml";

	// Token: 0x0400017A RID: 378
	public const string i = "/settings.xml";

	// Token: 0x0400017B RID: 379
	public const string j = "/meta.xml";

	// Token: 0x0400017C RID: 380
	public const string k = "/mimetype";

	// Token: 0x0400017D RID: 381
	protected static int[,] l = new int[,]
	{
		{
			216,
			279,
			1
		},
		{
			297,
			420,
			8
		},
		{
			210,
			297,
			9
		},
		{
			148,
			210,
			11
		}
	};

	// Token: 0x0200002D RID: 45
	protected enum d
	{
		// Token: 0x0400017F RID: 383
		a = -1,
		// Token: 0x04000180 RID: 384
		b,
		// Token: 0x04000181 RID: 385
		c,
		// Token: 0x04000182 RID: 386
		d,
		// Token: 0x04000183 RID: 387
		e
	}

	// Token: 0x0200002E RID: 46
	protected class f
	{
		// Token: 0x060001D7 RID: 471 RVA: 0x0000EA92 File Offset: 0x0000DA92
		public f(ds.d A_0)
		{
			this.a = A_0;
		}

		// Token: 0x060001D8 RID: 472 RVA: 0x0000EAA1 File Offset: 0x0000DAA1
		private f(ds.d A_0, CellStyle A_1, ds.c A_2, ds.e A_3) : this(A_0)
		{
			this.b = A_1;
			this.c = A_2;
			this.d = A_3;
		}

		// Token: 0x060001D9 RID: 473 RVA: 0x0000EAC0 File Offset: 0x0000DAC0
		public f(ExcelWorksheet A_0) : this(ds.d.b, null, null, new ds.e(A_0))
		{
		}

		// Token: 0x060001DA RID: 474 RVA: 0x0000EAD1 File Offset: 0x0000DAD1
		public f(ExcelColumnRowBase A_0) : this((A_0 is ExcelRow) ? ds.d.d : ds.d.c, A_0.Style, (A_0 is ExcelRow) ? new ds.c((ExcelRow)A_0) : new ds.c((ExcelColumn)A_0), null)
		{
		}

		// Token: 0x060001DB RID: 475 RVA: 0x0000EB0C File Offset: 0x0000DB0C
		public f(ExcelCell A_0) : this(A_0.Style)
		{
		}

		// Token: 0x060001DC RID: 476 RVA: 0x0000EB1A File Offset: 0x0000DB1A
		public f(CellStyle A_0) : this(ds.d.e, A_0, null, null)
		{
		}

		// Token: 0x060001DD RID: 477 RVA: 0x0000EB28 File Offset: 0x0000DB28
		public virtual int a()
		{
			return (int)(this.a ^ (ds.d)((this.b == null) ? 0 : this.b.Element.GetHashCode()) ^ (ds.d)((this.c == null) ? 0 : this.c.GetHashCode()) ^ (ds.d)((this.d == null) ? 0 : this.d.GetHashCode()));
		}

		// Token: 0x060001DE RID: 478 RVA: 0x0000EB88 File Offset: 0x0000DB88
		public virtual bool a(object A_0)
		{
			ds.f f = A_0 as ds.f;
			return f != null && this.a == f.a && (this.b == f.b || (this.b != null && f.b != null && object.Equals(this.b.Element, f.b.Element))) && object.Equals(this.c, f.c) && object.Equals(this.d, f.d);
		}

		// Token: 0x04000184 RID: 388
		public ds.d a;

		// Token: 0x04000185 RID: 389
		public CellStyle b;

		// Token: 0x04000186 RID: 390
		public ds.c c;

		// Token: 0x04000187 RID: 391
		public ds.e d;
	}

	// Token: 0x0200002F RID: 47
	protected class c
	{
		// Token: 0x060001DF RID: 479 RVA: 0x0000EC0E File Offset: 0x0000DC0E
		public c()
		{
		}

		// Token: 0x060001E0 RID: 480 RVA: 0x0000EC16 File Offset: 0x0000DC16
		private c(e2 A_0, bool A_1)
		{
			this.a = A_0;
			this.b = A_1;
		}

		// Token: 0x060001E1 RID: 481 RVA: 0x0000EC2C File Offset: 0x0000DC2C
		public c(ExcelRow A_0) : this(new e2((double)A_0.Height, 6), A_0.Parent.Parent.HorizontalPageBreaks.a(A_0.Index))
		{
		}

		// Token: 0x060001E2 RID: 482 RVA: 0x0000EC5C File Offset: 0x0000DC5C
		public c(ExcelColumn A_0) : this(new e2((double)A_0.Width, 8), A_0.Parent.Parent.VerticalPageBreaks.a(A_0.Index))
		{
		}

		// Token: 0x060001E3 RID: 483 RVA: 0x0000EC8C File Offset: 0x0000DC8C
		public virtual int a()
		{
			return ((this.a == null) ? 0 : this.a.GetHashCode()) ^ this.b.GetHashCode();
		}

		// Token: 0x060001E4 RID: 484 RVA: 0x0000ECB0 File Offset: 0x0000DCB0
		public virtual bool a(object A_0)
		{
			ds.c c = A_0 as ds.c;
			return c != null && object.Equals(this.a, c.a) && this.b == c.b;
		}

		// Token: 0x04000188 RID: 392
		public e2 a;

		// Token: 0x04000189 RID: 393
		public bool b;
	}

	// Token: 0x02000030 RID: 48
	protected class e
	{
		// Token: 0x060001E5 RID: 485 RVA: 0x0000ECEA File Offset: 0x0000DCEA
		public e()
		{
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x0000ECF9 File Offset: 0x0000DCF9
		private e(string A_0, bool A_1)
		{
			this.a = A_0;
			this.b = A_1;
		}

		// Token: 0x060001E7 RID: 487 RVA: 0x0000ED16 File Offset: 0x0000DD16
		public e(ExcelWorksheet A_0) : this(null, A_0.Visibility == SheetVisibility.Visible)
		{
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x0000ED28 File Offset: 0x0000DD28
		public virtual int a()
		{
			return ((this.a == null) ? 0 : this.a.GetHashCode()) ^ this.b.GetHashCode();
		}

		// Token: 0x060001E9 RID: 489 RVA: 0x0000ED4C File Offset: 0x0000DD4C
		public virtual bool a(object A_0)
		{
			ds.e e = A_0 as ds.e;
			return e != null && this.a == e.a && this.b == e.b;
		}

		// Token: 0x0400018A RID: 394
		public string a;

		// Token: 0x0400018B RID: 395
		public bool b = true;
	}

	// Token: 0x02000031 RID: 49
	protected class g
	{
		// Token: 0x060001EA RID: 490 RVA: 0x0000ED86 File Offset: 0x0000DD86
		public virtual int b()
		{
			return ((this.a == null) ? 0 : this.a.GetHashCode()) ^ ((this.b == null) ? 0 : this.b.GetHashCode());
		}

		// Token: 0x060001EB RID: 491 RVA: 0x0000EDB8 File Offset: 0x0000DDB8
		public virtual bool a(object A_0)
		{
			ds.g g = A_0 as ds.g;
			return g != null && this.a == g.a && object.Equals(this.b, g.b);
		}

		// Token: 0x0400018C RID: 396
		public string a;

		// Token: 0x0400018D RID: 397
		public SheetHeaderFooter b;
	}

	// Token: 0x02000032 RID: 50
	protected new static class a
	{
		// Token: 0x060001ED RID: 493 RVA: 0x0000EE00 File Offset: 0x0000DE00
		public static string a(string A_0)
		{
			bool flag = false;
			foreach (char c in A_0)
			{
				if (!char.IsLetterOrDigit(c))
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				StringBuilder stringBuilder = new StringBuilder(A_0.Length * 2);
				stringBuilder.Append('\'');
				foreach (char c2 in A_0)
				{
					if (c2 == '\'')
					{
						stringBuilder.Append('\'');
					}
					stringBuilder.Append(c2);
				}
				stringBuilder.Append('\'');
				return stringBuilder.ToString();
			}
			return A_0;
		}

		// Token: 0x060001EE RID: 494 RVA: 0x0000EE9B File Offset: 0x0000DE9B
		public static string a(string A_0, AnchorCell A_1)
		{
			return ds.a.a(A_0) + "." + ExcelColumnCollection.ColumnIndexToName(A_1.Column.Index) + ExcelRowCollection.RowIndexToName(A_1.Row.Index);
		}

		// Token: 0x060001EF RID: 495 RVA: 0x0000EED0 File Offset: 0x0000DED0
		public static string[] a(CellRange A_0)
		{
			string str = '$' + ds.a.a(A_0.Parent.Name) + '.';
			string text = string.Concat(new object[]
			{
				'$',
				ExcelColumnCollection.ColumnIndexToName(A_0.FirstColumnIndex),
				'$',
				ExcelRowCollection.RowIndexToName(A_0.FirstRowIndex)
			});
			string text2 = string.Concat(new object[]
			{
				'$',
				ExcelColumnCollection.ColumnIndexToName(A_0.LastColumnIndex),
				'$',
				ExcelRowCollection.RowIndexToName(A_0.LastRowIndex)
			});
			return new string[]
			{
				str + text2,
				str + text + ((text == text2) ? "" : (":." + text2))
			};
		}
	}

	// Token: 0x02000033 RID: 51
	protected new class b
	{
		// Token: 0x060001F0 RID: 496 RVA: 0x0000EFBE File Offset: 0x0000DFBE
		public b(string A_0) : this(A_0, '.')
		{
		}

		// Token: 0x060001F1 RID: 497 RVA: 0x0000EFC9 File Offset: 0x0000DFC9
		public b(string A_0, char A_1)
		{
			this.e = A_0;
			this.a = this.b(A_1);
			this.b = this.a(A_1);
			this.b(A_1);
			this.c = this.a(A_1);
		}

		// Token: 0x060001F2 RID: 498 RVA: 0x0000F007 File Offset: 0x0000E007
		public string b()
		{
			return this.a;
		}

		// Token: 0x060001F3 RID: 499 RVA: 0x0000F00F File Offset: 0x0000E00F
		public string c()
		{
			return this.b;
		}

		// Token: 0x060001F4 RID: 500 RVA: 0x0000F017 File Offset: 0x0000E017
		public string a()
		{
			if (this.c != null)
			{
				return this.c;
			}
			return this.b;
		}

		// Token: 0x060001F5 RID: 501 RVA: 0x0000F02E File Offset: 0x0000E02E
		private string b(char A_0)
		{
			return ds.a(this.e, A_0, ref this.d);
		}

		// Token: 0x060001F6 RID: 502 RVA: 0x0000F044 File Offset: 0x0000E044
		private string a(char A_0)
		{
			if (this.d == this.e.Length)
			{
				return null;
			}
			if (this.e[this.d] == A_0)
			{
				this.d++;
			}
			StringBuilder stringBuilder = new StringBuilder(4);
			while (this.d < this.e.Length)
			{
				char c = this.e[this.d];
				if (c == '.' || c == ':')
				{
					this.d++;
					break;
				}
				if (c != '$')
				{
					stringBuilder.Append(c);
				}
				this.d++;
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0400018E RID: 398
		private string a;

		// Token: 0x0400018F RID: 399
		private string b;

		// Token: 0x04000190 RID: 400
		private string c;

		// Token: 0x04000191 RID: 401
		private int d;

		// Token: 0x04000192 RID: 402
		private string e;
	}
}
