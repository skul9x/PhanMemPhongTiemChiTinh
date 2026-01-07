using System;
using System.Collections;
using System.Security.Permissions;
using System.Web;
using CrystalDecisions.ReportAppServer.ReportDefModel;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x02000052 RID: 82
	[CLSCompliant(true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand)]
	[AspNetHostingPermission(SecurityAction.Demand)]
	public class Sections : SCRCollection, ICollection, IEnumerable, IEnumerator
	{
		// Token: 0x17000153 RID: 339
		// (get) Token: 0x0600031A RID: 794 RVA: 0x0000ED28 File Offset: 0x0000DD28
		public override int Count
		{
			get
			{
				return this.RasSections.Count;
			}
		}

		// Token: 0x0600031B RID: 795 RVA: 0x0000ED48 File Offset: 0x0000DD48
		protected override object GetElementEngineObject(object section)
		{
			if (section is Section)
			{
				return (Section)base.EngineObjectFactory.GetEngineObject(typeof(Section), (Section)section);
			}
			throw new ArgumentException();
		}

		// Token: 0x17000154 RID: 340
		public virtual Section this[string sectionName]
		{
			get
			{
				return (Section)this.GetElementEngineObject(this.RasSections[sectionName]);
			}
		}

		// Token: 0x17000155 RID: 341
		public virtual Section this[int index]
		{
			get
			{
				return (Section)this.GetElementEngineObject(this.RasSections[index]);
			}
		}

		// Token: 0x0600031E RID: 798 RVA: 0x0000EDEE File Offset: 0x0000DDEE
		internal Sections()
		{
		}

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x0600031F RID: 799 RVA: 0x0000EDFC File Offset: 0x0000DDFC
		protected Sections RasSections
		{
			get
			{
				return (Sections)base.RasObject;
			}
		}
	}
}
