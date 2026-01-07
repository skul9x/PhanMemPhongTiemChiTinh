using System;
using Aspose.Words.NS013;

namespace Aspose.Words.NS073
{
	// Token: 0x020005FE RID: 1534
	internal class c000675 : c000674
	{
		// Token: 0x06003ACE RID: 15054 RVA: 0x0013A2E4 File Offset: 0x001384E4
		internal c000675(c000194 reader)
		{
			this.f0011bd = reader.m00053e();
			this.f001d11 = reader.m000540();
			if (this.f0011bd == 20480U)
			{
				return;
			}
			if (this.f0011bd != 65536U)
			{
				throw new NotSupportedException(string.Intern("Unsupported maximum profile version."));
			}
			this.f001d12 = reader.m000540();
			this.f001d13 = reader.m000540();
			this.f001d14 = reader.m000540();
			this.f001d15 = reader.m000540();
			this.f001d16 = reader.m000540();
			this.f001d17 = reader.m000540();
			this.f001d18 = reader.m000540();
			this.f001d19 = reader.m000540();
			this.f001d1a = reader.m000540();
			this.f001d1b = reader.m000540();
			this.f001d1c = reader.m000540();
			this.f001d1d = reader.m000540();
			this.f001d1e = reader.m000540();
		}

		// Token: 0x06003ACF RID: 15055 RVA: 0x0013A3D8 File Offset: 0x001385D8
		internal override void m000006(c0002f8 p0)
		{
			p0.m000990(this.f0011bd);
			p0.m000991(this.f001d11);
			if (this.f0011bd == 20480U)
			{
				return;
			}
			p0.m000991(this.f001d12);
			p0.m000991(this.f001d13);
			p0.m000991(this.f001d14);
			p0.m000991(this.f001d15);
			p0.m000991(this.f001d16);
			p0.m000991(this.f001d17);
			p0.m000991(this.f001d18);
			p0.m000991(this.f001d19);
			p0.m000991(this.f001d1a);
			p0.m000991(this.f001d1b);
			p0.m000991(this.f001d1c);
			p0.m000991(this.f001d1d);
			p0.m000991(this.f001d1e);
		}

		// Token: 0x04002A79 RID: 10873
		internal uint f0011bd;

		// Token: 0x04002A7A RID: 10874
		internal ushort f001d11;

		// Token: 0x04002A7B RID: 10875
		internal ushort f001d12;

		// Token: 0x04002A7C RID: 10876
		internal ushort f001d13;

		// Token: 0x04002A7D RID: 10877
		internal ushort f001d14;

		// Token: 0x04002A7E RID: 10878
		internal ushort f001d15;

		// Token: 0x04002A7F RID: 10879
		internal ushort f001d16;

		// Token: 0x04002A80 RID: 10880
		internal ushort f001d17;

		// Token: 0x04002A81 RID: 10881
		internal ushort f001d18;

		// Token: 0x04002A82 RID: 10882
		internal ushort f001d19;

		// Token: 0x04002A83 RID: 10883
		internal ushort f001d1a;

		// Token: 0x04002A84 RID: 10884
		internal ushort f001d1b;

		// Token: 0x04002A85 RID: 10885
		internal ushort f001d1c;

		// Token: 0x04002A86 RID: 10886
		internal ushort f001d1d;

		// Token: 0x04002A87 RID: 10887
		internal ushort f001d1e;
	}
}
