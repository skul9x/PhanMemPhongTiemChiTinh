using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using Leadtools.Forms;
using Leadtools.Internal;

namespace Leadtools.Barcode
{
	// Token: 0x02000246 RID: 582
	public sealed class BarcodeReader
	{
		// Token: 0x060005C7 RID: 1479 RVA: 0x0000A688 File Offset: 0x00009A88
		public BarcodeSymbology[] GetAvailableSymbologies()
		{
			List<BarcodeSymbology> list = new List<BarcodeSymbology>();
			if (!RasterSupport.IsLocked(RasterSupportType.Barcodes1D) && <Module>.LoadBarcodeReadDll((BarcodeDllType)0) == 1)
			{
				list.AddRange(new OneDBarcodeReadOptions().GetSupportedSymbologies());
				list.AddRange(new FourStateBarcodeReadOptions().GetSupportedSymbologies());
				list.AddRange(new GS1DatabarStackedBarcodeReadOptions().GetSupportedSymbologies());
				list.AddRange(new PatchCodeBarcodeReadOptions().GetSupportedSymbologies());
				list.AddRange(new PostNetPlanetBarcodeReadOptions().GetSupportedSymbologies());
			}
			if (!RasterSupport.IsLocked(RasterSupportType.Barcodes2D) && <Module>.LoadBarcodeReadDll((BarcodeDllType)1) == 1)
			{
				list.AddRange(new PDF417BarcodeReadOptions().GetSupportedSymbologies());
				list.AddRange(new MicroPDF417BarcodeReadOptions().GetSupportedSymbologies());
			}
			if (!RasterSupport.IsLocked(RasterSupportType.Barcodes2D) && <Module>.LoadBarcodeReadDll((BarcodeDllType)2) == 1)
			{
				list.AddRange(new DatamatrixBarcodeReadOptions().GetSupportedSymbologies());
			}
			if (!RasterSupport.IsLocked(RasterSupportType.Barcodes2D) && <Module>.LoadBarcodeReadDll((BarcodeDllType)3) == 1)
			{
				list.AddRange(new QRBarcodeReadOptions().GetSupportedSymbologies());
			}
			if (!RasterSupport.IsLocked(RasterSupportType.Barcodes2D) && <Module>.LoadBarcodeReadDll((BarcodeDllType)4) == 1)
			{
				list.AddRange(new AztecBarcodeReadOptions().GetSupportedSymbologies());
			}
			if (!RasterSupport.IsLocked(RasterSupportType.Barcodes2D) && <Module>.LoadBarcodeReadDll((BarcodeDllType)5) == 1)
			{
				list.AddRange(new MaxiBarcodeReadOptions().GetSupportedSymbologies());
			}
			if (!RasterSupport.IsLocked(RasterSupportType.Barcodes2D) && <Module>.LoadBarcodeReadDll((BarcodeDllType)6) == 1)
			{
				list.AddRange(new MicroQRBarcodeReadOptions().GetSupportedSymbologies());
			}
			return list.ToArray();
		}

		// Token: 0x060005C8 RID: 1480 RVA: 0x0000A7D8 File Offset: 0x00009BD8
		public static Type GetBarcodeReadOptionsType(BarcodeSymbology symbology)
		{
			return BarcodeHelper.GetBarcodeReadOptionsType(symbology);
		}

		// Token: 0x060005C9 RID: 1481 RVA: 0x0000A7EC File Offset: 0x00009BEC
		internal BarcodeReader(BarcodeEngine engine)
		{
			this._engine = engine;
			this._maximumImageWidth = 0;
			this._maximumImageHeight = 0;
			this._errorMode = BarcodeReaderErrorMode.Default;
			base..ctor();
			this._defaultOptions = new BarcodeReadOptions[]
			{
				new OneDBarcodeReadOptions(),
				new QRBarcodeReadOptions(),
				new PDF417BarcodeReadOptions(),
				new MicroPDF417BarcodeReadOptions(),
				new DatamatrixBarcodeReadOptions(),
				new FourStateBarcodeReadOptions(),
				new PostNetPlanetBarcodeReadOptions(),
				new GS1DatabarStackedBarcodeReadOptions(),
				new PatchCodeBarcodeReadOptions(),
				new AztecBarcodeReadOptions(),
				new MaxiBarcodeReadOptions(),
				new MicroQRBarcodeReadOptions()
			};
		}

		// Token: 0x060005CA RID: 1482 RVA: 0x00009E10 File Offset: 0x00009210
		private BarcodeReader()
		{
		}

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x060005CB RID: 1483 RVA: 0x00009E24 File Offset: 0x00009224
		public BarcodeEngine Engine
		{
			get
			{
				return this._engine;
			}
		}

