using System;
using System.Xml.Linq;
using System.Xml.XPath;
using SolrNet.Exceptions;

namespace SolrNet.Schema
{
	// Token: 0x02000127 RID: 295
	public class SolrSchemaParser : ISolrSchemaParser
	{
		// Token: 0x06000602 RID: 1538 RVA: 0x00015E08 File Offset: 0x00014008
		public SolrSchema Parse(XDocument solrSchemaXml)
		{
			SolrSchema solrSchema = new SolrSchema();
			XElement xelement = solrSchemaXml.Element("schema");
			foreach (XElement xelement2 in xelement.XPathSelectElements("types/fieldType|types/fieldtype"))
			{
				SolrFieldType item = new SolrFieldType(xelement2.Attribute("name").Value, xelement2.Attribute("class").Value);
				solrSchema.SolrFieldTypes.Add(item);
			}
			XElement xelement3 = xelement.Element("fields");
			foreach (XElement xelement2 in xelement3.Elements("field"))
			{
				string value = xelement2.Attribute("type").Value;
				SolrFieldType solrFieldType = solrSchema.FindSolrFieldTypeByName(value);
				if (solrFieldType == null)
				{
					throw new SolrNetException(string.Format("Field type '{0}' not found", value));
				}
				SolrField solrField = new SolrField(xelement2.Attribute("name").Value, solrFieldType);
				solrField.IsRequired = (xelement2.Attribute("required") != null && xelement2.Attribute("required").Value.ToLower().Equals(bool.TrueString.ToLower()));
				solrField.IsMultiValued = (xelement2.Attribute("multiValued") != null && xelement2.Attribute("multiValued").Value.ToLower().Equals(bool.TrueString.ToLower()));
				solrField.IsStored = (xelement2.Attribute("stored") != null && xelement2.Attribute("stored").Value.ToLower().Equals(bool.TrueString.ToLower()));
				solrField.IsIndexed = (xelement2.Attribute("indexed") != null && xelement2.Attribute("indexed").Value.ToLower().Equals(bool.TrueString.ToLower()));
				solrField.IsDocValues = (xelement2.Attribute("docValues") != null && xelement2.Attribute("docValues").Value.ToLower().Equals(bool.TrueString.ToLower()));
				solrSchema.SolrFields.Add(solrField);
			}
			foreach (XElement xelement4 in xelement3.Elements("dynamicField"))
			{
				SolrDynamicField item2 = new SolrDynamicField(xelement4.Attribute("name").Value);
				solrSchema.SolrDynamicFields.Add(item2);
			}
			foreach (XElement xelement5 in xelement.Elements("copyField"))
			{
				SolrCopyField item3 = new SolrCopyField(xelement5.Attribute("source").Value, xelement5.Attribute("dest").Value);
				solrSchema.SolrCopyFields.Add(item3);
			}
			XElement xelement6 = xelement.Element("uniqueKey");
			if (xelement6 != null && !string.IsNullOrEmpty(xelement6.Value))
			{
				solrSchema.UniqueKey = xelement6.Value;
			}
			return solrSchema;
		}
	}
}
