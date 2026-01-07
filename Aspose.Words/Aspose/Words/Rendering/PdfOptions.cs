using System;
using System.Collections;
using Aspose.Words.NS013;
using Aspose.Words.NS072;

namespace Aspose.Words.Rendering
{
	// Token: 0x02000644 RID: 1604
	public class PdfOptions
	{
		// Token: 0x06003DB7 RID: 15799 RVA: 0x00143E78 File Offset: 0x00142078
		static PdfOptions()
		{
			c0001b7.m0005ff(new object[]
			{
				enum00061c.f0000e3,
				PdfTextCompression.None,
				enum00061c.f001ba2,
				PdfTextCompression.Flate
			}, PdfOptions.f001615, PdfOptions.f001616);
			c0001b7.m0005ff(new object[]
			{
				enum00061e.f001ba5,
				PdfCompliance.Pdf15,
				enum00061e.f001ba7,
				PdfCompliance.PdfA1b
			}, PdfOptions.f001617, PdfOptions.f001618);
		}

		// Token: 0x17000E76 RID: 3702
		// (get) Token: 0x06003DB9 RID: 15801 RVA: 0x00143F3C File Offset: 0x0014213C
		// (set) Token: 0x06003DBA RID: 15802 RVA: 0x00143F44 File Offset: 0x00142144
		public int HeadingsOutlineLevels
		{
			get
			{
				return this.f00160f;
			}
			set
			{
				if (value < 0 || value > 9)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.f00160f = value;
			}
		}

		// Token: 0x17000E77 RID: 3703
		// (get) Token: 0x06003DBB RID: 15803 RVA: 0x00143F64 File Offset: 0x00142164
		// (set) Token: 0x06003DBC RID: 15804 RVA: 0x00143F6C File Offset: 0x0014216C
		public int ExpandedOutlineLevels
		{
			get
			{
				return this.f001610;
			}
			set
			{
				if (value < 0 || value > 9)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.f001610 = value;
			}
		}

		// Token: 0x17000E78 RID: 3704
		// (get) Token: 0x06003DBD RID: 15805 RVA: 0x00143F8C File Offset: 0x0014218C
		// (set) Token: 0x06003DBE RID: 15806 RVA: 0x00143F94 File Offset: 0x00142194
		public int BookmarksOutlineLevel
		{
			get
			{
				return this.f001611;
			}
			set
			{
				if (value < 0 || value > 9)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.f001611 = value;
			}
		}

		// Token: 0x17000E79 RID: 3705
		// (get) Token: 0x06003DBF RID: 15807 RVA: 0x00143FB4 File Offset: 0x001421B4
		// (set) Token: 0x06003DC0 RID: 15808 RVA: 0x00143FBC File Offset: 0x001421BC
		public PdfTextCompression TextCompression
		{
			get
			{
				return this.f001612;
			}
			set
			{
				this.f001612 = value;
			}
		}

		// Token: 0x17000E7A RID: 3706
		// (get) Token: 0x06003DC1 RID: 15809 RVA: 0x00143FC8 File Offset: 0x001421C8
		// (set) Token: 0x06003DC2 RID: 15810 RVA: 0x00143FD0 File Offset: 0x001421D0
		public bool IsEmbedTrueTypeFontsForAsciiChars
		{
			get
			{
				return this.f001613;
			}
			set
			{
				this.f001613 = value;
			}
		}

		// Token: 0x17000E7B RID: 3707
		// (get) Token: 0x06003DC3 RID: 15811 RVA: 0x00143FDC File Offset: 0x001421DC
		// (set) Token: 0x06003DC4 RID: 15812 RVA: 0x00143FE4 File Offset: 0x001421E4
		public PdfCompliance Compliance
		{
			get
			{
				return this.f001614;
			}
			set
			{
				this.f001614 = value;
			}
		}

		// Token: 0x06003DC5 RID: 15813 RVA: 0x00143FF0 File Offset: 0x001421F0
		public PdfOptions Clone()
		{
			return (PdfOptions)base.MemberwiseClone();
		}

		// Token: 0x06003DC6 RID: 15814 RVA: 0x0014400C File Offset: 0x0014220C
		internal c00061b m000c4c()
		{
			return new c00061b
			{
				p0004d2 = this.f00160f,
				p0004d3 = this.f001610,
				p0004d4 = this.f001611,
				p0004d5 = PdfOptions.m000c4d(this.f001612),
				p0004d8 = this.f001613,
				p0004da = PdfOptions.m000c4e(this.f001614)
			};
		}

		// Token: 0x06003DC7 RID: 15815 RVA: 0x00144074 File Offset: 0x00142274
		private static enum00061c m000c4d(PdfTextCompression p0)
		{
			return (enum00061c)c0001b7.m000600(PdfOptions.f001616, p0);
		}

		// Token: 0x06003DC8 RID: 15816 RVA: 0x0014408C File Offset: 0x0014228C
		private static enum00061e m000c4e(PdfCompliance p0)
		{
			return (enum00061e)c0001b7.m000600(PdfOptions.f001618, p0);
		}

		// Token: 0x04002C59 RID: 11353
		private int f00160f;

		// Token: 0x04002C5A RID: 11354
		private int f001610;

		// Token: 0x04002C5B RID: 11355
		private int f001611;

		// Token: 0x04002C5C RID: 11356
		private PdfTextCompression f001612 = PdfTextCompression.Flate;

		// Token: 0x04002C5D RID: 11357
		private bool f001613 = true;

		// Token: 0x04002C5E RID: 11358
		private PdfCompliance f001614;

		// Token: 0x04002C5F RID: 11359
		private static readonly Hashtable f001615 = new Hashtable();

		// Token: 0x04002C60 RID: 11360
		private static readonly Hashtable f001616 = new Hashtable();

		// Token: 0x04002C61 RID: 11361
		private static readonly Hashtable f001617 = new Hashtable();

		// Token: 0x04002C62 RID: 11362
		private static readonly Hashtable f001618 = new Hashtable();
	}
}
