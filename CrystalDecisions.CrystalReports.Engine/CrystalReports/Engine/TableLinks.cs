using System;
using System.Collections;
using System.Security.Permissions;
using System.Web;
using CrystalDecisions.ReportAppServer.DataDefModel;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x02000060 RID: 96
	[CLSCompliant(true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand)]
	[AspNetHostingPermission(SecurityAction.LinkDemand)]
	public class TableLinks : SCRCollection, ICollection, IEnumerable, IEnumerator
	{
		// Token: 0x0600038C RID: 908 RVA: 0x00010B7E File Offset: 0x0000FB7E
		internal TableLinks()
		{
		}

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x0600038D RID: 909 RVA: 0x00010B8C File Offset: 0x0000FB8C
		protected ISCRTableLinks RasTableLinks
		{
			get
			{
				return (ISCRTableLinks)base.RasObject;
			}
		}

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x0600038E RID: 910 RVA: 0x00010BAC File Offset: 0x0000FBAC
		public override int Count
		{
			get
			{
				return this.RasTableLinks.Count;
			}
		}

		// Token: 0x0600038F RID: 911 RVA: 0x00010BCC File Offset: 0x0000FBCC
		protected override object GetElementEngineObject(object rasObject)
		{
			if (rasObject is ISCRTableLink)
			{
				return base.EngineObjectFactory.GetEngineObject(typeof(TableLink), rasObject);
			}
			throw new ArgumentException();
		}

		// Token: 0x17000186 RID: 390
		public virtual TableLink this[int index]
		{
			get
			{
				return (TableLink)this.GetElementEngineObject(this.RasTableLinks[index]);
			}
		}
	}
}
