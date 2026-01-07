using System;
using System.Collections;
using Aspose.Words.Lists;

namespace Aspose.Words.NS046
{
	// Token: 0x020003E6 RID: 998
	internal class c00038d : c00036c
	{
		// Token: 0x06002371 RID: 9073 RVA: 0x000C0004 File Offset: 0x000BE204
		internal c00038d(c000395 context, Hashtable listStyles) : base(context)
		{
			this.f0013d6 = listStyles;
		}

		// Token: 0x06002372 RID: 9074 RVA: 0x000C0014 File Offset: 0x000BE214
		internal override void m000a49(c000389 p0)
		{
			if (base.p000276.p00000a == enum00039f.f00141c)
			{
				this.f000af5 = new List(base.p00001f, 0);
				base.p00001f.Lists.m000c18(this.f000af5);
			}
		}

		// Token: 0x06002373 RID: 9075 RVA: 0x000C0050 File Offset: 0x000BE250
		internal override void m000a4a()
		{
			if (base.p000276.p00000a == enum00039f.f00141c)
			{
				Style style = (Style)this.f0013d6[this.f000af5.p00019a];
				if (style != null)
				{
					style.p00017d.p0002f2 = this.f000af5.ListId;
				}
			}
		}

		// Token: 0x06002374 RID: 9076 RVA: 0x000C00A8 File Offset: 0x000BE2A8
		internal override void m000a4d(c000389 p0)
		{
			string a;
			if ((a = p0.m000a76()) != null)
			{
				if (a == "\\listid")
				{
					this.f000af5.p00019a = p0.m000a81();
					return;
				}
				if (!(a == "\\ls"))
				{
					return;
				}
				this.f000af5.m000c0f(p0.m000a81());
			}
		}

		// Token: 0x06002375 RID: 9077 RVA: 0x000C0100 File Offset: 0x000BE300
		internal override c00036c m000a4f(c00039e p0)
		{
			switch (p0.p00000a)
			{
			case enum00039f.f00141c:
				return this;
			case enum00039f.f00141d:
				return new c000386(base.p000275, this.f000af5);
			default:
				return null;
			}
		}

		// Token: 0x04001DFF RID: 7679
		private readonly Hashtable f0013d6;

		// Token: 0x04001E00 RID: 7680
		private List f000af5;
	}
}
