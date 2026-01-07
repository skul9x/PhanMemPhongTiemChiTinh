using System;
using System.ComponentModel;
using System.Xml.Serialization;

namespace CrystalDecisions.Shared
{
	// Token: 0x020000E7 RID: 231
	[CLSCompliant(true)]
	[XmlRoot]
	public class PromptingRequestInfo : ICloneable
	{
		// Token: 0x06000320 RID: 800 RVA: 0x0000F7DF File Offset: 0x0000E7DF
		public PromptingRequestInfo()
		{
		}

		// Token: 0x06000321 RID: 801 RVA: 0x0000F80C File Offset: 0x0000E80C
		public PromptingRequestInfo(PromptingRequestInfo promptRequestInfo)
		{
			this.All = promptRequestInfo.All;
			this.IncludeOnDemandSubreport = promptRequestInfo.IncludeOnDemandSubreport;
			this.ReportName = promptRequestInfo.ReportName;
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x06000322 RID: 802 RVA: 0x0000F86C File Offset: 0x0000E86C
		// (set) Token: 0x06000323 RID: 803 RVA: 0x0000F884 File Offset: 0x0000E884
		[XmlAttribute]
		public bool All
		{
			get
			{
				return this.m_bAll;
			}
			set
			{
				this.m_bAll = value;
			}
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x06000324 RID: 804 RVA: 0x0000F890 File Offset: 0x0000E890
		// (set) Token: 0x06000325 RID: 805 RVA: 0x0000F8A8 File Offset: 0x0000E8A8
		[XmlAttribute]
		public bool IncludeOnDemandSubreport
		{
			get
			{
				return this.m_bIncludeOnDemandSubreport;
			}
			set
			{
				this.m_bIncludeOnDemandSubreport = value;
			}
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x06000326 RID: 806 RVA: 0x0000F8B4 File Offset: 0x0000E8B4
		// (set) Token: 0x06000327 RID: 807 RVA: 0x0000F8CC File Offset: 0x0000E8CC
		[XmlAttribute]
		public string ReportName
		{
			get
			{
				return this.m_sReportName;
			}
			set
			{
				this.m_sReportName = value;
			}
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x06000328 RID: 808 RVA: 0x0000F8D8 File Offset: 0x0000E8D8
		// (set) Token: 0x06000329 RID: 809 RVA: 0x0000F8F0 File Offset: 0x0000E8F0
		[XmlIgnore]
		public PromptingRequestInfo.EnumFetchFlags FetchFlags
		{
			get
			{
				return this.m_eFetchFlags;
			}
			set
			{
				this.m_eFetchFlags = value;
			}
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x0600032A RID: 810 RVA: 0x0000F8FC File Offset: 0x0000E8FC
		// (set) Token: 0x0600032B RID: 811 RVA: 0x0000F914 File Offset: 0x0000E914
		[XmlAttribute]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[CLSCompliant(false)]
		public int _FetchFlagsInternal
		{
			get
			{
				return (int)this.m_eFetchFlags;
			}
			set
			{
				this.m_eFetchFlags = (PromptingRequestInfo.EnumFetchFlags)value;
			}
		}

		// Token: 0x0600032C RID: 812 RVA: 0x0000F920 File Offset: 0x0000E920
		public virtual object Clone()
		{
			return new PromptingRequestInfo(this);
		}

		// Token: 0x04000BF7 RID: 3063
		private bool m_bAll = true;

		// Token: 0x04000BF8 RID: 3064
		private bool m_bIncludeOnDemandSubreport = true;

		// Token: 0x04000BF9 RID: 3065
		private string m_sReportName = string.Empty;

		// Token: 0x04000BFA RID: 3066
		private PromptingRequestInfo.EnumFetchFlags m_eFetchFlags = (PromptingRequestInfo.EnumFetchFlags)0;

		// Token: 0x020000E8 RID: 232
		[Flags]
		public enum EnumFetchFlags
		{
			// Token: 0x04000BFC RID: 3068
			ParameterFields = 1,
			// Token: 0x04000BFD RID: 3069
			DatabaseLogons = 2
		}
	}
}
