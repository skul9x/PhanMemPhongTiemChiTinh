using System;
using System.Security.Permissions;
using System.Web;
using CrystalDecisions.ReportAppServer.DataDefModel;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x0200002F RID: 47
	[CLSCompliant(true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand)]
	public class FormulaFieldDefinition : FieldDefinition
	{
		// Token: 0x0600016F RID: 367 RVA: 0x0000696C File Offset: 0x0000596C
		internal FormulaFieldDefinition()
		{
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x06000170 RID: 368 RVA: 0x00006978 File Offset: 0x00005978
		private ISCRFormulaField RasFormulaField
		{
			get
			{
				return (ISCRFormulaField)base.RasObject;
			}
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x06000171 RID: 369 RVA: 0x00006998 File Offset: 0x00005998
		// (set) Token: 0x06000172 RID: 370 RVA: 0x000069B8 File Offset: 0x000059B8
		public virtual string Text
		{
			get
			{
				return this.RasFormulaField.Text;
			}
			set
			{
				FormulaField formulaField = (FormulaField)this.RasFormulaField.Clone(true);
				formulaField.Text = value;
				base.RasDocument.DataDefController.FormulaFieldController.Modify(base.RasObject, formulaField);
			}
		}

		// Token: 0x06000173 RID: 371 RVA: 0x00006A00 File Offset: 0x00005A00
		public virtual bool Check(ref string errString)
		{
			errString = base.RasDocument.DataDefController.FormulaFieldController.Check((FormulaField)base.RasObject);
			return errString == null || errString.Length == 0;
		}
	}
}
