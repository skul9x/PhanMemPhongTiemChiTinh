using System;
using System.IO;
using Aspose.Words.NS013;

namespace Aspose.Words.NS011
{
	// Token: 0x020000FD RID: 253
	internal abstract class c000039
	{
		// Token: 0x06000A6B RID: 2667 RVA: 0x00029128 File Offset: 0x00027328
		internal c000039()
		{
			this.f00003e = new c00003b();
		}

		// Token: 0x06000A6C RID: 2668 RVA: 0x0002913C File Offset: 0x0002733C
		internal c000039(enum00003a type, int version) : this()
		{
			this.f00003e.p00000a = type;
			this.f00003e.p000019 = version;
		}

		// Token: 0x06000A6D RID: 2669 RVA: 0x0002915C File Offset: 0x0002735C
		public override string ToString()
		{
			return string.Format("{0}, Header:{1}, Data:{2}", base.GetType().Name, this.f00003e.ToString(), c00026d.m0007f0(this.f000062));
		}

		// Token: 0x06000A6E RID: 2670 RVA: 0x0002918C File Offset: 0x0002738C
		internal void m00001a(BinaryReader p0)
		{
			this.m00001a(new c00003b(p0), p0);
		}

		// Token: 0x06000A6F RID: 2671 RVA: 0x0002919C File Offset: 0x0002739C
		internal void m00001a(c00003b p0, BinaryReader p1)
		{
			this.f00003e = p0;
			int num = (int)p1.BaseStream.Position;
			this.DoRead(p1);
			int num2 = (int)p1.BaseStream.Position - num;
			int p00001b = this.f00003e.p00001b;
			if (c000039.f00000d)
			{
				p1.BaseStream.Position = (long)num;
				this.f000062 = p1.ReadBytes(this.f00003e.p00001b);
			}
		}

		// Token: 0x06000A70 RID: 2672 RVA: 0x0002920C File Offset: 0x0002740C
		internal int m000006(BinaryWriter p0)
		{
			int num = Convert.ToInt32(p0.BaseStream.Position);
			this.p000017.m000006(p0);
			int num2 = Convert.ToInt32(p0.BaseStream.Position);
			this.DoWrite(p0);
			int num3 = Convert.ToInt32(p0.BaseStream.Position);
			this.p000017.p00001b = num3 - num2;
			p0.BaseStream.Seek((long)num, SeekOrigin.Begin);
			this.p000017.m000006(p0);
			p0.BaseStream.Seek((long)num3, SeekOrigin.Begin);
			return num3 - num;
		}

		// Token: 0x170002F9 RID: 761
		// (get) Token: 0x06000A71 RID: 2673 RVA: 0x0002929C File Offset: 0x0002749C
		internal c00003b p000017
		{
			get
			{
				return this.f00003e;
			}
		}

		// Token: 0x06000A72 RID: 2674
		protected abstract void DoRead(BinaryReader reader);

		// Token: 0x06000A73 RID: 2675
		protected abstract void DoWrite(BinaryWriter writer);

		// Token: 0x040008A4 RID: 2212
		private c00003b f00003e;

		// Token: 0x040008A5 RID: 2213
		private byte[] f000062;

		// Token: 0x040008A6 RID: 2214
		internal static bool f00000d;
	}
}
