using System;

namespace CrystalDecisions.Web
{
	// Token: 0x02000002 RID: 2
	public class HtmlContent
	{
		// Token: 0x06000001 RID: 1 RVA: 0x000020D0 File Offset: 0x000010D0
		internal HtmlContent()
		{
		}

		// Token: 0x06000002 RID: 2 RVA: 0x000020FC File Offset: 0x000010FC
		internal HtmlContent(HtmlContent content)
		{
			this.m_sScript = content.Script;
			this.m_sStyle = content.Style;
			this.m_sBody = content.Body;
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000003 RID: 3 RVA: 0x00002158 File Offset: 0x00001158
		// (set) Token: 0x06000004 RID: 4 RVA: 0x00002170 File Offset: 0x00001170
		internal string Script
		{
			get
			{
				return this.m_sScript;
			}
			set
			{
				this.m_sScript = value;
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000005 RID: 5 RVA: 0x0000217C File Offset: 0x0000117C
		// (set) Token: 0x06000006 RID: 6 RVA: 0x00002194 File Offset: 0x00001194
		internal string Style
		{
			get
			{
				return this.m_sStyle;
			}
			set
			{
				this.m_sStyle = value;
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000007 RID: 7 RVA: 0x000021A0 File Offset: 0x000011A0
		// (set) Token: 0x06000008 RID: 8 RVA: 0x000021B8 File Offset: 0x000011B8
		internal string Body
		{
			get
			{
				return this.m_sBody;
			}
			set
			{
				this.m_sBody = value;
			}
		}

		// Token: 0x04000001 RID: 1
		protected string m_sScript = string.Empty;

		// Token: 0x04000002 RID: 2
		protected string m_sStyle = string.Empty;

		// Token: 0x04000003 RID: 3
		protected string m_sBody = string.Empty;
	}
}
