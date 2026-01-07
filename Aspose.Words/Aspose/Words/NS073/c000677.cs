using System;
using Aspose.Words.NS013;

namespace Aspose.Words.NS073
{
	// Token: 0x02000600 RID: 1536
	internal class c000677
	{
		// Token: 0x06003AD2 RID: 15058 RVA: 0x0013A6D4 File Offset: 0x001388D4
		internal c000677(c000194 reader, int hMetricCount, int glyphCount)
		{
			this.f001d43 = new c000678[hMetricCount];
			for (int i = 0; i < this.f001d43.Length; i++)
			{
				this.f001d43[i].f001d45 = reader.m000540();
				this.f001d43[i].f001d46 = reader.m00053f();
			}
			int num = glyphCount - hMetricCount;
			this.f001d44 = new short[num];
			for (int j = 0; j < this.f001d44.Length; j++)
			{
				this.f001d44[j] = reader.m00053f();
			}
		}

		// Token: 0x06003AD3 RID: 15059 RVA: 0x0013A768 File Offset: 0x00138968
		internal c000678 m0011f1(int p0)
		{
			if (p0 < this.f001d43.Length)
			{
				return this.f001d43[p0];
			}
			c000678 c = this.f001d43[this.f001d43.Length - 1];
			short leftSideBearing = this.f001d44[p0 - this.f001d43.Length];
			return new c000678(c.f001d45, leftSideBearing);
		}

		// Token: 0x04002AAD RID: 10925
		internal c000678[] f001d43;

		// Token: 0x04002AAE RID: 10926
		internal short[] f001d44;
	}
}
