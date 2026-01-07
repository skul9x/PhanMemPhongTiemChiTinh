using System;
using Aspose.Words.NS013;

namespace Aspose.Words.NS023
{
	// Token: 0x020002B0 RID: 688
	internal class c0001e9
	{
		// Token: 0x06001812 RID: 6162 RVA: 0x0006D76C File Offset: 0x0006B96C
		internal c0001e9(string name, string value)
		{
			this.f00055e = name;
			this.f000a82 = value;
		}

		// Token: 0x17000606 RID: 1542
		// (get) Token: 0x06001813 RID: 6163 RVA: 0x0006D784 File Offset: 0x0006B984
		internal string p0000a1
		{
			get
			{
				return this.f00055e;
			}
		}

		// Token: 0x17000607 RID: 1543
		// (get) Token: 0x06001814 RID: 6164 RVA: 0x0006D78C File Offset: 0x0006B98C
		internal string p000158
		{
			get
			{
				return this.f000a82;
			}
		}

		// Token: 0x06001815 RID: 6165 RVA: 0x0006D794 File Offset: 0x0006B994
		internal static c0001e9 m0006b4(string p0)
		{
			string[] array = p0.Split(new char[]
			{
				':'
			});
			if (array.Length < 2)
			{
				return null;
			}
			string text = array[0].Trim();
			string text2 = array[1].Trim();
			if (!c0001c3.m00064e(text) || !c0001c3.m00064e(text2))
			{
				return null;
			}
			return new c0001e9(text, text2);
		}

		// Token: 0x040016DA RID: 5850
		private readonly string f00055e;

		// Token: 0x040016DB RID: 5851
		private readonly string f000a82;
	}
}
