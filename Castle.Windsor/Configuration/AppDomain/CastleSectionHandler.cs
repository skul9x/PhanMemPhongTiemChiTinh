using System;
using System.Configuration;
using System.Xml;

namespace Castle.Windsor.Configuration.AppDomain
{
	// Token: 0x02000009 RID: 9
	public class CastleSectionHandler : IConfigurationSectionHandler
	{
		// Token: 0x06000039 RID: 57 RVA: 0x00002A75 File Offset: 0x00001A75
		public object Create(object parent, object configContext, XmlNode section)
		{
			return section;
		}
	}
}
