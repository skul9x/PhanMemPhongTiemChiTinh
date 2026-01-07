using System;
using System.IO;
using Aspose.Words.Drawing;
using Aspose.Words.NS014;
using Aspose.Words.NS038;

namespace Aspose.Words.NS011
{
	// Token: 0x02000112 RID: 274
	internal class c000255 : c00024d
	{
		// Token: 0x06000AFD RID: 2813 RVA: 0x0002AF74 File Offset: 0x00029174
		internal c000255()
		{
		}

		// Token: 0x06000AFE RID: 2814 RVA: 0x0002AF7C File Offset: 0x0002917C
		internal c000255(Guid guid, byte[] imageBytes, enum00029f presetTexture) : base(guid)
		{
			this.f000ba2 = presetTexture;
			base.p0001b0 = c0002a0.m000882(c0001c1.m000607(imageBytes));
			switch (base.p0001b0)
			{
			case ImageType.Jpeg:
			case ImageType.Png:
			case ImageType.Bmp:
				this.f000174 = imageBytes;
				return;
			default:
				throw new InvalidOperationException(string.Intern("Not expected other image formats here."));
			}
		}

		// Token: 0x06000AFF RID: 2815 RVA: 0x0002AFE0 File Offset: 0x000291E0
		protected override void DoRead(BinaryReader reader)
		{
			int num = (int)reader.BaseStream.Position;
			base.m0007a4(reader);
			this.f000ba2 = (enum00029f)reader.ReadByte();
			int num2 = (int)reader.BaseStream.Position - num;
			int length = base.p000017.p00001b - num2;
			this.f000ba1 = new c000255.c000258(reader, (int)reader.BaseStream.Position, length, base.p0001b0);
			reader.BaseStream.Position = (long)(num + base.p000017.p00001b);
		}

		// Token: 0x06000B00 RID: 2816 RVA: 0x0002B064 File Offset: 0x00029264
		protected override void DoWrite(BinaryWriter writer)
		{
			base.m0007a5(writer);
			writer.Write((byte)this.f000ba2);
			if (base.p0001b0 == ImageType.Bmp)
			{
				writer.Write(this.f000174, 14, this.f000174.Length - 14);
				return;
			}
			writer.Write(this.f000174);
		}

		// Token: 0x17000316 RID: 790
		// (get) Token: 0x06000B01 RID: 2817 RVA: 0x0002B0B4 File Offset: 0x000292B4
		internal override byte[] p00003d
		{
			get
			{
				if (this.f000174 == null && this.f000ba1 != null)
				{
					this.f000174 = this.f000ba1.m00001a();
				}
				return this.f000174;
			}
		}

		// Token: 0x17000317 RID: 791
		// (get) Token: 0x06000B02 RID: 2818 RVA: 0x0002B0E0 File Offset: 0x000292E0
		internal override enum00029f p0001b1
		{
			get
			{
				return this.f000ba2;
			}
		}

		// Token: 0x040008E2 RID: 2274
		private c000255.c000258 f000ba1;

		// Token: 0x040008E3 RID: 2275
		private byte[] f000174;

		// Token: 0x040008E4 RID: 2276
		private enum00029f f000ba2;

		// Token: 0x02000113 RID: 275
		private class c000258
		{
			// Token: 0x06000B03 RID: 2819 RVA: 0x0002B0E8 File Offset: 0x000292E8
			internal c000258(BinaryReader reader, int start, int length, ImageType imageType)
			{
				this.f000053 = reader;
				this.f000b9f = start;
				this.f000087 = length;
				this.f000ba3 = imageType;
			}

			// Token: 0x06000B04 RID: 2820 RVA: 0x0002B110 File Offset: 0x00029310
			internal byte[] m00001a()
			{
				this.f000053.BaseStream.Position = (long)this.f000b9f;
				if (this.f000ba3 == ImageType.Bmp)
				{
					return c0001c1.m00061c(this.f000053, this.f000087);
				}
				return this.f000053.ReadBytes(this.f000087);
			}

			// Token: 0x040008E5 RID: 2277
			private readonly BinaryReader f000053;

			// Token: 0x040008E6 RID: 2278
			private readonly int f000b9f;

			// Token: 0x040008E7 RID: 2279
			private readonly int f000087;

			// Token: 0x040008E8 RID: 2280
			private readonly ImageType f000ba3;
		}
	}
}
