using System;
using System.Collections;
using System.IO;
using System.Xml;

namespace Aspose.Words.NS013
{
	// Token: 0x020001C2 RID: 450
	internal class c00029c
	{
		// Token: 0x06001088 RID: 4232 RVA: 0x0003E478 File Offset: 0x0003C678
		public c00029c(Stream stream)
		{
			stream.Position = 0L;
			this.f000053 = new XmlTextReader(stream);
			this.m0001af();
		}

		// Token: 0x06001089 RID: 4233 RVA: 0x0003E49C File Offset: 0x0003C69C
		public c00029c(string xml, Hashtable namespaces)
		{
			NameTable nameTable = new NameTable();
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(nameTable);
			foreach (object obj in namespaces)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				xmlNamespaceManager.AddNamespace((string)dictionaryEntry.Key, (string)dictionaryEntry.Value);
			}
			XmlParserContext context = new XmlParserContext(nameTable, xmlNamespaceManager, null, XmlSpace.Default);
			this.f000053 = new XmlTextReader(xml, XmlNodeType.Document, context);
			this.m0001af();
		}

		// Token: 0x0600108A RID: 4234 RVA: 0x0003E540 File Offset: 0x0003C740
		private void m0001af()
		{
			this.f000053.WhitespaceHandling = WhitespaceHandling.Significant;
			this.f000053.XmlResolver = null;
			this.f000053.MoveToContent();
		}

		// Token: 0x0600108B RID: 4235 RVA: 0x0003E568 File Offset: 0x0003C768
		public bool m000238(string p0)
		{
			return this.m00087c(p0, false);
		}

		// Token: 0x0600108C RID: 4236 RVA: 0x0003E574 File Offset: 0x0003C774
		public bool m00087c(string p0, bool p1)
		{
			this.f000053.MoveToElement();
			if (this.p0001e4 && this.p0001e3 == p0)
			{
				return false;
			}
			while (this.f000053.Read())
			{
				if (this.f000053.NodeType == XmlNodeType.Element)
				{
					return true;
				}
				if (p1 && (this.f000053.NodeType == XmlNodeType.Text || this.f000053.NodeType == XmlNodeType.SignificantWhitespace || this.f000053.NodeType == XmlNodeType.Whitespace))
				{
					return true;
				}
				if (this.p0001e1 && this.p0001e3 == p0)
				{
					return false;
				}
			}
			return false;
		}

		// Token: 0x0600108D RID: 4237 RVA: 0x0003E610 File Offset: 0x0003C810
		public void m00087d()
		{
			this.f000053.MoveToElement();
			if (this.p0001e4)
			{
				return;
			}
			string p0001e = this.p0001e3;
			while (!this.p0001e1 || !(this.p0001e3 == p0001e))
			{
				this.f000053.Read();
				if (this.f000053.NodeType == XmlNodeType.Element)
				{
					this.f000053.Skip();
				}
			}
		}

		// Token: 0x17000468 RID: 1128
		// (get) Token: 0x0600108E RID: 4238 RVA: 0x0003E678 File Offset: 0x0003C878
		private bool p0001e1
		{
			get
			{
				return this.f000053.NodeType == XmlNodeType.EndElement;
			}
		}

		// Token: 0x0600108F RID: 4239 RVA: 0x0003E68C File Offset: 0x0003C88C
		public string m00087e(string p0, string p1)
		{
			string result = p1;
			while (this.f000053.MoveToNextAttribute())
			{
				if (this.p0001e3 == p0)
				{
					result = this.f000053.Value;
					break;
				}
			}
			this.f000053.MoveToElement();
			return result;
		}

		// Token: 0x06001090 RID: 4240 RVA: 0x0003E6D4 File Offset: 0x0003C8D4
		public int m00087f(string p0, int p1)
		{
			string text = this.m00087e(p0, null);
			if (text == null)
			{
				return p1;
			}
			return int.Parse(text);
		}

		// Token: 0x06001091 RID: 4241 RVA: 0x0003E6F8 File Offset: 0x0003C8F8
		public bool m000880()
		{
			return this.f000053.MoveToElement();
		}

		// Token: 0x06001092 RID: 4242 RVA: 0x0003E708 File Offset: 0x0003C908
		public bool m000881()
		{
			while (this.f000053.MoveToNextAttribute())
			{
				if (this.f000053.Prefix != "xmlns")
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001093 RID: 4243 RVA: 0x0003E734 File Offset: 0x0003C934
		public string m000545()
		{
			return this.f000053.ReadString();
		}

		// Token: 0x17000469 RID: 1129
		// (get) Token: 0x06001094 RID: 4244 RVA: 0x0003E744 File Offset: 0x0003C944
		public string p0001e2
		{
			get
			{
				return this.f000053.Prefix;
			}
		}

		// Token: 0x1700046A RID: 1130
		// (get) Token: 0x06001095 RID: 4245 RVA: 0x0003E754 File Offset: 0x0003C954
		public string p0001e3
		{
			get
			{
				return this.f000053.LocalName;
			}
		}

		// Token: 0x1700046B RID: 1131
		// (get) Token: 0x06001096 RID: 4246 RVA: 0x0003E764 File Offset: 0x0003C964
		private bool p0001e4
		{
			get
			{
				return this.f000053.IsEmptyElement;
			}
		}

		// Token: 0x1700046C RID: 1132
		// (get) Token: 0x06001097 RID: 4247 RVA: 0x0003E774 File Offset: 0x0003C974
		public string p000158
		{
			get
			{
				return this.f000053.Value;
			}
		}

		// Token: 0x1700046D RID: 1133
		// (get) Token: 0x06001098 RID: 4248 RVA: 0x0003E784 File Offset: 0x0003C984
		public string p0001e5
		{
			get
			{
				return this.f000053.NamespaceURI;
			}
		}

		// Token: 0x1700046E RID: 1134
		// (get) Token: 0x0600109A RID: 4250 RVA: 0x0003E7A4 File Offset: 0x0003C9A4
		// (set) Token: 0x06001099 RID: 4249 RVA: 0x0003E794 File Offset: 0x0003C994
		public WhitespaceHandling p0001e6
		{
			get
			{
				return this.f000053.WhitespaceHandling;
			}
			set
			{
				this.f000053.WhitespaceHandling = value;
			}
		}

		// Token: 0x04000F01 RID: 3841
		private readonly XmlTextReader f000053;
	}
}
