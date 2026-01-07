using System;

namespace Leadtools.Barcode
{
	// Token: 0x02000248 RID: 584
	public class BarcodeEngine
	{
		// Token: 0x060005F8 RID: 1528 RVA: 0x0000A148 File Offset: 0x00009548
		public BarcodeEngine()
		{
			this._reader = new BarcodeReader(this);
			this._writer = new BarcodeWriter(this);
		}

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x060005F9 RID: 1529 RVA: 0x00009FB8 File Offset: 0x000093B8
		public BarcodeReader Reader
		{
			get
			{
				return this._reader;
			}
		}

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x060005FA RID: 1530 RVA: 0x00009FCC File Offset: 0x000093CC
		public BarcodeWriter Writer
		{
			get
			{
				return this._writer;
			}
		}

		// Token: 0x060005FB RID: 1531 RVA: 0x00009FE0 File Offset: 0x000093E0
		public static BarcodeSymbology[] GetSupportedSymbologies()
		{
			return BarcodeEngine._supportedSymbologies;
		}

		// Token: 0x060005FC RID: 1532 RVA: 0x0000A174 File Offset: 0x00009574
		public static string GetSymbologyFriendlyName(BarcodeSymbology symbology)
		{
			return BarcodeHelper.GetSymbologyFriendlyName(symbology);
		}

		// Token: 0x060005FD RID: 1533 RVA: 0x00009FF4 File Offset: 0x000093F4
		// Note: this type is marked as 'beforefieldinit'.
		static BarcodeEngine()
		{
			BarcodeEngine._supportedSymbologies[0] = BarcodeSymbology.EAN13;
			BarcodeEngine._supportedSymbologies[1] = BarcodeSymbology.EAN8;
			BarcodeEngine._supportedSymbologies[2] = BarcodeSymbology.UPCA;
			BarcodeEngine._supportedSymbologies[3] = BarcodeSymbology.UPCE;
			BarcodeEngine._supportedSymbologies[4] = BarcodeSymbology.Code3Of9;
			BarcodeEngine._supportedSymbologies[5] = BarcodeSymbology.Code128;
			BarcodeEngine._supportedSymbologies[6] = BarcodeSymbology.CodeInterleaved2Of5;
			BarcodeEngine._supportedSymbologies[7] = BarcodeSymbology.Codabar;
			BarcodeEngine._supportedSymbologies[8] = BarcodeSymbology.UCCEAN128;
			BarcodeEngine._supportedSymbologies[9] = BarcodeSymbology.Code93;
			BarcodeEngine._supportedSymbologies[10] = BarcodeSymbology.EANEXT5;
			BarcodeEngine._supportedSymbologies[11] = BarcodeSymbology.EANEXT2;
			BarcodeEngine._supportedSymbologies[12] = BarcodeSymbology.MSI;
			BarcodeEngine._supportedSymbologies[13] = BarcodeSymbology.Code11;
			BarcodeEngine._supportedSymbologies[14] = BarcodeSymbology.CodeStandard2Of5;
			BarcodeEngine._supportedSymbologies[15] = BarcodeSymbology.GS1Databar;
			BarcodeEngine._supportedSymbologies[16] = BarcodeSymbology.GS1DatabarLimited;
			BarcodeEngine._supportedSymbologies[17] = BarcodeSymbology.GS1DatabarExpanded;
			BarcodeEngine._supportedSymbologies[18] = BarcodeSymbology.PatchCode;
			BarcodeEngine._supportedSymbologies[19] = BarcodeSymbology.PostNet;
			BarcodeEngine._supportedSymbologies[20] = BarcodeSymbology.Planet;
			BarcodeEngine._supportedSymbologies[21] = BarcodeSymbology.AustralianPost4State;
			BarcodeEngine._supportedSymbologies[22] = BarcodeSymbology.RoyalMail4State;
			BarcodeEngine._supportedSymbologies[23] = BarcodeSymbology.USPS4State;
			BarcodeEngine._supportedSymbologies[24] = BarcodeSymbology.GS1DatabarStacked;
			BarcodeEngine._supportedSymbologies[25] = BarcodeSymbology.GS1DatabarExpandedStacked;
			BarcodeEngine._supportedSymbologies[26] = BarcodeSymbology.PDF417;
			BarcodeEngine._supportedSymbologies[27] = BarcodeSymbology.MicroPDF417;
			BarcodeEngine._supportedSymbologies[28] = BarcodeSymbology.Datamatrix;
			BarcodeEngine._supportedSymbologies[29] = BarcodeSymbology.QR;
			BarcodeEngine._supportedSymbologies[30] = BarcodeSymbology.Aztec;
			BarcodeEngine._supportedSymbologies[31] = BarcodeSymbology.Maxi;
			BarcodeEngine._supportedSymbologies[32] = BarcodeSymbology.MicroQR;
		}

		// Token: 0x040007D5 RID: 2005
		private BarcodeReader _reader;

		// Token: 0x040007D6 RID: 2006
		private BarcodeWriter _writer;

		// Token: 0x040007D7 RID: 2007
		private static readonly BarcodeSymbology[] _supportedSymbologies = new BarcodeSymbology[33];
	}
}
