using System;
using System.Runtime.InteropServices;
using Leadtools.Forms;
using Leadtools.Internal;

namespace Leadtools.Barcode
{
	// Token: 0x02000250 RID: 592
	internal static class M2U
	{
		// Token: 0x0600060E RID: 1550 RVA: 0x0000DB3C File Offset: 0x0000CF3C
		public unsafe static void ToUnmanagedWriteBarcodeData(BarcodeData managed, int xResolution, int yResolution, _tagBarCodeData* unmanaged)
		{
			*unmanaged = 68;
			*(unmanaged + 8L) = (int)M2U.ConvertSymbology(managed.Symbology);
			*(unmanaged + 12L) = 0;
			LeadRect leadRect = managed.Bounds.ToRectangle((double)xResolution, (double)yResolution);
			*(unmanaged + 16L) = leadRect.Left;
			*(unmanaged + 20L) = leadRect.Top;
			*(unmanaged + 24L) = leadRect.Right;
			*(unmanaged + 28L) = leadRect.Bottom;
			byte[] data = managed.GetData();
			if (data != null)
			{
				int num = data.Length;
				if (num > 0)
				{
					*(unmanaged + 32L) = num;
					sbyte* ptr = <Module>.new[]((ulong)((long)(num + 1)), ref <Module>.std.nothrow);
					if (ptr != null)
					{
						LtSystemExports.L_ResourceAdd((RESOURCE_TYPE)5, (void*)ptr, 627, (char*)(&<Module>.??_C@_1CK@MCLLELOC@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAM?$AA2?$AAU?$AA?2?$AAM?$AA2?$AAU?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@));
					}
					*(unmanaged + 36L) = ptr;
					if (ptr == null)
					{
						throw new RasterException(RasterExceptionCode.NoMemory);
					}
					LtSystemExports.L_MemorySet((void*)ptr, 0, (ulong)((long)(*(unmanaged + 32L) + 1)));
					IntPtr destination = new IntPtr(*(unmanaged + 36L));
					Marshal.Copy(data, 0, destination, data.Length);
					goto IL_113;
				}
			}
			*(unmanaged + 32L) = 0;
			*(unmanaged + 36L) = 0L;
			IL_113:
			*(unmanaged + 44L) = 0;
			*(unmanaged + 48L) = 0;
			*(unmanaged + 52L) = 0;
			*(unmanaged + 56L) = 0;
			*(unmanaged + 60L) = 0;
			*(unmanaged + 64L) = 0;
			Type type = managed.GetType();
			if (type == typeof(DatamatrixBarcodeData))
			{
				DatamatrixBarcodeData datamatrixBarcodeData = managed as DatamatrixBarcodeData;
				*(unmanaged + 8L) = (int)M2U.ConvertDatamatrixType(datamatrixBarcodeData.SymbolSize);
			}
			else if (type == typeof(MicroPDF417BarcodeData))
			{
				*(unmanaged + 60L) = (int)(managed as MicroPDF417BarcodeData).DataCode;
			}
			else if (type == typeof(PDF417BarcodeData))
			{
				*(unmanaged + 4L) = (managed as PDF417BarcodeData).Group;
			}
			else if (type == typeof(QRBarcodeData))
			{
				QRBarcodeData qrbarcodeData = managed as QRBarcodeData;
				*(unmanaged + 8L) = (int)M2U.ConvertQRSymbolModel(qrbarcodeData.SymbolModel);
			}
			else if (type == typeof(AztecBarcodeData))
			{
				*(unmanaged + 8L) = 553648128;
			}
			else if (type == typeof(MaxiBarcodeData))
			{
				*(unmanaged + 8L) = 570425344;
			}
			else if (type == typeof(MicroQRBarcodeData))
			{
				*(unmanaged + 8L) = 603979776;
			}
		}

		// Token: 0x0600060F RID: 1551 RVA: 0x0000DD98 File Offset: 0x0000D198
		public unsafe static void FreeUnmanagedWriteBarcodeData(_tagBarCodeData* unmanaged)
		{
			ulong num = (ulong)(*(unmanaged + 36L));
			if (num != 0UL)
			{
				sbyte* ptr = num;
				LtSystemExports.L_ResourceRemove((RESOURCE_TYPE)5, (void*)ptr, 692, (char*)(&<Module>.??_C@_1CK@MCLLELOC@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAM?$AA2?$AAU?$AA?2?$AAM?$AA2?$AAU?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@));
				<Module>.delete[]((void*)ptr);
				*(unmanaged + 36L) = 0L;
			}
		}

