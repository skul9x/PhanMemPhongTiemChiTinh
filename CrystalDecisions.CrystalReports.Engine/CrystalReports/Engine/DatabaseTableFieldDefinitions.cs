using System;
using System.Security.Permissions;
using System.Web;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x02000019 RID: 25
	[AspNetHostingPermission(SecurityAction.LinkDemand)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand)]
	public class DatabaseTableFieldDefinitions : DatabaseFieldDefinitions
	{
		// Token: 0x060000A7 RID: 167 RVA: 0x000038E1 File Offset: 0x000028E1
		internal DatabaseTableFieldDefinitions()
		{
		}

		// Token: 0x17000057 RID: 87
		public override DatabaseFieldDefinition this[string name]
		{
			get
			{
				return this[this.RasFields.Find(name, 0, 1024)];
			}
		}

		// Token: 0x17000058 RID: 88
		public override DatabaseFieldDefinition this[int index]
		{
			get
			{
				return (DatabaseFieldDefinition)this.GetElementEngineObject(this.RasFields[index]);
			}
		}
	}
}
