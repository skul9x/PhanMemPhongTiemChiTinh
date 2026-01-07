using System;

namespace log4net.Config
{
	// Token: 0x020000F2 RID: 242
	[AttributeUsage(AttributeTargets.Assembly)]
	[Obsolete("Use XmlConfiguratorAttribute instead of DOMConfiguratorAttribute")]
	[Serializable]
	public sealed class DOMConfiguratorAttribute : XmlConfiguratorAttribute
	{
	}
}
