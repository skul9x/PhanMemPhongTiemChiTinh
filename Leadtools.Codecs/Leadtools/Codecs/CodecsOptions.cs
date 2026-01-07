using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Leadtools.Internal;

namespace Leadtools.Codecs
{
	/// <summary>Provides access to all the specific file format load and save options supported by Leadtools. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <noremarks />
	/// <example>For an example, refer to <see cref="P:Leadtools.Codecs.CodecsLoadOptions.AllocateImage" />.</example>
	// Token: 0x02000210 RID: 528
	public class CodecsOptions : IDisposable
	{
		/// <summary>Initializes a new instance of the <see cref="T:Leadtools.Codecs.CodecsOptions" /> class. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsOptions" />.</example>
		// Token: 0x06000593 RID: 1427 RVA: 0x0001DAB0 File Offset: 0x0001CEB0
		public unsafe CodecsOptions()
		{
			_THREADDATA* ptr = <Module>.@new(6200UL, ref <Module>.std.nothrow);
			if (ptr != null)
			{
				LtSystemExports.L_ResourceAdd((RESOURCE_TYPE)4, (void*)ptr, 526, (char*)(&<Module>.??_C@_1DG@LELIEKLE@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AAO?$AAp?$AAt?$AAi?$AAo?$AAn?$AAs?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@));
			}
			this._threadData = ptr;
			_LOADFILEOPTION* ptr2 = <Module>.@new(60UL, ref <Module>.std.nothrow);
			if (ptr2 != null)
			{
				LtSystemExports.L_ResourceAdd((RESOURCE_TYPE)4, (void*)ptr2, 527, (char*)(&<Module>.??_C@_1DG@LELIEKLE@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AAO?$AAp?$AAt?$AAi?$AAo?$AAn?$AAs?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@));
			}
			this._loadFileOption = ptr2;
			_SAVEFILEOPTION* ptr3 = <Module>.@new(1610UL, ref <Module>.std.nothrow);
			if (ptr3 != null)
			{
				LtSystemExports.L_ResourceAdd((RESOURCE_TYPE)4, (void*)ptr3, 528, (char*)(&<Module>.??_C@_1DG@LELIEKLE@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AAO?$AAp?$AAt?$AAi?$AAo?$AAn?$AAs?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@));
			}
			this._saveFileOption = ptr3;
			this._loadFlags = 0U;
			this._saveFlags = 0U;
			_THREADDATA* threadData = this._threadData;
			if (threadData != null && this._loadFileOption != null && ptr3 != null)
			{
				LtSystemExports.L_MemorySet((void*)threadData, 0, 6200UL);
				<Module>.InitThreadData(this._threadData);
				Tools.CopyString(CodecsPdfOptions.GetGlobalPdfInitialPath(), (char*)(this._threadData + 3980L / (long)sizeof(_THREADDATA)), 264UL);
				<Module>.L_SetPDFInitDir((char*)(this._threadData + 3980L / (long)sizeof(_THREADDATA)));
				LtSystemExports.L_MemorySet((void*)this._loadFileOption, 0, 60UL);
				int num = <Module>.L_GetDefaultLoadFileOption(this._loadFileOption, 60U);
				if (num != 1)
				{
					this.Free();
					RasterException.CheckErrorCode(num);
				}
				LtSystemExports.L_MemorySet((void*)this._saveFileOption, 0, 1610UL);
				int num2 = <Module>.L_GetDefaultSaveFileOption(this._saveFileOption, 1610U);
				*(int*)(this._saveFileOption + 1606L / (long)sizeof(_SAVEFILEOPTION)) |= 16;
				if (num2 != 1)
				{
					this.Free();
					RasterException.CheckErrorCode(num2);
				}
				this._abcQualityFactor = 0;
				this._ecwQualityFactor = 1;
				this._jpegQualityFactor = 2;
				this._cmpQualityFactor = -10;
				this._pngQualityFactor = 3;
				this._xpsPngQualityFactor = 3;
				this._xpsJpegQualityFactor = 2;
				this._load = new CodecsLoadOptions(this);
				this._save = new CodecsSaveOptions(this);
				this._abc = new CodecsAbcOptions(this);
				this._ecw = new CodecsEcwOptions(this);
				this._eps = new CodecsEpsOptions(this);
				this._fpx = new CodecsFpxOptions(this);
				this._gif = new CodecsGifOptions(this);
				this._jbig = new CodecsJbigOptions(this);
				this._jbig2 = new CodecsJbig2Options(this);
				this._jpeg = new CodecsJpegOptions(this);
				this._jpeg2000 = new CodecsJpeg2000Options(this);
				this._pcd = new CodecsPcdOptions(this);
				this._pdf = new CodecsPdfOptions(this);
				this._png = new CodecsPngOptions(this);
				this._ptoka = new CodecsPtokaOptions(this);
				this._raw = new CodecsRawOptions(this);
				this._rtf = new CodecsRtfOptions(this);
				this._tiff = new CodecsTiffOptions(this);
				this._wmf = new CodecsWmfOptions(this);
				this._txt = new CodecsTxtOptions(this);
				this._xps = new CodecsXpsOptions(this);
				this._xls = new CodecsXlsOptions(this);
				this._doc = new CodecsDocOptions(this);
				this._rasterizeDocument = new CodecsRasterizeDocumentOptions(this);
				this._anz = new CodecsAnzOptions(this);
				this._vff = new CodecsVffOptions(this);
				this._vector = new CodecsVectorOptions(this);
				this._pst = new CodecsPstOptions(this);
				return;
			}
			this.Free();
			throw new RasterException(RasterExceptionCode.NoMemory);
		}

		// Token: 0x06000594 RID: 1428 RVA: 0x0001DDC8 File Offset: 0x0001D1C8
		private void ~CodecsOptions()
		{
			this.Free();
		}

		// Token: 0x06000595 RID: 1429 RVA: 0x0001DDC8 File Offset: 0x0001D1C8
		private void !CodecsOptions()
		{
			this.Free();
		}