		// Token: 0x06000610 RID: 1552 RVA: 0x0000DDD8 File Offset: 0x0000D1D8
		public unsafe static void ToUnmanagedWriteOptions(_BITMAPHANDLE* bitmapHandle, BarcodeWriteOptions options, uint* flags, _tagBarCodeColor* unmanagedColor, _tagBarCode1D* unmanaged1D, _tagBarCodeWritePDF* unmanagedPDF, _tagBARCODEWRITEDM* unmanagedDM, _tagBARCODEWRITEQR* unmanagedQR, _tagBARCODEWRITEAZTEC* unmanagedAztec, _tagBARCODEWRITEMAXI* unmanagedMaxi, _tagBARCODEWRITEMICROQR* unmanagedMicroQR)
		{
			LtSystemExports.L_MemorySet(unmanagedColor, 0, 12UL);
			LtSystemExports.L_MemorySet(unmanaged1D, 0, 12UL);
			LtSystemExports.L_MemorySet(unmanagedPDF, 0, 24UL);
			LtSystemExports.L_MemorySet(unmanagedDM, 0, 16UL);
			LtSystemExports.L_MemorySet(unmanagedQR, 0, 24UL);
			LtSystemExports.L_MemorySet(unmanagedAztec, 0, 32UL);
			LtSystemExports.L_MemorySet(unmanagedMaxi, 0, 43UL);
			<Module>.LT_Namespace.L_SetMemory<struct\u0020_tagBARCODEWRITEMICROQR>(unmanagedMicroQR, 0, 16UL);
			*flags |= 512;
			*unmanagedColor = 12;
			RasterColor foreColor = options.ForeColor;
			*(unmanagedColor + 4L) = (int)foreColor.ColorRef;
			if (options.BackColor.A == 0)
			{
				*flags |= 1024;
				*(unmanagedColor + 8L) = 0;
			}
			else
			{
				RasterColor backColor = options.BackColor;
				*(unmanagedColor + 8L) = (int)backColor.ColorRef;
			}
			Type type = options.GetType();
			if (type == typeof(QRBarcodeWriteOptions))
			{
				QRBarcodeWriteOptions qrbarcodeWriteOptions = options as QRBarcodeWriteOptions;
				*unmanagedQR = 24;
				BarcodeAlignment verticalAlignment = qrbarcodeWriteOptions.VerticalAlignment;
				BarcodeAlignment horizontalAlignment = qrbarcodeWriteOptions.HorizontalAlignment;
				uint num = 0U;
				if (horizontalAlignment == BarcodeAlignment.Center)
				{
					num = 8192U;
				}
				else
				{
					num = ((horizontalAlignment == BarcodeAlignment.Far) ? 4096U : num);
				}
				if (verticalAlignment == BarcodeAlignment.Center)
				{
					num |= 32768U;
				}
				else if (verticalAlignment == BarcodeAlignment.Far)
				{
					num |= 16384U;
				}
				*(unmanagedQR + 4L) = (int)num;
				*(unmanagedQR + 8L) = qrbarcodeWriteOptions.GroupNumber;
				*(unmanagedQR + 12L) = qrbarcodeWriteOptions.GroupTotal;
				*(unmanagedQR + 16L) = M2U.ConvertQRECCLevel(qrbarcodeWriteOptions.ECCLevel);
				*(unmanagedQR + 20L) = qrbarcodeWriteOptions.XModule;
			}
			else if (type == typeof(DatamatrixBarcodeWriteOptions))
			{
				DatamatrixBarcodeWriteOptions datamatrixBarcodeWriteOptions = options as DatamatrixBarcodeWriteOptions;
				*unmanagedDM = 16;
				*(unmanagedDM + 4L) = (int)M2U.ConvertAlignment(datamatrixBarcodeWriteOptions.HorizontalAlignment, datamatrixBarcodeWriteOptions.VerticalAlignment);
				*(unmanagedDM + 8L) = (byte)datamatrixBarcodeWriteOptions.GroupNumber;
				*(unmanagedDM + 9L) = (byte)datamatrixBarcodeWriteOptions.GroupTotal;
				*(unmanagedDM + 10L) = datamatrixBarcodeWriteOptions.FileIdNumberLowByte;
				*(unmanagedDM + 11L) = datamatrixBarcodeWriteOptions.FileIdNumberHighByte;
				*(unmanagedDM + 12L) = datamatrixBarcodeWriteOptions.XModule;
				if (datamatrixBarcodeWriteOptions.DisableCompression)
				{
					*flags |= 256;
				}
			}
			else if (type == typeof(PDF417BarcodeWriteOptions))
			{
				PDF417BarcodeWriteOptions pdf417BarcodeWriteOptions = options as PDF417BarcodeWriteOptions;
				*unmanagedPDF = 24;
				*(unmanagedPDF + 4L) = (short)pdf417BarcodeWriteOptions.ECCPercentage;
				*(unmanagedPDF + 6L) = (short)M2U.ConvertPDF417ECCLevel(pdf417BarcodeWriteOptions.ECCLevel);
				*(unmanagedPDF + 8L) = (short)pdf417BarcodeWriteOptions.SymbolHeightAspectRatio;
				*(unmanagedPDF + 10L) = (short)pdf417BarcodeWriteOptions.SymbolWidthAspectRatio;
				*(unmanagedPDF + 12L) = (short)pdf417BarcodeWriteOptions.XModuleAspectRatio;
				*(unmanagedPDF + 14L) = (short)pdf417BarcodeWriteOptions.Columns;
				*(unmanagedPDF + 16L) = (short)pdf417BarcodeWriteOptions.Rows;
				*(unmanagedPDF + 18L) = (short)pdf417BarcodeWriteOptions.XModule;
				*(unmanagedPDF + 20L) = (int)M2U.ConvertAlignment(pdf417BarcodeWriteOptions.HorizontalAlignment, pdf417BarcodeWriteOptions.VerticalAlignment);
				if (pdf417BarcodeWriteOptions.Truncated)
				{
					*flags |= 16;
				}
				if (pdf417BarcodeWriteOptions.EnableGroupMode)
				{
					*flags |= 32;
				}
				if (pdf417BarcodeWriteOptions.LimitByRowsAndColumns)
				{
					*flags |= 128;
				}
			}
			else if (type == typeof(MicroPDF417BarcodeWriteOptions))
			{
				MicroPDF417BarcodeWriteOptions microPDF417BarcodeWriteOptions = options as MicroPDF417BarcodeWriteOptions;
				*unmanagedPDF = 24;
				*(unmanagedPDF + 4L) = 0;
				*(unmanagedPDF + 6L) = 0;
				*(unmanagedPDF + 8L) = 0;
				*(unmanagedPDF + 10L) = 0;
				*(unmanagedPDF + 12L) = (short)microPDF417BarcodeWriteOptions.XModuleAspectRatio;
				ushort num2 = 0;
				ushort num3 = 0;
				M2U.ConvertMicroPDF417SymbolSize(microPDF417BarcodeWriteOptions.SymbolSize, ref num2, ref num3);
				*(unmanagedPDF + 16L) = (short)num2;
				*(unmanagedPDF + 14L) = (short)num3;
				*(unmanagedPDF + 18L) = (short)microPDF417BarcodeWriteOptions.XModule;
				*(unmanagedPDF + 20L) = (int)M2U.ConvertAlignment(microPDF417BarcodeWriteOptions.HorizontalAlignment, microPDF417BarcodeWriteOptions.VerticalAlignment);
				if (microPDF417BarcodeWriteOptions.UseMode128Emulation)
				{
					*flags |= 4096;
				}
				if (microPDF417BarcodeWriteOptions.IsLinked)
				{
					*flags |= 8192;
				}
				if (microPDF417BarcodeWriteOptions.EnableGroupMode)
				{
					*flags |= 32;
				}
				if (microPDF417BarcodeWriteOptions.LimitByRowsAndColumns)
				{
					*flags |= 128;
				}
			}
			else if (type == typeof(FourStateBarcodeWriteOptions))
			{
				FourStateBarcodeWriteOptions fourStateBarcodeWriteOptions = options as FourStateBarcodeWriteOptions;
				*unmanaged1D = 44;
				int num4 = (fourStateBarcodeWriteOptions.TextPosition != BarcodeOutputTextPosition.None) ? 1 : 0;
				*(unmanaged1D + 4L) = num4;
				*(unmanaged1D + 36L) = (*(unmanaged1D + 36L) | (int)M2U.ConvertAustralianPostCIFEncoding(fourStateBarcodeWriteOptions.AustralianPostCIFEncoding));
			}
			else if (type == typeof(PatchCodeBarcodeWriteOptions))
			{
				PatchCodeBarcodeWriteOptions patchCodeBarcodeWriteOptions = options as PatchCodeBarcodeWriteOptions;
				*unmanaged1D = 44;
				if (patchCodeBarcodeWriteOptions.UseXModule)
				{
					*flags |= 256;
					*(unmanaged1D + 40L) = patchCodeBarcodeWriteOptions.XModule;
				}
			}
			else if (type == typeof(PostNetPlanetBarcodeWriteOptions))
			{
				PostNetPlanetBarcodeWriteOptions postNetPlanetBarcodeWriteOptions = options as PostNetPlanetBarcodeWriteOptions;
				*unmanaged1D = 44;
				if (postNetPlanetBarcodeWriteOptions.UseXModule)
				{
					*flags |= 256;
					*(unmanaged1D + 40L) = postNetPlanetBarcodeWriteOptions.XModule;
				}
			}
			else if (type == typeof(GS1DatabarStackedBarcodeWriteOptions))
			{
				GS1DatabarStackedBarcodeWriteOptions gs1DatabarStackedBarcodeWriteOptions = options as GS1DatabarStackedBarcodeWriteOptions;
				*unmanaged1D = 44;
				if (gs1DatabarStackedBarcodeWriteOptions.UseXModule)
				{
					*flags |= 256;
					*(unmanaged1D + 40L) = gs1DatabarStackedBarcodeWriteOptions.XModule;
				}
				if (gs1DatabarStackedBarcodeWriteOptions.SetLinkageBit)
				{
					*(unmanaged1D + 36L) = (*(unmanaged1D + 36L) | 1);
				}
				if (gs1DatabarStackedBarcodeWriteOptions.UseStackedOmniDirectionalFormat)
				{
					*(unmanaged1D + 36L) = (*(unmanaged1D + 36L) | 2);
				}
				switch (gs1DatabarStackedBarcodeWriteOptions.ExpandedStackedRowsCount)
				{
				case 1:
					*(unmanaged1D + 36L) = (*(unmanaged1D + 36L) | 4);
					break;
				case 2:
					*(unmanaged1D + 36L) = (*(unmanaged1D + 36L) | 8);
					break;
				case 3:
					*(unmanaged1D + 36L) = (*(unmanaged1D + 36L) | 12);
					break;
				case 4:
					*(unmanaged1D + 36L) = (*(unmanaged1D + 36L) | 16);
					break;
				case 5:
					*(unmanaged1D + 36L) = (*(unmanaged1D + 36L) | 20);
					break;
				case 6:
					*(unmanaged1D + 36L) = (*(unmanaged1D + 36L) | 24);
					break;
				default:
					throw new ArgumentException("Invalid expanded stacked rows count:" + gs1DatabarStackedBarcodeWriteOptions.ExpandedStackedRowsCount.ToString());
				}
			}
			else if (type == typeof(OneDBarcodeWriteOptions))
			{
				OneDBarcodeWriteOptions oneDBarcodeWriteOptions = options as OneDBarcodeWriteOptions;
				*unmanaged1D = 44;
				int num5 = (oneDBarcodeWriteOptions.TextPosition != BarcodeOutputTextPosition.None) ? 1 : 0;
				*(unmanaged1D + 4L) = num5;
				if (oneDBarcodeWriteOptions.TextPosition == BarcodeOutputTextPosition.Top)
				{
					*(unmanaged1D + 32L) = (*(unmanaged1D + 32L) | 2048);
				}
				int num6 = oneDBarcodeWriteOptions.EnableErrorCheck ? 1 : 0;
				*(unmanaged1D + 12L) = num6;
				if (oneDBarcodeWriteOptions.UseXModule)
				{
					*flags |= 256;
					*(unmanaged1D + 40L) = oneDBarcodeWriteOptions.XModule;
				}
				if (oneDBarcodeWriteOptions.SetGS1DatabarLinkageBit)
				{
					*(unmanaged1D + 36L) = (*(unmanaged1D + 36L) | 1);
				}
				if (oneDBarcodeWriteOptions.WriteTruncatedGS1Databar)
				{
					*(unmanaged1D + 36L) = (*(unmanaged1D + 36L) | 256);
				}
				Code128BarcodeTableEncoding code128TableEncoding = oneDBarcodeWriteOptions.Code128TableEncoding;
				_tagBarCode1D* ptr;
				if (code128TableEncoding != Code128BarcodeTableEncoding.Auto)
				{
					if (code128TableEncoding != Code128BarcodeTableEncoding.ATable)
					{
						if (code128TableEncoding != Code128BarcodeTableEncoding.BTable)
						{
							if (code128TableEncoding != Code128BarcodeTableEncoding.CTable)
							{
								throw new ArgumentException("Invalid code 128 table encoding:" + ((Code128BarcodeTableEncoding)oneDBarcodeWriteOptions.Code128TableEncoding).ToString());
							}
							ptr = unmanaged1D + 32L;
							*ptr |= 1536;
						}
						else
						{
							ptr = unmanaged1D + 32L;
							*ptr |= 1024;
						}
					}
					else
					{
						ptr = unmanaged1D + 32L;
						*ptr |= 512;
					}
				}
				else
				{
					ptr = unmanaged1D + 32L;
				}
				*ptr |= (int)M2U.ConvertCode11CheckDigitType(oneDBarcodeWriteOptions.Code11CheckDigitType);
				*ptr |= (int)M2U.ConvertMSIModuloType(oneDBarcodeWriteOptions.MSIModuloType);
			}
			else if (type == typeof(AztecBarcodeWriteOptions))
			{
				AztecBarcodeWriteOptions aztecBarcodeWriteOptions = options as AztecBarcodeWriteOptions;
				*unmanagedAztec = 32;
				*(unmanagedAztec + 8L) = aztecBarcodeWriteOptions.XModule;
				*(unmanagedAztec + 20L) = aztecBarcodeWriteOptions.QuietZone;
				*(unmanagedAztec + 16L) = aztecBarcodeWriteOptions.ErrorCorrectionRate;
				*(unmanagedAztec + 24L) = (aztecBarcodeWriteOptions.AztecRune ? 1 : 0);
				*(unmanagedAztec + 28L) = aztecBarcodeWriteOptions.AztecRuneValue;
				*(unmanagedAztec + 12L) = (int)M2U.ConvertAztecSymbolModel(aztecBarcodeWriteOptions.SymbolModel);
			}
			else if (type == typeof(MaxiBarcodeWriteOptions))
			{
				MaxiBarcodeWriteOptions maxiBarcodeWriteOptions = options as MaxiBarcodeWriteOptions;
				*unmanagedMaxi = 43;
				*(unmanagedMaxi + 8L) = (int)M2U.ConvertMaxiSymbolModel(maxiBarcodeWriteOptions.SymbolModel);
				*(unmanagedMaxi + 12L) = maxiBarcodeWriteOptions.Resolution;
				*(unmanagedMaxi + 24L) = maxiBarcodeWriteOptions.CountryCode;
				*(unmanagedMaxi + 28L) = maxiBarcodeWriteOptions.ServiceClass;
				*(unmanagedMaxi + 32L) = maxiBarcodeWriteOptions.PostalCodeNum;
				int i = 0;
				long num7 = 0L;
				if (0 < maxiBarcodeWriteOptions.PostalCodeChar.Length)
				{
					while (i < 7)
					{
						*(unmanagedMaxi + num7 + 36L) = (byte)maxiBarcodeWriteOptions.PostalCodeChar[i];
						i++;
						num7 += 1L;
						if (i >= maxiBarcodeWriteOptions.PostalCodeChar.Length)
						{
							break;
						}
					}
				}
				*(unmanagedMaxi + 16L) = (maxiBarcodeWriteOptions.OpenSystemStandard ? 1 : 0);
				*(unmanagedMaxi + 20L) = maxiBarcodeWriteOptions.Year;
			}
			else if (type == typeof(MicroQRBarcodeWriteOptions))
			{
				MicroQRBarcodeWriteOptions microQRBarcodeWriteOptions = options as MicroQRBarcodeWriteOptions;
				*unmanagedMicroQR = 16;
				*(unmanagedMicroQR + 8L) = microQRBarcodeWriteOptions.XModule;
				*(unmanagedMicroQR + 12L) = (int)M2U.ConvertMicroQRSymbolModel(microQRBarcodeWriteOptions.SymbolModel);
			}
		}

