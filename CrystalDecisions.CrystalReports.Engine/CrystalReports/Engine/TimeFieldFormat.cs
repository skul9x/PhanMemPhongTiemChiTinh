using System;
using System.Security.Permissions;
using System.Web;
using CrystalDecisions.CrystalReports.Engine.Migration;
using CrystalDecisions.ReportAppServer.ReportDefModel;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x02000062 RID: 98
	[AspNetHostingPermission(SecurityAction.InheritanceDemand)]
	[AspNetHostingPermission(SecurityAction.LinkDemand)]
	public class TimeFieldFormat : ReportObjectProperty
	{
		// Token: 0x1700018B RID: 395
		// (get) Token: 0x06000397 RID: 919 RVA: 0x00010D24 File Offset: 0x0000FD24
		protected override object RasProperty
		{
			get
			{
				return ((ISCRFieldObject)base.RasReportObject).FieldFormat.TimeFormat;
			}
		}

		// Token: 0x06000398 RID: 920 RVA: 0x00010D4B File Offset: 0x0000FD4B
		internal TimeFieldFormat()
		{
		}

		// Token: 0x1700018C RID: 396
		// (get) Token: 0x06000399 RID: 921 RVA: 0x00010D58 File Offset: 0x0000FD58
		private ISCRTimeFieldFormat RasTimeFieldFormat
		{
			get
			{
				return (ISCRTimeFieldFormat)base.RasObject;
			}
		}

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x0600039A RID: 922 RVA: 0x00010D78 File Offset: 0x0000FD78
		// (set) Token: 0x0600039B RID: 923 RVA: 0x00010D9C File Offset: 0x0000FD9C
		public virtual AMPMFormat AMPMFormat
		{
			get
			{
				return FormatConverter.EROMAMPMFormatToDNETAMPMFormat(this.RasTimeFieldFormat.AMPMFormat);
			}
			set
			{
				ISCRFieldObject iscrfieldObject = (ISCRFieldObject)base.RasReportObject.Clone(true);
				iscrfieldObject.FieldFormat.TimeFormat.AMPMFormat = FormatConverter.DNETAMPMFormatToEROMAMPMFormat(value);
				this.Modify(iscrfieldObject);
			}
		}

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x0600039C RID: 924 RVA: 0x00010DDC File Offset: 0x0000FDDC
		// (set) Token: 0x0600039D RID: 925 RVA: 0x00010DFC File Offset: 0x0000FDFC
		public virtual string AMString
		{
			get
			{
				return this.RasTimeFieldFormat.AMString;
			}
			set
			{
				ISCRFieldObject iscrfieldObject = (ISCRFieldObject)base.RasReportObject.Clone(true);
				iscrfieldObject.FieldFormat.TimeFormat.AMString = value;
				this.Modify(iscrfieldObject);
			}
		}

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x0600039E RID: 926 RVA: 0x00010E38 File Offset: 0x0000FE38
		// (set) Token: 0x0600039F RID: 927 RVA: 0x00010E5C File Offset: 0x0000FE5C
		public virtual HourFormat HourFormat
		{
			get
			{
				return FormatConverter.EROMHourFormatToDNETHourFormat(this.RasTimeFieldFormat.HourFormat);
			}
			set
			{
				ISCRFieldObject iscrfieldObject = (ISCRFieldObject)base.RasReportObject.Clone(true);
				iscrfieldObject.FieldFormat.TimeFormat.HourFormat = FormatConverter.DNETHourFormatToEROMHourFormat(value);
				this.Modify(iscrfieldObject);
			}
		}

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x060003A0 RID: 928 RVA: 0x00010E9C File Offset: 0x0000FE9C
		// (set) Token: 0x060003A1 RID: 929 RVA: 0x00010EBC File Offset: 0x0000FEBC
		public virtual string HourMinuteSeparator
		{
			get
			{
				return this.RasTimeFieldFormat.HourMinuteSeparator;
			}
			set
			{
				ISCRFieldObject iscrfieldObject = (ISCRFieldObject)base.RasReportObject.Clone(true);
				iscrfieldObject.FieldFormat.TimeFormat.HourMinuteSeparator = value;
				this.Modify(iscrfieldObject);
			}
		}

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x060003A2 RID: 930 RVA: 0x00010EF8 File Offset: 0x0000FEF8
		// (set) Token: 0x060003A3 RID: 931 RVA: 0x00010F1C File Offset: 0x0000FF1C
		public virtual MinuteFormat MinuteFormat
		{
			get
			{
				return FormatConverter.EROMMinuteFormatToDNETMinuteFormat(this.RasTimeFieldFormat.MinuteFormat);
			}
			set
			{
				ISCRFieldObject iscrfieldObject = (ISCRFieldObject)base.RasReportObject.Clone(true);
				iscrfieldObject.FieldFormat.TimeFormat.MinuteFormat = FormatConverter.DNETMinuteFormatToEROMMinuteFormat(value);
				this.Modify(iscrfieldObject);
			}
		}

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x060003A4 RID: 932 RVA: 0x00010F5C File Offset: 0x0000FF5C
		// (set) Token: 0x060003A5 RID: 933 RVA: 0x00010F7C File Offset: 0x0000FF7C
		public virtual string MinuteSecondSeparator
		{
			get
			{
				return this.RasTimeFieldFormat.MinuteSecondSeparator;
			}
			set
			{
				ISCRFieldObject iscrfieldObject = (ISCRFieldObject)base.RasReportObject.Clone(true);
				iscrfieldObject.FieldFormat.TimeFormat.MinuteSecondSeparator = value;
				this.Modify(iscrfieldObject);
			}
		}

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x060003A6 RID: 934 RVA: 0x00010FB8 File Offset: 0x0000FFB8
		// (set) Token: 0x060003A7 RID: 935 RVA: 0x00010FD8 File Offset: 0x0000FFD8
		public virtual string PMString
		{
			get
			{
				return this.RasTimeFieldFormat.PMString;
			}
			set
			{
				ISCRFieldObject iscrfieldObject = (ISCRFieldObject)base.RasReportObject.Clone(true);
				iscrfieldObject.FieldFormat.TimeFormat.PMString = value;
				this.Modify(iscrfieldObject);
			}
		}

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x060003A8 RID: 936 RVA: 0x00011014 File Offset: 0x00010014
		// (set) Token: 0x060003A9 RID: 937 RVA: 0x00011038 File Offset: 0x00010038
		public virtual SecondFormat SecondFormat
		{
			get
			{
				return FormatConverter.EROMSecondFormatToDNETSecondFormat(this.RasTimeFieldFormat.SecondFormat);
			}
			set
			{
				ISCRFieldObject iscrfieldObject = (ISCRFieldObject)base.RasReportObject.Clone(true);
				iscrfieldObject.FieldFormat.TimeFormat.SecondFormat = FormatConverter.DNETSecondFormatToEROMSecondFormat(value);
				this.Modify(iscrfieldObject);
			}
		}

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x060003AA RID: 938 RVA: 0x00011078 File Offset: 0x00010078
		// (set) Token: 0x060003AB RID: 939 RVA: 0x0001109C File Offset: 0x0001009C
		public virtual TimeBase TimeBase
		{
			get
			{
				return FormatConverter.EROMTimeBaseToDNETTimeBase(this.RasTimeFieldFormat.TimeBase);
			}
			set
			{
				ISCRFieldObject iscrfieldObject = (ISCRFieldObject)base.RasReportObject.Clone(true);
				iscrfieldObject.FieldFormat.TimeFormat.TimeBase = FormatConverter.DNETTimeBaseToEROMTimeBase(value);
				this.Modify(iscrfieldObject);
			}
		}
	}
}
