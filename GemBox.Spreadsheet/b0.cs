using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Xml;
using GemBox.Spreadsheet;

// Token: 0x020000A7 RID: 167
internal abstract class b0 : IDisposable
{
	// Token: 0x060005AE RID: 1454
	public abstract Stream a(string A_0);

	// Token: 0x060005AF RID: 1455 RVA: 0x00028474 File Offset: 0x00027474
	public Stream b(string A_0, string A_1)
	{
		Stream result = this.a(A_0, A_1);
		this.b.Add(new b0.a
		{
			a = result,
			b = A_0,
			c = A_1
		});
		return result;
	}

	// Token: 0x060005B0 RID: 1456
	protected abstract Stream a(string A_0, string A_1);

	// Token: 0x060005B1 RID: 1457 RVA: 0x000284B7 File Offset: 0x000274B7
	public void d()
	{
		this.a(true);
	}

	// Token: 0x060005B2 RID: 1458 RVA: 0x000284C0 File Offset: 0x000274C0
	public void a(bool A_0)
	{
		if (A_0 && !cj.a())
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (b0.a a in this.b)
			{
				if (a.a.CanWrite)
				{
					stringBuilder.Append("\npath: " + a.b + ", contentType: " + a.c);
				}
			}
			if (stringBuilder.Length > 0)
			{
				throw new SpreadsheetException("Internal: following part streams were not properly closed:" + stringBuilder.ToString() + "\nPlease contact Support@gemboxsoftware.com with details of this exception.");
			}
		}
		this.b();
	}

	// Token: 0x060005B3 RID: 1459
	protected abstract void b();

	// Token: 0x060005B4 RID: 1460 RVA: 0x00028580 File Offset: 0x00027580
	protected XmlTextWriter a(e0 A_0, Stream A_1)
	{
		Hashtable hashtable = A_0.a();
		XmlTextWriter xmlTextWriter = new XmlTextWriter(A_1, new UTF8Encoding(false));
		xmlTextWriter.WriteStartDocument(true);
		A_0.a(xmlTextWriter);
		foreach (object obj in hashtable)
		{
			DictionaryEntry a_ = (DictionaryEntry)obj;
			A_0.a(xmlTextWriter, a_);
		}
		foreach (object obj2 in this.a)
		{
			DictionaryEntry a_2 = (DictionaryEntry)obj2;
			A_0.a(xmlTextWriter, a_2, hashtable);
		}
		xmlTextWriter.WriteEndElement();
		xmlTextWriter.Flush();
		return xmlTextWriter;
	}

	// Token: 0x040003EA RID: 1002
	public Hashtable a = new Hashtable();

	// Token: 0x040003EB RID: 1003
	private List<b0.a> b = new List<b0.a>();

	// Token: 0x020000A8 RID: 168
	private struct a
	{
		// Token: 0x040003EC RID: 1004
		public Stream a;

		// Token: 0x040003ED RID: 1005
		public string b;

		// Token: 0x040003EE RID: 1006
		public string c;
	}
}
