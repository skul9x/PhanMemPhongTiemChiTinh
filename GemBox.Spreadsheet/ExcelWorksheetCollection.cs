using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;

namespace GemBox.Spreadsheet
{
	// Token: 0x02000123 RID: 291
	public sealed class ExcelWorksheetCollection : IEnumerable<ExcelWorksheet>
	{
		// Token: 0x06000953 RID: 2387 RVA: 0x0003F3A5 File Offset: 0x0003E3A5
		internal ExcelWorksheetCollection(ExcelFile A_0)
		{
			this.a = A_0;
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000954 RID: 2388 RVA: 0x0003F3D5 File Offset: 0x0003E3D5
		internal List<fc> Pictures
		{
			get
			{
				return this.d;
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000955 RID: 2389 RVA: 0x0003F3DD File Offset: 0x0003E3DD
		internal string[] SheetNames
		{
			get
			{
				List<ExcelWorksheet> list = this.b;
				if (ExcelWorksheetCollection.g == null)
				{
					ExcelWorksheetCollection.g = new Converter<ExcelWorksheet, string>(ExcelWorksheetCollection.a);
				}
				return list.ConvertAll<string>(ExcelWorksheetCollection.g).ToArray();
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x06000956 RID: 2390 RVA: 0x0003F40C File Offset: 0x0003E40C
		internal List<ushort> SheetIndexes
		{
			get
			{
				return this.c;
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x06000957 RID: 2391 RVA: 0x0003F414 File Offset: 0x0003E414
		internal ExcelFile Parent
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000043 RID: 67
		public ExcelWorksheet this[int index]
		{
			get
			{
				return this.b[index];
			}
		}

		// Token: 0x17000044 RID: 68
		public ExcelWorksheet this[string name]
		{
			get
			{
				ExcelWorksheetCollection.a a = new ExcelWorksheetCollection.a();
				a.a = name;
				ExcelWorksheet excelWorksheet = this.b.Find(new Predicate<ExcelWorksheet>(a.a));
				if (excelWorksheet != null)
				{
					return excelWorksheet;
				}
				throw new ArgumentOutOfRangeException("name", a.a, "No worksheet with specified name.");
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x0600095A RID: 2394 RVA: 0x0003F478 File Offset: 0x0003E478
		// (set) Token: 0x0600095B RID: 2395 RVA: 0x0003F4A3 File Offset: 0x0003E4A3
		public ExcelWorksheet ActiveWorksheet
		{
			get
			{
				if (this.e == null && this.b.Count > 0)
				{
					this.e = this[0];
				}
				return this.e;
			}
			set
			{
				this.e = value;
				if (this.d() >= 5)
				{
					this.e = this[0];
				}
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x0600095C RID: 2396 RVA: 0x0003F4C2 File Offset: 0x0003E4C2
		public int Count
		{
			get
			{
				return this.b.Count;
			}
		}

		// Token: 0x0600095D RID: 2397 RVA: 0x0003F4CF File Offset: 0x0003E4CF
		public ExcelWorksheet Add(string worksheetName)
		{
			return this.a(worksheetName, this.b.Count);
		}

		// Token: 0x0600095E RID: 2398 RVA: 0x0003F4E3 File Offset: 0x0003E4E3
		public ExcelWorksheet AddCopy(string destinationWorksheetName, ExcelWorksheet sourceWorksheet)
		{
			return this.a(destinationWorksheetName, this.b.Count, sourceWorksheet);
		}

		// Token: 0x0600095F RID: 2399 RVA: 0x0003F4F8 File Offset: 0x0003E4F8
		public IEnumerator<ExcelWorksheet> GetEnumerator()
		{
			return this.b.GetEnumerator();
		}

		// Token: 0x06000960 RID: 2400 RVA: 0x0003F50A File Offset: 0x0003E50A
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x06000961 RID: 2401 RVA: 0x0003F514 File Offset: 0x0003E514
		internal ushort b(string A_0)
		{
			ushort num = this.c(A_0);
			if (!this.c.Contains(num))
			{
				this.c.Add(num);
				return (ushort)(this.c.Count - 1);
			}
			for (int i = 0; i < this.c.Count; i++)
			{
				ushort num2 = this.c[i];
				if (num == num2)
				{
					return (ushort)i;
				}
			}
			return 0;
		}

		// Token: 0x06000962 RID: 2402 RVA: 0x0003F580 File Offset: 0x0003E580
		internal ushort c(string A_0)
		{
			ushort num = 0;
			foreach (ExcelWorksheet excelWorksheet in this.b)
			{
				if (excelWorksheet.Name == A_0)
				{
					return num;
				}
				num += 1;
			}
			return 0;
		}

		// Token: 0x06000963 RID: 2403 RVA: 0x0003F5E8 File Offset: 0x0003E5E8
		internal ExcelWorksheet a(string A_0, int A_1, ExcelWorksheet A_2)
		{
			this.a(A_0);
			ExcelWorksheet excelWorksheet = new ExcelWorksheet(A_0, this, A_2);
			this.b.Insert(A_1, excelWorksheet);
			if (A_2.ParentExcelFile != excelWorksheet.ParentExcelFile)
			{
				excelWorksheet.ParentExcelFile.a(A_2.ParentExcelFile);
			}
			return excelWorksheet;
		}

		// Token: 0x06000964 RID: 2404 RVA: 0x0003F634 File Offset: 0x0003E634
		internal void b(ExcelWorksheet A_0)
		{
			if (this.e == A_0)
			{
				this.e = null;
			}
			ushort num = this.c(A_0.Name);
			for (int i = 0; i < this.c.Count; i++)
			{
				ushort num2 = this.c[i];
				if (num2 > num)
				{
					this.c[i] = num2 - 1;
				}
			}
			this.b.Remove(A_0);
		}

		// Token: 0x06000965 RID: 2405 RVA: 0x0003F6A4 File Offset: 0x0003E6A4
		internal int d()
		{
			if (this.Count == 0)
			{
				throw new Exception("Workbook must contain at least one worksheet. Use ExcelFile.Worksheets.Add() method to create a new worksheet.");
			}
			for (int i = 0; i < this.Count; i++)
			{
				if (this[i] == this.e)
				{
					return i;
				}
			}
			throw new Exception("Internal: Can't find ActiveWorksheet.");
		}

		// Token: 0x06000966 RID: 2406 RVA: 0x0003F6F0 File Offset: 0x0003E6F0
		internal void a(string A_0)
		{
			foreach (ExcelWorksheet excelWorksheet in this.b)
			{
				if (string.Compare(excelWorksheet.Name, A_0, true, CultureInfo.InvariantCulture) == 0)
				{
					throw new ArgumentException("Provided worksheet name is not unique.", "worksheetName");
				}
			}
		}

		// Token: 0x06000967 RID: 2407 RVA: 0x0003F760 File Offset: 0x0003E760
		internal ExcelWorksheet a(string A_0, int A_1)
		{
			this.a(A_0);
			ExcelWorksheet excelWorksheet = new ExcelWorksheet(A_0, this);
			this.b.Insert(A_1, excelWorksheet);
			return excelWorksheet;
		}

		// Token: 0x06000968 RID: 2408 RVA: 0x0003F78A File Offset: 0x0003E78A
		internal int c(ExcelWorksheet A_0)
		{
			return this.b.IndexOf(A_0);
		}

		// Token: 0x06000969 RID: 2409 RVA: 0x0003F798 File Offset: 0x0003E798
		[CompilerGenerated]
		private static string a(ExcelWorksheet A_0)
		{
			return A_0.Name;
		}

		// Token: 0x04000663 RID: 1635
		private readonly ExcelFile a;

		// Token: 0x04000664 RID: 1636
		private readonly List<ExcelWorksheet> b = new List<ExcelWorksheet>();

		// Token: 0x04000665 RID: 1637
		private readonly List<ushort> c = new List<ushort>();

		// Token: 0x04000666 RID: 1638
		private readonly List<fc> d = new List<fc>();

		// Token: 0x04000667 RID: 1639
		private ExcelWorksheet e;

		// Token: 0x04000668 RID: 1640
		internal List<string> f;

		// Token: 0x04000669 RID: 1641
		[CompilerGenerated]
		private static Converter<ExcelWorksheet, string> g;

		// Token: 0x02000124 RID: 292
		[CompilerGenerated]
		private sealed class a
		{
			// Token: 0x0600096B RID: 2411 RVA: 0x0003F7A8 File Offset: 0x0003E7A8
			public bool a(ExcelWorksheet A_0)
			{
				return string.Equals(A_0.Name, this.a, StringComparison.Ordinal);
			}

			// Token: 0x0400066A RID: 1642
			public string a;
		}
	}
}
