using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;

namespace Janus.Windows.Common.Layouts
{
	// Token: 0x02000008 RID: 8
	public class JanusLayoutWriter
	{
		// Token: 0x06000074 RID: 116 RVA: 0x00003DFF File Offset: 0x00002DFF
		public JanusLayoutWriter(PropertyValue root, bool isRoot)
		{
			this.a = isRoot;
			this.a = new ArrayList();
			this.AddValue(root);
		}

		// Token: 0x06000075 RID: 117 RVA: 0x00003E20 File Offset: 0x00002E20
		public JanusLayoutWriter()
		{
			this.a = false;
			this.a = new ArrayList();
		}

		// Token: 0x06000076 RID: 118 RVA: 0x00003E3A File Offset: 0x00002E3A
		public void AddValue(string propertyName, object value)
		{
			this.a.Add(new PropertyValue(propertyName, value));
		}

		// Token: 0x06000077 RID: 119 RVA: 0x00003E4F File Offset: 0x00002E4F
		public void AddValue(PropertyValue propertyValue)
		{
			this.a.Add(propertyValue);
		}

		// Token: 0x06000078 RID: 120 RVA: 0x00003E60 File Offset: 0x00002E60
		public void FillStream(Stream stream)
		{
			XmlTextWriter xmlTextWriter = new XmlTextWriter(stream, Encoding.UTF8);
			xmlTextWriter.Indentation = 4;
			xmlTextWriter.Formatting = Formatting.Indented;
			this.a(xmlTextWriter, null);
			xmlTextWriter.Flush();
			stream.Flush();
		}

		// Token: 0x06000079 RID: 121 RVA: 0x00003E9C File Offset: 0x00002E9C
		public static void StoreInLayout(string rootName, JanusLayoutWriter janusWriter, IJanusLayout layout)
		{
			StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
			XmlTextWriter xmlTextWriter = new XmlTextWriter(stringWriter);
			janusWriter.a(xmlTextWriter, layout);
			JanusLayoutWriter janusLayoutWriter = new JanusLayoutWriter();
			janusLayoutWriter.AddValue(rootName, new RawXML(stringWriter.ToString()));
			xmlTextWriter.Close();
			stringWriter = new StringWriter(CultureInfo.InvariantCulture);
			xmlTextWriter = new XmlTextWriter(stringWriter);
			janusLayoutWriter.a(xmlTextWriter, null);
			layout.LayoutString = stringWriter.ToString();
			JanusLayoutWriter.a(layout);
			xmlTextWriter.Close();
		}

		// Token: 0x0600007A RID: 122 RVA: 0x00003F18 File Offset: 0x00002F18
		private static void a(IJanusLayout A_0)
		{
			if (A_0.LayoutReferences.Count > 0)
			{
				XmlDocument xmlDocument = new XmlDocument();
				xmlDocument.LoadXml(A_0.LayoutString);
				JanusLayoutWriter.a(A_0.LayoutReferences, xmlDocument.ChildNodes);
				A_0.LayoutString = xmlDocument.InnerXml;
			}
		}

		// Token: 0x0600007B RID: 123 RVA: 0x00003F64 File Offset: 0x00002F64
		private static void a(JanusLayoutReferenceCollection A_0, XmlNodeList A_1)
		{
			foreach (object obj in A_1)
			{
				XmlNode xmlNode = (XmlNode)obj;
				XmlNode xmlNode2 = null;
				if (xmlNode.Attributes != null)
				{
					xmlNode2 = xmlNode.Attributes.GetNamedItem(global::a.a("ᒻᓎᓏᓎᓛᓎᓗᓌᓎ"));
				}
				if (xmlNode2 != null)
				{
					JanusLayoutReference janusLayoutReference = A_0[xmlNode2.Value];
					if (janusLayoutReference != null)
					{
						xmlNode2.Value = JanusLayoutWriter.a(xmlNode);
						janusLayoutReference.ReferenceId = xmlNode2.Value;
					}
				}
				else
				{
					JanusLayoutWriter.a(A_0, xmlNode.ChildNodes);
				}
			}
		}

		// Token: 0x0600007C RID: 124 RVA: 0x00004010 File Offset: 0x00003010
		private static string a(XmlNode A_0)
		{
			if (A_0.ParentNode == null || A_0.ParentNode.NodeType == XmlNodeType.Document)
			{
				return A_0.Name;
			}
			return JanusLayoutWriter.a(A_0.ParentNode) + global::a.a("ᒗ") + A_0.Name;
		}

		// Token: 0x0600007D RID: 125 RVA: 0x00004050 File Offset: 0x00003050
		public override string ToString()
		{
			MemoryStream memoryStream = new MemoryStream();
			XmlTextWriter a_ = new XmlTextWriter(memoryStream, Encoding.UTF8);
			this.a(a_, null);
			memoryStream.Flush();
			memoryStream.Position = 0L;
			StreamReader streamReader = new StreamReader(memoryStream);
			string result = streamReader.ReadToEnd();
			memoryStream.Close();
			streamReader.Close();
			return result;
		}

		// Token: 0x0600007E RID: 126 RVA: 0x000040A0 File Offset: 0x000030A0
		internal void a(XmlWriter A_1, IJanusLayout A_2)
		{
			if (this.a)
			{
				A_1.WriteStartDocument();
			}
			foreach (object obj in this.a)
			{
				PropertyValue propertyValue = (PropertyValue)obj;
				propertyValue.a(A_1, A_2);
			}
			if (this.a)
			{
				A_1.WriteEndDocument();
			}
			A_1.Flush();
		}

		// Token: 0x04000034 RID: 52
		private ArrayList a;

		// Token: 0x04000035 RID: 53
		private bool a;
	}
}