		// Token: 0x06000611 RID: 1553 RVA: 0x0000E7DC File Offset: 0x0000DBDC
		public unsafe static void ToUnmanagedReadOptions(_BITMAPHANDLE* bitmapHandle, BarcodeSymbology[] symbologies, BarcodeReadOptions options, uint* searchType, uint* flags, _tagBarCodeColor* unmanagedColor, _tagBarCode1D* unmanaged1D, _tagBarCodeReadPDF* unmanagedPDF)
		{
			LtSystemExports.L_MemorySet(unmanagedColor, 0, 12UL);
			LtSystemExports.L_MemorySet(unmanaged1D, 0, 12UL);
			LtSystemExports.L_MemorySet(unmanagedPDF, 0, 8UL);
			*flags |= 512;
			*unmanagedColor = 12;
			RasterColor foreColor = options.ForeColor;
			*(unmanagedColor + 4L) = (int)foreColor.ColorRef;
			RasterColor backColor = options.BackColor;
			*(unmanagedColor + 8L) = (int)backColor.ColorRef;
			*searchType = 0;
			int num = 0;
			if (0 < symbologies.Length)
			{
				do
				{
					BarcodeSymbology barcodeSymbology = symbologies[num];
					if (barcodeSymbology != BarcodeSymbology.QR && barcodeSymbology != BarcodeSymbology.Datamatrix)
					{
						*searchType |= (int)M2U.ConvertSymbology(barcodeSymbology);
					}
					num++;
				}
				while (num < symbologies.Length);
			}
			Type type = options.GetType();
			if (type == typeof(QRBarcodeReadOptions))
			{
				QRBarcodeReadOptions qrbarcodeReadOptions = options as QRBarcodeReadOptions;
				*searchType = 134217729;
				if (qrbarcodeReadOptions.EnableDoublePass)
				{
					*flags |= 67108864;
				}
			}
			else if (type == typeof(DatamatrixBarcodeReadOptions))
			{
				DatamatrixBarcodeReadOptions datamatrixBarcodeReadOptions = options as DatamatrixBarcodeReadOptions;
				*searchType = 268435457;
				if (datamatrixBarcodeReadOptions.EnableDoublePass)
				{
					*flags |= 67108864;
				}
				if (datamatrixBarcodeReadOptions.EnableSmallSymbols)
				{
					*searchType |= 268435460;
				}
				if (!datamatrixBarcodeReadOptions.ReadSquareSymbolsOnly)
				{
					*searchType |= 268435458;
				}
				if (datamatrixBarcodeReadOptions.EnableInvertedSymbols)
				{
					*flags |= 2048;
				}
				if (!datamatrixBarcodeReadOptions.EnableFastMode)
				{
					*flags |= 4096;
				}
			}
			else if (type == typeof(PDF417BarcodeReadOptions))
			{
				PDF417BarcodeReadOptions pdf417BarcodeReadOptions = options as PDF417BarcodeReadOptions;
				*unmanagedPDF = 8;
				*(unmanagedPDF + 4L) = M2U.ConvertSearchDirection(pdf417BarcodeReadOptions.SearchDirection);
				if (pdf417BarcodeReadOptions.EnableFastMode)
				{
					*flags |= 33554432;
				}
				if (pdf417BarcodeReadOptions.ReturnCorruptedSymbolArea)
				{
					*flags |= 128;
				}
				*flags |= (int)M2U.ConvertPDF417ReadMode(pdf417BarcodeReadOptions.ReadMode);
				uint num2 = (uint)(*flags);
				if (pdf417BarcodeReadOptions.EnableDoublePass)
				{
					*flags = (int)(num2 | 67108864U);
				}
				if (pdf417BarcodeReadOptions.ReadOptionalMacroFileNameField)
				{
					*flags |= 65536;
				}
				if (pdf417BarcodeReadOptions.ReadOptionalMacroSegmentCountField)
				{
					*flags |= 131072;
				}
				if (pdf417BarcodeReadOptions.ReadOptionalMacroTimestampField)
				{
					*flags |= 262144;
				}
				if (pdf417BarcodeReadOptions.ReadOptionalMacroSenderField)
				{
					*flags |= 524288;
				}
				if (pdf417BarcodeReadOptions.ReadOptionalMacroAddresseeField)
				{
					*flags |= 1048576;
				}
				if (pdf417BarcodeReadOptions.ReadOptionalMacroFileSizeField)
				{
					*flags |= 2097152;
				}
				if (pdf417BarcodeReadOptions.ReadOptionalMacroChecksumField)
				{
					*flags |= 4194304;
				}
				if (pdf417BarcodeReadOptions.ReadOptionalMacro79AndAZField)
				{
					*flags |= 8388608;
				}
			}
			else if (type == typeof(MicroPDF417BarcodeReadOptions))
			{
				MicroPDF417BarcodeReadOptions microPDF417BarcodeReadOptions = options as MicroPDF417BarcodeReadOptions;
				*unmanagedPDF = 8;
				*(unmanagedPDF + 4L) = M2U.ConvertSearchDirection(microPDF417BarcodeReadOptions.SearchDirection);
				*flags |= (int)M2U.ConvertMicroPDF417ReadMode(microPDF417BarcodeReadOptions.ReadMode);
				uint num3 = (uint)(*flags);
				if (microPDF417BarcodeReadOptions.EnableDoublePass)
				{
					*flags = (int)(num3 | 67108864U);
				}
				if (microPDF417BarcodeReadOptions.ReadOptionalMacroFileNameField)
				{
					*flags |= 65536;
				}
				if (microPDF417BarcodeReadOptions.ReadOptionalMacroSegmentCountField)
				{
					*flags |= 131072;
				}
				if (microPDF417BarcodeReadOptions.ReadOptionalMacroTimestampField)
				{
					*flags |= 262144;
				}
				if (microPDF417BarcodeReadOptions.ReadOptionalMacroSenderField)
				{
					*flags |= 524288;
				}
				if (microPDF417BarcodeReadOptions.ReadOptionalMacroAddresseeField)
				{
					*flags |= 1048576;
				}
				if (microPDF417BarcodeReadOptions.ReadOptionalMacroFileSizeField)
				{
					*flags |= 2097152;
				}
				if (microPDF417BarcodeReadOptions.ReadOptionalMacroChecksumField)
				{
					*flags |= 4194304;
				}
				if (microPDF417BarcodeReadOptions.ReadOptionalMacro79AndAZField)
				{
					*flags |= 8388608;
				}
			}
			else if (type == typeof(FourStateBarcodeReadOptions))
			{
				FourStateBarcodeReadOptions fourStateBarcodeReadOptions = options as FourStateBarcodeReadOptions;
				*unmanaged1D = 44;
				*(unmanaged1D + 8L) = M2U.ConvertSearchDirection(fourStateBarcodeReadOptions.SearchDirection);
				*(unmanaged1D + 16L) = fourStateBarcodeReadOptions.Granularity;
				if (fourStateBarcodeReadOptions.ReturnCheckDigit == BarcodeReturnCheckDigit.Yes)
				{
					*flags |= 4096;
				}
				else if (fourStateBarcodeReadOptions.ReturnCheckDigit == BarcodeReturnCheckDigit.No)
				{
					*flags |= 16384;
				}
				*(unmanaged1D + 36L) = (*(unmanaged1D + 36L) | (int)M2U.ConvertAustralianPostCIFEncoding(fourStateBarcodeReadOptions.AustralianPostCIFEncoding));
			}
			else if (type == typeof(PatchCodeBarcodeReadOptions))
			{
				PatchCodeBarcodeReadOptions patchCodeBarcodeReadOptions = options as PatchCodeBarcodeReadOptions;
				*unmanaged1D = 44;
				*(unmanaged1D + 8L) = M2U.ConvertSearchDirection(patchCodeBarcodeReadOptions.SearchDirection);
				*(unmanaged1D + 16L) = patchCodeBarcodeReadOptions.Granularity;
			}
			else if (type == typeof(PostNetPlanetBarcodeReadOptions))
			{
				PostNetPlanetBarcodeReadOptions postNetPlanetBarcodeReadOptions = options as PostNetPlanetBarcodeReadOptions;
				*unmanaged1D = 44;
				*(unmanaged1D + 8L) = M2U.ConvertSearchDirection(postNetPlanetBarcodeReadOptions.SearchDirection);
				*(unmanaged1D + 16L) = postNetPlanetBarcodeReadOptions.Granularity;
				*(unmanaged1D + 28L) = postNetPlanetBarcodeReadOptions.WhiteLinesNumber;
				if (postNetPlanetBarcodeReadOptions.ReturnCheckDigit == BarcodeReturnCheckDigit.Yes)
				{
					*flags |= 4096;
				}
				else if (postNetPlanetBarcodeReadOptions.ReturnCheckDigit == BarcodeReturnCheckDigit.No)
				{
					*flags |= 16384;
				}
			}
			else if (type == typeof(GS1DatabarStackedBarcodeReadOptions))
			{
				GS1DatabarStackedBarcodeReadOptions gs1DatabarStackedBarcodeReadOptions = options as GS1DatabarStackedBarcodeReadOptions;
				*unmanaged1D = 44;
				*(unmanaged1D + 8L) = M2U.ConvertSearchDirection(gs1DatabarStackedBarcodeReadOptions.SearchDirection);
				*(unmanaged1D + 16L) = gs1DatabarStackedBarcodeReadOptions.Granularity;
				if (!gs1DatabarStackedBarcodeReadOptions.EnableFastMode)
				{
					*(unmanaged1D + 32L) = (*(unmanaged1D + 32L) | 256);
				}
				if (gs1DatabarStackedBarcodeReadOptions.ReturnCheckDigit == BarcodeReturnCheckDigit.Yes)
				{
					*flags |= 4096;
				}
				else if (gs1DatabarStackedBarcodeReadOptions.ReturnCheckDigit == BarcodeReturnCheckDigit.No)
				{
					*flags |= 16384;
				}
			}
			else if (type == typeof(OneDBarcodeReadOptions))
			{
				OneDBarcodeReadOptions oneDBarcodeReadOptions = options as OneDBarcodeReadOptions;
				*unmanaged1D = 44;
				*(unmanaged1D + 8L) = M2U.ConvertSearchDirection(oneDBarcodeReadOptions.SearchDirection);
				int num4 = oneDBarcodeReadOptions.EnableErrorCheck ? 1 : 0;
				*(unmanaged1D + 12L) = num4;
				if (!oneDBarcodeReadOptions.EnableFastMode)
				{
					*(unmanaged1D + 32L) = (*(unmanaged1D + 32L) | 256);
				}
				*(unmanaged1D + 16L) = oneDBarcodeReadOptions.Granularity;
				*(unmanaged1D + 20L) = oneDBarcodeReadOptions.MinimumStringLength;
				*(unmanaged1D + 24L) = oneDBarcodeReadOptions.MaximumStringLength;
				*(unmanaged1D + 28L) = oneDBarcodeReadOptions.WhiteLinesNumber;
				if (oneDBarcodeReadOptions.ReturnCheckDigit == BarcodeReturnCheckDigit.Yes)
				{
					*flags |= 4096;
				}
				else if (oneDBarcodeReadOptions.ReturnCheckDigit == BarcodeReturnCheckDigit.No)
				{
					*flags |= 16384;
				}
				if (oneDBarcodeReadOptions.AvoidCorruptedBlocks)
				{
					*flags |= 2;
				}
				if (oneDBarcodeReadOptions.AllowPartialRead)
				{
					*flags |= 1;
				}
				*(unmanaged1D + 32L) = (*(unmanaged1D + 32L) | (int)M2U.ConvertCode11CheckDigitType(oneDBarcodeReadOptions.Code11CheckDigitType));
				*(unmanaged1D + 32L) = (*(unmanaged1D + 32L) | (int)M2U.ConvertMSIModuloType(oneDBarcodeReadOptions.MSIModuloType));
				if (oneDBarcodeReadOptions.ResizeSmall1D)
				{
					*flags |= 4;
				}
				if ((*searchType & -2147483632) == -2147483632 && oneDBarcodeReadOptions.Code39Extended)
				{
					*searchType = -2147221504;
				}
			}
			else if (type == typeof(AztecBarcodeReadOptions))
			{
				*searchType = 553648128;
			}
			else if (type == typeof(MaxiBarcodeWriteOptions))
			{
				*searchType = 570425344;
			}
			else if (type == typeof(MicroQRBarcodeReadOptions))
			{
				*searchType = 603979776;
			}
		}

