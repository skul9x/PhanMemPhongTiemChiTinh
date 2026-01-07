using System;

namespace Aspose.Words.NS067
{
	// Token: 0x0200053B RID: 1339
	internal class c0005bc : c00057a
	{
		// Token: 0x0600331E RID: 13086 RVA: 0x0011AE18 File Offset: 0x00119018
		internal c0005bc(c00058a spanType)
		{
			this.f001f6b = spanType;
		}

		// Token: 0x17000B58 RID: 2904
		// (get) Token: 0x0600331F RID: 13087 RVA: 0x0011AE28 File Offset: 0x00119028
		internal override c00058a p000238
		{
			get
			{
				if (this.f001f6b.p0001f3 && base.p000212 != null)
				{
					c000585 c = base.p000212.m000f40(0, enum000582.f000f2b) as c000585;
					if (c.p0003e8 != null && c.p0003e8.p00022b != null)
					{
						switch (c.p0003e8.p00022b.p000443)
						{
						case SectionStart.Continuous:
							this.f001f6b = 21858;
							goto IL_B9;
						case SectionStart.EvenPage:
							this.f001f6b = 21860;
							goto IL_B9;
						case SectionStart.OddPage:
							this.f001f6b = 21859;
							goto IL_B9;
						}
						this.f001f6b = 21857;
					}
				}
				IL_B9:
				return this.f001f6b;
			}
		}

		// Token: 0x17000B59 RID: 2905
		// (get) Token: 0x06003320 RID: 13088 RVA: 0x0011AEF4 File Offset: 0x001190F4
		internal override int p00001b
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x17000B5A RID: 2906
		// (get) Token: 0x06003321 RID: 13089 RVA: 0x0011AEF8 File Offset: 0x001190F8
		internal override string p00007c
		{
			get
			{
				return c0005bc.m0013dc(this.p000238);
			}
		}

		// Token: 0x06003322 RID: 13090 RVA: 0x0011AF08 File Offset: 0x00119108
		internal static string m0013dc(c00058a p0)
		{
			int num = p0;
			if (num <= 21586)
			{
				if (num <= 21537)
				{
					switch (num)
					{
					case 21513:
						return "↔";
					case 21514:
						return "";
					default:
						if (num != 21537)
						{
							goto IL_DA;
						}
						break;
					}
				}
				else
				{
					if (num != 21577 && num != 21586)
					{
						goto IL_DA;
					}
					goto IL_D4;
				}
			}
			else if (num <= 21639)
			{
				if (num == 21595)
				{
					goto IL_D4;
				}
				if (num != 21639)
				{
					goto IL_DA;
				}
			}
			else
			{
				if (num == 21779)
				{
					return "Column Break";
				}
				if (num == 21788)
				{
					return "Page Break";
				}
				switch (num)
				{
				case 21857:
					return "Section Break (Next Page)";
				case 21858:
					return "Section Break (Continuous)";
				case 21859:
					return "Section Break (Odd Page)";
				case 21860:
					return "Section Break (Even Page)";
				default:
					goto IL_DA;
				}
			}
			return "¶";
			IL_D4:
			return "¤";
			IL_DA:
			throw new InvalidOperationException();
		}

		// Token: 0x17000B5B RID: 2907
		// (get) Token: 0x06003323 RID: 13091 RVA: 0x0011AFF4 File Offset: 0x001191F4
		internal override c00058d p00065f
		{
			get
			{
				if (this.f001a71 == null && this.p000238.p0001f7)
				{
					this.f001a71 = new c00058d(this);
				}
				return this.f001a71;
			}
		}

		// Token: 0x06003324 RID: 13092 RVA: 0x0011B02C File Offset: 0x0011922C
		internal override c00057a m0013c4()
		{
			return base.m0013c5(new c0005bc(this.p000238)
			{
				f001a71 = this.f001a71,
				f001f6b = this.f001f6b
			});
		}

		// Token: 0x0400269F RID: 9887
		private c00058a f001f6b;

		// Token: 0x040026A0 RID: 9888
		private c00058d f001a71;
	}
}