		// Token: 0x06000596 RID: 1430 RVA: 0x0001DDDC File Offset: 0x0001D1DC
		private unsafe void Free()
		{
			_THREADDATA* threadData = this._threadData;
			if (threadData != null)
			{
				_THREADDATA* ptr = threadData;
				LtSystemExports.L_ResourceRemove((RESOURCE_TYPE)4, (void*)ptr, 623, (char*)(&<Module>.??_C@_1DG@LELIEKLE@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AAO?$AAp?$AAt?$AAi?$AAo?$AAn?$AAs?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@));
				<Module>.delete((void*)ptr);
				this._threadData = null;
			}
			_LOADFILEOPTION* loadFileOption = this._loadFileOption;
			if (loadFileOption != null)
			{
				_LOADFILEOPTION* ptr2 = loadFileOption;
				LtSystemExports.L_ResourceRemove((RESOURCE_TYPE)4, (void*)ptr2, 629, (char*)(&<Module>.??_C@_1DG@LELIEKLE@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AAO?$AAp?$AAt?$AAi?$AAo?$AAn?$AAs?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@));
				<Module>.delete((void*)ptr2);
				this._loadFileOption = null;
			}
			_SAVEFILEOPTION* saveFileOption = this._saveFileOption;
			if (saveFileOption != null)
			{
				_SAVEFILEOPTION* ptr3 = saveFileOption;
				LtSystemExports.L_ResourceRemove((RESOURCE_TYPE)4, (void*)ptr3, 635, (char*)(&<Module>.??_C@_1DG@LELIEKLE@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AAO?$AAp?$AAt?$AAi?$AAo?$AAn?$AAs?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@));
				<Module>.delete((void*)ptr3);
				this._saveFileOption = null;
			}
		}

		/// <summary>Creates an exact copy of the current page of this <see cref="T:Leadtools.Codecs.CodecsOptions" />. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <returns>The <see cref="T:Leadtools.Codecs.CodecsOptions" /> this method creates.</returns>
		/// <noremarks />
		/// <noexample />
		// Token: 0x06000597 RID: 1431 RVA: 0x0001E53C File Offset: 0x0001D93C
		public unsafe CodecsOptions Clone()
		{
			CodecsOptions codecsOptions = new CodecsOptions();
			LtSystemExports.L_MemoryCopy((void*)codecsOptions._threadData, (void*)this._threadData, 6200UL);
			_THREADDATA* threadData = codecsOptions._threadData;
			*(long*)(threadData + 152L / (long)sizeof(_THREADDATA)) = threadData + 4508L / (long)sizeof(_THREADDATA);
			LtSystemExports.L_MemoryCopy((void*)codecsOptions._loadFileOption, (void*)this._loadFileOption, 60UL);
			LtSystemExports.L_MemoryCopy((void*)codecsOptions._saveFileOption, (void*)this._saveFileOption, 1610UL);
			codecsOptions._loadFlags = this._loadFlags;
			codecsOptions._saveFlags = this._saveFlags;
			codecsOptions._abcQualityFactor = this._abcQualityFactor;
			codecsOptions._ecwQualityFactor = this._ecwQualityFactor;
			codecsOptions._jpegQualityFactor = this._jpegQualityFactor;
			codecsOptions._cmpQualityFactor = this._cmpQualityFactor;
			codecsOptions._pngQualityFactor = this._pngQualityFactor;
			codecsOptions._xpsPngQualityFactor = this._xpsPngQualityFactor;
			codecsOptions._xpsJpegQualityFactor = this._xpsJpegQualityFactor;
			codecsOptions._load.Markers = this._load.Markers;
			codecsOptions._load.Tags = this._load.Tags;
			codecsOptions._load.Comments = this._load.Comments;
			codecsOptions._load.GeoKeys = this._load.GeoKeys;
			codecsOptions._load.AllocateImage = this._load.AllocateImage;
			codecsOptions._load.StoreDataInImage = this._load.StoreDataInImage;
			codecsOptions._load.Format = this._load.Format;
			codecsOptions._load.AllPages = this._load.AllPages;
			codecsOptions._save.Markers = this._save.Markers;
			codecsOptions._save.Tags = this._save.Tags;
			codecsOptions._save.GeoKeys = this._save.GeoKeys;
			codecsOptions._save.Comments = this._save.Comments;
			codecsOptions._save.RetrieveDataFromImage = this._save.RetrieveDataFromImage;
			return codecsOptions;
		}

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x06000598 RID: 1432 RVA: 0x000066EC File Offset: 0x00005AEC
		internal unsafe _THREADDATA* ThreadData
		{
			get
			{
				return this._threadData;
			}
		}

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x06000599 RID: 1433 RVA: 0x00006700 File Offset: 0x00005B00
		internal unsafe _LOADFILEOPTION* LoadFileOption
		{
			get
			{
				return this._loadFileOption;
			}
		}

		// Token: 0x0600059A RID: 1434 RVA: 0x0001DE70 File Offset: 0x0001D270
		internal unsafe int ResetLoadFileOption(int throwExceptionOnError)
		{
			LtSystemExports.L_MemorySet((void*)this._loadFileOption, 0, 60UL);
			int num = <Module>.L_GetDefaultLoadFileOption(this._loadFileOption, 60U);
			if (num != 1 && throwExceptionOnError != 0)
			{
				RasterException.CheckErrorCode(num);
			}
			return num;
		}

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x0600059B RID: 1435 RVA: 0x00006714 File Offset: 0x00005B14
		internal unsafe _SAVEFILEOPTION* SaveFileOption
		{
			get
			{
				return this._saveFileOption;
			}
		}