		// Token: 0x06000612 RID: 1554 RVA: 0x0000EF14 File Offset: 0x0000E314
		public unsafe static BarcodeData UnmanagedToManagedData(_tagBarCodeData* unmanagedData)
		{
			uint num = (uint)(*(int*)(unmanagedData + 8L / (long)sizeof(_tagBarCodeData)));
			uint num2 = num;
			BarcodeData barcodeData;
			if (num2 <= 570425344U)
			{
				if (num2 == 570425344U)
				{
					barcodeData = new MaxiBarcodeData();
					goto IL_34F;
				}
				if (num2 <= 67108992U)
				{
					if (num2 == 67108992U)
					{
						goto IL_336;
					}
					switch (num2 + 4227858431U)
					{
					case 0U:
					case 1U:
					case 3U:
					case 7U:
					case 15U:
					case 31U:
					case 63U:
						goto IL_336;
					}
				}
				else if (num2 <= 536870913U)
				{
					if (num2 == 536870913U)
					{
						barcodeData = new MicroPDF417BarcodeData
						{
							DataCode = (uint)(*(int*)(unmanagedData + 60L / (long)sizeof(_tagBarCodeData)))
						};
						goto IL_34F;
					}
					if (num2 >= 134218496U)
					{
						if (num2 <= 134218551U)
						{
							barcodeData = new QRBarcodeData
							{
								SymbolModel = M2U.ConvertUnmanagedQRSymbolModel((uint)(*(int*)(unmanagedData + 8L / (long)sizeof(_tagBarCodeData))))
							};
							goto IL_34F;
						}
						if (num2 > 268435712U && (num2 <= 268435743U || num2 == 268435840U))
						{
							barcodeData = new DatamatrixBarcodeData
							{
								SymbolSize = M2U.ConvertUnmanagedDatamatrixType((uint)(*(int*)(unmanagedData + 8L / (long)sizeof(_tagBarCodeData))))
							};
							goto IL_34F;
						}
					}
				}
				else
				{
					if (num2 == 536879104U)
					{
						barcodeData = new PDF417BarcodeData
						{
							Group = *(int*)(unmanagedData + 4L / (long)sizeof(_tagBarCodeData))
						};
						goto IL_34F;
					}
					if (num2 == 553648128U)
					{
						barcodeData = new AztecBarcodeData();
						goto IL_34F;
					}
				}
			}
			else if (num2 <= 2147484160U)
			{
				if (num2 == 2147484160U)
				{
					goto IL_336;
				}
				if (num2 <= 2147483664U)
				{
					if (num2 == 2147483664U)
					{
						goto IL_336;
					}
					if (num2 == 603979776U)
					{
						barcodeData = new MicroQRBarcodeData();
						goto IL_34F;
					}
					if (num2 > 2147483648U)
					{
						if (num2 <= 2147483650U || num2 == 2147483652U || num2 == 2147483656U)
						{
							goto IL_336;
						}
					}
				}
				else if (num2 == 2147483680U || num2 == 2147483712U || num2 == 2147483776U || num2 == 2147483904U)
				{
					goto IL_336;
				}
			}
			else if (num2 <= 2147500032U)
			{
				if (num2 == 2147500032U || num2 == 2147484672U || num2 == 2147485696U || num2 == 2147487744U || num2 == 2147491840U)
				{
					goto IL_336;
				}
			}
			else if (num2 == 2147516416U || num2 == 2147549184U || num2 == 2147614720U)
			{
				goto IL_336;
			}
			uint num3 = num;
			throw new ArgumentException("Invalid symbology value:" + num3.ToString());
			IL_336:
			barcodeData = new BarcodeData();
			barcodeData.Symbology = M2U.ConvertUnmanaged1DSymbology((uint)(*(int*)(unmanagedData + 8L / (long)sizeof(_tagBarCodeData))));
			IL_34F:
			LogicalRectangle bounds = default(LogicalRectangle);
			int num4 = *(int*)(unmanagedData + 12L / (long)sizeof(_tagBarCodeData));
			int num5 = num4;
			if (num5 != 0)
			{
				if (num5 != 1)
				{
					if (num5 != 2)
					{
						int num6 = num4;
						throw new ArgumentException("Invalid unit value:" + num6.ToString());
					}
					bounds = LogicalRectangle.FromLTRB((double)(*(int*)(unmanagedData + 16L / (long)sizeof(_tagBarCodeData))), (double)(*(int*)(unmanagedData + 20L / (long)sizeof(_tagBarCodeData))), (double)(*(int*)(unmanagedData + 24L / (long)sizeof(_tagBarCodeData))), (double)(*(int*)(unmanagedData + 28L / (long)sizeof(_tagBarCodeData))), LogicalUnit.Millimeter);
				}
				else
				{
					bounds = LogicalRectangle.FromLTRB((double)(*(int*)(unmanagedData + 16L / (long)sizeof(_tagBarCodeData))), (double)(*(int*)(unmanagedData + 20L / (long)sizeof(_tagBarCodeData))), (double)(*(int*)(unmanagedData + 24L / (long)sizeof(_tagBarCodeData))), (double)(*(int*)(unmanagedData + 28L / (long)sizeof(_tagBarCodeData))), LogicalUnit.Inch);
				}
			}
			else
			{
				bounds = LogicalRectangle.FromLTRB((double)(*(int*)(unmanagedData + 16L / (long)sizeof(_tagBarCodeData))), (double)(*(int*)(unmanagedData + 20L / (long)sizeof(_tagBarCodeData))), (double)(*(int*)(unmanagedData + 24L / (long)sizeof(_tagBarCodeData))), (double)(*(int*)(unmanagedData + 28L / (long)sizeof(_tagBarCodeData))), LogicalUnit.Pixel);
			}
			barcodeData.Bounds = bounds;
			int num7 = *(int*)(unmanagedData + 32L / (long)sizeof(_tagBarCodeData));
			if (num7 > 0)
			{
				ulong num8 = (ulong)(*(long*)(unmanagedData + 36L / (long)sizeof(_tagBarCodeData)));
				if (num8 != 0UL)
				{
					byte[] array = new byte[num7];
					IntPtr source = new IntPtr(num8);
					Marshal.Copy(source, array, 0, array.Length);
					barcodeData.SetData(array);
				}
			}
			barcodeData.RotationAngle = *(int*)(unmanagedData + 64L / (long)sizeof(_tagBarCodeData));
			return barcodeData;
		}

		// Token: 0x06000613 RID: 1555 RVA: 0x0000C500 File Offset: 0x0000B900
		private static uint ConvertSymbology(BarcodeSymbology symbology)
		{
			switch (symbology)
			{
			case BarcodeSymbology.EAN13:
				return 2147483649U;
			case BarcodeSymbology.EAN8:
				return 2147483650U;
			case BarcodeSymbology.UPCA:
				return 2147483652U;
			case BarcodeSymbology.UPCE:
				return 2147483656U;
			case BarcodeSymbology.Code3Of9:
				return 2147483664U;
			case BarcodeSymbology.Code128:
				return 2147483680U;
			case BarcodeSymbology.CodeInterleaved2Of5:
				return 2147483712U;
			case BarcodeSymbology.Codabar:
				return 2147483776U;
			case BarcodeSymbology.UCCEAN128:
				return 2147483904U;
			case BarcodeSymbology.Code93:
				return 2147484160U;
			case BarcodeSymbology.EANEXT5:
				return 2147484672U;
			case BarcodeSymbology.EANEXT2:
				return 2147485696U;
			case BarcodeSymbology.MSI:
				return 2147487744U;
			case BarcodeSymbology.Code11:
				return 2147491840U;
			case BarcodeSymbology.CodeStandard2Of5:
				return 2147500032U;
			case BarcodeSymbology.GS1Databar:
				return 2147516416U;
			case BarcodeSymbology.GS1DatabarLimited:
				return 2147549184U;
			case BarcodeSymbology.GS1DatabarExpanded:
				return 2147614720U;
			case BarcodeSymbology.PatchCode:
				return 67108865U;
			case BarcodeSymbology.PostNet:
				return 67108866U;
			case BarcodeSymbology.Planet:
				return 67108868U;
			case BarcodeSymbology.AustralianPost4State:
				return 67108872U;
			case BarcodeSymbology.RoyalMail4State:
				return 67108880U;
			case BarcodeSymbology.USPS4State:
				return 67108992U;
			case BarcodeSymbology.GS1DatabarStacked:
				return 67108896U;
			case BarcodeSymbology.GS1DatabarExpandedStacked:
				return 67108928U;
			case BarcodeSymbology.PDF417:
				return 536879104U;
			case BarcodeSymbology.MicroPDF417:
				return 536870913U;
			case BarcodeSymbology.Datamatrix:
				return 268435457U;
			case BarcodeSymbology.QR:
				return 134217729U;
			case BarcodeSymbology.Aztec:
				return 553648128U;
			case BarcodeSymbology.Maxi:
				return 570425344U;
			case BarcodeSymbology.MicroQR:
				return 603979776U;
			default:
				throw new ArgumentException("Invalid symbology: " + ((BarcodeSymbology)symbology).ToString());
			}
		}

