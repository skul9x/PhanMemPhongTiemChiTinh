using System;
using System.Drawing;
using Aspose.Words.NS013;

namespace Aspose.Words.NS073
{
	// Token: 0x020005FF RID: 1535
	internal class c000676
	{
		// Token: 0x06003AD0 RID: 15056 RVA: 0x0013A4A8 File Offset: 0x001386A8
		internal c000676(c000194 reader)
		{
			this.f001835 = reader.m000540();
			this.f001d1f = reader.m00053f();
			this.f001d20 = reader.m000540();
			this.f001d21 = reader.m000540();
			this.f001d22 = reader.m000540();
			this.f001d23 = reader.m00053f();
			this.f001d24 = reader.m00053f();
			this.f001d25 = reader.m00053f();
			this.f001d26 = reader.m00053f();
			this.f001d27 = reader.m00053f();
			this.f001d28 = reader.m00053f();
			this.f001d29 = reader.m00053f();
			this.f001d2a = reader.m00053f();
			this.f001d2b = reader.m00053f();
			this.f001d2c = reader.m00053f();
			this.f001d2d = reader.m00053f();
			this.f001d2e = reader.m000542(10);
			this.f001d2f = reader.m00053e();
			this.f001d30 = reader.m00053e();
			this.f001d31 = reader.m00053e();
			this.f001d32 = reader.m00053e();
			this.f001d33 = reader.m000542(4);
			this.f001d34 = reader.m000540();
			this.f001d35 = reader.m000540();
			this.f001d36 = reader.m000540();
			this.f001d37 = reader.m00053f();
			this.f001d38 = reader.m00053f();
			this.f001d39 = reader.m00053f();
			this.f001d3a = reader.m000540();
			this.f001d3b = reader.m000540();
			this.f001d3c = reader.m00053e();
			this.f001d3d = reader.m00053e();
			this.f001d3e = reader.m00053f();
			this.f001d3f = reader.m00053f();
			this.f001d40 = reader.m000540();
			this.f001d41 = reader.m000540();
			this.f001d42 = reader.m000540();
		}

		// Token: 0x17000D79 RID: 3449
		// (get) Token: 0x06003AD1 RID: 15057 RVA: 0x0013A67C File Offset: 0x0013887C
		internal FontStyle p0000ce
		{
			get
			{
				FontStyle fontStyle = FontStyle.Regular;
				fontStyle |= (((this.f001d34 & 1) != 0) ? FontStyle.Italic : FontStyle.Regular);
				fontStyle |= (((this.f001d34 & 2) != 0) ? FontStyle.Underline : FontStyle.Regular);
				fontStyle |= (((this.f001d34 & 16) != 0) ? FontStyle.Strikeout : FontStyle.Regular);
				return fontStyle | (((this.f001d34 & 32) != 0) ? FontStyle.Bold : FontStyle.Regular);
			}
		}

		// Token: 0x04002A88 RID: 10888
		internal ushort f001835;

		// Token: 0x04002A89 RID: 10889
		internal short f001d1f;

		// Token: 0x04002A8A RID: 10890
		internal ushort f001d20;

		// Token: 0x04002A8B RID: 10891
		internal ushort f001d21;

		// Token: 0x04002A8C RID: 10892
		internal ushort f001d22;

		// Token: 0x04002A8D RID: 10893
		internal short f001d23;

		// Token: 0x04002A8E RID: 10894
		internal short f001d24;

		// Token: 0x04002A8F RID: 10895
		internal short f001d25;

		// Token: 0x04002A90 RID: 10896
		internal short f001d26;

		// Token: 0x04002A91 RID: 10897
		internal short f001d27;

		// Token: 0x04002A92 RID: 10898
		internal short f001d28;

		// Token: 0x04002A93 RID: 10899
		internal short f001d29;

		// Token: 0x04002A94 RID: 10900
		internal short f001d2a;

		// Token: 0x04002A95 RID: 10901
		internal short f001d2b;

		// Token: 0x04002A96 RID: 10902
		internal short f001d2c;

		// Token: 0x04002A97 RID: 10903
		internal short f001d2d;

		// Token: 0x04002A98 RID: 10904
		internal byte[] f001d2e;

		// Token: 0x04002A99 RID: 10905
		internal uint f001d2f;

		// Token: 0x04002A9A RID: 10906
		internal uint f001d30;

		// Token: 0x04002A9B RID: 10907
		internal uint f001d31;

		// Token: 0x04002A9C RID: 10908
		internal uint f001d32;

		// Token: 0x04002A9D RID: 10909
		internal byte[] f001d33;

		// Token: 0x04002A9E RID: 10910
		internal ushort f001d34;

		// Token: 0x04002A9F RID: 10911
		internal ushort f001d35;

		// Token: 0x04002AA0 RID: 10912
		internal ushort f001d36;

		// Token: 0x04002AA1 RID: 10913
		internal short f001d37;

		// Token: 0x04002AA2 RID: 10914
		internal short f001d38;

		// Token: 0x04002AA3 RID: 10915
		internal short f001d39;

		// Token: 0x04002AA4 RID: 10916
		internal ushort f001d3a;

		// Token: 0x04002AA5 RID: 10917
		internal ushort f001d3b;

		// Token: 0x04002AA6 RID: 10918
		internal uint f001d3c;

		// Token: 0x04002AA7 RID: 10919
		internal uint f001d3d;

		// Token: 0x04002AA8 RID: 10920
		internal short f001d3e;

		// Token: 0x04002AA9 RID: 10921
		internal short f001d3f;

		// Token: 0x04002AAA RID: 10922
		internal ushort f001d40;

		// Token: 0x04002AAB RID: 10923
		internal ushort f001d41;

		// Token: 0x04002AAC RID: 10924
		internal ushort f001d42;
	}
}
