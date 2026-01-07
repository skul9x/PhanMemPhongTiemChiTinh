using System;
using System.Xml.Serialization;

namespace CrystalDecisions.Shared
{
	// Token: 0x020000F3 RID: 243
	[CLSCompliant(true)]
	public class RequestErrorInfo
	{
		// Token: 0x1700009C RID: 156
		// (get) Token: 0x0600038A RID: 906 RVA: 0x0000FF88 File Offset: 0x0000EF88
		// (set) Token: 0x0600038B RID: 907 RVA: 0x0000FFA0 File Offset: 0x0000EFA0
		[XmlAttribute]
		public string ErrorMsg
		{
			get
			{
				return this.m_sErrorMsg;
			}
			set
			{
				this.m_sErrorMsg = value;
			}
		}

		// Token: 0x04000C25 RID: 3109
		protected string m_sErrorMsg = string.Empty;
	}
}
