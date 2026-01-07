using System;
using System.IO;

namespace Aspose.Words.NS057
{
	// Token: 0x020004A0 RID: 1184
	internal class c00051a : c000511
	{
		// Token: 0x06002AD4 RID: 10964 RVA: 0x000F108C File Offset: 0x000EF28C
		public c00051a(Stream baseOutputStream) : this(baseOutputStream, 4096)
		{
		}

		// Token: 0x06002AD5 RID: 10965 RVA: 0x000F109C File Offset: 0x000EF29C
		public c00051a(Stream baseOutputStream, int size) : base(baseOutputStream, new c000509(c000509.f0017ed, true), size)
		{
			this.m000d93();
		}

		// Token: 0x06002AD6 RID: 10966 RVA: 0x000F10C4 File Offset: 0x000EF2C4
		private void m000d93()
		{
			int num = (int)(DateTime.Now.Ticks / 10000L);
			byte[] array = new byte[]
			{
				(byte)(c00051b.f0018a0 >> 8),
				(byte)c00051b.f0018a0,
				(byte)c000509.f0017ef,
				0,
				(byte)num,
				(byte)(num >> 8),
				(byte)(num >> 16),
				(byte)(num >> 24),
				0,
				byte.MaxValue
			};
			this.f001844.Write(array, 0, array.Length);
		}

		// Token: 0x06002AD7 RID: 10967 RVA: 0x000F1144 File Offset: 0x000EF344
		public override void Write(byte[] buf, int off, int len)
		{
			this.f001837.m000024(buf, off, len);
			base.Write(buf, off, len);
		}

		// Token: 0x06002AD8 RID: 10968 RVA: 0x000F1160 File Offset: 0x000EF360
		public override void Close()
		{
			this.Finish();
			this.f001844.Close();
		}

		// Token: 0x06002AD9 RID: 10969 RVA: 0x000F1174 File Offset: 0x000EF374
		public override void Finish()
		{
			base.Finish();
			int p = this.f001843.p000399;
			int num = (int)(this.f001837.p000158 & (long)((ulong)-1));
			byte[] array = new byte[]
			{
				(byte)num,
				(byte)(num >> 8),
				(byte)(num >> 16),
				(byte)(num >> 24),
				(byte)p,
				(byte)(p >> 8),
				(byte)(p >> 16),
				(byte)(p >> 24)
			};
			this.f001844.Write(array, 0, array.Length);
		}

		// Token: 0x04002295 RID: 8853
		protected c00050f f001837 = new c00050f();
	}
}
