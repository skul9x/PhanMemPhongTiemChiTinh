using System;
using System.IO;
using Aspose.Words.NS013;

namespace Aspose.Words.NS072
{
	// Token: 0x020005DE RID: 1502
	internal class c00065e
	{
		// Token: 0x06003A01 RID: 14849 RVA: 0x00136A7C File Offset: 0x00134C7C
		internal c00065e(MemoryStream inputStream)
		{
			this.f001bfd = inputStream;
			this.f001bfd.Position = 0L;
			if (this.m0011be())
			{
				this.m0011bf();
				if (this.p000523)
				{
					int i = this.f001c8c;
					int num = 0;
					this.f0013b4.Position = 0L;
					while (i > 0)
					{
						this.f001bfd.Position = (long)this.f001c90[num];
						this.f0013b4.Write(this.f001c94 ? this.f001c8a.ReadBytes(this.f001c92[num]) : this.f001c8b.m000542(this.f001c92[num]), 0, this.f001c92[num]);
						num++;
						i -= this.f001c8e;
					}
				}
			}
		}

		// Token: 0x06003A03 RID: 14851 RVA: 0x00136B78 File Offset: 0x00134D78
		private bool m0011be()
		{
			this.f001c8a = new BinaryReader(this.f001bfd);
			int num = (int)this.f001c8a.ReadInt16();
			bool result;
			if (num == c00065e.f001c95)
			{
				this.f001c94 = true;
				result = true;
			}
			else if (num == c00065e.f001c96)
			{
				this.f001c8b = new c000194(this.f001bfd);
				this.f001c8a = null;
				this.f001c94 = false;
				result = true;
			}
			else
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06003A04 RID: 14852 RVA: 0x00136BE4 File Offset: 0x00134DE4
		private void m0011bf()
		{
			this.f001bfd.Position = (long)c00065e.f001c97;
			int num = (int)(this.f001c94 ? this.f001c8a.ReadInt16() : this.f001c8b.m00053f());
			this.f001bfd.Position = (long)num;
			c00065f c00065f = new c00065f();
			int num2 = (int)(this.f001c94 ? this.f001c8a.ReadInt16() : this.f001c8b.m00053f());
			int num3 = 0;
			do
			{
				num3++;
				if (this.f001c94)
				{
					c00065f.m0011c3(this.f001c8a);
				}
				else
				{
					c00065f.m0011c4(this.f001c8b);
				}
				switch (c00065f.p00048d)
				{
				case enum000660.f001c9b:
				{
					int[] array = this.m00001a(c00065f);
					this.f001c8c = array[0];
					this.f001c8d = true;
					break;
				}
				case enum000660.f001c9c:
				{
					int[] array = this.m00001a(c00065f);
					this.f001c8e = array[0];
					this.f001c8f = true;
					break;
				}
				case enum000660.f001c9d:
					this.f001c90 = this.m00001a(c00065f);
					this.f001c91 = true;
					break;
				case enum000660.f001c9e:
					this.f001c92 = this.m00001a(c00065f);
					this.f001c93 = true;
					break;
				}
			}
			while (!this.p000523 & num3 <= num2 & this.f001bfd.Position < this.f001bfd.Length);
		}

		// Token: 0x17000D40 RID: 3392
		// (get) Token: 0x06003A05 RID: 14853 RVA: 0x00136D34 File Offset: 0x00134F34
		private bool p000523
		{
			get
			{
				return this.f001c8d && this.f001c8f && this.f001c91 && this.f001c93;
			}
		}

		// Token: 0x06003A06 RID: 14854 RVA: 0x00136D58 File Offset: 0x00134F58
		private int[] m00001a(c00065f p0)
		{
			if (!c00065e.m0011c0(p0))
			{
				return this.m0011c2(p0);
			}
			return this.m0011c1(p0);
		}

		// Token: 0x06003A07 RID: 14855 RVA: 0x00136D74 File Offset: 0x00134F74
		private static bool m0011c0(c00065f p0)
		{
			return (p0.p00005d == enum000661.f001c9f || p0.p00005d == enum000661.f001ca1 || p0.p00005d == enum000661.f001ca2) && p0.p000525 == 1;
		}

		// Token: 0x06003A08 RID: 14856 RVA: 0x00136D9C File Offset: 0x00134F9C
		private int[] m0011c1(c00065f p0)
		{
			return new int[]
			{
				p0.p000193
			};
		}

		// Token: 0x06003A09 RID: 14857 RVA: 0x00136DBC File Offset: 0x00134FBC
		private int[] m0011c2(c00065f p0)
		{
			long position = this.f001bfd.Position;
			this.f001bfd.Position = (long)p0.p000193;
			int[] array = new int[p0.p000525];
			for (int i = 0; i < p0.p000525; i++)
			{
				switch (p0.p00005d)
				{
				case enum000661.f001c9f:
					array[i] = (int)(this.f001c94 ? this.f001c8a.ReadByte() : this.f001c8b.m000541());
					break;
				case enum000661.f001ca1:
					array[i] = (int)(this.f001c94 ? this.f001c8a.ReadInt16() : this.f001c8b.m00053f());
					break;
				case enum000661.f001ca2:
					array[i] = (this.f001c94 ? this.f001c8a.ReadInt32() : this.f001c8b.m00053d());
					break;
				}
			}
			this.f001bfd.Position = position;
			return array;
		}

		// Token: 0x17000D41 RID: 3393
		// (get) Token: 0x06003A0A RID: 14858 RVA: 0x00136EA8 File Offset: 0x001350A8
		internal MemoryStream p000524
		{
			get
			{
				return this.f0013b4;
			}
		}

		// Token: 0x0400297D RID: 10621
		private BinaryReader f001c8a;

		// Token: 0x0400297E RID: 10622
		private c000194 f001c8b;

		// Token: 0x0400297F RID: 10623
		private MemoryStream f001bfd;

		// Token: 0x04002980 RID: 10624
		private int f001c8c = -1;

		// Token: 0x04002981 RID: 10625
		private bool f001c8d;

		// Token: 0x04002982 RID: 10626
		private int f001c8e = -1;

		// Token: 0x04002983 RID: 10627
		private bool f001c8f;

		// Token: 0x04002984 RID: 10628
		private int[] f001c90;

		// Token: 0x04002985 RID: 10629
		private bool f001c91;

		// Token: 0x04002986 RID: 10630
		private int[] f001c92;

		// Token: 0x04002987 RID: 10631
		private bool f001c93;

		// Token: 0x04002988 RID: 10632
		private MemoryStream f0013b4 = new MemoryStream();

		// Token: 0x04002989 RID: 10633
		private bool f001c94;

		// Token: 0x0400298A RID: 10634
		private static readonly int f001c95 = 18761;

		// Token: 0x0400298B RID: 10635
		private static readonly int f001c96 = 19789;

		// Token: 0x0400298C RID: 10636
		private static readonly int f001c97 = 4;
	}
}
