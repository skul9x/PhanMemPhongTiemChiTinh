using System;
using System.Collections;
using System.Security.Permissions;
using System.Web;
using CrystalDecisions.CrystalReports.Engine.Migration;
using CrystalDecisions.ReportAppServer.DataDefModel;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x02000054 RID: 84
	[CLSCompliant(true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand)]
	[AspNetHostingPermission(SecurityAction.LinkDemand)]
	public class SortFields : SCRCollection, ICollection, IEnumerable, IEnumerator
	{
		// Token: 0x06000328 RID: 808 RVA: 0x0000F0B9 File Offset: 0x0000E0B9
		internal SortFields()
		{
		}

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x06000329 RID: 809 RVA: 0x0000F0C4 File Offset: 0x0000E0C4
		public override int Count
		{
			get
			{
				return this.RasSorts.Count;
			}
		}

		// Token: 0x0600032A RID: 810 RVA: 0x0000F0E4 File Offset: 0x0000E0E4
		protected override object GetElementEngineObject(object rasObject)
		{
			if (rasObject is ISCRSort)
			{
				return base.EngineObjectFactory.GetEngineObject(TypeConverter.EROMSortToDNETSortField((ISCRSort)rasObject), rasObject);
			}
			throw new ArgumentException();
		}

		// Token: 0x1700015C RID: 348
		// (get) Token: 0x0600032B RID: 811 RVA: 0x0000F124 File Offset: 0x0000E124
		private ISCRSorts RasSorts
		{
			get
			{
				return (ISCRSorts)base.RasObject;
			}
		}

		// Token: 0x1700015D RID: 349
		public virtual SortField this[int index]
		{
			get
			{
				return (SortField)this.GetElementEngineObject(this.RasSorts[index]);
			}
		}
	}
}
