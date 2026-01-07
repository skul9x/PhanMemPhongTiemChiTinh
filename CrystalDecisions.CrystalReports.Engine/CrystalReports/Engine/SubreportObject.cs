using System;
using System.Security.Permissions;
using System.Web;
using CrystalDecisions.ReportAppServer.ReportDefModel;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x02000059 RID: 89
	[AspNetHostingPermission(SecurityAction.LinkDemand)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand)]
	public class SubreportObject : ReportObject
	{
		// Token: 0x0600033B RID: 827 RVA: 0x0000F35C File Offset: 0x0000E35C
		internal SubreportObject()
		{
		}

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x0600033C RID: 828 RVA: 0x0000F368 File Offset: 0x0000E368
		private ISCRSubreportObject RasSubreportObject
		{
			get
			{
				return (ISCRSubreportObject)base.RasObject;
			}
		}

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x0600033D RID: 829 RVA: 0x0000F388 File Offset: 0x0000E388
		// (set) Token: 0x0600033E RID: 830 RVA: 0x0000F3A8 File Offset: 0x0000E3A8
		public virtual bool EnableOnDemand
		{
			get
			{
				return this.RasSubreportObject.EnableOnDemand;
			}
			set
			{
				ISCRSubreportObject iscrsubreportObject = (ISCRSubreportObject)this.RasSubreportObject.Clone(true);
				iscrsubreportObject.EnableOnDemand = value;
				base.RasDocument.ReportDefController.ReportObjectController.Modify(this.RasSubreportObject, iscrsubreportObject);
			}
		}

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x0600033F RID: 831 RVA: 0x0000F3F0 File Offset: 0x0000E3F0
		public virtual string SubreportName
		{
			get
			{
				return this.RasSubreportObject.SubreportName;
			}
		}

		// Token: 0x06000340 RID: 832 RVA: 0x0000F410 File Offset: 0x0000E410
		public virtual ReportDocument OpenSubreport(string subReportName)
		{
			return base.EngineObjectFactory.ReportDocument.OpenSubreport(subReportName);
		}
	}
}
