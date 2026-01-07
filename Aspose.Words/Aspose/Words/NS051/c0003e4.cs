using System;
using System.Collections;

namespace Aspose.Words.NS051
{
	// Token: 0x0200043A RID: 1082
	internal class c0003e4
	{
		// Token: 0x06002722 RID: 10018 RVA: 0x000DA190 File Offset: 0x000D8390
		internal c0003e4() : this(null)
		{
		}

		// Token: 0x06002723 RID: 10019 RVA: 0x000DA19C File Offset: 0x000D839C
		internal c0003e4(string text)
		{
			this.f000aba = text;
			this.f00152c = new ArrayList();
			this.f00152d = new Hashtable();
			this.m000171(text);
		}

		// Token: 0x06002724 RID: 10020 RVA: 0x000DA1C8 File Offset: 0x000D83C8
		internal string m000bb9(string p0)
		{
			if (p0 == null)
			{
				throw new ArgumentNullException();
			}
			ArrayList arrayList = this.m000bba(p0);
			if (arrayList == null)
			{
				return null;
			}
			c0003e3 c0003e = arrayList[0] as c0003e3;
			return c0003e.f00075f;
		}

		// Token: 0x06002725 RID: 10021 RVA: 0x000DA200 File Offset: 0x000D8400
		internal ArrayList m000bba(string p0)
		{
			if (p0 == null)
			{
				return this.f00152c;
			}
			return this.f00152d[p0] as ArrayList;
		}

		// Token: 0x06002726 RID: 10022 RVA: 0x000DA220 File Offset: 0x000D8420
		private void m000171(string p0)
		{
			this.f00152c.Clear();
			this.f00152d.Clear();
			if (p0 == null)
			{
				return;
			}
			string[] array = p0.Split(new char[]
			{
				';'
			});
			if (array == null)
			{
				return;
			}
			foreach (string text in array)
			{
				if (text.Length != 0)
				{
					string[] array3 = text.Split(new char[]
					{
						'='
					}, 2);
					if (array3 != null)
					{
						c0003e3 c0003e = new c0003e3(array3[0].Trim().ToLower());
						if (array3.Length < 2)
						{
							c0003e.f00075f = "";
						}
						else
						{
							c0003e.f00075f = array3[1];
						}
						this.f00152c.Add(c0003e);
						ArrayList arrayList = this.f00152d[c0003e.f000353] as ArrayList;
						if (arrayList == null)
						{
							arrayList = new ArrayList();
							this.f00152d[c0003e.f000353] = arrayList;
						}
						arrayList.Add(c0003e);
					}
				}
			}
		}

		// Token: 0x06002727 RID: 10023 RVA: 0x000DA32C File Offset: 0x000D852C
		internal static string m000bbb(string p0, string p1)
		{
			c0003e4 c0003e = new c0003e4(p0);
			return c0003e.m000bb9(p1);
		}

		// Token: 0x04002037 RID: 8247
		internal readonly string f000aba;

		// Token: 0x04002038 RID: 8248
		private ArrayList f00152c;

		// Token: 0x04002039 RID: 8249
		private Hashtable f00152d;
	}
}
