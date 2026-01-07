using System;
using System.IO;
using Aspose.Words.Drawing;
using Aspose.Words.NS014;

namespace Aspose.Words.NS011
{
	// Token: 0x0200010C RID: 268
	internal abstract class c00024d : c000039
	{
		// Token: 0x06000ADD RID: 2781 RVA: 0x0002AA3C File Offset: 0x00028C3C
		internal c00024d()
		{
		}

		// Token: 0x06000ADE RID: 2782 RVA: 0x0002AA44 File Offset: 0x00028C44
		internal c00024d(Guid guid)
		{
			this.f000b91 = guid;
		}

		// Token: 0x1700030F RID: 783
		// (get) Token: 0x06000ADF RID: 2783 RVA: 0x0002AA54 File Offset: 0x00028C54
		internal Guid p0001af
		{
			get
			{
				return this.f000b91;
			}
		}

		// Token: 0x17000310 RID: 784
		// (get) Token: 0x06000AE0 RID: 2784 RVA: 0x0002AA5C File Offset: 0x00028C5C
		// (set) Token: 0x06000AE1 RID: 2785 RVA: 0x0002AA70 File Offset: 0x00028C70
		internal ImageType p0001b0
		{
			get
			{
				return c00024d.m0007a1(base.p000017.p00000a);
			}
			set
			{
				base.p000017.p00000a = c00024d.m0007a2(value);
				base.p000017.p00001a = (int)c00024d.m0007a3(value);
			}
		}

		// Token: 0x06000AE2 RID: 2786 RVA: 0x0002AA94 File Offset: 0x00028C94
		private static ImageType m0007a1(enum00003a p0)
		{
			return (ImageType)(p0 - 61464);
		}

		// Token: 0x06000AE3 RID: 2787 RVA: 0x0002AAA0 File Offset: 0x00028CA0
		private static enum00003a m0007a2(ImageType p0)
		{
			return (enum00003a)(p0 + 61464);
		}

		// Token: 0x06000AE4 RID: 2788 RVA: 0x0002AAAC File Offset: 0x00028CAC
		private static enum000252 m0007a3(ImageType p0)
		{
			switch (p0)
			{
			case ImageType.Emf:
				return enum000252.f000b99;
			case ImageType.Wmf:
				return enum000252.f000741;
			case ImageType.Pict:
				return enum000252.f000b9a;
			case ImageType.Jpeg:
				return enum000252.f000b9c;
			case ImageType.Png:
				return enum000252.f000b9b;
			case ImageType.Bmp:
				return enum000252.f000b9e;
			default:
				throw new InvalidOperationException(string.Intern("Unknown image format."));
			}
		}

		// Token: 0x17000311 RID: 785
		// (get) Token: 0x06000AE5 RID: 2789
		internal abstract byte[] p00003d { get; }

		// Token: 0x17000312 RID: 786
		// (get) Token: 0x06000AE6 RID: 2790
		internal abstract enum00029f p0001b1 { get; }

		// Token: 0x06000AE7 RID: 2791 RVA: 0x0002AB14 File Offset: 0x00028D14
		protected void m0007a4(BinaryReader p0)
		{
			this.f000b91 = c00024d.m0007a6(p0);
			if ((base.p000017.p00001a & 1) != 0)
			{
				this.f000b92 = c00024d.m0007a6(p0);
			}
		}

		// Token: 0x06000AE8 RID: 2792 RVA: 0x0002AB40 File Offset: 0x00028D40
		protected void m0007a5(BinaryWriter p0)
		{
			p0.Write(this.f000b91.ToByteArray());
			if ((base.p000017.p00001a & 1) != 0)
			{
				p0.Write(this.f000b92.ToByteArray());
			}
		}

		// Token: 0x06000AE9 RID: 2793 RVA: 0x0002AB74 File Offset: 0x00028D74
		private static Guid m0007a6(BinaryReader p0)
		{
			return new Guid(p0.ReadBytes(16));
		}

		// Token: 0x040008D4 RID: 2260
		protected const int f000b90 = 16;

		// Token: 0x040008D5 RID: 2261
		private Guid f000b91;

		// Token: 0x040008D6 RID: 2262
		private Guid f000b92;
	}
}
