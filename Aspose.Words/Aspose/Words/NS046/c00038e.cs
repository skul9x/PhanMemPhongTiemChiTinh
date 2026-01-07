using System;
using System.Collections;
using Aspose.Words.NS026;
using Aspose.Words.NS037;
using Aspose.Words.NS054;

namespace Aspose.Words.NS046
{
	// Token: 0x020003E7 RID: 999
	internal class c00038e : c00036c
	{
		// Token: 0x06002376 RID: 9078 RVA: 0x000C013C File Offset: 0x000BE33C
		internal c00038e(c000395 context, Hashtable listStyles) : base(context)
		{
			this.f0013d6 = listStyles;
			this.f0013d7 = new Hashtable();
		}

		// Token: 0x06002377 RID: 9079 RVA: 0x000C0158 File Offset: 0x000BE358
		internal override void m000a49(c000389 p0)
		{
			enum00039f p00000a = base.p000276.p00000a;
			if (p00000a != enum00039f.f001417)
			{
				return;
			}
			this.f000af4 = new c000236(base.p00001f);
			base.p00001f.Lists.m000c19(this.f000af4);
		}

		// Token: 0x06002378 RID: 9080 RVA: 0x000C01A0 File Offset: 0x000BE3A0
		internal override void m000a4a()
		{
			if (base.p000276.p00000a != enum00039f.f001416)
			{
				return;
			}
			foreach (object obj in this.f0013d7)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				int p = (int)dictionaryEntry.Key;
				c000236 c = base.p00001f.Lists.m000c1b(p);
				c000236 c2 = (c000236)dictionaryEntry.Value;
				c2.p00019f = c.p00019f;
			}
		}

		// Token: 0x06002379 RID: 9081 RVA: 0x000C0240 File Offset: 0x000BE440
		internal override void m000a4d(c000389 p0)
		{
			string a;
			if ((a = p0.m000a76()) != null)
			{
				if (a == "\\listid")
				{
					this.f000af4.m000761(p0.m000a81());
					return;
				}
				if (a == "\\listtemplateid")
				{
					this.f000af4.m000763(p0.m000a81());
					return;
				}
				if (a == "\\listsimple")
				{
					this.f000af4.m000762(p0.m000a78() ? enum0001cf.f00098d : enum0001cf.f00098e);
					return;
				}
				if (a == "\\listhybrid")
				{
					this.f000af4.m000762(enum0001cf.f00098f);
					return;
				}
				if (!(a == "\\liststyleid"))
				{
					return;
				}
				this.f0013d7[p0.m000a81()] = this.f000af4;
			}
		}

		// Token: 0x0600237A RID: 9082 RVA: 0x000C0304 File Offset: 0x000BE504
		internal override void m000a4e(c000389 p0)
		{
			switch (base.p000276.p00000a)
			{
			case enum00039f.f001418:
				this.f000af4.p0000a1 = p0.m000a7a().Trim();
				return;
			case enum00039f.f001419:
				this.m000a95(p0.m000a7a().Trim());
				return;
			default:
				return;
			}
		}

		// Token: 0x0600237B RID: 9083 RVA: 0x000C0358 File Offset: 0x000BE558
		private void m000a95(string p0)
		{
			Style style = Style.m000c57(StyleType.List);
			string p = c0001b3.m0005e5(p0);
			c0004c4.m000c8e(p, base.p00001f.Styles, false, style);
			style.p00033c = 12;
			base.p00001f.Styles.m000c68(style, null);
			this.f000af4.p00019f = style.p0002ee;
			this.f0013d6.Add(this.f000af4.p00019a, style);
		}

		// Token: 0x0600237C RID: 9084 RVA: 0x000C03D0 File Offset: 0x000BE5D0
		internal override c00036c m000a4f(c00039e p0)
		{
			enum00039f p00000a = p0.p00000a;
			switch (p00000a)
			{
			case enum00039f.f001417:
			case enum00039f.f001418:
			case enum00039f.f001419:
				return this;
			case enum00039f.f000acd:
				return new c000393(base.p000275, this.f000af4.p0001a0);
			case enum00039f.f00141a:
			case enum00039f.f00141b:
			case enum00039f.f00141c:
			case enum00039f.f00141d:
				goto IL_6E;
			case enum00039f.f00141e:
				break;
			default:
				switch (p00000a)
				{
				case enum00039f.f00142e:
					break;
				case enum00039f.f0008eb:
					return new c00038f(base.p000275);
				default:
					goto IL_6E;
				}
				break;
			}
			return this;
			IL_6E:
			return null;
		}

		// Token: 0x04001E01 RID: 7681
		private readonly Hashtable f0013d6;

		// Token: 0x04001E02 RID: 7682
		private readonly Hashtable f0013d7;

		// Token: 0x04001E03 RID: 7683
		private c000236 f000af4;
	}
}
