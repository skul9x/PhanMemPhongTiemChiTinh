using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Leadtools.Internal;

namespace Leadtools.Codecs
{
	/// <summary>Provides options specifically for saving JPEG and LEAD CMW images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <seealso cref="T:L.Topics.ProgrammingWithJpeg2000Features">Programming With JPEG 2000 Features</seealso>
	/// <remarks>
	///       For information about compression quality factors, refer to <see cref="T:Leadtools.Topics.CompressionQualityFactors">Compression Quality Factors</see>.
	///       </remarks>
	/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJpeg2000Options" />.</example>
	// Token: 0x02000256 RID: 598
	public class CodecsJpeg2000SaveOptions
	{
		// Token: 0x060008C1 RID: 2241 RVA: 0x00020D18 File Offset: 0x00020118
		internal CodecsJpeg2000SaveOptions(CodecsOptions owner)
		{
			this._owner = owner;
		}

		// Token: 0x060008C2 RID: 2242 RVA: 0x0001BD48 File Offset: 0x0001B148
		private CodecsJpeg2000SaveOptions()
		{
		}

		// Token: 0x060008C3 RID: 2243 RVA: 0x0002047C File Offset: 0x0001F87C
		internal unsafe void WriteXml(Dictionary<string, string> dic)
		{
			bool value = *(int*)(this._owner.ThreadData + 20L / (long)sizeof(_THREADDATA)) != 0;
			CodecsOptionsSerializer.WriteOption(dic, "Jpeg2000.Save.UseColorTransform", value);
			bool value2 = *(int*)(this._owner.ThreadData + 24L / (long)sizeof(_THREADDATA)) != 0;
			CodecsOptionsSerializer.WriteOption(dic, "Jpeg2000.Save.DerivedQuantization", value2);
			CodecsOptionsSerializer.WriteOption(dic, "Jpeg2000.Save.CompressionControl", *(int*)(this._owner.ThreadData + 28L / (long)sizeof(_THREADDATA)));
			float value3 = *(float*)(this._owner.ThreadData + 32L / (long)sizeof(_THREADDATA));
			CodecsOptionsSerializer.WriteOption(dic, "Jpeg2000.Save.CompressionRatio", value3);
			CodecsOptionsSerializer.WriteOption(dic, "Jpeg2000.Save.TargetFileSize", *(long*)(this._owner.ThreadData + 36L / (long)sizeof(_THREADDATA)));
			CodecsOptionsSerializer.WriteOption(dic, "Jpeg2000.Save.ImageAreaHorizontalOffset", *(int*)(this._owner.ThreadData + 44L / (long)sizeof(_THREADDATA)));
			CodecsOptionsSerializer.WriteOption(dic, "Jpeg2000.Save.ImageAreaVerticalOffset", *(int*)(this._owner.ThreadData + 48L / (long)sizeof(_THREADDATA)));
			CodecsOptionsSerializer.WriteOption(dic, "Jpeg2000.Save.ReferenceTileWidth", *(int*)(this._owner.ThreadData + 52L / (long)sizeof(_THREADDATA)));
			CodecsOptionsSerializer.WriteOption(dic, "Jpeg2000.Save.ReferenceTileHeight", *(int*)(this._owner.ThreadData + 56L / (long)sizeof(_THREADDATA)));
			CodecsOptionsSerializer.WriteOption(dic, "Jpeg2000.Save.TileHorizontalOffset", *(int*)(this._owner.ThreadData + 60L / (long)sizeof(_THREADDATA)));
			CodecsOptionsSerializer.WriteOption(dic, "Jpeg2000.Save.TileVerticalOffset", *(int*)(this._owner.ThreadData + 64L / (long)sizeof(_THREADDATA)));
			CodecsOptionsSerializer.WriteOption(dic, "Jpeg2000.Save.HorizontalSubSamplingValues", this.GetHorizontalSubSamplingValues());
			CodecsOptionsSerializer.WriteOption(dic, "Jpeg2000.Save.VerticalSubSamplingValues", this.GetVerticalSubSamplingValues());
			CodecsOptionsSerializer.WriteOption(dic, "Jpeg2000.Save.DecompositionLevels", *(int*)(this._owner.ThreadData + 92L / (long)sizeof(_THREADDATA)));
			CodecsOptionsSerializer.WriteOption(dic, "Jpeg2000.Save.ProgressingOrder", *(int*)(this._owner.ThreadData + 96L / (long)sizeof(_THREADDATA)));
			bool value4 = *(int*)(this._owner.ThreadData + 100L / (long)sizeof(_THREADDATA)) != 0;
			CodecsOptionsSerializer.WriteOption(dic, "Jpeg2000.Save.UseSopMarker", value4);
			bool value5 = *(int*)(this._owner.ThreadData + 104L / (long)sizeof(_THREADDATA)) != 0;
			CodecsOptionsSerializer.WriteOption(dic, "Jpeg2000.Save.UseEphMarker", value5);
			CodecsOptionsSerializer.WriteOption(dic, "Jpeg2000.Save.RegionOfInterest", *(int*)(this._owner.ThreadData + 108L / (long)sizeof(_THREADDATA)));
			bool value6 = *(int*)(this._owner.ThreadData + 112L / (long)sizeof(_THREADDATA)) != 0;
			CodecsOptionsSerializer.WriteOption(dic, "Jpeg2000.Save.UseRegionOfInterest", value6);
			float value7 = *(float*)(this._owner.ThreadData + 116L / (long)sizeof(_THREADDATA));
			CodecsOptionsSerializer.WriteOption(dic, "Jpeg2000.Save.RegionOfInterestWeight", value7);
			IntPtr src = new IntPtr((void*)(this._owner.ThreadData + 120L / (long)sizeof(_THREADDATA)));
			LeadRect value8 = GeneralConverter.ConvertRect(src);
			CodecsOptionsSerializer.WriteOption(dic, "Jpeg2000.Save.RegionOfInterestRectangle", value8);
			CodecsOptionsSerializer.WriteOption(dic, "Jpeg2000.Save.AlphaChannelActiveBits", *(int*)(this._owner.ThreadData + 140L / (long)sizeof(_THREADDATA)));
			bool value9 = *(int*)(this._owner.ThreadData + 136L / (long)sizeof(_THREADDATA)) != 0;
			CodecsOptionsSerializer.WriteOption(dic, "Jpeg2000.Save.AlphaChannelLossless", value9);
			CodecsOptionsSerializer.WriteOption(dic, "Jpeg2000.Save.PrecinctSize", *(int*)(this._owner.ThreadData + 144L / (long)sizeof(_THREADDATA)));
		}

