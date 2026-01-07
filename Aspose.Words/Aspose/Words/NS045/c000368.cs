using System;
using System.Collections;
using System.Collections.Specialized;
using System.Text.RegularExpressions;
using Aspose.Words.NS013;
using Aspose.Words.NS037;

namespace Aspose.Words.NS045
{
	// Token: 0x020003C1 RID: 961
	internal class c000368
	{
		// Token: 0x06002246 RID: 8774 RVA: 0x000B573C File Offset: 0x000B393C
		internal c000368(StyleCollection styles)
		{
			int count = styles.Count;
			this.f00138e = new Hashtable(count);
			this.f00138f = new Hashtable();
			this.f001390 = CollectionsUtil.CreateCaseInsensitiveHashtable();
			for (int i = 0; i < count; i++)
			{
				this.m000a44(styles[i]);
			}
		}

		// Token: 0x06002248 RID: 8776 RVA: 0x000B57A8 File Offset: 0x000B39A8
		private void m000a44(Style p0)
		{
			string text;
			if (p0.BuiltIn)
			{
				text = c0001b3.m0005e3(p0.StyleIdentifier, p0.Name);
				text = c0001b3.m0005e4(text);
			}
			else
			{
				text = p0.Name;
			}
			int p0002ee = p0.p0002ee;
			string text2 = this.m000a45("a", text);
			this.f00138e.Add(p0002ee, text2);
			string text3 = p0.Styles.m000c6a(p0, false);
			if (c0001c3.m00064e(text3))
			{
				string[] array = text3.Split(new char[]
				{
					','
				});
				int num = array.Length;
				while (--num >= 0)
				{
					array[num] = this.m000a45(text2, array[num]);
				}
				this.f00138f.Add(p0002ee, array);
			}
		}

		// Token: 0x06002249 RID: 8777 RVA: 0x000B586C File Offset: 0x000B3A6C
		private string m000a45(string p0, string p1)
		{
			string text = c000368.f001391.Replace(p1, string.Empty);
			if (text == string.Empty)
			{
				text = p0;
			}
			text = this.m000a46(text);
			this.f001390.Add(text, null);
			return text;
		}

		// Token: 0x0600224A RID: 8778 RVA: 0x000B58B0 File Offset: 0x000B3AB0
		private string m000a46(string p0)
		{
			c0001c3.m000651(p0, "styleId");
			string text = p0;
			int num = 0;
			while (this.f001390.Contains(text))
			{
				text = p0 + num;
				num++;
			}
			return text;
		}

		// Token: 0x0600224B RID: 8779 RVA: 0x000B58F0 File Offset: 0x000B3AF0
		internal string m000a47(int p0)
		{
			return (string)this.f00138e[p0];
		}

		// Token: 0x0600224C RID: 8780 RVA: 0x000B5908 File Offset: 0x000B3B08
		internal string[] m000a48(int p0)
		{
			return this.f00138f[p0] as string[];
		}

		// Token: 0x04001D74 RID: 7540
		private readonly Hashtable f00138e;

		// Token: 0x04001D75 RID: 7541
		private readonly Hashtable f00138f;

		// Token: 0x04001D76 RID: 7542
		private readonly Hashtable f001390;

		// Token: 0x04001D77 RID: 7543
		private static readonly Regex f001391 = new Regex("[^-a-zA-Z0-9]*", RegexOptions.Compiled | RegexOptions.Singleline);
	}
}
