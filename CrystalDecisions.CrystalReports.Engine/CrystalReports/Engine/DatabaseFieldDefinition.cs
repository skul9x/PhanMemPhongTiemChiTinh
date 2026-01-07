using System;
using System.Security.Permissions;
using System.Web;
using CrystalDecisions.ReportAppServer.DataDefModel;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x02000016 RID: 22
	[CLSCompliant(true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand)]
	public class DatabaseFieldDefinition : FieldDefinition
	{
		// Token: 0x0600009D RID: 157 RVA: 0x000037E2 File Offset: 0x000027E2
		internal DatabaseFieldDefinition()
		{
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x0600009E RID: 158 RVA: 0x000037F0 File Offset: 0x000027F0
		public virtual string TableName
		{
			get
			{
				ISCRDBField iscrdbfield = (ISCRDBField)this.RasField;
				return iscrdbfield.TableAlias;
			}
		}
	}
}