		// Token: 0x060008C4 RID: 2244 RVA: 0x0002079C File Offset: 0x0001FB9C
		internal unsafe void ReadXml(Dictionary<string, string> dic)
		{
			bool defaultValue = *(int*)(this._owner.ThreadData + 20L / (long)sizeof(_THREADDATA)) != 0;
			int num = CodecsOptionsSerializer.ReadOption(dic, "Jpeg2000.Save.UseColorTransform", defaultValue) ? 1 : 0;
			*(int*)(this._owner.ThreadData + 20L / (long)sizeof(_THREADDATA)) = num;
			bool defaultValue2 = *(int*)(this._owner.ThreadData + 20L / (long)sizeof(_THREADDATA)) != 0;
			int num2 = CodecsOptionsSerializer.ReadOption(dic, "Jpeg2000.Save.UseColorTransform", defaultValue2) ? 1 : 0;
			*(int*)(this._owner.ThreadData + 20L / (long)sizeof(_THREADDATA)) = num2;
			bool defaultValue3 = *(int*)(this._owner.ThreadData + 24L / (long)sizeof(_THREADDATA)) != 0;
			int num3 = CodecsOptionsSerializer.ReadOption(dic, "Jpeg2000.Save.DerivedQuantization", defaultValue3) ? 1 : 0;
			*(int*)(this._owner.ThreadData + 24L / (long)sizeof(_THREADDATA)) = num3;
			CodecsJpeg2000CompressionControl defaultValue4 = (CodecsJpeg2000CompressionControl)(*(int*)(this._owner.ThreadData + 28L / (long)sizeof(_THREADDATA)));
			CodecsJpeg2000CompressionControl codecsJpeg2000CompressionControl = (CodecsJpeg2000CompressionControl)CodecsOptionsSerializer.ReadOption(dic, "Jpeg2000.Save.CompressionControl", (int)defaultValue4);
			*(int*)(this._owner.ThreadData + 28L / (long)sizeof(_THREADDATA)) = (int)codecsJpeg2000CompressionControl;
			float defaultValue5 = *(float*)(this._owner.ThreadData + 32L / (long)sizeof(_THREADDATA));
			float num4 = CodecsOptionsSerializer.ReadOption(dic, "Jpeg2000.Save.CompressionRatio", defaultValue5);
			*(float*)(this._owner.ThreadData + 32L / (long)sizeof(_THREADDATA)) = num4;
			long defaultValue6 = *(long*)(this._owner.ThreadData + 36L / (long)sizeof(_THREADDATA));
			long num5 = CodecsOptionsSerializer.ReadOption(dic, "Jpeg2000.Save.TargetFileSize", defaultValue6);
			*(long*)(this._owner.ThreadData + 36L / (long)sizeof(_THREADDATA)) = num5;
			int defaultValue7 = *(int*)(this._owner.ThreadData + 44L / (long)sizeof(_THREADDATA));
			int num6 = CodecsOptionsSerializer.ReadOption(dic, "Jpeg2000.Save.ImageAreaHorizontalOffset", defaultValue7);
			*(int*)(this._owner.ThreadData + 44L / (long)sizeof(_THREADDATA)) = num6;
			int defaultValue8 = *(int*)(this._owner.ThreadData + 48L / (long)sizeof(_THREADDATA));
			int num7 = CodecsOptionsSerializer.ReadOption(dic, "Jpeg2000.Save.ImageAreaVerticalOffset", defaultValue8);
			*(int*)(this._owner.ThreadData + 48L / (long)sizeof(_THREADDATA)) = num7;
			int defaultValue9 = *(int*)(this._owner.ThreadData + 52L / (long)sizeof(_THREADDATA));
			int num8 = CodecsOptionsSerializer.ReadOption(dic, "Jpeg2000.Save.ReferenceTileWidth", defaultValue9);
			*(int*)(this._owner.ThreadData + 52L / (long)sizeof(_THREADDATA)) = num8;
			int defaultValue10 = *(int*)(this._owner.ThreadData + 56L / (long)sizeof(_THREADDATA));
			int num9 = CodecsOptionsSerializer.ReadOption(dic, "Jpeg2000.Save.ReferenceTileHeight", defaultValue10);
			*(int*)(this._owner.ThreadData + 56L / (long)sizeof(_THREADDATA)) = num9;
			int defaultValue11 = *(int*)(this._owner.ThreadData + 60L / (long)sizeof(_THREADDATA));
			int num10 = CodecsOptionsSerializer.ReadOption(dic, "Jpeg2000.Save.TileHorizontalOffset", defaultValue11);
			*(int*)(this._owner.ThreadData + 60L / (long)sizeof(_THREADDATA)) = num10;
			int defaultValue12 = *(int*)(this._owner.ThreadData + 64L / (long)sizeof(_THREADDATA));
			int num11 = CodecsOptionsSerializer.ReadOption(dic, "Jpeg2000.Save.TileVerticalOffset", defaultValue12);
			*(int*)(this._owner.ThreadData + 64L / (long)sizeof(_THREADDATA)) = num11;
			this.SetHorizontalSubSamplingValues(CodecsOptionsSerializer.ReadOption(dic, "Jpeg2000.Save.HorizontalSubSamplingValues", this.GetHorizontalSubSamplingValues()));
			this.SetVerticalSubSamplingValues(CodecsOptionsSerializer.ReadOption(dic, "Jpeg2000.Save.VerticalSubSamplingValues", this.GetVerticalSubSamplingValues()));
			int defaultValue13 = *(int*)(this._owner.ThreadData + 92L / (long)sizeof(_THREADDATA));
			this.DecompositionLevels = CodecsOptionsSerializer.ReadOption(dic, "Jpeg2000.Save.DecompositionLevels", defaultValue13);
			CodecsJpeg2000ProgressionsOrder defaultValue14 = (CodecsJpeg2000ProgressionsOrder)(*(int*)(this._owner.ThreadData + 96L / (long)sizeof(_THREADDATA)));
			this.ProgressingOrder = (CodecsJpeg2000ProgressionsOrder)CodecsOptionsSerializer.ReadOption(dic, "Jpeg2000.Save.ProgressingOrder", (int)defaultValue14);
			int num12 = CodecsOptionsSerializer.ReadOption(dic, "Jpeg2000.Save.UseSopMarker", this.UseSopMarker) ? 1 : 0;
			*(int*)(this._owner.ThreadData + 100L / (long)sizeof(_THREADDATA)) = num12;
			bool defaultValue15 = *(int*)(this._owner.ThreadData + 104L / (long)sizeof(_THREADDATA)) != 0;
			int num13 = CodecsOptionsSerializer.ReadOption(dic, "Jpeg2000.Save.UseEphMarker", defaultValue15) ? 1 : 0;
			*(int*)(this._owner.ThreadData + 104L / (long)sizeof(_THREADDATA)) = num13;
			CodecsJpeg2000RegionOfInterest defaultValue16 = (CodecsJpeg2000RegionOfInterest)(*(int*)(this._owner.ThreadData + 108L / (long)sizeof(_THREADDATA)));
			CodecsJpeg2000RegionOfInterest codecsJpeg2000RegionOfInterest = (CodecsJpeg2000RegionOfInterest)CodecsOptionsSerializer.ReadOption(dic, "Jpeg2000.Save.RegionOfInterest", (int)defaultValue16);
			*(int*)(this._owner.ThreadData + 108L / (long)sizeof(_THREADDATA)) = (int)codecsJpeg2000RegionOfInterest;
			bool defaultValue17 = *(int*)(this._owner.ThreadData + 112L / (long)sizeof(_THREADDATA)) != 0;
			int num14 = CodecsOptionsSerializer.ReadOption(dic, "Jpeg2000.Save.UseRegionOfInterest", defaultValue17) ? 1 : 0;
			*(int*)(this._owner.ThreadData + 112L / (long)sizeof(_THREADDATA)) = num14;
			float defaultValue18 = *(float*)(this._owner.ThreadData + 116L / (long)sizeof(_THREADDATA));
			float num15 = CodecsOptionsSerializer.ReadOption(dic, "Jpeg2000.Save.RegionOfInterestWeight", defaultValue18);
			*(float*)(this._owner.ThreadData + 116L / (long)sizeof(_THREADDATA)) = num15;
			LeadRect regionOfInterestRectangle = this.RegionOfInterestRectangle;
			LeadRect regionOfInterestRectangle2 = CodecsOptionsSerializer.ReadOption(dic, "Jpeg2000.Save.RegionOfInterestRectangle", regionOfInterestRectangle);
			this.RegionOfInterestRectangle = regionOfInterestRectangle2;
			int defaultValue19 = *(int*)(this._owner.ThreadData + 140L / (long)sizeof(_THREADDATA));
			int num16 = CodecsOptionsSerializer.ReadOption(dic, "Jpeg2000.Save.AlphaChannelActiveBits", defaultValue19);
			*(int*)(this._owner.ThreadData + 140L / (long)sizeof(_THREADDATA)) = num16;
			bool defaultValue20 = *(int*)(this._owner.ThreadData + 136L / (long)sizeof(_THREADDATA)) != 0;
			int num17 = CodecsOptionsSerializer.ReadOption(dic, "Jpeg2000.Save.AlphaChannelLossless", defaultValue20) ? 1 : 0;
			*(int*)(this._owner.ThreadData + 136L / (long)sizeof(_THREADDATA)) = num17;
			CodecsJpeg2000PrecinctSize defaultValue21 = (CodecsJpeg2000PrecinctSize)(*(int*)(this._owner.ThreadData + 144L / (long)sizeof(_THREADDATA)));
			CodecsJpeg2000PrecinctSize codecsJpeg2000PrecinctSize = (CodecsJpeg2000PrecinctSize)CodecsOptionsSerializer.ReadOption(dic, "Jpeg2000.Save.PrecinctSize", (int)defaultValue21);
			*(int*)(this._owner.ThreadData + 144L / (long)sizeof(_THREADDATA)) = (int)codecsJpeg2000PrecinctSize;
		}