		// Token: 0x06000614 RID: 1556 RVA: 0x0000C68C File Offset: 0x0000BA8C
		private static BarcodeSymbology ConvertUnmanaged1DSymbology(uint symbology)
		{
			if (symbology <= 2147483680U)
			{
				if (symbology == 2147483680U)
				{
					return BarcodeSymbology.Code128;
				}
				if (symbology <= 67108928U)
				{
					if (symbology == 67108928U)
					{
						return BarcodeSymbology.GS1DatabarExpandedStacked;
					}
					switch (symbology)
					{
					case 67108865U:
						return BarcodeSymbology.PatchCode;
					case 67108866U:
						return BarcodeSymbology.PostNet;
					case 67108868U:
						return BarcodeSymbology.Planet;
					case 67108872U:
						return BarcodeSymbology.AustralianPost4State;
					case 67108880U:
						return BarcodeSymbology.RoyalMail4State;
					case 67108896U:
						return BarcodeSymbology.GS1DatabarStacked;
					}
				}
				else if (symbology <= 2147483652U)
				{
					if (symbology == 2147483652U)
					{
						return BarcodeSymbology.UPCA;
					}
					if (symbology == 67108992U)
					{
						return BarcodeSymbology.USPS4State;
					}
					if (symbology == 2147483649U)
					{
						return BarcodeSymbology.EAN13;
					}
					if (symbology == 2147483650U)
					{
						return BarcodeSymbology.EAN8;
					}
				}
				else
				{
					if (symbology == 2147483656U)
					{
						return BarcodeSymbology.UPCE;
					}
					if (symbology == 2147483664U)
					{
						return BarcodeSymbology.Code3Of9;
					}
				}
			}
			else if (symbology <= 2147487744U)
			{
				if (symbology == 2147487744U)
				{
					return BarcodeSymbology.MSI;
				}
				if (symbology <= 2147484160U)
				{
					if (symbology == 2147484160U)
					{
						return BarcodeSymbology.Code93;
					}
					if (symbology == 2147483712U)
					{
						return BarcodeSymbology.CodeInterleaved2Of5;
					}
					if (symbology == 2147483776U)
					{
						return BarcodeSymbology.Codabar;
					}
					if (symbology == 2147483904U)
					{
						return BarcodeSymbology.UCCEAN128;
					}
				}
				else
				{
					if (symbology == 2147484672U)
					{
						return BarcodeSymbology.EANEXT5;
					}
					if (symbology == 2147485696U)
					{
						return BarcodeSymbology.EANEXT2;
					}
				}
			}
			else
			{
				if (symbology == 2147491840U)
				{
					return BarcodeSymbology.Code11;
				}
				if (symbology == 2147500032U)
				{
					return BarcodeSymbology.CodeStandard2Of5;
				}
				if (symbology == 2147516416U)
				{
					return BarcodeSymbology.GS1Databar;
				}
				if (symbology == 2147549184U)
				{
					return BarcodeSymbology.GS1DatabarLimited;
				}
				if (symbology == 2147614720U)
				{
					return BarcodeSymbology.GS1DatabarExpanded;
				}
			}
			uint num = symbology;
			throw new ArgumentException("Invalid symbology type: " + num.ToString());
		}

		// Token: 0x06000615 RID: 1557 RVA: 0x0000C864 File Offset: 0x0000BC64
		private static uint ConvertDatamatrixType(DatamatrixBarcodeSymbolSize symbolSize)
		{
			switch (symbolSize)
			{
			case DatamatrixBarcodeSymbolSize.AutoSize:
				return 268435713U;
			case DatamatrixBarcodeSymbolSize.Size10X10:
				return 268435714U;
			case DatamatrixBarcodeSymbolSize.Size12X12:
				return 268435715U;
			case DatamatrixBarcodeSymbolSize.Size14X14:
				return 268435716U;
			case DatamatrixBarcodeSymbolSize.Size16X16:
				return 268435717U;
			case DatamatrixBarcodeSymbolSize.Size18X18:
				return 268435718U;
			case DatamatrixBarcodeSymbolSize.Size20X20:
				return 268435719U;
			case DatamatrixBarcodeSymbolSize.Size22X22:
				return 268435720U;
			case DatamatrixBarcodeSymbolSize.Size24X24:
				return 268435721U;
			case DatamatrixBarcodeSymbolSize.Size26X26:
				return 268435722U;
			case DatamatrixBarcodeSymbolSize.Size32X32:
				return 268435723U;
			case DatamatrixBarcodeSymbolSize.Size36X36:
				return 268435724U;
			case DatamatrixBarcodeSymbolSize.Size40X40:
				return 268435725U;
			case DatamatrixBarcodeSymbolSize.Size44X44:
				return 268435726U;
			case DatamatrixBarcodeSymbolSize.Size48X48:
				return 268435727U;
			case DatamatrixBarcodeSymbolSize.Size52X52:
				return 268435728U;
			case DatamatrixBarcodeSymbolSize.Size64X64:
				return 268435729U;
			case DatamatrixBarcodeSymbolSize.Size72X72:
				return 268435730U;
			case DatamatrixBarcodeSymbolSize.Size80X80:
				return 268435731U;
			case DatamatrixBarcodeSymbolSize.Size88X88:
				return 268435732U;
			case DatamatrixBarcodeSymbolSize.Size96X96:
				return 268435733U;
			case DatamatrixBarcodeSymbolSize.Size104X104:
				return 268435734U;
			case DatamatrixBarcodeSymbolSize.Size120X120:
				return 268435735U;
			case DatamatrixBarcodeSymbolSize.Size132X132:
				return 268435736U;
			case DatamatrixBarcodeSymbolSize.Size144X144:
				return 268435737U;
			case DatamatrixBarcodeSymbolSize.Size8X18:
				return 268435738U;
			case DatamatrixBarcodeSymbolSize.Size8X32:
				return 268435739U;
			case DatamatrixBarcodeSymbolSize.Size12X26:
				return 268435740U;
			case DatamatrixBarcodeSymbolSize.Size12X36:
				return 268435741U;
			case DatamatrixBarcodeSymbolSize.Size16X36:
				return 268435742U;
			case DatamatrixBarcodeSymbolSize.Size16X48:
				return 268435743U;
			case DatamatrixBarcodeSymbolSize.FitToBounds:
				return 268435840U;
			default:
				throw new ArgumentException("Invalid Datamatrix symbol size: " + ((DatamatrixBarcodeSymbolSize)symbolSize).ToString());
			}
		}

		// Token: 0x06000616 RID: 1558 RVA: 0x0000C9E4 File Offset: 0x0000BDE4
		private static DatamatrixBarcodeSymbolSize ConvertUnmanagedDatamatrixType(uint symbolSize)
		{
			switch (symbolSize)
			{
			case 268435713U:
				return DatamatrixBarcodeSymbolSize.AutoSize;
			case 268435714U:
				return DatamatrixBarcodeSymbolSize.Size10X10;
			case 268435715U:
				return DatamatrixBarcodeSymbolSize.Size12X12;
			case 268435716U:
				return DatamatrixBarcodeSymbolSize.Size14X14;
			case 268435717U:
				return DatamatrixBarcodeSymbolSize.Size16X16;
			case 268435718U:
				return DatamatrixBarcodeSymbolSize.Size18X18;
			case 268435719U:
				return DatamatrixBarcodeSymbolSize.Size20X20;
			case 268435720U:
				return DatamatrixBarcodeSymbolSize.Size22X22;
			case 268435721U:
				return DatamatrixBarcodeSymbolSize.Size24X24;
			case 268435722U:
				return DatamatrixBarcodeSymbolSize.Size26X26;
			case 268435723U:
				return DatamatrixBarcodeSymbolSize.Size32X32;
			case 268435724U:
				return DatamatrixBarcodeSymbolSize.Size36X36;
			case 268435725U:
				return DatamatrixBarcodeSymbolSize.Size40X40;
			case 268435726U:
				return DatamatrixBarcodeSymbolSize.Size44X44;
			case 268435727U:
				return DatamatrixBarcodeSymbolSize.Size48X48;
			case 268435728U:
				return DatamatrixBarcodeSymbolSize.Size52X52;
			case 268435729U:
				return DatamatrixBarcodeSymbolSize.Size64X64;
			case 268435730U:
				return DatamatrixBarcodeSymbolSize.Size72X72;
			case 268435731U:
				return DatamatrixBarcodeSymbolSize.Size80X80;
			case 268435732U:
				return DatamatrixBarcodeSymbolSize.Size88X88;
			case 268435733U:
				return DatamatrixBarcodeSymbolSize.Size96X96;
			case 268435734U:
				return DatamatrixBarcodeSymbolSize.Size104X104;
			case 268435735U:
				return DatamatrixBarcodeSymbolSize.Size120X120;
			case 268435736U:
				return DatamatrixBarcodeSymbolSize.Size132X132;
			case 268435737U:
				return DatamatrixBarcodeSymbolSize.Size144X144;
			case 268435738U:
				return DatamatrixBarcodeSymbolSize.Size8X18;
			case 268435739U:
				return DatamatrixBarcodeSymbolSize.Size8X32;
			case 268435740U:
				return DatamatrixBarcodeSymbolSize.Size12X26;
			case 268435741U:
				return DatamatrixBarcodeSymbolSize.Size12X36;
			case 268435742U:
				return DatamatrixBarcodeSymbolSize.Size16X36;
			case 268435743U:
				return DatamatrixBarcodeSymbolSize.Size16X48;
			case 268435840U:
				return DatamatrixBarcodeSymbolSize.FitToBounds;
			}
			uint num = symbolSize;
			throw new ArgumentException("Invalid Datamatrix symbol size value : " + num.ToString());
		}

