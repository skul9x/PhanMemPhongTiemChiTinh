using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using Leadtools.Forms;
using Leadtools.Internal;

namespace Leadtools.Barcode
{
	// Token: 0x02000247 RID: 583
	public sealed class BarcodeWriter
	{
		// Token: 0x060005E9 RID: 1513 RVA: 0x0000B5D4 File Offset: 0x0000A9D4
		public BarcodeSymbology[] GetAvailableSymbologies()
		{
			List<BarcodeSymbology> list = new List<BarcodeSymbology>();
			if (!RasterSupport.IsLocked(RasterSupportType.Barcodes1D) && <Module>.LoadBarcodeWriteDll((BarcodeDllType)0) == 1)
			{
				list.AddRange(new OneDBarcodeWriteOptions().GetSupportedSymbologies());
				list.AddRange(new FourStateBarcodeWriteOptions().GetSupportedSymbologies());
				list.AddRange(new GS1DatabarStackedBarcodeWriteOptions().GetSupportedSymbologies());
				list.AddRange(new PatchCodeBarcodeWriteOptions().GetSupportedSymbologies());
				list.AddRange(new PostNetPlanetBarcodeWriteOptions().GetSupportedSymbologies());
			}
			if (!RasterSupport.IsLocked(RasterSupportType.Barcodes2D) && <Module>.LoadBarcodeWriteDll((BarcodeDllType)1) == 1)
			{
				list.AddRange(new PDF417BarcodeWriteOptions().GetSupportedSymbologies());
				list.AddRange(new MicroPDF417BarcodeWriteOptions().GetSupportedSymbologies());
			}
			if (!RasterSupport.IsLocked(RasterSupportType.Barcodes2D) && <Module>.LoadBarcodeWriteDll((BarcodeDllType)2) == 1)
			{
				list.AddRange(new DatamatrixBarcodeWriteOptions().GetSupportedSymbologies());
			}
			if (!RasterSupport.IsLocked(RasterSupportType.Barcodes2D) && <Module>.LoadBarcodeWriteDll((BarcodeDllType)3) == 1)
			{
				list.AddRange(new QRBarcodeWriteOptions().GetSupportedSymbologies());
			}
			if (!RasterSupport.IsLocked(RasterSupportType.Barcodes2D) && <Module>.LoadBarcodeWriteDll((BarcodeDllType)4) == 1)
			{
				list.AddRange(new AztecBarcodeWriteOptions().GetSupportedSymbologies());
			}
			if (!RasterSupport.IsLocked(RasterSupportType.Barcodes2D) && <Module>.LoadBarcodeWriteDll((BarcodeDllType)5) == 1)
			{
				list.AddRange(new MaxiBarcodeWriteOptions().GetSupportedSymbologies());
			}
			if (!RasterSupport.IsLocked(RasterSupportType.Barcodes2D) && <Module>.LoadBarcodeWriteDll((BarcodeDllType)6) == 1)
			{
				list.AddRange(new MicroQRBarcodeWriteOptions().GetSupportedSymbologies());
			}
			return list.ToArray();
		}

		// Token: 0x060005EA RID: 1514 RVA: 0x0000B724 File Offset: 0x0000AB24
		public static Type GetBarcodeWriteOptionsType(BarcodeSymbology symbology)
		{
			return BarcodeHelper.GetBarcodeWriteOptionsType(symbology);
		}

		// Token: 0x060005EB RID: 1515 RVA: 0x0000B738 File Offset: 0x0000AB38
		internal BarcodeWriter(BarcodeEngine engine)
		{
			this._engine = engine;
			base..ctor();
			this._defaultOptions = new BarcodeWriteOptions[]
			{
				new OneDBarcodeWriteOptions(),
				new QRBarcodeWriteOptions(),
				new PDF417BarcodeWriteOptions(),
				new MicroPDF417BarcodeWriteOptions(),
				new DatamatrixBarcodeWriteOptions(),
				new FourStateBarcodeWriteOptions(),
				new PostNetPlanetBarcodeWriteOptions(),
				new GS1DatabarStackedBarcodeWriteOptions(),
				new PatchCodeBarcodeWriteOptions(),
				new AztecBarcodeWriteOptions(),
				new MaxiBarcodeWriteOptions(),
				new MicroQRBarcodeWriteOptions()
			};
		}

		// Token: 0x060005EC RID: 1516 RVA: 0x00009F7C File Offset: 0x0000937C
		private BarcodeWriter()
		{
		}

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x060005ED RID: 1517 RVA: 0x00009F90 File Offset: 0x00009390
		public BarcodeEngine Engine
		{
			get
			{
				return this._engine;
			}
		}

