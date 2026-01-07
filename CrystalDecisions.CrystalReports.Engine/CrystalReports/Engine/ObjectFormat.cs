using System;
using System.Security.Permissions;
using System.Web;
using CrystalDecisions.CrystalReports.Engine.Migration;
using CrystalDecisions.ReportAppServer.ReportDefModel;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x0200003F RID: 63
	[CLSCompliant(true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand)]
	public class ObjectFormat : ReportObjectProperty
	{
		// Token: 0x170000CD RID: 205
		// (get) Token: 0x060001C7 RID: 455 RVA: 0x000080D8 File Offset: 0x000070D8
		protected override object RasProperty
		{
			get
			{
				return base.RasReportObject.Format;
			}
		}

		// Token: 0x060001C8 RID: 456 RVA: 0x000080F5 File Offset: 0x000070F5
		internal ObjectFormat()
		{
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x060001C9 RID: 457 RVA: 0x00008100 File Offset: 0x00007100
		private ISCRObjectFormat RasObjectFormat
		{
			get
			{
				return (ISCRObjectFormat)base.RasObject;
			}
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x060001CA RID: 458 RVA: 0x00008120 File Offset: 0x00007120
		// (set) Token: 0x060001CB RID: 459 RVA: 0x00008140 File Offset: 0x00007140
		public virtual string CssClass
		{
			get
			{
				return this.RasObjectFormat.CssClass;
			}
			set
			{
				ISCRReportObject iscrreportObject = base.RasReportObject.Clone(true);
				iscrreportObject.Format.CssClass = value;
				this.Modify(iscrreportObject);
			}
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x060001CC RID: 460 RVA: 0x00008170 File Offset: 0x00007170
		// (set) Token: 0x060001CD RID: 461 RVA: 0x00008190 File Offset: 0x00007190
		public virtual bool EnableCanGrow
		{
			get
			{
				return this.RasObjectFormat.EnableCanGrow;
			}
			set
			{
				ISCRReportObject iscrreportObject = base.RasReportObject.Clone(true);
				iscrreportObject.Format.EnableCanGrow = value;
				this.Modify(iscrreportObject);
			}
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x060001CE RID: 462 RVA: 0x000081C0 File Offset: 0x000071C0
		// (set) Token: 0x060001CF RID: 463 RVA: 0x000081E0 File Offset: 0x000071E0
		public virtual bool EnableCloseAtPageBreak
		{
			get
			{
				return this.RasObjectFormat.EnableCloseAtPageBreak;
			}
			set
			{
				ISCRReportObject iscrreportObject = base.RasReportObject.Clone(true);
				iscrreportObject.Format.EnableCloseAtPageBreak = value;
				this.Modify(iscrreportObject);
			}
		}

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x060001D0 RID: 464 RVA: 0x00008210 File Offset: 0x00007210
		// (set) Token: 0x060001D1 RID: 465 RVA: 0x00008230 File Offset: 0x00007230
		public virtual bool EnableKeepTogether
		{
			get
			{
				return this.RasObjectFormat.EnableKeepTogether;
			}
			set
			{
				ISCRReportObject iscrreportObject = base.RasReportObject.Clone(true);
				iscrreportObject.Format.EnableKeepTogether = value;
				this.Modify(iscrreportObject);
			}
		}

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x060001D2 RID: 466 RVA: 0x00008260 File Offset: 0x00007260
		// (set) Token: 0x060001D3 RID: 467 RVA: 0x00008280 File Offset: 0x00007280
		public virtual bool EnableSuppress
		{
			get
			{
				return this.RasObjectFormat.EnableSuppress;
			}
			set
			{
				ISCRReportObject iscrreportObject = base.RasReportObject.Clone(true);
				iscrreportObject.Format.EnableSuppress = value;
				this.Modify(iscrreportObject);
			}
		}

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x060001D4 RID: 468 RVA: 0x000082B0 File Offset: 0x000072B0
		// (set) Token: 0x060001D5 RID: 469 RVA: 0x000082D4 File Offset: 0x000072D4
		public virtual Alignment HorizontalAlignment
		{
			get
			{
				return FormatConverter.EROMAlignmentToDNETAlignment(this.RasObjectFormat.HorizontalAlignment);
			}
			set
			{
				ISCRReportObject iscrreportObject = base.RasReportObject.Clone(true);
				iscrreportObject.Format.HorizontalAlignment = FormatConverter.DNETAlignmentToEROMAlignment(value);
				if (iscrreportObject is ISCRTextObject)
				{
					ISCRTextObject iscrtextObject = (ISCRTextObject)iscrreportObject;
					Paragraphs paragraphs = iscrtextObject.Paragraphs;
					for (int i = 0; i < paragraphs.Count; i++)
					{
						Paragraph paragraph = paragraphs[i];
						paragraph.Alignment = FormatConverter.DNETAlignmentToEROMAlignment(value);
					}
				}
				this.Modify(iscrreportObject);
			}
		}
	}
}
