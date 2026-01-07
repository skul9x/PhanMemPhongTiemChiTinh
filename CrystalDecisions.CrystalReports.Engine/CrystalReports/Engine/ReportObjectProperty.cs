using System;
using System.Security.Permissions;
using System.Web;
using CrystalDecisions.ReportAppServer.ReportDefModel;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x0200000A RID: 10
	[CLSCompliant(true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand)]
	public abstract class ReportObjectProperty : EngineObjectBase
	{
		// Token: 0x1700002A RID: 42
		// (get) Token: 0x0600004F RID: 79 RVA: 0x00002BA4 File Offset: 0x00001BA4
		// (set) Token: 0x06000050 RID: 80 RVA: 0x00002BBC File Offset: 0x00001BBC
		internal ISCRReportObject RasReportObject
		{
			get
			{
				return this.m_RasReportObject;
			}
			set
			{
				if (this.m_RasReportObject == null)
				{
					this.m_RasReportObject = value;
				}
				else if (this.m_RasReportObject != value)
				{
					throw new NotSupportedException();
				}
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x06000051 RID: 81
		protected abstract object RasProperty { get; }

		// Token: 0x06000052 RID: 82 RVA: 0x00002BFC File Offset: 0x00001BFC
		protected virtual void Modify(ISCRReportObject newObject)
		{
			object rasObject = base.RasObject;
			base.RasDocument.ReportDefController.ReportObjectController.Modify(this.RasReportObject, newObject);
			base.RasObject = this.RasProperty;
			base.EngineObjectFactory.UpdateEngineObject(base.GetType(), rasObject, base.RasObject);
		}

		// Token: 0x04000008 RID: 8
		private ISCRReportObject m_RasReportObject;
	}
}
