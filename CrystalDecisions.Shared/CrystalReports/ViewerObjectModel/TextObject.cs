using System;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.ViewerObjectModel
{
	// Token: 0x020001C7 RID: 455
	internal class TextObject : ReportObject
	{
		// Token: 0x0600098E RID: 2446 RVA: 0x00020DB5 File Offset: 0x0001FDB5
		internal TextObject()
		{
		}

		// Token: 0x17000281 RID: 641
		// (get) Token: 0x0600098F RID: 2447 RVA: 0x00020DCC File Offset: 0x0001FDCC
		internal Paragraphs Paragraphs
		{
			get
			{
				return this.m_Paragraphs;
			}
		}

		// Token: 0x06000990 RID: 2448 RVA: 0x00020DE4 File Offset: 0x0001FDE4
		internal void addParagraph(Paragraph paragraph)
		{
			this.m_Paragraphs.Add(paragraph);
		}

		// Token: 0x06000991 RID: 2449 RVA: 0x00020DF4 File Offset: 0x0001FDF4
		internal Paragraph getLastParagraph()
		{
			return this.m_Paragraphs[this.m_Paragraphs.Count - 1];
		}

		// Token: 0x17000282 RID: 642
		// (get) Token: 0x06000992 RID: 2450 RVA: 0x00020E20 File Offset: 0x0001FE20
		internal override string ToolTip
		{
			get
			{
				string toolTip;
				if (this.m_ToolTip != null && this.m_ToolTip.Length > 0)
				{
					toolTip = this.m_ToolTip;
				}
				else
				{
					this.m_ToolTip = "";
					if (this.m_ShowDefaultTooltip)
					{
						this.m_ToolTip = SharedSys.GetString("IDS_TEXTOBJECT");
					}
					toolTip = this.m_ToolTip;
				}
				return toolTip;
			}
		}

		// Token: 0x040010AC RID: 4268
		private Paragraphs m_Paragraphs = new Paragraphs();
	}
}
