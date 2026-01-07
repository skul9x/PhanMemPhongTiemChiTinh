using System;
using System.Collections.Generic;
using System.Xml.Linq;

namespace SolrNet.Impl
{
	// Token: 0x020000ED RID: 237
	public class SolrDocumentResponseParser<T> : ISolrDocumentResponseParser<T>
	{
		// Token: 0x060004AE RID: 1198 RVA: 0x00011C37 File Offset: 0x0000FE37
		public SolrDocumentResponseParser(IReadOnlyMappingManager mappingManager, ISolrDocumentPropertyVisitor propVisitor, ISolrDocumentActivator<T> activator)
		{
			this.mappingManager = mappingManager;
			this.propVisitor = propVisitor;
			this.activator = activator;
		}

		// Token: 0x060004AF RID: 1199 RVA: 0x00011C58 File Offset: 0x0000FE58
		public IList<T> ParseResults(XElement parentNode)
		{
			List<T> list = new List<T>();
			IList<T> result;
			if (parentNode == null)
			{
				result = list;
			}
			else
			{
				IEnumerable<XElement> enumerable = parentNode.Elements("doc");
				foreach (XElement node in enumerable)
				{
					list.Add(this.ParseDocument(node));
				}
				result = list;
			}
			return result;
		}

		// Token: 0x060004B0 RID: 1200 RVA: 0x00011CEC File Offset: 0x0000FEEC
		public T ParseDocument(XElement node)
		{
			T t = this.activator.Create();
			foreach (XElement xelement in node.Elements())
			{
				string value = xelement.Attribute("name").Value;
				this.propVisitor.Visit(t, value, xelement);
			}
			return t;
		}

		// Token: 0x040001B8 RID: 440
		private readonly IReadOnlyMappingManager mappingManager;

		// Token: 0x040001B9 RID: 441
		private readonly ISolrDocumentPropertyVisitor propVisitor;

		// Token: 0x040001BA RID: 442
		private readonly ISolrDocumentActivator<T> activator;
	}
}