		// Token: 0x06000617 RID: 1559 RVA: 0x0000D170 File Offset: 0x0000C570
		private static uint ConvertQRSymbolModel(QRBarcodeSymbolModel symbolModel)
		{
			switch (symbolModel)
			{
			case QRBarcodeSymbolModel.Model2AutoSize:
				return 134218496U;
			case QRBarcodeSymbolModel.Model2Version1:
				return 134218497U;
			case QRBarcodeSymbolModel.Model2Version2:
				return 134218498U;
			case QRBarcodeSymbolModel.Model2Version3:
				return 134218499U;
			case QRBarcodeSymbolModel.Model2Version4:
				return 134218500U;
			case QRBarcodeSymbolModel.Model2Version5:
				return 134218501U;
			case QRBarcodeSymbolModel.Model2Version6:
				return 134218502U;
			case QRBarcodeSymbolModel.Model2Version7:
				return 134218503U;
			case QRBarcodeSymbolModel.Model2Version8:
				return 134218504U;
			case QRBarcodeSymbolModel.Model2Version9:
				return 134218505U;
			case QRBarcodeSymbolModel.Model2Version10:
				return 134218506U;
			case QRBarcodeSymbolModel.Model2Version11:
				return 134218507U;
			case QRBarcodeSymbolModel.Model2Version12:
				return 134218508U;
			case QRBarcodeSymbolModel.Model2Version13:
				return 134218509U;
			case QRBarcodeSymbolModel.Model2Version14:
				return 134218510U;
			case QRBarcodeSymbolModel.Model2Version15:
				return 134218511U;
			case QRBarcodeSymbolModel.Model2Version16:
				return 134218512U;
			case QRBarcodeSymbolModel.Model2Version17:
				return 134218513U;
			case QRBarcodeSymbolModel.Model2Version18:
				return 134218514U;
			case QRBarcodeSymbolModel.Model2Version19:
				return 134218515U;
			case QRBarcodeSymbolModel.Model2Version20:
				return 134218516U;
			case QRBarcodeSymbolModel.Model2Version21:
				return 134218517U;
			case QRBarcodeSymbolModel.Model2Version22:
				return 134218518U;
			case QRBarcodeSymbolModel.Model2Version23:
				return 134218519U;
			case QRBarcodeSymbolModel.Model2Version24:
				return 134218520U;
			case QRBarcodeSymbolModel.Model2Version25:
				return 134218521U;
			case QRBarcodeSymbolModel.Model2Version26:
				return 134218522U;
			case QRBarcodeSymbolModel.Model2Version27:
				return 134218523U;
			case QRBarcodeSymbolModel.Model2Version28:
				return 134218524U;
			case QRBarcodeSymbolModel.Model2Version29:
				return 134218525U;
			case QRBarcodeSymbolModel.Model2Version30:
				return 134218526U;
			case QRBarcodeSymbolModel.Model2Version31:
				return 134218527U;
			case QRBarcodeSymbolModel.Model2Version32:
				return 134218528U;
			case QRBarcodeSymbolModel.Model2Version33:
				return 134218529U;
			case QRBarcodeSymbolModel.Model2Version34:
				return 134218530U;
			case QRBarcodeSymbolModel.Model2Version35:
				return 134218531U;
			case QRBarcodeSymbolModel.Model2Version36:
				return 134218532U;
			case QRBarcodeSymbolModel.Model2Version37:
				return 134218533U;
			case QRBarcodeSymbolModel.Model2Version38:
				return 134218534U;
			case QRBarcodeSymbolModel.Model2Version39:
				return 134218535U;
			case QRBarcodeSymbolModel.Model2Version40:
				return 134218536U;
			case QRBarcodeSymbolModel.Model1AutoSize:
				return 134218537U;
			case QRBarcodeSymbolModel.Model1Version1:
				return 134218538U;
			case QRBarcodeSymbolModel.Model1Version2:
				return 134218539U;
			case QRBarcodeSymbolModel.Model1Version3:
				return 134218540U;
			case QRBarcodeSymbolModel.Model1Version4:
				return 134218541U;
			case QRBarcodeSymbolModel.Model1Version5:
				return 134218542U;
			case QRBarcodeSymbolModel.Model1Version6:
				return 134218543U;
			case QRBarcodeSymbolModel.Model1Version7:
				return 134218544U;
			case QRBarcodeSymbolModel.Model1Version8:
				return 134218545U;
			case QRBarcodeSymbolModel.Model1Version9:
				return 134218546U;
			case QRBarcodeSymbolModel.Model1Version10:
				return 134218547U;
			case QRBarcodeSymbolModel.Model1Version11:
				return 134218548U;
			case QRBarcodeSymbolModel.Model1Version12:
				return 134218549U;
			case QRBarcodeSymbolModel.Model1Version13:
				return 134218550U;
			case QRBarcodeSymbolModel.Model1Version14:
				return 134218551U;
			default:
				throw new ArgumentException("Invalid QR symbol model: " + ((QRBarcodeSymbolModel)symbolModel).ToString());
			}
		}

		// Token: 0x06000618 RID: 1560 RVA: 0x0000D3E0 File Offset: 0x0000C7E0
		private static QRBarcodeSymbolModel ConvertUnmanagedQRSymbolModel(uint symbolModel)
		{
			switch (symbolModel)
			{
			case 134218496U:
				return QRBarcodeSymbolModel.Model2AutoSize;
			case 134218497U:
				return QRBarcodeSymbolModel.Model2Version1;
			case 134218498U:
				return QRBarcodeSymbolModel.Model2Version2;
			case 134218499U:
				return QRBarcodeSymbolModel.Model2Version3;
			case 134218500U:
				return QRBarcodeSymbolModel.Model2Version4;
			case 134218501U:
				return QRBarcodeSymbolModel.Model2Version5;
			case 134218502U:
				return QRBarcodeSymbolModel.Model2Version6;
			case 134218503U:
				return QRBarcodeSymbolModel.Model2Version7;
			case 134218504U:
				return QRBarcodeSymbolModel.Model2Version8;
			case 134218505U:
				return QRBarcodeSymbolModel.Model2Version9;
			case 134218506U:
				return QRBarcodeSymbolModel.Model2Version10;
			case 134218507U:
				return QRBarcodeSymbolModel.Model2Version11;
			case 134218508U:
				return QRBarcodeSymbolModel.Model2Version12;
			case 134218509U:
				return QRBarcodeSymbolModel.Model2Version13;
			case 134218510U:
				return QRBarcodeSymbolModel.Model2Version14;
			case 134218511U:
				return QRBarcodeSymbolModel.Model2Version15;
			case 134218512U:
				return QRBarcodeSymbolModel.Model2Version16;
			case 134218513U:
				return QRBarcodeSymbolModel.Model2Version17;
			case 134218514U:
				return QRBarcodeSymbolModel.Model2Version18;
			case 134218515U:
				return QRBarcodeSymbolModel.Model2Version19;
			case 134218516U:
				return QRBarcodeSymbolModel.Model2Version20;
			case 134218517U:
				return QRBarcodeSymbolModel.Model2Version21;
			case 134218518U:
				return QRBarcodeSymbolModel.Model2Version22;
			case 134218519U:
				return QRBarcodeSymbolModel.Model2Version23;
			case 134218520U:
				return QRBarcodeSymbolModel.Model2Version24;
			case 134218521U:
				return QRBarcodeSymbolModel.Model2Version25;
			case 134218522U:
				return QRBarcodeSymbolModel.Model2Version26;
			case 134218523U:
				return QRBarcodeSymbolModel.Model2Version27;
			case 134218524U:
				return QRBarcodeSymbolModel.Model2Version28;
			case 134218525U:
				return QRBarcodeSymbolModel.Model2Version29;
			case 134218526U:
				return QRBarcodeSymbolModel.Model2Version30;
			case 134218527U:
				return QRBarcodeSymbolModel.Model2Version31;
			case 134218528U:
				return QRBarcodeSymbolModel.Model2Version32;
			case 134218529U:
				return QRBarcodeSymbolModel.Model2Version33;
			case 134218530U:
				return QRBarcodeSymbolModel.Model2Version34;
			case 134218531U:
				return QRBarcodeSymbolModel.Model2Version35;
			case 134218532U:
				return QRBarcodeSymbolModel.Model2Version36;
			case 134218533U:
				return QRBarcodeSymbolModel.Model2Version37;
			case 134218534U:
				return QRBarcodeSymbolModel.Model2Version38;
			case 134218535U:
				return QRBarcodeSymbolModel.Model2Version39;
			case 134218536U:
				return QRBarcodeSymbolModel.Model2Version40;
			case 134218537U:
				return QRBarcodeSymbolModel.Model1AutoSize;
			case 134218538U:
				return QRBarcodeSymbolModel.Model1Version1;
			case 134218539U:
				return QRBarcodeSymbolModel.Model1Version2;
			case 134218540U:
				return QRBarcodeSymbolModel.Model1Version3;
			case 134218541U:
				return QRBarcodeSymbolModel.Model1Version4;
			case 134218542U:
				return QRBarcodeSymbolModel.Model1Version5;
			case 134218543U:
				return QRBarcodeSymbolModel.Model1Version6;
			case 134218544U:
				return QRBarcodeSymbolModel.Model1Version7;
			case 134218545U:
				return QRBarcodeSymbolModel.Model1Version8;
			case 134218546U:
				return QRBarcodeSymbolModel.Model1Version9;
			case 134218547U:
				return QRBarcodeSymbolModel.Model1Version10;
			case 134218548U:
				return QRBarcodeSymbolModel.Model1Version11;
			case 134218549U:
				return QRBarcodeSymbolModel.Model1Version12;
			case 134218550U:
				return QRBarcodeSymbolModel.Model1Version13;
			case 134218551U:
				return QRBarcodeSymbolModel.Model1Version14;
			default:
			{
				uint num = symbolModel;
				throw new ArgumentException("Invalid QR symbol model value: " + num.ToString());
			}
			}
		}

		// Token: 0x06000619 RID: 1561 RVA: 0x0000D598 File Offset: 0x0000C998
		private static uint ConvertAlignment(BarcodeAlignment horizontalAlignment, BarcodeAlignment verticalAlignment)
		{
			uint num = 0U;
			if (horizontalAlignment == BarcodeAlignment.Center)
			{
				num = 8192U;
			}
			else
			{
				num = ((horizontalAlignment == BarcodeAlignment.Far) ? 4096U : num);
			}
			if (verticalAlignment == BarcodeAlignment.Center)
			{
				num |= 32768U;
			}
			else if (verticalAlignment == BarcodeAlignment.Far)
			{
				num |= 16384U;
			}
			return num;
		}

		// Token: 0x0600061A RID: 1562 RVA: 0x0000D5DC File Offset: 0x0000C9DC
		private static int ConvertQRECCLevel(QRBarcodeECCLevel level)
		{
			if (level == QRBarcodeECCLevel.LevelL)
			{
				return 0;
			}
			if (level == QRBarcodeECCLevel.LevelM)
			{
				return 1;
			}
			if (level == QRBarcodeECCLevel.LevelQ)
			{
				return 2;
			}
			if (level != QRBarcodeECCLevel.LevelH)
			{
				throw new ArgumentException("Invalid QR ECC level: " + ((QRBarcodeECCLevel)level).ToString());
			}
			return 3;
		}

