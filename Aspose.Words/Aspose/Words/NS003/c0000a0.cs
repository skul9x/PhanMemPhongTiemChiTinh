using System;
using System.IO;

namespace Aspose.Words.NS003
{
	// Token: 0x020000AA RID: 170
	internal class c0000a0 : i0001ad
	{
		// Token: 0x06000812 RID: 2066 RVA: 0x00019CC0 File Offset: 0x00017EC0
		internal c0000a0()
		{
		}

		// Token: 0x06000813 RID: 2067 RVA: 0x00019CC8 File Offset: 0x00017EC8
		internal c0000a0(BinaryReader reader)
		{
			this.f001e49 = reader.ReadInt16();
			this.f001e4a = reader.ReadUInt32();
			this.f001e4b = reader.ReadInt16();
			this.f001e4c = reader.ReadUInt32();
		}

		// Token: 0x06000814 RID: 2068 RVA: 0x00019D00 File Offset: 0x00017F00
		void i0001ad.m000006(BinaryWriter p0)
		{
			p0.Write(this.f001e49);
			p0.Write(this.f001e4a);
			p0.Write(this.f001e4b);
			p0.Write(this.f001e4c);
		}

		// Token: 0x06000815 RID: 2069 RVA: 0x00019D34 File Offset: 0x00017F34
		internal new string ToString()
		{
			return string.Format(string.Intern("SED, fn:{0}, fcSepx:{1}, fnMpr:{2}, fcMpr(3)"), new object[]
			{
				this.f001e49,
				this.f001e4a,
				this.f001e4b,
				this.f001e4c
			});
		}

		// Token: 0x0400048A RID: 1162
		internal const int f0000d5 = 12;

		// Token: 0x0400048B RID: 1163
		internal short f001e49;

		// Token: 0x0400048C RID: 1164
		internal uint f001e4a;

		// Token: 0x0400048D RID: 1165
		internal short f001e4b;

		// Token: 0x0400048E RID: 1166
		internal uint f001e4c;

		// Token: 0x0400048F RID: 1167
		internal c0000a2 f001e4d;
	}
}