		/// <summary>This returns the maximum number of components supported by LEAD J2K. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>Maximum number of components supported by LEAD J2K.</value>
		/// <seealso cref="T:L.Topics.ProgrammingWithJpeg2000Features">Programming With JPEG 2000 Features</seealso>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJpeg2000Options" />.</example>
		// Token: 0x170001BA RID: 442
		// (get) Token: 0x060008C5 RID: 2245 RVA: 0x00019534 File Offset: 0x00018934
		public static int MaximumComponentsNumber
		{
			get
			{
				return 3;
			}
		}

		/// <summary>Returns the maximum number of resolutions supported by LEAD J2K. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The maximum number of resolutions supported by LEAD J2K.</value>
		/// <remarks>
		///       The maximum number of levels depends on the size of the image. Passing values 
		///       that are too large will cause the save operation to fail.  Each resolution 
		///       level is one-half the size of the previous resolution, starting with the full 
		///       image resolution. The default value is 5.
		///       </remarks>
		/// <seealso cref="T:L.Topics.ProgrammingWithJpeg2000Features">Programming With JPEG 2000 Features</seealso>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJpeg2000Options" />.</example>
		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x060008C6 RID: 2246 RVA: 0x00019544 File Offset: 0x00018944
		public static int MaximumDecompressionLevels
		{
			get
			{
				return 20;
			}
		}

