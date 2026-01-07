using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml.Linq;

namespace SolrNet.Impl
{
	// Token: 0x020000EB RID: 235
	public class SolrDictionarySerializer : ISolrDocumentSerializer<Dictionary<string, object>>
	{
		// Token: 0x060004AA RID: 1194 RVA: 0x00011A80 File Offset: 0x0000FC80
		public SolrDictionarySerializer(ISolrFieldSerializer serializer)
		{
			this.serializer = serializer;
		}

		// Token: 0x060004AB RID: 1195 RVA: 0x00011A94 File Offset: 0x0000FC94
		public XElement Serialize(Dictionary<string, object> doc, double? boost)
		{
			if (doc == null)
			{
				throw new ArgumentNullException("doc");
			}
			XElement xelement = new XElement("doc");
			if (boost != null)
			{
				XAttribute content = new XAttribute("boost", boost.Value.ToString(CultureInfo.InvariantCulture.NumberFormat));
				xelement.Add(content);
			}
			foreach (KeyValuePair<string, object> keyValuePair in doc)
			{
				IEnumerable<PropertyNode> enumerable = this.serializer.Serialize(keyValuePair.Value);
				foreach (PropertyNode propertyNode in enumerable)
				{
					string text = SolrDocumentSerializer<object>.RemoveControlCharacters(propertyNode.FieldValue);
					if (text != null)
					{
						XElement content2 = new XElement("field", new object[]
						{
							new XAttribute("name", keyValuePair.Key),
							text
						});
						xelement.Add(content2);
					}
				}
			}
			return xelement;
		}

		// Token: 0x040001B7 RID: 439
		private readonly ISolrFieldSerializer serializer;
	}
}
