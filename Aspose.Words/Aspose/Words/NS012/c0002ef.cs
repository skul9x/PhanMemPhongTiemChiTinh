using System;
using Aspose.Words.NS013;

namespace Aspose.Words.NS012
{
	// Token: 0x0200016F RID: 367
	internal class c0002ef
	{
		// Token: 0x06000EC7 RID: 3783 RVA: 0x0003A2E4 File Offset: 0x000384E4
		internal static string m000949(LoadFormat p0)
		{
			switch (p0)
			{
			case LoadFormat.Doc:
				return ".doc";
			case LoadFormat.Html:
				return ".html";
			case LoadFormat.Rtf:
				return ".rtf";
			case LoadFormat.WordML:
				return ".wml";
			case LoadFormat.Docx:
				return ".docx";
			case LoadFormat.Odt:
				return ".odt";
			case LoadFormat.Mhtml:
				return ".mhtml";
			default:
				throw new ArgumentException(string.Intern("Unknown load format."));
			}
		}

		// Token: 0x06000EC8 RID: 3784 RVA: 0x0003A354 File Offset: 0x00038554
		internal static LoadFormat m00094a(SaveFormat p0)
		{
			switch (p0)
			{
			case SaveFormat.Doc:
				return LoadFormat.Doc;
			case SaveFormat.Html:
				return LoadFormat.Html;
			case SaveFormat.WordML:
				return LoadFormat.WordML;
			case SaveFormat.Rtf:
				return LoadFormat.Rtf;
			case SaveFormat.Docx:
			case SaveFormat.Docm:
				return LoadFormat.Docx;
			case SaveFormat.Odt:
				return LoadFormat.Odt;
			case SaveFormat.Mhtml:
				return LoadFormat.Mhtml;
			}
			throw new ArgumentException(string.Intern("Unknown save format."));
		}

		// Token: 0x06000EC9 RID: 3785 RVA: 0x0003A3C0 File Offset: 0x000385C0
		internal static string m00094b(SaveFormat p0)
		{
			switch (p0)
			{
			case SaveFormat.Doc:
				return ".doc";
			case SaveFormat.Text:
				return ".txt";
			case SaveFormat.Html:
				return ".html";
			case SaveFormat.WordML:
				return ".wml";
			case SaveFormat.Rtf:
				return ".rtf";
			case SaveFormat.Docx:
				return ".docx";
			case SaveFormat.Docm:
				return ".docm";
			case SaveFormat.Odt:
				return ".odt";
			case SaveFormat.Mhtml:
				return ".mht";
			case SaveFormat.Epub:
				return ".epub";
			case SaveFormat.Pdf:
				return ".pdf";
			case SaveFormat.Xps:
				return ".xps";
			case SaveFormat.Xaml:
				return ".xaml";
			}
			throw new InvalidOperationException(string.Intern("Unknown save format."));
		}

		// Token: 0x06000ECA RID: 3786 RVA: 0x0003A488 File Offset: 0x00038688
		internal static SaveFormat m00094c(string p0)
		{
			if (!c0001c3.m00064e(p0))
			{
				throw new ArgumentException("extension");
			}
			if (p0.StartsWith("."))
			{
				p0 = p0.Substring(1);
			}
			string key;
			switch (key = p0.ToLower())
			{
			case "doc":
			case "dot":
				return SaveFormat.Doc;
			case "docx":
			case "dotx":
				return SaveFormat.Docx;
			case "docm":
			case "dotm":
				return SaveFormat.Docm;
			case "rtf":
				return SaveFormat.Rtf;
			case "xml":
			case "wml":
				return SaveFormat.WordML;
			case "pdf":
				return SaveFormat.Pdf;
			case "xps":
				return SaveFormat.Xps;
			case "html":
			case "htm":
			case "xhtml":
				return SaveFormat.Html;
			case "mht":
			case "mhtm":
			case "mhtml":
			case "msg":
			case "eml":
				return SaveFormat.Mhtml;
			case "txt":
				return SaveFormat.Text;
			case "odt":
			case "ott":
				return SaveFormat.Odt;
			case "epub":
				return SaveFormat.Epub;
			case "xaml":
				return SaveFormat.Xaml;
			}
			return SaveFormat.Doc;
		}

		// Token: 0x06000ECB RID: 3787 RVA: 0x0003A6B4 File Offset: 0x000388B4
		internal static bool m00094d(string p0)
		{
			c0001c3.m000650(p0, "extension");
			if (p0.StartsWith("."))
			{
				p0 = p0.Substring(1);
			}
			string a;
			return (a = p0.ToLower()) != null && (a == "dot" || a == "dotx" || a == "dotm" || a == "ott");
		}
	}
}
