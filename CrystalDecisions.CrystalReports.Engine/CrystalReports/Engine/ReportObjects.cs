using System;
using System.Collections;
using System.Security.Permissions;
using System.Web;
using CrystalDecisions.CrystalReports.Engine.Migration;
using CrystalDecisions.ReportAppServer.ReportDefModel;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x0200004B RID: 75
	[CLSCompliant(true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand)]
	[AspNetHostingPermission(SecurityAction.LinkDemand)]
	public class ReportObjects : SCRCollection, ICollection, IEnumerable, IEnumerator
	{
		// Token: 0x17000122 RID: 290
		public virtual ReportObject this[string name]
		{
			get
			{
				ISCRReportObject iscrreportObject = base.RasDocument.ReportDefinition.FindObjectByName(name);
				if (iscrreportObject == null)
				{
					int[] array = new int[1];
					int num = 0;
					array[num] = array[num - 1];
				}
				return (ReportObject)this.GetElementEngineObject(iscrreportObject);
			}
		}

		// Token: 0x17000123 RID: 291
		public virtual ReportObject this[int index]
		{
			get
			{
				return (ReportObject)this.GetElementEngineObject(this.RasReportObjects[index]);
			}
		}

		// Token: 0x060002CD RID: 717 RVA: 0x0000E0AA File Offset: 0x0000D0AA
		internal ReportObjects()
		{
		}

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x060002CE RID: 718 RVA: 0x0000E0B8 File Offset: 0x0000D0B8
		protected ISCRReportObjects RasReportObjects
		{
			get
			{
				return (ISCRReportObjects)base.RasObject;
			}
		}

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x060002CF RID: 719 RVA: 0x0000E0D8 File Offset: 0x0000D0D8
		public override int Count
		{
			get
			{
				return this.RasReportObjects.Count;
			}
		}

		// Token: 0x060002D0 RID: 720 RVA: 0x0000E0F8 File Offset: 0x0000D0F8
		protected override object GetElementEngineObject(object rasObject)
		{
			if (rasObject is ISCRReportObject)
			{
				return (ReportObject)base.EngineObjectFactory.GetEngineObject(TypeConverter.EROMReportObjectToDNETReportObject((ISCRReportObject)rasObject), rasObject);
			}
			throw new ArgumentException();
		}
	}
}
