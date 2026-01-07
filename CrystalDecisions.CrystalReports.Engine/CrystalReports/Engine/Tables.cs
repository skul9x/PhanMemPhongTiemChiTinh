using System;
using System.Collections;
using System.Security.Permissions;
using System.Web;
using CrystalDecisions.ReportAppServer.DataDefModel;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x02000061 RID: 97
	[CLSCompliant(true)]
	[AspNetHostingPermission(SecurityAction.Demand)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand)]
	public class Tables : SCRCollection, ICollection, IEnumerable, IEnumerator
	{
		// Token: 0x06000391 RID: 913 RVA: 0x00010C35 File Offset: 0x0000FC35
		internal Tables()
		{
		}

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x06000392 RID: 914 RVA: 0x00010C40 File Offset: 0x0000FC40
		protected ISCRTables RasTables
		{
			get
			{
				return (ISCRTables)base.RasObject;
			}
		}

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x06000393 RID: 915 RVA: 0x00010C60 File Offset: 0x0000FC60
		public override int Count
		{
			get
			{
				return this.RasTables.Count;
			}
		}

		// Token: 0x06000394 RID: 916 RVA: 0x00010C80 File Offset: 0x0000FC80
		protected override object GetElementEngineObject(object rasObject)
		{
			if (rasObject is ISCRTable)
			{
				return base.EngineObjectFactory.GetEngineObject(typeof(Table), rasObject);
			}
			throw new ArgumentException();
		}

		// Token: 0x17000189 RID: 393
		public virtual Table this[string tableName]
		{
			get
			{
				int num = this.RasTables.FindByAlias(tableName);
				return (Table)this.GetElementEngineObject(this.RasTables[num]);
			}
		}

		// Token: 0x1700018A RID: 394
		public virtual Table this[int index]
		{
			get
			{
				return (Table)this.GetElementEngineObject(this.RasTables[index]);
			}
		}
	}
}
