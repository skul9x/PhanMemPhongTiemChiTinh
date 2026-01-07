using System;
using System.Security.Permissions;
using System.Web;
using CrystalDecisions.ReportAppServer.DataDefModel;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x02000017 RID: 23
	[CLSCompliant(true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand)]
	[AspNetHostingPermission(SecurityAction.LinkDemand)]
	public abstract class FieldDefinitions : SCRCollection
	{
		// Token: 0x17000053 RID: 83
		// (get) Token: 0x0600009F RID: 159 RVA: 0x00003814 File Offset: 0x00002814
		public override int Count
		{
			get
			{
				return this.RasFields.Count;
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x060000A0 RID: 160 RVA: 0x00003834 File Offset: 0x00002834
		protected virtual ISCRFields RasFields
		{
			get
			{
				return (ISCRFields)base.RasObject;
			}
		}
	}
}
