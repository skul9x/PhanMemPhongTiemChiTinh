using System;

namespace Aspose.Words.NS057
{
	// Token: 0x0200048C RID: 1164
	internal class c000503
	{
		// Token: 0x060029CA RID: 10698 RVA: 0x000EAF74 File Offset: 0x000E9174
		public c000503() : this(4096)
		{
		}

		// Token: 0x060029CB RID: 10699 RVA: 0x000EAF84 File Offset: 0x000E9184
		public c000503(int bufsize)
		{
			this.f0017ad = new byte[bufsize];
		}

		// Token: 0x060029CC RID: 10700 RVA: 0x000EAF98 File Offset: 0x000E9198
		public void m0000c3()
		{
			this.f0001e9 = (this.f0001ea = (this.f0017af = 0));
		}

		// Token: 0x060029CD RID: 10701 RVA: 0x000EAFC0 File Offset: 0x000E91C0
		public void m0000a5(int p0)
		{
			this.f0017ad[this.f0001ea++] = (byte)p0;
		}

		// Token: 0x060029CE RID: 10702 RVA: 0x000EAFE8 File Offset: 0x000E91E8
		public void m000d45(int p0)
		{
			this.f0017ad[this.f0001ea++] = (byte)p0;
			this.f0017ad[this.f0001ea++] = (byte)(p0 >> 8);
		}

		// Token: 0x060029CF RID: 10703 RVA: 0x000EB02C File Offset: 0x000E922C
		public void m000d46(int p0)
		{
			this.f0017ad[this.f0001ea++] = (byte)p0;
			this.f0017ad[this.f0001ea++] = (byte)(p0 >> 8);
			this.f0017ad[this.f0001ea++] = (byte)(p0 >> 16);
			this.f0017ad[this.f0001ea++] = (byte)(p0 >> 24);
		}

		// Token: 0x060029D0 RID: 10704 RVA: 0x000EB0AC File Offset: 0x000E92AC
		public void m000d47(byte[] p0, int p1, int p2)
		{
			Array.Copy(p0, p1, this.f0017ad, this.f0001ea, p2);
			this.f0001ea += p2;
		}

		// Token: 0x170008F5 RID: 2293
		// (get) Token: 0x060029D1 RID: 10705 RVA: 0x000EB0D0 File Offset: 0x000E92D0
		public int p000396
		{
			get
			{
				return this.f0017af;
			}
		}

		// Token: 0x060029D2 RID: 10706 RVA: 0x000EB0D8 File Offset: 0x000E92D8
		public void m000d48()
		{
			if (this.f0017af > 0)
			{
				this.f0017ad[this.f0001ea++] = (byte)this.f0017ae;
				if (this.f0017af > 8)
				{
					this.f0017ad[this.f0001ea++] = (byte)(this.f0017ae >> 8);
				}
			}
			this.f0017ae = 0U;
			this.f0017af = 0;
		}

		// Token: 0x060029D3 RID: 10707 RVA: 0x000EB148 File Offset: 0x000E9348
		public void m000d49(int p0, int p1)
		{
			this.f0017ae |= (uint)((uint)p0 << this.f0017af);
			this.f0017af += p1;
			if (this.f0017af >= 16)
			{
				this.f0017ad[this.f0001ea++] = (byte)this.f0017ae;
				this.f0017ad[this.f0001ea++] = (byte)(this.f0017ae >> 8);
				this.f0017ae >>= 16;
				this.f0017af -= 16;
			}
		}

		// Token: 0x060029D4 RID: 10708 RVA: 0x000EB1E4 File Offset: 0x000E93E4
		public void m000d4a(int p0)
		{
			this.f0017ad[this.f0001ea++] = (byte)(p0 >> 8);
			this.f0017ad[this.f0001ea++] = (byte)p0;
		}

		// Token: 0x170008F6 RID: 2294
		// (get) Token: 0x060029D5 RID: 10709 RVA: 0x000EB228 File Offset: 0x000E9428
		public bool p000397
		{
			get
			{
				return this.f0001ea == 0;
			}
		}

		// Token: 0x060029D6 RID: 10710 RVA: 0x000EB234 File Offset: 0x000E9434
		public int m00019d(byte[] p0, int p1, int p2)
		{
			if (this.f0017af >= 8)
			{
				this.f0017ad[this.f0001ea++] = (byte)this.f0017ae;
				this.f0017ae >>= 8;
				this.f0017af -= 8;
			}
			if (p2 > this.f0001ea - this.f0001e9)
			{
				p2 = this.f0001ea - this.f0001e9;
				Array.Copy(this.f0017ad, this.f0001e9, p0, p1, p2);
				this.f0001e9 = 0;
				this.f0001ea = 0;
			}
			else
			{
				Array.Copy(this.f0017ad, this.f0001e9, p0, p1, p2);
				this.f0001e9 += p2;
			}
			return p2;
		}

		// Token: 0x060029D7 RID: 10711 RVA: 0x000EB2EC File Offset: 0x000E94EC
		public byte[] m000c7e()
		{
			byte[] array = new byte[this.f0001ea - this.f0001e9];
			Array.Copy(this.f0017ad, this.f0001e9, array, 0, array.Length);
			this.f0001e9 = 0;
			this.f0001ea = 0;
			return array;
		}

		// Token: 0x04002181 RID: 8577
		protected byte[] f0017ad;

		// Token: 0x04002182 RID: 8578
		private int f0001e9;

		// Token: 0x04002183 RID: 8579
		private int f0001ea;

		// Token: 0x04002184 RID: 8580
		private uint f0017ae;

		// Token: 0x04002185 RID: 8581
		private int f0017af;
	}
}
