using System;
using System.Drawing;
using System.Security.Permissions;
using System.Web;
using CrystalDecisions.CrystalReports.Engine.Migration;
using CrystalDecisions.ReportAppServer.ReportDefModel;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x0200002A RID: 42
	[AspNetHostingPermission(SecurityAction.InheritanceDemand)]
	[AspNetHostingPermission(SecurityAction.LinkDemand)]
	public class TextObject : ReportObject
	{
		// Token: 0x0600012E RID: 302 RVA: 0x0000566F File Offset: 0x0000466F
		internal TextObject()
		{
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x0600012F RID: 303 RVA: 0x00005684 File Offset: 0x00004684
		private ISCRTextObject RasTextObject
		{
			get
			{
				return (ISCRTextObject)base.RasObject;
			}
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x06000130 RID: 304 RVA: 0x000056A4 File Offset: 0x000046A4
		// (set) Token: 0x06000131 RID: 305 RVA: 0x000056CC File Offset: 0x000046CC
		public virtual Color Color
		{
			get
			{
				return ColorTranslator.FromOle((int)this.RasTextObject.FontColor.Color);
			}
			set
			{
				ISCRTextObject iscrtextObject = (ISCRTextObject)this.RasTextObject.Clone(true);
				iscrtextObject.FontColor.Color = (uint)ColorTranslator.ToOle(value);
				base.RasDocument.ReportDefController.ReportObjectController.Modify(this.RasTextObject, iscrtextObject);
			}
		}

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x06000132 RID: 306 RVA: 0x0000571C File Offset: 0x0000471C
		public virtual Font Font
		{
			get
			{
				if (this.m_Font == null)
				{
					this.m_Font = FormatConverter.EROMFontToDNETFont(this.RasTextObject.FontColor.Font);
				}
				return this.m_Font;
			}
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x06000133 RID: 307 RVA: 0x00005764 File Offset: 0x00004764
		// (set) Token: 0x06000134 RID: 308 RVA: 0x00005784 File Offset: 0x00004784
		public virtual string Text
		{
			get
			{
				return this.RasTextObject.Text;
			}
			set
			{
				ISCRTextObject iscrtextObject = (ISCRTextObject)this.RasTextObject.Clone(true);
				Paragraphs paragraphs = iscrtextObject.Paragraphs;
				Paragraph paragraph;
				ParagraphTextElement paragraphTextElement;
				if (paragraphs.Count > 0)
				{
					paragraph = paragraphs[0];
					if (paragraph.ParagraphElements.Count > 0)
					{
						paragraphTextElement = (ParagraphTextElement)paragraph.ParagraphElements[0];
						paragraph.ParagraphElements.RemoveAll();
					}
					else
					{
						paragraphTextElement = new ParagraphTextElementClass();
						paragraph.ParagraphElements.Add(paragraphTextElement);
					}
				}
				else
				{
					paragraph = new ParagraphClass();
					paragraphTextElement = new ParagraphTextElementClass();
				}
				paragraphs.RemoveAll();
				paragraphs.Add(paragraph);
				paragraph.ParagraphElements.Add(paragraphTextElement);
				paragraphTextElement.Text = value;
				base.RasDocument.ReportDefController.ReportObjectController.Modify(this.RasTextObject, iscrtextObject);
			}
		}

		// Token: 0x06000135 RID: 309 RVA: 0x00005868 File Offset: 0x00004868
		public virtual void ApplyFont(Font font)
		{
			ISCRTextObject iscrtextObject = (ISCRTextObject)this.RasTextObject.Clone(true);
			iscrtextObject.FontColor.Font = FormatConverter.DNETFontToEROMFont(font);
			base.RasDocument.ReportDefController.ReportObjectController.Modify(this.RasTextObject, iscrtextObject);
			this.m_Font = font;
		}

		// Token: 0x04000043 RID: 67
		private Font m_Font = null;
	}
}
