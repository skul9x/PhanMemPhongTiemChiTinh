using System;
using Aspose.Words.NS013;
using Aspose.Words.NS069;

namespace Aspose.Words.NS067
{
	// Token: 0x02000566 RID: 1382
	internal class c0005e8 : c00057a
	{
		// Token: 0x06003555 RID: 13653 RVA: 0x00124560 File Offset: 0x00122760
		internal c0005e8(c00058a spanType)
		{
			this.f001f6b = spanType;
		}

		// Token: 0x17000C11 RID: 3089
		// (get) Token: 0x06003556 RID: 13654 RVA: 0x00124570 File Offset: 0x00122770
		internal override c00058a p000238
		{
			get
			{
				return this.f001f6b;
			}
		}

		// Token: 0x17000C12 RID: 3090
		// (get) Token: 0x06003557 RID: 13655 RVA: 0x00124578 File Offset: 0x00122778
		internal override int p00001b
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x17000C13 RID: 3091
		// (get) Token: 0x06003558 RID: 13656 RVA: 0x0012457C File Offset: 0x0012277C
		internal override string p00007c
		{
			get
			{
				return this.m0013e2(false);
			}
		}

		// Token: 0x17000C14 RID: 3092
		// (get) Token: 0x06003559 RID: 13657 RVA: 0x00124588 File Offset: 0x00122788
		internal override int p000239
		{
			get
			{
				if (-2147483648 == this.f001f39)
				{
					int num = this.p000238;
					if (num != 9747)
					{
						switch (num)
						{
						case 10768:
							this.f001f39 = c000603.m00109a(this.p00022b.p000690.f0007c4.m000559("—").Width);
							break;
						case 10769:
							this.f001f39 = c000603.m00109a(this.p00022b.p000690.f0007c4.m000559("–").Width);
							break;
						case 10770:
							this.f001f39 = c000603.m00109a(this.p00022b.p000690.f0007c4.m000559("—").Width / 4f);
							break;
						default:
							return base.p000239;
						}
					}
					else
					{
						this.f001f39 = c000603.m00109a(this.p00022b.p000690.f0007c4.m000559(ControlChar.f0015a1).Width);
					}
				}
				return this.f001f39;
			}
		}

		// Token: 0x0600355A RID: 13658 RVA: 0x001246AC File Offset: 0x001228AC
		internal string m0013e2(bool p0)
		{
			return c0005e8.m0013e2(this.p000238, p0);
		}

		// Token: 0x0600355B RID: 13659 RVA: 0x001246BC File Offset: 0x001228BC
		internal static string m0013e2(c00058a p0, bool p1)
		{
			if (p1)
			{
				int num = p0;
				if (num <= 9753)
				{
					if (num == 9238)
					{
						return "‑";
					}
					if (num == 9747)
					{
						return "\u00a0";
					}
					switch (num)
					{
					case 9752:
						return "‍";
					case 9753:
						return "‌";
					}
				}
				else
				{
					switch (num)
					{
					case 10768:
						return c0002dd.f000f83;
					case 10769:
						return c0002dd.f000f83;
					case 10770:
						return "\u2005";
					default:
						switch (num)
						{
						case 11284:
							return "—";
						case 11285:
							return "–";
						default:
							if (num == 11799)
							{
								return "\u001f";
							}
							break;
						}
						break;
					}
				}
			}
			else
			{
				int num2 = p0;
				if (num2 <= 9753)
				{
					if (num2 == 9238)
					{
						return "-";
					}
					if (num2 == 9747)
					{
						return ControlChar.f0015a1;
					}
					switch (num2)
					{
					case 9752:
						return "‍";
					case 9753:
						return "‌";
					}
				}
				else
				{
					switch (num2)
					{
					case 10768:
						return "\u2003";
					case 10769:
						return "\u2002";
					case 10770:
						return "\u2005";
					default:
						switch (num2)
						{
						case 11284:
							return "—";
						case 11285:
							return "–";
						default:
							if (num2 == 11799)
							{
								return "\u001f";
							}
							break;
						}
						break;
					}
				}
			}
			throw new InvalidOperationException(string.Intern("Invalid symbol type."));
		}

		// Token: 0x17000C15 RID: 3093
		// (get) Token: 0x0600355C RID: 13660 RVA: 0x00124834 File Offset: 0x00122A34
		internal bool p00069a
		{
			get
			{
				return 11284 == this.p000238 || 11285 == this.p000238 || 9238 == this.p000238;
			}
		}

		// Token: 0x0600355D RID: 13661 RVA: 0x00124888 File Offset: 0x00122A88
		internal override c00057a m0013c4()
		{
			return base.m0013c5(new c0005e8(this.p000238));
		}

		// Token: 0x0400271A RID: 10010
		private readonly c00058a f001f6b;
	}
}
