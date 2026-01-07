using System;

namespace Aspose.Words.NS067
{
	// Token: 0x02000529 RID: 1321
	internal struct c0005a9
	{
		// Token: 0x0600326F RID: 12911 RVA: 0x00119498 File Offset: 0x00117698
		private c0005a9(int value)
		{
			this.f000a82 = value;
		}

		// Token: 0x17000B0D RID: 2829
		// (get) Token: 0x06003271 RID: 12913 RVA: 0x00119590 File Offset: 0x00117790
		public bool p000442
		{
			get
			{
				return this.f000a82 == c0005a9.f0000e3;
			}
		}

		// Token: 0x06003272 RID: 12914 RVA: 0x001195A4 File Offset: 0x001177A4
		public static implicit operator int(c0005a9 value)
		{
			return value.f000a82;
		}

		// Token: 0x06003273 RID: 12915 RVA: 0x001195B0 File Offset: 0x001177B0
		public static implicit operator c0005a9(int value)
		{
			return new c0005a9(value);
		}

		// Token: 0x06003274 RID: 12916 RVA: 0x001195B8 File Offset: 0x001177B8
		public override int GetHashCode()
		{
			return this.f000a82;
		}

		// Token: 0x06003275 RID: 12917 RVA: 0x001195C0 File Offset: 0x001177C0
		public override bool Equals(object obj)
		{
			return object.Equals(this.f000a82, obj);
		}

		// Token: 0x0400265F RID: 9823
		public static readonly c0005a9 f001a5e = 1;

		// Token: 0x04002660 RID: 9824
		public static readonly c0005a9 f0015a1 = 2;

		// Token: 0x04002661 RID: 9825
		public static readonly c0005a9 f001a9d = 4;

		// Token: 0x04002662 RID: 9826
		public static readonly c0005a9 f001471 = 8;

		// Token: 0x04002663 RID: 9827
		public static readonly c0005a9 f001a9e = 16;

		// Token: 0x04002664 RID: 9828
		public static readonly c0005a9 f001a9f = 32;

		// Token: 0x04002665 RID: 9829
		public static readonly c0005a9 f001aa0 = 64;

		// Token: 0x04002666 RID: 9830
		public static readonly c0005a9 f000f27 = 128;

		// Token: 0x04002667 RID: 9831
		public static readonly c0005a9 f001aa1 = 256;

		// Token: 0x04002668 RID: 9832
		public static readonly c0005a9 f001aa2 = 512;

		// Token: 0x04002669 RID: 9833
		public static readonly c0005a9 f001aa3 = 1024;

		// Token: 0x0400266A RID: 9834
		public static readonly c0005a9 f001aa4 = 2048;

		// Token: 0x0400266B RID: 9835
		public static readonly c0005a9 f001aa5 = 4096;

		// Token: 0x0400266C RID: 9836
		public static readonly c0005a9 f001a83 = 8192;

		// Token: 0x0400266D RID: 9837
		public static readonly c0005a9 f001aa6 = 16384;

		// Token: 0x0400266E RID: 9838
		public static readonly c0005a9 f000ac2 = -1;

		// Token: 0x0400266F RID: 9839
		public static readonly c0005a9 f0000e3 = 0;

		// Token: 0x04002670 RID: 9840
		private readonly int f000a82;
	}
}
