using System;
using System.Collections;
using System.Drawing;

namespace Aspose.Words.NS073
{
	// Token: 0x02000604 RID: 1540
	internal class c00067b
	{
		// Token: 0x06003AE6 RID: 15078 RVA: 0x0013B1C4 File Offset: 0x001393C4
		internal c00067b(string familyName)
		{
			this.f001bcb = familyName;
			this.f001bd1 = new Hashtable();
		}

		// Token: 0x17000D7A RID: 3450
		// (get) Token: 0x06003AE7 RID: 15079 RVA: 0x0013B1E0 File Offset: 0x001393E0
		internal string p00052b
		{
			get
			{
				return this.f001bcb;
			}
		}

		// Token: 0x17000D7B RID: 3451
		// (get) Token: 0x06003AE8 RID: 15080 RVA: 0x0013B1E8 File Offset: 0x001393E8
		internal int p000006
		{
			get
			{
				return this.f001bd1.Count;
			}
		}

		// Token: 0x06003AE9 RID: 15081 RVA: 0x0013B1F8 File Offset: 0x001393F8
		internal void m000063(c00066d p0)
		{
			if (p0 == null)
			{
				throw new NullReferenceException("font");
			}
			if (p0.p00052b != this.f001bcb)
			{
				throw new ArgumentException(string.Intern("Font should have the same family name to be added to the family."));
			}
			this.f001bd1[p0.p0000ce] = p0;
		}

		// Token: 0x06003AEA RID: 15082 RVA: 0x0013B250 File Offset: 0x00139450
		internal c00066d m00115e(FontStyle p0, bool p1)
		{
			c00066d c00066d = (c00066d)this.f001bd1[p0];
			if (c00066d != null)
			{
				return c00066d;
			}
			if (p1)
			{
				return null;
			}
			FontStyle fontStyle = p0 & ~FontStyle.Underline;
			c00066d = (c00066d)this.f001bd1[fontStyle];
			if (c00066d != null)
			{
				return c00066d;
			}
			fontStyle = (p0 & ~FontStyle.Strikeout);
			c00066d = (c00066d)this.f001bd1[fontStyle];
			if (c00066d != null)
			{
				return c00066d;
			}
			fontStyle = (p0 & ~FontStyle.Italic);
			c00066d = (c00066d)this.f001bd1[fontStyle];
			if (c00066d != null)
			{
				return c00066d;
			}
			fontStyle = (p0 & ~FontStyle.Bold);
			c00066d = (c00066d)this.f001bd1[fontStyle];
			if (c00066d != null)
			{
				return c00066d;
			}
			fontStyle = FontStyle.Regular;
			c00066d = (c00066d)this.f001bd1[fontStyle];
			if (c00066d != null)
			{
				return c00066d;
			}
			using (IDictionaryEnumerator enumerator = this.f001bd1.GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)enumerator.Current;
					return (c00066d)dictionaryEntry.Value;
				}
			}
			return null;
		}

		// Token: 0x04002AD3 RID: 10963
		private readonly string f001bcb;

		// Token: 0x04002AD4 RID: 10964
		private readonly Hashtable f001bd1;
	}
}
