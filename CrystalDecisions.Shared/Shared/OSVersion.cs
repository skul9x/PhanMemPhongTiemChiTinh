using System;
using System.Xml.Serialization;

namespace CrystalDecisions.Shared
{
	// Token: 0x020000EF RID: 239
	public class OSVersion
	{
		// Token: 0x0600034A RID: 842 RVA: 0x0000FD44 File Offset: 0x0000ED44
		public OSVersion()
		{
			OperatingSystem osversion = Environment.OSVersion;
			this.m_Platform = osversion.Platform;
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x0600034B RID: 843 RVA: 0x0000FD6C File Offset: 0x0000ED6C
		// (set) Token: 0x0600034C RID: 844 RVA: 0x0000FD84 File Offset: 0x0000ED84
		[XmlIgnore]
		public PlatformID Platform
		{
			get
			{
				return this.m_Platform;
			}
			set
			{
				this.m_Platform = value;
			}
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x0600034D RID: 845 RVA: 0x0000FD90 File Offset: 0x0000ED90
		// (set) Token: 0x0600034E RID: 846 RVA: 0x0000FDA8 File Offset: 0x0000EDA8
		[XmlAttribute]
		public int PlatformInt
		{
			get
			{
				return (int)this.m_Platform;
			}
			set
			{
				this.m_Platform = (PlatformID)value;
			}
		}

		// Token: 0x04000C11 RID: 3089
		private PlatformID m_Platform;
	}
}
