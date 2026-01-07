using System;
using System.Security.Permissions;
using System.Web;
using CrystalDecisions.ReportAppServer.DataDefModel;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x02000056 RID: 86
	[CLSCompliant(true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand)]
	[AspNetHostingPermission(SecurityAction.LinkDemand)]
	public class SQLExpressionFieldDefinition : FieldDefinition
	{
		// Token: 0x06000330 RID: 816 RVA: 0x0000F1BA File Offset: 0x0000E1BA
		internal SQLExpressionFieldDefinition()
		{
		}

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x06000331 RID: 817 RVA: 0x0000F1C8 File Offset: 0x0000E1C8
		public override FieldKind Kind
		{
			get
			{
				return FieldKind.SQLExpressionField;
			}
		}

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x06000332 RID: 818 RVA: 0x0000F1DC File Offset: 0x0000E1DC
		private ISCRFormulaField RasFormulaField
		{
			get
			{
				return (ISCRFormulaField)base.RasObject;
			}
		}

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x06000333 RID: 819 RVA: 0x0000F1FC File Offset: 0x0000E1FC
		public virtual string Text
		{
			get
			{
				return this.RasFormulaField.Text;
			}
		}
	}
}
