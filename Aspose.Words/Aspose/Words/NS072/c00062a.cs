using System;
using System.Collections;
using System.Drawing;

namespace Aspose.Words.NS072
{
	// Token: 0x020005AF RID: 1455
	internal class c00062a
	{
		// Token: 0x06003892 RID: 14482 RVA: 0x00130DE4 File Offset: 0x0012EFE4
		internal c00062a(c000624 context)
		{
			this.f000129 = context;
		}

		// Token: 0x06003893 RID: 14483 RVA: 0x00130E20 File Offset: 0x0012F020
		static c00062a()
		{
			c00062a.f001bd5.Add(enum000629.f0007c4, new c00062a.c00062b("Font", "F"));
			c00062a.f001bd5.Add(enum000629.f0008e9, new c00062a.c00062b("Pattern", "P"));
			c00062a.f001bd5.Add(enum000629.f001bcf, new c00062a.c00062b("ExtGState", "GS"));
			c00062a.f001bd5.Add(enum000629.f001bd0, new c00062a.c00062b("XObject", "X"));
		}

		// Token: 0x06003894 RID: 14484 RVA: 0x00130EC8 File Offset: 0x0012F0C8
		internal int m00115d(enum000629 p0)
		{
			return this.m001167(p0).Count;
		}

		// Token: 0x06003895 RID: 14485 RVA: 0x00130ED8 File Offset: 0x0012F0D8
		internal c000628 m00115e(string p0)
		{
			IDictionary dictionary = this.m001167(enum000629.f0007c4);
			return (c000628)dictionary[p0];
		}

		// Token: 0x06003896 RID: 14486 RVA: 0x00130EFC File Offset: 0x0012F0FC
		internal c000628 m000694(string p0, FontStyle p1, bool p2)
		{
			IDictionary dictionary = this.m001167(enum000629.f0007c4);
			string key = c00062a.m000695(p0, p1, p2);
			c000628 c = (c000628)dictionary[key];
			if (c == null)
			{
				c = c000628.m00115b(this.f000129, p0, p1, p2);
				dictionary[key] = c;
			}
			return c;
		}

		// Token: 0x06003897 RID: 14487 RVA: 0x00130F44 File Offset: 0x0012F144
		private static string m000695(string p0, FontStyle p1, bool p2)
		{
			return string.Format("{0}{1}{2}", p0, (int)p1, p2);
		}

		// Token: 0x06003898 RID: 14488 RVA: 0x00130F60 File Offset: 0x0012F160
		internal c00063f m00115f(Brush p0)
		{
			c00063f c00063f = c00063f.m001185(p0, this.f000129);
			IDictionary dictionary = this.m001167(enum000629.f0008e9);
			dictionary[c00063f.p0004e6] = c00063f;
			return c00063f;
		}

		// Token: 0x06003899 RID: 14489 RVA: 0x00130F90 File Offset: 0x0012F190
		internal c000641 m001160()
		{
			c000641 c = new c000641(this.f000129);
			IDictionary dictionary = this.m001167(enum000629.f001bcf);
			dictionary[c.p0004e6] = c;
			return c;
		}

		// Token: 0x0600389A RID: 14490 RVA: 0x00130FC0 File Offset: 0x0012F1C0
		internal c00065b m001161(c000659 p0)
		{
			IDictionary dictionary = this.m001167(enum000629.f001bd0);
			int hashCode = p0.GetHashCode();
			c00065b c00065b = (c00065b)dictionary[hashCode];
			if (c00065b == null)
			{
				c00065b = new c00065b(this.f000129, p0);
				dictionary[hashCode] = c00065b;
			}
			return c00065b;
		}

		// Token: 0x0600389B RID: 14491 RVA: 0x0013100C File Offset: 0x0012F20C
		internal void m001162(c000621 p0)
		{
			this.m00113a(enum000629.f0007c4, p0);
			this.m00113a(enum000629.f0008e9, p0);
			this.m00113a(enum000629.f001bcf, p0);
			this.m00113a(enum000629.f001bd0, p0);
		}

