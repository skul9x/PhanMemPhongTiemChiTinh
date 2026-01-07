using System;
using Aspose.Words.Properties;

namespace Aspose.Words.NS046
{
	// Token: 0x020003EB RID: 1003
	internal class c000392 : c00036c
	{
		// Token: 0x06002393 RID: 9107 RVA: 0x000C0BBC File Offset: 0x000BEDBC
		internal c000392(c000395 context) : base(context)
		{
		}

		// Token: 0x06002394 RID: 9108 RVA: 0x000C0BC8 File Offset: 0x000BEDC8
		internal override void m000a49(c000389 p0)
		{
			switch (base.p000276.p00000a)
			{
			case enum00039f.f0013f5:
			case enum00039f.f0013f6:
			case enum00039f.f0013f7:
				this.f0013da = 0;
				this.f0013db = 0;
				this.f0013dc = 0;
				this.f0013dd = 0;
				this.f0013de = 0;
				this.f0013df = 0;
				return;
			default:
				return;
			}
		}

		// Token: 0x06002395 RID: 9109 RVA: 0x000C0C24 File Offset: 0x000BEE24
		internal override void m000a4a()
		{
			switch (base.p000276.p00000a)
			{
			case enum00039f.f0013f5:
				this.p000286.CreatedTime = this.m000a97();
				return;
			case enum00039f.f0013f6:
				this.p000286.LastSavedTime = this.m000a97();
				return;
			case enum00039f.f0013f7:
				this.p000286.LastPrinted = this.m000a97();
				return;
			default:
				return;
			}
		}

		// Token: 0x06002396 RID: 9110 RVA: 0x000C0C88 File Offset: 0x000BEE88
		private DateTime m000a97()
		{
			this.f0013da = Math.Max(this.f0013da, 1);
			this.f0013da = Math.Min(this.f0013da, 9999);
			this.f0013db = Math.Max(this.f0013db, 1);
			this.f0013db = Math.Min(this.f0013db, 12);
			this.f0013dc = Math.Max(this.f0013dc, 1);
			this.f0013dc = Math.Min(this.f0013dc, DateTime.DaysInMonth(this.f0013da, this.f0013db));
			this.f0013dd = Math.Max(this.f0013dd, 0);
			this.f0013dd = Math.Min(this.f0013dd, 23);
			this.f0013de = Math.Max(this.f0013de, 0);
			this.f0013de = Math.Min(this.f0013de, 59);
			this.f0013df = Math.Max(this.f0013df, 0);
			this.f0013df = Math.Min(this.f0013df, 59);
			return new DateTime(this.f0013da, this.f0013db, this.f0013dc, this.f0013dd, this.f0013de, this.f0013df);
		}

		// Token: 0x06002397 RID: 9111 RVA: 0x000C0DB0 File Offset: 0x000BEFB0
		internal override void m000a4d(c000389 p0)
		{
			enum00039f p00000a = base.p000276.p00000a;
			if (p00000a == enum00039f.f0013f1)
			{
				this.m000a98(p0);
				return;
			}
			switch (p00000a)
			{
			case enum00039f.f0013f5:
			case enum00039f.f0013f6:
			case enum00039f.f0013f7:
				this.m000a99(p0);
				return;
			default:
				return;
			}
		}

		// Token: 0x06002398 RID: 9112 RVA: 0x000C0DF4 File Offset: 0x000BEFF4
		private void m000a98(c000389 p0)
		{
			string a;
			if ((a = p0.m000a76()) != null)
			{
				if (a == "\\version")
				{
					this.p000286.Version = p0.m000a81();
					return;
				}
				if (a == "\\edmins")
				{
					this.p000286.TotalEditingTime = (double)p0.m000a81();
					return;
				}
				if (a == "\\nofpages")
				{
					this.p000286.Pages = p0.m000a81();
					return;
				}
				if (a == "\\nofwords")
				{
					this.p000286.Words = p0.m000a81();
					return;
				}
				if (a == "\\nofchars")
				{
					this.p000286.Characters = p0.m000a81();
					return;
				}
				if (!(a == "\\nofcharsws"))
				{
					return;
				}
				this.p000286.CharactersWithSpaces = p0.m000a81();
			}
		}

