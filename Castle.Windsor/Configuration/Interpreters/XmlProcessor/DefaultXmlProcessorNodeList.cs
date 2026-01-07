using System;
using System.Collections;
using System.Xml;

namespace Castle.Windsor.Configuration.Interpreters.XmlProcessor
{
	// Token: 0x0200001F RID: 31
	public class DefaultXmlProcessorNodeList : IXmlProcessorNodeList
	{
		// Token: 0x060000BC RID: 188 RVA: 0x00003D28 File Offset: 0x00002D28
		public DefaultXmlProcessorNodeList(XmlNode node)
		{
			this.nodes = new ArrayList();
			this.nodes.Add(node);
		}

		// Token: 0x060000BD RID: 189 RVA: 0x00003D4F File Offset: 0x00002D4F
		public DefaultXmlProcessorNodeList(ArrayList nodes)
		{
			this.nodes = nodes;
		}

		// Token: 0x060000BE RID: 190 RVA: 0x00003D65 File Offset: 0x00002D65
		public DefaultXmlProcessorNodeList(XmlNodeList nodes)
		{
			this.nodes = this.CloneNodeList(nodes);
		}

		// Token: 0x060000BF RID: 191 RVA: 0x00003D84 File Offset: 0x00002D84
		protected ArrayList CloneNodeList(XmlNodeList nodeList)
		{
			ArrayList arrayList = new ArrayList(nodeList.Count);
			foreach (object obj in nodeList)
			{
				XmlNode value = (XmlNode)obj;
				arrayList.Add(value);
			}
			return arrayList;
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x060000C0 RID: 192 RVA: 0x00003DE8 File Offset: 0x00002DE8
		public XmlNode Current
		{
			get
			{
				return this.nodes[this.index] as XmlNode;
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x060000C1 RID: 193 RVA: 0x00003E00 File Offset: 0x00002E00
		public bool HasCurrent
		{
			get
			{
				return this.index < this.nodes.Count;
			}
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x00003E18 File Offset: 0x00002E18
		public bool MoveNext()
		{
			return ++this.index < this.nodes.Count;
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x060000C3 RID: 195 RVA: 0x00003E43 File Offset: 0x00002E43
		// (set) Token: 0x060000C4 RID: 196 RVA: 0x00003E4B File Offset: 0x00002E4B
		public int CurrentPosition
		{
			get
			{
				return this.index;
			}
			set
			{
				this.index = value;
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x060000C5 RID: 197 RVA: 0x00003E54 File Offset: 0x00002E54
		public int Count
		{
			get
			{
				return this.nodes.Count;
			}
		}

		// Token: 0x0400002A RID: 42
		private IList nodes;

		// Token: 0x0400002B RID: 43
		private int index = -1;
	}
}