		// Token: 0x0600389C RID: 14492 RVA: 0x00131030 File Offset: 0x0012F230
		internal void m001163(c000621 p0)
		{
			this.m001164(enum000629.f0007c4, p0);
			this.m001164(enum000629.f0008e9, p0);
			this.m001164(enum000629.f001bcf, p0);
			this.m001164(enum000629.f001bd0, p0);
		}

		// Token: 0x0600389D RID: 14493 RVA: 0x00131054 File Offset: 0x0012F254
		private void m00113a(enum000629 p0, c000621 p1)
		{
			IDictionary dictionary = this.m001167(p0);
			if (dictionary.Count == 0)
			{
				return;
			}
			p1.m000006("/{0}", c00062a.m001165(p0));
			p1.m001138();
			foreach (object obj in dictionary)
			{
				c000623 c = (c000623)((DictionaryEntry)obj).Value;
				p1.m00113a(string.Format("/{0}", c.p0004e6), c.p0004e4);
			}
			p1.m001139();
		}

		// Token: 0x0600389E RID: 14494 RVA: 0x001310FC File Offset: 0x0012F2FC
		private void m001164(enum000629 p0, c000621 p1)
		{
			IDictionary dictionary = this.m001167(p0);
			if (dictionary.Count == 0)
			{
				return;
			}
			foreach (object obj in dictionary)
			{
				c000623 c = (c000623)((DictionaryEntry)obj).Value;
				c.WriteToPdf(p1);
			}
		}

		// Token: 0x0600389F RID: 14495 RVA: 0x00131174 File Offset: 0x0012F374
		internal static string m001165(enum000629 p0)
		{
			return ((c00062a.c00062b)c00062a.f001bd5[p0]).f000353;
		}

		// Token: 0x060038A0 RID: 14496 RVA: 0x00131190 File Offset: 0x0012F390
		internal static string m001166(enum000629 p0)
		{
			return ((c00062a.c00062b)c00062a.f001bd5[p0]).f001bd6;
		}

		// Token: 0x060038A1 RID: 14497 RVA: 0x001311AC File Offset: 0x0012F3AC
		private IDictionary m001167(enum000629 p0)
		{
			switch (p0)
			{
			case enum000629.f0007c4:
				return this.f001bd1;
			case enum000629.f0008e9:
				return this.f001bd2;
			case enum000629.f001bcf:
				return this.f001bd3;
			case enum000629.f001bd0:
				return this.f001bd4;
			default:
				throw new InvalidOperationException(string.Intern("Unknown resource type."));
			}
		}

		// Token: 0x0400289E RID: 10398
		private readonly c000624 f000129;

		// Token: 0x0400289F RID: 10399
		private readonly Hashtable f001bd1 = new Hashtable();

		// Token: 0x040028A0 RID: 10400
		private readonly Hashtable f001bd2 = new Hashtable();

		// Token: 0x040028A1 RID: 10401
		private readonly Hashtable f001bd3 = new Hashtable();

		// Token: 0x040028A2 RID: 10402
		private readonly Hashtable f001bd4 = new Hashtable();

		// Token: 0x040028A3 RID: 10403
		private static readonly Hashtable f001bd5 = new Hashtable();

		// Token: 0x020005B0 RID: 1456
		private struct c00062b
		{
			// Token: 0x060038A2 RID: 14498 RVA: 0x00131204 File Offset: 0x0012F404
			internal c00062b(string name, string briefName)
			{
				this.f000353 = name;
				this.f001bd6 = briefName;
			}

			// Token: 0x040028A4 RID: 10404
			internal readonly string f000353;

			// Token: 0x040028A5 RID: 10405
			internal readonly string f001bd6;
		}
	}
}
