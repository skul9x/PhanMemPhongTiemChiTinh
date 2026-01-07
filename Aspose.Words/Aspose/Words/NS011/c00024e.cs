using System;
using System.IO;
using Aspose.Words.Drawing;
using Aspose.Words.NS013;
using Aspose.Words.NS014;
using Aspose.Words.NS038;

namespace Aspose.Words.NS011
{
	// Token: 0x0200010D RID: 269
	internal class c00024e : c00024d
	{
		// Token: 0x06000AEA RID: 2794 RVA: 0x0002AB84 File Offset: 0x00028D84
		internal c00024e()
		{
		}

		// Token: 0x06000AEB RID: 2795 RVA: 0x0002AB8C File Offset: 0x00028D8C
		internal c00024e(Guid guid, byte[] imageBytes, c000256 deflater) : base(guid)
		{
			this.f000b95 = deflater;
			base.p0001b0 = c0002a0.m000882(c0001c1.m000607(imageBytes));
			switch (base.p0001b0)
			{
			case ImageType.Emf:
			case ImageType.Wmf:
			case ImageType.Pict:
				this.f000174 = imageBytes;
				return;
			default:
				throw new InvalidOperationException(string.Intern("Not expecting this image format here."));
			}
		}

		// Token: 0x06000AEC RID: 2796 RVA: 0x0002ABF0 File Offset: 0x00028DF0
		protected override void DoRead(BinaryReader reader)
		{
			int num = (int)reader.BaseStream.Position;
			base.m0007a4(reader);
			this.f000b94 = new c00024e.c000253(reader, (int)reader.BaseStream.Position);
			reader.BaseStream.Position = (long)(num + base.p000017.p00001b);
		}

		// Token: 0x06000AED RID: 2797 RVA: 0x0002AC44 File Offset: 0x00028E44
		protected override void DoWrite(BinaryWriter writer)
		{
			byte[] array = c0001c1.m00062f(this.f000174);
			base.m0007a5(writer);
			writer.Write(array.Length);
			c000202 c = c0001c1.m00060e(this.f000174);
			writer.Write(c.p000171);
			writer.Write(c.p000172);
			writer.Write(c.p000173);
			writer.Write(c.p000174);
			writer.Write(c.p000177);
			writer.Write(c.p000178);
			if (array.Length > 16384)
			{
				MemoryStream memoryStream = new MemoryStream(array);
				MemoryStream memoryStream2 = this.f000b95.m0007a7(memoryStream);
				writer.Write((int)memoryStream2.Length);
				writer.Write(0);
				writer.Write(254);
				writer.Write(memoryStream2.GetBuffer(), 0, (int)memoryStream2.Length);
				memoryStream2.Close();
				memoryStream.Close();
				return;
			}
			writer.Write(array.Length);
			writer.Write(254);
			writer.Write(254);
			writer.Write(array);
		}

		// Token: 0x17000313 RID: 787
		// (get) Token: 0x06000AEE RID: 2798 RVA: 0x0002AD48 File Offset: 0x00028F48
		internal override byte[] p00003d
		{
			get
			{
				if (this.f000174 == null && this.f000b94 != null)
				{
					this.f000174 = this.f000b94.m00001a();
				}
				return this.f000174;
			}
		}

		// Token: 0x17000314 RID: 788
		// (get) Token: 0x06000AEF RID: 2799 RVA: 0x0002AD74 File Offset: 0x00028F74
		internal override enum00029f p0001b1
		{
			get
			{
				return enum00029f.f0008fd;
			}
		}

		// Token: 0x040008D7 RID: 2263
		private const int f000b93 = 16384;

		// Token: 0x040008D8 RID: 2264
		private c00024e.c000253 f000b94;

		// Token: 0x040008D9 RID: 2265
		private byte[] f000174;

		// Token: 0x040008DA RID: 2266
		private readonly c000256 f000b95;

		// Token: 0x0200010E RID: 270
		private class c000253
		{
			// Token: 0x06000AF0 RID: 2800 RVA: 0x0002AD7C File Offset: 0x00028F7C
			internal c000253(BinaryReader reader, int start)
			{
				this.f000053 = reader;
				this.f000b9f = start;
			}

			// Token: 0x06000AF1 RID: 2801 RVA: 0x0002AD94 File Offset: 0x00028F94
			internal byte[] m00001a()
			{
				this.f000053.BaseStream.Position = (long)this.f000b9f;
				int p = this.f000053.ReadInt32();
				int p2 = this.f000053.ReadInt32();
				int p3 = this.f000053.ReadInt32();
				int p4 = this.f000053.ReadInt32();
				int p5 = this.f000053.ReadInt32();
				int p6 = this.f000053.ReadInt32();
				int p7 = this.f000053.ReadInt32();
				c000202 p8 = c000202.m0006d5(p2, p3, p4, p5, p6, p7);
				int count = this.f000053.ReadInt32();
				enum000254 @enum = (enum000254)this.f000053.ReadByte();
				this.f000053.ReadByte();
				byte[] array = this.f000053.ReadBytes(count);
				enum000254 enum2 = @enum;
				if (enum2 != enum000254.f000ba0)
				{
					if (enum2 != enum000254.f0000e3)
					{
						throw new InvalidOperationException(string.Intern("Invalid metafile compression method."));
					}
				}
				else
				{
					array = c0002c0.m0008c6(array, p);
				}
				if (c0001c1.m000616(array))
				{
					array = c0001c1.m00062e(array, p8);
				}
				return array;
			}

			// Token: 0x040008DB RID: 2267
			private readonly BinaryReader f000053;

			// Token: 0x040008DC RID: 2268
			private readonly int f000b9f;
		}
	}
}
