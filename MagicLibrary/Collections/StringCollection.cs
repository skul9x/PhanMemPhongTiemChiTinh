using System;
using System.Xml;

namespace Crownwood.Magic.Collections
{
	// Token: 0x02000009 RID: 9
	public class StringCollection : CollectionWithEvents
	{
		// Token: 0x06000058 RID: 88 RVA: 0x00002CB4 File Offset: 0x00001CB4
		public string Add(string value)
		{
			base.List.Add(value);
			return value;
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00002CD4 File Offset: 0x00001CD4
		public void AddRange(string[] values)
		{
			foreach (string value in values)
			{
				this.Add(value);
			}
		}

		// Token: 0x0600005A RID: 90 RVA: 0x00002CFD File Offset: 0x00001CFD
		public void Remove(string value)
		{
			base.List.Remove(value);
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00002D0B File Offset: 0x00001D0B
		public void Insert(int index, string value)
		{
			base.List.Insert(index, value);
		}

		// Token: 0x0600005C RID: 92 RVA: 0x00002D1C File Offset: 0x00001D1C
		public bool Contains(string value)
		{
			foreach (object obj in base.List)
			{
				string value2 = (string)obj;
				if (value.Equals(value2))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00002D8C File Offset: 0x00001D8C
		public bool Contains(StringCollection values)
		{
			foreach (object obj in values)
			{
				string value = (string)obj;
				if (this.Contains(value))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x1700000F RID: 15
		public string this[int index]
		{
			get
			{
				return base.List[index] as string;
			}
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00002E1C File Offset: 0x00001E1C
		public int IndexOf(string value)
		{
			return base.List.IndexOf(value);
		}

		// Token: 0x06000060 RID: 96 RVA: 0x00002E3C File Offset: 0x00001E3C
		public void SaveToXml(string name, XmlTextWriter xmlOut)
		{
			xmlOut.WriteStartElement(name);
			xmlOut.WriteAttributeString("Count", base.Count.ToString());
			foreach (object obj in base.List)
			{
				string value = (string)obj;
				xmlOut.WriteStartElement("Item");
				xmlOut.WriteAttributeString("Name", value);
				xmlOut.WriteEndElement();
			}
			xmlOut.WriteEndElement();
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00002EE0 File Offset: 0x00001EE0
		public void LoadFromXml(string name, XmlTextReader xmlIn)
		{
			if (!xmlIn.Read())
			{
				throw new ArgumentException("Could not read in next expected node");
			}
			if (xmlIn.Name != name)
			{
				throw new ArgumentException("Incorrect node name found");
			}
			base.Clear();
			string attribute = xmlIn.GetAttribute(0);
			int num = int.Parse(attribute);
			for (int i = 0; i < num; i++)
			{
				if (!xmlIn.Read())
				{
					throw new ArgumentException("Could not read in next expected node");
				}
				if (xmlIn.Name != "Item")
				{
					throw new ArgumentException("Incorrect node name found");
				}
				this.Add(xmlIn.GetAttribute(0));
			}
			if (num > 0)
			{
				if (!xmlIn.Read())
				{
					throw new ArgumentException("Could not read in next expected node");
				}
				if (xmlIn.Name != name)
				{
					throw new ArgumentException("Incorrect node name found");
				}
			}
		}
	}
}
