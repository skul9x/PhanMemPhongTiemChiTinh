using System;
using System.Collections;
using System.IO;
using System.Xml;
using GemBox.Spreadsheet;

// Token: 0x020000F7 RID: 247
internal class fn : e0
{
	// Token: 0x06000867 RID: 2151 RVA: 0x0003C0D2 File Offset: 0x0003B0D2
	public fn() : base("/[Content_Types].xml")
	{
	}

	// Token: 0x06000868 RID: 2152 RVA: 0x0003C0E0 File Offset: 0x0003B0E0
	public override void a(b0 A_0)
	{
		Hashtable hashtable = new Hashtable();
		Stream input = A_0.a(base.b());
		XmlTextReader xmlTextReader = new XmlTextReader(input);
		try
		{
			xmlTextReader.MoveToContent();
			while (xmlTextReader.Read())
			{
				string name;
				if (xmlTextReader.NodeType == XmlNodeType.Element && (name = xmlTextReader.Name) != null)
				{
					if (!(name == "Override"))
					{
						if (name == "Default")
						{
							string key = cj.f(xmlTextReader, "Extension");
							string value = cj.f(xmlTextReader, "ContentType");
							hashtable[key] = value;
						}
					}
					else
					{
						string key2 = cj.f(xmlTextReader, "PartName");
						string value = cj.f(xmlTextReader, "ContentType");
						if (A_0.a.Contains(key2))
						{
							A_0.a[key2] = value;
						}
					}
				}
			}
		}
		finally
		{
			xmlTextReader.Close();
		}
		foreach (object obj in ((Hashtable)A_0.a.Clone()))
		{
			DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
			if (dictionaryEntry.Value == null)
			{
				string key = cj.h((string)dictionaryEntry.Key);
				if (!hashtable.Contains(key))
				{
					throw new SpreadsheetException("XLSX part \"" + dictionaryEntry.Key + "\" is of undefined content type.");
				}
				A_0.a[dictionaryEntry.Key] = (string)hashtable[key];
			}
		}
	}

	// Token: 0x06000869 RID: 2153 RVA: 0x0003C280 File Offset: 0x0003B280
	public override Hashtable a()
	{
		return new Hashtable
		{
			{
				"rels",
				"application/vnd.openxmlformats-package.relationships+xml"
			},
			{
				"xml",
				"application/xml"
			}
		};
	}

	// Token: 0x0600086A RID: 2154 RVA: 0x0003C2B4 File Offset: 0x0003B2B4
	public override void a(XmlTextWriter A_0)
	{
		A_0.WriteStartElement("Types");
		A_0.WriteAttributeString("xmlns", "http://schemas.openxmlformats.org/package/2006/content-types");
	}

	// Token: 0x0600086B RID: 2155 RVA: 0x0003C2D4 File Offset: 0x0003B2D4
	public override void a(XmlTextWriter A_0, DictionaryEntry A_1)
	{
		A_0.WriteStartElement("Default");
		A_0.WriteAttributeString("Extension", (string)A_1.Key);
		A_0.WriteAttributeString("ContentType", (string)A_1.Value);
		A_0.WriteEndElement();
	}

	// Token: 0x0600086C RID: 2156 RVA: 0x0003C320 File Offset: 0x0003B320
	public override void a(XmlTextWriter A_0, DictionaryEntry A_1, Hashtable A_2)
	{
		string text = (string)A_1.Key;
		string text2 = (string)A_1.Value;
		string key = cj.h(text);
		if ((string)A_2[key] != text2)
		{
			A_0.WriteStartElement("Override");
			A_0.WriteAttributeString("PartName", text);
			A_0.WriteAttributeString("ContentType", text2);
			A_0.WriteEndElement();
		}
	}
}
