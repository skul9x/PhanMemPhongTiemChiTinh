using System;
using Aspose.Words.NS013;
using Aspose.Words.NS048;

namespace Aspose.Words.NS046
{
	// Token: 0x020003F1 RID: 1009
	internal class c000399 : c0003a0
	{
		// Token: 0x060023F8 RID: 9208 RVA: 0x000C32A4 File Offset: 0x000C14A4
		internal c000399(c000395 context) : base(context)
		{
		}

		// Token: 0x060023F9 RID: 9209 RVA: 0x000C32B0 File Offset: 0x000C14B0
		protected override bool ParseSingleToken(c000389 token)
		{
			Border p0005b = base.p000275.p0005b3;
			if (p0005b == null)
			{
				return false;
			}
			string a;
			if ((a = token.m000a76()) != null)
			{
				if (!(a == "\\brdrw"))
				{
					if (!(a == "\\brdrcf"))
					{
						if (!(a == "\\brsp"))
						{
							if (!(a == "\\brdrframe"))
							{
								if (!(a == "\\brdrsh"))
								{
									return false;
								}
								p0005b.Shadow = true;
							}
							else
							{
								p0005b.p0002c6 = true;
							}
						}
						else
						{
							p0005b.m000bca(c00026e.m000806(token.m000a81()));
						}
					}
					else
					{
						p0005b.Color = base.p000275.p00038c.get_p000013(token.m000a81());
					}
				}
				else
				{
					p0005b.m000bc8(c00026e.m000806(token.m000a81()));
				}
				return true;
			}
			return false;
		}

		// Token: 0x060023FA RID: 9210 RVA: 0x000C3378 File Offset: 0x000C1578
		protected override bool SearchInEnums(c000389 token)
		{
			if (base.p000275.p0005b3 == null)
			{
				return false;
			}
			object obj = c0003a7.m000ad1(token.m000a76());
			if (obj != null)
			{
				base.p000275.p0005b3.LineStyle = (LineStyle)obj;
				return true;
			}
			return false;
		}
	}
}
