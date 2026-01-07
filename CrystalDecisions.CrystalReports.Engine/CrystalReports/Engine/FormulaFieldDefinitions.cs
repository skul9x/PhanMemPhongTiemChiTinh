using System;
using System.Collections;
using System.Security.Permissions;
using System.Web;
using CrystalDecisions.ReportAppServer.DataDefModel;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x02000030 RID: 48
	[CLSCompliant(true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand)]
	public class FormulaFieldDefinitions : FieldDefinitions, ICollection, IEnumerable, IEnumerator
	{
		// Token: 0x06000174 RID: 372 RVA: 0x00006A45 File Offset: 0x00005A45
		internal FormulaFieldDefinitions()
		{
		}

		// Token: 0x06000175 RID: 373 RVA: 0x00006A50 File Offset: 0x00005A50
		protected override object GetElementEngineObject(object rasObject)
		{
			if (rasObject is ISCRFormulaField)
			{
				return base.EngineObjectFactory.GetEngineObject(typeof(FormulaFieldDefinition), rasObject);
			}
			throw new ArgumentException();
		}

		// Token: 0x170000AA RID: 170
		public virtual FormulaFieldDefinition this[string fieldName]
		{
			get
			{
				return this[this.RasFields.Find(fieldName, 0, 1024)];
			}
		}

		// Token: 0x170000AB RID: 171
		public virtual FormulaFieldDefinition this[int index]
		{
			get
			{
				return (FormulaFieldDefinition)this.GetElementEngineObject(this.RasFields[index]);
			}
		}
	}
}
