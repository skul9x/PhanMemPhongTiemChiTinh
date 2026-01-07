using System;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS016;
using Aspose.Words.NS048;
using Aspose.Words.Properties;

namespace Aspose.Words.NS056
{
	// Token: 0x02000487 RID: 1159
	internal class c0004fe
	{
		// Token: 0x060029A7 RID: 10663 RVA: 0x000E9CB0 File Offset: 0x000E7EB0
		private c0004fe()
		{
		}

		// Token: 0x060029A8 RID: 10664 RVA: 0x000E9CB8 File Offset: 0x000E7EB8
		internal static void m000006(c0004f0 p0)
		{
			c0004e6 p = p0.p000277;
			c0004fe.m000d34(p, p0.p00012c.f000ade);
			c0004fe.m000d36(p, p0.p00012c.f000ade);
		}

		// Token: 0x060029A9 RID: 10665 RVA: 0x000E9CF0 File Offset: 0x000E7EF0
		private static void m000d34(c0004e6 p0, Document p1)
		{
			p0.m0007c7();
			p0.m000cc7("\\info");
			p0.m000cc9("\\title", p1.BuiltInDocumentProperties.Title);
			p0.m000cc9("\\subject", p1.BuiltInDocumentProperties.Subject);
			p0.m000cc9("\\author", p1.BuiltInDocumentProperties.Author);
			p0.m000cc9("\\manager", p1.BuiltInDocumentProperties.Manager);
			p0.m000cc9("\\company", p1.BuiltInDocumentProperties.Company);
			p0.m000cc9("\\operator", p1.BuiltInDocumentProperties.LastSavedBy);
			p0.m000cc9("\\category", p1.BuiltInDocumentProperties.Category);
			p0.m000cc9("\\keywords", p1.BuiltInDocumentProperties.Keywords);
			p0.m000cc9("\\doccomm", p1.BuiltInDocumentProperties.Comments);
			p0.m000cc3("\\version", p1.BuiltInDocumentProperties.Version);
			p0.m000cc3("\\edmins", (int)p1.BuiltInDocumentProperties.TotalEditingTime);
			p0.m000cc3("\\nofpages", p1.BuiltInDocumentProperties.Pages);
			p0.m000cc3("\\nofwords", p1.BuiltInDocumentProperties.Words);
			p0.m000cc3("\\nofchars", p1.BuiltInDocumentProperties.Characters);
			p0.m000cc3("\\nofcharsws", p1.BuiltInDocumentProperties.CharactersWithSpaces);
			c0004fe.m000d37(p0, "\\creatim", p1.BuiltInDocumentProperties.CreatedTime);
			c0004fe.m000d37(p0, "\\printim", p1.BuiltInDocumentProperties.LastPrinted);
			c0004fe.m000d37(p0, "\\revtim", p1.BuiltInDocumentProperties.LastSavedTime);
			c0004fe.m000d35(p0, p1);
			c0001e4 f0009be = p1.p000619.f0009be;
			f0009be.m0006ae();
			c0004ff.m000006(p0, "\\*\\passwordhash", f0009be.p000157);
			p0.m000cc8();
			p0.m0007c7();
		}

		// Token: 0x060029AA RID: 10666 RVA: 0x000E9ED4 File Offset: 0x000E80D4
		private static void m000d35(c0004e6 p0, Document p1)
		{
			int p2 = p1.p000619.f0009be.p000156;
			if (p2 != 0)
			{
				p0.m000cc7("\\*\\password");
				p0.m000cd0(p2);
				p0.m000cc8();
			}
		}

		// Token: 0x060029AB RID: 10667 RVA: 0x000E9F10 File Offset: 0x000E8110
		private static void m000d36(c0004e6 p0, Document p1)
		{
			if (!c00015c.m00047d(p1.CustomDocumentProperties))
			{
				return;
			}
			p0.m000cc7("\\*\\userprops");
			foreach (object obj in p1.CustomDocumentProperties)
			{
				DocumentProperty documentProperty = (DocumentProperty)obj;
				if (c00015c.m00047e(documentProperty))
				{
					p0.m000cc9("\\propname", documentProperty.Name);
					p0.m000cc3("\\proptype", c0003a7.m000ad4(documentProperty.Type));
					if (c0001c3.m00064e(documentProperty.p00032c))
					{
						p0.m000cc9("\\linkval", documentProperty.p00032c);
					}
					p0.m000cc9("\\staticval", c0004fe.m000d38(documentProperty));
				}
			}
			p0.m000cc8();
		}

		// Token: 0x060029AC RID: 10668 RVA: 0x000E9FE0 File Offset: 0x000E81E0
		private static void m000d37(c0004e6 p0, string p1, DateTime p2)
		{
			if (p2 == DateTime.MinValue)
			{
				return;
			}
			p0.m000cc7(p1);
			p0.m000cc3("\\yr", p2.Year);
			p0.m000cc3("\\mo", p2.Month);
			p0.m000cc3("\\dy", p2.Day);
			p0.m000cc3("\\hr", p2.Hour);
			p0.m000cc3("\\min", p2.Minute);
			p0.m000cc3("\\sec", p2.Second);
			p0.m000cc8();
		}

		// Token: 0x060029AD RID: 10669 RVA: 0x000EA074 File Offset: 0x000E8274
		private static string m000d38(DocumentProperty p0)
		{
			if (p0.Type != PropertyType.Boolean)
			{
				return p0.ToString();
			}
			if (!p0.ToBool())
			{
				return "0";
			}
			return "1";
		}
	}
}
