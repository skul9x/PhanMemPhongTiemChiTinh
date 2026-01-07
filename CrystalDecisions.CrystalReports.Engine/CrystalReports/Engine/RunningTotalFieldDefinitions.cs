using System;
using System.Collections;
using System.Security.Permissions;
using System.Web;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x0200004F RID: 79
	[CLSCompliant(true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand)]
	[AspNetHostingPermission(SecurityAction.LinkDemand)]
	public class RunningTotalFieldDefinitions : FieldDefinitions, ICollection, IEnumerable, IEnumerator
	{
		// Token: 0x060002F5 RID: 757 RVA: 0x0000E780 File Offset: 0x0000D780
		internal RunningTotalFieldDefinitions()
		{
		}

		// Token: 0x060002F6 RID: 758 RVA: 0x0000E78C File Offset: 0x0000D78C
		protected override object GetElementEngineObject(object rasObject)
		{
			return base.EngineObjectFactory.GetEngineObject(typeof(RunningTotalFieldDefinition), rasObject);
		}

		// Token: 0x1700013F RID: 319
		public virtual RunningTotalFieldDefinition this[string fieldName]
		{
			get
			{
				return this[this.RasFields.Find(fieldName, 0, 1024)];
			}
		}

		// Token: 0x17000140 RID: 320
		public virtual RunningTotalFieldDefinition this[int index]
		{
			get
			{
				return (RunningTotalFieldDefinition)this.GetElementEngineObject(this.RasFields[index]);
			}
		}
	}
}
