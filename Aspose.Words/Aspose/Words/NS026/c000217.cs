using System;
using System.Collections;
using System.Text;
using Aspose.Words.Lists;
using Aspose.Words.NS012;

namespace Aspose.Words.NS026
{
	// Token: 0x020002C6 RID: 710
	internal class c000217 : c00021d
	{
		// Token: 0x060018F0 RID: 6384 RVA: 0x00075218 File Offset: 0x00073418
		internal c000217(Document doc)
		{
			this.f0000cf = doc;
		}

		// Token: 0x060018F1 RID: 6385 RVA: 0x00075240 File Offset: 0x00073440
		internal bool m000ae7(Paragraph p0)
		{
			ListFormat listFormat = p0.ListFormat;
			int p0002f = p0.ListFormat.p0002f2;
			bool flag = p0002f != 0;
			if (flag)
			{
				if (this.m0012e8(p0002f))
				{
					if (!p0.HasChildNodes)
					{
						Node previousSibling = p0.PreviousSibling;
						flag = ((previousSibling != null && previousSibling.NodeType == NodeType.Paragraph) || !p0.IsEndOfSection);
					}
				}
				else
				{
					flag = (listFormat.ListLevel.p0002f7 && (p0.HasChildNodes || !p0.IsEndOfSection));
				}
			}
			return flag;
		}

		// Token: 0x060018F2 RID: 6386 RVA: 0x000752C4 File Offset: 0x000734C4
		private bool m0012e8(int p0)
		{
			List list = this.f0000cf.Lists.m000c14(p0);
			return this.f001e70.ContainsKey(list.p00019a);
		}

		// Token: 0x060018F3 RID: 6387 RVA: 0x000752FC File Offset: 0x000734FC
		internal void m000a0a(c00028a p0)
		{
			int p0002f = p0.p0002f2;
			if (p0002f == 0)
			{
				return;
			}
			int p = p0.p000093;
			List list = this.f0000cf.Lists.m000c14(p0002f);
			c000221 c = (c000221)this.f001e70[list.p00019a];
			if (c == null)
			{
				c = new c000221(list, p);
				this.f001e70[list.p00019a] = c;
			}
			else
			{
				c.m00071c(list, p);
			}
			this.f001e72 = c.m00071d(p);
			this.f001e73 = this.m0012ea(c);
		}

		// Token: 0x060018F4 RID: 6388 RVA: 0x00075390 File Offset: 0x00073590
		internal void m0012e9(int p0, int p1)
		{
			List list = this.f0000cf.Lists.m000c14(p0);
			this.f001e70.Remove(list.p00019a);
			this.f001e72 = -1;
			this.f001e73 = string.Empty;
		}

		// Token: 0x060018F5 RID: 6389 RVA: 0x000753D8 File Offset: 0x000735D8
		private string m0012ea(c000221 p0)
		{
			this.f001e71.Length = 0;
			ListLevel p = p0.p000188;
			foreach (char c in p.NumberFormat)
			{
				if (c >= '\0' && c <= '\b')
				{
					this.f001e71.Append(this.m0012eb(p0, (int)c));
				}
				else
				{
					this.f001e71.Append(c);
				}
			}
			return this.f001e71.ToString();
		}

		// Token: 0x060018F6 RID: 6390 RVA: 0x00075450 File Offset: 0x00073650
		private string m0012eb(c000221 p0, int p1)
		{
			int p2 = p0.m00071d(p1);
			ListLevel listLevel = p0.m00071e(p1);
			this.f0015e6 = listLevel.TrailingCharacter;
			NumberStyle p3 = listLevel.NumberStyle;
			if (p0.p000188.IsLegal && p1 < p0.p000189)
			{
				p3 = NumberStyle.Arabic;
			}
			return base.m000715(p2, p3, listLevel.NumberFormat);
		}

		// Token: 0x17000614 RID: 1556
		// (get) Token: 0x060018F7 RID: 6391 RVA: 0x000754A8 File Offset: 0x000736A8
		internal int p0005bb
		{
			get
			{
				return this.f001e72;
			}
		}

		// Token: 0x17000615 RID: 1557
		// (get) Token: 0x060018F8 RID: 6392 RVA: 0x000754B0 File Offset: 0x000736B0
		internal string p0005bc
		{
			get
			{
				return this.f001e73;
			}
		}

		// Token: 0x17000616 RID: 1558
		// (get) Token: 0x060018F9 RID: 6393 RVA: 0x000754B8 File Offset: 0x000736B8
		internal ListTrailingCharacter p0005bd
		{
			get
			{
				return this.f0015e6;
			}
		}

		// Token: 0x04001795 RID: 6037
		private readonly Document f0000cf;

		// Token: 0x04001796 RID: 6038
		private readonly Hashtable f001e70 = new Hashtable();

		// Token: 0x04001797 RID: 6039
		private readonly StringBuilder f001e71 = new StringBuilder();

		// Token: 0x04001798 RID: 6040
		private int f001e72;

		// Token: 0x04001799 RID: 6041
		private string f001e73;

		// Token: 0x0400179A RID: 6042
		private ListTrailingCharacter f0015e6;
	}
}
