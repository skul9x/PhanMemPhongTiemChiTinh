using System;

namespace Leadtools.Forms
{
	// Token: 0x0200000A RID: 10
	[Serializable]
	internal class LineAlignmentEntity
	{
		// Token: 0x06000034 RID: 52 RVA: 0x00003660 File Offset: 0x00001860
		public LineAlignmentEntity(OcrLineInfo masterLine, OcrLineInfo filledLine)
		{
			this.a = masterLine;
			this.b = filledLine;
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000035 RID: 53 RVA: 0x00003684 File Offset: 0x00001884
		// (set) Token: 0x06000036 RID: 54 RVA: 0x00003698 File Offset: 0x00001898
		public OcrLineInfo MasterLine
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

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000037 RID: 55 RVA: 0x000036AC File Offset: 0x000018AC
		// (set) Token: 0x06000038 RID: 56 RVA: 0x000036C0 File Offset: 0x000018C0
		public OcrLineInfo FilledLine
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

		// Token: 0x04000018 RID: 24
		private OcrLineInfo a;

		// Token: 0x04000019 RID: 25
		private OcrLineInfo b;
	}
}
