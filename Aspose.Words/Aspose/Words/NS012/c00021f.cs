using System;
using System.Collections;

namespace Aspose.Words.NS012
{
	// Token: 0x02000162 RID: 354
	internal abstract class c00021f
	{
		// Token: 0x06000DB1 RID: 3505 RVA: 0x00037354 File Offset: 0x00035554
		internal string m000716()
		{
			return this.ToString(true);
		}

		// Token: 0x06000DB2 RID: 3506 RVA: 0x00037360 File Offset: 0x00035560
		internal string m000717()
		{
			return this.ToString(false);
		}

		// Token: 0x06000DB3 RID: 3507
		internal abstract string ToString(bool isCardinal);

		// Token: 0x170003D1 RID: 977
		// (get) Token: 0x06000DB4 RID: 3508 RVA: 0x0003736C File Offset: 0x0003556C
		// (set) Token: 0x06000DB5 RID: 3509 RVA: 0x00037374 File Offset: 0x00035574
		internal int p000186
		{
			get
			{
				return this.f00075b;
			}
			set
			{
				this.m000718(value);
			}
		}

		// Token: 0x170003D2 RID: 978
		// (get) Token: 0x06000DB6 RID: 3510 RVA: 0x00037380 File Offset: 0x00035580
		internal int[] p000187
		{
			get
			{
				return this.f000aef;
			}
		}

		// Token: 0x170003D3 RID: 979
		// (get) Token: 0x06000DB7 RID: 3511 RVA: 0x00037388 File Offset: 0x00035588
		internal bool p000107
		{
			get
			{
				return this.f00075b == 0;
			}
		}

		// Token: 0x06000DB8 RID: 3512 RVA: 0x00037394 File Offset: 0x00035594
		protected void m000718(int p0)
		{
			this.f00075b = p0;
			this.SplitToDigits();
		}

		// Token: 0x06000DB9 RID: 3513
		protected abstract void SplitToDigits();

		// Token: 0x06000DBA RID: 3514 RVA: 0x000373A4 File Offset: 0x000355A4
		protected static string m000719(ArrayList p0)
		{
			return string.Join(" ", (string[])p0.ToArray(typeof(string)));
		}

		// Token: 0x04000B17 RID: 2839
		protected int f00075b;

		// Token: 0x04000B18 RID: 2840
		protected int[] f000aef;
	}
}
