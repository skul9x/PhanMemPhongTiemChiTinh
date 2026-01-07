using System;
using System.Security.Permissions;
using System.Web;
using CrystalDecisions.ReportAppServer.ReportDefModel;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x0200001E RID: 30
	[AspNetHostingPermission(SecurityAction.LinkDemand)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand)]
	public class DateTimeFieldFormat : ReportObjectProperty
	{
		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060000CB RID: 203 RVA: 0x00004170 File Offset: 0x00003170
		protected override object RasProperty
		{
			get
			{
				return ((ISCRFieldObject)base.RasReportObject).FieldFormat.DateTimeFormat;
			}
		}

		// Token: 0x060000CC RID: 204 RVA: 0x00004197 File Offset: 0x00003197
		internal DateTimeFieldFormat()
		{
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x060000CD RID: 205 RVA: 0x000041A4 File Offset: 0x000031A4
		private ISCRDateTimeFieldFormat RasDateTimeFieldFormat
		{
			get
			{
				return (ISCRDateTimeFieldFormat)base.RasObject;
			}
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x060000CE RID: 206 RVA: 0x000041C4 File Offset: 0x000031C4
		public virtual DateFieldFormat DateFormat
		{
			get
			{
				return (DateFieldFormat)this.GetFieldFormatEngineObject(typeof(DateFieldFormat), ((ISCRFieldObject)base.RasReportObject).FieldFormat.DateFormat);
			}
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x060000CF RID: 207 RVA: 0x00004200 File Offset: 0x00003200
		// (set) Token: 0x060000D0 RID: 208 RVA: 0x00004220 File Offset: 0x00003220
		public virtual string DateTimeSeparator
		{
			get
			{
				return this.RasDateTimeFieldFormat.DateTimeSeparator;
			}
			set
			{
				ISCRFieldObject iscrfieldObject = (ISCRFieldObject)base.RasReportObject.Clone(true);
				iscrfieldObject.FieldFormat.DateTimeFormat.DateTimeSeparator = value;
				this.Modify(iscrfieldObject);
			}
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x060000D1 RID: 209 RVA: 0x0000425C File Offset: 0x0000325C
		public virtual TimeFieldFormat TimeFormat
		{
			get
			{
				return (TimeFieldFormat)this.GetFieldFormatEngineObject(typeof(TimeFieldFormat), ((ISCRFieldObject)base.RasReportObject).FieldFormat.TimeFormat);
			}
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x00004298 File Offset: 0x00003298
		private ReportObjectProperty GetFieldFormatEngineObject(Type type, object rasFormat)
		{
			ReportObjectProperty reportObjectProperty = (ReportObjectProperty)base.EngineObjectFactory.GetEngineObject(type, rasFormat);
			reportObjectProperty.RasReportObject = base.RasReportObject;
			return reportObjectProperty;
		}
	}
}
