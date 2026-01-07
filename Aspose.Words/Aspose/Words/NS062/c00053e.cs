using System;
using Aspose.Words.NS034;
using Aspose.Words.Properties;

namespace Aspose.Words.NS062
{
	// Token: 0x020004C7 RID: 1223
	internal class c00053e
	{
		// Token: 0x06002C7A RID: 11386 RVA: 0x000FDAE8 File Offset: 0x000FBCE8
		internal c00053e(c000539 writer)
		{
			this.f0000c2 = writer;
			this.f00012d = writer.m000de7("/meta.xml");
		}

		// Token: 0x06002C7B RID: 11387 RVA: 0x000FDB08 File Offset: 0x000FBD08
		internal void m000006()
		{
			this.f00012d.m000def();
			this.f00012d.m000708("office:meta");
			this.m000dfa();
			this.m000d36();
			this.f00012d.m000709();
			this.f00012d.m000707();
		}

		// Token: 0x06002C7C RID: 11388 RVA: 0x000FDB48 File Offset: 0x000FBD48
		private void m000dfa()
		{
			BuiltInDocumentProperties builtInDocumentProperties = this.f0000c2.p00001f.BuiltInDocumentProperties;
			if (this.f0000c2.p00001f.SaveOptions.p000333)
			{
				this.f00012d.m00070d("meta:generator", "Aspose.Words for .NET 6.5.0.0");
			}
			else
			{
				this.f00012d.m00070d("meta:generator", string.Intern("Aspose.Words"));
			}
			this.f00012d.m00070d("dc:title", builtInDocumentProperties.Title);
			this.f00012d.m00070d("meta:initial-creator", builtInDocumentProperties.Author);
			if (builtInDocumentProperties.CreatedTime != DateTime.MinValue)
			{
				this.f00012d.m00070d("meta:creation-date", c000158.m00041e(builtInDocumentProperties.CreatedTime));
			}
			this.f00012d.m00070d("dc:creator", builtInDocumentProperties.LastSavedBy);
			if (builtInDocumentProperties.LastSavedTime != DateTime.MinValue)
			{
				this.f00012d.m00070d("dc:date", c000158.m00041e(builtInDocumentProperties.LastSavedTime));
			}
			this.f00012d.m00070d("meta:editing-cycles", builtInDocumentProperties.RevisionNumber);
			this.f00012d.m000a37("meta:document-statistic", new object[]
			{
				"meta:page-count",
				builtInDocumentProperties.Pages,
				"meta:paragraph-count",
				builtInDocumentProperties.Paragraphs,
				"meta:row-count",
				builtInDocumentProperties.Lines,
				"meta:word-count",
				builtInDocumentProperties.Words,
				"meta:character-count",
				builtInDocumentProperties.Characters
			});
		}

		// Token: 0x06002C7D RID: 11389 RVA: 0x000FDCEC File Offset: 0x000FBEEC
		private void m000d36()
		{
			foreach (object obj in this.f0000c2.p00001f.CustomDocumentProperties)
			{
				DocumentProperty documentProperty = (DocumentProperty)obj;
				this.f00012d.m000a38("meta:user-defined", new object[]
				{
					"meta:name",
					documentProperty.Name,
					"meta:type",
					c000159.m000433(documentProperty.Type)
				});
				string p;
				switch (documentProperty.Type)
				{
				case PropertyType.Boolean:
					p = ((bool)documentProperty.Value).ToString().ToLower();
					break;
				case PropertyType.DateTime:
					p = c000158.m00041e((DateTime)documentProperty.Value);
					break;
				case PropertyType.Double:
					p = c000158.m000406(documentProperty.Value);
					break;
				case PropertyType.Number:
					p = c000158.m00040e(documentProperty.Value);
					break;
				default:
					p = documentProperty.Value.ToString();
					break;
				}
				this.f00012d.m00070f(p);
				this.f00012d.m000709();
			}
		}

		// Token: 0x040023F9 RID: 9209
		private readonly c00053c f00012d;

		// Token: 0x040023FA RID: 9210
		private readonly c000539 f0000c2;
	}
}
