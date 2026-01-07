using System;
using System.Security.Permissions;
using System.Web;
using CrystalDecisions.CrystalReports.Engine.Migration;
using CrystalDecisions.ReportAppServer.ReportDefModel;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x02000003 RID: 3
	[CLSCompliant(true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand)]
	public class Area : EngineObjectBase
	{
		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600000B RID: 11 RVA: 0x000021C4 File Offset: 0x000011C4
		public virtual AreaFormat AreaFormat
		{
			get
			{
				AreaFormat areaFormat = (AreaFormat)base.EngineObjectFactory.GetEngineObject(typeof(AreaFormat), this.RasArea.Format);
				areaFormat.RasArea = this.RasArea;
				return areaFormat;
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600000C RID: 12 RVA: 0x0000220C File Offset: 0x0000120C
		public virtual AreaSectionKind Kind
		{
			get
			{
				return AreaConverter.EROMAreaSectionKindToDNETAreaSectionKind(this.RasArea.Kind);
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600000D RID: 13 RVA: 0x00002230 File Offset: 0x00001230
		public virtual string Name
		{
			get
			{
				return this.RasArea.Name;
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600000E RID: 14 RVA: 0x00002250 File Offset: 0x00001250
		public virtual Sections Sections
		{
			get
			{
				Sections sections = this.RasArea.Sections;
				return (Sections)base.EngineObjectFactory.GetEngineObject(typeof(Sections), sections);
			}
		}

		// Token: 0x0600000F RID: 15 RVA: 0x0000228B File Offset: 0x0000128B
		internal Area()
		{
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000010 RID: 16 RVA: 0x00002298 File Offset: 0x00001298
		protected ISCRArea RasArea
		{
			get
			{
				return (ISCRArea)base.RasObject;
			}
		}
	}
}
