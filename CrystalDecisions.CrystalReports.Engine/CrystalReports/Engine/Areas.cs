using System;
using System.Collections;
using System.Security.Permissions;
using System.Web;
using CrystalDecisions.ReportAppServer.ReportDefModel;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x02000007 RID: 7
	[CLSCompliant(true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand)]
	public class Areas : SCRCollection, ICollection, IEnumerable, IEnumerator
	{
		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000038 RID: 56 RVA: 0x000027AC File Offset: 0x000017AC
		public override int Count
		{
			get
			{
				return this.RasAreas.Count;
			}
		}

		// Token: 0x06000039 RID: 57 RVA: 0x000027CC File Offset: 0x000017CC
		protected override object GetElementEngineObject(object area)
		{
			if (area is ISCRArea)
			{
				return (Area)base.EngineObjectFactory.GetEngineObject(typeof(Area), area);
			}
			throw new ArgumentException();
		}

		// Token: 0x1700001C RID: 28
		public virtual Area this[string areaName]
		{
			get
			{
				return (Area)this.GetElementEngineObject(this.RasAreas[areaName]);
			}
		}

		// Token: 0x1700001D RID: 29
		public virtual Area this[int index]
		{
			get
			{
				return (Area)this.GetElementEngineObject(this.RasAreas[index]);
			}
		}

		// Token: 0x0600003C RID: 60 RVA: 0x0000286E File Offset: 0x0000186E
		internal Areas()
		{
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x0600003D RID: 61 RVA: 0x0000287C File Offset: 0x0000187C
		protected ISCRAreas RasAreas
		{
			get
			{
				return (ISCRAreas)base.RasObject;
			}
		}
	}
}
