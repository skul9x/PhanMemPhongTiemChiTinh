using System;
using System.Xml;

namespace Castle.Windsor.Configuration.Interpreters.XmlProcessor.ElementProcessors
{
	// Token: 0x0200000C RID: 12
	public abstract class AbstractStatementElementProcessor : AbstractXmlNodeProcessor
	{
		// Token: 0x06000052 RID: 82 RVA: 0x00002C8A File Offset: 0x00001C8A
		public AbstractStatementElementProcessor()
		{
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00002C94 File Offset: 0x00001C94
		protected bool ProcessStatement(XmlElement element, IXmlProcessorEngine engine)
		{
			if (!element.HasAttribute(AbstractStatementElementProcessor.DefinedAttrName) && !element.HasAttribute(AbstractStatementElementProcessor.NotDefinedAttrName))
			{
				throw new XmlProcessorException("'if' elements expects a non empty defined or not-defined attribute", new object[0]);
			}
			if (element.HasAttribute(AbstractStatementElementProcessor.DefinedAttrName) && element.HasAttribute(AbstractStatementElementProcessor.NotDefinedAttrName))
			{
				throw new XmlProcessorException("'if' elements expects a non empty defined or not-defined attribute", new object[0]);
			}
			bool result;
			if (element.HasAttribute(AbstractStatementElementProcessor.DefinedAttrName))
			{
				result = engine.HasFlag(element.GetAttribute(AbstractStatementElementProcessor.DefinedAttrName));
			}
			else
			{
				result = !engine.HasFlag(element.GetAttribute(AbstractStatementElementProcessor.NotDefinedAttrName));
			}
			return result;
		}

		// Token: 0x0400000E RID: 14
		private static readonly string DefinedAttrName = "defined";

		// Token: 0x0400000F RID: 15
		private static readonly string NotDefinedAttrName = "not-defined";
	}
}
