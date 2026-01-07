using System;
using System.Xml.Serialization;

namespace CrystalDecisions.Shared
{
	// Token: 0x02000005 RID: 5
	[CLSCompliant(true)]
	public enum EnumEnterpriseObjectType
	{
		// Token: 0x0400001E RID: 30
		[XmlEnum("invalid")]
		INVALID,
		// Token: 0x0400001F RID: 31
		[XmlEnum("folder")]
		FOLDER,
		// Token: 0x04000020 RID: 32
		[XmlEnum("report")]
		REPORT,
		// Token: 0x04000021 RID: 33
		[XmlEnum("unknown_container")]
		UNKNOWN_CONTAINER = 2147483646,
		// Token: 0x04000022 RID: 34
		[XmlEnum("unknown")]
		UNKNOWN
	}
}
