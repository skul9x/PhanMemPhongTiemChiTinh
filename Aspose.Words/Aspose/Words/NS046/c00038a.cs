using System;
using System.Collections;
using System.IO;
using Aspose.Words.NS048;

namespace Aspose.Words.NS046
{
	// Token: 0x020003E2 RID: 994
	internal class c00038a
	{
		// Token: 0x06002350 RID: 9040 RVA: 0x000BF3B8 File Offset: 0x000BD5B8
		protected c00038a(Stream stream)
		{
			this.f000560 = stream;
		}

		// Token: 0x06002351 RID: 9041 RVA: 0x000BF3F0 File Offset: 0x000BD5F0
		internal virtual void m000a82()
		{
			this.m000a84();
			string a;
			if (this.f0013ce.p000282 && (a = this.f0013ce.m000a76()) != null)
			{
				if (a == "\\uc")
				{
					this.f0013d1 = this.f0013ce.m000a81();
					return;
				}
				if (!(a == "\\u"))
				{
					return;
				}
				this.m000a83();
			}
		}

		// Token: 0x06002352 RID: 9042 RVA: 0x000BF454 File Offset: 0x000BD654
		private void m000a83()
		{
			if (this.f0013d1 <= 0)
			{
				return;
			}
			c000389 c = this.f0013ce;
			this.f0013ce = this.f0013cf;
			this.m000a8c();
			while (this.f0013d2 > 0)
			{
				this.m000a84();
			}
			this.m000a8d();
			this.f0013ce = c;
		}

		// Token: 0x06002353 RID: 9043 RVA: 0x000BF4A4 File Offset: 0x000BD6A4
		private void m000a84()
		{
			int num;
			for (;;)
			{
				num = this.m000541();
				if (num <= 10)
				{
					if (num == -1)
					{
						goto IL_4D;
					}
					if (num != 10)
					{
						break;
					}
				}
				else if (num != 13)
				{
					goto Block_3;
				}
			}
			goto IL_60;
			Block_3:
			if (num == 92)
			{
				this.m000a85();
				return;
			}
			switch (num)
			{
			case 123:
				this.m000a86();
				return;
			case 124:
				goto IL_60;
			case 125:
				this.m000a87();
				return;
			default:
				goto IL_60;
			}
			IL_4D:
			this.f0013ce.m0000c3(enum000381.f0013bd);
			this.m000a8d();
			return;
			IL_60:
			this.m000a91();
			this.m000a8b();
		}

		// Token: 0x06002354 RID: 9044 RVA: 0x000BF520 File Offset: 0x000BD720
		private void m000a85()
		{
			int num = this.m000541();
			int num2 = num;
			if (num2 <= 42)
			{
				if (num2 <= 10)
				{
					if (num2 == -1)
					{
						this.f0013ce.m0000c3(enum000381.f0013bd);
						this.m000a8d();
						return;
					}
					if (num2 != 10)
					{
						goto IL_B6;
					}
				}
				else if (num2 != 13)
				{
					if (num2 == 39)
					{
						this.m000a91();
						this.m000a91();
						this.m000a8b();
						return;
					}
					if (num2 != 42)
					{
						goto IL_B6;
					}
					goto IL_84;
				}
				this.f0013ce.m000a7c("\\par");
				this.m000a8e();
				return;
			}
			if (num2 <= 58)
			{
				if (num2 != 45 && num2 != 58)
				{
					goto IL_B6;
				}
			}
			else if (num2 != 92 && num2 != 95)
			{
				switch (num2)
				{
				case 123:
				case 124:
				case 125:
				case 126:
					break;
				default:
					goto IL_B6;
				}
			}
			IL_84:
			this.m000a88(num);
			return;
			IL_B6:
			this.m000a68(num);
		}

		// Token: 0x06002355 RID: 9045 RVA: 0x000BF5EC File Offset: 0x000BD7EC
		private void m000a86()
		{
			if (this.f0013d3)
			{
				this.m000a8d();
				this.m000a91();
				return;
			}
			this.f0013ce.m0000c3(enum000381.f0013ba);
			this.f0013d0.Push(this.f0013d1);
		}

		// Token: 0x06002356 RID: 9046 RVA: 0x000BF628 File Offset: 0x000BD828
		private void m000a87()
		{
			if (this.f0013d3)
			{
				this.m000a8d();
				this.m000a91();
				return;
			}
			this.f0013ce.m0000c3(enum000381.f0013bb);
			if (this.f0013d0.Count > 0)
			{
				this.f0013d1 = (int)this.f0013d0.Pop();
			}
		}

		// Token: 0x06002357 RID: 9047 RVA: 0x000BF67C File Offset: 0x000BD87C
		private void m000a88(int p0)
		{
			this.f0013ce.m0000c3(enum000381.f0013b9);
			this.f0013ce.m0000a5(92);
			this.f0013ce.m0000a5(p0);
			this.m000a8e();
		}

