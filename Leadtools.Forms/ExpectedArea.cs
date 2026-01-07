using System;

namespace Leadtools.Forms
{
	// Token: 0x02000007 RID: 7
	[Serializable]
	internal class ExpectedArea
	{
		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600001A RID: 26 RVA: 0x00002630 File Offset: 0x00000830
		// (set) Token: 0x0600001B RID: 27 RVA: 0x00002644 File Offset: 0x00000844
		public int PageIndex
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600001C RID: 28 RVA: 0x00002658 File Offset: 0x00000858
		// (set) Token: 0x0600001D RID: 29 RVA: 0x0000266C File Offset: 0x0000086C
		public int YStart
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

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600001E RID: 30 RVA: 0x00002680 File Offset: 0x00000880
		// (set) Token: 0x0600001F RID: 31 RVA: 0x00002694 File Offset: 0x00000894
		public int YEnd
		{
			get
			{
				return this.c;
			}
			set
			{
				this.c = value;
			}
		}

		// Token: 0x06000020 RID: 32 RVA: 0x000026A8 File Offset: 0x000008A8
		public ExpectedArea(int PageIndex, int yStart, int yEnd)
		{
			this.a = PageIndex;
			this.b = yStart;
			this.c = yEnd;
		}

		// Token: 0x06000021 RID: 33 RVA: 0x000026D0 File Offset: 0x000008D0
		public ExpectedArea()
		{
			this.a = -1;
			this.b = -1;
			this.c = -1;
		}

		// Token: 0x04000010 RID: 16
		private int a;

		// Token: 0x04000011 RID: 17
		private int b;

		// Token: 0x04000012 RID: 18
		private int c;
	}
}
