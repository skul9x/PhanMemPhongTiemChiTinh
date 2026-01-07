using System;
using System.Collections;
using System.Security.Permissions;
using System.Web;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x0200005B RID: 91
	[CLSCompliant(true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand)]
	[AspNetHostingPermission(SecurityAction.LinkDemand)]
	public class SummaryFieldDefinitions : FieldDefinitions, ICollection, IEnumerable, IEnumerator
	{
		// Token: 0x06000344 RID: 836 RVA: 0x0000F531 File Offset: 0x0000E531
		internal SummaryFieldDefinitions()
		{
		}

		// Token: 0x06000345 RID: 837 RVA: 0x0000F53C File Offset: 0x0000E53C
		protected override object GetElementEngineObject(object rasObject)
		{
			return base.EngineObjectFactory.GetEngineObject(typeof(SummaryFieldDefinition), rasObject);
		}

		// Token: 0x1700016A RID: 362
		public virtual SummaryFieldDefinition this[int index]
		{
			get
			{
				return (SummaryFieldDefinition)this.GetElementEngineObject(this.RasFields[index]);
			}
		}
	}
}
