using System;
using Aspose.Words.NS013;
using Aspose.Words.Properties;

namespace Aspose.Words.NS031
{
	// Token: 0x02000320 RID: 800
	internal class c0000ea
	{
		// Token: 0x06001C2F RID: 7215 RVA: 0x00090748 File Offset: 0x0008E948
		private c0000ea()
		{
		}

		// Token: 0x06001C30 RID: 7216 RVA: 0x00090750 File Offset: 0x0008E950
		internal static void m00001a(c0000e9 p0)
		{
			c000109 c = p0.m0002a8("http://schemas.openxmlformats.org/package/2006/relationships/metadata/core-properties");
			if (c == null)
			{
				return;
			}
			BuiltInDocumentProperties builtInDocumentProperties = p0.p00001f.BuiltInDocumentProperties;
			while (c.m000238("coreProperties"))
			{
				string p0001e;
				switch (p0001e = c.p0001e3)
				{
				case "title":
					builtInDocumentProperties.Title = c.m000545();
					continue;
				case "subject":
					builtInDocumentProperties.Subject = c.m000545();
					continue;
				case "creator":
					builtInDocumentProperties.Author = c.m000545();
					continue;
				case "keywords":
					builtInDocumentProperties.Keywords = c.m000545();
					continue;
				case "description":
					builtInDocumentProperties.Comments = c.m000545();
					continue;
				case "lastModifiedBy":
					builtInDocumentProperties.LastSavedBy = c.m000545();
					continue;
				case "revision":
					builtInDocumentProperties.RevisionNumber = c000239.m00076c(c.m000545());
					continue;
				case "lastPrinted":
					builtInDocumentProperties.LastPrinted = c000239.m00076a(c.m000545());
					continue;
				case "created":
					builtInDocumentProperties.CreatedTime = c000239.m00076a(c.m000545());
					continue;
				case "modified":
					builtInDocumentProperties.LastSavedTime = c000239.m00076a(c.m000545());
					continue;
				case "category":
					builtInDocumentProperties.Category = c.m000545();
					continue;
				}
				c.m00087d();
			}
		}
	}
}
