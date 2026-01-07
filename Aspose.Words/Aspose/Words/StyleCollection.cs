using System;
using System.Collections;
using System.IO;
using System.Reflection;
using System.Text;
using Aspose.Words.Lists;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS026;

namespace Aspose.Words
{
	// Token: 0x02000660 RID: 1632
	public class StyleCollection : IEnumerable
	{
		// Token: 0x06003F1D RID: 16157 RVA: 0x00145E98 File Offset: 0x00144098
		internal StyleCollection(DocumentBase doc)
		{
			this.f0004d9 = doc;
		}

		// Token: 0x17000EF6 RID: 3830
		// (get) Token: 0x06003F1F RID: 16159 RVA: 0x00145F00 File Offset: 0x00144100
		public DocumentBase Document
		{
			get
			{
				return this.f0004d9;
			}
		}

		// Token: 0x17000EF7 RID: 3831
		// (get) Token: 0x06003F20 RID: 16160 RVA: 0x00145F08 File Offset: 0x00144108
		public int Count
		{
			get
			{
				return this.f00166f.p000006;
			}
		}

		// Token: 0x17000EF8 RID: 3832
		public Style this[string name]
		{
			get
			{
				return this.m000c6c(name, true);
			}
		}

		// Token: 0x17000EF9 RID: 3833
		public Style this[StyleIdentifier sti]
		{
			get
			{
				return this.m000c6d(sti, true);
			}
		}

		// Token: 0x17000EFA RID: 3834
		public Style this[int index]
		{
			get
			{
				return (Style)this.f00166f.m00006b(index);
			}
		}

		// Token: 0x17000EFB RID: 3835
		// (get) Token: 0x06003F24 RID: 16164 RVA: 0x00145F44 File Offset: 0x00144144
		internal int p000347
		{
			get
			{
				if (this.f00166f.p000006 <= 0)
				{
					return -1;
				}
				return this.f00166f.m00006c(this.f00166f.p000006 - 1);
			}
		}

		// Token: 0x17000EFC RID: 3836
		// (get) Token: 0x06003F25 RID: 16165 RVA: 0x00145F70 File Offset: 0x00144170
		internal c0001fe p000348
		{
			get
			{
				return this.f00166d;
			}
		}

		// Token: 0x17000EFD RID: 3837
		// (get) Token: 0x06003F26 RID: 16166 RVA: 0x00145F78 File Offset: 0x00144178
		internal c00028a p000349
		{
			get
			{
				return this.f00166e;
			}
		}

		// Token: 0x17000EFE RID: 3838
		// (get) Token: 0x06003F27 RID: 16167 RVA: 0x00145F80 File Offset: 0x00144180
		private static StyleCollection p00034a
		{
			get
			{
				if (StyleCollection.f001673 == null)
				{
					lock (StyleCollection.f001674)
					{
						if (StyleCollection.f001673 == null)
						{
							using (Stream stream = c0001c3.m000648(Assembly.GetExecutingAssembly(), "Aspose.Words.Resources.AllStyles.doc"))
							{
								StyleCollection.f001673 = new Document(stream);
							}
						}
					}
				}
				return StyleCollection.f001673.Styles;
			}
		}

		// Token: 0x06003F28 RID: 16168 RVA: 0x00146000 File Offset: 0x00144200
		private static string m000c66()
		{
			return "Aspose.Words.Resources.AllStyles.doc";
		}

		// Token: 0x17000EFF RID: 3839
		// (get) Token: 0x06003F29 RID: 16169 RVA: 0x00146008 File Offset: 0x00144208
		internal c000238 p00027d
		{
			get
			{
				return this.f001672;
			}
		}

		// Token: 0x06003F2A RID: 16170 RVA: 0x00146010 File Offset: 0x00144210
		internal int m000c67()
		{
			int num = Math.Max(this.p000347, 14) + 1;
			if (num >= 4095)
			{
				throw new InvalidOperationException(string.Intern("There are too many styles in the document."));
			}
			return num;
		}

		// Token: 0x06003F2B RID: 16171 RVA: 0x00146048 File Offset: 0x00144248
		public IEnumerator GetEnumerator()
		{
			return this.f001670.Values.GetEnumerator();
		}

