using System;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.ViewerObjectModel
{
	// Token: 0x020001BF RID: 447
	public class TextObjectInstance : ReportObjectInstance
	{
		// Token: 0x17000262 RID: 610
		// (get) Token: 0x0600094F RID: 2383 RVA: 0x000203A0 File Offset: 0x0001F3A0
		// (set) Token: 0x06000950 RID: 2384 RVA: 0x000203B8 File Offset: 0x0001F3B8
		public bool UsingTabUnits
		{
			get
			{
				return this.m_usingTabUnits;
			}
			set
			{
				this.m_usingTabUnits = value;
			}
		}

		// Token: 0x06000951 RID: 2385 RVA: 0x000203C2 File Offset: 0x0001F3C2
		public TextObjectInstance()
		{
			this.m_Kind = ReportObjectInstanceKind.TextObjectInstance;
		}

		// Token: 0x06000952 RID: 2386 RVA: 0x000203FC File Offset: 0x0001F3FC
		public TextObjectInstance(string text)
		{
			this.m_Kind = ReportObjectInstanceKind.TextObjectInstance;
			this.m_StartLineN = 1;
			this.m_EndLineN = 1;
			base.Adornment = new Adornment();
			base.ObjectFormat = new ObjectFormat();
			base.ObjectFormat.Visible = true;
			Paragraphs paragraphs = this.Paragraphs;
			Paragraph paragraph = new Paragraph();
			paragraphs.Add(paragraph);
			TextLines textLines = paragraph.TextLines;
			TextLine textLine = new TextLine();
			textLines.Add(textLine);
			ParagraphElements paragraphElements = textLine.ParagraphElements;
			TextElement textElement = new TextElement();
			textElement.FontColor = new FontColor();
			paragraphElements.Add(textElement);
			textElement.Text = text;
		}

		// Token: 0x17000263 RID: 611
		// (get) Token: 0x06000953 RID: 2387 RVA: 0x000204CC File Offset: 0x0001F4CC
		public Paragraphs Paragraphs
		{
			get
			{
				Paragraphs paragraphs;
				if (this.m_Paragraphs.Count == 0 && this.m_ReportObject is TextObject && ((TextObject)this.m_ReportObject).Paragraphs.Count > 0)
				{
					paragraphs = ((TextObject)this.m_ReportObject).Paragraphs;
				}
				else
				{
					paragraphs = this.m_Paragraphs;
				}
				return paragraphs;
			}
		}

		// Token: 0x17000264 RID: 612
		// (get) Token: 0x06000954 RID: 2388 RVA: 0x00020534 File Offset: 0x0001F534
		// (set) Token: 0x06000955 RID: 2389 RVA: 0x0002054C File Offset: 0x0001F54C
		public short StartLineN
		{
			get
			{
				return this.m_StartLineN;
			}
			set
			{
				this.m_StartLineN = value;
			}
		}

		// Token: 0x17000265 RID: 613
		// (get) Token: 0x06000956 RID: 2390 RVA: 0x00020558 File Offset: 0x0001F558
		// (set) Token: 0x06000957 RID: 2391 RVA: 0x00020570 File Offset: 0x0001F570
		public short EndLineN
		{
			get
			{
				return this.m_EndLineN;
			}
			set
			{
				this.m_EndLineN = value;
			}
		}

		// Token: 0x17000266 RID: 614
		// (get) Token: 0x06000958 RID: 2392 RVA: 0x0002057C File Offset: 0x0001F57C
		// (set) Token: 0x06000959 RID: 2393 RVA: 0x00020594 File Offset: 0x0001F594
		public int YStartOffset
		{
			get
			{
				return this.m_YStartOffset;
			}
			set
			{
				this.m_YStartOffset = value;
			}
		}

		// Token: 0x0600095A RID: 2394 RVA: 0x000205A0 File Offset: 0x0001F5A0
		public override bool findString(string searchString, ref int nInstancesToIgnore)
		{
			string objectText = this.getObjectText();
			return objectText != null && objectText.IndexOf(searchString) >= 0;
		}

		// Token: 0x0600095B RID: 2395 RVA: 0x000205D4 File Offset: 0x0001F5D4
		public override bool canBeCopied()
		{
			return true;
		}

		// Token: 0x0600095C RID: 2396 RVA: 0x000205E8 File Offset: 0x0001F5E8
		private string getParagraphText(ParagraphElements elements)
		{
			string text = string.Empty;
			int i = 0;
			int count = elements.Count;
			while (i < count)
			{
				ParagraphElement paragraphElement = elements[i];
				if (paragraphElement.Kind == ParagraphElementKind.TextElement)
				{
					text += ((TextElement)paragraphElement).Text;
				}
				else
				{
					text += "\t";
				}
				i++;
			}
			return text;
		}

		// Token: 0x0600095D RID: 2397 RVA: 0x0002065C File Offset: 0x0001F65C
		public override string getObjectText()
		{
			string text = string.Empty;
			Paragraphs paragraphs = this.Paragraphs;
			int i = 0;
			int count = paragraphs.Count;
			while (i < count)
			{
				Paragraph paragraph = paragraphs[i];
				TextLines textLines = paragraph.TextLines;
				int j = 0;
				int count2 = textLines.Count;
				while (j < count2)
				{
					TextLine textLine = textLines[j];
					if (textLine.TabUnits.Count != 0)
					{
						TabUnits tabUnits = textLine.TabUnits;
						int k = 0;
						int count3 = tabUnits.Count;
						while (k < count3)
						{
							text += this.getParagraphText(tabUnits[k].ParagraphElements);
							k++;
						}
					}
					else
					{
						text += this.getParagraphText(textLine.ParagraphElements);
					}
					if (j < count2 - 1)
					{
						text += "\r\n";
					}
					j++;
				}
				i++;
			}
			return text;
		}

		// Token: 0x0400108F RID: 4239
		protected short m_StartLineN = 0;

		// Token: 0x04001090 RID: 4240
		protected short m_EndLineN = 0;

		// Token: 0x04001091 RID: 4241
		protected int m_YStartOffset = 0;

		// Token: 0x04001092 RID: 4242
		protected bool m_usingTabUnits = false;

		// Token: 0x04001093 RID: 4243
		protected Paragraphs m_Paragraphs = new Paragraphs();
	}
}
