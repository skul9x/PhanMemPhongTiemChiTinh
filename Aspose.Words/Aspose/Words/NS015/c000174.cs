using System;
using Aspose.Words.NS032;
using Aspose.Words.NS034;
using Aspose.Words.Properties;

namespace Aspose.Words.NS015
{
	// Token: 0x0200024C RID: 588
	internal class c000174
	{
		// Token: 0x060013E1 RID: 5089 RVA: 0x00050F40 File Offset: 0x0004F140
		private c000174()
		{
		}

		// Token: 0x060013E2 RID: 5090 RVA: 0x00050F48 File Offset: 0x0004F148
		internal static void m00001a(c0000d6 p0)
		{
			c0000de c0000de = p0.p00008a.m00024d("/meta.xml");
			if (c0000de == null)
			{
				return;
			}
			c0000dc c0000dc = new c0000dc(c0000de);
			p0.p00008b = c0000dc;
			while (c0000dc.m000238("document-meta"))
			{
				string p0001e;
				if ((p0001e = c0000dc.p0001e3) != null && p0001e == "meta")
				{
					c000174.m0004a1(p0);
				}
				else
				{
					c0000dc.m00087d();
				}
			}
		}

		// Token: 0x060013E3 RID: 5091 RVA: 0x00050FAC File Offset: 0x0004F1AC
		private static void m0004a1(c0000d6 p0)
		{
			c0000dc p00008b = p0.p00008b;
			BuiltInDocumentProperties builtInDocumentProperties = p0.p00001f.BuiltInDocumentProperties;
			while (p0.p00008b.m000238("meta"))
			{
				string p0001e;
				switch (p0001e = p0.p00008b.p0001e3)
				{
				case "initial-creator":
					builtInDocumentProperties.Author = p00008b.m000545();
					continue;
				case "creator":
					builtInDocumentProperties.LastSavedBy = p00008b.m000545();
					continue;
				case "title":
					builtInDocumentProperties.Title = p00008b.m000545();
					continue;
				case "creation-date":
					builtInDocumentProperties.CreatedTime = c000158.m00041f(p00008b.m000545());
					continue;
				case "date":
					builtInDocumentProperties.LastSavedTime = c000158.m00041f(p00008b.m000545());
					continue;
				case "editing-cycles":
					builtInDocumentProperties.RevisionNumber = int.Parse(p00008b.m000545());
					continue;
				case "document-statistic":
					c000174.m0004a3(p0);
					continue;
				case "user-defined":
					c000174.m0004a2(p0);
					continue;
				}
				p0.p00008b.m00087d();
			}
		}

		// Token: 0x060013E4 RID: 5092 RVA: 0x00051130 File Offset: 0x0004F330
		private static void m0004a2(c0000d6 p0)
		{
			c0000dc p00008b = p0.p00008b;
			p00008b.m000880();
			string name = "";
			string text = "";
			while (p00008b.m000881())
			{
				string p0001e;
				if ((p0001e = p00008b.p0001e3) != null)
				{
					if (!(p0001e == "name"))
					{
						if (p0001e == "type")
						{
							text = p00008b.p000158;
						}
					}
					else
					{
						name = p00008b.p000158;
						if (p0.p00001f.CustomDocumentProperties.Contains(name))
						{
							return;
						}
					}
				}
			}
			string text2 = p00008b.m000545();
			string a;
			if ((a = text) != null)
			{
				if (a == "boolean")
				{
					p0.p00001f.CustomDocumentProperties.Add(name, bool.Parse(text2));
					return;
				}
				if (a == "date" || a == "time")
				{
					p0.p00001f.CustomDocumentProperties.Add(name, c000158.m00041f(text2));
					return;
				}
				if (a == "float")
				{
					p0.p00001f.CustomDocumentProperties.Add(name, c000158.m00040f(text2));
					return;
				}
			}
			p0.p00001f.CustomDocumentProperties.Add(name, text2);
		}

		// Token: 0x060013E5 RID: 5093 RVA: 0x00051258 File Offset: 0x0004F458
		private static void m0004a3(c0000d6 p0)
		{
			c0000dc p00008b = p0.p00008b;
			BuiltInDocumentProperties builtInDocumentProperties = p0.p00001f.BuiltInDocumentProperties;
			while (p00008b.m000881())
			{
				string p0001e;
				if ((p0001e = p00008b.p0001e3) != null)
				{
					if (!(p0001e == "page-count"))
					{
						if (!(p0001e == "paragraph-count"))
						{
							if (!(p0001e == "row-count"))
							{
								if (!(p0001e == "word-count"))
								{
									if (p0001e == "character-count")
									{
										builtInDocumentProperties.Characters = int.Parse(p00008b.p000158);
									}
								}
								else
								{
									builtInDocumentProperties.Words = int.Parse(p00008b.p000158);
								}
							}
							else
							{
								builtInDocumentProperties.Lines = int.Parse(p00008b.p000158);
							}
						}
						else
						{
							builtInDocumentProperties.Paragraphs = int.Parse(p00008b.p000158);
						}
					}
					else
					{
						builtInDocumentProperties.Pages = int.Parse(p00008b.p000158);
					}
				}
			}
		}
	}
}
