using System;
using System.Xml.Serialization;

namespace App.Properties
{
	// Token: 0x0200004C RID: 76
	[Serializable]
	public enum LANType
	{
		// Token: 0x040001B0 RID: 432
		[XmlEnum("Tiếng Việt")]
		VN,
		// Token: 0x040001B1 RID: 433
		[XmlEnum("Tiếng Anh")]
		EN
	}
}
