using System;
using System.Security.Permissions;
using System.Web;
using CrystalDecisions.CrystalReports.Engine.Migration;
using CrystalDecisions.ReportAppServer.ReportDefModel;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x0200000B RID: 11
	[AspNetHostingPermission(SecurityAction.LinkDemand)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand)]
	public class BooleanFieldFormat : ReportObjectProperty
	{
		// Token: 0x1700002C RID: 44
		// (get) Token: 0x06000054 RID: 84 RVA: 0x00002C5C File Offset: 0x00001C5C
		protected override object RasProperty
		{
			get
			{
				return ((ISCRFieldObject)base.RasReportObject).FieldFormat.BooleanFormat;
			}
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00002C83 File Offset: 0x00001C83
		internal BooleanFieldFormat()
		{
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000056 RID: 86 RVA: 0x00002C90 File Offset: 0x00001C90
		private ISCRBooleanFieldFormat RasBooleanFieldFormat
		{
			get
			{
				return (ISCRBooleanFieldFormat)base.RasObject;
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000057 RID: 87 RVA: 0x00002CB0 File Offset: 0x00001CB0
		// (set) Token: 0x06000058 RID: 88 RVA: 0x00002CD4 File Offset: 0x00001CD4
		public virtual BooleanOutputType OutputType
		{
			get
			{
				return FormatConverter.EROMBooleanOutputFormatToDNETBooleanOutputType(this.RasBooleanFieldFormat.OutputFormat);
			}
			set
			{
				ISCRFieldObject iscrfieldObject = (ISCRFieldObject)base.RasReportObject.Clone(true);
				iscrfieldObject.FieldFormat.BooleanFormat.OutputFormat = FormatConverter.DNETBooleanOutputTypeToEROMBooleanOutputFormat(value);
				this.Modify(iscrfieldObject);
			}
		}
	}
}
