using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace SolrNet.Impl
{
	// Token: 0x02000113 RID: 275
	public class SolrDocumentSerializer<T> : ISolrDocumentSerializer<T>
	{
		// Token: 0x060005BC RID: 1468 RVA: 0x00014AD8 File Offset: 0x00012CD8
		public SolrDocumentSerializer(IReadOnlyMappingManager mappingManager, ISolrFieldSerializer fieldSerializer)
		{
			this.mappingManager = mappingManager;
			this.fieldSerializer = fieldSerializer;
		}

		// Token: 0x060005BD RID: 1469 RVA: 0x00014AF4 File Offset: 0x00012CF4
		public static string RemoveControlCharacters(string xml)
		{
			string result;
			if (xml == null)
			{
				result = null;
			}
			else
			{
				result = SolrDocumentSerializer<T>.ControlCharacters.Replace(xml, "");
			}
			return result;
		}

		// Token: 0x060005BE RID: 1470 RVA: 0x00014B28 File Offset: 0x00012D28
		public XElement Serialize(T doc, double? boost)
		{
			XElement xelement = new XElement("doc");
			if (boost != null)
			{
				XAttribute content = new XAttribute("boost", boost.Value.ToString(CultureInfo.InvariantCulture.NumberFormat));
				xelement.Add(content);
			}
			IDictionary<string, SolrFieldModel> fields = this.mappingManager.GetFields(doc.GetType());
			foreach (SolrFieldModel solrFieldModel in fields.Values)
			{
				PropertyInfo property = solrFieldModel.Property;
				if (property.CanRead)
				{
					object value = property.GetValue(doc, null);
					if (value != null)
					{
						IEnumerable<PropertyNode> enumerable = this.fieldSerializer.Serialize(value);
						foreach (PropertyNode propertyNode in enumerable)
						{
							XElement xelement2 = new XElement("field");
							XAttribute content2 = new XAttribute("name", ((solrFieldModel.FieldName == "*") ? "" : solrFieldModel.FieldName) + propertyNode.FieldNameSuffix);
							xelement2.Add(content2);
							bool flag;
							if (solrFieldModel.Boost != null)
							{
								float? boost2 = solrFieldModel.Boost;
								flag = (boost2.GetValueOrDefault() <= 0f || boost2 == null);
							}
							else
							{
								flag = true;
							}
							if (!flag)
							{
								XAttribute content3 = new XAttribute("boost", solrFieldModel.Boost.Value.ToString(CultureInfo.InvariantCulture.NumberFormat));
								xelement2.Add(content3);
							}
							string text = SolrDocumentSerializer<T>.RemoveControlCharacters(propertyNode.FieldValue);
							if (text != null)
							{
								xelement2.Value = text;
								xelement.Add(xelement2);
							}
						}
					}
				}
			}
			return xelement;
		}

		// Token: 0x04000213 RID: 531
		private readonly IReadOnlyMappingManager mappingManager;

		// Token: 0x04000214 RID: 532
		private readonly ISolrFieldSerializer fieldSerializer;

		// Token: 0x04000215 RID: 533
		private static readonly Regex ControlCharacters = new Regex("[^\\x09\\x0A\\x0D\\x20-\\uD7FF\\uE000-\\uFFFD\\u10000-u10FFFF]", RegexOptions.Compiled);
	}
}
