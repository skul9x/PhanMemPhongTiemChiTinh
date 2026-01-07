using System;
using System.Drawing.Printing;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x02000044 RID: 68
	public class PrintingConverter
	{
		// Token: 0x06000201 RID: 513 RVA: 0x00008E7C File Offset: 0x00007E7C
		public static Duplex PrinterDuplexToDuplex(PrinterDuplex duplex)
		{
			return PrintingConverter.sm_Duplex[(int)duplex];
		}

		// Token: 0x06000202 RID: 514 RVA: 0x00008E98 File Offset: 0x00007E98
		public static PrinterDuplex DuplexToPrinterDuplex(Duplex duplex)
		{
			PrinterDuplex result;
			if (duplex == Duplex.Default)
			{
				result = PrinterDuplex.Default;
			}
			else
			{
				result = PrintingConverter.sm_PrinterDuplex[(int)duplex];
			}
			return result;
		}

		// Token: 0x06000203 RID: 515 RVA: 0x00008EC4 File Offset: 0x00007EC4
		public static PaperKind PaperSizeToPaperKind(CrystalDecisions.Shared.PaperSize size)
		{
			if (size >= (CrystalDecisions.Shared.PaperSize)PrintingConverter.sm_PaperKind.Length)
			{
				throw new NotSupportedException();
			}
			PaperKind paperKind = PrintingConverter.sm_PaperKind[(int)size];
			if (paperKind < PaperKind.Custom)
			{
				throw new NotSupportedException();
			}
			return paperKind;
		}

		// Token: 0x06000204 RID: 516 RVA: 0x00008F08 File Offset: 0x00007F08
		public static CrystalDecisions.Shared.PaperSize PaperKindToPaperSize(PaperKind kind)
		{
			if (kind >= (PaperKind)PrintingConverter.sm_PaperSize.Length)
			{
				throw new NotSupportedException();
			}
			CrystalDecisions.Shared.PaperSize paperSize = PrintingConverter.sm_PaperSize[(int)kind];
			if (paperSize < CrystalDecisions.Shared.PaperSize.DefaultPaperSize)
			{
				throw new NotSupportedException();
			}
			return paperSize;
		}

		// Token: 0x06000205 RID: 517 RVA: 0x00008F4C File Offset: 0x00007F4C
		public static PaperSourceKind PaperSourceToPaperSourceKind(CrystalDecisions.Shared.PaperSource source)
		{
			PaperSourceKind result;
			if (source >= (CrystalDecisions.Shared.PaperSource)PrintingConverter.sm_PaperSourceKind.Length)
			{
				result = (PaperSourceKind)source;
			}
			else
			{
				PaperSourceKind paperSourceKind = PrintingConverter.sm_PaperSourceKind[(int)source];
				if (paperSourceKind < (PaperSourceKind)0)
				{
					throw new NotSupportedException();
				}
				result = paperSourceKind;
			}
			return result;
		}

		// Token: 0x06000206 RID: 518 RVA: 0x00008F8C File Offset: 0x00007F8C
		public static CrystalDecisions.Shared.PaperSource PaperSourceKindToPaperSource(PaperSourceKind kind)
		{
			CrystalDecisions.Shared.PaperSource result;
			if (kind == PaperSourceKind.Custom)
			{
				result = (CrystalDecisions.Shared.PaperSource)kind;
			}
			else
			{
				CrystalDecisions.Shared.PaperSource paperSource = PrintingConverter.sm_PaperSource[(int)kind];
				if (paperSource < (CrystalDecisions.Shared.PaperSource)0)
				{
					throw new NotSupportedException();
				}
				result = paperSource;
			}
			return result;
		}

		// Token: 0x06000207 RID: 519 RVA: 0x00008FD0 File Offset: 0x00007FD0
		public static Margins PageMarginsToMargins(PageMargins margins)
		{
			return new Margins(margins.leftMargin * 100 / 1440, margins.rightMargin * 100 / 1440, margins.topMargin * 100 / 1440, margins.bottomMargin * 100 / 1440);
		}

		// Token: 0x06000208 RID: 520 RVA: 0x00009028 File Offset: 0x00008028
		public static PageMargins MarginsToPageMargins(Margins margins)
		{
			return new PageMargins(margins.Left * 1440 / 100, margins.Top * 1440 / 100, margins.Right * 1440 / 100, margins.Bottom * 1440 / 100);
		}

		// Token: 0x04000090 RID: 144
		private const int TWIPS_PER_INCH = 1440;

		// Token: 0x04000091 RID: 145
		private static Duplex[] sm_Duplex = new Duplex[]
		{
			Duplex.Default,
			Duplex.Simplex,
			Duplex.Vertical,
			Duplex.Horizontal
		};

		// Token: 0x04000092 RID: 146
		private static PrinterDuplex[] sm_PrinterDuplex = new PrinterDuplex[]
		{
			(PrinterDuplex)(-1),
			PrinterDuplex.Simplex,
			PrinterDuplex.Vertical,
			PrinterDuplex.Horizontal
		};

		// Token: 0x04000093 RID: 147
		private static PaperKind[] sm_PaperKind = new PaperKind[]
		{
			(PaperKind)(-1),
			PaperKind.Letter,
			PaperKind.LetterSmall,
			PaperKind.Tabloid,
			PaperKind.Ledger,
			PaperKind.Legal,
			PaperKind.Statement,
			PaperKind.Executive,
			PaperKind.A3,
			PaperKind.A4,
			PaperKind.A4Small,
			PaperKind.A5,
			PaperKind.B4,
			PaperKind.B5,
			PaperKind.Folio,
			PaperKind.Quarto,
			PaperKind.Standard10x14,
			PaperKind.Standard11x17,
			PaperKind.Note,
			PaperKind.Number9Envelope,
			PaperKind.Number10Envelope,
			PaperKind.Number11Envelope,
			PaperKind.Number12Envelope,
			PaperKind.Number14Envelope,
			PaperKind.CSheet,
			PaperKind.DSheet,
			PaperKind.ESheet,
			PaperKind.DLEnvelope,
			PaperKind.C5Envelope,
			PaperKind.C3Envelope,
			PaperKind.C4Envelope,
			PaperKind.C6Envelope,
			PaperKind.C65Envelope,
			PaperKind.B4Envelope,
			PaperKind.B5Envelope,
			PaperKind.B6Envelope,
			PaperKind.ItalyEnvelope,
			PaperKind.MonarchEnvelope,
			PaperKind.PersonalEnvelope,
			PaperKind.USStandardFanfold,
			PaperKind.GermanStandardFanfold,
			PaperKind.GermanLegalFanfold
		};

		// Token: 0x04000094 RID: 148
		private static CrystalDecisions.Shared.PaperSize[] sm_PaperSize = new CrystalDecisions.Shared.PaperSize[]
		{
			(CrystalDecisions.Shared.PaperSize)(-1),
			CrystalDecisions.Shared.PaperSize.PaperLetter,
			CrystalDecisions.Shared.PaperSize.PaperLetterSmall,
			CrystalDecisions.Shared.PaperSize.PaperTabloid,
			CrystalDecisions.Shared.PaperSize.PaperLedger,
			CrystalDecisions.Shared.PaperSize.PaperLegal,
			CrystalDecisions.Shared.PaperSize.PaperStatement,
			CrystalDecisions.Shared.PaperSize.PaperExecutive,
			CrystalDecisions.Shared.PaperSize.PaperA3,
			CrystalDecisions.Shared.PaperSize.PaperA4,
			CrystalDecisions.Shared.PaperSize.PaperA4Small,
			CrystalDecisions.Shared.PaperSize.PaperA5,
			CrystalDecisions.Shared.PaperSize.PaperB4,
			CrystalDecisions.Shared.PaperSize.PaperB5,
			CrystalDecisions.Shared.PaperSize.PaperFolio,
			CrystalDecisions.Shared.PaperSize.PaperQuarto,
			CrystalDecisions.Shared.PaperSize.Paper10x14,
			CrystalDecisions.Shared.PaperSize.Paper11x17,
			CrystalDecisions.Shared.PaperSize.PaperNote,
			CrystalDecisions.Shared.PaperSize.PaperEnvelope9,
			CrystalDecisions.Shared.PaperSize.PaperEnvelope10,
			CrystalDecisions.Shared.PaperSize.PaperEnvelope11,
			CrystalDecisions.Shared.PaperSize.PaperEnvelope12,
			CrystalDecisions.Shared.PaperSize.PaperEnvelope14,
			CrystalDecisions.Shared.PaperSize.PaperCsheet,
			CrystalDecisions.Shared.PaperSize.PaperDsheet,
			CrystalDecisions.Shared.PaperSize.PaperEsheet,
			CrystalDecisions.Shared.PaperSize.PaperEnvelopeDL,
			CrystalDecisions.Shared.PaperSize.PaperEnvelopeC5,
			CrystalDecisions.Shared.PaperSize.PaperEnvelopeC3,
			CrystalDecisions.Shared.PaperSize.PaperEnvelopeC4,
			CrystalDecisions.Shared.PaperSize.PaperEnvelopeC6,
			CrystalDecisions.Shared.PaperSize.PaperEnvelopeC65,
			CrystalDecisions.Shared.PaperSize.PaperEnvelopeB4,
			CrystalDecisions.Shared.PaperSize.PaperEnvelopeB5,
			CrystalDecisions.Shared.PaperSize.PaperEnvelopeB6,
			CrystalDecisions.Shared.PaperSize.PaperEnvelopeItaly,
			CrystalDecisions.Shared.PaperSize.PaperEnvelopeMonarch,
			CrystalDecisions.Shared.PaperSize.PaperEnvelopePersonal,
			CrystalDecisions.Shared.PaperSize.PaperFanfoldUS,
			CrystalDecisions.Shared.PaperSize.PaperFanfoldStdGerman,
			CrystalDecisions.Shared.PaperSize.PaperFanfoldLegalGerman
		};

		// Token: 0x04000095 RID: 149
		private static PaperSourceKind[] sm_PaperSourceKind = new PaperSourceKind[]
		{
			(PaperSourceKind)(-1),
			PaperSourceKind.Upper,
			PaperSourceKind.Lower,
			PaperSourceKind.Middle,
			PaperSourceKind.Manual,
			PaperSourceKind.Envelope,
			PaperSourceKind.ManualFeed,
			PaperSourceKind.AutomaticFeed,
			PaperSourceKind.TractorFeed,
			PaperSourceKind.SmallFormat,
			PaperSourceKind.LargeFormat,
			PaperSourceKind.LargeCapacity,
			(PaperSourceKind)(-1),
			(PaperSourceKind)(-1),
			PaperSourceKind.Cassette,
			PaperSourceKind.FormSource
		};

		// Token: 0x04000096 RID: 150
		private static CrystalDecisions.Shared.PaperSource[] sm_PaperSource = new CrystalDecisions.Shared.PaperSource[]
		{
			(CrystalDecisions.Shared.PaperSource)(-1),
			CrystalDecisions.Shared.PaperSource.Upper,
			CrystalDecisions.Shared.PaperSource.Lower,
			CrystalDecisions.Shared.PaperSource.Middle,
			CrystalDecisions.Shared.PaperSource.Manual,
			CrystalDecisions.Shared.PaperSource.Envelope,
			CrystalDecisions.Shared.PaperSource.EnvManual,
			CrystalDecisions.Shared.PaperSource.Auto,
			CrystalDecisions.Shared.PaperSource.Tractor,
			CrystalDecisions.Shared.PaperSource.SmallFmt,
			CrystalDecisions.Shared.PaperSource.LargeFmt,
			CrystalDecisions.Shared.PaperSource.LargeCapacity,
			(CrystalDecisions.Shared.PaperSource)(-1),
			(CrystalDecisions.Shared.PaperSource)(-1),
			CrystalDecisions.Shared.PaperSource.Cassette,
			CrystalDecisions.Shared.PaperSource.FormSource
		};
	}
}
