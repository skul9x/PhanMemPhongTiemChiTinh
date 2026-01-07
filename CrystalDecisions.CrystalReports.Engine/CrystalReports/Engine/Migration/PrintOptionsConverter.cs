using System;
using CrystalDecisions.ReportAppServer.ReportDefModel;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.Engine.Migration
{
	// Token: 0x02000076 RID: 118
	public class PrintOptionsConverter
	{
		// Token: 0x06000491 RID: 1169 RVA: 0x000152B4 File Offset: 0x000142B4
		public static PaperOrientation EROMPaperOrientationToDNETPaperOrientation(CrPaperOrientationEnum ePaperOrientation)
		{
			return PrintOptionsConverter.sm_dnetPaperOrientations[ePaperOrientation];
		}

		// Token: 0x06000492 RID: 1170 RVA: 0x000152D0 File Offset: 0x000142D0
		public static CrPaperOrientationEnum DNETPaperOrientationToEROMPaperOrientation(PaperOrientation ePaperOrientation)
		{
			return PrintOptionsConverter.sm_eromPaperOrientations[(int)ePaperOrientation];
		}

		// Token: 0x06000493 RID: 1171 RVA: 0x000152EC File Offset: 0x000142EC
		public static PaperSize EROMPaperSizeToDNETPaperSize(CrPaperSizeEnum ePaperSize)
		{
			PaperSize result;
			if (ePaperSize < PrintOptionsConverter.sm_dnetPaperSizes.Length)
			{
				result = PrintOptionsConverter.sm_dnetPaperSizes[ePaperSize];
			}
			else
			{
				result = ePaperSize;
			}
			return result;
		}

		// Token: 0x06000494 RID: 1172 RVA: 0x0001531C File Offset: 0x0001431C
		public static CrPaperSizeEnum DNETPaperSizeToEROMPaperSize(PaperSize ePaperSize)
		{
			CrPaperSizeEnum result;
			if (ePaperSize < (PaperSize)PrintOptionsConverter.sm_eromPaperSizes.Length)
			{
				result = PrintOptionsConverter.sm_eromPaperSizes[(int)ePaperSize];
			}
			else
			{
				result = ePaperSize;
			}
			return result;
		}

		// Token: 0x06000495 RID: 1173 RVA: 0x0001534C File Offset: 0x0001434C
		public static PaperSource EROMPaperSourceToDNETPaperSource(CrPaperSourceEnum ePaperSource)
		{
			PaperSource paperSource;
			if (ePaperSource < PrintOptionsConverter.sm_dnetPaperSources.Length)
			{
				paperSource = PrintOptionsConverter.sm_dnetPaperSources[ePaperSource];
			}
			else
			{
				paperSource = ePaperSource;
			}
			if (paperSource < (PaperSource)0)
			{
				throw new NotSupportedException();
			}
			return paperSource;
		}

		// Token: 0x06000496 RID: 1174 RVA: 0x00015390 File Offset: 0x00014390
		public static CrPaperSourceEnum DNETPaperSourceToEROMPaperSource(PaperSource ePaperSource)
		{
			CrPaperSourceEnum crPaperSourceEnum;
			if (ePaperSource < (PaperSource)PrintOptionsConverter.sm_eromPaperSources.Length)
			{
				crPaperSourceEnum = PrintOptionsConverter.sm_eromPaperSources[(int)ePaperSource];
			}
			else
			{
				crPaperSourceEnum = ePaperSource;
			}
			if (crPaperSourceEnum < 0)
			{
				throw new NotSupportedException();
			}
			return crPaperSourceEnum;
		}

		// Token: 0x06000497 RID: 1175 RVA: 0x000153D4 File Offset: 0x000143D4
		public static PrinterDuplex EROMPrinterDuplexToDNETPrinterDuplex(CrPrinterDuplexEnum ePrinterDuplex)
		{
			return PrintOptionsConverter.sm_dnetPrinterDuplex[ePrinterDuplex];
		}

		// Token: 0x06000498 RID: 1176 RVA: 0x000153F0 File Offset: 0x000143F0
		public static CrPrinterDuplexEnum DNETPrinterDuplexToEROMPrinterDuplex(PrinterDuplex ePrinterDuplex)
		{
			return PrintOptionsConverter.sm_eromPrinterDuplex[(int)ePrinterDuplex];
		}

		// Token: 0x0400019E RID: 414
		private static CrPaperOrientationEnum[] sm_eromPaperOrientations = new CrPaperOrientationEnum[]
		{
			default(CrPaperOrientationEnum),
			1,
			2
		};

		// Token: 0x0400019F RID: 415
		private static PaperOrientation[] sm_dnetPaperOrientations = new PaperOrientation[]
		{
			PaperOrientation.DefaultPaperOrientation,
			PaperOrientation.Portrait,
			PaperOrientation.Landscape
		};

		// Token: 0x040001A0 RID: 416
		private static CrPaperSizeEnum[] sm_eromPaperSizes = new CrPaperSizeEnum[]
		{
			default(CrPaperSizeEnum),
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
			17,
			18,
			19,
			20,
			21,
			22,
			23,
			24,
			25,
			26,
			27,
			28,
			29,
			30,
			31,
			32,
			33,
			34,
			35,
			36,
			37,
			38,
			39,
			40,
			41
		};

		// Token: 0x040001A1 RID: 417
		private static PaperSize[] sm_dnetPaperSizes = new PaperSize[]
		{
			PaperSize.DefaultPaperSize,
			PaperSize.PaperLetter,
			PaperSize.PaperLetterSmall,
			PaperSize.PaperTabloid,
			PaperSize.PaperLedger,
			PaperSize.PaperLegal,
			PaperSize.PaperStatement,
			PaperSize.PaperExecutive,
			PaperSize.PaperA3,
			PaperSize.PaperA4,
			PaperSize.PaperA4Small,
			PaperSize.PaperA5,
			PaperSize.PaperB4,
			PaperSize.PaperB5,
			PaperSize.PaperFolio,
			PaperSize.PaperQuarto,
			PaperSize.Paper10x14,
			PaperSize.Paper11x17,
			PaperSize.PaperNote,
			PaperSize.PaperEnvelope9,
			PaperSize.PaperEnvelope10,
			PaperSize.PaperEnvelope11,
			PaperSize.PaperEnvelope12,
			PaperSize.PaperEnvelope14,
			PaperSize.PaperCsheet,
			PaperSize.PaperDsheet,
			PaperSize.PaperEsheet,
			PaperSize.PaperEnvelopeDL,
			PaperSize.PaperEnvelopeC5,
			PaperSize.PaperEnvelopeC3,
			PaperSize.PaperEnvelopeC4,
			PaperSize.PaperEnvelopeC6,
			PaperSize.PaperEnvelopeC65,
			PaperSize.PaperEnvelopeB4,
			PaperSize.PaperEnvelopeB5,
			PaperSize.PaperEnvelopeB6,
			PaperSize.PaperEnvelopeItaly,
			PaperSize.PaperEnvelopeMonarch,
			PaperSize.PaperEnvelopePersonal,
			PaperSize.PaperFanfoldUS,
			PaperSize.PaperFanfoldStdGerman,
			PaperSize.PaperFanfoldLegalGerman
		};

		// Token: 0x040001A2 RID: 418
		private static CrPaperSourceEnum[] sm_eromPaperSources = new CrPaperSourceEnum[]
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
			-1,
			-1,
			14,
			15
		};

		// Token: 0x040001A3 RID: 419
		private static PaperSource[] sm_dnetPaperSources = new PaperSource[]
		{
			(PaperSource)(-1),
			PaperSource.Upper,
			PaperSource.Lower,
			PaperSource.Middle,
			PaperSource.Manual,
			PaperSource.Envelope,
			PaperSource.EnvManual,
			PaperSource.Auto,
			PaperSource.Tractor,
			PaperSource.SmallFmt,
			PaperSource.LargeFmt,
			PaperSource.LargeCapacity,
			(PaperSource)(-1),
			(PaperSource)(-1),
			PaperSource.Cassette,
			PaperSource.FormSource
		};

		// Token: 0x040001A4 RID: 420
		private static CrPrinterDuplexEnum[] sm_eromPrinterDuplex = new CrPrinterDuplexEnum[]
		{
			default(CrPrinterDuplexEnum),
			1,
			2,
			3
		};

		// Token: 0x040001A5 RID: 421
		private static PrinterDuplex[] sm_dnetPrinterDuplex = new PrinterDuplex[]
		{
			PrinterDuplex.Default,
			PrinterDuplex.Simplex,
			PrinterDuplex.Vertical,
			PrinterDuplex.Horizontal
		};
	}
}
