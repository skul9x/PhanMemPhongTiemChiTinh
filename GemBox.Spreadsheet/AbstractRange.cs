using System;
using System.ComponentModel;
using System.Drawing;

namespace GemBox.Spreadsheet
{
	// Token: 0x0200016E RID: 366
	public abstract class AbstractRange
	{
		// Token: 0x06000BB1 RID: 2993 RVA: 0x00045F0D File Offset: 0x00044F0D
		[EditorBrowsable(EditorBrowsableState.Never)]
		protected AbstractRange(ExcelWorksheet parent)
		{
			this.a = parent;
		}

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x06000BB2 RID: 2994 RVA: 0x00045F1C File Offset: 0x00044F1C
		internal ExcelWorksheet Parent
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x06000BB3 RID: 2995
		public abstract void SetBorders(MultipleBorders multipleBorders, Color lineColor, LineStyle lineStyle);

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x06000BB4 RID: 2996
		// (set) Token: 0x06000BB5 RID: 2997
		public abstract ExcelComment Comment { get; set; }

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x06000BB6 RID: 2998
		// (set) Token: 0x06000BB7 RID: 2999
		public abstract string Formula { get; set; }

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x06000BB8 RID: 3000
		// (set) Token: 0x06000BB9 RID: 3001
		public abstract object Value { get; set; }

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x06000BBA RID: 3002
		// (set) Token: 0x06000BBB RID: 3003
		public abstract CellStyle Style { get; set; }

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x06000BBC RID: 3004
		public abstract bool IsStyleDefault { get; }

		// Token: 0x06000BBD RID: 3005 RVA: 0x00045F24 File Offset: 0x00044F24
		internal void c(object A_0)
		{
			string text = A_0 as string;
			if (text != null && text.IndexOf('\n') != -1)
			{
				this.Style.WrapText = true;
			}
		}

		// Token: 0x04000815 RID: 2069
		private ExcelWorksheet a;
	}
}
