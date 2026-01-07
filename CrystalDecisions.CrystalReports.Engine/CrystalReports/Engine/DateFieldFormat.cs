using System;
using System.Security.Permissions;
using System.Web;
using CrystalDecisions.CrystalReports.Engine.Migration;
using CrystalDecisions.ReportAppServer.ReportDefModel;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x0200001D RID: 29
	[AspNetHostingPermission(SecurityAction.InheritanceDemand)]
	[AspNetHostingPermission(SecurityAction.LinkDemand)]
	public class DateFieldFormat : ReportObjectProperty
	{
		// Token: 0x1700006A RID: 106
		// (get) Token: 0x060000C2 RID: 194 RVA: 0x00003FF0 File Offset: 0x00002FF0
		protected override object RasProperty
		{
			get
			{
				return ((ISCRFieldObject)base.RasReportObject).FieldFormat.DateFormat;
			}
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x00004017 File Offset: 0x00003017
		internal DateFieldFormat()
		{
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x060000C4 RID: 196 RVA: 0x00004024 File Offset: 0x00003024
		private ISCRDateFieldFormat RasDateFieldFormat
		{
			get
			{
				return (ISCRDateFieldFormat)base.RasObject;
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060000C5 RID: 197 RVA: 0x00004044 File Offset: 0x00003044
		// (set) Token: 0x060000C6 RID: 198 RVA: 0x00004068 File Offset: 0x00003068
		public virtual DayFormat DayFormat
		{
			get
			{
				return FormatConverter.EROMDayFormatToDNETDayFormat(this.RasDateFieldFormat.DayFormat);
			}
			set
			{
				ISCRFieldObject iscrfieldObject = (ISCRFieldObject)base.RasReportObject.Clone(true);
				iscrfieldObject.FieldFormat.DateFormat.DayFormat = FormatConverter.DNETDayFormatToEROMDayFormat(value);
				this.Modify(iscrfieldObject);
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x060000C7 RID: 199 RVA: 0x000040A8 File Offset: 0x000030A8
		// (set) Token: 0x060000C8 RID: 200 RVA: 0x000040CC File Offset: 0x000030CC
		public virtual MonthFormat MonthFormat
		{
			get
			{
				return FormatConverter.EROMMonthFormatToDNETMonthFormat(this.RasDateFieldFormat.MonthFormat);
			}
			set
			{
				ISCRFieldObject iscrfieldObject = (ISCRFieldObject)base.RasReportObject.Clone(true);
				iscrfieldObject.FieldFormat.DateFormat.MonthFormat = FormatConverter.DNETMonthFormatToEROMMonthFormat(value);
				this.Modify(iscrfieldObject);
			}
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x060000C9 RID: 201 RVA: 0x0000410C File Offset: 0x0000310C
		// (set) Token: 0x060000CA RID: 202 RVA: 0x00004130 File Offset: 0x00003130
		public virtual YearFormat YearFormat
		{
			get
			{
				return FormatConverter.EROMYearFormatToDNETYearFormat(this.RasDateFieldFormat.YearFormat);
			}
			set
			{
				ISCRFieldObject iscrfieldObject = (ISCRFieldObject)base.RasReportObject.Clone(true);
				iscrfieldObject.FieldFormat.DateFormat.YearFormat = FormatConverter.DNETYearFormatToEROMYearFormat(value);
				this.Modify(iscrfieldObject);
			}
		}
	}
}
