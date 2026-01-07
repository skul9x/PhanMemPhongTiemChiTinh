using System;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Aspose.Words.NS013;
using Aspose.Words.NS037;
using Aspose.Words.NS054;
using Aspose.Words.Properties;

namespace Aspose.Words.NS029
{
	// Token: 0x02000309 RID: 777
	internal class c000100
	{
		// Token: 0x06001B77 RID: 7031 RVA: 0x000877F0 File Offset: 0x000859F0
		private c000100()
		{
		}

		// Token: 0x06001B79 RID: 7033 RVA: 0x0008780C File Offset: 0x00085A0C
		internal static void m000344(c0000ef p0)
		{
			Document document = (Document)p0.p00001f;
			BuiltInDocumentProperties builtInDocumentProperties = document.BuiltInDocumentProperties;
			c0004c6 p0000a = p0.p0000a5;
			while (p0000a.m000238("DocumentProperties"))
			{
				string p0001e;
				switch (p0001e = p0000a.p0001e3)
				{
				case "Title":
					builtInDocumentProperties.Title = p0000a.m000545();
					continue;
				case "Subject":
					builtInDocumentProperties.Subject = p0000a.m000545();
					continue;
				case "Author":
					builtInDocumentProperties.Author = p0000a.m000545();
					continue;
				case "Keywords":
					builtInDocumentProperties.Keywords = p0000a.m000545();
					continue;
				case "Description":
					builtInDocumentProperties.Comments = p0000a.m000545();
					continue;
				case "LastAuthor":
					builtInDocumentProperties.LastSavedBy = p0000a.m000545();
					continue;
				case "Revision":
					builtInDocumentProperties.RevisionNumber = c000239.m00076c(p0000a.m000545());
					continue;
				case "AppName":
					builtInDocumentProperties.NameOfApplication = p0000a.m000545();
					continue;
				case "TotalTime":
					builtInDocumentProperties.TotalEditingTime = (double)c000239.m00076c(p0000a.m000545());
					continue;
				case "LastPrinted":
					builtInDocumentProperties.LastPrinted = c000239.m00076a(p0000a.m000545());
					continue;
				case "Created":
					builtInDocumentProperties.CreatedTime = c000239.m00076a(p0000a.m000545());
					continue;
				case "LastSaved":
					builtInDocumentProperties.LastSavedTime = c000239.m00076a(p0000a.m000545());
					continue;
				case "Pages":
					builtInDocumentProperties.Pages = c000239.m00076c(p0000a.m000545());
					continue;
				case "Words":
					builtInDocumentProperties.Words = c000239.m00076c(p0000a.m000545());
					continue;
				case "Characters":
					builtInDocumentProperties.Characters = c000239.m00076c(p0000a.m000545());
					continue;
				case "Category":
					builtInDocumentProperties.Category = p0000a.m000545();
					continue;
				case "PresentationFormat":
				case "Guid":
				case "HyperlinkBase":
					continue;
				case "Manager":
					builtInDocumentProperties.Manager = p0000a.m000545();
					continue;
				case "Company":
					builtInDocumentProperties.Company = p0000a.m000545();
					continue;
				case "Bytes":
					builtInDocumentProperties.Bytes = c000239.m00076c(p0000a.m000545());
					continue;
				case "Lines":
					builtInDocumentProperties.Lines = c000239.m00076c(p0000a.m000545());
					continue;
				case "Paragraphs":
					builtInDocumentProperties.Paragraphs = c000239.m00076c(p0000a.m000545());
					continue;
				case "CharactersWithSpaces":
					builtInDocumentProperties.CharactersWithSpaces = c000239.m00076c(p0000a.m000545());
					continue;
				case "Version":
					builtInDocumentProperties.Version = c0001b6.m0005fe(p0000a.m000545());
					continue;
				}
				p0000a.m00087d();
			}
		}

		// Token: 0x06001B7A RID: 7034 RVA: 0x00087C00 File Offset: 0x00085E00
		internal static void m000345(c0000ef p0)
		{
			Document document = (Document)p0.p00001f;
			CustomDocumentProperties customDocumentProperties = document.CustomDocumentProperties;
			c0004c6 p0000a = p0.p0000a5;
			while (p0000a.m000238("CustomDocumentProperties"))
			{
				string name = c000100.m000346(p0000a.p0001e3);
				string text = null;
				string text2 = null;
				while (p0000a.m000881())
				{
					string p0001e;
					if ((p0001e = p0000a.p0001e3) != null)
					{
						if (!(p0001e == "dt"))
						{
							if (p0001e == "link")
							{
								text = p0000a.p000158;
							}
						}
						else
						{
							text2 = p0000a.p000158;
						}
					}
				}
				string text3 = p0000a.m000545();
				string a;
				if ((a = text2) != null)
				{
					if (!(a == "string"))
					{
						if (!(a == "float"))
						{
							if (!(a == "boolean"))
							{
								if (a == "dateTime" || a == "dateTime.tz")
								{
									customDocumentProperties.Add(name, c000239.m00076a(text3));
								}
							}
							else
							{
								customDocumentProperties.Add(name, c0001b6.m0005f1(text3));
							}
						}
						else
						{
							double num = c000239.m00076f(text3);
							if ((double)((int)num) == num)
							{
								customDocumentProperties.Add(name, (int)num);
							}
							else
							{
								customDocumentProperties.Add(name, num);
							}
						}
					}
					else
					{
						DocumentProperty documentProperty = customDocumentProperties.Add(name, text3);
						if (c0001c3.m00064e(text))
						{
							documentProperty.p00032c = text;
						}
					}
				}
			}
		}

		// Token: 0x06001B7B RID: 7035 RVA: 0x00087D5C File Offset: 0x00085F5C
		private static string m000346(string p0)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (object obj in c000100.f0005c3.Matches(p0))
			{
				Match match = (Match)obj;
				string value = match.Groups["alphadigit"].Value;
				if (c0001c3.m00064e(value))
				{
					stringBuilder.Append(value);
				}
				else
				{
					stringBuilder.Append(c000100.m000347(match.Groups["symbol"].Value));
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06001B7C RID: 7036 RVA: 0x00087E0C File Offset: 0x0008600C
		private static char m000347(string p0)
		{
			p0 = p0.Trim(new char[]
			{
				'_',
				'x'
			});
			return (char)int.Parse(p0, NumberStyles.HexNumber);
		}

		// Token: 0x04001878 RID: 6264
		private static readonly Regex f0005c3 = new Regex("((?<symbol>_x[a-f0-9]{4}_)|(?<alphadigit>[\\w-_]+?))", RegexOptions.IgnoreCase | RegexOptions.Compiled);
	}
}
