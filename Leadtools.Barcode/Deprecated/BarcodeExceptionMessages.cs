using System;

namespace Leadtools.Barcode.Deprecated
{
	// Token: 0x020001F9 RID: 505
	internal sealed class BarcodeExceptionMessages
	{
		// Token: 0x06000337 RID: 823 RVA: 0x00004F8C File Offset: 0x0000438C
		// Note: this type is marked as 'beforefieldinit'.
		static BarcodeExceptionMessages()
		{
			BarcodeExceptionMessage barcodeExceptionMessage;
			barcodeExceptionMessage.Code = BarcodeExceptionCode.DigitCheck;
			barcodeExceptionMessage.Message = "Invalid error check digit";
			BarcodeExceptionMessages.Messages[0] = barcodeExceptionMessage;
			BarcodeExceptionMessage barcodeExceptionMessage2;
			barcodeExceptionMessage2.Code = BarcodeExceptionCode.InvalidType;
			barcodeExceptionMessage2.Message = "Invalid barcode type";
			BarcodeExceptionMessages.Messages[1] = barcodeExceptionMessage2;
			BarcodeExceptionMessage barcodeExceptionMessage3;
			barcodeExceptionMessage3.Code = BarcodeExceptionCode.TextOutW;
			barcodeExceptionMessage3.Message = "Invalid barcode text out option";
			BarcodeExceptionMessages.Messages[2] = barcodeExceptionMessage3;
			BarcodeExceptionMessage barcodeExceptionMessage4;
			barcodeExceptionMessage4.Code = BarcodeExceptionCode.Width;
			barcodeExceptionMessage4.Message = "Invalid barcode width";
			BarcodeExceptionMessages.Messages[3] = barcodeExceptionMessage4;
			BarcodeExceptionMessage barcodeExceptionMessage5;
			barcodeExceptionMessage5.Code = BarcodeExceptionCode.Height;
			barcodeExceptionMessage5.Message = "Invalid barcode height";
			BarcodeExceptionMessages.Messages[4] = barcodeExceptionMessage5;
			BarcodeExceptionMessage barcodeExceptionMessage6;
			barcodeExceptionMessage6.Code = BarcodeExceptionCode.ToSmall;
			barcodeExceptionMessage6.Message = "Barcode string is too small";
			BarcodeExceptionMessages.Messages[5] = barcodeExceptionMessage6;
			BarcodeExceptionMessage barcodeExceptionMessage7;
			barcodeExceptionMessage7.Code = BarcodeExceptionCode.InvalidBarcodeString;
			barcodeExceptionMessage7.Message = "Invalid barcode string for a specified barcode type";
			BarcodeExceptionMessages.Messages[6] = barcodeExceptionMessage7;
			BarcodeExceptionMessage barcodeExceptionMessage8;
			barcodeExceptionMessage8.Code = BarcodeExceptionCode.NotFound;
			barcodeExceptionMessage8.Message = "No barcode recognition";
			BarcodeExceptionMessages.Messages[7] = barcodeExceptionMessage8;
			BarcodeExceptionMessage barcodeExceptionMessage9;
			barcodeExceptionMessage9.Code = BarcodeExceptionCode.Units;
			barcodeExceptionMessage9.Message = "Invalid barcode measurement unit";
			BarcodeExceptionMessages.Messages[8] = barcodeExceptionMessage9;
			BarcodeExceptionMessage barcodeExceptionMessage10;
			barcodeExceptionMessage10.Code = BarcodeExceptionCode.MultipleMaxCount;
			barcodeExceptionMessage10.Message = "Invalid multiple max count";
			BarcodeExceptionMessages.Messages[9] = barcodeExceptionMessage10;
			BarcodeExceptionMessage barcodeExceptionMessage11;
			barcodeExceptionMessage11.Code = BarcodeExceptionCode.Group;
			barcodeExceptionMessage11.Message = "Invalid barcode group";
			BarcodeExceptionMessages.Messages[10] = barcodeExceptionMessage11;
			BarcodeExceptionMessage barcodeExceptionMessage12;
			barcodeExceptionMessage12.Code = BarcodeExceptionCode.NoData;
			barcodeExceptionMessage12.Message = "Invalid BarcodeData object";
			BarcodeExceptionMessages.Messages[11] = barcodeExceptionMessage12;
			BarcodeExceptionMessage barcodeExceptionMessage13;
			barcodeExceptionMessage13.Code = BarcodeExceptionCode.NotFoundDuplicated;
			barcodeExceptionMessage13.Message = "No duplicated barcode";
			BarcodeExceptionMessages.Messages[12] = barcodeExceptionMessage13;
			BarcodeExceptionMessage barcodeExceptionMessage14;
			barcodeExceptionMessage14.Code = BarcodeExceptionCode.LastDuplicated;
			barcodeExceptionMessage14.Message = "Reached the last duplicated barcode";
			BarcodeExceptionMessages.Messages[13] = barcodeExceptionMessage14;
			BarcodeExceptionMessage barcodeExceptionMessage15;
			barcodeExceptionMessage15.Code = BarcodeExceptionCode.StringLength;
			barcodeExceptionMessage15.Message = "Invalid barcode data string length";
			BarcodeExceptionMessages.Messages[14] = barcodeExceptionMessage15;
			BarcodeExceptionMessage barcodeExceptionMessage16;
			barcodeExceptionMessage16.Code = BarcodeExceptionCode.Location;
			barcodeExceptionMessage16.Message = "Invalid barcode area location";
			BarcodeExceptionMessages.Messages[15] = barcodeExceptionMessage16;
			BarcodeExceptionMessage barcodeExceptionMessage17;
			barcodeExceptionMessage17.Code = BarcodeExceptionCode.Barcode1dLocked;
			barcodeExceptionMessage17.Message = "Barcode 1D is locked";
			BarcodeExceptionMessages.Messages[16] = barcodeExceptionMessage17;
			BarcodeExceptionMessage barcodeExceptionMessage18;
			barcodeExceptionMessage18.Code = BarcodeExceptionCode.Barcode2dReadLocked;
			barcodeExceptionMessage18.Message = "Barcode Read 2D (CodeOne) is locked";
			BarcodeExceptionMessages.Messages[17] = barcodeExceptionMessage18;
			BarcodeExceptionMessage barcodeExceptionMessage19;
			barcodeExceptionMessage19.Code = BarcodeExceptionCode.Barcode2dWriteLocked;
			barcodeExceptionMessage19.Message = "Barcode Write 2D (CodeOne) is locked";
			BarcodeExceptionMessages.Messages[18] = barcodeExceptionMessage19;
			BarcodeExceptionMessage barcodeExceptionMessage20;
			barcodeExceptionMessage20.Code = BarcodeExceptionCode.PdfReadLocked;
			barcodeExceptionMessage20.Message = "Barcode Read PDF is locked";
			BarcodeExceptionMessages.Messages[19] = barcodeExceptionMessage20;
			BarcodeExceptionMessage barcodeExceptionMessage21;
			barcodeExceptionMessage21.Code = BarcodeExceptionCode.PdfWriteLocked;
			barcodeExceptionMessage21.Message = "Barcode Write PDF is locked";
			BarcodeExceptionMessages.Messages[20] = barcodeExceptionMessage21;
			BarcodeExceptionMessage barcodeExceptionMessage22;
			barcodeExceptionMessage22.Code = BarcodeExceptionCode.FoundCorrupt;
			barcodeExceptionMessage22.Message = "Barcode PDF417 symbol is found but cannot read successfully";
			BarcodeExceptionMessages.Messages[21] = barcodeExceptionMessage22;
			BarcodeExceptionMessage barcodeExceptionMessage23;
			barcodeExceptionMessage23.Code = BarcodeExceptionCode.DatamatrixReadLocked;
			barcodeExceptionMessage23.Message = "Barcode Read Datamatrix is locked";
			BarcodeExceptionMessages.Messages[22] = barcodeExceptionMessage23;
			BarcodeExceptionMessage barcodeExceptionMessage24;
			barcodeExceptionMessage24.Code = BarcodeExceptionCode.DatamatrixWriteLocked;
			barcodeExceptionMessage24.Message = "Barcode Write Datamatrix is locked";
			BarcodeExceptionMessages.Messages[23] = barcodeExceptionMessage24;
			BarcodeExceptionMessage barcodeExceptionMessage25;
			barcodeExceptionMessage25.Code = BarcodeExceptionCode.QrReadLocked;
			barcodeExceptionMessage25.Message = "Barcode Read QR is locked";
			BarcodeExceptionMessages.Messages[24] = barcodeExceptionMessage25;
			BarcodeExceptionMessage barcodeExceptionMessage26;
			barcodeExceptionMessage26.Code = BarcodeExceptionCode.QrWriteLocked;
			barcodeExceptionMessage26.Message = "Barcode Write QR is locked";
			BarcodeExceptionMessages.Messages[25] = barcodeExceptionMessage26;
			BarcodeExceptionMessage barcodeExceptionMessage27;
			barcodeExceptionMessage27.Code = BarcodeExceptionCode.DllNotFound;
			barcodeExceptionMessage27.Message = "Barcode Engine assembly not found";
			BarcodeExceptionMessages.Messages[26] = barcodeExceptionMessage27;
			BarcodeExceptionMessage barcodeExceptionMessage28;
			barcodeExceptionMessage28.Code = BarcodeExceptionCode.XModule;
			barcodeExceptionMessage28.Message = "Barcode Module size should be greater or equal to 0";
			BarcodeExceptionMessages.Messages[27] = barcodeExceptionMessage28;
		}

		// Token: 0x040005D9 RID: 1497
		public static BarcodeExceptionMessage[] Messages = new BarcodeExceptionMessage[28];
	}
}
