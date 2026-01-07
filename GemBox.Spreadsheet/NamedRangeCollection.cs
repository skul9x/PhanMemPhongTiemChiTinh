using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;

namespace GemBox.Spreadsheet
{
	// Token: 0x02000125 RID: 293
	public sealed class NamedRangeCollection : IEnumerable<NamedRange>
	{
		// Token: 0x17000047 RID: 71
		// (get) Token: 0x0600096C RID: 2412 RVA: 0x0003F7BC File Offset: 0x0003E7BC
		internal string[] Names
		{
			get
			{
				List<NamedRange> list = this.e;
				if (NamedRangeCollection.f == null)
				{
					NamedRangeCollection.f = new Converter<NamedRange, string>(NamedRangeCollection.a);
				}
				return list.ConvertAll<string>(NamedRangeCollection.f).ToArray();
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x0600096D RID: 2413 RVA: 0x0003F7EB File Offset: 0x0003E7EB
		public int Count
		{
			get
			{
				return this.e.Count;
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x0600096E RID: 2414 RVA: 0x0003F7F8 File Offset: 0x0003E7F8
		internal List<NamedRange> NamedRanges
		{
			get
			{
				return this.e;
			}
		}

		// Token: 0x0600096F RID: 2415 RVA: 0x0003F800 File Offset: 0x0003E800
		internal NamedRangeCollection(ExcelWorksheet A_0)
		{
			this.d = A_0;
		}

		// Token: 0x06000970 RID: 2416 RVA: 0x0003F81C File Offset: 0x0003E81C
		internal NamedRangeCollection(ExcelWorksheet A_0, NamedRangeCollection A_1) : this(A_0)
		{
			for (int i = 0; i < A_1.NamedRanges.Count; i++)
			{
				NamedRange namedRange = A_1.NamedRanges[i];
				CellRange a_ = new CellRange(A_0, namedRange.Range.FirstRowIndex, namedRange.Range.FirstColumnIndex, namedRange.Range.LastRowIndex, namedRange.Range.LastColumnIndex);
				bool a_2 = A_0.Parent != A_1.d.Parent && namedRange.GlobalName;
				this.a(namedRange.Options, namedRange.Name, a_, a_2);
			}
		}

		// Token: 0x06000971 RID: 2417 RVA: 0x0003F8BA File Offset: 0x0003E8BA
		public void Add(string name, CellRange range)
		{
			this.a(NamedRangeCollection.c, name, range, false);
		}

		// Token: 0x06000972 RID: 2418 RVA: 0x0003F8CA File Offset: 0x0003E8CA
		public void Add(string name, CellRange range, bool globalName)
		{
			this.a(NamedRangeCollection.c, name, range, globalName);
		}

		// Token: 0x1700004A RID: 74
		public NamedRange this[int index]
		{
			get
			{
				return this.e[index];
			}
		}

		// Token: 0x1700004B RID: 75
		public NamedRange this[string name]
		{
			get
			{
				NamedRangeCollection.a a = new NamedRangeCollection.a();
				a.a = name;
				return this.e.Find(new Predicate<NamedRange>(a.a));
			}
		}

		// Token: 0x06000975 RID: 2421 RVA: 0x0003F919 File Offset: 0x0003E919
		public void SetPrintArea(CellRange range)
		{
			this.a("_xlnm.Print_Area");
			if (range != null)
			{
				this.Add("_xlnm.Print_Area", range);
			}
		}

		// Token: 0x06000976 RID: 2422 RVA: 0x0003F935 File Offset: 0x0003E935
		public void SetPrintTitles(ExcelRow startRow, int numberOfRows)
		{
			this.SetPrintTitles(startRow, numberOfRows, null, 0);
		}

		// Token: 0x06000977 RID: 2423 RVA: 0x0003F941 File Offset: 0x0003E941
		public void SetPrintTitles(ExcelColumn startColumn, int numberOfColumns)
		{
			this.SetPrintTitles(null, 0, startColumn, numberOfColumns);
		}

		// Token: 0x06000978 RID: 2424 RVA: 0x0003F950 File Offset: 0x0003E950
		public void SetPrintTitles(ExcelRow startRow, int numberOfRows, ExcelColumn startColumn, int numberOfColumns)
		{
			if (numberOfRows <= 0)
			{
				startRow = null;
			}
			if (numberOfColumns <= 0)
			{
				startColumn = null;
			}
			this.a("_xlnm.Print_Titles");
			if (startRow != null || startColumn != null)
			{
				string str = (startColumn == null) ? string.Empty : string.Concat(new object[]
				{
					'\'',
					this.d.Name,
					"'!$",
					ExcelColumnCollection.ColumnIndexToName(startColumn.Index),
					":$",
					ExcelColumnCollection.ColumnIndexToName(startColumn.Index + numberOfColumns - 1)
				});
				string str2 = (startRow == null) ? string.Empty : string.Concat(new object[]
				{
					'\'',
					this.d.Name,
					"'!$",
					ExcelRowCollection.RowIndexToName(startRow.Index),
					":$",
					ExcelRowCollection.RowIndexToName(startRow.Index + numberOfRows - 1)
				});
				this.d.ParentExcelFile.DefinedNames.AddDefinedName("_xlnm.Print_Titles", str + ((str2 != string.Empty && str != string.Empty) ? "," : string.Empty) + str2, this.d.Parent.c(this.d));
			}
		}

		// Token: 0x06000979 RID: 2425 RVA: 0x0003FA9F File Offset: 0x0003EA9F
		public IEnumerator<NamedRange> GetEnumerator()
		{
			return this.e.GetEnumerator();
		}

		// Token: 0x0600097A RID: 2426 RVA: 0x0003FAB1 File Offset: 0x0003EAB1
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x0600097B RID: 2427 RVA: 0x0003FAB9 File Offset: 0x0003EAB9
		internal void a(object[] A_0, string A_1, CellRange A_2, bool A_3)
		{
			this.e.Add(new NamedRange(this, this.e.Count, A_0, A_1, A_2, A_3));
		}

		// Token: 0x0600097C RID: 2428 RVA: 0x0003FADC File Offset: 0x0003EADC
		internal void a(int A_0)
		{
			this.e.RemoveAt(A_0);
			this.b(A_0);
		}

		// Token: 0x0600097D RID: 2429 RVA: 0x0003FAF4 File Offset: 0x0003EAF4
		internal void b(int A_0)
		{
			for (int i = A_0; i < this.NamedRanges.Count; i++)
			{
				NamedRange namedRange = this.NamedRanges[i];
				namedRange.e = i;
			}
		}

		// Token: 0x0600097E RID: 2430 RVA: 0x0003FB2C File Offset: 0x0003EB2C
		private void a(string A_0)
		{
			NamedRangeCollection.b b = new NamedRangeCollection.b();
			b.a = A_0;
			int num = this.e.FindIndex(new Predicate<NamedRange>(b.a));
			if (num >= 0)
			{
				this.e.RemoveAt(num);
				return;
			}
			Regex regex = new Regex("^'?" + this.d.Name + "'?!", RegexOptions.CultureInvariant);
			DefinedNameCollection definedNames = this.d.ParentExcelFile.DefinedNames;
			int num2 = 0;
			bool flag = false;
			foreach (DefinedName definedName in definedNames)
			{
				if (definedName.Name == b.a && regex.IsMatch(definedName.Value))
				{
					flag = true;
					break;
				}
				num2++;
			}
			if (flag)
			{
				definedNames.RemoveDefinedNameAt(num2);
			}
		}

		// Token: 0x0600097F RID: 2431 RVA: 0x0003FC20 File Offset: 0x0003EC20
		[CompilerGenerated]
		private static string a(NamedRange A_0)
		{
			return A_0.Name;
		}

		// Token: 0x0400066B RID: 1643
		private const string a = "_xlnm.Print_Area";

		// Token: 0x0400066C RID: 1644
		private const string b = "_xlnm.Print_Titles";

		// Token: 0x0400066D RID: 1645
		private static readonly object[] c = new object[0];

		// Token: 0x0400066E RID: 1646
		private readonly ExcelWorksheet d;

		// Token: 0x0400066F RID: 1647
		private readonly List<NamedRange> e = new List<NamedRange>();

		// Token: 0x04000670 RID: 1648
		[CompilerGenerated]
		private static Converter<NamedRange, string> f;

		// Token: 0x02000127 RID: 295
		[CompilerGenerated]
		private sealed class a
		{
			// Token: 0x06000989 RID: 2441 RVA: 0x0003FCAE File Offset: 0x0003ECAE
			public bool a(NamedRange A_0)
			{
				return string.Equals(A_0.Name, this.a, StringComparison.Ordinal);
			}

			// Token: 0x04000677 RID: 1655
			public string a;
		}

		// Token: 0x02000128 RID: 296
		[CompilerGenerated]
		private sealed class b
		{
			// Token: 0x0600098B RID: 2443 RVA: 0x0003FCCA File Offset: 0x0003ECCA
			public bool a(NamedRange A_0)
			{
				return A_0.Name == this.a;
			}

			// Token: 0x04000678 RID: 1656
			public string a;
		}
	}
}
