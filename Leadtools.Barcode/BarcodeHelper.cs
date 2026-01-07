using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

namespace Leadtools.Barcode
{
	// Token: 0x0200022F RID: 559
	internal static class BarcodeHelper
	{
		// Token: 0x060005A7 RID: 1447 RVA: 0x0000C204 File Offset: 0x0000B604
		public static void Dispose(IDisposable disposable)
		{
			if (disposable != null)
			{
				disposable.Dispose();
			}
		}

		// Token: 0x060005A8 RID: 1448 RVA: 0x0000C21C File Offset: 0x0000B61C
		public static Type GetBarcodeDataType(BarcodeSymbology symbology)
		{
			if (symbology == BarcodeSymbology.Unknown)
			{
				throw new ArgumentException("Invalid symbology: " + ((BarcodeSymbology)BarcodeSymbology.Unknown).ToString(), "symbology");
			}
			Type type = BarcodeHelper._symbologyData[(int)symbology].DataType;
			if (type == null)
			{
				type = typeof(BarcodeData);
			}
			return type;
		}

		// Token: 0x060005A9 RID: 1449 RVA: 0x0000C278 File Offset: 0x0000B678
		public static Type GetBarcodeReadOptionsType(BarcodeSymbology symbology)
		{
			if (symbology == BarcodeSymbology.Unknown)
			{
				throw new ArgumentException("Invalid symbology: " + ((BarcodeSymbology)BarcodeSymbology.Unknown).ToString(), "symbology");
			}
			Type type = BarcodeHelper._symbologyData[(int)symbology].ReadOptionsType;
			if (type == null)
			{
				type = typeof(OneDBarcodeReadOptions);
			}
			return type;
		}

		// Token: 0x060005AA RID: 1450 RVA: 0x0000C2D4 File Offset: 0x0000B6D4
		public static Type GetBarcodeWriteOptionsType(BarcodeSymbology symbology)
		{
			Type type = BarcodeHelper._symbologyData[(int)symbology].WriteOptionsType;
			if (type == null)
			{
				type = typeof(OneDBarcodeWriteOptions);
			}
			return type;
		}

		// Token: 0x060005AB RID: 1451 RVA: 0x0000C304 File Offset: 0x0000B704
		public static BarcodeData CreateDefaultBarcodeData(BarcodeSymbology symbology)
		{
			if (symbology == BarcodeSymbology.Unknown)
			{
				throw new ArgumentException("Invalid symbology: " + ((BarcodeSymbology)BarcodeSymbology.Unknown).ToString(), "symbology");
			}
			string defaultValue = BarcodeHelper._symbologyData[(int)symbology].DefaultValue;
			if (defaultValue != null)
			{
				return new BarcodeData(symbology, defaultValue);
			}
			switch (symbology)
			{
			case BarcodeSymbology.PDF417:
				return new PDF417BarcodeData();
			case BarcodeSymbology.MicroPDF417:
				return new MicroPDF417BarcodeData();
			case BarcodeSymbology.Datamatrix:
				return new DatamatrixBarcodeData();
			case BarcodeSymbology.QR:
				return new QRBarcodeData();
			case BarcodeSymbology.Aztec:
				return new AztecBarcodeData();
			case BarcodeSymbology.Maxi:
				return new MaxiBarcodeData();
			case BarcodeSymbology.MicroQR:
				return new MicroQRBarcodeData();
			default:
				throw new ArgumentException("Invalid symbology: " + ((BarcodeSymbology)symbology).ToString(), "symbology");
			}
		}

		// Token: 0x060005AC RID: 1452 RVA: 0x0000C3E0 File Offset: 0x0000B7E0
		public static string GetSymbologyFriendlyName(BarcodeSymbology symbology)
		{
			if (symbology == BarcodeSymbology.Unknown)
			{
				throw new ArgumentException("Unsupported symbology: " + ((BarcodeSymbology)BarcodeSymbology.Unknown).ToString(), "symbology");
			}
			return BarcodeHelper._symbologyFriendlyNames[(int)symbology];
		}

		// Token: 0x060005AD RID: 1453 RVA: 0x0000C424 File Offset: 0x0000B824
		public static string SerializeObject(object o)
		{
			if (o != null && o.GetType().IsSerializable)
			{
				using (MemoryStream memoryStream = new MemoryStream())
				{
					new BinaryFormatter().Serialize(memoryStream, o);
					byte[] buffer = memoryStream.GetBuffer();
					return Convert.ToBase64String(buffer, 0, buffer.Length, Base64FormattingOptions.InsertLineBreaks);
				}
			}
			return null;
		}