		// Token: 0x060005EE RID: 1518 RVA: 0x0000B7F4 File Offset: 0x0000ABF4
		public void LoadOptions(Stream stream)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			BarcodeSerializer.LoadWriteOptionsArray(this._defaultOptions, null, stream);
		}

		// Token: 0x060005EF RID: 1519 RVA: 0x0000B7C4 File Offset: 0x0000ABC4
		public void LoadOptions(string fileName)
		{
			if (fileName == null)
			{
				throw new ArgumentNullException("fileName");
			}
			BarcodeSerializer.LoadWriteOptionsArray(this._defaultOptions, fileName, null);
		}

		// Token: 0x060005F0 RID: 1520 RVA: 0x0000B84C File Offset: 0x0000AC4C
		public void SaveOptions(Stream stream)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			BarcodeSerializer.SaveWriteOptionsArray(this._defaultOptions, null, stream);
		}

		// Token: 0x060005F1 RID: 1521 RVA: 0x0000B81C File Offset: 0x0000AC1C
		public void SaveOptions(string fileName)
		{
			if (fileName == null)
			{
				throw new ArgumentNullException("fileName");
			}
			BarcodeSerializer.SaveWriteOptionsArray(this._defaultOptions, fileName, null);
		}

		// Token: 0x060005F2 RID: 1522 RVA: 0x00009FA4 File Offset: 0x000093A4
		public BarcodeWriteOptions[] GetAllDefaultOptions()
		{
			return this._defaultOptions;
		}

		// Token: 0x060005F3 RID: 1523 RVA: 0x0000B874 File Offset: 0x0000AC74
		public BarcodeWriteOptions GetDefaultOptions(BarcodeSymbology symbology)
		{
			if (symbology == BarcodeSymbology.Unknown)
			{
				throw new ArgumentException("Cannot be of type 'Unknown'", "symbology");
			}
			BarcodeWriteOptions options = BarcodeWriter.GetOptions(symbology, this._defaultOptions);
			if (options == null)
			{
				throw new InvalidOperationException("Could not find options for symbology: " + ((BarcodeSymbology)symbology).ToString());
			}
			return options;
		}

		// Token: 0x060005F4 RID: 1524 RVA: 0x0000B8CC File Offset: 0x0000ACCC
		private static BarcodeWriteOptions GetOptions(BarcodeSymbology symbology, BarcodeWriteOptions[] options)
		{
			int num = 0;
			if (0 < options.Length)
			{
				do
				{
					BarcodeWriteOptions barcodeWriteOptions = options[num];
					BarcodeSymbology[] supportedSymbologies = barcodeWriteOptions.GetSupportedSymbologies();
					int num2 = 0;
					int num3 = supportedSymbologies.Length;
					if (0 < num3)
					{
						while (supportedSymbologies[num2] != symbology)
						{
							num2++;
							if (num2 >= num3)
							{
								goto IL_2B;
							}
						}
						return barcodeWriteOptions;
					}
					IL_2B:
					num++;
				}
				while (num < options.Length);
			}
			return null;
		}

		// Token: 0x060005F5 RID: 1525 RVA: 0x0000B914 File Offset: 0x0000AD14
		public unsafe void CalculateBarcodeDataBounds(LogicalRectangle writeBounds, int xResolution, int yResolution, BarcodeData data, BarcodeWriteOptions options)
		{
			if (xResolution < 0)
			{
				throw new ArgumentOutOfRangeException("xResolution", "Must be a value greater than or equal to 0");
			}
			if (yResolution < 0)
			{
				throw new ArgumentOutOfRangeException("yResolution", "Must be a value greater than or equal to 0");
			}
			if (data == null)
			{
				throw new ArgumentNullException("data");
			}
			if (string.IsNullOrEmpty(data.Value))
			{
				throw new BarcodeException(BarcodeExceptionCode.InvalidBarcodeString);
			}
			if (options != null)
			{
				if (!options.IsSupportedSymbology(data.Symbology))
				{
					object[] args = new object[]
					{
						options.GetType().FullName,
						data.Symbology
					};
					throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, "Read options type '{0}' is not associated with barcode symbology '{1}'", args), "options");
				}
			}
			else
			{
				options = this.GetDefaultOptions(data.Symbology);
			}
			LeadRect leadRect = data.Bounds.ToRectangle((double)xResolution, (double)yResolution);
			_BITMAPHANDLE bitmaphandle = 0;
			initblk(ref bitmaphandle + 4, 0, 280L);
			int nHeight = leadRect.Bottom + 1;
			int nWidth = leadRect.Right + 1;
			int code = LtKrnExports.L_InitBitmap((void*)(&bitmaphandle), 284U, nWidth, nHeight, 1);
			RasterException.CheckErrorCode(code);
			xResolution = ((xResolution == 0) ? 96 : xResolution);
			yResolution = ((yResolution == 0) ? 96 : yResolution);
			*(ref bitmaphandle + 100) = xResolution;
			*(ref bitmaphandle + 104) = yResolution;
			*(ref bitmaphandle + 64) = 1;
			code = LtKrnExports.L_AllocateBitmap((void*)(&bitmaphandle), 1U);
			RasterException.CheckErrorCode(code);
			try
			{
				LeadRect writeBounds2;
				if (!writeBounds.IsEmpty)
				{
					writeBounds2 = writeBounds.ToRectangle((double)xResolution, (double)yResolution);
				}
				else
				{
					writeBounds2 = LeadRect.Empty;
				}
				code = this.DoWriteBarcode(&bitmaphandle, data, options, true, writeBounds2);
				BarcodeException.CheckErrorCode(code);
			}
			finally
			{
				if ((*(ref bitmaphandle + 48) & 1) != 0)
				{
					LtKrnExports.L_FreeBitmap((void*)(&bitmaphandle));
				}
			}
		}

		// Token: 0x060005F6 RID: 1526 RVA: 0x0000BAC8 File Offset: 0x0000AEC8
		public unsafe void WriteBarcode(RasterImage image, BarcodeData data, BarcodeWriteOptions options)
		{
			if (image == null)
			{
				throw new ArgumentNullException("image");
			}
			if (data == null)
			{
				throw new ArgumentNullException("data");
			}
			if (string.IsNullOrEmpty(data.Value))
			{
				throw new ArgumentNullException("Value");
			}
			if (options != null)
			{
				if (!options.IsSupportedSymbology(data.Symbology))
				{
					object[] args = new object[]
					{
						options.GetType().FullName,
						data.Symbology
					};
					throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, "Read options type '{0}' is not associated with barcode symbology '{1}'", args), "options");
				}
			}
			else
			{
				options = this.GetDefaultOptions(data.Symbology);
			}
			LogicalRectangle logicalRectangle = data.Bounds;
			if (logicalRectangle.Right < logicalRectangle.Left)
			{
				logicalRectangle = LogicalRectangle.FromLTRB(logicalRectangle.Right, logicalRectangle.Top, logicalRectangle.Left, logicalRectangle.Bottom, logicalRectangle.Unit);
			}
			if (logicalRectangle.Bottom < logicalRectangle.Top)
			{
				logicalRectangle = LogicalRectangle.FromLTRB(logicalRectangle.Left, logicalRectangle.Bottom, logicalRectangle.Right, logicalRectangle.Top, logicalRectangle.Unit);
			}
			image.DisableEvents();
			try
			{
				_BITMAPHANDLE* bitmapHandle = (_BITMAPHANDLE*)image.CurrentBitmapHandle.ToPointer();
				LeadRect empty = LeadRect.Empty;
				BarcodeException.CheckErrorCode(this.DoWriteBarcode(bitmapHandle, data, options, false, empty));
			}
			finally
			{
				image.UpdateCurrentBitmapHandle();
				image.EnableEvents();
				image.OnChanged(new RasterImageChangedEventArgs(RasterImageChangedFlags.Data));
			}
		}

		// Token: 0x060005F7 RID: 1527 RVA: 0x0000BC44 File Offset: 0x0000B044
		private unsafe int DoWriteBarcode(_BITMAPHANDLE* bitmapHandle, BarcodeData data, BarcodeWriteOptions options, [MarshalAs(UnmanagedType.U1)] bool calculateBoundsOnly, LeadRect writeBounds)
		{
			_tagBarCodeData tagBarCodeData = 0;
			initblk(ref tagBarCodeData + 4, 0, 64L);
			M2U.ToUnmanagedWriteBarcodeData(data, *(int*)(bitmapHandle + 100L / (long)sizeof(_BITMAPHANDLE)), *(int*)(bitmapHandle + 104L / (long)sizeof(_BITMAPHANDLE)), ref tagBarCodeData);
			uint num = 0U;
			_tagBarCodeColor tagBarCodeColor = 0;
			initblk(ref tagBarCodeColor + 4, 0, 8L);
			_tagBarCode1D tagBarCode1D = 0;
			initblk(ref tagBarCode1D + 4, 0, 40L);
			_tagBarCodeWritePDF tagBarCodeWritePDF = 0;
			initblk(ref tagBarCodeWritePDF + 4, 0, 20L);
			_tagBARCODEWRITEDM tagBARCODEWRITEDM = 0;
			initblk(ref tagBARCODEWRITEDM + 4, 0, 12L);
			_tagBARCODEWRITEQR tagBARCODEWRITEQR = 0;
			initblk(ref tagBARCODEWRITEQR + 4, 0, 20L);
			_tagBARCODEWRITEAZTEC tagBARCODEWRITEAZTEC = 0;
			initblk(ref tagBARCODEWRITEAZTEC + 4, 0, 28L);
			_tagBARCODEWRITEMAXI tagBARCODEWRITEMAXI = 0;
			initblk(ref tagBARCODEWRITEMAXI + 4, 0, 39L);
			_tagBARCODEWRITEMICROQR tagBARCODEWRITEMICROQR = 0;
			initblk(ref tagBARCODEWRITEMICROQR + 4, 0, 12L);
			M2U.ToUnmanagedWriteOptions(bitmapHandle, options, ref num, ref tagBarCodeColor, ref tagBarCode1D, ref tagBarCodeWritePDF, ref tagBARCODEWRITEDM, ref tagBARCODEWRITEQR, ref tagBARCODEWRITEAZTEC, ref tagBARCODEWRITEMAXI, ref tagBARCODEWRITEMICROQR);
			int result;
			try
			{
				tagRECT tagRECT = 0;
				initblk(ref tagRECT + 4, 0, 12L);
				if (!writeBounds.IsEmpty)
				{
					tagRECT = writeBounds.Left;
					*(ref tagRECT + 8) = writeBounds.Right;
					*(ref tagRECT + 4) = writeBounds.Top;
					*(ref tagRECT + 12) = writeBounds.Bottom;
				}
				tagRECT* ptr = ref calculateBoundsOnly ? ref tagRECT : 0L;
				_tagBARCODEWRITEMICROQR* ptr2 = ref (tagBARCODEWRITEMICROQR != 0) ? ref tagBARCODEWRITEMICROQR : 0L;
				_tagBARCODEWRITEMAXI* ptr3 = ref (tagBARCODEWRITEMAXI != 0) ? ref tagBARCODEWRITEMAXI : 0L;
				_tagBARCODEWRITEAZTEC* ptr4 = ref (tagBARCODEWRITEAZTEC != 0) ? ref tagBARCODEWRITEAZTEC : 0L;
				_tagBARCODEWRITEQR* ptr5 = ref (tagBARCODEWRITEQR != 0) ? ref tagBARCODEWRITEQR : 0L;
				_tagBARCODEWRITEDM* ptr6 = ref (tagBARCODEWRITEDM != 0) ? ref tagBARCODEWRITEDM : 0L;
				_tagBarCodeWritePDF* ptr7 = ref (tagBarCodeWritePDF != 0) ? ref tagBarCodeWritePDF : 0L;
				_tagBarCode1D* ptr8 = ref (tagBarCode1D != 0) ? ref tagBarCode1D : 0L;
				int num2 = <Module>.L_BarCodeWrite(bitmapHandle, &tagBarCodeData, &tagBarCodeColor, num, ptr8, ptr7, ptr6, ptr5, ptr4, ptr3, ptr2, ptr);
				if (num2 == 1)
				{
					if (!calculateBoundsOnly)
					{
						goto IL_1D6;
					}
					LogicalRectangle bounds = LogicalRectangle.FromLTRB(tagRECT, (double)(*(ref tagRECT + 4)), (double)(*(ref tagRECT + 8)), (double)(*(ref tagRECT + 12)), LogicalUnit.Pixel);
					data.Bounds = bounds;
				}
				if (calculateBoundsOnly)
				{
					goto IL_240;
				}
				IL_1D6:
				if (*(ref tagBarCodeData + 8) == 570425344 && tagBARCODEWRITEMAXI != null && (*(ref tagBARCODEWRITEMAXI + 8) == 570425346 || *(ref tagBARCODEWRITEMAXI + 8) == 570425347) && *(ref tagBarCodeData + 32) > 0 && *(ref tagBarCodeData + 36) != 0L)
				{
					byte[] array = new byte[*(ref tagBarCodeData + 32)];
					IntPtr source = new IntPtr(*(ref tagBarCodeData + 36));
					Marshal.Copy(source, array, 0, array.Length);
					data.SetData(array);
				}
				IL_240:
				result = num2;
			}
			finally
			{
				M2U.FreeUnmanagedWriteBarcodeData(ref tagBarCodeData);
			}
			return result;
		}

		// Token: 0x040007D3 RID: 2003
		private BarcodeEngine _engine;

		// Token: 0x040007D4 RID: 2004
		private BarcodeWriteOptions[] _defaultOptions;
	}
}
