using System;
using Aspose.Words.NS013;

namespace Aspose.Words.NS073
{
	// Token: 0x020005FC RID: 1532
	internal class c000673 : c000674
	{
		// Token: 0x06003AC9 RID: 15049 RVA: 0x0013A0D8 File Offset: 0x001382D8
		internal c000673(c000194 reader)
		{
			this.f0011bd = reader.m00053e();
			if (this.f0011bd != 65536U)
			{
				throw new NotSupportedException(string.Intern("Unsupported font head version."));
			}
			this.f001f81 = reader.m00053f();
			this.f001f82 = reader.m00053f();
			this.f001f83 = reader.m00053f();
			this.f001f84 = reader.m000540();
			this.f001f85 = reader.m00053f();
			this.f001f86 = reader.m00053f();
			this.f001f87 = reader.m00053f();
			this.f001f88 = reader.m00053f();
			this.f001f89 = reader.m00053f();
			this.f001f8a = reader.m00053f();
			this.f001f8b = reader.m00053f();
			this.f001f8c = reader.m00053f();
			this.f001f8d = reader.m00053f();
			this.f001f8e = reader.m00053f();
			this.f001f8f = reader.m00053f();
			this.f001f90 = reader.m000540();
		}

		// Token: 0x06003ACA RID: 15050 RVA: 0x0013A1D8 File Offset: 0x001383D8
		internal override void m000006(c0002f8 p0)
		{
			p0.m000990(this.f0011bd);
			p0.m0000a7(this.f001f81);
			p0.m0000a7(this.f001f82);
			p0.m0000a7(this.f001f83);
			p0.m000991(this.f001f84);
			p0.m0000a7(this.f001f85);
			p0.m0000a7(this.f001f86);
			p0.m0000a7(this.f001f87);
			p0.m0000a7(this.f001f88);
			p0.m0000a7(this.f001f89);
			p0.m0000a7(this.f001f8a);
			p0.m0000a7(this.f001f8b);
			p0.m0000a7(this.f001f8c);
			p0.m0000a7(this.f001f8d);
			p0.m0000a7(this.f001f8e);
			p0.m0000a7(this.f001f8f);
			p0.m000991(this.f001f90);
		}

		// Token: 0x04002A68 RID: 10856
		internal uint f0011bd;

		// Token: 0x04002A69 RID: 10857
		internal short f001f81;

		// Token: 0x04002A6A RID: 10858
		internal short f001f82;

		// Token: 0x04002A6B RID: 10859
		internal short f001f83;

		// Token: 0x04002A6C RID: 10860
		internal ushort f001f84;

		// Token: 0x04002A6D RID: 10861
		internal short f001f85;

		// Token: 0x04002A6E RID: 10862
		internal short f001f86;

		// Token: 0x04002A6F RID: 10863
		internal short f001f87;

		// Token: 0x04002A70 RID: 10864
		internal short f001f88;

		// Token: 0x04002A71 RID: 10865
		internal short f001f89;

		// Token: 0x04002A72 RID: 10866
		internal short f001f8a;

		// Token: 0x04002A73 RID: 10867
		internal short f001f8b;

		// Token: 0x04002A74 RID: 10868
		internal short f001f8c;

		// Token: 0x04002A75 RID: 10869
		internal short f001f8d;

		// Token: 0x04002A76 RID: 10870
		internal short f001f8e;

		// Token: 0x04002A77 RID: 10871
		internal short f001f8f;

		// Token: 0x04002A78 RID: 10872
		internal ushort f001f90;
	}
}
