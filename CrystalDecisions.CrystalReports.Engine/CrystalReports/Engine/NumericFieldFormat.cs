using System;
using System.Security.Permissions;
using System.Web;
using CrystalDecisions.CrystalReports.Engine.Migration;
using CrystalDecisions.ReportAppServer.ReportDefModel;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x0200003E RID: 62
	[AspNetHostingPermission(SecurityAction.LinkDemand)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand)]
	public class NumericFieldFormat : ReportObjectProperty
	{
		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x060001BA RID: 442 RVA: 0x00007EA0 File Offset: 0x00006EA0
		protected override object RasProperty
		{
			get
			{
				return ((ISCRFieldObject)base.RasReportObject).FieldFormat.NumericFormat;
			}
		}

		// Token: 0x060001BB RID: 443 RVA: 0x00007EC7 File Offset: 0x00006EC7
		internal NumericFieldFormat()
		{
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x060001BC RID: 444 RVA: 0x00007ED4 File Offset: 0x00006ED4
		private ISCRNumericFieldFormat RasNumericFieldFormat
		{
			get
			{
				return (ISCRNumericFieldFormat)base.RasObject;
			}
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x060001BD RID: 445 RVA: 0x00007EF4 File Offset: 0x00006EF4
		// (set) Token: 0x060001BE RID: 446 RVA: 0x00007F18 File Offset: 0x00006F18
		public virtual CurrencySymbolFormat CurrencySymbolFormat
		{
			get
			{
				return FormatConverter.EROMCurrencySymbolTypeToDNETCurrencySymbolFormat(this.RasNumericFieldFormat.CurrencySymbolFormat);
			}
			set
			{
				ISCRFieldObject iscrfieldObject = (ISCRFieldObject)base.RasReportObject.Clone(true);
				iscrfieldObject.FieldFormat.NumericFormat.CurrencySymbolFormat = FormatConverter.DNETCurrencySymbolFormatToEROMCurrencySymbolType(value);
				this.Modify(iscrfieldObject);
			}
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x060001BF RID: 447 RVA: 0x00007F58 File Offset: 0x00006F58
		// (set) Token: 0x060001C0 RID: 448 RVA: 0x00007F78 File Offset: 0x00006F78
		public virtual short DecimalPlaces
		{
			get
			{
				return (short)this.RasNumericFieldFormat.NDecimalPlaces;
			}
			set
			{
				ISCRFieldObject iscrfieldObject = (ISCRFieldObject)base.RasReportObject.Clone(true);
				iscrfieldObject.FieldFormat.NumericFormat.NDecimalPlaces = (int)value;
				this.Modify(iscrfieldObject);
			}
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x060001C1 RID: 449 RVA: 0x00007FB4 File Offset: 0x00006FB4
		// (set) Token: 0x060001C2 RID: 450 RVA: 0x00007FD4 File Offset: 0x00006FD4
		public virtual bool EnableUseLeadingZero
		{
			get
			{
				return this.RasNumericFieldFormat.EnableUseLeadZero;
			}
			set
			{
				ISCRFieldObject iscrfieldObject = (ISCRFieldObject)base.RasReportObject.Clone(true);
				iscrfieldObject.FieldFormat.NumericFormat.EnableUseLeadZero = value;
				this.Modify(iscrfieldObject);
			}
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x060001C3 RID: 451 RVA: 0x00008010 File Offset: 0x00007010
		// (set) Token: 0x060001C4 RID: 452 RVA: 0x00008034 File Offset: 0x00007034
		public virtual NegativeFormat NegativeFormat
		{
			get
			{
				return FormatConverter.EROMNegativeTypeToDNETNegativeFormat(this.RasNumericFieldFormat.NegativeFormat);
			}
			set
			{
				ISCRFieldObject iscrfieldObject = (ISCRFieldObject)base.RasReportObject.Clone(true);
				iscrfieldObject.FieldFormat.NumericFormat.NegativeFormat = FormatConverter.DNETNegativeFormatToEROMNegativeType(value);
				this.Modify(iscrfieldObject);
			}
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x060001C5 RID: 453 RVA: 0x00008074 File Offset: 0x00007074
		// (set) Token: 0x060001C6 RID: 454 RVA: 0x00008098 File Offset: 0x00007098
		public virtual RoundingFormat RoundingFormat
		{
			get
			{
				return FormatConverter.EROMRoundingTypeToDNETRoundingFormat(this.RasNumericFieldFormat.RoundingFormat);
			}
			set
			{
				ISCRFieldObject iscrfieldObject = (ISCRFieldObject)base.RasReportObject.Clone(true);
				iscrfieldObject.FieldFormat.NumericFormat.RoundingFormat = FormatConverter.DNETRoundingFormatToEROMRoundingType(value);
				this.Modify(iscrfieldObject);
			}
		}
	}
}
