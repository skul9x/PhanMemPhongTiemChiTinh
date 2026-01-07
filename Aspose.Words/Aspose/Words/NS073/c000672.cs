using System;
using Aspose.Words.NS013;

namespace Aspose.Words.NS073
{
	// Token: 0x020005FB RID: 1531
	internal class c000672
	{
		// Token: 0x06003AC8 RID: 15048 RVA: 0x00139FB4 File Offset: 0x001381B4
		internal c000672(c000194 reader)
		{
			this.f0011bd = reader.m00053e();
			if (this.f0011bd != 65536U)
			{
				throw new NotSupportedException(string.Intern("Unsupported font head version."));
			}
			this.f001d08 = reader.m00053e();
			this.f001d09 = reader.m00053e();
			this.f001d0a = reader.m00053e();
			if (this.f001d0a != 1594834165U)
			{
				throw new NotSupportedException(string.Intern("Unsupported font head magic number."));
			}
			this.f000088 = reader.m000540();
			this.f001d0b = reader.m000540();
			reader.m00053d();
			reader.m00053d();
			reader.m00053d();
			reader.m00053d();
			this.f0007e0 = reader.m00053f();
			this.f0007e2 = reader.m00053f();
			this.f0007e1 = reader.m00053f();
			this.f0007e3 = reader.m00053f();
			this.f001d0c = reader.m000540();
			this.f001d0d = reader.m000540();
			this.f001d0e = reader.m00053f();
			this.f001d0f = reader.m00053f();
			this.f001d10 = reader.m00053f();
		}

		// Token: 0x04002A59 RID: 10841
		internal uint f0011bd;

		// Token: 0x04002A5A RID: 10842
		internal uint f001d08;

		// Token: 0x04002A5B RID: 10843
		internal uint f001d09;

		// Token: 0x04002A5C RID: 10844
		internal uint f001d0a;

		// Token: 0x04002A5D RID: 10845
		internal ushort f000088;

		// Token: 0x04002A5E RID: 10846
		internal ushort f001d0b;

		// Token: 0x04002A5F RID: 10847
		internal short f0007e0;

		// Token: 0x04002A60 RID: 10848
		internal short f0007e2;

		// Token: 0x04002A61 RID: 10849
		internal short f0007e1;

		// Token: 0x04002A62 RID: 10850
		internal short f0007e3;

		// Token: 0x04002A63 RID: 10851
		internal ushort f001d0c;

		// Token: 0x04002A64 RID: 10852
		internal ushort f001d0d;

		// Token: 0x04002A65 RID: 10853
		internal short f001d0e;

		// Token: 0x04002A66 RID: 10854
		internal short f001d0f;

		// Token: 0x04002A67 RID: 10855
		internal short f001d10;
	}
}
