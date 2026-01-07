using System;
using System.ComponentModel;
using System.Xml.Serialization;

namespace CrystalDecisions.Shared
{
	// Token: 0x02000013 RID: 19
	[XmlRoot]
	[CLSCompliant(true)]
	public class FindTextRequestContext : PageRequestContext
	{
		// Token: 0x060000A3 RID: 163 RVA: 0x000052D6 File Offset: 0x000042D6
		public FindTextRequestContext()
		{
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x000052EF File Offset: 0x000042EF
		public FindTextRequestContext(string sText, PageRequestContext pageRequestContext) : base(pageRequestContext)
		{
			this.m_sText = sText;
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x00005310 File Offset: 0x00004310
		public FindTextRequestContext(FindTextRequestContext reqContext) : base(reqContext)
		{
			this.m_sText = reqContext.m_sText;
			this.m_SearchDirection = reqContext.m_SearchDirection;
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x00005344 File Offset: 0x00004344
		public override object Clone()
		{
			return new FindTextRequestContext(this);
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x060000A7 RID: 167 RVA: 0x0000535C File Offset: 0x0000435C
		// (set) Token: 0x060000A8 RID: 168 RVA: 0x00005374 File Offset: 0x00004374
		[XmlAttribute]
		public string Text
		{
			get
			{
				return this.m_sText;
			}
			set
			{
				this.m_sText = value;
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x060000A9 RID: 169 RVA: 0x00005380 File Offset: 0x00004380
		// (set) Token: 0x060000AA RID: 170 RVA: 0x00005398 File Offset: 0x00004398
		[XmlIgnore]
		public SearchDirection Direction
		{
			get
			{
				return this.m_SearchDirection;
			}
			set
			{
				this.m_SearchDirection = value;
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x060000AB RID: 171 RVA: 0x000053A4 File Offset: 0x000043A4
		// (set) Token: 0x060000AC RID: 172 RVA: 0x000053BC File Offset: 0x000043BC
		[XmlAttribute]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public int UDirection
		{
			get
			{
				return (int)this.m_SearchDirection;
			}
			set
			{
				this.m_SearchDirection = (SearchDirection)value;
			}
		}

		// Token: 0x04000051 RID: 81
		private string m_sText = null;

		// Token: 0x04000052 RID: 82
		private SearchDirection m_SearchDirection = SearchDirection.Forward;
	}
}
