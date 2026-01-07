using System;

namespace Leadtools.Forms
{
	// Token: 0x02000008 RID: 8
	[Serializable]
	internal class OcrLineInfo
	{
		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000022 RID: 34 RVA: 0x000026F8 File Offset: 0x000008F8
		public int Index
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000023 RID: 35 RVA: 0x0000270C File Offset: 0x0000090C
		public LogicalRectangle Area
		{
			get
			{
				return this.b;
			}
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00002720 File Offset: 0x00000920
		public OcrLineInfo(int index, LogicalRectangle area)
		{
			this.a = index;
			this.b = area;
		}

		// Token: 0x04000013 RID: 19
		private int a;

		// Token: 0x04000014 RID: 20
		private LogicalRectangle b;
	}
}