		/// <summary>Resets this <see cref="T:Leadtools.Codecs.CodecsJpeg2000SaveOptions" /> object to the default values. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <seealso cref="T:L.Topics.ProgrammingWithJpeg2000Features">Programming With JPEG 2000 Features</seealso>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJpeg2000Options" />.</example>
		// Token: 0x060008C7 RID: 2247 RVA: 0x00020D34 File Offset: 0x00020134
		public unsafe void Reset()
		{
			_FILEJ2KOPTIONS filej2KOPTIONS;
			LtSystemExports.L_MemorySet((void*)(&filej2KOPTIONS), 0, 132UL);
			RasterException.CheckErrorCode(<Module>.L_GetDefaultJ2KOptions(&filej2KOPTIONS, 132U));
			LtSystemExports.L_MemoryCopy((void*)(this._owner.ThreadData + 16L / (long)sizeof(_THREADDATA)), (void*)(&filej2KOPTIONS), 132UL);
		}

		/// <summary>Enables or disables converting an RGB image to YUV space before compressing. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true to convert to YUV space before compressing; false to not convert to YUV space before compressing.</value>
		/// <remarks>
		///       YUV space provides greater compression with higher image quality.
		///       </remarks>
		/// <seealso cref="T:L.Topics.ProgrammingWithJpeg2000Features">Programming With JPEG 2000 Features</seealso>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJpeg2000Options" />.</example>
		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x060008C8 RID: 2248 RVA: 0x00019554 File Offset: 0x00018954
		// (set) Token: 0x060008C9 RID: 2249 RVA: 0x00019580 File Offset: 0x00018980
		public unsafe bool UseColorTransform
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return *(int*)(this._owner.ThreadData + 20L / (long)sizeof(_THREADDATA)) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				int num = value ? 1 : 0;
				*(int*)(this._owner.ThreadData + 20L / (long)sizeof(_THREADDATA)) = num;
			}
		}

		/// <summary>Gets or sets a value that indicates whether to use derived quantization or expounded quantization. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>
		///       true to use derived quantization, false to use expounded quantization.
		///       </value>
		/// <seealso cref="T:L.Topics.ProgrammingWithJpeg2000Features">Programming With JPEG 2000 Features</seealso>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJpeg2000Options" />.</example>
		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x060008CA RID: 2250 RVA: 0x000195AC File Offset: 0x000189AC
		// (set) Token: 0x060008CB RID: 2251 RVA: 0x000195D8 File Offset: 0x000189D8
		public unsafe bool DerivedQuantization
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return *(int*)(this._owner.ThreadData + 24L / (long)sizeof(_THREADDATA)) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				int num = value ? 1 : 0;
				*(int*)(this._owner.ThreadData + 24L / (long)sizeof(_THREADDATA)) = num;
			}
		}

		/// <summary>Gets or sets the compression control method. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The compression control method.</value>
		/// <seealso cref="T:L.Topics.ProgrammingWithJpeg2000Features">Programming With JPEG 2000 Features</seealso>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJpeg2000Options" />.</example>
		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x060008CC RID: 2252 RVA: 0x00019604 File Offset: 0x00018A04
		// (set) Token: 0x060008CD RID: 2253 RVA: 0x00019624 File Offset: 0x00018A24
		public unsafe CodecsJpeg2000CompressionControl CompressionControl
		{
			get
			{
				return (CodecsJpeg2000CompressionControl)(*(int*)(this._owner.ThreadData + 28L / (long)sizeof(_THREADDATA)));
			}
			set
			{
				*(int*)(this._owner.ThreadData + 28L / (long)sizeof(_THREADDATA)) = (int)value;
			}
		}

		/// <summary>Gets or sets the compression ratio. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The compression ratio. This value is only used if <see cref="T:Leadtools.Codecs.CodecsJpeg2000CompressionControl">CodecsJpeg2000CompressionControl.Ratio</see> is used. </value>
		/// <seealso cref="T:L.Topics.ProgrammingWithJpeg2000Features">Programming With JPEG 2000 Features</seealso>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJpeg2000Options" />.</example>
		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x060008CE RID: 2254 RVA: 0x00019648 File Offset: 0x00018A48
		// (set) Token: 0x060008CF RID: 2255 RVA: 0x00019668 File Offset: 0x00018A68
		public unsafe float CompressionRatio
		{
			get
			{
				return *(float*)(this._owner.ThreadData + 32L / (long)sizeof(_THREADDATA));
			}
			set
			{
				*(float*)(this._owner.ThreadData + 32L / (long)sizeof(_THREADDATA)) = value;
			}
		}

		/// <summary>Gets or sets the target file size. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The target file size (in bytes). This value is only used if <see cref="T:Leadtools.Codecs.CodecsJpeg2000CompressionControl">CodecsJpeg2000CompressionControl.TargetSize</see> is used. </value>
		/// <seealso cref="T:L.Topics.ProgrammingWithJpeg2000Features">Programming With JPEG 2000 Features</seealso>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJpeg2000Options" />.</example>
		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x060008D0 RID: 2256 RVA: 0x0001968C File Offset: 0x00018A8C
		// (set) Token: 0x060008D1 RID: 2257 RVA: 0x000196AC File Offset: 0x00018AAC
		public unsafe long TargetFileSize
		{
			get
			{
				return *(long*)(this._owner.ThreadData + 36L / (long)sizeof(_THREADDATA));
			}
			set
			{
				*(long*)(this._owner.ThreadData + 36L / (long)sizeof(_THREADDATA)) = value;
			}
		}

		/// <summary>Gets or sets the horizontal offset from the origin of the reference grid to the left side of the image area. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>
		///       The horizontal offset from the origin of the reference grid to the left side of the image area.
		///       </value>
		/// <seealso cref="T:L.Topics.ProgrammingWithJpeg2000Features">Programming With JPEG 2000 Features</seealso>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJpeg2000Options" />.</example>
		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x060008D2 RID: 2258 RVA: 0x000196D0 File Offset: 0x00018AD0
		// (set) Token: 0x060008D3 RID: 2259 RVA: 0x000196F0 File Offset: 0x00018AF0
		public unsafe int ImageAreaHorizontalOffset
		{
			get
			{
				return *(int*)(this._owner.ThreadData + 44L / (long)sizeof(_THREADDATA));
			}
			set
			{
				*(int*)(this._owner.ThreadData + 44L / (long)sizeof(_THREADDATA)) = value;
			}
		}

		/// <summary>Gets or sets the vertical offset from the origin of the reference grid to the top of the image area. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>
		///       The vertical offset from the origin of the reference grid to the top of the image area.
		///       </value>
		/// <seealso cref="T:L.Topics.ProgrammingWithJpeg2000Features">Programming With JPEG 2000 Features</seealso>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJpeg2000Options" />.</example>
		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x060008D4 RID: 2260 RVA: 0x00019714 File Offset: 0x00018B14
		// (set) Token: 0x060008D5 RID: 2261 RVA: 0x00019734 File Offset: 0x00018B34
		public unsafe int ImageAreaVerticalOffset
		{
			get
			{
				return *(int*)(this._owner.ThreadData + 48L / (long)sizeof(_THREADDATA));
			}
			set
			{
				*(int*)(this._owner.ThreadData + 48L / (long)sizeof(_THREADDATA)) = value;
			}
		}

		/// <summary>Gets or sets the width of one reference tile, with respect to the reference grid. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>
		///       The width of one reference tile, with respect to the reference grid.
		///       </value>
		/// <seealso cref="T:L.Topics.ProgrammingWithJpeg2000Features">Programming With JPEG 2000 Features</seealso>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJpeg2000Options" />.</example>
		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x060008D6 RID: 2262 RVA: 0x00019758 File Offset: 0x00018B58
		// (set) Token: 0x060008D7 RID: 2263 RVA: 0x00019778 File Offset: 0x00018B78
		public unsafe int ReferenceTileWidth
		{
			get
			{
				return *(int*)(this._owner.ThreadData + 52L / (long)sizeof(_THREADDATA));
			}
			set
			{
				*(int*)(this._owner.ThreadData + 52L / (long)sizeof(_THREADDATA)) = value;
			}
		}

		/// <summary>Gets or sets the height of one reference tile, with respect to the reference grid. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>
		///       The height of one reference tile, with respect to the reference grid.
		///       </value>
		/// <seealso cref="T:L.Topics.ProgrammingWithJpeg2000Features">Programming With JPEG 2000 Features</seealso>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJpeg2000Options" />.</example>
		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x060008D8 RID: 2264 RVA: 0x0001979C File Offset: 0x00018B9C
		// (set) Token: 0x060008D9 RID: 2265 RVA: 0x000197BC File Offset: 0x00018BBC
		public unsafe int ReferenceTileHeight
		{
			get
			{
				return *(int*)(this._owner.ThreadData + 56L / (long)sizeof(_THREADDATA));
			}
			set
			{
				*(int*)(this._owner.ThreadData + 56L / (long)sizeof(_THREADDATA)) = value;
			}
		}

		/// <summary>Gets or sets the horizontal offset from the origin of the reference grid to the left side of the first tile. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>
		///       The horizontal offset from the origin of the reference grid to the left side of the first tile.
		///       </value>
		/// <seealso cref="T:L.Topics.ProgrammingWithJpeg2000Features">Programming With JPEG 2000 Features</seealso>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJpeg2000Options" />.</example>
		// Token: 0x170001AF RID: 431
		// (get) Token: 0x060008DA RID: 2266 RVA: 0x000197E0 File Offset: 0x00018BE0
		// (set) Token: 0x060008DB RID: 2267 RVA: 0x00019800 File Offset: 0x00018C00
		public unsafe int TileHorizontalOffset
		{
			get
			{
				return *(int*)(this._owner.ThreadData + 60L / (long)sizeof(_THREADDATA));
			}
			set
			{
				*(int*)(this._owner.ThreadData + 60L / (long)sizeof(_THREADDATA)) = value;
			}
		}

		/// <summary>Gets or sets the vertical offset from the origin of the reference grid to the top of the first tile. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>
		///       The vertical offset from the origin of the reference grid to the top of the first tile.
		///       </value>
		/// <seealso cref="T:L.Topics.ProgrammingWithJpeg2000Features">Programming With JPEG 2000 Features</seealso>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJpeg2000Options" />.</example>
		// Token: 0x170001AE RID: 430
		// (get) Token: 0x060008DC RID: 2268 RVA: 0x00019824 File Offset: 0x00018C24
		// (set) Token: 0x060008DD RID: 2269 RVA: 0x00019844 File Offset: 0x00018C44
		public unsafe int TileVerticalOffset
		{
			get
			{
				return *(int*)(this._owner.ThreadData + 64L / (long)sizeof(_THREADDATA));
			}
			set
			{
				*(int*)(this._owner.ThreadData + 64L / (long)sizeof(_THREADDATA)) = value;
			}
		}

		/// <summary>Reserved for internal use. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <remarks>An array of integer holding the sub-sampling values</remarks>
		/// <noexample />
		// Token: 0x060008DE RID: 2270 RVA: 0x00019868 File Offset: 0x00018C68
		public unsafe int[] GetHorizontalSubSamplingValues()
		{
			uint* src = (uint*)(this._owner.ThreadData + 68L / (long)sizeof(_THREADDATA));
			int[] array = new int[3];
			ref int dest = (array == null) ? 0L : ref array[0];
			LtSystemExports.L_MemoryCopy(ref dest, (void*)src, 12UL);
			return array;
		}

		/// <summary>Reserved for internal use. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="values">An array of integer holding the sub-sampling values</param>
		/// <noremarks />
		/// <noexample />
		// Token: 0x060008DF RID: 2271 RVA: 0x000198A8 File Offset: 0x00018CA8
		public unsafe void SetHorizontalSubSamplingValues(int[] values)
		{
			ArrayCopier<int,unsigned\u0020int>.ToUnmanaged(values, "HorizontalSubSamplingValues", (uint*)(this._owner.ThreadData + 68L / (long)sizeof(_THREADDATA)), 3U);
		}

		/// <summary>Reserved for internal use. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <returns>An array of integer holding the sub-sampling values</returns>
		/// <noremarks />
		/// <noexample />
		// Token: 0x060008E0 RID: 2272 RVA: 0x000198D0 File Offset: 0x00018CD0
		public unsafe int[] GetVerticalSubSamplingValues()
		{
			uint* src = (uint*)(this._owner.ThreadData + 80L / (long)sizeof(_THREADDATA));
			int[] array = new int[3];
			ref int dest = (array == null) ? 0L : ref array[0];
			LtSystemExports.L_MemoryCopy(ref dest, (void*)src, 12UL);
			return array;
		}

		/// <summary>Reserved for internal use. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="values">An array of integer holding the sub-sampling values</param>
		/// <noremarks />
		/// <noexample />
		// Token: 0x060008E1 RID: 2273 RVA: 0x00019910 File Offset: 0x00018D10
		public unsafe void SetVerticalSubSamplingValues(int[] values)
		{
			ArrayCopier<int,unsigned\u0020int>.ToUnmanaged(values, "VerticalSubSamplingValues", (uint*)(this._owner.ThreadData + 80L / (long)sizeof(_THREADDATA)), 3U);
		}

		/// <summary>Gets or sets the number of resolution levels in the compressed file. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>
		///       The number of resolution levels in the compressed file.
		///       </value>
		/// <remarks>
		///       The maximum number of levels depends on the size of the image.
		///       Passing values that are too large will cause the save operation to fail.  
		///       Each resolution level is one-half the size of the previous resolution, 
		///       in both dimensions (width and height), starting 
		///       with the full image resolution. The resolutions are not stored independently, and do not have
		///       a major impact on the compression results.
		///       The default value is 5, which produces the best compression ratios in most cases.
		///       </remarks>
		/// <seealso cref="T:L.Topics.ProgrammingWithJpeg2000Features">Programming With JPEG 2000 Features</seealso>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJpeg2000Options" />.</example>
		// Token: 0x170001AD RID: 429
		// (get) Token: 0x060008E2 RID: 2274 RVA: 0x00019938 File Offset: 0x00018D38
		// (set) Token: 0x060008E3 RID: 2275 RVA: 0x00019958 File Offset: 0x00018D58
		public unsafe int DecompositionLevels
		{
			get
			{
				return *(int*)(this._owner.ThreadData + 92L / (long)sizeof(_THREADDATA));
			}
			set
			{
				*(int*)(this._owner.ThreadData + 92L / (long)sizeof(_THREADDATA)) = value;
			}
		}

		/// <summary>Gets or sets the order of progression. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>
		///       A <see cref="T:Leadtools.Codecs.CodecsJpeg2000ProgressionsOrder">CodecsJpeg2000ProgressionsOrder</see> value 
		///       that specifies the order of progression.
		///       </value>
		/// <seealso cref="T:L.Topics.ProgrammingWithJpeg2000Features">Programming With JPEG 2000 Features</seealso>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJpeg2000Options" />.</example>
		// Token: 0x170001AC RID: 428
		// (get) Token: 0x060008E4 RID: 2276 RVA: 0x0001997C File Offset: 0x00018D7C
		// (set) Token: 0x060008E5 RID: 2277 RVA: 0x0001999C File Offset: 0x00018D9C
		public unsafe CodecsJpeg2000ProgressionsOrder ProgressingOrder
		{
			get
			{
				return (CodecsJpeg2000ProgressionsOrder)(*(int*)(this._owner.ThreadData + 96L / (long)sizeof(_THREADDATA)));
			}
			set
			{
				*(int*)(this._owner.ThreadData + 96L / (long)sizeof(_THREADDATA)) = (int)value;
			}
		}

		/// <summary>Enables or disables use of the Start of Packet(SOP) marker. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true to use the SOP marker, false otherwise.</value>
		/// <seealso cref="T:L.Topics.ProgrammingWithJpeg2000Features">Programming With JPEG 2000 Features</seealso>
		/// <remarks>
		///       The "Start of Packet" and "End of Packet Header" markers help detect file corruption during transmission. If these markers
		///       exist in the JPEG2000 compressed stream, it is easy for the decoder to find
		///       the packet boundary, or, in case of a stream error, check the size. If UseSopMarker is true, each packet
		///       in any given tile part will be prepended with a SOP marker segment. The SOP marker includes the size of the packet. The 
		///       default value is false.
		///       </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJpeg2000Options" />.</example>
		// Token: 0x170001AB RID: 427
		// (get) Token: 0x060008E6 RID: 2278 RVA: 0x000199C0 File Offset: 0x00018DC0
		// (set) Token: 0x060008E7 RID: 2279 RVA: 0x000199EC File Offset: 0x00018DEC
		public unsafe bool UseSopMarker
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return *(int*)(this._owner.ThreadData + 100L / (long)sizeof(_THREADDATA)) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				int num = value ? 1 : 0;
				*(int*)(this._owner.ThreadData + 100L / (long)sizeof(_THREADDATA)) = num;
			}
		}

		/// <summary>Enables or disables use of the End of Packet Header (EPH) marker. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true to use the EPH marker, false otherwise.</value>
		/// <seealso cref="T:L.Topics.ProgrammingWithJpeg2000Features">Programming With JPEG 2000 Features</seealso>
		/// <remarks>
		///       The "Start of Packet" and "End of Packet Header" markers help detect file corruption during 
		///       transmission. If these markers
		///       exist in the JPEG2000 compressed stream, it is easy for the decoder to find
		///       the packet boundary, or, in case of a stream error, check the size. 
		///       If UseEphMarker is true, each packet
		///       header in any given tile part is postpended with an EPH marker segment. The 
		///       default value is false.
		///       </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJpeg2000Options" />.</example>
		// Token: 0x170001AA RID: 426
		// (get) Token: 0x060008E8 RID: 2280 RVA: 0x00019A18 File Offset: 0x00018E18
		// (set) Token: 0x060008E9 RID: 2281 RVA: 0x00019A44 File Offset: 0x00018E44
		public unsafe bool UseEphMarker
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return *(int*)(this._owner.ThreadData + 104L / (long)sizeof(_THREADDATA)) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				int num = value ? 1 : 0;
				*(int*)(this._owner.ThreadData + 104L / (long)sizeof(_THREADDATA)) = num;
			}
		}

		/// <summary>Gets or sets a value indicating the type of region to use when saving. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The type of region to use.</value>
		/// <seealso cref="T:L.Topics.ProgrammingWithJpeg2000Features">Programming With JPEG 2000 Features</seealso>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJpeg2000Options" />.</example>
		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x060008EA RID: 2282 RVA: 0x00019A70 File Offset: 0x00018E70
		// (set) Token: 0x060008EB RID: 2283 RVA: 0x00019A90 File Offset: 0x00018E90
		public unsafe CodecsJpeg2000RegionOfInterest RegionOfInterest
		{
			get
			{
				return (CodecsJpeg2000RegionOfInterest)(*(int*)(this._owner.ThreadData + 108L / (long)sizeof(_THREADDATA)));
			}
			set
			{
				*(int*)(this._owner.ThreadData + 108L / (long)sizeof(_THREADDATA)) = (int)value;
			}
		}

		/// <summary>Indicates whether to use a region of interest. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true to use a region of interest, false otherwise.</value>
		/// <remarks>The type of region is specified by <see cref="P:Leadtools.Codecs.CodecsJpeg2000SaveOptions.RegionOfInterest" />.
		///       If you do not want to use a region of interest, set this to false. Otherwise, there may be
		///       a significant compression and speed performance loss.
		///       </remarks>
		/// <seealso cref="T:L.Topics.ProgrammingWithJpeg2000Features">Programming With JPEG 2000 Features</seealso>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJpeg2000Options" />.</example>
		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x060008EC RID: 2284 RVA: 0x00019AB4 File Offset: 0x00018EB4
		// (set) Token: 0x060008ED RID: 2285 RVA: 0x00019AE0 File Offset: 0x00018EE0
		public unsafe bool UseRegionOfInterest
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return *(int*)(this._owner.ThreadData + 112L / (long)sizeof(_THREADDATA)) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				int num = value ? 1 : 0;
				*(int*)(this._owner.ThreadData + 112L / (long)sizeof(_THREADDATA)) = num;
			}
		}

		/// <summary>Reserved for internal use. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>
		///       Reserved for internal use.
		///       </value>
		/// <noremarks />
		/// <noexample />
		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x060008EE RID: 2286 RVA: 0x00019B0C File Offset: 0x00018F0C
		// (set) Token: 0x060008EF RID: 2287 RVA: 0x00019B2C File Offset: 0x00018F2C
		public unsafe float RegionOfInterestWeight
		{
			get
			{
				return *(float*)(this._owner.ThreadData + 116L / (long)sizeof(_THREADDATA));
			}
			set
			{
				*(float*)(this._owner.ThreadData + 116L / (long)sizeof(_THREADDATA)) = value;
			}
		}

		/// <summary>Gets or sets the rectangular region of interest to use when 
		///       <see cref="P:Leadtools.Codecs.CodecsJpeg2000SaveOptions.RegionOfInterest" /> is 
		///       <see cref="T:Leadtools.Codecs.CodecsJpeg2000RegionOfInterest">CodecsJpeg2000RegionOfInterest.UseOptionRectangle</see>. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>A rectangle which specifies the region of interest.</value>
		/// <seealso cref="T:L.Topics.ProgrammingWithJpeg2000Features">Programming With JPEG 2000 Features</seealso>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJpeg2000Options" />.</example>
		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x060008F0 RID: 2288 RVA: 0x00019B50 File Offset: 0x00018F50
		// (set) Token: 0x060008F1 RID: 2289 RVA: 0x00019B7C File Offset: 0x00018F7C
		public unsafe LeadRect RegionOfInterestRectangle
		{
			get
			{
				IntPtr src = new IntPtr((void*)(this._owner.ThreadData + 120L / (long)sizeof(_THREADDATA)));
				return GeneralConverter.ConvertRect(src);
			}
			set
			{
				IntPtr dest = new IntPtr((void*)(this._owner.ThreadData + 120L / (long)sizeof(_THREADDATA)));
				GeneralConverter.ConvertRect(value, dest);
			}
		}

		/// <summary>Gets or sets a value indicating the active bits for the alpha channel. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The active bits for the alpha channel. Possible values are 1 and 8. If the 
		///       value is 1 it means the 256 levels of the 8-bit alpha channels will be 
		///       transformed into two levels of value 255 or 0, using simple threshold. 
		///       The threshold value is 127, so all values gt; 127 will be set to 255 and 
		///       all values lt;= 127 will be set to 0. If the value is 8, all 256 
		///       levels of the 8-bit alpha channels will be compressed. This is the default value. This 
		///       option should be used on a 32-bit bitmap otherwise it has no effect.</value>
		/// <seealso cref="T:L.Topics.ProgrammingWithJpeg2000Features">Programming With JPEG 2000 Features</seealso>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJpeg2000Options" />.</example>
		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x060008F2 RID: 2290 RVA: 0x00019BA8 File Offset: 0x00018FA8
		// (set) Token: 0x060008F3 RID: 2291 RVA: 0x00019BCC File Offset: 0x00018FCC
		public unsafe int AlphaChannelActiveBits
		{
			get
			{
				return *(int*)(this._owner.ThreadData + 140L / (long)sizeof(_THREADDATA));
			}
			set
			{
				*(int*)(this._owner.ThreadData + 140L / (long)sizeof(_THREADDATA)) = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether to save the alpha channel as lossless. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true to save the alpha channel as lossless, otherwise; false.</value>
		/// <seealso cref="T:L.Topics.ProgrammingWithJpeg2000Features">Programming With JPEG 2000 Features</seealso>
		/// <remarks>
		///       The default value is true. The resulting image is 32-bit. The value of this property controls 
		///       the compression type of alpha channel for J2K/JP2 lossy compression. This 
		///       option should be used on a 32-bit bitmap otherwise it has no effect.
		///       </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJpeg2000Options" />.</example>
		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x060008F4 RID: 2292 RVA: 0x00019BF0 File Offset: 0x00018FF0
		// (set) Token: 0x060008F5 RID: 2293 RVA: 0x00019C1C File Offset: 0x0001901C
		public unsafe bool AlphaChannelLossless
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return *(int*)(this._owner.ThreadData + 136L / (long)sizeof(_THREADDATA)) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				int num = value ? 1 : 0;
				*(int*)(this._owner.ThreadData + 136L / (long)sizeof(_THREADDATA)) = num;
			}
		}

		/// <summary>Specifies the precinct size. For a list of possible values refer to <see cref="T:Leadtools.Codecs.CodecsJpeg2000PrecinctSize" />. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <noremarks />
		/// <value>The precinct size. For a list of possible values refer to <see cref="T:Leadtools.Codecs.CodecsJpeg2000PrecinctSize" />.</value>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJpeg2000Options" />.</example>
		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x060008F6 RID: 2294 RVA: 0x00019C4C File Offset: 0x0001904C
		// (set) Token: 0x060008F7 RID: 2295 RVA: 0x00019C70 File Offset: 0x00019070
		public unsafe CodecsJpeg2000PrecinctSize PrecinctSize
		{
			get
			{
				return (CodecsJpeg2000PrecinctSize)(*(int*)(this._owner.ThreadData + 144L / (long)sizeof(_THREADDATA)));
			}
			set
			{
				*(int*)(this._owner.ThreadData + 144L / (long)sizeof(_THREADDATA)) = (int)value;
			}
		}

		// Token: 0x04000862 RID: 2146
		private CodecsOptions _owner;
	}
}
