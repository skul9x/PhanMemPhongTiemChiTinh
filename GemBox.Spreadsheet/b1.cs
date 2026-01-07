using System;
using System.Collections;
using System.IO;
using System.Reflection;
using System.Text;
using System.Xml;
using GemBox.Spreadsheet;

// Token: 0x02000107 RID: 263
[DefaultMember("Item")]
internal class b1 : ICollection
{
	// Token: 0x060008EE RID: 2286 RVA: 0x0003DB2D File Offset: 0x0003CB2D
	public b1()
	{
		this.a = new ArrayList();
		this.b = new Hashtable();
	}

	// Token: 0x060008EF RID: 2287 RVA: 0x0003DB58 File Offset: 0x0003CB58
	public void a(string A_0, b0 A_1)
	{
		string text = b1.a(A_0);
		if (A_1.a.ContainsKey(text))
		{
			Stream input = A_1.a(text);
			using (XmlTextReader xmlTextReader = new XmlTextReader(input))
			{
				while (cj.a(xmlTextReader, "Relationship"))
				{
					string a_ = cj.f(xmlTextReader, "Id");
					string a_2 = cj.f(xmlTextReader, "Target");
					string a_3 = cj.f(xmlTextReader, "Type");
					string attribute = xmlTextReader.GetAttribute("TargetMode");
					d1 a_4 = new d1(a_, a_3, a_2, attribute);
					this.a(a_4);
				}
			}
		}
	}

	// Token: 0x060008F0 RID: 2288 RVA: 0x0003DC00 File Offset: 0x0003CC00
	public void b(string A_0, b0 A_1)
	{
		string a_ = b1.a(A_0);
		Stream w = A_1.b(a_, "application/vnd.openxmlformats-package.relationships+xml");
		using (XmlTextWriter xmlTextWriter = new XmlTextWriter(w, new UTF8Encoding(false)))
		{
			xmlTextWriter.WriteStartDocument(true);
			xmlTextWriter.WriteStartElement("Relationships");
			xmlTextWriter.WriteAttributeString("xmlns", "http://schemas.openxmlformats.org/package/2006/relationships");
			foreach (object obj in this)
			{
				d1 d = (d1)obj;
				if (d.e)
				{
					xmlTextWriter.WriteStartElement("Relationship");
					xmlTextWriter.WriteAttributeString("Id", d.a);
					xmlTextWriter.WriteAttributeString("Type", d.b);
					xmlTextWriter.WriteAttributeString("Target", d.c);
					if (d.d != null)
					{
						xmlTextWriter.WriteAttributeString("TargetMode", d.d);
					}
					xmlTextWriter.WriteEndElement();
				}
			}
			xmlTextWriter.WriteEndElement();
		}
	}

	// Token: 0x060008F1 RID: 2289 RVA: 0x0003DD1C File Offset: 0x0003CD1C
	public static string a(string A_0)
	{
		if (A_0.Length <= 0)
		{
			return "/_rels/.rels";
		}
		return Path.GetDirectoryName(A_0).Replace("\\", "/") + "/_rels/" + Path.GetFileName(A_0) + ".rels";
	}

	// Token: 0x060008F2 RID: 2290 RVA: 0x0003DD58 File Offset: 0x0003CD58
	public string a(string A_0, string A_1, string A_2)
	{
		string text = null;
		int i;
		for (i = 0; i < 1000; i++)
		{
			text = "GemRid" + this.c.Next(1000000).ToString();
			if (this.b[text] == null)
			{
				this.a(new d1(text, A_0, A_1, A_2));
				break;
			}
		}
		if (i == 1000)
		{
			throw new SpreadsheetException("GemRid could not be assigned!");
		}
		return text;
	}

	// Token: 0x060008F3 RID: 2291 RVA: 0x0003DDD0 File Offset: 0x0003CDD0
	public void c(string A_0)
	{
		foreach (object obj in this)
		{
			d1 d = (d1)obj;
			if (d.b == A_0)
			{
				d.e = false;
			}
		}
	}

	// Token: 0x060008F4 RID: 2292 RVA: 0x0003DE34 File Offset: 0x0003CE34
	public ArrayList e(string A_0)
	{
		ArrayList arrayList = new ArrayList();
		foreach (object obj in this)
		{
			d1 d = (d1)obj;
			if (d.e && d.b == A_0)
			{
				arrayList.Add(d.c);
			}
		}
		return arrayList;
	}

	// Token: 0x060008F5 RID: 2293 RVA: 0x0003DEAC File Offset: 0x0003CEAC
	public string f(string A_0)
	{
		foreach (object obj in this)
		{
			d1 d = (d1)obj;
			if (d.e && d.b == A_0)
			{
				return d.c;
			}
		}
		return null;
	}

	// Token: 0x060008F6 RID: 2294 RVA: 0x0003DF1C File Offset: 0x0003CF1C
	public d1 d(string A_0)
	{
		return (d1)this.a[(int)this.b[A_0]];
	}

	// Token: 0x060008F7 RID: 2295 RVA: 0x0003DF40 File Offset: 0x0003CF40
	public int b(string A_0)
	{
		int num = 0;
		foreach (object obj in this)
		{
			d1 d = (d1)obj;
			if (d.b == A_0)
			{
				num++;
			}
		}
		return num;
	}

	// Token: 0x060008F8 RID: 2296 RVA: 0x0003DFA4 File Offset: 0x0003CFA4
	public int b()
	{
		return this.a.Count;
	}

	// Token: 0x060008F9 RID: 2297 RVA: 0x0003DFB1 File Offset: 0x0003CFB1
	public IEnumerator GetEnumerator()
	{
		return this.a.GetEnumerator();
	}

	// Token: 0x060008FA RID: 2298 RVA: 0x0003DFBE File Offset: 0x0003CFBE
	private void a(d1 A_0)
	{
		this.b[A_0.a] = this.a.Add(A_0);
	}

	// Token: 0x060008FB RID: 2299 RVA: 0x0003DFE2 File Offset: 0x0003CFE2
	public void a(Array A_0, int A_1)
	{
		throw new NotImplementedException();
	}

	// Token: 0x060008FC RID: 2300 RVA: 0x0003DFE9 File Offset: 0x0003CFE9
	public object a()
	{
		throw new NotImplementedException();
	}

	// Token: 0x060008FD RID: 2301 RVA: 0x0003DFF0 File Offset: 0x0003CFF0
	public bool c()
	{
		throw new NotImplementedException();
	}

	// Token: 0x040005EA RID: 1514
	private ArrayList a;

	// Token: 0x040005EB RID: 1515
	private Hashtable b;

	// Token: 0x040005EC RID: 1516
	private Random c = new Random();
}
