using System;

namespace Leadtools.Forms
{
	// Token: 0x0200000B RID: 11
	internal class RegionShifts
	{
		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600003A RID: 58 RVA: 0x000036E8 File Offset: 0x000018E8
		// (set) Token: 0x06000039 RID: 57 RVA: 0x000036D4 File Offset: 0x000018D4
		public int YShift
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

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x0600003B RID: 59 RVA: 0x000036FC File Offset: 0x000018FC
		// (set) Token: 0x0600003C RID: 60 RVA: 0x00003710 File Offset: 0x00001910
		public LogicalRectangle Area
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

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600003D RID: 61 RVA: 0x00003724 File Offset: 0x00001924
		// (set) Token: 0x0600003E RID: 62 RVA: 0x00003738 File Offset: 0x00001938
		public int RegionIndex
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

		// Token: 0x0400001A RID: 26
		private int a;

		// Token: 0x0400001B RID: 27
		private LogicalRectangle a;

		// Token: 0x0400001C RID: 28
		private int b;
	}
}
