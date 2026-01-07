using System;

namespace Aspose.Words.NS073
{
	// Token: 0x020005F8 RID: 1528
	internal class c00066f
	{
		// Token: 0x06003A99 RID: 15001 RVA: 0x00138DB0 File Offset: 0x00136FB0
		public c00066f(char charCode, int oldGlyphIndex, int advanceWidth, int leftSideBearing)
		{
			this.f00172a = charCode;
			this.f001cf1 = oldGlyphIndex;
			this.f001cf2 = advanceWidth;
			this.f001cf3 = leftSideBearing;
		}

		// Token: 0x17000D72 RID: 3442
		// (get) Token: 0x06003A9A RID: 15002 RVA: 0x00138DD8 File Offset: 0x00136FD8
		public char p000359
		{
			get
			{
				return this.f00172a;
			}
		}

		// Token: 0x17000D73 RID: 3443
		// (get) Token: 0x06003A9B RID: 15003 RVA: 0x00138DE0 File Offset: 0x00136FE0
		public int p00053d
		{
			get
			{
				return this.f001cf1;
			}
		}

		// Token: 0x17000D74 RID: 3444
		// (get) Token: 0x06003A9C RID: 15004 RVA: 0x00138DE8 File Offset: 0x00136FE8
		public int p00053e
		{
			get
			{
				return this.f001cf2;
			}
		}

		// Token: 0x17000D75 RID: 3445
		// (get) Token: 0x06003A9D RID: 15005 RVA: 0x00138DF0 File Offset: 0x00136FF0
		public int p00053f
		{
			get
			{
				return this.f001cf3;
			}
		}

		// Token: 0x04002A3C RID: 10812
		private readonly char f00172a;

		// Token: 0x04002A3D RID: 10813
		private readonly int f001cf1;

		// Token: 0x04002A3E RID: 10814
		private readonly int f001cf2;

		// Token: 0x04002A3F RID: 10815
		private readonly int f001cf3;
	}
}
