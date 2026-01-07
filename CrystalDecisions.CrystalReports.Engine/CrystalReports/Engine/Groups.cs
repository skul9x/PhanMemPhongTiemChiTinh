using System;
using System.Collections;
using System.Security.Permissions;
using System.Web;
using CrystalDecisions.ReportAppServer.DataDefModel;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x02000035 RID: 53
	[CLSCompliant(true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand)]
	public class Groups : SCRCollection, ICollection, IEnumerable, IEnumerator
	{
		// Token: 0x06000192 RID: 402 RVA: 0x00006F5A File Offset: 0x00005F5A
		internal Groups()
		{
		}

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x06000193 RID: 403 RVA: 0x00006F68 File Offset: 0x00005F68
		public override int Count
		{
			get
			{
				return this.RasGroups.Count;
			}
		}

		// Token: 0x06000194 RID: 404 RVA: 0x00006F88 File Offset: 0x00005F88
		protected override object GetElementEngineObject(object rasObject)
		{
			if (rasObject is ISCRGroup)
			{
				return base.EngineObjectFactory.GetEngineObject(typeof(Group), rasObject);
			}
			throw new ArgumentException();
		}

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x06000195 RID: 405 RVA: 0x00006FC8 File Offset: 0x00005FC8
		private ISCRGroups RasGroups
		{
			get
			{
				return (ISCRGroups)base.RasObject;
			}
		}

		// Token: 0x170000BF RID: 191
		public virtual Group this[int index]
		{
			get
			{
				return (Group)this.GetElementEngineObject(this.RasGroups[index]);
			}
		}
	}
}
