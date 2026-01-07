using System;
using System.Text;
using Aspose.Words.NS013;
using Aspose.Words.NS037;
using Aspose.Words.NS045;
using Aspose.Words.Properties;

namespace Aspose.Words.NS016
{
	// Token: 0x02000256 RID: 598
	internal class c00015c
	{
		// Token: 0x06001410 RID: 5136 RVA: 0x0005230C File Offset: 0x0005050C
		private c00015c()
		{
		}

		// Token: 0x06001411 RID: 5137 RVA: 0x00052314 File Offset: 0x00050514
		internal static void m000476(Document p0, c000367 p1, bool p2)
		{
			c00015c.m000477(p0.BuiltInDocumentProperties, p1, p2);
			c00015c.m00047a(p0.CustomDocumentProperties, p1, p2);
		}

		// Token: 0x06001412 RID: 5138 RVA: 0x00052330 File Offset: 0x00050530
		private static void m000477(BuiltInDocumentProperties p0, c000367 p1, bool p2)
		{
			p1.m000708("o:DocumentProperties");
			c00015c.m000478(p1, "o:Title", p0.Title, p2);
			c00015c.m000478(p1, "o:Subject", p0.Subject, p2);
			c00015c.m000478(p1, "o:Author", p0.Author, p2);
			c00015c.m000478(p1, "o:Keywords", p0.Keywords, p2);
			c00015c.m000478(p1, "o:Description", p0.Comments, p2);
			c00015c.m000478(p1, "o:LastAuthor", p0.LastSavedBy, p2);
			p1.m00070d("o:Revision", p0.RevisionNumber);
			p1.m00070d("o:TotalTime", (int)p0.TotalEditingTime);
			p1.m00070e("o:LastPrinted", p0.LastPrinted);
			p1.m00070e("o:Created", p0.CreatedTime);
			p1.m00070e("o:LastSaved", p0.LastSavedTime);
			p1.m00070d("o:Pages", p0.Pages);
			p1.m00070d("o:Words", p0.Words);
			p1.m00070d("o:Characters", p0.Characters);
			c00015c.m000478(p1, "o:Category", p0.Category, p2);
			c00015c.m000478(p1, "o:Manager", p0.Manager, p2);
			c00015c.m000478(p1, "o:Company", p0.Company, p2);
			if (p0.Bytes > 0)
			{
				p1.m00070d("o:Bytes", p0.Bytes);
			}
			p1.m00070d("o:Lines", p0.Lines);
			p1.m00070d("o:Paragraphs", p0.Paragraphs);
			p1.m00070d("o:CharactersWithSpaces", p0.CharactersWithSpaces);
			p1.m00070d("o:Version", c0001b6.m0005fd(p0.Version));
			p1.m000709();
		}

		// Token: 0x06001413 RID: 5139 RVA: 0x000524DC File Offset: 0x000506DC
		private static void m000478(c000367 p0, string p1, string p2, bool p3)
		{
			p0.m00070e(p1, c00015c.m000479(p2, p3));
		}

		// Token: 0x06001414 RID: 5140 RVA: 0x000524EC File Offset: 0x000506EC
		private static string m000479(string p0, bool p1)
		{
			if (!p1)
			{
				return p0;
			}
			return p0.Replace("--", "- ");
		}

		// Token: 0x06001415 RID: 5141 RVA: 0x00052504 File Offset: 0x00050704
		private static void m00047a(CustomDocumentProperties p0, c000367 p1, bool p2)
		{
			if (!c00015c.m00047d(p0))
			{
				return;
			}
			p1.m000708("o:CustomDocumentProperties");
			foreach (object obj in p0)
			{
				DocumentProperty p3 = (DocumentProperty)obj;
				if (c00015c.m00047e(p3))
				{
					c00015c.m00047b(p3, p1, p2);
				}
			}
			p1.m000709();
		}

		// Token: 0x06001416 RID: 5142 RVA: 0x0005257C File Offset: 0x0005077C
		private static void m00047b(DocumentProperty p0, c000367 p1, bool p2)
		{
			p1.m000708(c00015c.m00047c(p0.Name));
			switch (p0.Type)
			{
			case PropertyType.Boolean:
				p1.m000710("dt:dt", "boolean");
				p1.m00070f(p0.ToBool() ? "1" : "0");
				break;
			case PropertyType.DateTime:
				p1.m000710("dt:dt", "dateTime.tz");
				p1.m00070f(c000239.m000769(p0.ToDateTime()));
				break;
			case PropertyType.Double:
				p1.m000710("dt:dt", "float");
				p1.m00070f(c000239.m00076d(p0.ToDouble()));
				break;
			case PropertyType.Number:
				p1.m000710("dt:dt", "float");
				p1.m00070f(p0.ToString());
				break;
			case PropertyType.String:
				p1.m000710("dt:dt", "string");
				p1.m000a3a("link", p0.p00032c);
				p1.m00070f(c00015c.m000479(p0.ToString(), p2));
				break;
			default:
				throw new Exception(string.Intern("Unexpected property type."));
			}
			p1.m000709();
		}

		// Token: 0x06001417 RID: 5143 RVA: 0x000526A4 File Offset: 0x000508A4
		private static string m00047c(string p0)
		{
			StringBuilder stringBuilder = new StringBuilder("o:");
			foreach (char c in p0)
			{
				if (char.IsLetterOrDigit(c) || c == '_' || c == '-')
				{
					stringBuilder.Append(c);
				}
				else
				{
					stringBuilder.Append("_x");
					stringBuilder.Append(((byte)c).ToString("X4"));
					stringBuilder.Append('_');
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06001418 RID: 5144 RVA: 0x00052728 File Offset: 0x00050928
		internal static bool m00047d(CustomDocumentProperties p0)
		{
			foreach (object obj in p0)
			{
				DocumentProperty p = (DocumentProperty)obj;
				if (c00015c.m00047e(p))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001419 RID: 5145 RVA: 0x00052784 File Offset: 0x00050984
		internal static bool m00047e(DocumentProperty p0)
		{
			return !p0.Name.StartsWith("_PID_") && c00015c.m00047f(p0.Type);
		}

		// Token: 0x0600141A RID: 5146 RVA: 0x000527A8 File Offset: 0x000509A8
		private static bool m00047f(PropertyType p0)
		{
			switch (p0)
			{
			case PropertyType.Boolean:
			case PropertyType.DateTime:
			case PropertyType.Double:
			case PropertyType.Number:
			case PropertyType.String:
				return true;
			}
			return false;
		}
	}
}
