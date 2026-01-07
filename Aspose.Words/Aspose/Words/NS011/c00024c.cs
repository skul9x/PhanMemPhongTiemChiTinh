using System;
using System.IO;

namespace Aspose.Words.NS011
{
	// Token: 0x0200010B RID: 267
	internal class c00024c : c000039
	{
		// Token: 0x06000ADA RID: 2778 RVA: 0x0002A9A8 File Offset: 0x00028BA8
		internal c00024c() : base(enum00003a.f000082, 0)
		{
		}

		// Token: 0x06000ADB RID: 2779 RVA: 0x0002A9B8 File Offset: 0x00028BB8
		protected override void DoRead(BinaryReader reader)
		{
			int p00001a = base.p000017.p00001a;
			this.f000b8f = new int[p00001a];
			for (int i = 0; i < p00001a; i++)
			{
				this.f000b8f[i] = reader.ReadInt32();
			}
		}

		// Token: 0x06000ADC RID: 2780 RVA: 0x0002A9F8 File Offset: 0x00028BF8
		protected override void DoWrite(BinaryWriter writer)
		{
			base.p000017.p00001a = this.f000b8f.Length;
			for (int i = 0; i < this.f000b8f.Length; i++)
			{
				writer.Write(this.f000b8f[i]);
			}
		}

		// Token: 0x040008D3 RID: 2259
		private int[] f000b8f;
	}
}
