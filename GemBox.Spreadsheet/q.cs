using System;
using System.Collections;
using System.IO;
using System.Xml;

// Token: 0x020000F8 RID: 248
internal class q : e0
{
	// Token: 0x0600086D RID: 2157 RVA: 0x0003C38B File Offset: 0x0003B38B
	public q() : base("/META-INF/manifest.xml")
	{
	}

	// Token: 0x0600086E RID: 2158 RVA: 0x0003C398 File Offset: 0x0003B398
	public override void a(b0 A_0)
	{
		Stream input = A_0.a(base.b());
		using (XmlTextReader xmlTextReader = new XmlTextReader(input))
		{
			xmlTextReader.MoveToContent();
			while (xmlTextReader.Read())
			{
				if (xmlTextReader.NodeType == XmlNodeType.Element && xmlTextReader.Name == "manifest:file-entry")
				{
					string key = cj.a(cj.f(xmlTextReader, "manifest:full-path"), "/");
					if (A_0.a.Contains(key))
					{
						A_0.a[key] = cj.f(xmlTextReader, "manifest:media-type");
					}
				}
			}
		}
	}

	// Token: 0x0600086F RID: 2159 RVA: 0x0003C43C File Offset: 0x0003B43C
	public override Hashtable a()
	{
		return new Hashtable
		{
			{
				"/",
				"application/vnd.oasis.opendocument.spreadsheet"
			}
		};
	}

	// Token: 0x06000870 RID: 2160 RVA: 0x0003C460 File Offset: 0x0003B460
	public override void a(XmlTextWriter A_0)
	{
		A_0.WriteStartElement("manifest:manifest");
		A_0.WriteAttributeString("xmlns:manifest", "urn:oasis:names:tc:opendocument:xmlns:manifest:1.0");
	}

	// Token: 0x06000871 RID: 2161 RVA: 0x0003C47D File Offset: 0x0003B47D
	public override void a(XmlTextWriter A_0, DictionaryEntry A_1)
	{
		this.a(A_0, (string)A_1.Value, (string)A_1.Key);
	}

	// Token: 0x06000872 RID: 2162 RVA: 0x0003C4A0 File Offset: 0x0003B4A0
	public override void a(XmlTextWriter A_0, DictionaryEntry A_1, Hashtable A_2)
	{
		string text = (string)A_1.Key;
		if (text != "/mimetype")
		{
			this.a(A_0, (string)A_1.Value, text.Substring(1));
		}
	}

	// Token: 0x06000873 RID: 2163 RVA: 0x0003C4E1 File Offset: 0x0003B4E1
	private void a(XmlTextWriter A_0, string A_1, string A_2)
	{
		A_0.WriteStartElement("manifest:file-entry");
		A_0.WriteAttributeString("manifest:media-type", A_1);
		A_0.WriteAttributeString("manifest:full-path", A_2);
		A_0.WriteEndElement();
	}
}