		// Token: 0x06002399 RID: 9113 RVA: 0x000C0ECC File Offset: 0x000BF0CC
		private void m000a99(c000389 p0)
		{
			string a;
			if ((a = p0.m000a76()) != null)
			{
				if (a == "\\yr")
				{
					this.f0013da = p0.m000a81();
					return;
				}
				if (a == "\\mo")
				{
					this.f0013db = p0.m000a81();
					return;
				}
				if (a == "\\dy")
				{
					this.f0013dc = p0.m000a81();
					return;
				}
				if (a == "\\hr")
				{
					this.f0013dd = p0.m000a81();
					return;
				}
				if (a == "\\min")
				{
					this.f0013de = p0.m000a81();
					return;
				}
				if (!(a == "\\sec"))
				{
					return;
				}
				this.f0013df = p0.m000a81();
			}
		}

		// Token: 0x0600239A RID: 9114 RVA: 0x000C0F84 File Offset: 0x000BF184
		internal override void m000a4e(c000389 p0)
		{
			enum00039f p00000a = base.p000276.p00000a;
			switch (p00000a)
			{
			case enum00039f.f000b0b:
				this.p000286.Title = p0.m000a80();
				return;
			case enum00039f.f000b0c:
				this.p000286.Subject = p0.m000a80();
				return;
			case enum00039f.f000a21:
				this.p000286.Author = p0.m000a80();
				return;
			case enum00039f.f0013f2:
				this.p000286.Manager = p0.m000a80();
				return;
			case enum00039f.f0013f3:
				this.p000286.Company = p0.m000a80();
				return;
			case enum00039f.f0013f4:
				this.p000286.LastSavedBy = p0.m000a80();
				return;
			case enum00039f.f0011f5:
				this.p000286.Category = p0.m000a80();
				return;
			case enum00039f.f000b0d:
				this.p000286.Keywords = p0.m000a80();
				return;
			case enum00039f.f000b0e:
				this.p000286.Comments = p0.m000a80();
				return;
			default:
				switch (p00000a)
				{
				case enum00039f.f001436:
					this.m000a9a(p0.m000a80());
					return;
				case enum00039f.f001437:
					c000370.m00001a(p0.m000a80(), base.p00001f.p000619.f0009be.p000157);
					return;
				default:
					return;
				}
				break;
			}
		}

		// Token: 0x0600239B RID: 9115 RVA: 0x000C10AC File Offset: 0x000BF2AC
		private void m000a9a(string p0)
		{
			c00036f c00036f = new c00036f(p0);
			base.p00001f.p000619.f0009be.p000156 = c00036f.m00053d();
		}

		// Token: 0x0600239C RID: 9116 RVA: 0x000C10DC File Offset: 0x000BF2DC
		internal override c00036c m000a4f(c00039e p0)
		{
			enum00039f p00000a = p0.p00000a;
			switch (p00000a)
			{
			case enum00039f.f000b0b:
			case enum00039f.f000b0c:
			case enum00039f.f000a21:
			case enum00039f.f0013f2:
			case enum00039f.f0013f3:
			case enum00039f.f0013f4:
			case enum00039f.f0011f5:
			case enum00039f.f000b0d:
			case enum00039f.f000b0e:
			case enum00039f.f0013f5:
			case enum00039f.f0013f6:
			case enum00039f.f0013f7:
				break;
			default:
				switch (p00000a)
				{
				case enum00039f.f001436:
				case enum00039f.f001437:
					break;
				default:
					return null;
				}
				break;
			}
			return this;
		}

		// Token: 0x170007C4 RID: 1988
		// (get) Token: 0x0600239D RID: 9117 RVA: 0x000C1140 File Offset: 0x000BF340
		private BuiltInDocumentProperties p000286
		{
			get
			{
				return base.p00001f.BuiltInDocumentProperties;
			}
		}

		// Token: 0x04001E0F RID: 7695
		private int f0013da;

		// Token: 0x04001E10 RID: 7696
		private int f0013db;

		// Token: 0x04001E11 RID: 7697
		private int f0013dc;

		// Token: 0x04001E12 RID: 7698
		private int f0013dd;

		// Token: 0x04001E13 RID: 7699
		private int f0013de;

		// Token: 0x04001E14 RID: 7700
		private int f0013df;
	}
}