		// Token: 0x0600059C RID: 1436 RVA: 0x0001DEA8 File Offset: 0x0001D2A8
		internal unsafe int ResetSaveFileOption(int throwExceptionOnError)
		{
			LtSystemExports.L_MemorySet((void*)this._saveFileOption, 0, 1610UL);
			int num = <Module>.L_GetDefaultSaveFileOption(this._saveFileOption, 1610U);
			if (num != 1 && throwExceptionOnError != 0)
			{
				RasterException.CheckErrorCode(num);
			}
			*(int*)(this._saveFileOption + 1606L / (long)sizeof(_SAVEFILEOPTION)) |= 16;
			return num;
		}

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x0600059D RID: 1437 RVA: 0x00006728 File Offset: 0x00005B28
		// (set) Token: 0x0600059E RID: 1438 RVA: 0x0000673C File Offset: 0x00005B3C
		internal uint LoadFlags
		{
			get
			{
				return this._loadFlags;
			}
			set
			{
				this._loadFlags = value;
			}
		}

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x0600059F RID: 1439 RVA: 0x00006750 File Offset: 0x00005B50
		// (set) Token: 0x060005A0 RID: 1440 RVA: 0x00006764 File Offset: 0x00005B64
		internal uint SaveFlags
		{
			get
			{
				return this._saveFlags;
			}
			set
			{
				this._saveFlags = value;
			}
		}

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x060005A1 RID: 1441 RVA: 0x00006778 File Offset: 0x00005B78
		// (set) Token: 0x060005A2 RID: 1442 RVA: 0x0000678C File Offset: 0x00005B8C
		internal int AbcQualityFactor
		{
			get
			{
				return this._abcQualityFactor;
			}
			set
			{
				this._abcQualityFactor = value;
			}
		}

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x060005A3 RID: 1443 RVA: 0x000067A0 File Offset: 0x00005BA0
		// (set) Token: 0x060005A4 RID: 1444 RVA: 0x000067B4 File Offset: 0x00005BB4
		internal int EcwQualityFactor
		{
			get
			{
				return this._ecwQualityFactor;
			}
			set
			{
				this._ecwQualityFactor = value;
			}
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x060005A5 RID: 1445 RVA: 0x000067C8 File Offset: 0x00005BC8
		// (set) Token: 0x060005A6 RID: 1446 RVA: 0x0001E738 File Offset: 0x0001DB38
		internal int JpegQualityFactor
		{
			get
			{
				return this._jpegQualityFactor;
			}
			set
			{
				if ((value < 2 || value > 255) && value != 0)
				{
					throw new ArgumentOutOfRangeException("JpegQualityFactor", "JPEG quality factor must either be 0 or a value greater or equal to 2 and less than or equal to 255");
				}
				this._jpegQualityFactor = value;
			}
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x060005A7 RID: 1447 RVA: 0x000067DC File Offset: 0x00005BDC
		// (set) Token: 0x060005A8 RID: 1448 RVA: 0x000067F0 File Offset: 0x00005BF0
		internal int CmpQualityFactor
		{
			get
			{
				return this._cmpQualityFactor;
			}
			set
			{
				this._cmpQualityFactor = value;
			}
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x060005A9 RID: 1449 RVA: 0x00006804 File Offset: 0x00005C04
		// (set) Token: 0x060005AA RID: 1450 RVA: 0x0001E76C File Offset: 0x0001DB6C
		internal int PngQualityFactor
		{
			get
			{
				return this._pngQualityFactor;
			}
			set
			{
				if (value <= 9)
				{
					this._pngQualityFactor = value;
					return;
				}
				throw new ArgumentOutOfRangeException("PngQualityFactor", "PNG quality factor must a value than 0 and less than 9");
			}
		}

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x060005AB RID: 1451 RVA: 0x00006818 File Offset: 0x00005C18
		// (set) Token: 0x060005AC RID: 1452 RVA: 0x0000682C File Offset: 0x00005C2C
		internal int XpsPngQualityFactor
		{
			get
			{
				return this._xpsPngQualityFactor;
			}
			set
			{
				this._xpsPngQualityFactor = value;
			}
		}

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x060005AD RID: 1453 RVA: 0x00006840 File Offset: 0x00005C40
		// (set) Token: 0x060005AE RID: 1454 RVA: 0x00006854 File Offset: 0x00005C54
		internal int XpsJpegQualityFactor
		{
			get
			{
				return this._xpsJpegQualityFactor;
			}
			set
			{
				this._xpsJpegQualityFactor = value;
			}
		}

		// Token: 0x060005AF RID: 1455 RVA: 0x0001DF00 File Offset: 0x0001D300
		internal unsafe LeadSize GetLoadResolution(RasterImageFormat format)
		{
			uint width = 0U;
			uint height = 0U;
			int num = <Module>.L_IntGetLoadResolution((int)format, &width, &height, *(long*)(this._threadData + 152L / (long)sizeof(_THREADDATA)));
			if (num == -16)
			{
				return LeadSize.Empty;
			}
			RasterException.CheckErrorCode(num);
			LeadSize result = new LeadSize((int)width, (int)height);
			return result;
		}

		// Token: 0x060005B0 RID: 1456 RVA: 0x0001DF48 File Offset: 0x0001D348
		internal unsafe void SetLoadResolution(RasterImageFormat format, LeadSize value)
		{
			RasterException.CheckErrorCode(<Module>.L_IntSetLoadResolution((int)format, (uint)value.Width, (uint)value.Height, *(long*)(this._threadData + 152L / (long)sizeof(_THREADDATA))));
		}

		// Token: 0x060005B1 RID: 1457 RVA: 0x0001DF7C File Offset: 0x0001D37C
		internal int GetRealQualityFactor(RasterImageFormat format, int bitsPerPixel)
		{
			if (format <= RasterImageFormat.TifxJpeg)
			{
				if (format != RasterImageFormat.TifxJpeg)
				{
					RasterImageFormat rasterImageFormat = format - 5;
					switch (rasterImageFormat)
					{
					case RasterImageFormat.Unknown:
					case RasterImageFormat.Xwd11:
					{
						CodecsJpegOptions jpeg = this._jpeg;
						if (jpeg.Save.CmpQualityFactorPredefined != CodecsCmpQualityFactorPredefined.Custom)
						{
							return (int)jpeg.Save.CmpQualityFactorPredefined;
						}
						return jpeg.Save.QualityFactor;
					}
					case RasterImageFormat.Pcx:
					case RasterImageFormat.Gif:
					case RasterImageFormat.Tif:
					case RasterImageFormat.Tga:
					case (RasterImageFormat)7:
					case (RasterImageFormat)8:
					case (RasterImageFormat)9:
					case RasterImageFormat.Jpeg:
					case RasterImageFormat.TifJpeg:
					case (RasterImageFormat)12:
					case (RasterImageFormat)13:
					case RasterImageFormat.Os2:
					case RasterImageFormat.Wmf:
					case (RasterImageFormat)20:
					case RasterImageFormat.Jpeg411:
					case RasterImageFormat.TifJpeg411:
					case RasterImageFormat.Jpeg422:
					case RasterImageFormat.TifJpeg422:
					case RasterImageFormat.Ccitt:
					case RasterImageFormat.Lead1Bit:
					case RasterImageFormat.CcittGroup32Dim:
					case RasterImageFormat.CcittGroup4:
					case (RasterImageFormat)30:
					case (RasterImageFormat)31:
					case RasterImageFormat.Abc:
					case (RasterImageFormat)33:
					case (RasterImageFormat)34:
					case (RasterImageFormat)35:
					case (RasterImageFormat)36:
					case (RasterImageFormat)37:
					case (RasterImageFormat)38:
					case (RasterImageFormat)39:
					case (RasterImageFormat)40:
					case (RasterImageFormat)41:
					case (RasterImageFormat)42:
					case (RasterImageFormat)43:
					case (RasterImageFormat)44:
					case (RasterImageFormat)45:
					case (RasterImageFormat)46:
					case (RasterImageFormat)47:
					case (RasterImageFormat)48:
					case (RasterImageFormat)49:
					case RasterImageFormat.Cals:
					case RasterImageFormat.Mac:
					case RasterImageFormat.Img:
					case RasterImageFormat.Msp:
					case RasterImageFormat.Wpg:
					case RasterImageFormat.Ras:
					case RasterImageFormat.Pct:
					case RasterImageFormat.Pcd:
					case RasterImageFormat.Dxf:
					case (RasterImageFormat)59:
					case (RasterImageFormat)60:
					case RasterImageFormat.Fli:
					case RasterImageFormat.Cgm:
					case RasterImageFormat.EpsTiff:
					case RasterImageFormat.EpsWmf:
					case (RasterImageFormat)65:
					case RasterImageFormat.FaxG31Dim:
					case RasterImageFormat.FaxG32Dim:
					case RasterImageFormat.FaxG4:
					case RasterImageFormat.WfxG31Dim:
					case RasterImageFormat.IcaG31Dim:
					case RasterImageFormat.IcaG32Dim:
					case RasterImageFormat.IcaG4:
					case RasterImageFormat.Os22:
					case RasterImageFormat.Png:
					case RasterImageFormat.Psd:
					case RasterImageFormat.RawIcaG31Dim:
					case RasterImageFormat.RawIcaG4:
					case RasterImageFormat.Fpx:
					case RasterImageFormat.FpxSingleColor:
					case RasterImageFormat.FpxJpeg:
					case RasterImageFormat.FpxJpegQFactor:
					case RasterImageFormat.BmpRle:
					case RasterImageFormat.TifCmyk:
					case RasterImageFormat.TifLzwCmyk:
					case RasterImageFormat.TifPackBits:
					case RasterImageFormat.TifPackBitsCmyk:
					case RasterImageFormat.DicomGray:
					case RasterImageFormat.DicomColor:
					case RasterImageFormat.WinIco:
					case RasterImageFormat.WinCur:
					case RasterImageFormat.TifLzwYcc:
					case RasterImageFormat.TifPackbitsYcc:
					case RasterImageFormat.ExifYcc:
					case RasterImageFormat.ExifJpeg:
					case RasterImageFormat.Awd:
					case (RasterImageFormat)100:
					case RasterImageFormat.ExifJpeg411:
					case RasterImageFormat.PbmAscii:
					case RasterImageFormat.PbmBinary:
					case RasterImageFormat.PgmAscii:
					case RasterImageFormat.PgmBinary:
					case RasterImageFormat.PpmAscii:
					case RasterImageFormat.PpmBinary:
					case RasterImageFormat.Cut:
					case RasterImageFormat.Xpm:
					case RasterImageFormat.Xbm:
					case RasterImageFormat.IffIlbm:
					case RasterImageFormat.IffCat:
					case RasterImageFormat.Xwd:
					case RasterImageFormat.Clp:
					case RasterImageFormat.Jbig:
					case RasterImageFormat.Emf:
					case RasterImageFormat.IcaIbmMmr:
					case RasterImageFormat.RawIcaIbmMmr:
					case RasterImageFormat.Ani:
					case (RasterImageFormat)120:
					case RasterImageFormat.LaserData:
					case RasterImageFormat.Dwg:
					case RasterImageFormat.DicomRleGray:
					case RasterImageFormat.DicomRleColor:
					case RasterImageFormat.DicomJpegGray:
					case RasterImageFormat.DicomJpegColor:
					case RasterImageFormat.Cals4:
					case RasterImageFormat.Cals2:
					case RasterImageFormat.Cals3:
					case RasterImageFormat.Xwd10:
					case RasterImageFormat.Flc:
					case RasterImageFormat.Kdc:
					case RasterImageFormat.Drw:
					case RasterImageFormat.Plt:
					case RasterImageFormat.TifCmp:
					case RasterImageFormat.TifJbig:
					case RasterImageFormat.TifDxf:
					case RasterImageFormat.TifUnknown:
					case RasterImageFormat.Sgi:
					case RasterImageFormat.SgiRle:
					case (RasterImageFormat)144:
					case RasterImageFormat.RasPdfG32Dim:
					case RasterImageFormat.RasPdfG4:
					case RasterImageFormat.RasPdfJpeg:
					case RasterImageFormat.RasPdfJpeg422:
					case RasterImageFormat.RasPdfJpeg411:
					case RasterImageFormat.Raw:
					case (RasterImageFormat)154:
					case RasterImageFormat.TifCustom:
					case RasterImageFormat.RawRle4:
					case RasterImageFormat.RawPackBits:
					case RasterImageFormat.RawJpeg:
					case RasterImageFormat.RawCcitt:
					case RasterImageFormat.Jp2:
					case RasterImageFormat.J2k:
					case RasterImageFormat.Cmw:
					case RasterImageFormat.Gerber:
					case RasterImageFormat.Wbmp:
					case RasterImageFormat.JpegLab:
					case RasterImageFormat.JpegLab411:
					case RasterImageFormat.JpegLab422:
					case RasterImageFormat.GeoTiff:
					case (RasterImageFormat)176:
						return 0;
					case RasterImageFormat.Cmp:
					case RasterImageFormat.Bmp:
					case RasterImageFormat.Eps:
					case RasterImageFormat.TifLzw:
					case (RasterImageFormat)18:
					case (RasterImageFormat)19:
					case RasterImageFormat.RawIcaG32Dim:
					case RasterImageFormat.TifYcc:
					case RasterImageFormat.Exif:
					case RasterImageFormat.IntergraphRle:
					case RasterImageFormat.IntergraphVector:
					case RasterImageFormat.Dwf:
					case RasterImageFormat.RasPdf:
					case RasterImageFormat.RasPdfG31Dim:
					case RasterImageFormat.RawRgb:
					case RasterImageFormat.TifJ2k:
					case RasterImageFormat.TifCmw:
					case RasterImageFormat.Mrc:
					case RasterImageFormat.TifMrc:
						break;
					case RasterImageFormat.CcittGroup31Dim:
					case RasterImageFormat.TifLead1Bit:
						return (int)this._abc.Save.QualityFactor;
					case RasterImageFormat.WfxG4:
						return this._png.Save.QualityFactor;
					case RasterImageFormat.RawRle8:
					case RasterImageFormat.RawBitfields:
						goto IL_5A1;
					default:
						return 0;
					}
				}
			}
			else
			{
				RasterImageFormat rasterImageFormat = format - 277;
				switch (rasterImageFormat)
				{
				case RasterImageFormat.Unknown:
					return this._ecw.Save.QualityFactor;
				case RasterImageFormat.Pcx:
				case RasterImageFormat.Gif:
				case RasterImageFormat.Tif:
				case RasterImageFormat.Tga:
				case RasterImageFormat.Cmp:
				case RasterImageFormat.Bmp:
				case (RasterImageFormat)7:
				case (RasterImageFormat)8:
				case (RasterImageFormat)9:
				case RasterImageFormat.Jpeg:
				case RasterImageFormat.TifJpeg:
				case (RasterImageFormat)12:
				case (RasterImageFormat)13:
				case RasterImageFormat.Os2:
				case RasterImageFormat.Wmf:
				case (RasterImageFormat)18:
				case (RasterImageFormat)19:
				case (RasterImageFormat)20:
				case RasterImageFormat.Jpeg411:
				case RasterImageFormat.TifJpeg411:
				case RasterImageFormat.Jpeg422:
				case RasterImageFormat.TifJpeg422:
				case RasterImageFormat.Ccitt:
				case RasterImageFormat.Lead1Bit:
				case RasterImageFormat.CcittGroup31Dim:
				case RasterImageFormat.CcittGroup32Dim:
				case RasterImageFormat.CcittGroup4:
				case (RasterImageFormat)30:
				case (RasterImageFormat)31:
				case RasterImageFormat.Abc:
				case (RasterImageFormat)33:
				case (RasterImageFormat)34:
				case (RasterImageFormat)35:
				case (RasterImageFormat)36:
				case (RasterImageFormat)37:
				case (RasterImageFormat)38:
				case (RasterImageFormat)39:
				case (RasterImageFormat)40:
				case (RasterImageFormat)41:
				case (RasterImageFormat)42:
				case (RasterImageFormat)43:
				case (RasterImageFormat)44:
				case (RasterImageFormat)46:
				case RasterImageFormat.Cals:
				case RasterImageFormat.Mac:
				case RasterImageFormat.Img:
				case RasterImageFormat.Msp:
				case RasterImageFormat.Wpg:
				case RasterImageFormat.Ras:
				case RasterImageFormat.Pct:
				case RasterImageFormat.Pcd:
				case RasterImageFormat.Dxf:
				case (RasterImageFormat)59:
				case (RasterImageFormat)60:
				case RasterImageFormat.Fli:
				case RasterImageFormat.Cgm:
				case RasterImageFormat.EpsTiff:
				case RasterImageFormat.EpsWmf:
				case (RasterImageFormat)65:
				case RasterImageFormat.FaxG31Dim:
				case RasterImageFormat.FaxG32Dim:
				case RasterImageFormat.WfxG31Dim:
				case RasterImageFormat.WfxG4:
				case RasterImageFormat.IcaG31Dim:
				case RasterImageFormat.IcaG32Dim:
				case RasterImageFormat.IcaG4:
				case RasterImageFormat.Os22:
				case RasterImageFormat.Png:
				case RasterImageFormat.FpxJpeg:
				case RasterImageFormat.FpxJpegQFactor:
				case RasterImageFormat.BmpRle:
				case RasterImageFormat.TifCmyk:
				case RasterImageFormat.TifLzwCmyk:
				case RasterImageFormat.TifPackBits:
				case RasterImageFormat.TifPackBitsCmyk:
				case RasterImageFormat.DicomGray:
				case RasterImageFormat.WinCur:
				case RasterImageFormat.TifYcc:
				case RasterImageFormat.TifLzwYcc:
				case RasterImageFormat.TifPackbitsYcc:
				case RasterImageFormat.Exif:
				case RasterImageFormat.ExifYcc:
				case RasterImageFormat.ExifJpeg:
				case RasterImageFormat.Awd:
				case (RasterImageFormat)100:
				case RasterImageFormat.ExifJpeg411:
				case RasterImageFormat.PbmAscii:
				case RasterImageFormat.PbmBinary:
				case RasterImageFormat.PgmAscii:
				case RasterImageFormat.PgmBinary:
				case RasterImageFormat.Cut:
				case RasterImageFormat.Xpm:
				case RasterImageFormat.Xbm:
				case RasterImageFormat.IffIlbm:
					return 0;
				case RasterImageFormat.Eps:
				case RasterImageFormat.TifLzw:
				case RasterImageFormat.PpmAscii:
				case RasterImageFormat.PpmBinary:
				case RasterImageFormat.IffCat:
				case RasterImageFormat.Xwd:
					goto IL_5A1;
				case (RasterImageFormat)45:
					return this._xps.Save.PngQualityFactor;
				case (RasterImageFormat)47:
				case (RasterImageFormat)48:
				case (RasterImageFormat)49:
					return this._xps.Save.JpegQualityFactor;
				case RasterImageFormat.FaxG4:
				case RasterImageFormat.Clp:
				case RasterImageFormat.Jbig:
				case RasterImageFormat.Emf:
					break;
				case RasterImageFormat.Psd:
				case RasterImageFormat.RawIcaG31Dim:
				case RasterImageFormat.RawIcaG32Dim:
				case RasterImageFormat.Fpx:
				case RasterImageFormat.FpxSingleColor:
					return this._jpeg.Save.QualityFactor;
				case RasterImageFormat.RawIcaG4:
				case RasterImageFormat.DicomColor:
				case RasterImageFormat.WinIco:
					return this._jpeg.Save.QualityFactor;
				case RasterImageFormat.IcaIbmMmr:
				case RasterImageFormat.RawIcaIbmMmr:
				case RasterImageFormat.Ani:
					goto IL_56E;
				default:
					return 0;
				}
			}
			if (bitsPerPixel == 16)
			{
				return 0;
			}
			IL_56E:
			return this._jpeg.Save.QualityFactor;
			IL_5A1:
			return this._jpeg.Save.QualityFactor;
		}

		// Token: 0x060005B2 RID: 1458 RVA: 0x0001E798 File Offset: 0x0001DB98
		internal void Use()
		{
			RasterException.CheckErrorCode(<Module>.SetThreadData(this._threadData));
		}

		/// <summary>Gets the generic load options. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The generic load options.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsOptions" />.</example>
		// Token: 0x17000107 RID: 263
		// (get) Token: 0x060005B3 RID: 1459 RVA: 0x00006868 File Offset: 0x00005C68
		public CodecsLoadOptions Load
		{
			get
			{
				return this._load;
			}
		}

		/// <summary>Gets the generic save options. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The generic save options.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsOptions" />.</example>
		// Token: 0x17000106 RID: 262
		// (get) Token: 0x060005B4 RID: 1460 RVA: 0x0000687C File Offset: 0x00005C7C
		public CodecsSaveOptions Save
		{
			get
			{
				return this._save;
			}
		}

		/// <summary>Gets the ABC load and save options. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>The ABC load and save options.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsAbcOptions" />.</example>
		// Token: 0x17000105 RID: 261
		// (get) Token: 0x060005B5 RID: 1461 RVA: 0x00006890 File Offset: 0x00005C90
		public CodecsAbcOptions Abc
		{
			get
			{
				return this._abc;
			}
		}

		/// <summary>Gets the ECW load and save options. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>The ECW load and save options.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsEcwOptions" />.</example>
		// Token: 0x17000104 RID: 260
		// (get) Token: 0x060005B6 RID: 1462 RVA: 0x000068A4 File Offset: 0x00005CA4
		public CodecsEcwOptions Ecw
		{
			get
			{
				return this._ecw;
			}
		}

		/// <summary>Gets the EPS load and save options. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>The EPS load and save options.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsEpsOptions" />.</example>
		// Token: 0x17000103 RID: 259
		// (get) Token: 0x060005B7 RID: 1463 RVA: 0x000068B8 File Offset: 0x00005CB8
		public CodecsEpsOptions Eps
		{
			get
			{
				return this._eps;
			}
		}

		/// <summary>Gets the FPX load and save options. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>The FPX load and save options.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsFpxOptions" />.</example>
		// Token: 0x17000102 RID: 258
		// (get) Token: 0x060005B8 RID: 1464 RVA: 0x000068CC File Offset: 0x00005CCC
		public CodecsFpxOptions Fpx
		{
			get
			{
				return this._fpx;
			}
		}

		/// <summary>Gets the GIF load and save options. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The GIF load and save options.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsGifOptions" />.</example>
		// Token: 0x17000101 RID: 257
		// (get) Token: 0x060005B9 RID: 1465 RVA: 0x000068E0 File Offset: 0x00005CE0
		public CodecsGifOptions Gif
		{
			get
			{
				return this._gif;
			}
		}

		/// <summary>Gets the JBIG load and save options. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The JBIG load and save options.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJbigOptions" />.</example>
		// Token: 0x17000100 RID: 256
		// (get) Token: 0x060005BA RID: 1466 RVA: 0x000068F4 File Offset: 0x00005CF4
		public CodecsJbigOptions Jbig
		{
			get
			{
				return this._jbig;
			}
		}

		/// <summary>Gets the JBIG2 load and save options. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The JBIG2 load and save options.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJbig2Options" />.</example>
		// Token: 0x170000FF RID: 255
		// (get) Token: 0x060005BB RID: 1467 RVA: 0x00006908 File Offset: 0x00005D08
		public CodecsJbig2Options Jbig2
		{
			get
			{
				return this._jbig2;
			}
		}

		/// <summary>Gets the JPEG and LEAD CMP load and save options. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The JPEG and LEAD CMP load and save options.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJpegOptions" />.</example>
		// Token: 0x170000FE RID: 254
		// (get) Token: 0x060005BC RID: 1468 RVA: 0x0000691C File Offset: 0x00005D1C
		public CodecsJpegOptions Jpeg
		{
			get
			{
				return this._jpeg;
			}
		}

		/// <summary>Gets the JPEG 2000 and LEAD CMW load and save options. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The JPEG 2000 and LEAD CMW load and save options.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJpeg2000Options" />.</example>
		// Token: 0x170000FD RID: 253
		// (get) Token: 0x060005BD RID: 1469 RVA: 0x00006930 File Offset: 0x00005D30
		public CodecsJpeg2000Options Jpeg2000
		{
			get
			{
				return this._jpeg2000;
			}
		}

		/// <summary>Gets the PCD load and save options. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>The PCD load and save options.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsPcdOptions" />.</example>
		// Token: 0x170000FC RID: 252
		// (get) Token: 0x060005BE RID: 1470 RVA: 0x00006944 File Offset: 0x00005D44
		public CodecsPcdOptions Pcd
		{
			get
			{
				return this._pcd;
			}
		}

		/// <summary>Gets the PDF load and save options. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>The PDF load and save options.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsPdfOptions" />.</example>
		// Token: 0x170000FB RID: 251
		// (get) Token: 0x060005BF RID: 1471 RVA: 0x00006958 File Offset: 0x00005D58
		public CodecsPdfOptions Pdf
		{
			get
			{
				return this._pdf;
			}
		}

		/// <summary>Gets the PNG load and save options. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The PNG load and save options.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsPngOptions" />.</example>
		// Token: 0x170000FA RID: 250
		// (get) Token: 0x060005C0 RID: 1472 RVA: 0x0000696C File Offset: 0x00005D6C
		public CodecsPngOptions Png
		{
			get
			{
				return this._png;
			}
		}

		/// <summary>Gets the PTOKA load and save options. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>The PTOKA load and save options.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsPtokaOptions" />.</example>
		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x060005C1 RID: 1473 RVA: 0x00006980 File Offset: 0x00005D80
		public CodecsPtokaOptions Ptoka
		{
			get
			{
				return this._ptoka;
			}
		}

		/// <summary>Gets the RAW load and save options. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The RAW load and save options.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsRawOptions" />.</example>
		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x060005C2 RID: 1474 RVA: 0x00006994 File Offset: 0x00005D94
		public CodecsRawOptions Raw
		{
			get
			{
				return this._raw;
			}
		}

		/// <summary>Gets the RTF load and save options. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>The RTF load and save options.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsRtfOptions" />.</example>
		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x060005C3 RID: 1475 RVA: 0x000069A8 File Offset: 0x00005DA8
		public CodecsRtfOptions Rtf
		{
			get
			{
				return this._rtf;
			}
		}

		/// <summary>Gets the TIFF load and save options. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The TIFF load and save options.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsTiffOptions" />.</example>
		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x060005C4 RID: 1476 RVA: 0x000069BC File Offset: 0x00005DBC
		public CodecsTiffOptions Tiff
		{
			get
			{
				return this._tiff;
			}
		}

		/// <summary>Gets the WMF load and save options. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>The WMF load and save options.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsWmfOptions" />.</example>
		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x060005C5 RID: 1477 RVA: 0x000069D0 File Offset: 0x00005DD0
		public CodecsWmfOptions Wmf
		{
			get
			{
				return this._wmf;
			}
		}

		/// <summary>Gets the TEXT load and save options. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>The TEXT load and save options.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsTxtOptions" />.</example>
		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x060005C6 RID: 1478 RVA: 0x000069E4 File Offset: 0x00005DE4
		public CodecsTxtOptions Txt
		{
			get
			{
				return this._txt;
			}
		}

		/// <summary>Gets the XPS load and save options. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>The XML Paper Specification (XPS) load and save options.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsXpsOptions" />.</example>
		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x060005C7 RID: 1479 RVA: 0x000069F8 File Offset: 0x00005DF8
		public CodecsXpsOptions Xps
		{
			get
			{
				return this._xps;
			}
		}

		/// <summary>Gets the XLS load and save options. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>The Microsoft Excel 2003 (XLS) load and save options.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsXlsLoadOptions" />.</example>
		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x060005C8 RID: 1480 RVA: 0x00006A0C File Offset: 0x00005E0C
		public CodecsXlsOptions Xls
		{
			get
			{
				return this._xls;
			}
		}

		/// <summary>Gets the DOC load and save options. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>The Microsoft Word 2003 (DOC) load and save options.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsDocLoadOptions" />.</example>
		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x060005C9 RID: 1481 RVA: 0x00006A20 File Offset: 0x00005E20
		public CodecsDocOptions Doc
		{
			get
			{
				return this._doc;
			}
		}

		/// <summary>Gets the options used when loading or saving a document file. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>An instance of <see cref="T:Leadtools.Codecs.CodecsRasterizeDocumentOptions" /> object that contains the current
		///       document files load and save options.</value>
		/// <remarks>
		///   <para>LEADTOOLS provides support for loading a document as a raster image. Document formats such as PDF, XPS, DOC/DOCX, PPT/PPTX, XLS/XLSX, RTF and Text
		///       do not contain physical width, height or resolution. It is up to the loader (in this case, the <see cref="T:Leadtools.Codecs.RasterCodecs" /> object) to
		///       specify the transformation from logical coordinates to physical pixels through a process called rasterization.
		///       For more information, refer to <see cref="T:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions" />.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions" />.</example>
		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x060005CA RID: 1482 RVA: 0x00006A34 File Offset: 0x00005E34
		public CodecsRasterizeDocumentOptions RasterizeDocument
		{
			get
			{
				return this._rasterizeDocument;
			}
		}

		/// <summary>Gets the ANZ (Analyze) load and save options. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>The ANZ (Analyze) load and save options.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsAnzLoadOptions" />.</example>
		// Token: 0x170000EF RID: 239
		// (get) Token: 0x060005CB RID: 1483 RVA: 0x00006A48 File Offset: 0x00005E48
		public CodecsAnzOptions Anz
		{
			get
			{
				return this._anz;
			}
		}

		/// <summary>Gets the VFF (Sun TAAC Bitmap) load and save options. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>The VFF (Sun TAAC Bitmap) load and save options.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsVffOptions" />.</example>
		// Token: 0x170000EE RID: 238
		// (get) Token: 0x060005CC RID: 1484 RVA: 0x00006A5C File Offset: 0x00005E5C
		public CodecsVffOptions Vff
		{
			get
			{
				return this._vff;
			}
		}

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x060005CD RID: 1485 RVA: 0x00006A70 File Offset: 0x00005E70
		public CodecsVectorOptions Vector
		{
			get
			{
				return this._vector;
			}
		}

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x060005CE RID: 1486 RVA: 0x00006A84 File Offset: 0x00005E84
		public CodecsPstOptions Pst
		{
			get
			{
				return this._pst;
			}
		}

		// Token: 0x060005CF RID: 1487 RVA: 0x0001E7B8 File Offset: 0x0001DBB8
		internal void WriteXml(Dictionary<string, string> dic)
		{
			this._load.WriteXml(dic);
			this._save.WriteXml(dic);
			CodecsAbcLoadOptions load = this._abc.Load;
			CodecsOptionsSerializer.WriteOption(dic, "Abc.Load.FastLoad", load.FastLoad);
			CodecsAbcSaveOptions save = this._abc.Save;
			CodecsOptionsSerializer.WriteOption(dic, "Abc.Save.QualityFactor", (int)save.QualityFactor);
			try
			{
				this._ecw.Load.WriteXml(dic);
				this._ecw.Save.WriteXml(dic);
			}
			catch (Exception)
			{
			}
			CodecsOptionsSerializer.WriteOption(dic, "Eps.Load.ForceThumbnail", this._eps.Load.ForceThumbnail);
			CodecsOptionsSerializer.WriteOption(dic, "Gif.Load.AnimationLoop", this._gif.Load.AnimationLoop);
			this._gif.Save.WriteXml(dic);
			LeadSize resolution = this._jbig.Load.Resolution;
			CodecsOptionsSerializer.WriteOption(dic, "Jbig.Load.Resolution", resolution);
			CodecsOptionsSerializer.WriteOption(dic, "Jbig2.Load.LoadOldFiles", this._jbig2.Load.LoadOldFiles);
			this._jbig2.Save.WriteXml(dic);
			this._jpeg.Load.WriteXml(dic);
			this._jpeg.Save.WriteXml(dic);
			this._jpeg2000.Load.WriteXml(dic);
			this._jpeg2000.Save.WriteXml(dic);
			LeadSize resolution2 = this._pcd.Load.Resolution;
			CodecsOptionsSerializer.WriteOption(dic, "Pcd.Load.Resolution", resolution2);
			this._pdf.Load.WriteXml(dic);
			this._pdf.Save.WriteXml(dic);
			CodecsOptionsSerializer.WriteOption(dic, "Png.Save.QualityFactor", this._png.Save.QualityFactor);
			CodecsOptionsSerializer.WriteOption(dic, "Ptoka.Load.Resolution", this._ptoka.Load.Resolution);
			this._raw.Save.WriteXml(dic);
			this._rtf.Load.WriteXml(dic);
			this._tiff.Load.WriteXml(dic);
			this._tiff.Save.WriteXml(dic);
			this._wmf.Load.WriteXml(dic);
			this.Txt.Load.WriteXml(dic);
			this.Xps.Save.WriteXml(dic);
			this.Xls.Load.WriteXml(dic);
			this.Doc.Load.WriteXml(dic);
			this.RasterizeDocument.Load.WriteXml(dic);
			this.Anz.Load.WriteXml(dic);
			this.Vff.Load.WriteXml(dic);
			this.Vector.Load.WriteXml(dic);
		}

		// Token: 0x060005D0 RID: 1488 RVA: 0x0001EA80 File Offset: 0x0001DE80
		internal void ReadXml(Dictionary<string, string> dic)
		{
			this._load.ReadXml(dic);
			this._save.ReadXml(dic);
			this._abc.Load.ReadXml(dic);
			CodecsAbcSaveOptions save = this._abc.Save;
			save.QualityFactor = (CodecsAbcQualityFactor)CodecsOptionsSerializer.ReadOption(dic, "Abc.Save.QualityFactor", (int)save.QualityFactor);
			try
			{
				this._ecw.Load.ReadXml(dic);
				this._ecw.Save.ReadXml(dic);
			}
			catch (Exception)
			{
			}
			this._eps.Load.ReadXml(dic);
			CodecsGifLoadOptions load = this._gif.Load;
			load.AnimationLoop = CodecsOptionsSerializer.ReadOption(dic, "Gif.Load.AnimationLoop", load.AnimationLoop);
			this._gif.Save.ReadXml(dic);
			CodecsJbigLoadOptions load2 = this._jbig.Load;
			LeadSize resolution = load2.Resolution;
			LeadSize resolution2 = CodecsOptionsSerializer.ReadOption(dic, "Jbig.Load.Resolution", resolution);
			load2.Resolution = resolution2;
			this._jbig2.Load.ReadXml(dic);
			this._jbig2.Save.ReadXml(dic);
			this._jpeg.Load.ReadXml(dic);
			this._jpeg.Save.ReadXml(dic);
			this._jpeg2000.Load.ReadXml(dic);
			this._jpeg2000.Save.ReadXml(dic);
			CodecsPcdLoadOptions load3 = this._pcd.Load;
			LeadSize resolution3 = load3.Resolution;
			LeadSize resolution4 = CodecsOptionsSerializer.ReadOption(dic, "Pcd.Load.Resolution", resolution3);
			load3.Resolution = resolution4;
			this._pdf.Load.ReadXml(dic);
			this._pdf.Save.ReadXml(dic);
			CodecsPngSaveOptions save2 = this._png.Save;
			save2.QualityFactor = CodecsOptionsSerializer.ReadOption(dic, "Png.Save.QualityFactor", save2.QualityFactor);
			this._ptoka.Load.ReadXml(dic);
			this._raw.Save.ReadXml(dic);
			this._rtf.Load.ReadXml(dic);
			this._tiff.Load.ReadXml(dic);
			this._tiff.Save.ReadXml(dic);
			this._wmf.Load.ReadXml(dic);
			this._txt.Load.ReadXml(dic);
			this._xps.Save.ReadXml(dic);
			this._xls.Load.ReadXml(dic);
			this._doc.Load.ReadXml(dic);
			this._rasterizeDocument.Load.ReadXml(dic);
			this._anz.Load.ReadXml(dic);
			this._vff.Load.ReadXml(dic);
			this._vector.Load.ReadXml(dic);
		}

		/// <summary>Releases all the resources used by this <see cref="T:Leadtools.Codecs.CodecsOptions" />. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <param name="disposing">true to release both managed and unmanaged resources; false to release only unmanaged resources.</param>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsOptions" />.</example>
		// Token: 0x060005D1 RID: 1489 RVA: 0x00006AB4 File Offset: 0x00005EB4
		protected virtual void Dispose([MarshalAs(UnmanagedType.U1)] bool A_1)
		{
			if (A_1)
			{
				this.Free();
			}
			else
			{
				try
				{
					this.!CodecsOptions();
				}
				finally
				{
					base.Finalize();
				}
			}
		}

		/// <summary>Releases all resources used by this <see cref="T:Leadtools.Codecs.CodecsOptions" />. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <seealso cref="T:System.IDisposable" />
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsOptions" />.</example>
		// Token: 0x060005D2 RID: 1490 RVA: 0x00006A98 File Offset: 0x00005E98
		public sealed void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		/// <summary>This member overrides <see cref="M:System.Object.Finalize" />. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <seealso cref="T:System.IDisposable" />
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsOptions" />.</example>
		// Token: 0x060005D3 RID: 1491 RVA: 0x00006AF8 File Offset: 0x00005EF8
		protected override void Finalize()
		{
			this.Dispose(false);
		}

		// Token: 0x04000729 RID: 1833
		private unsafe _THREADDATA* _threadData;

		// Token: 0x0400072A RID: 1834
		private unsafe _LOADFILEOPTION* _loadFileOption;

		// Token: 0x0400072B RID: 1835
		private unsafe _SAVEFILEOPTION* _saveFileOption;

		// Token: 0x0400072C RID: 1836
		private uint _loadFlags;

		// Token: 0x0400072D RID: 1837
		private uint _saveFlags;

		// Token: 0x0400072E RID: 1838
		private CodecsLoadOptions _load;

		// Token: 0x0400072F RID: 1839
		private CodecsSaveOptions _save;

		// Token: 0x04000730 RID: 1840
		private int _abcQualityFactor;

		// Token: 0x04000731 RID: 1841
		private int _ecwQualityFactor;

		// Token: 0x04000732 RID: 1842
		private int _jpegQualityFactor;

		// Token: 0x04000733 RID: 1843
		private int _cmpQualityFactor;

		// Token: 0x04000734 RID: 1844
		private int _pngQualityFactor;

		// Token: 0x04000735 RID: 1845
		private int _xpsPngQualityFactor;

		// Token: 0x04000736 RID: 1846
		private int _xpsJpegQualityFactor;

		// Token: 0x04000737 RID: 1847
		private CodecsAbcOptions _abc;

		// Token: 0x04000738 RID: 1848
		private CodecsEcwOptions _ecw;

		// Token: 0x04000739 RID: 1849
		private CodecsEpsOptions _eps;

		// Token: 0x0400073A RID: 1850
		private CodecsFpxOptions _fpx;

		// Token: 0x0400073B RID: 1851
		private CodecsGifOptions _gif;

		// Token: 0x0400073C RID: 1852
		private CodecsJbigOptions _jbig;

		// Token: 0x0400073D RID: 1853
		private CodecsJbig2Options _jbig2;

		// Token: 0x0400073E RID: 1854
		private CodecsJpegOptions _jpeg;

		// Token: 0x0400073F RID: 1855
		private CodecsJpeg2000Options _jpeg2000;

		// Token: 0x04000740 RID: 1856
		private CodecsPcdOptions _pcd;

		// Token: 0x04000741 RID: 1857
		private CodecsPdfOptions _pdf;

		// Token: 0x04000742 RID: 1858
		private CodecsPngOptions _png;

		// Token: 0x04000743 RID: 1859
		private CodecsPtokaOptions _ptoka;

		// Token: 0x04000744 RID: 1860
		private CodecsRawOptions _raw;

		// Token: 0x04000745 RID: 1861
		private CodecsRtfOptions _rtf;

		// Token: 0x04000746 RID: 1862
		private CodecsTiffOptions _tiff;

		// Token: 0x04000747 RID: 1863
		private CodecsWmfOptions _wmf;

		// Token: 0x04000748 RID: 1864
		private CodecsTxtOptions _txt;

		// Token: 0x04000749 RID: 1865
		private CodecsXpsOptions _xps;

		// Token: 0x0400074A RID: 1866
		private CodecsXlsOptions _xls;

		// Token: 0x0400074B RID: 1867
		private CodecsDocOptions _doc;

		// Token: 0x0400074C RID: 1868
		private CodecsRasterizeDocumentOptions _rasterizeDocument;

		// Token: 0x0400074D RID: 1869
		private CodecsAnzOptions _anz;

		// Token: 0x0400074E RID: 1870
		private CodecsVffOptions _vff;

		// Token: 0x0400074F RID: 1871
		private CodecsVectorOptions _vector;

		// Token: 0x04000750 RID: 1872
		private CodecsPstOptions _pst;
	}
}