		// Token: 0x06002358 RID: 9048 RVA: 0x000BF6AC File Offset: 0x000BD8AC
		private void m000a68(int p0)
		{
			this.f0013ce.m0000c3(enum000381.f0013b9);
			this.f0013ce.m0000a5(92);
			while (c00038a.m000a8f(p0))
			{
				this.f0013ce.m0000a5(p0);
				p0 = this.m000541();
			}
			int p00001b = this.f0013ce.p00001b;
			if (p0 == 45)
			{
				this.f0013ce.m0000a5(p0);
				p0 = this.m000541();
			}
			while (c00038a.m000a90(p0))
			{
				this.f0013ce.m0000a5(p0);
				p0 = this.m000541();
			}
			if (p0 != -1)
			{
				this.m000a91();
			}
			this.f0013ce.p00027f = this.f0013ce.p00001b - p00001b;
			this.m000a89();
			if (this.f0013ce.m000a76() == "\\bin")
			{
				this.m000a8a();
			}
			this.m000a8e();
		}

		// Token: 0x06002359 RID: 9049 RVA: 0x000BF780 File Offset: 0x000BD980
		private void m000a89()
		{
			int num = this.m000541();
			if (num != 32 && num != -1)
			{
				this.m000a91();
			}
		}

		// Token: 0x0600235A RID: 9050 RVA: 0x000BF7A4 File Offset: 0x000BD9A4
		private void m000a8a()
		{
			int num = this.f0013ce.m000a81();
			this.f0013ce.p000280 = new byte[num];
			this.f000560.Read(this.f0013ce.p000280, 0, num);
		}

		// Token: 0x0600235B RID: 9051 RVA: 0x000BF7E8 File Offset: 0x000BD9E8
		private void m000a8b()
		{
			this.f0013ce.m0000c3(enum000381.f0013bc);
			while (!this.f0013d3 || this.f0013d2 > 0)
			{
				int num = this.m000541();
				int num2 = num;
				if (num2 <= 10)
				{
					if (num2 == -1)
					{
						this.m000a8d();
						return;
					}
					if (num2 == 10)
					{
						continue;
					}
				}
				else
				{
					if (num2 == 13)
					{
						continue;
					}
					if (num2 != 92)
					{
						switch (num2)
						{
						case 123:
						case 125:
							this.m000a91();
							return;
						}
					}
					else
					{
						num = this.m000541();
						int num3 = num;
						if (num3 == 39)
						{
							int num4 = c0003a8.m000adc((char)this.m000541());
							int num5 = c0003a8.m000adc((char)this.m000541());
							int p = num4 << 4 | num5;
							this.f0013ce.m0000a5(p);
							this.m000a8e();
							continue;
						}
						this.m000a91();
						this.m000a91();
						return;
					}
				}
				this.f0013ce.m0000a5(num);
				this.m000a8e();
			}
		}

		// Token: 0x0600235C RID: 9052 RVA: 0x000BF8D8 File Offset: 0x000BDAD8
		private void m000a8c()
		{
			this.f0013d2 = this.f0013d1;
			this.f0013d3 = true;
		}

		// Token: 0x0600235D RID: 9053 RVA: 0x000BF8F0 File Offset: 0x000BDAF0
		private void m000a8d()
		{
			this.f0013d2 = 0;
			this.f0013d3 = false;
		}

		// Token: 0x0600235E RID: 9054 RVA: 0x000BF900 File Offset: 0x000BDB00
		private void m000a8e()
		{
			this.f0013d2--;
		}

		// Token: 0x0600235F RID: 9055 RVA: 0x000BF910 File Offset: 0x000BDB10
		private static bool m000a8f(int p0)
		{
			return (p0 >= 97 && p0 <= 122) || (p0 >= 65 && p0 <= 90);
		}

		// Token: 0x06002360 RID: 9056 RVA: 0x000BF930 File Offset: 0x000BDB30
		private static bool m000a90(int p0)
		{
			return p0 >= 48 && p0 <= 57;
		}

		// Token: 0x06002361 RID: 9057 RVA: 0x000BF944 File Offset: 0x000BDB44
		private int m000541()
		{
			return this.f000560.ReadByte();
		}

		// Token: 0x06002362 RID: 9058 RVA: 0x000BF954 File Offset: 0x000BDB54
		private void m000a91()
		{
			this.f000560.Position = this.f000560.Position - 1L;
		}

		// Token: 0x170007C0 RID: 1984
		// (get) Token: 0x06002363 RID: 9059 RVA: 0x000BF970 File Offset: 0x000BDB70
		internal virtual c000389 p000285
		{
			get
			{
				return this.f0013ce;
			}
		}

		// Token: 0x04001DEB RID: 7659
		private const int f0013bd = -1;

		// Token: 0x04001DEC RID: 7660
		private const int f0013cc = 13;

		// Token: 0x04001DED RID: 7661
		private const int f0013cd = 10;

		// Token: 0x04001DEE RID: 7662
		private readonly Stream f000560;

		// Token: 0x04001DEF RID: 7663
		private c000389 f0013ce = new c000389();

		// Token: 0x04001DF0 RID: 7664
		private readonly c000389 f0013cf = new c000389();

		// Token: 0x04001DF1 RID: 7665
		private readonly Stack f0013d0 = new Stack();

		// Token: 0x04001DF2 RID: 7666
		private int f0013d1 = 1;

		// Token: 0x04001DF3 RID: 7667
		private int f0013d2;

		// Token: 0x04001DF4 RID: 7668
		private bool f0013d3;
	}
}
