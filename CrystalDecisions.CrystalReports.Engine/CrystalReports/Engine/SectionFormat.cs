using System;
using System.Drawing;
using System.Security.Permissions;
using System.Web;
using CrystalDecisions.ReportAppServer.ReportDefModel;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x02000051 RID: 81
	[CLSCompliant(true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand)]
	[AspNetHostingPermission(SecurityAction.LinkDemand)]
	public class SectionFormat : EngineObjectBase
	{
		// Token: 0x06000301 RID: 769 RVA: 0x0000E93A File Offset: 0x0000D93A
		internal SectionFormat()
		{
		}

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x06000302 RID: 770 RVA: 0x0000E94C File Offset: 0x0000D94C
		private ISCRSectionFormat RasSectionFormat
		{
			get
			{
				return (ISCRSectionFormat)base.RasObject;
			}
		}

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x06000303 RID: 771 RVA: 0x0000E96C File Offset: 0x0000D96C
		// (set) Token: 0x06000304 RID: 772 RVA: 0x0000E984 File Offset: 0x0000D984
		internal ISCRSection RasSection
		{
			get
			{
				return this.m_RasSection;
			}
			set
			{
				if (this.m_RasSection == null)
				{
					this.m_RasSection = value;
				}
				else if (this.m_RasSection != value)
				{
					throw new NotSupportedException();
				}
			}
		}

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x06000305 RID: 773 RVA: 0x0000E9C4 File Offset: 0x0000D9C4
		// (set) Token: 0x06000306 RID: 774 RVA: 0x0000E9E8 File Offset: 0x0000D9E8
		public virtual Color BackgroundColor
		{
			get
			{
				return ColorTranslator.FromOle((int)this.RasSectionFormat.BackgroundColor);
			}
			set
			{
				ISCRSectionFormat iscrsectionFormat = this.RasSectionFormat.Clone(true);
				iscrsectionFormat.BackgroundColor = (uint)ColorTranslator.ToOle(value);
				this.Modify(iscrsectionFormat);
			}
		}

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x06000307 RID: 775 RVA: 0x0000EA18 File Offset: 0x0000DA18
		// (set) Token: 0x06000308 RID: 776 RVA: 0x0000EA38 File Offset: 0x0000DA38
		public virtual string CssClass
		{
			get
			{
				return this.RasSectionFormat.CssClass;
			}
			set
			{
				ISCRSectionFormat iscrsectionFormat = this.RasSectionFormat.Clone(true);
				iscrsectionFormat.CssClass = value;
				this.Modify(iscrsectionFormat);
			}
		}

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x06000309 RID: 777 RVA: 0x0000EA64 File Offset: 0x0000DA64
		// (set) Token: 0x0600030A RID: 778 RVA: 0x0000EA84 File Offset: 0x0000DA84
		public virtual bool EnableKeepTogether
		{
			get
			{
				return this.RasSectionFormat.EnableKeepTogether;
			}
			set
			{
				ISCRSectionFormat iscrsectionFormat = this.RasSectionFormat.Clone(true);
				iscrsectionFormat.EnableKeepTogether = value;
				this.Modify(iscrsectionFormat);
			}
		}

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x0600030B RID: 779 RVA: 0x0000EAB0 File Offset: 0x0000DAB0
		// (set) Token: 0x0600030C RID: 780 RVA: 0x0000EAD0 File Offset: 0x0000DAD0
		public virtual bool EnableNewPageAfter
		{
			get
			{
				return this.RasSectionFormat.EnableNewPageAfter;
			}
			set
			{
				ISCRSectionFormat iscrsectionFormat = this.RasSectionFormat.Clone(true);
				iscrsectionFormat.EnableNewPageAfter = value;
				this.Modify(iscrsectionFormat);
			}
		}

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x0600030D RID: 781 RVA: 0x0000EAFC File Offset: 0x0000DAFC
		// (set) Token: 0x0600030E RID: 782 RVA: 0x0000EB1C File Offset: 0x0000DB1C
		public virtual bool EnableNewPageBefore
		{
			get
			{
				return this.RasSectionFormat.EnableNewPageBefore;
			}
			set
			{
				ISCRSectionFormat iscrsectionFormat = this.RasSectionFormat.Clone(true);
				iscrsectionFormat.EnableNewPageBefore = value;
				this.Modify(iscrsectionFormat);
			}
		}

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x0600030F RID: 783 RVA: 0x0000EB48 File Offset: 0x0000DB48
		// (set) Token: 0x06000310 RID: 784 RVA: 0x0000EB68 File Offset: 0x0000DB68
		public virtual bool EnablePrintAtBottomOfPage
		{
			get
			{
				return this.RasSectionFormat.EnablePrintAtBottomOfPage;
			}
			set
			{
				ISCRSectionFormat iscrsectionFormat = this.RasSectionFormat.Clone(true);
				iscrsectionFormat.EnablePrintAtBottomOfPage = value;
				this.Modify(iscrsectionFormat);
			}
		}

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x06000311 RID: 785 RVA: 0x0000EB94 File Offset: 0x0000DB94
		// (set) Token: 0x06000312 RID: 786 RVA: 0x0000EBB4 File Offset: 0x0000DBB4
		public virtual bool EnableResetPageNumberAfter
		{
			get
			{
				return this.RasSectionFormat.EnableResetPageNumberAfter;
			}
			set
			{
				ISCRSectionFormat iscrsectionFormat = this.RasSectionFormat.Clone(true);
				iscrsectionFormat.EnableResetPageNumberAfter = value;
				this.Modify(iscrsectionFormat);
			}
		}

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x06000313 RID: 787 RVA: 0x0000EBE0 File Offset: 0x0000DBE0
		// (set) Token: 0x06000314 RID: 788 RVA: 0x0000EC00 File Offset: 0x0000DC00
		public virtual bool EnableSuppress
		{
			get
			{
				return this.RasSectionFormat.EnableSuppress;
			}
			set
			{
				ISCRSectionFormat iscrsectionFormat = this.RasSectionFormat.Clone(true);
				iscrsectionFormat.EnableSuppress = value;
				this.Modify(iscrsectionFormat);
			}
		}

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x06000315 RID: 789 RVA: 0x0000EC2C File Offset: 0x0000DC2C
		// (set) Token: 0x06000316 RID: 790 RVA: 0x0000EC4C File Offset: 0x0000DC4C
		public virtual bool EnableSuppressIfBlank
		{
			get
			{
				return this.RasSectionFormat.EnableSuppressIfBlank;
			}
			set
			{
				ISCRSectionFormat iscrsectionFormat = this.RasSectionFormat.Clone(true);
				iscrsectionFormat.EnableSuppressIfBlank = value;
				this.Modify(iscrsectionFormat);
			}
		}

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x06000317 RID: 791 RVA: 0x0000EC78 File Offset: 0x0000DC78
		// (set) Token: 0x06000318 RID: 792 RVA: 0x0000EC98 File Offset: 0x0000DC98
		public virtual bool EnableUnderlaySection
		{
			get
			{
				return this.RasSectionFormat.EnableUnderlaySection;
			}
			set
			{
				ISCRSectionFormat iscrsectionFormat = this.RasSectionFormat.Clone(true);
				iscrsectionFormat.EnableUnderlaySection = value;
				this.Modify(iscrsectionFormat);
			}
		}

		// Token: 0x06000319 RID: 793 RVA: 0x0000ECC4 File Offset: 0x0000DCC4
		private void Modify(ISCRSectionFormat newObject)
		{
			object rasObject = base.RasObject;
			base.RasDocument.ReportDefController.ReportSectionController.SetProperty((Section)this.RasSection, 1, newObject);
			base.RasObject = this.RasSection.Format;
			base.EngineObjectFactory.UpdateEngineObject(base.GetType(), rasObject, base.RasObject);
		}

		// Token: 0x040000E1 RID: 225
		private ISCRSection m_RasSection = null;
	}
}
