using System;
using System.Security.Permissions;
using System.Web;
using CrystalDecisions.ReportAppServer.ReportDefModel;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x02000029 RID: 41
	[AspNetHostingPermission(SecurityAction.InheritanceDemand)]
	[AspNetHostingPermission(SecurityAction.LinkDemand)]
	public class FieldFormat : ReportObjectProperty
	{
		// Token: 0x1700008B RID: 139
		// (get) Token: 0x06000124 RID: 292 RVA: 0x000054B4 File Offset: 0x000044B4
		protected override object RasProperty
		{
			get
			{
				return ((ISCRFieldObject)base.RasReportObject).FieldFormat;
			}
		}

		// Token: 0x06000125 RID: 293 RVA: 0x000054D6 File Offset: 0x000044D6
		internal FieldFormat()
		{
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x06000126 RID: 294 RVA: 0x000054E4 File Offset: 0x000044E4
		private ISCRFieldFormat RasFieldFormat
		{
			get
			{
				return (ISCRFieldFormat)base.RasObject;
			}
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x06000127 RID: 295 RVA: 0x00005504 File Offset: 0x00004504
		public virtual BooleanFieldFormat BooleanFormat
		{
			get
			{
				return (BooleanFieldFormat)this.GetFieldFormatEngineObject(typeof(BooleanFieldFormat), this.RasFieldFormat.BooleanFormat);
			}
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x06000128 RID: 296 RVA: 0x00005538 File Offset: 0x00004538
		public virtual CommonFieldFormat CommonFormat
		{
			get
			{
				return (CommonFieldFormat)this.GetFieldFormatEngineObject(typeof(CommonFieldFormat), this.RasFieldFormat.CommonFormat);
			}
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x06000129 RID: 297 RVA: 0x0000556C File Offset: 0x0000456C
		public virtual DateFieldFormat DateFormat
		{
			get
			{
				return (DateFieldFormat)this.GetFieldFormatEngineObject(typeof(DateFieldFormat), this.RasFieldFormat.DateFormat);
			}
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x0600012A RID: 298 RVA: 0x000055A0 File Offset: 0x000045A0
		public virtual DateTimeFieldFormat DateTimeFormat
		{
			get
			{
				return (DateTimeFieldFormat)this.GetFieldFormatEngineObject(typeof(DateTimeFieldFormat), this.RasFieldFormat.DateTimeFormat);
			}
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x0600012B RID: 299 RVA: 0x000055D4 File Offset: 0x000045D4
		public virtual NumericFieldFormat NumericFormat
		{
			get
			{
				return (NumericFieldFormat)this.GetFieldFormatEngineObject(typeof(NumericFieldFormat), this.RasFieldFormat.NumericFormat);
			}
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x0600012C RID: 300 RVA: 0x00005608 File Offset: 0x00004608
		public virtual TimeFieldFormat TimeFormat
		{
			get
			{
				return (TimeFieldFormat)this.GetFieldFormatEngineObject(typeof(TimeFieldFormat), this.RasFieldFormat.TimeFormat);
			}
		}

		// Token: 0x0600012D RID: 301 RVA: 0x0000563C File Offset: 0x0000463C
		private ReportObjectProperty GetFieldFormatEngineObject(Type type, object rasFormat)
		{
			ReportObjectProperty reportObjectProperty = (ReportObjectProperty)base.EngineObjectFactory.GetEngineObject(type, rasFormat);
			reportObjectProperty.RasReportObject = base.RasReportObject;
			return reportObjectProperty;
		}
	}
}