		// Token: 0x0600061B RID: 1563 RVA: 0x0000CC70 File Offset: 0x0000C070
		private static uint ConvertAztecSymbolModel(AztecBarcodeSymbolModel symbolModel)
		{
			switch (symbolModel)
			{
			case AztecBarcodeSymbolModel.AutoSize:
				return 553648128U;
			case AztecBarcodeSymbolModel.Compact1:
				return 553648129U;
			case AztecBarcodeSymbolModel.Compact2:
				return 553648130U;
			case AztecBarcodeSymbolModel.Compact3:
				return 553648131U;
			case AztecBarcodeSymbolModel.Compact4:
				return 553648132U;
			case AztecBarcodeSymbolModel.Full1:
				return 553648385U;
			case AztecBarcodeSymbolModel.Full2:
				return 553648386U;
			case AztecBarcodeSymbolModel.Full3:
				return 553648387U;
			case AztecBarcodeSymbolModel.Full4:
				return 553648388U;
			case AztecBarcodeSymbolModel.Full5:
				return 553648389U;
			case AztecBarcodeSymbolModel.Full6:
				return 553648390U;
			case AztecBarcodeSymbolModel.Full7:
				return 553648391U;
			case AztecBarcodeSymbolModel.Full8:
				return 553648392U;
			case AztecBarcodeSymbolModel.Full9:
				return 553648393U;
			case AztecBarcodeSymbolModel.Full10:
				return 553648400U;
			case AztecBarcodeSymbolModel.Full11:
				return 553648401U;
			case AztecBarcodeSymbolModel.Full12:
				return 553648402U;
			case AztecBarcodeSymbolModel.Full13:
				return 553648403U;
			case AztecBarcodeSymbolModel.Full14:
				return 553648404U;
			case AztecBarcodeSymbolModel.Full15:
				return 553648405U;
			case AztecBarcodeSymbolModel.Full16:
				return 553648406U;
			case AztecBarcodeSymbolModel.Full17:
				return 553648407U;
			case AztecBarcodeSymbolModel.Full18:
				return 553648408U;
			case AztecBarcodeSymbolModel.Full19:
				return 553648409U;
			case AztecBarcodeSymbolModel.Full20:
				return 553648416U;
			case AztecBarcodeSymbolModel.Full21:
				return 553648417U;
			case AztecBarcodeSymbolModel.Full22:
				return 553648418U;
			case AztecBarcodeSymbolModel.Full23:
				return 553648419U;
			case AztecBarcodeSymbolModel.Full24:
				return 553648420U;
			case AztecBarcodeSymbolModel.Full25:
				return 553648421U;
			case AztecBarcodeSymbolModel.Full26:
				return 553648422U;
			case AztecBarcodeSymbolModel.Full27:
				return 553648423U;
			case AztecBarcodeSymbolModel.Full28:
				return 553648424U;
			case AztecBarcodeSymbolModel.Full29:
				return 553648425U;
			case AztecBarcodeSymbolModel.Full30:
				return 553648432U;
			case AztecBarcodeSymbolModel.Full31:
				return 553648433U;
			case AztecBarcodeSymbolModel.Full32:
				return 553648434U;
			default:
				throw new ArgumentException("Invalid AztecCode symbol model: " + ((AztecBarcodeSymbolModel)symbolModel).ToString());
			}
		}

		// Token: 0x0600061C RID: 1564 RVA: 0x0000CE24 File Offset: 0x0000C224
		private static AztecBarcodeSymbolModel ConvertUnmanagedAztecSymbolModel(uint symbolModel)
		{
			if (symbolModel <= 553648385U)
			{
				if (symbolModel == 553648385U)
				{
					return AztecBarcodeSymbolModel.Full1;
				}
				if (symbolModel == 553648128U)
				{
					return AztecBarcodeSymbolModel.AutoSize;
				}
				if (symbolModel == 553648129U)
				{
					return AztecBarcodeSymbolModel.Compact1;
				}
				if (symbolModel == 553648130U)
				{
					return AztecBarcodeSymbolModel.Compact2;
				}
				if (symbolModel == 553648131U)
				{
					return AztecBarcodeSymbolModel.Compact3;
				}
				if (symbolModel == 553648132U)
				{
					return AztecBarcodeSymbolModel.Compact4;
				}
			}
			else
			{
				switch (symbolModel)
				{
				case 553648386U:
					return AztecBarcodeSymbolModel.Full2;
				case 553648387U:
					return AztecBarcodeSymbolModel.Full3;
				case 553648388U:
					return AztecBarcodeSymbolModel.Full4;
				case 553648389U:
					return AztecBarcodeSymbolModel.Full5;
				case 553648390U:
					return AztecBarcodeSymbolModel.Full6;
				case 553648391U:
					return AztecBarcodeSymbolModel.Full7;
				case 553648392U:
					return AztecBarcodeSymbolModel.Full8;
				case 553648393U:
					return AztecBarcodeSymbolModel.Full9;
				case 553648400U:
					return AztecBarcodeSymbolModel.Full10;
				case 553648401U:
					return AztecBarcodeSymbolModel.Full11;
				case 553648402U:
					return AztecBarcodeSymbolModel.Full12;
				case 553648403U:
					return AztecBarcodeSymbolModel.Full13;
				case 553648404U:
					return AztecBarcodeSymbolModel.Full14;
				case 553648405U:
					return AztecBarcodeSymbolModel.Full15;
				case 553648406U:
					return AztecBarcodeSymbolModel.Full16;
				case 553648407U:
					return AztecBarcodeSymbolModel.Full17;
				case 553648408U:
					return AztecBarcodeSymbolModel.Full18;
				case 553648409U:
					return AztecBarcodeSymbolModel.Full19;
				case 553648416U:
					return AztecBarcodeSymbolModel.Full20;
				case 553648417U:
					return AztecBarcodeSymbolModel.Full21;
				case 553648418U:
					return AztecBarcodeSymbolModel.Full22;
				case 553648419U:
					return AztecBarcodeSymbolModel.Full23;
				case 553648420U:
					return AztecBarcodeSymbolModel.Full24;
				case 553648421U:
					return AztecBarcodeSymbolModel.Full25;
				case 553648422U:
					return AztecBarcodeSymbolModel.Full26;
				case 553648423U:
					return AztecBarcodeSymbolModel.Full27;
				case 553648424U:
					return AztecBarcodeSymbolModel.Full28;
				case 553648425U:
					return AztecBarcodeSymbolModel.Full29;
				case 553648432U:
					return AztecBarcodeSymbolModel.Full30;
				case 553648433U:
					return AztecBarcodeSymbolModel.Full31;
				case 553648434U:
					return AztecBarcodeSymbolModel.Full32;
				}
			}
			uint num = symbolModel;
			throw new ArgumentException("Invalid AztecCode symbol model value: " + num.ToString());
		}

		// Token: 0x0600061D RID: 1565 RVA: 0x0000CFC0 File Offset: 0x0000C3C0
		private static uint ConvertMaxiSymbolModel(MaxiBarcodeSymbolModel symbolModel)
		{
			if (symbolModel == MaxiBarcodeSymbolModel.MaxiCodeMode2)
			{
				return 570425346U;
			}
			if (symbolModel == MaxiBarcodeSymbolModel.MaxiCodeMode3)
			{
				return 570425347U;
			}
			if (symbolModel == MaxiBarcodeSymbolModel.MaxiCodeMode4)
			{
				return 570425348U;
			}
			if (symbolModel != MaxiBarcodeSymbolModel.MaxiCodeMode5)
			{
				throw new ArgumentException("Invalid MaxiCode symbol model: " + ((MaxiBarcodeSymbolModel)symbolModel).ToString());
			}
			return 570425349U;
		}

		// Token: 0x0600061E RID: 1566 RVA: 0x0000D01C File Offset: 0x0000C41C
		private static MaxiBarcodeSymbolModel ConvertUnmanagedMaxiSymbolModel(uint symbolModel)
		{
			if (symbolModel == 570425346U)
			{
				return MaxiBarcodeSymbolModel.MaxiCodeMode2;
			}
			if (symbolModel == 570425347U)
			{
				return MaxiBarcodeSymbolModel.MaxiCodeMode3;
			}
			if (symbolModel == 570425348U)
			{
				return MaxiBarcodeSymbolModel.MaxiCodeMode4;
			}
			if (symbolModel != 570425349U)
			{
				uint num = symbolModel;
				throw new ArgumentException("Invalid MaxiCode symbol model value: " + num.ToString());
			}
			return MaxiBarcodeSymbolModel.MaxiCodeMode5;
		}

		// Token: 0x0600061F RID: 1567 RVA: 0x0000D06C File Offset: 0x0000C46C
		private static uint ConvertMicroQRSymbolModel(MicroQRBarcodeSymbolModel symbolModel)
		{
			switch (symbolModel)
			{
			case MicroQRBarcodeSymbolModel.AutoSize:
				return 603979776U;
			case MicroQRBarcodeSymbolModel.MicroQRM1:
				return 603979777U;
			case MicroQRBarcodeSymbolModel.MicroQRM2L:
				return 603979778U;
			case MicroQRBarcodeSymbolModel.MicroQRM2M:
				return 603979779U;
			case MicroQRBarcodeSymbolModel.MicroQRM3L:
				return 603979780U;
			case MicroQRBarcodeSymbolModel.MicroQRM3M:
				return 603979781U;
			case MicroQRBarcodeSymbolModel.MicroQRM4L:
				return 603979782U;
			case MicroQRBarcodeSymbolModel.MicroQRM4M:
				return 603979783U;
			case MicroQRBarcodeSymbolModel.MicroQRM4Q:
				return 603979784U;
			default:
				throw new ArgumentException("Invalid MicroQR Code symbol model: " + ((MicroQRBarcodeSymbolModel)symbolModel).ToString());
			}
		}

		// Token: 0x06000620 RID: 1568 RVA: 0x0000D104 File Offset: 0x0000C504
		private static MicroQRBarcodeSymbolModel ConvertUnmanagedMicroQRSymbolModel(uint symbolModel)
		{
			switch (symbolModel)
			{
			case 603979776U:
				return MicroQRBarcodeSymbolModel.AutoSize;
			case 603979777U:
				return MicroQRBarcodeSymbolModel.MicroQRM1;
			case 603979778U:
				return MicroQRBarcodeSymbolModel.MicroQRM2L;
			case 603979779U:
				return MicroQRBarcodeSymbolModel.MicroQRM2M;
			case 603979780U:
				return MicroQRBarcodeSymbolModel.MicroQRM3L;
			case 603979781U:
				return MicroQRBarcodeSymbolModel.MicroQRM3M;
			case 603979782U:
				return MicroQRBarcodeSymbolModel.MicroQRM4L;
			case 603979783U:
				return MicroQRBarcodeSymbolModel.MicroQRM4M;
			case 603979784U:
				return MicroQRBarcodeSymbolModel.MicroQRM4Q;
			default:
			{
				uint num = symbolModel;
				throw new ArgumentException("Invalid MicroQR Code symbol model value: " + num.ToString());
			}
			}
		}

