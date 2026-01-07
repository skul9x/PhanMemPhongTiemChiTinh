using System;
using System.Security.Permissions;
using System.Web;
using CrystalDecisions.ReportAppServer.DataDefModel;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x02000014 RID: 20
	[CLSCompliant(true)]
	[AspNetHostingPermission(SecurityAction.Demand)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand)]
	public class Database : EngineObjectBase
	{
		// Token: 0x06000091 RID: 145 RVA: 0x00003658 File Offset: 0x00002658
		internal Database()
		{
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000092 RID: 146 RVA: 0x00003664 File Offset: 0x00002664
		protected ISCRDatabase RasDatabase
		{
			get
			{
				return (ISCRDatabase)base.RasObject;
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x06000093 RID: 147 RVA: 0x00003684 File Offset: 0x00002684
		public virtual TableLinks Links
		{
			get
			{
				ISCRTableLinks tableLinks = this.RasDatabase.TableLinks;
				return (TableLinks)base.EngineObjectFactory.GetEngineObject(typeof(TableLinks), tableLinks);
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000094 RID: 148 RVA: 0x000036C0 File Offset: 0x000026C0
		public virtual Tables Tables
		{
			get
			{
				ISCRTables tables = this.RasDatabase.Tables;
				return (Tables)base.EngineObjectFactory.GetEngineObject(typeof(Tables), tables);
			}
		}
	}
}
