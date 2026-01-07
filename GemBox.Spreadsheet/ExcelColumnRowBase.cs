using System;
using System.ComponentModel;

namespace GemBox.Spreadsheet
{
	// Token: 0x02000180 RID: 384
	public abstract class ExcelColumnRowBase
	{
		// Token: 0x06000C5C RID: 3164 RVA: 0x00047A82 File Offset: 0x00046A82
		[EditorBrowsable(EditorBrowsableState.Never)]
		protected ExcelColumnRowBase(ExcelRowColumnCollectionBase parent, int index)
		{
			this.a = parent;
			this.f = index;
		}

		// Token: 0x06000C5D RID: 3165 RVA: 0x00047A98 File Offset: 0x00046A98
		[EditorBrowsable(EditorBrowsableState.Never)]
		protected ExcelColumnRowBase(ExcelRowColumnCollectionBase parent, ExcelColumnRowBase source)
		{
			this.a = parent;
			this.f = source.f;
			this.b = source.b;
			this.c = source.c;
			this.d = source.d;
			this.Style = source.Style;
		}

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x06000C5E RID: 3166 RVA: 0x00047AEE File Offset: 0x00046AEE
		internal ExcelRowColumnCellCollectionBase Parent
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x06000C5F RID: 3167 RVA: 0x00047AF6 File Offset: 0x00046AF6
		public int Index
		{
			get
			{
				return this.f;
			}
		}

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x06000C60 RID: 3168 RVA: 0x00047AFE File Offset: 0x00046AFE
		// (set) Token: 0x06000C61 RID: 3169 RVA: 0x00047B2E File Offset: 0x00046B2E
		public CellStyle Style
		{
			get
			{
				if (this.e == null)
				{
					this.e = new CellStyle(this.Parent.Parent.ParentExcelFile.CellStyleCache);
				}
				return this.e;
			}
			set
			{
				this.e = new CellStyle(value, this.a.Parent.ParentExcelFile.CellStyleCache);
			}
		}

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x06000C62 RID: 3170 RVA: 0x00047B51 File Offset: 0x00046B51
		public bool IsStyleDefault
		{
			get
			{
				return this.e == null || this.e.IsDefault;
			}
		}

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x06000C63 RID: 3171 RVA: 0x00047B68 File Offset: 0x00046B68
		// (set) Token: 0x06000C64 RID: 3172 RVA: 0x00047B70 File Offset: 0x00046B70
		public bool Collapsed
		{
			get
			{
				return this.b;
			}
			set
			{
				this.b = value;
			}
		}

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x06000C65 RID: 3173 RVA: 0x00047B79 File Offset: 0x00046B79
		// (set) Token: 0x06000C66 RID: 3174 RVA: 0x00047B84 File Offset: 0x00046B84
		public int OutlineLevel
		{
			get
			{
				return this.c;
			}
			set
			{
				if (value < 0 || value > 7)
				{
					throw new ArgumentOutOfRangeException("value", value, "OutlineLevel must be in range from 0 to 7.");
				}
				this.c = value;
				if (this.c > this.a.a)
				{
					this.a.a = this.c;
				}
			}
		}

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x06000C67 RID: 3175 RVA: 0x00047BDA File Offset: 0x00046BDA
		// (set) Token: 0x06000C68 RID: 3176 RVA: 0x00047BE2 File Offset: 0x00046BE2
		public bool Hidden
		{
			get
			{
				return this.d;
			}
			set
			{
				this.d = value;
			}
		}

		// Token: 0x06000C69 RID: 3177 RVA: 0x00047BEB File Offset: 0x00046BEB
		internal void a(bool A_0, int A_1, int A_2, bool A_3, bool A_4, CellStyle A_5)
		{
			if (A_0)
			{
				this.Extent = A_1;
			}
			if (A_2 != 0)
			{
				this.OutlineLevel = A_2;
			}
			if (A_3)
			{
				this.Collapsed = true;
			}
			if (A_4)
			{
				this.Hidden = true;
			}
			if (A_5 != null)
			{
				this.Style = A_5;
			}
		}

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x06000C6A RID: 3178
		// (set) Token: 0x06000C6B RID: 3179
		internal abstract int Extent { get; set; }

		// Token: 0x06000C6C RID: 3180
		internal abstract CellRange GetCellRange();

		// Token: 0x04000841 RID: 2113
		private ExcelRowColumnCollectionBase a;

		// Token: 0x04000842 RID: 2114
		private bool b;

		// Token: 0x04000843 RID: 2115
		private int c;

		// Token: 0x04000844 RID: 2116
		private bool d;

		// Token: 0x04000845 RID: 2117
		private CellStyle e;

		// Token: 0x04000846 RID: 2118
		internal int f;

		// Token: 0x04000847 RID: 2119
		internal CellRange g;
	}
}
