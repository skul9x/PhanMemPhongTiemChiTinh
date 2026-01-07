using System;
using System.Drawing;
using System.IO;
using Aspose.Words.NS013;
using Aspose.Words.NS038;

namespace Aspose.Words.NS068
{
	// Token: 0x02000581 RID: 1409
	internal class c0005fa : c0005eb
	{
		// Token: 0x06003606 RID: 13830 RVA: 0x00125D64 File Offset: 0x00123F64
		public c0005fa(PointF origin, SizeF imageSize, byte[] imageBytes)
		{
			this.f000f67 = origin;
			this.f0006cd = imageSize;
			this.f000174 = imageBytes;
		}

		// Token: 0x06003607 RID: 13831 RVA: 0x00125D84 File Offset: 0x00123F84
		public static c0005fa m001080(PointF p0, SizeF p1, string p2)
		{
			c0005fa result;
			using (FileStream fileStream = new FileStream(p2, FileMode.Open, FileAccess.Read, FileShare.Read))
			{
				byte[] imageBytes = c0001c3.m000647(fileStream);
				result = new c0005fa(p0, p1, imageBytes);
			}
			return result;
		}

		// Token: 0x06003608 RID: 13832 RVA: 0x00125DC8 File Offset: 0x00123FC8
		public override void Accept(c0005ed visitor)
		{
			visitor.VisitImage(this);
		}

		// Token: 0x17000C4B RID: 3147
		// (get) Token: 0x06003609 RID: 13833 RVA: 0x00125DD4 File Offset: 0x00123FD4
		public PointF p0001ed
		{
			get
			{
				return this.f000f67;
			}
		}

		// Token: 0x17000C4C RID: 3148
		// (get) Token: 0x0600360A RID: 13834 RVA: 0x00125DDC File Offset: 0x00123FDC
		public SizeF p00013c
		{
			get
			{
				return this.f0006cd;
			}
		}

		// Token: 0x17000C4D RID: 3149
		// (get) Token: 0x0600360B RID: 13835 RVA: 0x00125DE4 File Offset: 0x00123FE4
		public byte[] p00003d
		{
			get
			{
				return this.f000174;
			}
		}

		// Token: 0x17000C4E RID: 3150
		// (get) Token: 0x0600360C RID: 13836 RVA: 0x00125DEC File Offset: 0x00123FEC
		public enum0002b8 p0001b0
		{
			get
			{
				return c0001c1.m000607(this.f000174);
			}
		}

		// Token: 0x17000C4F RID: 3151
		// (get) Token: 0x0600360D RID: 13837 RVA: 0x00125DFC File Offset: 0x00123FFC
		// (set) Token: 0x0600360E RID: 13838 RVA: 0x00125E04 File Offset: 0x00124004
		public c0005f8 p000495
		{
			get
			{
				return this.f001b06;
			}
			set
			{
				this.f001b06 = value;
			}
		}

		// Token: 0x04002781 RID: 10113
		private readonly PointF f000f67;

		// Token: 0x04002782 RID: 10114
		private readonly SizeF f0006cd;

		// Token: 0x04002783 RID: 10115
		private readonly byte[] f000174;

		// Token: 0x04002784 RID: 10116
		private c0005f8 f001b06;
	}
}
