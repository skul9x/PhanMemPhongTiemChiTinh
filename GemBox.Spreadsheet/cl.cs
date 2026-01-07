using System;
using System.Collections.Generic;
using GemBox.Spreadsheet;

// Token: 0x020000FF RID: 255
internal static class cl
{
	// Token: 0x060008A6 RID: 2214 RVA: 0x0003CD98 File Offset: 0x0003BD98
	public static c2 a(string A_0, string A_1, bool A_2)
	{
		foreach (c2 c in cl.d)
		{
			if (c.b().Equals(A_0) && c.c().Equals(A_1) && c.d().Equals(A_2))
			{
				return c;
			}
		}
		return null;
	}

	// Token: 0x060008A7 RID: 2215 RVA: 0x0003CE14 File Offset: 0x0003BE14
	public static c2 a(BuiltInDocumentProperties A_0)
	{
		foreach (c2 c in cl.d)
		{
			if (c.a().Equals(A_0))
			{
				return c;
			}
		}
		return null;
	}

	// Token: 0x040005A9 RID: 1449
	internal const string a = "http://purl.org/dc/elements/1.1/";

	// Token: 0x040005AA RID: 1450
	internal const string b = "http://schemas.openxmlformats.org/package/2006/metadata/core-properties";

	// Token: 0x040005AB RID: 1451
	internal const string c = "http://schemas.openxmlformats.org/officeDocument/2006/extended-properties";

	// Token: 0x040005AC RID: 1452
	private static IList<c2> d = new c2[]
	{
		new c2("title", "http://purl.org/dc/elements/1.1/", true, BuiltInDocumentProperties.Title),
		new c2("creator", "http://purl.org/dc/elements/1.1/", true, BuiltInDocumentProperties.Author),
		new c2("subject", "http://purl.org/dc/elements/1.1/", true, BuiltInDocumentProperties.Subject),
		new c2("description", "http://purl.org/dc/elements/1.1/", true, BuiltInDocumentProperties.Comments),
		new c2("category", "http://schemas.openxmlformats.org/package/2006/metadata/core-properties", true, BuiltInDocumentProperties.Category),
		new c2("contentStatus", "http://schemas.openxmlformats.org/package/2006/metadata/core-properties", true, BuiltInDocumentProperties.Status),
		new c2("keywords", "http://schemas.openxmlformats.org/package/2006/metadata/core-properties", true, BuiltInDocumentProperties.Keywords),
		new c2("lastModifiedBy", "http://schemas.openxmlformats.org/package/2006/metadata/core-properties", true, BuiltInDocumentProperties.LastSavedBy),
		new c2("Manager", "http://schemas.openxmlformats.org/officeDocument/2006/extended-properties", false, BuiltInDocumentProperties.Manager),
		new c2("Company", "http://schemas.openxmlformats.org/officeDocument/2006/extended-properties", false, BuiltInDocumentProperties.Company),
		new c2("HyperlinkBase", "http://schemas.openxmlformats.org/officeDocument/2006/extended-properties", false, BuiltInDocumentProperties.HyperlinkBase)
	};
}