		// Token: 0x06003F2C RID: 16172 RVA: 0x0014605C File Offset: 0x0014425C
		public Style Add(StyleType type, string name)
		{
			if (type == StyleType.Table)
			{
				throw new ArgumentException(string.Intern("Cannot create table styles."), "type");
			}
			c0001c3.m000651(name, "name");
			Style style = Style.m000c57(type, this.m000c67(), StyleIdentifier.User, name);
			if (type == StyleType.List)
			{
				List list = c0000ac.m00019e(this.Document.Lists, ListTemplate.NumberDefault);
				list.p0002f4.p00019f = style.p0002ee;
				style.p00017d.p0002f2 = list.ListId;
			}
			this.m000063(style);
			return style;
		}

		// Token: 0x06003F2D RID: 16173 RVA: 0x001460E4 File Offset: 0x001442E4
		internal void m000063(Style p0)
		{
			if (p0 == null)
			{
				throw new ArgumentNullException("style");
			}
			if (p0.Styles != null)
			{
				throw new ArgumentException(string.Intern("Style already belongs to another collection of styles."));
			}
			if (this.f001670.Contains(p0.Name))
			{
				throw new ArgumentException(string.Intern("Cannot add a style because a style with the same name already exists."));
			}
			if (p0.BuiltIn && this.f001671.m000066((int)p0.StyleIdentifier))
			{
				throw new ArgumentException(string.Intern("Cannot add a style because a style with this identifier already exists."));
			}
			this.f00166f.m000063(p0.p0002ee, p0);
			this.f001670.Add(p0.Name, p0);
			if (p0.BuiltIn)
			{
				this.f001671.m000063((int)p0.StyleIdentifier, p0);
			}
			p0.m000c58(this);
		}

		// Token: 0x06003F2E RID: 16174 RVA: 0x001461B0 File Offset: 0x001443B0
		internal void m000c68(Style p0, string[] p1)
		{
			if (this.f001670.Contains(p0.Name))
			{
				p0.m000c0d(this.m000c69(p0.Name));
			}
			if (p0.BuiltIn && this.f001671.m000066((int)p0.StyleIdentifier))
			{
				p0.m000c5b(StyleIdentifier.User);
			}
			this.m000063(p0);
			if (p1 != null)
			{
				for (int i = 0; i < p1.Length; i++)
				{
					this.f001670.Add(this.m000c69(p1[i]), p0);
				}
			}
		}

		// Token: 0x06003F2F RID: 16175 RVA: 0x00146238 File Offset: 0x00144438
		internal string m000c69(string p0)
		{
			string text = p0;
			int num = 0;
			while (this.f001670.Contains(text))
			{
				text = string.Format("{0}_{1}", p0, num);
				num++;
			}
			return text;
		}

		// Token: 0x06003F30 RID: 16176 RVA: 0x00146270 File Offset: 0x00144470
		internal StyleCollection m0000f3(DocumentBase p0)
		{
			StyleCollection styleCollection = (StyleCollection)base.MemberwiseClone();
			styleCollection.f0004d9 = p0;
			styleCollection.f00166d = (c0001fe)this.f00166d.Clone();
			styleCollection.f00166e = (c00028a)this.f00166e.Clone();
			styleCollection.f00166f = new c00002f();
			styleCollection.f001670 = new c00028d();
			styleCollection.f001671 = new c00002f();
			for (int i = 0; i < this.f00166f.p000006; i++)
			{
				Style style = (Style)this.f00166f.m00006b(i);
				styleCollection.m000063(style.m0000f3());
			}
			foreach (object obj in this.f001670)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				string text = (string)dictionaryEntry.Key;
				Style style2 = (Style)dictionaryEntry.Value;
				if (text != style2.Name)
				{
					Style value = styleCollection.m000c6c(style2.Name, false);
					styleCollection.f001670.Add(text, value);
				}
			}
			styleCollection.f001672 = this.f001672.m0000f3();
			return styleCollection;
		}

