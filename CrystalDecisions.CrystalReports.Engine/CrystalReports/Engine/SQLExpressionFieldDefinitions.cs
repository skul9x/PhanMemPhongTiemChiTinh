using System;
using System.Collections;
using System.Security.Permissions;
using System.Web;
using CrystalDecisions.ReportAppServer.DataDefModel;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x02000057 RID: 87
	[CLSCompliant(true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand)]
	public class SQLExpressionFieldDefinitions : FieldDefinitions, ICollection, IEnumerable, IEnumerator
	{
		// Token: 0x06000334 RID: 820 RVA: 0x0000F219 File Offset: 0x0000E219
		internal SQLExpressionFieldDefinitions()
		{
		}

		// Token: 0x06000335 RID: 821 RVA: 0x0000F224 File Offset: 0x0000E224
		protected override object GetElementEngineObject(object rasObject)
		{
			if (rasObject is ISCRFormulaField)
			{
				return base.EngineObjectFactory.GetEngineObject(typeof(SQLExpressionFieldDefinition), rasObject);
			}
			throw new ArgumentException();
		}

		// Token: 0x17000163 RID: 355
		public virtual SQLExpressionFieldDefinition this[string fieldName]
		{
			get
			{
				return this[this.RasFields.Find(fieldName, 0, 1024)];
			}
		}

		// Token: 0x17000164 RID: 356
		public virtual SQLExpressionFieldDefinition this[int index]
		{
			get
			{
				return (SQLExpressionFieldDefinition)this.GetElementEngineObject(this.RasFields[index]);
			}
		}
	}
}
