using System;

namespace Leadtools.Barcode
{
	// Token: 0x0200024E RID: 590
	internal sealed class BarcodeExceptionMessages
	{
		// Token: 0x06000600 RID: 1536 RVA: 0x0000A19C File Offset: 0x0000959C
		// Note: this type is marked as 'beforefieldinit'.
		static BarcodeExceptionMessages()
		{
			BarcodeExceptionMessage barcodeExceptionMessage;
			barcodeExceptionMessage.Code = BarcodeExceptionCode.InvalidType;
			barcodeExceptionMessage.Message = "Invalid barcode symbology";
			BarcodeExceptionMessages.Messages[0] = barcodeExceptionMessage;
			BarcodeExceptionMessage barcodeExceptionMessage2;
			barcodeExceptionMessage2.Code = BarcodeExceptionCode.InvalidTextOut;
			barcodeExceptionMessage2.Message = "Invalid barcode text out option";
			BarcodeExceptionMessages.Messages[1] = barcodeExceptionMessage2;
			BarcodeExceptionMessage barcodeExceptionMessage3;
			barcodeExceptionMessage3.Code = BarcodeExceptionCode.InvalidWidth;
			barcodeExceptionMessage3.Message = "Invalid barcode width";
			BarcodeExceptionMessages.Messages[2] = barcodeExceptionMessage3;
			BarcodeExceptionMessage barcodeExceptionMessage4;
			barcodeExceptionMessage4.Code = BarcodeExceptionCode.InvalidHeight;
			barcodeExceptionMessage4.Message = "Invalid barcode height";
			BarcodeExceptionMessages.Messages[3] = barcodeExceptionMessage4;
			BarcodeExceptionMessage barcodeExceptionMessage5;
			barcodeExceptionMessage5.Code = BarcodeExceptionCode.ToSmall;
			barcodeExceptionMessage5.Message = "Barcode string is too small";
			BarcodeExceptionMessages.Messages[4] = barcodeExceptionMessage5;
			BarcodeExceptionMessage barcodeExceptionMessage6;
			barcodeExceptionMessage6.Code = BarcodeExceptionCode.InvalidBarcodeString;
			barcodeExceptionMessage6.Message = "Invalid barcode string for a specified barcode symbology";
			BarcodeExceptionMessages.Messages[5] = barcodeExceptionMessage6;
			BarcodeExceptionMessage barcodeExceptionMessage7;
			barcodeExceptionMessage7.Code = BarcodeExceptionCode.InvalidUnits;
			barcodeExceptionMessage7.Message = "Invalid barcode measurement unit";
			BarcodeExceptionMessages.Messages[6] = barcodeExceptionMessage7;
			BarcodeExceptionMessage barcodeExceptionMessage8;
			barcodeExceptionMessage8.Code = BarcodeExceptionCode.InvalidMaximumCount;
			barcodeExceptionMessage8.Message = "Invalid maximum count";
			BarcodeExceptionMessages.Messages[7] = barcodeExceptionMessage8;
			BarcodeExceptionMessage barcodeExceptionMessage9;
			barcodeExceptionMessage9.Code = BarcodeExceptionCode.InvalidGroup;
			barcodeExceptionMessage9.Message = "Invalid barcode group";
			BarcodeExceptionMessages.Messages[8] = barcodeExceptionMessage9;
			BarcodeExceptionMessage barcodeExceptionMessage10;
			barcodeExceptionMessage10.Code = BarcodeExceptionCode.InvalidStringLength;
			barcodeExceptionMessage10.Message = "Invalid barcode data string length";
			BarcodeExceptionMessages.Messages[9] = barcodeExceptionMessage10;
			BarcodeExceptionMessage barcodeExceptionMessage11;
			barcodeExceptionMessage11.Code = BarcodeExceptionCode.InvalidBounds;
			barcodeExceptionMessage11.Message = "Invalid barcode bounds";
			BarcodeExceptionMessages.Messages[10] = barcodeExceptionMessage11;
			BarcodeExceptionMessage barcodeExceptionMessage12;
			barcodeExceptionMessage12.Code = BarcodeExceptionCode.Barcode1dLocked;
			barcodeExceptionMessage12.Message = "Barcode 1D is locked";
			BarcodeExceptionMessages.Messages[11] = barcodeExceptionMessage12;
			BarcodeExceptionMessage barcodeExceptionMessage13;
			barcodeExceptionMessage13.Code = BarcodeExceptionCode.Barcode2dReadLocked;
			barcodeExceptionMessage13.Message = "Barcode Read 2D is locked";
			BarcodeExceptionMessages.Messages[12] = barcodeExceptionMessage13;
			BarcodeExceptionMessage barcodeExceptionMessage14;
			barcodeExceptionMessage14.Code = BarcodeExceptionCode.Barcode2dWriteLocked;
			barcodeExceptionMessage14.Message = "Barcode Write 2D is locked";
			BarcodeExceptionMessages.Messages[13] = barcodeExceptionMessage14;
			BarcodeExceptionMessage barcodeExceptionMessage15;
			barcodeExceptionMessage15.Code = BarcodeExceptionCode.PdfReadLocked;
			barcodeExceptionMessage15.Message = "Barcode Read PDF is locked";
			BarcodeExceptionMessages.Messages[14] = barcodeExceptionMessage15;
			BarcodeExceptionMessage barcodeExceptionMessage16;
			barcodeExceptionMessage16.Code = BarcodeExceptionCode.PdfWriteLocked;
			barcodeExceptionMessage16.Message = "Barcode Write PDF is locked";
			BarcodeExceptionMessages.Messages[15] = barcodeExceptionMessage16;
			BarcodeExceptionMessage barcodeExceptionMessage17;
			barcodeExceptionMessage17.Code = BarcodeExceptionCode.DatamatrixReadLocked;
			barcodeExceptionMessage17.Message = "Barcode Read Datamatrix is locked";
			BarcodeExceptionMessages.Messages[16] = barcodeExceptionMessage17;
			BarcodeExceptionMessage barcodeExceptionMessage18;
			barcodeExceptionMessage18.Code = BarcodeExceptionCode.DatamatrixWriteLocked;
			barcodeExceptionMessage18.Message = "Barcode Write Datamatrix is locked";
			BarcodeExceptionMessages.Messages[17] = barcodeExceptionMessage18;
			BarcodeExceptionMessage barcodeExceptionMessage19;
			barcodeExceptionMessage19.Code = BarcodeExceptionCode.QrReadLocked;
			barcodeExceptionMessage19.Message = "Barcode Read QR is locked";
			BarcodeExceptionMessages.Messages[18] = barcodeExceptionMessage19;
			BarcodeExceptionMessage barcodeExceptionMessage20;
			barcodeExceptionMessage20.Code = BarcodeExceptionCode.QrWriteLocked;
			barcodeExceptionMessage20.Message = "Barcode Write QR is locked";
			BarcodeExceptionMessages.Messages[19] = barcodeExceptionMessage20;
			BarcodeExceptionMessage barcodeExceptionMessage21;
			barcodeExceptionMessage21.Code = BarcodeExceptionCode.AztecReadLocked;
			barcodeExceptionMessage21.Message = "Barcode Read Aztec is locked";
			BarcodeExceptionMessages.Messages[20] = barcodeExceptionMessage21;
			BarcodeExceptionMessage barcodeExceptionMessage22;
			barcodeExceptionMessage22.Code = BarcodeExceptionCode.AztecWriteLocked;
			barcodeExceptionMessage22.Message = "Barcode Write Aztec is locked";
			BarcodeExceptionMessages.Messages[21] = barcodeExceptionMessage22;
			BarcodeExceptionMessage barcodeExceptionMessage23;
			barcodeExceptionMessage23.Code = BarcodeExceptionCode.MaxiReadLocked;
			barcodeExceptionMessage23.Message = "Barcode Read Maxi is locked";
			BarcodeExceptionMessages.Messages[22] = barcodeExceptionMessage23;
			BarcodeExceptionMessage barcodeExceptionMessage24;
			barcodeExceptionMessage24.Code = BarcodeExceptionCode.MaxiWriteLocked;
			barcodeExceptionMessage24.Message = "Barcode Write Maxi is locked";
			BarcodeExceptionMessages.Messages[23] = barcodeExceptionMessage24;
			BarcodeExceptionMessage barcodeExceptionMessage25;
			barcodeExceptionMessage25.Code = BarcodeExceptionCode.MicroQrReadLocked;
			barcodeExceptionMessage25.Message = "Barcode Read MicroQR is locked";
			BarcodeExceptionMessages.Messages[24] = barcodeExceptionMessage25;
			BarcodeExceptionMessage barcodeExceptionMessage26;
			barcodeExceptionMessage26.Code = BarcodeExceptionCode.MicroQrWriteLocked;
			barcodeExceptionMessage26.Message = "Barcode Write MicroQR is locked";
			BarcodeExceptionMessages.Messages[25] = barcodeExceptionMessage26;
			BarcodeExceptionMessage barcodeExceptionMessage27;
			barcodeExceptionMessage27.Code = BarcodeExceptionCode.DllNotFound;
			barcodeExceptionMessage27.Message = "Barcode Engine assembly not found";
			BarcodeExceptionMessages.Messages[26] = barcodeExceptionMessage27;
			BarcodeExceptionMessage barcodeExceptionMessage28;
			barcodeExceptionMessage28.Code = BarcodeExceptionCode.InvalidXModule;
			barcodeExceptionMessage28.Message = "Barcode Module size should be between 0 and 100";
			BarcodeExceptionMessages.Messages[27] = barcodeExceptionMessage28;
		}

		// Token: 0x040007E7 RID: 2023
		public static BarcodeExceptionMessage[] Messages = new BarcodeExceptionMessage[28];
	}
}