		// Token: 0x06003F31 RID: 16177 RVA: 0x001463B8 File Offset: 0x001445B8
		internal string m000c6a(Style p0, bool p1)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (p1)
			{
				stringBuilder.Append(p0.Name);
			}
			for (int i = 0; i < this.f001670.Count; i++)
			{
				Style style = (Style)this.f001670.GetByIndex(i);
				string text = (string)this.f001670.GetKey(i);
				if (p0 == style && p0.Name != text)
				{
					if (stringBuilder.Length > 0)
					{
						stringBuilder.Append(",");
					}
					stringBuilder.Append(text);
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06003F32 RID: 16178 RVA: 0x0014644C File Offset: 0x0014464C
		internal Style m000c6b(int p0, bool p1)
		{
			Style style = (Style)this.f00166f.get_p000013(p0);
			if (style == null && p1)
			{
				Style style2 = StyleCollection.p00034a.m000c6b(p0, false);
				if (style2 != null)
				{
					style = this.m000c43(style2);
				}
			}
			return style;
		}

		// Token: 0x06003F33 RID: 16179 RVA: 0x0014648C File Offset: 0x0014468C
		internal Style m000c6c(string p0, bool p1)
		{
			c0001c3.m000650(p0, "name");
			Style style = (Style)this.f001670[p0];
			if (style == null && p1)
			{
				Style style2 = StyleCollection.p00034a.m000c6c(p0, false);
				if (style2 != null)
				{
					style = this.m000c43(style2);
				}
			}
			return style;
		}

		// Token: 0x06003F34 RID: 16180 RVA: 0x001464D8 File Offset: 0x001446D8
		internal Style m000c6d(StyleIdentifier p0, bool p1)
		{
			if (p0 == StyleIdentifier.User)
			{
				throw new ArgumentException(string.Intern("Cannot return user defined styles by style identifier."));
			}
			Style style = (Style)this.f001671.get_p000013((int)p0);
			if (style == null && p1)
			{
				Style style2 = StyleCollection.p00034a.m000c6d(p0, false);
				if (style2 != null)
				{
					style = this.m000c43(style2);
				}
			}
			return style;
		}

		// Token: 0x06003F35 RID: 16181 RVA: 0x00146530 File Offset: 0x00144730
		internal bool m000066(StyleIdentifier p0)
		{
			return this.f001671.m000067((int)p0);
		}

		// Token: 0x06003F36 RID: 16182 RVA: 0x00146540 File Offset: 0x00144740
		internal Style m000c6e(Style p0)
		{
			if (p0.BuiltIn)
			{
				Style style = this.m000c6d(p0.StyleIdentifier, false);
				if (style != null)
				{
					return style;
				}
			}
			return this.m000c6c(p0.Name, false);
		}

		// Token: 0x06003F37 RID: 16183 RVA: 0x00146578 File Offset: 0x00144778
		internal Style m000c6f(int p0, int p1)
		{
			bool p2 = p0 <= 14;
			Style style = this.m000c6b(p0, p2);
			if (style != null)
			{
				return style;
			}
			style = this.m000c6b(p1, p2);
			if (style != null)
			{
				return style;
			}
			throw new InvalidOperationException(string.Intern("Cannot find a style with this istd."));
		}

		// Token: 0x06003F38 RID: 16184 RVA: 0x001465BC File Offset: 0x001447BC
		internal Style m000c70(string p0)
		{
			Style style = this[p0];
			if (style == null)
			{
				throw new InvalidOperationException(string.Format(string.Intern("Cannot find style '{0}'."), p0));
			}
			return style;
		}

		// Token: 0x06003F39 RID: 16185 RVA: 0x001465F0 File Offset: 0x001447F0
		internal Style m000c71(StyleIdentifier p0)
		{
			Style style = this[p0];
			if (style == null)
			{
				throw new InvalidOperationException(string.Intern("Cannot find a style with this style identifier."));
			}
			return style;
		}

		// Token: 0x06003F3A RID: 16186 RVA: 0x0014661C File Offset: 0x0014481C
		private Style m000c43(Style p0)
		{
			c000293 p = new c000293(p0.Document, this.Document, ImportFormatMode.UseDestinationStyles);
			return this.m000c43(p, p0);
		}

		// Token: 0x06003F3B RID: 16187 RVA: 0x00146644 File Offset: 0x00144844
		internal Style m000c43(c000293 p0, Style p1)
		{
			if (p1 == null)
			{
				throw new ArgumentNullException("srcStyle");
			}
			if (p1.Styles == this)
			{
				return p1;
			}
			if (p0.p0001dd.Contains(p1.p0002ee))
			{
				int p2 = (int)p0.p0001dd[p1.p0002ee];
				return this.m000c6b(p2, false);
			}
			Style style;
			if (p1.StyleIdentifier == StyleIdentifier.DefaultParagraphFont)
			{
				style = this.m000c6d(StyleIdentifier.DefaultParagraphFont, false);
				if (style != null)
				{
					return style;
				}
				style = p1.m0000f3();
			}
			else
			{
				switch (p0.p0001dc)
				{
				case ImportFormatMode.UseDestinationStyles:
					style = this.m000c6e(p1);
					if (style != null)
					{
						return style;
					}
					style = p1.m0000f3();
					if (p1.p0002ee > 14)
					{
						style.m000c5a(this.m000c67());
					}
					break;
				case ImportFormatMode.KeepSourceFormatting:
					style = p1.m0000f3();
					if (this.m000c6e(p1) == null)
					{
						if (p1.p0002ee > 14)
						{
							style.m000c5a(this.m000c67());
						}
					}
					else
					{
						style.m000c0d(this.m000c69(style.Name));
						style.m000c5a(this.m000c67());
						style.m000c5b(StyleIdentifier.User);
					}
					break;
				default:
					throw new InvalidOperationException(string.Intern("Unknown import format action."));
				}
			}
			this.m000063(style);
			p0.p0001dd.Add(p1.p0002ee, style.p0002ee);
			StyleType type = p1.Type;
			if (type != StyleType.Paragraph)
			{
				if (type == StyleType.List)
				{
					StyleCollection.m000c72(p0, p1, style);
				}
			}
			else
			{
				StyleCollection.m000c72(p0, p1, style);
			}
			if (p1.p00033c != 4095)
			{
				style.p00033c = this.m000c43(p0, p1.m000c5c()).p0002ee;
			}
			if (p1.p00033d != 4095)
			{
				style.p00033d = this.m000c43(p0, p1.m000c5d()).p0002ee;
			}
			if (p1.p00033e != 4095)
			{
				style.p00033e = this.m000c43(p0, p1.m000c5e()).p0002ee;
			}
			return style;
		}

		// Token: 0x06003F3C RID: 16188 RVA: 0x00146838 File Offset: 0x00144A38
		private static void m000c72(c000293 p0, Style p1, Style p2)
		{
			if (!p1.p00017d.p0005d0)
			{
				return;
			}
			int p0002f = p1.p00017d.p0002f2;
			int p0002f2 = p0.p0001db.m000c1f(p0, p0002f);
			p2.p00017d.p0002f2 = p0002f2;
			if (p2.Type == StyleType.List)
			{
				p2.List.p0002f4.p00019f = p2.p0002ee;
			}
		}

		// Token: 0x06003F3D RID: 16189 RVA: 0x00146898 File Offset: 0x00144A98
		internal void m000c73()
		{
			this.m000c6d(StyleIdentifier.Normal, true);
			this.m000c6d(StyleIdentifier.DefaultParagraphFont, true);
		}

		// Token: 0x06003F3E RID: 16190 RVA: 0x001468B0 File Offset: 0x00144AB0
		internal void m000c60()
		{
			ArrayList arrayList = new ArrayList();
			foreach (object obj in this)
			{
				Style value = (Style)obj;
				arrayList.Add(value);
			}
			foreach (object obj2 in arrayList)
			{
				Style style = (Style)obj2;
				style.m000c60();
			}
		}

		// Token: 0x04002D03 RID: 11523
		internal const int f001667 = 15;

		// Token: 0x04002D04 RID: 11524
		internal const int f001668 = 14;

		// Token: 0x04002D05 RID: 11525
		internal const int f001669 = 156;

		// Token: 0x04002D06 RID: 11526
		internal const int f00166a = 267;

		// Token: 0x04002D07 RID: 11527
		internal const int f00166b = 4;

		// Token: 0x04002D08 RID: 11528
		internal const int f00166c = 7;

		// Token: 0x04002D09 RID: 11529
		private DocumentBase f0004d9;

		// Token: 0x04002D0A RID: 11530
		private c0001fe f00166d = new c0001fe();

		// Token: 0x04002D0B RID: 11531
		private c00028a f00166e = new c00028a();

		// Token: 0x04002D0C RID: 11532
		private c00002f f00166f = new c00002f();

		// Token: 0x04002D0D RID: 11533
		private c00028d f001670 = new c00028d();

		// Token: 0x04002D0E RID: 11534
		private c00002f f001671 = new c00002f();

		// Token: 0x04002D0F RID: 11535
		private c000238 f001672 = new c000238();

		// Token: 0x04002D10 RID: 11536
		private static Document f001673;

		// Token: 0x04002D11 RID: 11537
		private static readonly object f001674 = new object();
	}
}