		// Token: 0x060005CC RID: 1484 RVA: 0x0000A8C0 File Offset: 0x00009CC0
		public void LoadOptions(Stream stream)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			BarcodeSerializer.LoadReadOptionsArray(this._defaultOptions, null, stream);
		}

		// Token: 0x060005CD RID: 1485 RVA: 0x0000A890 File Offset: 0x00009C90
		public void LoadOptions(string fileName)
		{
			if (fileName == null)
			{
				throw new ArgumentNullException("fileName");
			}
			BarcodeSerializer.LoadReadOptionsArray(this._defaultOptions, fileName, null);
		}

		// Token: 0x060005CE RID: 1486 RVA: 0x0000A918 File Offset: 0x00009D18
		public void SaveOptions(Stream stream)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			BarcodeSerializer.SaveReadOptionsArray(this._defaultOptions, null, stream);
		}

		// Token: 0x060005CF RID: 1487 RVA: 0x0000A8E8 File Offset: 0x00009CE8
		public void SaveOptions(string fileName)
		{
			if (fileName == null)
			{
				throw new ArgumentNullException("fileName");
			}
			BarcodeSerializer.SaveReadOptionsArray(this._defaultOptions, fileName, null);
		}

		// Token: 0x060005D0 RID: 1488 RVA: 0x0000A940 File Offset: 0x00009D40
		private BarcodeReadOptions[] CombineOptions(BarcodeReadOptions[] userOptions, BarcodeReadOptions[] defaultOptions)
		{
			List<BarcodeReadOptions> list = new List<BarcodeReadOptions>();
			list.AddRange(defaultOptions);
			if (userOptions != null)
			{
				int num = 0;
				if (0 < userOptions.Length)
				{
					do
					{
						BarcodeReadOptions barcodeReadOptions = userOptions[num];
						if (barcodeReadOptions != null)
						{
							Type type = barcodeReadOptions.GetType();
							bool flag = false;
							int num2 = 0;
							if (0 < list.Count)
							{
								while (!flag)
								{
									if (list[num2].GetType() == type)
									{
										list[num2] = barcodeReadOptions;
										flag = true;
									}
									num2++;
									if (num2 >= list.Count)
									{
										break;
									}
								}
							}
						}
						num++;
					}
					while (num < userOptions.Length);
				}
			}
			return list.ToArray();
		}

		// Token: 0x060005D1 RID: 1489 RVA: 0x00009E38 File Offset: 0x00009238
		public BarcodeReadOptions[] GetAllDefaultOptions()
		{
			return this._defaultOptions;
		}

		// Token: 0x060005D2 RID: 1490 RVA: 0x0000A9BC File Offset: 0x00009DBC
		public BarcodeReadOptions GetDefaultOptions(BarcodeSymbology symbology)
		{
			if (symbology == BarcodeSymbology.Unknown)
			{
				throw new ArgumentException("Cannot be of type 'Unknown'", "symbology");
			}
			BarcodeReadOptions options = BarcodeReader.GetOptions(symbology, this._defaultOptions);
			if (options == null)
			{
				throw new InvalidOperationException("Could not find options for symbology: " + ((BarcodeSymbology)symbology).ToString());
			}
			return options;
		}

		// Token: 0x060005D3 RID: 1491 RVA: 0x0000AA14 File Offset: 0x00009E14
		private static BarcodeReadOptions GetOptions(BarcodeSymbology symbology, BarcodeReadOptions[] options)
		{
			int num = 0;
			if (0 < options.Length)
			{
				do
				{
					BarcodeReadOptions barcodeReadOptions = options[num];
					BarcodeSymbology[] supportedSymbologies = barcodeReadOptions.GetSupportedSymbologies();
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
						return barcodeReadOptions;
					}
					IL_2B:
					num++;
				}
				while (num < options.Length);
			}
			return null;
		}

		// Token: 0x14000001 RID: 1
		// (add) Token: 0x060005D4 RID: 1492 RVA: 0x00009E4C File Offset: 0x0000924C
		// (remove) Token: 0x060005D5 RID: 1493 RVA: 0x00009E70 File Offset: 0x00009270
		public event EventHandler<BarcodeReadSymbologyEventArgs> ReadSymbology
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				this.<backing_store>ReadSymbology = (EventHandler<BarcodeReadSymbologyEventArgs>)Delegate.Combine(this.<backing_store>ReadSymbology, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				this.<backing_store>ReadSymbology = (EventHandler<BarcodeReadSymbologyEventArgs>)Delegate.Remove(this.<backing_store>ReadSymbology, value);
			}
		}

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x060005D7 RID: 1495 RVA: 0x00009EB4 File Offset: 0x000092B4
		// (set) Token: 0x060005D8 RID: 1496 RVA: 0x00009EC8 File Offset: 0x000092C8
		public BarcodeImageType ImageType
		{
			get
			{
				return this._imageType;
			}
			set
			{
				this._imageType = value;
			}
		}

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x060005D9 RID: 1497 RVA: 0x00009EDC File Offset: 0x000092DC
		// (set) Token: 0x060005DA RID: 1498 RVA: 0x00009EF0 File Offset: 0x000092F0
		public int MaximumImageWidth
		{
			get
			{
				return this._maximumImageWidth;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentOutOfRangeException("MaximumImageWidth", "Must be a value greater than or equal to 0");
				}
				this._maximumImageWidth = value;
			}
		}

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x060005DB RID: 1499 RVA: 0x00009F18 File Offset: 0x00009318
		// (set) Token: 0x060005DC RID: 1500 RVA: 0x00009F2C File Offset: 0x0000932C
		public int MaximumImageHeight
		{
			get
			{
				return this._maximumImageHeight;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentOutOfRangeException("MaximumImageHeight", "Must be a value greater than or equal to 0");
				}
				this._maximumImageHeight = value;
			}
		}

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x060005DD RID: 1501 RVA: 0x00009F54 File Offset: 0x00009354
		// (set) Token: 0x060005DE RID: 1502 RVA: 0x00009F68 File Offset: 0x00009368
		public BarcodeReaderErrorMode ErrorMode
		{
			get
			{
				return this._errorMode;
			}
			set
			{
				this._errorMode = value;
			}
		}

		// Token: 0x060005DF RID: 1503 RVA: 0x0000AB64 File Offset: 0x00009F64
		public BarcodeData ReadBarcode(RasterImage image, LogicalRectangle searchBounds, BarcodeSymbology[] symbologies, BarcodeReadOptions[] options)
		{
			BarcodeData[] array = this.ReadBarcodes(image, searchBounds, 1, symbologies, options);
			if (array.Length > 0)
			{
				return array[0];
			}
			return null;
		}

		// Token: 0x060005E0 RID: 1504 RVA: 0x0000AB40 File Offset: 0x00009F40
		public BarcodeData ReadBarcode(RasterImage image, LogicalRectangle searchBounds, BarcodeSymbology[] symbologies)
		{
			BarcodeData[] array = this.ReadBarcodes(image, searchBounds, 1, symbologies, null);
			if (array.Length > 0)
			{
				return array[0];
			}
			return null;
		}

		// Token: 0x060005E1 RID: 1505 RVA: 0x0000AA74 File Offset: 0x00009E74
		public BarcodeData ReadBarcode(RasterImage image, LogicalRectangle searchBounds, BarcodeSymbology symbology, BarcodeReadOptions options)
		{
			if (image == null)
			{
				throw new ArgumentNullException("image");
			}
			if (options != null)
			{
				if (symbology == BarcodeSymbology.Unknown)
				{
					goto IL_5C;
				}
				if (!options.IsSupportedSymbology(symbology))
				{
					object[] args = new object[]
					{
						options.GetType().FullName,
						symbology
					};
					throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, "Read options type '{0}' is not associated with barcode symbology '{1}'", args), "options");
				}
			}
			BarcodeData[] array;
			if (symbology != BarcodeSymbology.Unknown)
			{
				array = this.ReadBarcodes(image, searchBounds, 1, new BarcodeSymbology[]
				{
					symbology
				}, new BarcodeReadOptions[]
				{
					options
				});
				goto IL_B4;
			}
			IL_5C:
			if (options == null)
			{
				array = this.ReadBarcodes(image, searchBounds, 1, null, null);
			}
			else
			{
				BarcodeReadOptions[] options2 = new BarcodeReadOptions[]
				{
					options
				};
				array = this.ReadBarcodes(image, searchBounds, 1, options.GetSupportedSymbologies(), options2);
			}
			IL_B4:
			if (array.Length > 0)
			{
				return array[0];
			}
			return null;
		}

		// Token: 0x060005E2 RID: 1506 RVA: 0x0000AA5C File Offset: 0x00009E5C
		public BarcodeData ReadBarcode(RasterImage image, LogicalRectangle searchBounds, BarcodeSymbology symbology)
		{
			return this.ReadBarcode(image, searchBounds, symbology, null);
		}

		// Token: 0x060005E3 RID: 1507 RVA: 0x0000ABA4 File Offset: 0x00009FA4
		public BarcodeData[] ReadBarcodes(RasterImage image, LogicalRectangle searchBounds, int maximumBarcodes, BarcodeSymbology[] symbologies, BarcodeReadOptions[] options)
		{
			if (image == null)
			{
				throw new ArgumentNullException("image");
			}
			if (maximumBarcodes < 0)
			{
				throw new ArgumentOutOfRangeException("maximumBarcodes", "Must be a value greater than or equal to 0");
			}
			if (symbologies != null)
			{
				int num = symbologies.Length;
				if (num != 1 || symbologies[0] != BarcodeSymbology.Unknown)
				{
					if (num == 0)
					{
						return new BarcodeData[0];
					}
					goto IL_46;
				}
			}
			symbologies = this.GetAvailableSymbologies();
			IL_46:
			int num2 = 0;
			int num3 = symbologies.Length;
			if (0 < num3)
			{
				while (symbologies[num2] != BarcodeSymbology.Unknown)
				{
					num2++;
					if (num2 >= num3)
					{
						goto IL_70;
					}
				}
				throw new ArgumentException("'Unknown' is not a valid symbology in this context", "symbologies");
			}
			IL_70:
			BarcodeReadOptions[] defaultOptions = this._defaultOptions;
			BarcodeReadOptions[] options2 = this.CombineOptions(options, defaultOptions);
			if (searchBounds.IsEmpty)
			{
				if (image.HasRegion)
				{
					LeadRect regionBounds = image.GetRegionBounds(null);
					LogicalRectangle logicalRectangle = new LogicalRectangle(regionBounds);
					searchBounds = logicalRectangle;
				}
				else
				{
					LogicalRectangle logicalRectangle2 = new LogicalRectangle(0.0, 0.0, (double)image.ImageWidth, (double)image.ImageHeight, LogicalUnit.Pixel);
					searchBounds = logicalRectangle2;
				}
			}
			return this.DoReadBarcodes(image, searchBounds, maximumBarcodes, symbologies, options2);
		}

		// Token: 0x060005E4 RID: 1508 RVA: 0x0000AB88 File Offset: 0x00009F88
		public BarcodeData[] ReadBarcodes(RasterImage image, LogicalRectangle searchBounds, int maximumBarcodes, BarcodeSymbology[] symbologies)
		{
			return this.ReadBarcodes(image, searchBounds, maximumBarcodes, symbologies, null);
		}

		// Token: 0x060005E5 RID: 1509 RVA: 0x0000ADE4 File Offset: 0x0000A1E4
		private unsafe double CalculateResizeRatio(_BITMAPHANDLE* bitmapHandle)
		{
			int num = *(int*)(bitmapHandle + 64L / (long)sizeof(_BITMAPHANDLE));
			int num2;
			if (num != 6 && num != 8 && num != 5 && num != 7)
			{
				num2 = *(int*)(bitmapHandle + 20L / (long)sizeof(_BITMAPHANDLE));
			}
			else
			{
				num2 = *(int*)(bitmapHandle + 24L / (long)sizeof(_BITMAPHANDLE));
			}
			int num3;
			if (num != 6 && num != 8 && num != 5 && num != 7)
			{
				num3 = *(int*)(bitmapHandle + 24L / (long)sizeof(_BITMAPHANDLE));
			}
			else
			{
				num3 = *(int*)(bitmapHandle + 20L / (long)sizeof(_BITMAPHANDLE));
			}
			int maximumImageWidth = this._maximumImageWidth;
			int num4 = (maximumImageWidth > 0) ? maximumImageWidth : int.MaxValue;
			int maximumImageHeight = this._maximumImageHeight;
			int num5 = (maximumImageHeight > 0) ? maximumImageHeight : int.MaxValue;
			double num6 = 1.0;
			if (num2 > num4 || num3 > num5)
			{
				if (num4 > num5)
				{
					num6 = (double)num4 / (double)num2;
					double num7 = (double)num3;
					double num8 = (double)num5;
					if (num7 * num6 > num8)
					{
						num6 = num8 / num7;
					}
				}
				else
				{
					num6 = (double)num5 / (double)num3;
					double num9 = (double)num2;
					double num10 = (double)num4;
					if (num9 * num6 > num10)
					{
						num6 = num10 / num9;
					}
				}
			}
			return num6;
		}

		// Token: 0x060005E6 RID: 1510 RVA: 0x0000AED0 File Offset: 0x0000A2D0
		private unsafe tagRECT* GetBarcodeBitmap(tagRECT* A_1, _BITMAPHANDLE* originalBitmapHandle, _BITMAPHANDLE* barcodeBitmapHandle, LogicalRectangle searchBounds, BarcodeReadOptions[] options, ref double resizeRatio)
		{
			int num = *(int*)(originalBitmapHandle + 100L / (long)sizeof(_BITMAPHANDLE));
			int num2 = (num > 0) ? num : 96;
			int num3 = *(int*)(originalBitmapHandle + 104L / (long)sizeof(_BITMAPHANDLE));
			int num4 = (num3 > 0) ? num3 : 96;
			LeadRect leadRect = searchBounds.ToRectangle((double)num2, (double)num4);
			*(int*)A_1 = leadRect.Left;
			*(int*)(A_1 + 4L / (long)sizeof(tagRECT)) = leadRect.Top;
			*(int*)(A_1 + 8L / (long)sizeof(tagRECT)) = leadRect.Right;
			int bottom = leadRect.Bottom;
			*(int*)(A_1 + 12L / (long)sizeof(tagRECT)) = bottom;
			bool flag = false;
			_BITMAPHANDLE* bitmapHandle;
			if (*(int*)A_1 == 0 && *(int*)(A_1 + 4L / (long)sizeof(tagRECT)) == 0)
			{
				int num5 = *(int*)(originalBitmapHandle + 64L / (long)sizeof(_BITMAPHANDLE));
				int num6;
				if (num5 != 6 && num5 != 8 && num5 != 5 && num5 != 7)
				{
					num6 = *(int*)(originalBitmapHandle + 20L / (long)sizeof(_BITMAPHANDLE));
				}
				else
				{
					num6 = *(int*)(originalBitmapHandle + 24L / (long)sizeof(_BITMAPHANDLE));
				}
				if (*(int*)(A_1 + 8L / (long)sizeof(tagRECT)) == num6)
				{
					int num7;
					if (num5 != 6 && num5 != 8 && num5 != 5 && num5 != 7)
					{
						num7 = *(int*)(originalBitmapHandle + 24L / (long)sizeof(_BITMAPHANDLE));
					}
					else
					{
						num7 = *(int*)(originalBitmapHandle + 20L / (long)sizeof(_BITMAPHANDLE));
					}
					if (bottom == num7)
					{
						bitmapHandle = originalBitmapHandle;
						goto IL_13D;
					}
				}
			}
			tagRECT tagRECT;
			cpblk(ref tagRECT, A_1, 16);
			LtKrnExports.L_RectToBitmap((void*)originalBitmapHandle, 1, (void*)(&tagRECT));
			uint uHeight = (uint)(*(ref tagRECT + 12) - *(ref tagRECT + 4));
			uint uWidth = *(ref tagRECT + 8) - tagRECT;
			int num8 = LtKrnExports.L_CopyBitmapRect((void*)barcodeBitmapHandle, (void*)originalBitmapHandle, 284U, tagRECT, *(ref tagRECT + 4), uWidth, uHeight);
			flag = true;
			if (num8 != 1)
			{
				goto IL_2FF;
			}
			bitmapHandle = barcodeBitmapHandle;
			IL_13D:
			double num9 = this.CalculateResizeRatio(bitmapHandle);
			resizeRatio = num9;
			if (num9 != 1.0)
			{
				int num12;
				int num14;
				if (flag)
				{
					int num10 = *(int*)(barcodeBitmapHandle + 64L / (long)sizeof(_BITMAPHANDLE));
					int num11;
					if (num10 != 6 && num10 != 8 && num10 != 5 && num10 != 7)
					{
						num11 = *(int*)(barcodeBitmapHandle + 20L / (long)sizeof(_BITMAPHANDLE));
					}
					else
					{
						num11 = *(int*)(barcodeBitmapHandle + 24L / (long)sizeof(_BITMAPHANDLE));
					}
					num12 = num11;
					int num13;
					if (num10 != 6 && num10 != 8 && num10 != 5 && num10 != 7)
					{
						num13 = *(int*)(barcodeBitmapHandle + 24L / (long)sizeof(_BITMAPHANDLE));
					}
					else
					{
						num13 = *(int*)(barcodeBitmapHandle + 20L / (long)sizeof(_BITMAPHANDLE));
					}
					num14 = num13;
				}
				else
				{
					int num5 = *(int*)(originalBitmapHandle + 64L / (long)sizeof(_BITMAPHANDLE));
					int num15;
					if (num5 != 6 && num5 != 8 && num5 != 5 && num5 != 7)
					{
						num15 = *(int*)(originalBitmapHandle + 20L / (long)sizeof(_BITMAPHANDLE));
					}
					else
					{
						num15 = *(int*)(originalBitmapHandle + 24L / (long)sizeof(_BITMAPHANDLE));
					}
					num12 = num15;
					int num16;
					if (num5 != 6 && num5 != 8 && num5 != 5 && num5 != 7)
					{
						num16 = *(int*)(originalBitmapHandle + 24L / (long)sizeof(_BITMAPHANDLE));
					}
					else
					{
						num16 = *(int*)(originalBitmapHandle + 20L / (long)sizeof(_BITMAPHANDLE));
					}
					num14 = num16;
				}
				int nWidth = (int)((double)num12 * num9);
				int nHeight = (int)((double)num14 * num9);
				if (flag)
				{
					num8 = LtKrnExports.L_SizeBitmap((void*)barcodeBitmapHandle, nWidth, nHeight, 0U);
				}
				else
				{
					int nBitsPerPixel = *(int*)(originalBitmapHandle + 28L / (long)sizeof(_BITMAPHANDLE));
					num8 = LtKrnExports.L_InitBitmap((void*)barcodeBitmapHandle, 284U, nWidth, nHeight, nBitsPerPixel);
					if (num8 != 1)
					{
						goto IL_2FF;
					}
					num8 = LtKrnExports.L_AllocateBitmap((void*)barcodeBitmapHandle, 1U);
					if (num8 != 1)
					{
						goto IL_2FF;
					}
					if (*(int*)(originalBitmapHandle + 28L / (long)sizeof(_BITMAPHANDLE)) <= 8)
					{
						num8 = LtKrnExports.L_CopyBitmapPalette((void*)barcodeBitmapHandle, (void*)originalBitmapHandle);
					}
					if (num8 != 1)
					{
						goto IL_2FF;
					}
					*(int*)(barcodeBitmapHandle + 64L / (long)sizeof(_BITMAPHANDLE)) = *(int*)(originalBitmapHandle + 64L / (long)sizeof(_BITMAPHANDLE));
					*(int*)(barcodeBitmapHandle + 100L / (long)sizeof(_BITMAPHANDLE)) = *(int*)(originalBitmapHandle + 100L / (long)sizeof(_BITMAPHANDLE));
					*(int*)(barcodeBitmapHandle + 104L / (long)sizeof(_BITMAPHANDLE)) = *(int*)(originalBitmapHandle + 104L / (long)sizeof(_BITMAPHANDLE));
					*(int*)(barcodeBitmapHandle + 68L / (long)sizeof(_BITMAPHANDLE)) = *(int*)(originalBitmapHandle + 68L / (long)sizeof(_BITMAPHANDLE));
					num8 = LtKrnExports.L_ResizeBitmap((void*)originalBitmapHandle, (void*)barcodeBitmapHandle, 0U);
				}
			}
			else
			{
				if (flag)
				{
					return A_1;
				}
				num8 = LtKrnExports.L_CopyBitmap((void*)barcodeBitmapHandle, (void*)originalBitmapHandle, 284U);
			}
			if (num8 == 1)
			{
				return A_1;
			}
			IL_2FF:
			if ((*(int*)(barcodeBitmapHandle + 48L / (long)sizeof(_BITMAPHANDLE)) & 1) != 0)
			{
				LtKrnExports.L_FreeBitmap((void*)barcodeBitmapHandle);
			}
			if (num8 != 1)
			{
				throw new RasterException((RasterExceptionCode)num8);
			}
			return A_1;
		}

		// Token: 0x060005E7 RID: 1511 RVA: 0x0000B1FC File Offset: 0x0000A5FC
		private unsafe BarcodeData[] DoReadBarcodes(RasterImage image, LogicalRectangle searchBounds, int maximumBarcodes, BarcodeSymbology[] symbologies, BarcodeReadOptions[] options)
		{
			_BITMAPHANDLE* ptr = (_BITMAPHANDLE*)image.CurrentBitmapHandle.ToPointer();
			_BITMAPHANDLE bitmaphandle = 0;
			initblk(ref bitmaphandle + 4, 0, 280L);
			double num = 1.0;
			tagRECT tagRECT;
			this.GetBarcodeBitmap(&tagRECT, ptr, &bitmaphandle, searchBounds, options, ref num);
			BarcodeData[] result;
			try
			{
				int num2 = 0;
				bool flag = false;
				List<BarcodeData> list = new List<BarcodeData>();
				BarcodeSymbology[][] array = this.ArrangeToMajorSymbologies(symbologies);
				_tagBARCODEDOUBLEPASSDATA tagBARCODEDOUBLEPASSDATA = 0;
				initblk(ref tagBARCODEDOUBLEPASSDATA + 4, 0, 20L);
				int num3 = 0;
				while (num3 < array.Length && !flag)
				{
					BarcodeSymbology[] array2 = array[num3];
					if (array2 != null && array2.Length > 0)
					{
						BarcodeReadOptions options2 = BarcodeReader.GetOptions(array2[0], options);
						uint num4 = 0U;
						uint num5 = 0U;
						_tagBarCodeColor tagBarCodeColor = 0;
						initblk(ref tagBarCodeColor + 4, 0, 8L);
						_tagBarCode1D tagBarCode1D = 0;
						initblk(ref tagBarCode1D + 4, 0, 40L);
						_tagBarCodeReadPDF tagBarCodeReadPDF = 0;
						initblk(ref tagBarCodeReadPDF + 4, 0, 4L);
						_tagBarCodeData* ptr2 = null;
						BarcodeReadSymbologyEventArgs barcodeReadSymbologyEventArgs = new BarcodeReadSymbologyEventArgs();
						try
						{
							M2U.ToUnmanagedReadOptions(&bitmaphandle, array2, options2, ref num4, ref num5, ref tagBarCodeColor, ref tagBarCode1D, ref tagBarCodeReadPDF);
							num5 |= (uint)M2U.ConvertImageType(this.ImageType);
							barcodeReadSymbologyEventArgs.SetValues(BarcodeReadSymbologyOperation.PreRead, array2, options2, null, null);
							this.raise_ReadSymbology(this, barcodeReadSymbologyEventArgs);
							if (barcodeReadSymbologyEventArgs.Status == BarcodeReadSymbologyStatus.Continue)
							{
								_tagBarCodeReadPDF* ptr3 = ref (tagBarCodeReadPDF != 0) ? ref tagBarCodeReadPDF : 0L;
								_tagBarCode1D* ptr4 = ref (tagBarCode1D != 0) ? ref tagBarCode1D : 0L;
								int num6;
								if (maximumBarcodes > 0)
								{
									num6 = maximumBarcodes - num2;
								}
								else
								{
									num6 = 0;
								}
								int num7 = <Module>.IntBarCodeRead(&bitmaphandle, null, num4, 0, num5, num6, ptr4, ptr3, &tagBarCodeColor, &ptr2, 68U, 0, &tagBARCODEDOUBLEPASSDATA);
								tagBARCODEDOUBLEPASSDATA = 0;
								if (num7 != -410 && num7 != -431)
								{
									if (num7 != 1)
									{
										if (num7 == -417)
										{
											barcodeReadSymbologyEventArgs.SetValues(BarcodeReadSymbologyOperation.PostRead, array2, options2, null, null);
											this.raise_ReadSymbology(this, barcodeReadSymbologyEventArgs);
											goto IL_2FC;
										}
										Exception ex = BarcodeException.GetException(num7);
										barcodeReadSymbologyEventArgs.SetValues(BarcodeReadSymbologyOperation.PostRead, array2, options2, null, ex);
										this.raise_ReadSymbology(this, barcodeReadSymbologyEventArgs);
										if (ex == null)
										{
											goto IL_2FC;
										}
										if (this.ErrorMode == BarcodeReaderErrorMode.IgnoreAll)
										{
											ex = null;
										}
										if (ex != null)
										{
											throw ex;
										}
										goto IL_2FC;
									}
								}
								int num8 = *(int*)(ptr2 + 48L / (long)sizeof(_tagBarCodeData));
								int num9 = 0;
								while (num9 < num8 && barcodeReadSymbologyEventArgs.Status != BarcodeReadSymbologyStatus.Abort)
								{
									BarcodeData barcodeData = M2U.UnmanagedToManagedData((long)num9 * 68L + ptr2 / sizeof(_tagBarCodeData));
									LogicalRectangle bounds = barcodeData.Bounds;
									if (bounds.Unit != LogicalUnit.Pixel)
									{
										double num10 = (double)(*(int*)(ptr + 104L / (long)sizeof(_BITMAPHANDLE)));
										double num11 = (double)(*(int*)(ptr + 100L / (long)sizeof(_BITMAPHANDLE)));
										bounds.Convert(num11, num10, LogicalUnit.Pixel, num11, num10);
									}
									if (num != 1.0)
									{
										bounds = LogicalRectangle.FromLTRB((double)((int)(bounds.Left / num)), (double)((int)(bounds.Top / num)), (double)((int)(bounds.Right / num)), (double)((int)(bounds.Bottom / num)), LogicalUnit.Pixel);
									}
									if (tagRECT != null || *(ref tagRECT + 4) != 0)
									{
										bounds.Offset(tagRECT, (double)(*(ref tagRECT + 4)));
									}
									barcodeData.Bounds = bounds;
									barcodeReadSymbologyEventArgs.SetValues(BarcodeReadSymbologyOperation.PostRead, array2, options2, barcodeData, null);
									this.raise_ReadSymbology(this, barcodeReadSymbologyEventArgs);
									if (barcodeReadSymbologyEventArgs.Status == BarcodeReadSymbologyStatus.Continue)
									{
										num2 += num8;
										if (maximumBarcodes > 0)
										{
											flag = (maximumBarcodes - num2 < 1 || flag);
										}
										list.Add(barcodeData);
									}
									num9++;
								}
							}
							IL_2FC:
							flag = (barcodeReadSymbologyEventArgs.Status == BarcodeReadSymbologyStatus.Abort || flag);
						}
						finally
						{
							if (ptr2 != null)
							{
								<Module>.L_BarCodeFree(&ptr2);
							}
						}
					}
					num3++;
				}
				result = list.ToArray();
			}
			finally
			{
				if ((*(ref bitmaphandle + 48) & 1) != 0)
				{
					LtKrnExports.L_FreeBitmap((void*)(&bitmaphandle));
				}
			}
			return result;
		}

		// Token: 0x060005E8 RID: 1512 RVA: 0x0000AC98 File Offset: 0x0000A098
		private BarcodeSymbology[][] ArrangeToMajorSymbologies(BarcodeSymbology[] symbologies)
		{
			List<BarcodeSymbology>[] array = new List<BarcodeSymbology>[12];
			int num = 0;
			if (0 < symbologies.Length)
			{
				for (;;)
				{
					BarcodeSymbology item = symbologies[num];
					int num2;
					switch (item)
					{
					case BarcodeSymbology.EAN13:
					case BarcodeSymbology.EAN8:
					case BarcodeSymbology.UPCA:
					case BarcodeSymbology.UPCE:
					case BarcodeSymbology.Code3Of9:
					case BarcodeSymbology.Code128:
					case BarcodeSymbology.CodeInterleaved2Of5:
					case BarcodeSymbology.Codabar:
					case BarcodeSymbology.UCCEAN128:
					case BarcodeSymbology.Code93:
					case BarcodeSymbology.EANEXT5:
					case BarcodeSymbology.EANEXT2:
					case BarcodeSymbology.MSI:
					case BarcodeSymbology.Code11:
					case BarcodeSymbology.CodeStandard2Of5:
					case BarcodeSymbology.GS1Databar:
					case BarcodeSymbology.GS1DatabarLimited:
					case BarcodeSymbology.GS1DatabarExpanded:
						num2 = 0;
						goto IL_D7;
					case BarcodeSymbology.PatchCode:
						num2 = 1;
						goto IL_D7;
					case BarcodeSymbology.PostNet:
					case BarcodeSymbology.Planet:
						num2 = 2;
						goto IL_D7;
					case BarcodeSymbology.AustralianPost4State:
					case BarcodeSymbology.RoyalMail4State:
					case BarcodeSymbology.USPS4State:
						num2 = 3;
						goto IL_D7;
					case BarcodeSymbology.GS1DatabarStacked:
					case BarcodeSymbology.GS1DatabarExpandedStacked:
						num2 = 4;
						goto IL_D7;
					case BarcodeSymbology.PDF417:
						num2 = 5;
						goto IL_D7;
					case BarcodeSymbology.MicroPDF417:
						num2 = 6;
						goto IL_D7;
					case BarcodeSymbology.Datamatrix:
						num2 = 7;
						goto IL_D7;
					case BarcodeSymbology.QR:
						num2 = 8;
						goto IL_D7;
					case BarcodeSymbology.Aztec:
						num2 = 9;
						goto IL_D7;
					case BarcodeSymbology.Maxi:
						num2 = 10;
						goto IL_D7;
					case BarcodeSymbology.MicroQR:
						num2 = 11;
						goto IL_D7;
					}
					IL_FA:
					num++;
					if (num >= symbologies.Length)
					{
						break;
					}
					continue;
					IL_D7:
					if (array[num2] == null)
					{
						array[num2] = new List<BarcodeSymbology>();
					}
					if (!array[num2].Contains(item))
					{
						array[num2].Add(item);
						goto IL_FA;
					}
					goto IL_FA;
				}
			}
			BarcodeSymbology[][] array2 = new BarcodeSymbology[12][];
			int num3 = 0;
			if (0 < array.Length)
			{
				do
				{
					if (array[num3] != null && array[num3].Count > 0)
					{
						array2[num3] = array[num3].ToArray();
					}
					num3++;
				}
				while (num3 < array.Length);
			}
			return array2;
		}

		// Token: 0x040007CC RID: 1996
		private BarcodeEngine _engine;

		// Token: 0x040007CD RID: 1997
		private BarcodeReadOptions[] _defaultOptions;

		// Token: 0x040007CE RID: 1998
		private EventHandler<BarcodeReadSymbologyEventArgs> <backing_store>ReadSymbology;

		// Token: 0x040007CF RID: 1999
		private BarcodeImageType _imageType;

		// Token: 0x040007D0 RID: 2000
		private int _maximumImageWidth;

		// Token: 0x040007D1 RID: 2001
		private int _maximumImageHeight;

		// Token: 0x040007D2 RID: 2002
		private BarcodeReaderErrorMode _errorMode;
	}
}
