using System;
using System.Configuration;
using System.Xml;

namespace log4net.Config
{
	// Token: 0x020000F1 RID: 241
	public class Log4NetConfigurationSectionHandler : IConfigurationSectionHandler
	{
		// Token: 0x060006E5 RID: 1765 RVA: 0x00014D5D File Offset: 0x00013D5D
		public object Create(object parent, object configContext, XmlNode section)
		{
			return section;
		}
	}
}
