using System;
using Leadtools.Internal;

namespace Leadtools.Barcode.Deprecated
{
	// Token: 0x02000204 RID: 516
	[Obsolete("The types inside Leadtools.Barcode.Deprecated are intended for backward compatibility only and will no longer be supported. Use Leadtools.Barcode instead.")]
	public class BarcodeEngine
	{
		// Token: 0x0600037E RID: 894 RVA: 0x000060AC File Offset: 0x000054AC
		[Obsolete("This method has been deprecated. You no longer have to call Startup or Shutdown to use the barcode engine.")]
		public static void Startup(BarcodeMajorTypeFlags flags)
		{
			BarcodeException.CheckErrorCode(<Module>.L_BarCodeInit((int)flags));
		}

		// Token: 0x0600037F RID: 895 RVA: 0x000060C4 File Offset: 0x000054C4
		[Obsolete("This method has been deprecated. You no longer have to call Startup or Shutdown to use the barcode engine.")]
		public static void Shutdown()
		{
			<Module>.L_BarCodeExit();
		}

		// Token: 0x06000380 RID: 896 RVA: 0x000060D8 File Offset: 0x000054D8
		public unsafe RasterCollection<BarcodeData> Read(RasterImage image, LeadRect searchRectangle, BarcodeSearchTypeFlags searchType, BarcodeUnit units, BarcodeReadFlags flags, int multipleMaxCount, Barcode1d code1d, BarcodeReadPdf codePdf, BarcodeColor codeColor)
		{
			if (image == null)
			{
				throw new ArgumentNullException("image");
			}
			_BITMAPHANDLE* ptr = (_BITMAPHANDLE*)image.CurrentBitmapHandle.ToPointer();
			tagRECT left = searchRectangle.Left;
			*(ref left + 4) = searchRectangle.Top;
			*(ref left + 8) = searchRectangle.Right;
			*(ref left + 12) = searchRectangle.Bottom;
			_tagBarCode1D tagBarCode1D;
			if (code1d != null)
			{
				IntPtr value = new IntPtr((void*)(&tagBarCode1D));
				code1d.ToUnmanaged(value);
			}
			_tagBarCodeReadPDF tagBarCodeReadPDF;
			if (codePdf != null)
			{
				IntPtr value2 = new IntPtr((void*)(&tagBarCodeReadPDF));
				codePdf.ToUnmanaged(value2);
			}
			_tagBarCodeColor tagBarCodeColor;
			if (codeColor != null)
			{
				IntPtr value3 = new IntPtr((void*)(&tagBarCodeColor));
				codeColor.ToUnmanaged(value3);
			}
			_tagBarCodeData* ptr2 = null;
			_tagBarCodeColor* ptr3 = ref (codeColor != null) ? ref tagBarCodeColor : 0L;
			_tagBarCodeReadPDF* ptr4 = ref (codePdf != null) ? ref tagBarCodeReadPDF : 0L;
			_tagBarCode1D* ptr5 = ref (code1d != null) ? ref tagBarCode1D : 0L;
			tagRECT* ptr6 = ref (!searchRectangle.IsEmpty) ? ref left : 0L;
			BarcodeException.CheckErrorCode(<Module>.L_BarCodeRead(ptr, ptr6, (uint)((int)searchType), (int)units, (uint)flags, multipleMaxCount, ptr5, ptr4, ptr3, &ptr2, 68U));
			int num = *(int*)(ptr2 + 48L / (long)sizeof(_tagBarCodeData));
			RasterCollection<BarcodeData> rasterCollection = new RasterCollection<BarcodeData>();
			if (0 < num)
			{
				long num2 = 0L;
				int num3 = num;
				do
				{
					BarcodeData barcodeData = new BarcodeData();
					IntPtr value4 = new IntPtr((void*)(num2 / (long)sizeof(_tagBarCodeData) + ptr2));
					barcodeData.FromUnmanaged(value4);
					rasterCollection.Add(barcodeData);
					num2 += 68L;
					num3 += -1;
				}
				while (num3 != 0);
			}
			int num4 = 0;
			if (0 < num)
			{
				do
				{
					rasterCollection[num4]._barcodesCollection = rasterCollection;
					num4++;
				}
				while (num4 < num);
			}
			<Module>.L_BarCodeFree(&ptr2);
			return rasterCollection;
		}

