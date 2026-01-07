using System;
using Aspose.Words.Lists;
using Aspose.Words.NS013;
using Aspose.Words.NS051;

namespace Aspose.Words.NS043
{
	// Token: 0x020003B9 RID: 953
	internal class c00033f
	{
		// Token: 0x060021D8 RID: 8664 RVA: 0x000B38D4 File Offset: 0x000B1AD4
		internal c00033f(DocumentBuilder builder, c0003d3 listNode, int listLevel)
		{
			this.f00012d = builder;
			this.f001259 = listLevel;
			this.f001258 = true;
			string p = listNode.m000b8f("type", "");
			if (c0001c3.m000666(listNode.p0000a1, "ol"))
			{
				this.f000af5 = this.f00012d.Document.Lists.Add(c00033f.m000a0c(p));
				this.f000af5.ListLevels[0].m000c27(listNode.m000b8f("start", 1));
				return;
			}
			this.f000af5 = this.f00012d.Document.Lists.Add(c00033f.m000a0b(p));
		}

		// Token: 0x060021D9 RID: 8665 RVA: 0x000B3984 File Offset: 0x000B1B84
		internal void m000a0a(c0003d3 p0)
		{
			if (this.f001258)
			{
				this.f001258 = false;
			}
			this.f00012d.ListFormat.List = this.f000af5;
			this.f00012d.ListFormat.ListLevelNumber = (int)((byte)this.f001259);
		}

		// Token: 0x060021DA RID: 8666 RVA: 0x000B39C4 File Offset: 0x000B1BC4
		private static ListTemplate m000a0b(string p0)
		{
			if (p0 != null)
			{
				if (p0 == "disc")
				{
					return ListTemplate.BulletDefault;
				}
				if (p0 == "circle")
				{
					return ListTemplate.BulletCircle;
				}
				if (p0 == "square")
				{
					return ListTemplate.BulletSquare;
				}
			}
			return ListTemplate.BulletDefault;
		}

		// Token: 0x060021DB RID: 8667 RVA: 0x000B3A08 File Offset: 0x000B1C08
		private static ListTemplate m000a0c(string p0)
		{
			if (p0 != null)
			{
				if (p0 == "1")
				{
					return ListTemplate.NumberDefault;
				}
				if (p0 == "a")
				{
					return ListTemplate.NumberLowercaseLetterDot;
				}
				if (p0 == "A")
				{
					return ListTemplate.NumberUppercaseLetterDot;
				}
				if (p0 == "i")
				{
					return ListTemplate.NumberLowercaseRomanDot;
				}
				if (p0 == "I")
				{
					return ListTemplate.NumberUppercaseRomanDot;
				}
			}
			return ListTemplate.NumberDefault;
		}

		// Token: 0x04001D47 RID: 7495
		private DocumentBuilder f00012d;

		// Token: 0x04001D48 RID: 7496
		private bool f001258;

		// Token: 0x04001D49 RID: 7497
		private int f001259;

		// Token: 0x04001D4A RID: 7498
		private List f000af5;
	}
}
