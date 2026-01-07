using System;
using System.Drawing;
using System.Security.Permissions;
using System.Web;
using CrystalDecisions.ReportAppServer.ReportDefModel;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.Engine.Migration
{
	// Token: 0x02000072 RID: 114
	[AspNetHostingPermission(SecurityAction.InheritanceDemand)]
	[AspNetHostingPermission(SecurityAction.LinkDemand)]
	internal class FormatConverter
	{
		// Token: 0x06000453 RID: 1107 RVA: 0x00013F70 File Offset: 0x00012F70
		public static Font EROMFontToDNETFont(ISCRFont eromFont)
		{
			FontStyle fontStyle = FontStyle.Regular;
			if (eromFont.Bold)
			{
				fontStyle |= FontStyle.Bold;
			}
			if (eromFont.Italic)
			{
				fontStyle |= FontStyle.Italic;
			}
			if (eromFont.Strikethrough)
			{
				fontStyle |= FontStyle.Strikeout;
			}
			if (eromFont.Underline)
			{
				fontStyle |= FontStyle.Underline;
			}
			if (eromFont.Weight > 400)
			{
				fontStyle |= FontStyle.Bold;
			}
			return new Font(eromFont.Name, (float)eromFont.Size, fontStyle, GraphicsUnit.Point, (byte)eromFont.Charset);
		}

		// Token: 0x06000454 RID: 1108 RVA: 0x0001400C File Offset: 0x0001300C
		public static Font DNETFontToEROMFont(Font dnetFont)
		{
			return new FontClass
			{
				Bold = dnetFont.Bold,
				Italic = dnetFont.Italic,
				Strikethrough = dnetFont.Strikeout,
				Underline = dnetFont.Underline,
				Name = dnetFont.Name,
				Size = (decimal)dnetFont.SizeInPoints,
				Charset = (short)dnetFont.GdiCharSet,
				Weight = (dnetFont.Bold ? 700 : 400)
			};
		}

		// Token: 0x06000455 RID: 1109 RVA: 0x000140A4 File Offset: 0x000130A4
		public static LineStyle EROMLineStyleToDNETLineStyle(CrLineStyleEnum eLineStyle)
		{
			LineStyle lineStyle = FormatConverter.sm_dnetLineStyles[eLineStyle];
			if (lineStyle < LineStyle.NoLine)
			{
				throw new NotSupportedException();
			}
			return lineStyle;
		}

		// Token: 0x06000456 RID: 1110 RVA: 0x000140D4 File Offset: 0x000130D4
		public static CrLineStyleEnum DNETLineStyleToEROMLineStyle(LineStyle eLineStyle)
		{
			return FormatConverter.sm_eromLineStyles[(int)eLineStyle];
		}

		// Token: 0x06000457 RID: 1111 RVA: 0x000140F0 File Offset: 0x000130F0
		public static Alignment EROMAlignmentToDNETAlignment(CrAlignmentEnum eAlignment)
		{
			return FormatConverter.sm_dnetAlignments[eAlignment];
		}

		// Token: 0x06000458 RID: 1112 RVA: 0x0001410C File Offset: 0x0001310C
		public static CrAlignmentEnum DNETAlignmentToEROMAlignment(Alignment eAlignment)
		{
			CrAlignmentEnum crAlignmentEnum = FormatConverter.sm_eromAlignments[(int)eAlignment];
			if (crAlignmentEnum < 0)
			{
				throw new NotSupportedException();
			}
			return crAlignmentEnum;
		}

		// Token: 0x06000459 RID: 1113 RVA: 0x0001413C File Offset: 0x0001313C
		public static BooleanOutputType EROMBooleanOutputFormatToDNETBooleanOutputType(CrBooleanOutputFormatEnum eBooleanOutputFormat)
		{
			return FormatConverter.sm_dnetBooleanOutputTypes[eBooleanOutputFormat];
		}

		// Token: 0x0600045A RID: 1114 RVA: 0x00014158 File Offset: 0x00013158
		public static CrBooleanOutputFormatEnum DNETBooleanOutputTypeToEROMBooleanOutputFormat(BooleanOutputType eBooleanOutputType)
		{
			return FormatConverter.sm_eromBooleanOutputFormats[(int)eBooleanOutputType];
		}

		// Token: 0x0600045B RID: 1115 RVA: 0x00014174 File Offset: 0x00013174
		public static DayFormat EROMDayFormatToDNETDayFormat(CrDayFormatEnum eDayFormat)
		{
			return FormatConverter.sm_dnetDayFormats[eDayFormat];
		}

		// Token: 0x0600045C RID: 1116 RVA: 0x00014190 File Offset: 0x00013190
		public static CrDayFormatEnum DNETDayFormatToEROMDayFormat(DayFormat eDayFormat)
		{
			return FormatConverter.sm_eromDayFormats[(int)eDayFormat];
		}

		// Token: 0x0600045D RID: 1117 RVA: 0x000141AC File Offset: 0x000131AC
		public static MonthFormat EROMMonthFormatToDNETMonthFormat(CrMonthFormatEnum eMonthFormat)
		{
			return FormatConverter.sm_dnetMonthFormats[eMonthFormat];
		}

		// Token: 0x0600045E RID: 1118 RVA: 0x000141C8 File Offset: 0x000131C8
		public static CrMonthFormatEnum DNETMonthFormatToEROMMonthFormat(MonthFormat eMonthFormat)
		{
			return FormatConverter.sm_eromMonthFormats[(int)eMonthFormat];
		}

		// Token: 0x0600045F RID: 1119 RVA: 0x000141E4 File Offset: 0x000131E4
		public static YearFormat EROMYearFormatToDNETYearFormat(CrYearFormatEnum eYearFormat)
		{
			return FormatConverter.sm_dnetYearFormats[eYearFormat];
		}

		// Token: 0x06000460 RID: 1120 RVA: 0x00014200 File Offset: 0x00013200
		public static CrYearFormatEnum DNETYearFormatToEROMYearFormat(YearFormat eYearFormat)
		{
			return FormatConverter.sm_eromYearFormats[(int)eYearFormat];
		}

		// Token: 0x06000461 RID: 1121 RVA: 0x0001421C File Offset: 0x0001321C
		public static CurrencySymbolFormat EROMCurrencySymbolTypeToDNETCurrencySymbolFormat(CrCurrencySymbolTypeEnum eCurrencySymbolType)
		{
			return FormatConverter.sm_dnetCurrencySymbolFormats[eCurrencySymbolType];
		}

		// Token: 0x06000462 RID: 1122 RVA: 0x00014238 File Offset: 0x00013238
		public static CrCurrencySymbolTypeEnum DNETCurrencySymbolFormatToEROMCurrencySymbolType(CurrencySymbolFormat eCurrencySymbolFormat)
		{
			return FormatConverter.sm_eromCurrencySymbolTypes[(int)eCurrencySymbolFormat];
		}

		// Token: 0x06000463 RID: 1123 RVA: 0x00014254 File Offset: 0x00013254
		public static NegativeFormat EROMNegativeTypeToDNETNegativeFormat(CrNegativeTypeEnum eNegativeFormat)
		{
			return FormatConverter.sm_dnetNegativeFormats[eNegativeFormat];
		}

		// Token: 0x06000464 RID: 1124 RVA: 0x00014270 File Offset: 0x00013270
		public static CrNegativeTypeEnum DNETNegativeFormatToEROMNegativeType(NegativeFormat eNegativeType)
		{
			return FormatConverter.sm_eromNegativeTypes[(int)eNegativeType];
		}

		// Token: 0x06000465 RID: 1125 RVA: 0x0001428C File Offset: 0x0001328C
		public static RoundingFormat EROMRoundingTypeToDNETRoundingFormat(CrRoundingTypeEnum eRoundingType)
		{
			RoundingFormat roundingFormat = FormatConverter.sm_dnetRoundingFormats[eRoundingType];
			if (roundingFormat < (RoundingFormat)0)
			{
				throw new NotSupportedException();
			}
			return roundingFormat;
		}

		// Token: 0x06000466 RID: 1126 RVA: 0x000142BC File Offset: 0x000132BC
		public static CrRoundingTypeEnum DNETRoundingFormatToEROMRoundingType(RoundingFormat eRoundingFormat)
		{
			CrRoundingTypeEnum crRoundingTypeEnum = FormatConverter.sm_eromRoundingTypes[(int)eRoundingFormat];
			if (crRoundingTypeEnum < 0)
			{
				throw new NotSupportedException();
			}
			return crRoundingTypeEnum;
		}

		// Token: 0x06000467 RID: 1127 RVA: 0x000142EC File Offset: 0x000132EC
		public static AMPMFormat EROMAMPMFormatToDNETAMPMFormat(CrAMPMFormatEnum eAMPMFormat)
		{
			return FormatConverter.sm_dnetAMPMFormats[eAMPMFormat];
		}

		// Token: 0x06000468 RID: 1128 RVA: 0x00014308 File Offset: 0x00013308
		public static CrAMPMFormatEnum DNETAMPMFormatToEROMAMPMFormat(AMPMFormat eAMPMFormat)
		{
			return FormatConverter.sm_eromAMPMFormats[(int)eAMPMFormat];
		}

		// Token: 0x06000469 RID: 1129 RVA: 0x00014324 File Offset: 0x00013324
		public static HourFormat EROMHourFormatToDNETHourFormat(CrHourFormatEnum eHourFormat)
		{
			return FormatConverter.sm_dnetHourFormats[eHourFormat];
		}

		// Token: 0x0600046A RID: 1130 RVA: 0x00014340 File Offset: 0x00013340
		public static CrHourFormatEnum DNETHourFormatToEROMHourFormat(HourFormat eHourFormat)
		{
			return FormatConverter.sm_eromHourFormats[(int)eHourFormat];
		}

		// Token: 0x0600046B RID: 1131 RVA: 0x0001435C File Offset: 0x0001335C
		public static MinuteFormat EROMMinuteFormatToDNETMinuteFormat(CrMinuteFormatEnum eMinuteFormat)
		{
			return FormatConverter.sm_dnetMinuteFormats[eMinuteFormat];
		}

		// Token: 0x0600046C RID: 1132 RVA: 0x00014378 File Offset: 0x00013378
		public static CrMinuteFormatEnum DNETMinuteFormatToEROMMinuteFormat(MinuteFormat eMinuteFormat)
		{
			return FormatConverter.sm_eromMinuteFormats[(int)eMinuteFormat];
		}

		// Token: 0x0600046D RID: 1133 RVA: 0x00014394 File Offset: 0x00013394
		public static SecondFormat EROMSecondFormatToDNETSecondFormat(CrSecondFormatEnum eSecondFormat)
		{
			return FormatConverter.sm_dnetSecondFormats[eSecondFormat];
		}

		// Token: 0x0600046E RID: 1134 RVA: 0x000143B0 File Offset: 0x000133B0
		public static CrSecondFormatEnum DNETSecondFormatToEROMSecondFormat(SecondFormat eSecondFormat)
		{
			return FormatConverter.sm_eromSecondFormats[(int)eSecondFormat];
		}

		// Token: 0x0600046F RID: 1135 RVA: 0x000143CC File Offset: 0x000133CC
		public static TimeBase EROMTimeBaseToDNETTimeBase(CrTimeBaseEnum eTimeBase)
		{
			return FormatConverter.sm_dnetTimeBases[eTimeBase];
		}

		// Token: 0x06000470 RID: 1136 RVA: 0x000143E8 File Offset: 0x000133E8
		public static CrTimeBaseEnum DNETTimeBaseToEROMTimeBase(TimeBase eTimeBase)
		{
			return FormatConverter.sm_eromTimeBases[(int)eTimeBase];
		}

		// Token: 0x0400016E RID: 366
		private static CrLineStyleEnum[] sm_eromLineStyles = new CrLineStyleEnum[]
		{
			default(CrLineStyleEnum),
			1,
			2,
			3,
			4,
			-1,
			-1
		};

		// Token: 0x0400016F RID: 367
		private static LineStyle[] sm_dnetLineStyles = new LineStyle[]
		{
			LineStyle.NoLine,
			LineStyle.SingleLine,
			LineStyle.DoubleLine,
			LineStyle.DashLine,
			LineStyle.DotLine
		};

		// Token: 0x04000170 RID: 368
		private static CrAlignmentEnum[] sm_eromAlignments = new CrAlignmentEnum[]
		{
			default(CrAlignmentEnum),
			1,
			2,
			3,
			4,
			-1
		};

		// Token: 0x04000171 RID: 369
		private static Alignment[] sm_dnetAlignments = new Alignment[]
		{
			Alignment.DefaultAlign,
			Alignment.LeftAlign,
			Alignment.HorizontalCenterAlign,
			Alignment.RightAlign,
			Alignment.Justified
		};

		// Token: 0x04000172 RID: 370
		private static CrBooleanOutputFormatEnum[] sm_eromBooleanOutputFormats = new CrBooleanOutputFormatEnum[]
		{
			default(CrBooleanOutputFormatEnum),
			1,
			2,
			3,
			4
		};

		// Token: 0x04000173 RID: 371
		private static BooleanOutputType[] sm_dnetBooleanOutputTypes = new BooleanOutputType[]
		{
			BooleanOutputType.TrueOrFalse,
			BooleanOutputType.TOrF,
			BooleanOutputType.YesOrNo,
			BooleanOutputType.YOrN,
			BooleanOutputType.OneOrZero
		};

		// Token: 0x04000174 RID: 372
		private static CrDayFormatEnum[] sm_eromDayFormats = new CrDayFormatEnum[]
		{
			default(CrDayFormatEnum),
			1,
			2
		};

		// Token: 0x04000175 RID: 373
		private static DayFormat[] sm_dnetDayFormats = new DayFormat[]
		{
			DayFormat.NumericDay,
			DayFormat.LeadingZeroNumericDay,
			DayFormat.NoDay
		};

		// Token: 0x04000176 RID: 374
		private static CrMonthFormatEnum[] sm_eromMonthFormats = new CrMonthFormatEnum[]
		{
			default(CrMonthFormatEnum),
			1,
			2,
			3,
			4
		};

		// Token: 0x04000177 RID: 375
		private static MonthFormat[] sm_dnetMonthFormats = new MonthFormat[]
		{
			MonthFormat.NumericMonth,
			MonthFormat.LeadingZeroNumericMonth,
			MonthFormat.ShortMonth,
			MonthFormat.LongMonth,
			MonthFormat.NoMonth
		};

		// Token: 0x04000178 RID: 376
		private static CrYearFormatEnum[] sm_eromYearFormats = new CrYearFormatEnum[]
		{
			default(CrYearFormatEnum),
			1,
			2
		};

		// Token: 0x04000179 RID: 377
		private static YearFormat[] sm_dnetYearFormats = new YearFormat[]
		{
			YearFormat.ShortYear,
			YearFormat.LongYear,
			YearFormat.NoYear
		};

		// Token: 0x0400017A RID: 378
		private static CrCurrencySymbolTypeEnum[] sm_eromCurrencySymbolTypes = new CrCurrencySymbolTypeEnum[]
		{
			default(CrCurrencySymbolTypeEnum),
			1,
			2
		};

		// Token: 0x0400017B RID: 379
		private static CurrencySymbolFormat[] sm_dnetCurrencySymbolFormats = new CurrencySymbolFormat[]
		{
			CurrencySymbolFormat.NoSymbol,
			CurrencySymbolFormat.FixedSymbol,
			CurrencySymbolFormat.FloatingSymbol
		};

		// Token: 0x0400017C RID: 380
		private static CrNegativeTypeEnum[] sm_eromNegativeTypes = new CrNegativeTypeEnum[]
		{
			default(CrNegativeTypeEnum),
			1,
			2,
			3
		};

		// Token: 0x0400017D RID: 381
		private static NegativeFormat[] sm_dnetNegativeFormats = new NegativeFormat[]
		{
			NegativeFormat.NotNegative,
			NegativeFormat.LeadingMinus,
			NegativeFormat.TrailingMinus,
			NegativeFormat.Bracketed
		};

		// Token: 0x0400017E RID: 382
		private static CrRoundingTypeEnum[] sm_eromRoundingTypes = new CrRoundingTypeEnum[]
		{
			-1,
			1,
			2,
			3,
			4,
			5,
			6,
			7,
			8,
			9,
			10,
			11,
			12,
			13,
			14,
			15,
			16,
			17
		};

		// Token: 0x0400017F RID: 383
		private static RoundingFormat[] sm_dnetRoundingFormats = new RoundingFormat[]
		{
			(RoundingFormat)(-1),
			RoundingFormat.RoundToTenBillionth,
			RoundingFormat.RoundToBillionth,
			RoundingFormat.RoundToHundredMillionth,
			RoundingFormat.RoundToTenMillionth,
			RoundingFormat.RoundToMillionth,
			RoundingFormat.RoundToHundredThousandth,
			RoundingFormat.RoundToTenThousandth,
			RoundingFormat.RoundToThousandth,
			RoundingFormat.RoundToHundredth,
			RoundingFormat.RoundToTenth,
			RoundingFormat.RoundToUnit,
			RoundingFormat.RoundToTen,
			RoundingFormat.RoundToHundred,
			RoundingFormat.RoundToThousand,
			RoundingFormat.RoundToTenThousand,
			RoundingFormat.RoundToHundredThousand,
			RoundingFormat.RoundToMillion
		};

		// Token: 0x04000180 RID: 384
		private static CrAMPMFormatEnum[] sm_eromAMPMFormats = new CrAMPMFormatEnum[]
		{
			default(CrAMPMFormatEnum),
			1
		};

		// Token: 0x04000181 RID: 385
		private static AMPMFormat[] sm_dnetAMPMFormats = new AMPMFormat[]
		{
			AMPMFormat.AMPMBefore,
			AMPMFormat.AMPMAfter
		};

		// Token: 0x04000182 RID: 386
		private static CrHourFormatEnum[] sm_eromHourFormats = new CrHourFormatEnum[]
		{
			default(CrHourFormatEnum),
			1,
			2
		};

		// Token: 0x04000183 RID: 387
		private static HourFormat[] sm_dnetHourFormats = new HourFormat[]
		{
			HourFormat.NumericHour,
			HourFormat.NumericHourNoLeadingZero,
			HourFormat.NoHour
		};

		// Token: 0x04000184 RID: 388
		private static CrMinuteFormatEnum[] sm_eromMinuteFormats = new CrMinuteFormatEnum[]
		{
			default(CrMinuteFormatEnum),
			1,
			2
		};

		// Token: 0x04000185 RID: 389
		private static MinuteFormat[] sm_dnetMinuteFormats = new MinuteFormat[]
		{
			MinuteFormat.NumericMinute,
			MinuteFormat.NumericMinuteNoLeadingZero,
			MinuteFormat.NoMinute
		};

		// Token: 0x04000186 RID: 390
		private static CrSecondFormatEnum[] sm_eromSecondFormats = new CrSecondFormatEnum[]
		{
			default(CrSecondFormatEnum),
			1,
			2
		};

		// Token: 0x04000187 RID: 391
		private static SecondFormat[] sm_dnetSecondFormats = new SecondFormat[]
		{
			SecondFormat.NumericSecond,
			SecondFormat.NumericSecondNoLeadingZero,
			SecondFormat.NumericNoSecond
		};

		// Token: 0x04000188 RID: 392
		private static CrTimeBaseEnum[] sm_eromTimeBases = new CrTimeBaseEnum[]
		{
			default(CrTimeBaseEnum),
			1
		};

		// Token: 0x04000189 RID: 393
		private static TimeBase[] sm_dnetTimeBases = new TimeBase[]
		{
			TimeBase.On12Hour,
			TimeBase.On24Hour
		};
	}
}