		// Token: 0x06000381 RID: 897 RVA: 0x00006240 File Offset: 0x00005640
		public unsafe void Write(RasterImage image, BarcodeData data, BarcodeColor codeColor, BarcodeWriteFlags flags, Barcode1d code1d, BarcodeWritePdf codePdf, BarcodeWriteDatamatrix codeDatamatrix, BarcodeWriteQr codeQr, LeadRect sizeRectangle)
		{
			if (image == null)
			{
				throw new ArgumentNullException("image");
			}
			if (data == null)
			{
				throw new ArgumentNullException("data");
			}
			_BITMAPHANDLE* ptr = (_BITMAPHANDLE*)image.CurrentBitmapHandle.ToPointer();
			tagRECT left;
			if (!sizeRectangle.IsEmpty)
			{
				left = sizeRectangle.Left;
				*(ref left + 4) = sizeRectangle.Top;
				*(ref left + 8) = sizeRectangle.Right;
				*(ref left + 12) = sizeRectangle.Bottom;
			}
			_tagBarCodeData tagBarCodeData;
			LtSystemExports.L_MemorySet((void*)(&tagBarCodeData), 0, 68UL);
			IntPtr value = new IntPtr((void*)(&tagBarCodeData));
			data.ToUnmanaged(value);
			try
			{
				_tagBarCode1D tagBarCode1D;
				if (code1d != null)
				{
					IntPtr value2 = new IntPtr((void*)(&tagBarCode1D));
					code1d.ToUnmanaged(value2);
				}
				_tagBarCodeColor tagBarCodeColor;
				if (codeColor != null)
				{
					IntPtr value3 = new IntPtr((void*)(&tagBarCodeColor));
					codeColor.ToUnmanaged(value3);
				}
				_tagBarCodeWritePDF tagBarCodeWritePDF;
				if (codePdf != null)
				{
					IntPtr value4 = new IntPtr((void*)(&tagBarCodeWritePDF));
					codePdf.ToUnmanaged(value4);
				}
				_tagBARCODEWRITEDM tagBARCODEWRITEDM;
				if (codeDatamatrix != null)
				{
					IntPtr value5 = new IntPtr((void*)(&tagBARCODEWRITEDM));
					codeDatamatrix.ToUnmanaged(value5);
				}
				_tagBARCODEWRITEQR tagBARCODEWRITEQR;
				if (codeQr != null)
				{
					IntPtr value6 = new IntPtr((void*)(&tagBARCODEWRITEQR));
					codeQr.ToUnmanaged(value6);
				}
				tagRECT* ptr2 = ref (!sizeRectangle.IsEmpty) ? ref left : 0L;
				_tagBARCODEWRITEQR* ptr3 = ref (codeQr != null) ? ref tagBARCODEWRITEQR : 0L;
				_tagBARCODEWRITEDM* ptr4 = ref (codeDatamatrix != null) ? ref tagBARCODEWRITEDM : 0L;
				_tagBarCodeWritePDF* ptr5 = ref (codePdf != null) ? ref tagBarCodeWritePDF : 0L;
				_tagBarCode1D* ptr6 = ref (code1d != null) ? ref tagBarCode1D : 0L;
				_tagBarCodeColor* ptr7 = ref (codeColor != null) ? ref tagBarCodeColor : 0L;
				BarcodeException.CheckErrorCode(<Module>.L_BarCodeWrite(ptr, &tagBarCodeData, ptr7, (uint)flags, ptr6, ptr5, ptr4, ptr3, null, null, null, ptr2));
			}
			finally
			{
				IntPtr value7 = new IntPtr((void*)(&tagBarCodeData));
				data.FreeData(value7);
				image.OnChanged(new RasterImageChangedEventArgs(RasterImageChangedFlags.Data));
			}
		}

