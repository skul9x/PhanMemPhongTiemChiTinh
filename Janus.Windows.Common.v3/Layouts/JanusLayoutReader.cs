using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Xml;

namespace Janus.Windows.Common.Layouts
{
	// Token: 0x02000009 RID: 9
	public class JanusLayoutReader
	{
		// Token: 0x0600007F RID: 127 RVA: 0x0000411C File Offset: 0x0000311C
		public static JanusLayoutReader FromLayout(IJanusLayout layout)
		{
			JanusLayoutReader janusLayoutReader = new JanusLayoutReader();
			janusLayoutReader.a = layout;
			janusLayoutReader.a(layout.LayoutString);
			return janusLayoutReader;
		}

		// Token: 0x06000080 RID: 128 RVA: 0x00004144 File Offset: 0x00003144
		public static JanusLayoutReader FromStream(Stream stream)
		{
			JanusLayoutReader janusLayoutReader = new JanusLayoutReader();
			janusLayoutReader.a(stream);
			return janusLayoutReader;
		}

		// Token: 0x06000081 RID: 129 RVA: 0x00004160 File Offset: 0x00003160
		public static JanusLayoutReader FromString(string xmlString)
		{
			JanusLayoutReader janusLayoutReader = new JanusLayoutReader();
			janusLayoutReader.a(xmlString);
			return janusLayoutReader;
		}

		// Token: 0x06000082 RID: 130 RVA: 0x0000417C File Offset: 0x0000317C
		internal static JanusLayoutReader a(XmlNode A_0, IJanusLayout A_1)
		{
			JanusLayoutReader janusLayoutReader = new JanusLayoutReader();
			janusLayoutReader.a = A_1;
			janusLayoutReader.a(A_0.ChildNodes);
			return janusLayoutReader;
		}

		// Token: 0x06000083 RID: 131 RVA: 0x000041A4 File Offset: 0x000031A4
		public static JanusLayoutReader FromParentNode(XmlNode parentNode)
		{
			JanusLayoutReader janusLayoutReader = new JanusLayoutReader();
			janusLayoutReader.a(parentNode.ChildNodes);
			return janusLayoutReader;
		}

		// Token: 0x06000084 RID: 132 RVA: 0x000041C4 File Offset: 0x000031C4
		public JanusLayoutReader()
		{
			this.a = new ArrayList();
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000085 RID: 133 RVA: 0x000041D7 File Offset: 0x000031D7
		public int Count
		{
			get
			{
				return this.a.Count;
			}
		}

		// Token: 0x06000086 RID: 134 RVA: 0x000041E4 File Offset: 0x000031E4
		public static object GetPropertyValue(JanusLayoutReader reader, string propertyName, Type destinationType, object defaultValue)
		{
			object result;
			try
			{
				PropertyValue propertyValue = reader[propertyName];
				if (propertyValue != null)
				{
					object value = propertyValue.GetValue(destinationType);
					if (value == null && destinationType.IsValueType)
					{
						result = defaultValue;
					}
					else
					{
						result = value;
					}
				}
				else
				{
					result = defaultValue;
				}
			}
			catch
			{
				result = defaultValue;
			}
			return result;
		}

		// Token: 0x06000087 RID: 135 RVA: 0x00004234 File Offset: 0x00003234
		private void a(Stream A_1)
		{
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.Load(A_1);
			this.a(xmlDocument.ChildNodes);
		}

		// Token: 0x06000088 RID: 136 RVA: 0x0000425C File Offset: 0x0000325C
		private void a(string A_1)
		{
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.LoadXml(A_1);
			this.a(xmlDocument.ChildNodes);
		}

		// Token: 0x06000089 RID: 137 RVA: 0x00004284 File Offset: 0x00003284
		private void a(XmlNodeList A_1)
		{
			foreach (object obj in A_1)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.NodeType == XmlNodeType.Element)
				{
					PropertyValue value = PropertyValue.FromXmlNode(xmlNode, this.a);
					this.a.Add(value);
				}
			}
		}

		// Token: 0x0600008A RID: 138 RVA: 0x000042F4 File Offset: 0x000032F4
		public bool DeserializeObject(string propertyName, object targetInstance)
		{
			PropertyValue propertyValue = this[propertyName];
			if (propertyValue != null)
			{
				propertyValue.DeserializeObject(targetInstance);
				return true;
			}
			return false;
		}

		// Token: 0x0600008B RID: 139 RVA: 0x00004316 File Offset: 0x00003316
		public object GetValue(string name, Type destinationType)
		{
			return this[name].GetValue(destinationType);
		}

		// Token: 0x17000018 RID: 24
		public PropertyValue this[int index]
		{
			get
			{
				return (PropertyValue)this.a[index];
			}
		}

		// Token: 0x17000019 RID: 25
		public PropertyValue this[string propertyName]
		{
			get
			{
				foreach (object obj in this.a)
				{
					PropertyValue propertyValue = (PropertyValue)obj;
					if (string.Compare(propertyValue.Name, propertyName, true, CultureInfo.InvariantCulture) == 0)
					{
						return propertyValue;
					}
				}
				return null;
			}
		}

		// Token: 0x04000036 RID: 54
		private ArrayList a;

		// Token: 0x04000037 RID: 55
		private IJanusLayout a;
	}
}
