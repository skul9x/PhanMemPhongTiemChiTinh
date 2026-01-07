using System;
using System.Security.Permissions;
using System.Web;
using CrystalDecisions.ReportAppServer.DataDefModel;
using CrystalDecisions.ReportAppServer.ReportDefModel;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x02000009 RID: 9
	[AspNetHostingPermission(SecurityAction.InheritanceDemand)]
	[AspNetHostingPermission(SecurityAction.LinkDemand)]
	public class BlobFieldObject : ReportObject
	{
		// Token: 0x0600004C RID: 76 RVA: 0x00002B18 File Offset: 0x00001B18
		internal BlobFieldObject()
		{
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x0600004D RID: 77 RVA: 0x00002B24 File Offset: 0x00001B24
		private ISCRBlobFieldObject RasBlobFieldObject
		{
			get
			{
				return (ISCRBlobFieldObject)base.RasObject;
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x0600004E RID: 78 RVA: 0x00002B44 File Offset: 0x00001B44
		public virtual DatabaseFieldDefinition DataSource
		{
			get
			{
				ISCRField iscrfield = base.RasDocument.DataDefController.FindFieldByFormulaForm(this.RasBlobFieldObject.DataSourceName);
				if (iscrfield is ISCRDBField)
				{
					return (DatabaseFieldDefinition)base.EngineObjectFactory.GetEngineObject(typeof(DatabaseFieldDefinition), iscrfield);
				}
				throw new NotSupportedException();
			}
		}
	}
}
