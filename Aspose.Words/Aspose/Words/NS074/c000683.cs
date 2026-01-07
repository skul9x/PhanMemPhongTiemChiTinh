using System;
using System.Collections;
using System.IO;
using Aspose.Words.NS038;
using Aspose.Words.NS040;
using Aspose.Words.NS058;
using Aspose.Words.NS073;

namespace Aspose.Words.NS074
{
	// Token: 0x0200060C RID: 1548
	internal class c000683
	{
		// Token: 0x06003B1F RID: 15135 RVA: 0x0013C678 File Offset: 0x0013A878
		internal c000683(c0001c8 xpsPachage)
		{
			this.f001d82 = xpsPachage;
		}

		// Token: 0x06003B20 RID: 15136 RVA: 0x0013C6CC File Offset: 0x0013A8CC
		internal string m00120d(c00066d p0)
		{
			string text = this.m001212(p0);
			string p = string.Format("../../..{0}", text);
			this.f001601.p000548.p000137.m000063("http://schemas.microsoft.com/xps/2005/06/required-resource", p, false);
			return text;
		}

		// Token: 0x06003B21 RID: 15137 RVA: 0x0013C70C File Offset: 0x0013A90C
		internal string m00120e(c00066d p0, string p1)
		{
			c000670 c = this.m001211(p0);
			string text = "";
			foreach (char c2 in p1)
			{
				if (c.m001168(c2) >= 0)
				{
					text += c2;
				}
			}
			return text;
		}

		// Token: 0x06003B22 RID: 15138 RVA: 0x0013C760 File Offset: 0x0013A960
		internal string m00120f(byte[] p0)
		{
			Guid guid = c000522.m000d9c(p0);
			string text;
			if (this.f001d8b.ContainsKey(guid))
			{
				text = (string)this.f001d8b[guid];
			}
			else
			{
				int p = this.m00114a();
				c0001f2 c0001f = c000683.m001213(p0, p);
				this.f001d82.p000089.m000063(c0001f);
				text = c0001f.p0000a1;
				this.f001d8b.Add(guid, text);
			}
			string p2 = string.Format("../../..{0}", text);
			this.f001601.p000548.p000137.m000063("http://schemas.microsoft.com/xps/2005/06/required-resource", p2, false);
			return text;
		}

		// Token: 0x06003B23 RID: 15139 RVA: 0x0013C808 File Offset: 0x0013AA08
		internal void m001210()
		{
			foreach (object obj in this.f001d8c)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				this.f001d82.p000089.m000063(c000685.m001216((c000670)dictionaryEntry.Value, (string)dictionaryEntry.Key));
			}
		}

		// Token: 0x06003B24 RID: 15140 RVA: 0x0013C888 File Offset: 0x0013AA88
		internal string m0011ae(string p0)
		{
			if (this.f001d8e.ContainsKey(p0))
			{
				return (string)this.f001d8e[p0];
			}
			string text = string.Format("bookmark_{0}", this.f001d8a++);
			this.f001d8e.Add(p0, text);
			return text;
		}

		// Token: 0x06003B25 RID: 15141 RVA: 0x0013C8E4 File Offset: 0x0013AAE4
		private c000670 m001211(c00066d p0)
		{
			string key = this.m001212(p0);
			c000670 c;
			if (this.f001d8c.ContainsKey(key))
			{
				c = (c000670)this.f001d8c[key];
			}
			else
			{
				c = new c000670(p0);
				this.f001d8c.Add(key, c);
			}
			return c;
		}

		// Token: 0x06003B26 RID: 15142 RVA: 0x0013C930 File Offset: 0x0013AB30
		private int m00114a()
		{
			return ++this.f001baf;
		}

		// Token: 0x06003B27 RID: 15143 RVA: 0x0013C950 File Offset: 0x0013AB50
		private string m001212(c00066d p0)
		{
			string text;
			if (this.f001d8d.ContainsKey(p0.p00052f))
			{
				text = (string)this.f001d8d[p0.p00052f];
			}
			else
			{
				Guid guid = Guid.NewGuid();
				string arg = "od" + Path.GetExtension(p0.p00052f).TrimStart(new char[]
				{
					'.'
				}).ToLower();
				string arg2 = guid.ToString("D");
				text = string.Format("/Resources/{0}.{1}", arg2, arg);
				this.f001d8d.Add(p0.p00052f, text);
			}
			return text;
		}

		// Token: 0x06003B28 RID: 15144 RVA: 0x0013C9EC File Offset: 0x0013ABEC
		private static c0001f2 m001213(byte[] p0, int p1)
		{
			enum0002b8 p2 = c0001c1.m000607(p0);
			string partName = string.Format("/Resources/image{0}.{1}", p1, c0001c1.m00060a(p2));
			c0001f2 c0001f = new c0001f2(partName, c000683.m001214(p2));
			c0001f.p0000a4.Write(p0, 0, p0.Length);
			return c0001f;
		}

		// Token: 0x06003B29 RID: 15145 RVA: 0x0013CA38 File Offset: 0x0013AC38
		private static string m001214(enum0002b8 p0)
		{
			switch (p0)
			{
			case enum0002b8.f000b9c:
				return "image/jpeg";
			case enum0002b8.f000b9b:
				return "image/png";
			case enum0002b8.f000eaf:
				return "image/tiff";
			}
			return "image/jpeg";
		}

		// Token: 0x17000D85 RID: 3461
		// (get) Token: 0x06003B2A RID: 15146 RVA: 0x0013CA7C File Offset: 0x0013AC7C
		internal c000684 p000264
		{
			get
			{
				return this.f001d8f;
			}
		}

		// Token: 0x17000D86 RID: 3462
		// (get) Token: 0x06003B2B RID: 15147 RVA: 0x0013CA84 File Offset: 0x0013AC84
		internal c0001c8 p000549
		{
			get
			{
				return this.f001d82;
			}
		}

		// Token: 0x17000D87 RID: 3463
		// (get) Token: 0x06003B2C RID: 15148 RVA: 0x0013CA8C File Offset: 0x0013AC8C
		// (set) Token: 0x06003B2D RID: 15149 RVA: 0x0013CA94 File Offset: 0x0013AC94
		internal c000682 p00054a
		{
			get
			{
				return this.f001601;
			}
			set
			{
				this.f001601 = value;
			}
		}

		// Token: 0x04002B08 RID: 11016
		private readonly c0001c8 f001d82;

		// Token: 0x04002B09 RID: 11017
		private c000682 f001601;

		// Token: 0x04002B0A RID: 11018
		private int f001baf;

		// Token: 0x04002B0B RID: 11019
		private int f001d8a;

		// Token: 0x04002B0C RID: 11020
		private readonly Hashtable f001d8b = new Hashtable();

		// Token: 0x04002B0D RID: 11021
		private readonly Hashtable f001d8c = new Hashtable();

		// Token: 0x04002B0E RID: 11022
		private readonly Hashtable f001d8d = new Hashtable();

		// Token: 0x04002B0F RID: 11023
		private readonly Hashtable f001d8e = new Hashtable();

		// Token: 0x04002B10 RID: 11024
		private readonly c000684 f001d8f = new c000684();
	}
}
