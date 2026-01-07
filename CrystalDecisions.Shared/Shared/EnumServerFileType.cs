using System;
using System.Xml.Serialization;

namespace CrystalDecisions.Shared
{
	// Token: 0x02000148 RID: 328
	public enum EnumServerFileType
	{
		// Token: 0x04000E4F RID: 3663
		[XmlEnum("invalid")]
		INVALID,
		// Token: 0x04000E50 RID: 3664
		[XmlEnum("folder")]
		FOLDER,
		// Token: 0x04000E51 RID: 3665
		[XmlEnum("report")]
		REPORT
	}
}
