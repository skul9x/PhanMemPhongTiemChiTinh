using System;

namespace CrystalDecisions.CrystalReports.ViewerObjectModel
{
	// Token: 0x020001B8 RID: 440
	public class StringFieldFormat
	{
		// Token: 0x1700024D RID: 589
		// (get) Token: 0x0600091F RID: 2335 RVA: 0x0001FF04 File Offset: 0x0001EF04
		// (set) Token: 0x06000920 RID: 2336 RVA: 0x0001FF1C File Offset: 0x0001EF1C
		public int FirstLineIndent
		{
			get
			{
				return this.m_FirstLineIndent;
			}
			set
			{
				this.m_FirstLineIndent = value;
			}
		}

		// Token: 0x1700024E RID: 590
		// (get) Token: 0x06000921 RID: 2337 RVA: 0x0001FF28 File Offset: 0x0001EF28
		// (set) Token: 0x06000922 RID: 2338 RVA: 0x0001FF40 File Offset: 0x0001EF40
		public int LeftLineIndent
		{
			get
			{
				return this.m_LeftLineIndent;
			}
			set
			{
				this.m_LeftLineIndent = value;
			}
		}

		// Token: 0x1700024F RID: 591
		// (get) Token: 0x06000923 RID: 2339 RVA: 0x0001FF4C File Offset: 0x0001EF4C
		// (set) Token: 0x06000924 RID: 2340 RVA: 0x0001FF64 File Offset: 0x0001EF64
		public int RightLineIndent
		{
			get
			{
				return this.m_RightLineIndent;
			}
			set
			{
				this.m_RightLineIndent = value;
			}
		}

		// Token: 0x0400107C RID: 4220
		private int m_FirstLineIndent = 0;

		// Token: 0x0400107D RID: 4221
		private int m_LeftLineIndent = 0;

		// Token: 0x0400107E RID: 4222
		private int m_RightLineIndent = 0;
	}
}
