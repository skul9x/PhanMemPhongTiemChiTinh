using System;
using System.Collections;
using System.Collections.Specialized;
using Aspose.Words.Fonts;
using Aspose.Words.Lists;
using Aspose.Words.NS012;
using Aspose.Words.NS026;

namespace Aspose.Words.NS010
{
	// Token: 0x020000F5 RID: 245
	internal class c0002ee
	{
		// Token: 0x06000A39 RID: 2617 RVA: 0x000285E0 File Offset: 0x000267E0
		internal void m000707(DocumentBase p0)
		{
			this.m000944(p0.Styles);
			this.m000945(p0.Lists);
			this.m000946(p0.FontInfos);
		}

		// Token: 0x06000A3A RID: 2618 RVA: 0x00028608 File Offset: 0x00026808
		private void m000944(StyleCollection p0)
		{
			foreach (object obj in p0)
			{
				Style style = (Style)obj;
				this.m000947(style.p00017e);
			}
		}

		// Token: 0x06000A3B RID: 2619 RVA: 0x00028664 File Offset: 0x00026864
		private void m000945(ListCollection p0)
		{
			for (int i = 0; i < p0.p0002f5; i++)
			{
				c000236 c = p0.m000c1a(i);
				foreach (object obj in c.p0001a0)
				{
					ListLevel listLevel = (ListLevel)obj;
					this.m000947(listLevel.p00017e);
				}
			}
			foreach (object obj2 in p0)
			{
				List list = (List)obj2;
				foreach (object obj3 in list.p0002f3)
				{
					c000237 c2 = (c000237)obj3;
					if (c2.f000b53)
					{
						this.m000947(c2.p000093.p00017e);
					}
				}
			}
		}

		// Token: 0x06000A3C RID: 2620 RVA: 0x0002878C File Offset: 0x0002698C
		private void m000946(FontInfoCollection p0)
		{
			foreach (object obj in this.f000f8d)
			{
				string name = (string)((DictionaryEntry)obj).Key;
				if (!p0.Contains(name))
				{
					p0.m000063(new FontInfo(name));
				}
			}
		}

		// Token: 0x06000A3D RID: 2621 RVA: 0x00028804 File Offset: 0x00026A04
		internal void m000947(c0001fe p0)
		{
			this.m000948(p0, 230);
			this.m000948(p0, 270);
			this.m000948(p0, 235);
			this.m000948(p0, 240);
		}

		// Token: 0x06000A3E RID: 2622 RVA: 0x00028838 File Offset: 0x00026A38
		private void m000948(c0001fe p0, int p1)
		{
			string text = (string)p0.m0006ed(p1);
			if (text != null)
			{
				this.f000f8d[text] = text;
			}
		}

		// Token: 0x0400089B RID: 2203
		private readonly Hashtable f000f8d = CollectionsUtil.CreateCaseInsensitiveHashtable();
	}
}