		// Token: 0x06000382 RID: 898 RVA: 0x000063E4 File Offset: 0x000057E4
		public unsafe LeadRect CalculateBarcodeSize(int dpiX, int dpiY, BarcodeData data, BarcodeColor codeColor, BarcodeWriteFlags flags, Barcode1d code1d, BarcodeWritePdf codePdf, BarcodeWriteDatamatrix codeDatamatrix, BarcodeWriteQr codeQr)
		{
			if (data == null)
			{
				throw new ArgumentNullException("data");
			}
			LeadRect location = data.Location;
			LeadRect location2 = data.Location;
			int nHeight = location.Bottom + 1;
			int nWidth = location2.Right + 1;
			_BITMAPHANDLE bitmaphandle;
			LtKrnExports.L_InitBitmap((void*)(&bitmaphandle), 284U, nWidth, nHeight, 1);
			*(ref bitmaphandle + 100) = dpiX;
			*(ref bitmaphandle + 104) = dpiY;
			*(ref bitmaphandle + 64) = 1;
			LtKrnExports.L_AllocateBitmap((void*)(&bitmaphandle), 1U);
			tagRECT tagRECT = 0;
			initblk(ref tagRECT + 4, 0, 12L);
			LeadRect empty = LeadRect.Empty;
			_tagBarCodeData tagBarCodeData;
			LtSystemExports.L_MemorySet((void*)(&tagBarCodeData), 0, 68UL);
			IntPtr value = new IntPtr((void*)(&tagBarCodeData));
			data.ToUnmanaged(value);
			LeadRect result;
			try
			{
				_tagBarCode1D tagBarCode1D;
				if (code1d != null)
				{
					IntPtr value2 = new IntPtr((void*)(&tagBarCode1D));
					code1d.ToUnmanaged(value2);
				}
				_tagBarCodeColor tagBarCodeColor;
				if (codeColor != null)
				{
					IntPtr value3 = new IntPtr((void*)(&tagBarCodeColor));
					codeColor.ToUnmanaged(value3);
				}
				_tagBarCodeWritePDF tagBarCodeWritePDF;
				if (codePdf != null)
				{
					IntPtr value4 = new IntPtr((void*)(&tagBarCodeWritePDF));
					codePdf.ToUnmanaged(value4);
				}
				_tagBARCODEWRITEDM tagBARCODEWRITEDM;
				if (codeDatamatrix != null)
				{
					IntPtr value5 = new IntPtr((void*)(&tagBARCODEWRITEDM));
					codeDatamatrix.ToUnmanaged(value5);
				}
				_tagBARCODEWRITEQR* ptr;
				if (codeQr != null)
				{
					_tagBARCODEWRITEQR tagBARCODEWRITEQR;
					IntPtr value6 = new IntPtr((void*)(&tagBARCODEWRITEQR));
					codeQr.ToUnmanaged(value6);
					ptr = &tagBARCODEWRITEQR;
				}
				else
				{
					ptr = null;
				}
				_tagBARCODEWRITEDM* ptr2 = ref (codeDatamatrix != null) ? ref tagBARCODEWRITEDM : 0L;
				_tagBarCodeWritePDF* ptr3 = ref (codePdf != null) ? ref tagBarCodeWritePDF : 0L;
				_tagBarCode1D* ptr4 = ref (code1d != null) ? ref tagBarCode1D : 0L;
				_tagBarCodeColor* ptr5 = ref (codeColor != null) ? ref tagBarCodeColor : 0L;
				BarcodeException.CheckErrorCode(<Module>.L_BarCodeWrite(&bitmaphandle, &tagBarCodeData, ptr5, (uint)flags, ptr4, ptr3, ptr2, ptr, null, null, null, &tagRECT));
			}
			finally
			{
				IntPtr value7 = new IntPtr((void*)(&tagBarCodeData));
				data.FreeData(value7);
				LeadRect leadRect = new LeadRect(tagRECT, *(ref tagRECT + 4), *(ref tagRECT + 8) - tagRECT, *(ref tagRECT + 12) - *(ref tagRECT + 4));
				result = leadRect;
				LtKrnExports.L_FreeBitmap((void*)(&bitmaphandle));
			}
			return result;
		}
	}
}
