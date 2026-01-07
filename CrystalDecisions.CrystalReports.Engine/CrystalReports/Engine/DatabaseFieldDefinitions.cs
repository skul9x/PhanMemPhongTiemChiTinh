using System;
using System.Collections;
using System.Security.Permissions;
using System.Web;
using CrystalDecisions.ReportAppServer.DataDefModel;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x02000018 RID: 24
	[CLSCompliant(true)]
	[AspNetHostingPermission(SecurityAction.Demand)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand)]
	public abstract class DatabaseFieldDefinitions : FieldDefinitions, ICollection, IEnumerable, IEnumerator
	{
		// Token: 0x060000A2 RID: 162 RVA: 0x0000385C File Offset: 0x0000285C
		protected override object GetElementEngineObject(object rasObject)
		{
			if (rasObject is ISCRDBField)
			{
				return (DatabaseFieldDefinition)base.EngineObjectFactory.GetEngineObject(typeof(DatabaseFieldDefinition), (ISCRDBField)rasObject);
			}
			throw new ArgumentException();
		}

		// Token: 0x17000055 RID: 85
		public abstract DatabaseFieldDefinition this[string fieldName]
		{
			get;
		}

		// Token: 0x17000056 RID: 86
		public abstract DatabaseFieldDefinition this[int index]
		{
			get;
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x000038A8 File Offset: 0x000028A8
		protected virtual ISCRField Search(string name)
		{
			int num = this.RasFields.Find(name, 0, 1024);
			return this.RasFields[num];
		}
	}
}