		// Token: 0x060005AE RID: 1454 RVA: 0x0000C490 File Offset: 0x0000B890
		public static object DeserializeObject(string s)
		{
			object result;
			try
			{
				MemoryStream memoryStream = new MemoryStream(Convert.FromBase64String(s));
				try
				{
					return new BinaryFormatter().Deserialize(memoryStream);
				}
				finally
				{
					BarcodeHelper.Dispose(memoryStream);
				}
			}
			catch (Exception)
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060005AF RID: 1455 RVA: 0x000090C4 File Offset: 0x000084C4
		// Note: this type is marked as 'beforefieldinit'.
		static BarcodeHelper()
		{
			BarcodeHelper.SymbologyData symbologyData = new BarcodeHelper.SymbologyData(null, null, null, null);
			BarcodeHelper._symbologyData[0] = symbologyData;
			BarcodeHelper.SymbologyData symbologyData2 = new BarcodeHelper.SymbologyData("012345678901", null, null, null);
			BarcodeHelper._symbologyData[1] = symbologyData2;
			BarcodeHelper.SymbologyData symbologyData3 = new BarcodeHelper.SymbologyData("0123456", null, null, null);
			BarcodeHelper._symbologyData[2] = symbologyData3;
			BarcodeHelper.SymbologyData symbologyData4 = new BarcodeHelper.SymbologyData("01234567890", null, null, null);
			BarcodeHelper._symbologyData[3] = symbologyData4;
			BarcodeHelper.SymbologyData symbologyData5 = new BarcodeHelper.SymbologyData("012345", null, null, null);
			BarcodeHelper._symbologyData[4] = symbologyData5;
			BarcodeHelper.SymbologyData symbologyData6 = new BarcodeHelper.SymbologyData("CODE 3 OF 9", null, null, null);
			BarcodeHelper._symbologyData[5] = symbologyData6;
			BarcodeHelper.SymbologyData symbologyData7 = new BarcodeHelper.SymbologyData("Code 128", null, null, null);
			BarcodeHelper._symbologyData[6] = symbologyData7;
			BarcodeHelper.SymbologyData symbologyData8 = new BarcodeHelper.SymbologyData("123456", null, null, null);
			BarcodeHelper._symbologyData[7] = symbologyData8;
			BarcodeHelper.SymbologyData symbologyData9 = new BarcodeHelper.SymbologyData("1234567890", null, null, null);
			BarcodeHelper._symbologyData[8] = symbologyData9;
			BarcodeHelper.SymbologyData symbologyData10 = new BarcodeHelper.SymbologyData("1234567", null, null, null);
			BarcodeHelper._symbologyData[9] = symbologyData10;
			BarcodeHelper.SymbologyData symbologyData11 = new BarcodeHelper.SymbologyData("Code 93", null, null, null);
			BarcodeHelper._symbologyData[10] = symbologyData11;
			BarcodeHelper.SymbologyData symbologyData12 = new BarcodeHelper.SymbologyData("01234", null, null, null);
			BarcodeHelper._symbologyData[11] = symbologyData12;
			BarcodeHelper.SymbologyData symbologyData13 = new BarcodeHelper.SymbologyData("12", null, null, null);
			BarcodeHelper._symbologyData[12] = symbologyData13;
			BarcodeHelper.SymbologyData symbologyData14 = new BarcodeHelper.SymbologyData("124578", null, null, null);
			BarcodeHelper._symbologyData[13] = symbologyData14;
			BarcodeHelper.SymbologyData symbologyData15 = new BarcodeHelper.SymbologyData("124578", null, null, null);
			BarcodeHelper._symbologyData[14] = symbologyData15;
			BarcodeHelper.SymbologyData symbologyData16 = new BarcodeHelper.SymbologyData("123456", null, null, null);
			BarcodeHelper._symbologyData[15] = symbologyData16;
			BarcodeHelper.SymbologyData symbologyData17 = new BarcodeHelper.SymbologyData("1234567890123", null, null, null);
			BarcodeHelper._symbologyData[16] = symbologyData17;
			BarcodeHelper.SymbologyData symbologyData18 = new BarcodeHelper.SymbologyData("0001234567890", null, null, null);
			BarcodeHelper._symbologyData[17] = symbologyData18;
			BarcodeHelper.SymbologyData symbologyData19 = new BarcodeHelper.SymbologyData("(01)90012345678908(3202)000156", null, null, null);
			BarcodeHelper._symbologyData[18] = symbologyData19;
			BarcodeHelper.SymbologyData symbologyData20 = new BarcodeHelper.SymbologyData("1100", null, typeof(PatchCodeBarcodeReadOptions), typeof(PatchCodeBarcodeWriteOptions));
			BarcodeHelper._symbologyData[19] = symbologyData20;
			BarcodeHelper.SymbologyData symbologyData21 = new BarcodeHelper.SymbologyData("123456789", null, typeof(PostNetPlanetBarcodeReadOptions), typeof(PostNetPlanetBarcodeWriteOptions));
			BarcodeHelper._symbologyData[20] = symbologyData21;
			BarcodeHelper.SymbologyData symbologyData22 = new BarcodeHelper.SymbologyData("12345678901", null, typeof(PostNetPlanetBarcodeReadOptions), typeof(PostNetPlanetBarcodeWriteOptions));
			BarcodeHelper._symbologyData[21] = symbologyData22;
			BarcodeHelper.SymbologyData symbologyData23 = new BarcodeHelper.SymbologyData("11-12345678", null, typeof(FourStateBarcodeReadOptions), typeof(FourStateBarcodeWriteOptions));
			BarcodeHelper._symbologyData[22] = symbologyData23;
			BarcodeHelper.SymbologyData symbologyData24 = new BarcodeHelper.SymbologyData("123456789", null, typeof(FourStateBarcodeReadOptions), typeof(FourStateBarcodeWriteOptions));
			BarcodeHelper._symbologyData[23] = symbologyData24;
			BarcodeHelper.SymbologyData symbologyData25 = new BarcodeHelper.SymbologyData("0123456709498765432101234567891", null, typeof(FourStateBarcodeReadOptions), typeof(FourStateBarcodeWriteOptions));
			BarcodeHelper._symbologyData[24] = symbologyData25;
			BarcodeHelper.SymbologyData symbologyData26 = new BarcodeHelper.SymbologyData("1234567890123", null, typeof(GS1DatabarStackedBarcodeReadOptions), typeof(GS1DatabarStackedBarcodeWriteOptions));
			BarcodeHelper._symbologyData[25] = symbologyData26;
			BarcodeHelper.SymbologyData symbologyData27 = new BarcodeHelper.SymbologyData("(01)00012345678905(10)ABC123", null, typeof(GS1DatabarStackedBarcodeReadOptions), typeof(GS1DatabarStackedBarcodeWriteOptions));
			BarcodeHelper._symbologyData[26] = symbologyData27;
			BarcodeHelper.SymbologyData symbologyData28 = new BarcodeHelper.SymbologyData(null, typeof(PDF417BarcodeData), typeof(PDF417BarcodeReadOptions), typeof(PDF417BarcodeWriteOptions));
			BarcodeHelper._symbologyData[27] = symbologyData28;
			BarcodeHelper.SymbologyData symbologyData29 = new BarcodeHelper.SymbologyData(null, typeof(MicroPDF417BarcodeData), typeof(MicroPDF417BarcodeReadOptions), typeof(MicroPDF417BarcodeWriteOptions));
			BarcodeHelper._symbologyData[28] = symbologyData29;
			BarcodeHelper.SymbologyData symbologyData30 = new BarcodeHelper.SymbologyData(null, typeof(DatamatrixBarcodeData), typeof(DatamatrixBarcodeReadOptions), typeof(DatamatrixBarcodeWriteOptions));
			BarcodeHelper._symbologyData[29] = symbologyData30;
			BarcodeHelper.SymbologyData symbologyData31 = new BarcodeHelper.SymbologyData(null, typeof(QRBarcodeData), typeof(QRBarcodeReadOptions), typeof(QRBarcodeWriteOptions));
			BarcodeHelper._symbologyData[30] = symbologyData31;
			BarcodeHelper.SymbologyData symbologyData32 = new BarcodeHelper.SymbologyData(null, typeof(AztecBarcodeData), typeof(AztecBarcodeReadOptions), typeof(AztecBarcodeWriteOptions));
			BarcodeHelper._symbologyData[31] = symbologyData32;
			BarcodeHelper.SymbologyData symbologyData33 = new BarcodeHelper.SymbologyData(null, typeof(MaxiBarcodeData), typeof(MaxiBarcodeReadOptions), typeof(MaxiBarcodeWriteOptions));
			BarcodeHelper._symbologyData[32] = symbologyData33;
			BarcodeHelper.SymbologyData symbologyData34 = new BarcodeHelper.SymbologyData(null, typeof(MicroQRBarcodeData), typeof(MicroQRBarcodeReadOptions), typeof(MicroQRBarcodeWriteOptions));
			BarcodeHelper._symbologyData[33] = symbologyData34;
			BarcodeHelper._symbologyFriendlyNames = new string[34];
			string text = "Unknown";
			BarcodeHelper._symbologyFriendlyNames[0] = text;
			string text2 = "EAN-13";
			BarcodeHelper._symbologyFriendlyNames[1] = text2;
			string text3 = "EAN-8";
			BarcodeHelper._symbologyFriendlyNames[2] = text3;
			string text4 = "UPC-A";
			BarcodeHelper._symbologyFriendlyNames[3] = text4;
			string text5 = "UPC-E";
			BarcodeHelper._symbologyFriendlyNames[4] = text5;
			string text6 = "Code 3 Of 9";
			BarcodeHelper._symbologyFriendlyNames[5] = text6;
			string text7 = "Code 128";
			BarcodeHelper._symbologyFriendlyNames[6] = text7;
			string text8 = "Code Interleaved 2 Of 5";
			BarcodeHelper._symbologyFriendlyNames[7] = text8;
			string text9 = "CODABAR";
			BarcodeHelper._symbologyFriendlyNames[8] = text9;
			string text10 = "UCC/EAN 128";
			BarcodeHelper._symbologyFriendlyNames[9] = text10;
			string text11 = "Code 93";
			BarcodeHelper._symbologyFriendlyNames[10] = text11;
			string text12 = "EAN-EXT-5";
			BarcodeHelper._symbologyFriendlyNames[11] = text12;
			string text13 = "EAN-EXT-2";
			BarcodeHelper._symbologyFriendlyNames[12] = text13;
			string text14 = "MSI";
			BarcodeHelper._symbologyFriendlyNames[13] = text14;
			string text15 = "Code 11";
			BarcodeHelper._symbologyFriendlyNames[14] = text15;
			string text16 = "Code Standard 2 Of 5";
			BarcodeHelper._symbologyFriendlyNames[15] = text16;
			string text17 = "GS1 Databar";
			BarcodeHelper._symbologyFriendlyNames[16] = text17;
			string text18 = "GS1 Databar Limited";
			BarcodeHelper._symbologyFriendlyNames[17] = text18;
			string text19 = "GS1 Databar Expanded";
			BarcodeHelper._symbologyFriendlyNames[18] = text19;
			string text20 = "Patch Code";
			BarcodeHelper._symbologyFriendlyNames[19] = text20;
			string text21 = "POSTNET";
			BarcodeHelper._symbologyFriendlyNames[20] = text21;
			string text22 = "Planet";
			BarcodeHelper._symbologyFriendlyNames[21] = text22;
			string text23 = "Australian Post 4State";
			BarcodeHelper._symbologyFriendlyNames[22] = text23;
			string text24 = "Royal Mail (RM4SCC)";
			BarcodeHelper._symbologyFriendlyNames[23] = text24;
			string text25 = "USPS OneCode Intelligent Mail";
			BarcodeHelper._symbologyFriendlyNames[24] = text25;
			string text26 = "GS1 Databar Stacked";
			BarcodeHelper._symbologyFriendlyNames[25] = text26;
			string text27 = "GS1 Databar Expanded Stacked";
			BarcodeHelper._symbologyFriendlyNames[26] = text27;
			string text28 = "PDF417";
			BarcodeHelper._symbologyFriendlyNames[27] = text28;
			string text29 = "MicroPDF417";
			BarcodeHelper._symbologyFriendlyNames[28] = text29;
			string text30 = "Datamatrix";
			BarcodeHelper._symbologyFriendlyNames[29] = text30;
			string text31 = "QR";
			BarcodeHelper._symbologyFriendlyNames[30] = text31;
			string text32 = "Aztec";
			BarcodeHelper._symbologyFriendlyNames[31] = text32;
			string text33 = "Maxi";
			BarcodeHelper._symbologyFriendlyNames[32] = text33;
			string text34 = "MicroQR";
			BarcodeHelper._symbologyFriendlyNames[33] = text34;
		}

		// Token: 0x040006AB RID: 1707
		private static readonly BarcodeHelper.SymbologyData[] _symbologyData = new BarcodeHelper.SymbologyData[34];

		// Token: 0x040006AC RID: 1708
		private static readonly string[] _symbologyFriendlyNames;

		// Token: 0x02000230 RID: 560
		private struct SymbologyData
		{
			// Token: 0x060005B0 RID: 1456 RVA: 0x00009098 File Offset: 0x00008498
			public SymbologyData(string defaultValue, Type dataType, Type readOptionsType, Type writeOptionsType)
			{
				this.DefaultValue = defaultValue;
				this.DataType = dataType;
				this.ReadOptionsType = readOptionsType;
				this.WriteOptionsType = writeOptionsType;
			}

			// Token: 0x040006AD RID: 1709
			public string DefaultValue;

			// Token: 0x040006AE RID: 1710
			public Type DataType;

			// Token: 0x040006AF RID: 1711
			public Type ReadOptionsType;

			// Token: 0x040006B0 RID: 1712
			public Type WriteOptionsType;
		}
	}
}
