using System;
using System.Security.Permissions;
using System.Web;
using CrystalDecisions.ReportAppServer;
using CrystalDecisions.ReportAppServer.ReportDefModel;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x02000050 RID: 80
	[CLSCompliant(true)]
	[AspNetHostingPermission(SecurityAction.Demand)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand)]
	public class Section : EngineObjectBase
	{
		// Token: 0x060002F9 RID: 761 RVA: 0x0000E809 File Offset: 0x0000D809
		internal Section()
		{
		}

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x060002FA RID: 762 RVA: 0x0000E814 File Offset: 0x0000D814
		private Section RasSection
		{
			get
			{
				return (Section)base.RasObject;
			}
		}

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x060002FB RID: 763 RVA: 0x0000E834 File Offset: 0x0000D834
		// (set) Token: 0x060002FC RID: 764 RVA: 0x0000E851 File Offset: 0x0000D851
		public virtual int Height
		{
			get
			{
				return this.RasSection.Height;
			}
			set
			{
				base.RasDocument.ReportDefController.ReportSectionController.SetProperty(this.RasSection, 2, value);
			}
		}

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x060002FD RID: 765 RVA: 0x0000E878 File Offset: 0x0000D878
		public virtual AreaSectionKind Kind
		{
			get
			{
				CrAreaSectionKindEnum kind = this.RasSection.Kind;
				return ConvertDotNetToErom.EromAreaSectionKindEnumToDotNetAreaSectionKind(kind);
			}
		}

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x060002FE RID: 766 RVA: 0x0000E89C File Offset: 0x0000D89C
		public virtual string Name
		{
			get
			{
				return this.RasSection.Name;
			}
		}

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x060002FF RID: 767 RVA: 0x0000E8BC File Offset: 0x0000D8BC
		public virtual ReportObjects ReportObjects
		{
			get
			{
				return (ReportObjects)base.EngineObjectFactory.GetEngineObject(typeof(ReportObjects), this.RasSection.ReportObjects);
			}
		}

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x06000300 RID: 768 RVA: 0x0000E8F4 File Offset: 0x0000D8F4
		public virtual SectionFormat SectionFormat
		{
			get
			{
				SectionFormat sectionFormat = (SectionFormat)base.EngineObjectFactory.GetEngineObject(typeof(SectionFormat), this.RasSection.Format);
				sectionFormat.RasSection = this.RasSection;
				return sectionFormat;
			}
		}
	}
}
