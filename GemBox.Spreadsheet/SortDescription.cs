using System;
using System.Runtime.CompilerServices;

namespace GemBox.Spreadsheet
{
	// Token: 0x0200016F RID: 367
	public sealed class SortDescription
	{
		// Token: 0x06000BBE RID: 3006 RVA: 0x00045F52 File Offset: 0x00044F52
		public SortDescription(int columnRangeIndex) : this(columnRangeIndex, true)
		{
		}

		// Token: 0x06000BBF RID: 3007 RVA: 0x00045F5C File Offset: 0x00044F5C
		public SortDescription(int columnRangeIndex, bool isAscending)
		{
			if (columnRangeIndex < 0)
			{
				throw new ArgumentOutOfRangeException("columnRangeIndex", columnRangeIndex, "Value should be positive.");
			}
			this.ColumnRangeIndex = columnRangeIndex;
			this.IsAscending = isAscending;
		}

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x06000BC0 RID: 3008 RVA: 0x00045F8C File Offset: 0x00044F8C
		// (set) Token: 0x06000BC1 RID: 3009 RVA: 0x00045F94 File Offset: 0x00044F94
		public int ColumnRangeIndex { get; private set; }

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x06000BC2 RID: 3010 RVA: 0x00045F9D File Offset: 0x00044F9D
		// (set) Token: 0x06000BC3 RID: 3011 RVA: 0x00045FA5 File Offset: 0x00044FA5
		public bool IsAscending { get; private set; }

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x06000BC4 RID: 3012 RVA: 0x00045FAE File Offset: 0x00044FAE
		// (set) Token: 0x06000BC5 RID: 3013 RVA: 0x00045FB6 File Offset: 0x00044FB6
		public Comparison<object> Comparison { get; set; }

		// Token: 0x04000816 RID: 2070
		[CompilerGenerated]
		private int a;

		// Token: 0x04000817 RID: 2071
		[CompilerGenerated]
		private bool b;

		// Token: 0x04000818 RID: 2072
		[CompilerGenerated]
		private Comparison<object> c;
	}
}