		// Token: 0x06000621 RID: 1569 RVA: 0x0000D628 File Offset: 0x0000CA28
		private static ushort ConvertPDF417ECCLevel(PDF417BarcodeECCLevel level)
		{
			switch (level)
			{
			case PDF417BarcodeECCLevel.Level0:
				return 1;
			case PDF417BarcodeECCLevel.Level1:
				return 2;
			case PDF417BarcodeECCLevel.Level2:
				return 4;
			case PDF417BarcodeECCLevel.Level3:
				return 8;
			case PDF417BarcodeECCLevel.Level4:
				return 16;
			case PDF417BarcodeECCLevel.Level5:
				return 32;
			case PDF417BarcodeECCLevel.Level6:
				return 64;
			case PDF417BarcodeECCLevel.Level7:
				return 128;
			case PDF417BarcodeECCLevel.Level8:
				return 256;
			case PDF417BarcodeECCLevel.UsePercentage:
				return 4095;
			default:
				throw new ArgumentException("Invalid PDF417 ECC level: " + ((PDF417BarcodeECCLevel)level).ToString());
			}
		}

		// Token: 0x06000622 RID: 1570 RVA: 0x0000D6B0 File Offset: 0x0000CAB0
		private unsafe static void ConvertMicroPDF417SymbolSize(MicroPDF417BarcodeSymbolSize symbolSize, ushort* wRows, ushort* wColumns)
		{
			switch (symbolSize)
			{
			case MicroPDF417BarcodeSymbolSize.Smallest:
				*wRows = 0;
				*wColumns = 0;
				break;
			case MicroPDF417BarcodeSymbolSize.Size11X1:
				*wRows = 11;
				*wColumns = 1;
				break;
			case MicroPDF417BarcodeSymbolSize.Size14X1:
				*wRows = 14;
				*wColumns = 1;
				break;
			case MicroPDF417BarcodeSymbolSize.Size17X1:
				*wRows = 17;
				*wColumns = 1;
				break;
			case MicroPDF417BarcodeSymbolSize.Size20X1:
				*wRows = 20;
				*wColumns = 1;
				break;
			case MicroPDF417BarcodeSymbolSize.Size24X1:
				*wRows = 24;
				*wColumns = 1;
				break;
			case MicroPDF417BarcodeSymbolSize.Size28X1:
				*wRows = 28;
				*wColumns = 1;
				break;
			case MicroPDF417BarcodeSymbolSize.Size8X2:
				*wRows = 8;
				*wColumns = 2;
				break;
			case MicroPDF417BarcodeSymbolSize.Size11X2:
				*wRows = 11;
				*wColumns = 2;
				break;
			case MicroPDF417BarcodeSymbolSize.Size14X2:
				*wRows = 14;
				*wColumns = 2;
				break;
			case MicroPDF417BarcodeSymbolSize.Size17X2:
				*wRows = 17;
				*wColumns = 2;
				break;
			case MicroPDF417BarcodeSymbolSize.Size20X2:
				*wRows = 20;
				*wColumns = 2;
				break;
			case MicroPDF417BarcodeSymbolSize.Size23X2:
				*wRows = 23;
				*wColumns = 2;
				break;
			case MicroPDF417BarcodeSymbolSize.Size26X2:
				*wRows = 26;
				*wColumns = 2;
				break;
			case MicroPDF417BarcodeSymbolSize.Size6X3:
				*wRows = 6;
				*wColumns = 3;
				break;
			case MicroPDF417BarcodeSymbolSize.Size8X3:
				*wRows = 8;
				*wColumns = 3;
				break;
			case MicroPDF417BarcodeSymbolSize.Size10X3:
				*wRows = 10;
				*wColumns = 3;
				break;
			case MicroPDF417BarcodeSymbolSize.Size12X3:
				*wRows = 12;
				*wColumns = 3;
				break;
			case MicroPDF417BarcodeSymbolSize.Size15X3:
				*wRows = 15;
				*wColumns = 3;
				break;
			case MicroPDF417BarcodeSymbolSize.Size20X3:
				*wRows = 20;
				*wColumns = 3;
				break;
			case MicroPDF417BarcodeSymbolSize.Size26X3:
				*wRows = 26;
				*wColumns = 3;
				break;
			case MicroPDF417BarcodeSymbolSize.Size32X3:
				*wRows = 32;
				*wColumns = 3;
				break;
			case MicroPDF417BarcodeSymbolSize.Size38X3:
				*wRows = 38;
				*wColumns = 3;
				break;
			case MicroPDF417BarcodeSymbolSize.Size44X3:
				*wRows = 44;
				*wColumns = 3;
				break;
			case MicroPDF417BarcodeSymbolSize.Size4X4:
				*wRows = 4;
				*wColumns = 4;
				break;
			case MicroPDF417BarcodeSymbolSize.Size6X4:
				*wRows = 6;
				*wColumns = 4;
				break;
			case MicroPDF417BarcodeSymbolSize.Size8X4:
				*wRows = 8;
				*wColumns = 4;
				break;
			case MicroPDF417BarcodeSymbolSize.Size10X4:
				*wRows = 10;
				*wColumns = 4;
				break;
			case MicroPDF417BarcodeSymbolSize.Size12X4:
				*wRows = 12;
				*wColumns = 4;
				break;
			case MicroPDF417BarcodeSymbolSize.Size15X4:
				*wRows = 15;
				*wColumns = 4;
				break;
			case MicroPDF417BarcodeSymbolSize.Size20X4:
				*wRows = 20;
				*wColumns = 4;
				break;
			case MicroPDF417BarcodeSymbolSize.Size26X4:
				*wRows = 26;
				*wColumns = 4;
				break;
			case MicroPDF417BarcodeSymbolSize.Size32X4:
				*wRows = 32;
				*wColumns = 4;
				break;
			case MicroPDF417BarcodeSymbolSize.Size38X4:
				*wRows = 38;
				*wColumns = 4;
				break;
			case MicroPDF417BarcodeSymbolSize.Size44X4:
				*wRows = 44;
				*wColumns = 4;
				break;
			default:
				throw new ArgumentException("Invalid MicroPDF417 symbol size: " + ((MicroPDF417BarcodeSymbolSize)symbolSize).ToString());
			}
		}

		// Token: 0x06000623 RID: 1571 RVA: 0x0000D8FC File Offset: 0x0000CCFC
		private static uint ConvertAustralianPostCIFEncoding(AustralianPost4StateBarcodeCIFEncoding encoding)
		{
			if (encoding == AustralianPost4StateBarcodeCIFEncoding.CTable)
			{
				return 0U;
			}
			if (encoding == AustralianPost4StateBarcodeCIFEncoding.NTable)
			{
				return 64U;
			}
			if (encoding != AustralianPost4StateBarcodeCIFEncoding.NoEncoding)
			{
				throw new ArgumentException("Invalid Australian Post 4 State encoding: " + ((AustralianPost4StateBarcodeCIFEncoding)encoding).ToString());
			}
			return 128U;
		}

		// Token: 0x06000624 RID: 1572 RVA: 0x0000D944 File Offset: 0x0000CD44
		private static int ConvertSearchDirection(BarcodeSearchDirection searchDirection)
		{
			if (searchDirection == BarcodeSearchDirection.Horizontal)
			{
				return 32;
			}
			if (searchDirection == BarcodeSearchDirection.Vertical)
			{
				return 64;
			}
			if (searchDirection != BarcodeSearchDirection.HorizontalAndVertical)
			{
				throw new ArgumentException("Invalid barcode search direction:" + ((BarcodeSearchDirection)searchDirection).ToString());
			}
			return 96;
		}

		// Token: 0x06000625 RID: 1573 RVA: 0x0000D98C File Offset: 0x0000CD8C
		public static int ConvertImageType(BarcodeImageType imageType)
		{
			if (imageType == BarcodeImageType.ScannedDocument)
			{
				return 0;
			}
			if (imageType != BarcodeImageType.Picture)
			{
				throw new ArgumentException("Invalid barcode image type:" + ((BarcodeImageType)imageType).ToString());
			}
			return 134217728;
		}

		// Token: 0x06000626 RID: 1574 RVA: 0x0000D9D0 File Offset: 0x0000CDD0
		private static uint ConvertPDF417ReadMode(PDF417BarcodeReadMode readMode)
		{
			if (readMode == PDF417BarcodeReadMode.Mode0)
			{
				return 0U;
			}
			if (readMode == PDF417BarcodeReadMode.Mode1)
			{
				return 4096U;
			}
			if (readMode == PDF417BarcodeReadMode.Mode2)
			{
				return 16384U;
			}
			if (readMode == PDF417BarcodeReadMode.Mode3Basic)
			{
				return 20480U;
			}
			if (readMode != PDF417BarcodeReadMode.Mode3Extended)
			{
				throw new ArgumentException("Invalid PDF417 read mode:" + ((PDF417BarcodeReadMode)readMode).ToString());
			}
			return 32768U;
		}

		// Token: 0x06000627 RID: 1575 RVA: 0x0000DA30 File Offset: 0x0000CE30
		private static uint ConvertMicroPDF417ReadMode(MicroPDF417BarcodeReadMode readMode)
		{
			switch (readMode)
			{
			case MicroPDF417BarcodeReadMode.Mode0:
				return 0U;
			case MicroPDF417BarcodeReadMode.Mode1:
				return 4096U;
			case MicroPDF417BarcodeReadMode.Mode2:
				return 16384U;
			case MicroPDF417BarcodeReadMode.Mode3Basic:
				return 20480U;
			case MicroPDF417BarcodeReadMode.Mode3Extended:
				return 32768U;
			case MicroPDF417BarcodeReadMode.ModeMicroPDF417Basic:
				return 36864U;
			case MicroPDF417BarcodeReadMode.ModeMicroPDF417Extended:
				return 49152U;
			default:
				throw new ArgumentException("Invalid MicroPDF417 read mode:" + ((MicroPDF417BarcodeReadMode)readMode).ToString());
			}
		}

		// Token: 0x06000628 RID: 1576 RVA: 0x0000DAB0 File Offset: 0x0000CEB0
		private static uint ConvertCode11CheckDigitType(Code11BarcodeCheckDigitType digitType)
		{
			if (digitType == Code11BarcodeCheckDigitType.CDigit)
			{
				return 0U;
			}
			if (digitType != Code11BarcodeCheckDigitType.CAndKDigits)
			{
				throw new ArgumentException("Invalid Code 11 check digit type:" + ((Code11BarcodeCheckDigitType)digitType).ToString());
			}
			return 16U;
		}

		// Token: 0x06000629 RID: 1577 RVA: 0x0000DAF0 File Offset: 0x0000CEF0
		private static uint ConvertMSIModuloType(MSIBarcodeModuloType moduloType)
		{
			if (moduloType == MSIBarcodeModuloType.Modulo10)
			{
				return 0U;
			}
			if (moduloType == MSIBarcodeModuloType.TwoModulo10)
			{
				return 1U;
			}
			if (moduloType == MSIBarcodeModuloType.Modulo11)
			{
				return 2U;
			}
			if (moduloType != MSIBarcodeModuloType.Modulo11And10)
			{
				throw new ArgumentException("Invalid MSI modulo type:" + ((MSIBarcodeModuloType)moduloType).ToString());
			}
			return 3U;
		}
	}
}
