using System;
using System.Xml.Serialization;

namespace CrystalDecisions.Shared
{
	// Token: 0x02000137 RID: 311
	[CLSCompliant(true)]
	[XmlRoot]
	public class MicrosoftMailDestinationOptions : ExportDestinationOptions
	{
		// Token: 0x060003D9 RID: 985 RVA: 0x000107F4 File Offset: 0x0000F7F4
		public MicrosoftMailDestinationOptions()
		{
		}

		// Token: 0x060003DA RID: 986 RVA: 0x0001084C File Offset: 0x0000F84C
		public MicrosoftMailDestinationOptions(MicrosoftMailDestinationOptions destOption)
		{
			this.m_MailToList = destOption.m_MailToList;
			this.m_MailCCList = destOption.m_MailCCList;
			this.m_MailSubject = destOption.m_MailSubject;
			this.m_MailMessage = destOption.m_MailMessage;
			this.m_UserName = destOption.m_UserName;
			this.m_Password = destOption.m_Password;
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x060003DB RID: 987 RVA: 0x000108EC File Offset: 0x0000F8EC
		// (set) Token: 0x060003DC RID: 988 RVA: 0x00010904 File Offset: 0x0000F904
		[XmlAttribute]
		public string MailToList
		{
			get
			{
				return this.m_MailToList;
			}
			set
			{
				this.m_MailToList = value;
			}
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x060003DD RID: 989 RVA: 0x00010910 File Offset: 0x0000F910
		// (set) Token: 0x060003DE RID: 990 RVA: 0x00010928 File Offset: 0x0000F928
		[XmlAttribute]
		public string MailCCList
		{
			get
			{
				return this.m_MailCCList;
			}
			set
			{
				this.m_MailCCList = value;
			}
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x060003DF RID: 991 RVA: 0x00010934 File Offset: 0x0000F934
		// (set) Token: 0x060003E0 RID: 992 RVA: 0x0001094C File Offset: 0x0000F94C
		[XmlAttribute]
		public string MailSubject
		{
			get
			{
				return this.m_MailSubject;
			}
			set
			{
				this.m_MailSubject = value;
			}
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x060003E1 RID: 993 RVA: 0x00010958 File Offset: 0x0000F958
		// (set) Token: 0x060003E2 RID: 994 RVA: 0x00010970 File Offset: 0x0000F970
		[XmlAttribute]
		public string MailMessage
		{
			get
			{
				return this.m_MailMessage;
			}
			set
			{
				this.m_MailMessage = value;
			}
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x060003E3 RID: 995 RVA: 0x0001097C File Offset: 0x0000F97C
		// (set) Token: 0x060003E4 RID: 996 RVA: 0x00010994 File Offset: 0x0000F994
		[XmlAttribute]
		public string UserName
		{
			get
			{
				return this.m_UserName;
			}
			set
			{
				this.m_UserName = value;
			}
		}

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x060003E5 RID: 997 RVA: 0x000109A0 File Offset: 0x0000F9A0
		// (set) Token: 0x060003E6 RID: 998 RVA: 0x000109B8 File Offset: 0x0000F9B8
		[XmlAttribute]
		public string Password
		{
			get
			{
				return this.m_Password;
			}
			set
			{
				this.m_Password = value;
			}
		}

		// Token: 0x060003E7 RID: 999 RVA: 0x000109C4 File Offset: 0x0000F9C4
		public override object Clone()
		{
			return new MicrosoftMailDestinationOptions(this);
		}

		// Token: 0x04000E11 RID: 3601
		private string m_MailToList = string.Empty;

		// Token: 0x04000E12 RID: 3602
		private string m_MailCCList = string.Empty;

		// Token: 0x04000E13 RID: 3603
		private string m_MailSubject = string.Empty;

		// Token: 0x04000E14 RID: 3604
		private string m_MailMessage = string.Empty;

		// Token: 0x04000E15 RID: 3605
		private string m_UserName = string.Empty;

		// Token: 0x04000E16 RID: 3606
		private string m_Password = string.Empty;
	}
}
