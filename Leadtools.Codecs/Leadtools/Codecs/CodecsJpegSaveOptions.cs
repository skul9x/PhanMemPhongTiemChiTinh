using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Leadtools.Codecs
{
	/// <summary>Provides options specifically for saving JPEG and LEAD CMP images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <seealso cref="T:L.Topics.CompressionUsingLEADandJPEGFormats">Compression Using LEAD and JPEG Formats</seealso>
	/// <remarks>
	///       For information about compression quality factors, refer to <see cref="T:Leadtools.Topics.CompressionQualityFactors">Compression Quality Factors</see>.
	///       </remarks>
	/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJpegOptions" />.</example>
	// Token: 0x02000253 RID: 595
	public class CodecsJpegSaveOptions
	{
		// Token: 0x06000893 RID: 2195 RVA: 0x0002125C File Offset: 0x0002065C
		internal CodecsJpegSaveOptions(CodecsOptions owner)
		{
			this._owner = owner;
		}

		// Token: 0x06000894 RID: 2196 RVA: 0x0001BD48 File Offset: 0x0001B148
		private CodecsJpegSaveOptions()
		{
		}

		// Token: 0x06000895 RID: 2197 RVA: 0x00021278 File Offset: 0x00020678
		internal unsafe void WriteXml(Dictionary<string, string> dic)
		{
			CodecsOptionsSerializer.WriteOption(dic, "Jpeg.Save.QualityFactor", this._owner.JpegQualityFactor);
			CodecsOptionsSerializer.WriteOption(dic, "Jpeg.Save.CmpQualityFactorPredefined", this._owner.CmpQualityFactor);
			int num = ((*(int*)(this._owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) & 512) == 512) ? 1 : 0;
			CodecsOptionsSerializer.WriteOption(dic, "Jpeg.Save.YccStamp", (byte)num != 0);
			int num2 = ((*(int*)(this._owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) & 4096) == 4096) ? 1 : 0;
			CodecsOptionsSerializer.WriteOption(dic, "Jpeg.Save.JpegStamp", (byte)num2 != 0);
			int num3 = ((*(int*)(this._owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) & 128) == 128) ? 1 : 0;
			CodecsOptionsSerializer.WriteOption(dic, "Jpeg.Save.SaveWithStamp", (byte)num3 != 0);
			int num4 = ((*(int*)(this._owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) & 256) == 256) ? 1 : 0;
			CodecsOptionsSerializer.WriteOption(dic, "Jpeg.Save.FixedPaletteStamp", (byte)num4 != 0);
			int num5 = ((*(int*)(this._owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) & 524288) == 524288) ? 1 : 0;
			CodecsOptionsSerializer.WriteOption(dic, "Jpeg.Save.SaveWithoutTimestamp", (byte)num5 != 0);
			CodecsOptionsSerializer.WriteOption(dic, "Jpeg.Save.StampWidth", *(int*)(this._owner.SaveFileOption + 1064L / (long)sizeof(_SAVEFILEOPTION)));
			CodecsOptionsSerializer.WriteOption(dic, "Jpeg.Save.StampHeight", *(int*)(this._owner.SaveFileOption + 1068L / (long)sizeof(_SAVEFILEOPTION)));
			CodecsOptionsSerializer.WriteOption(dic, "Jpeg.Save.StampBitsPerPixel", *(int*)(this._owner.SaveFileOption + 1072L / (long)sizeof(_SAVEFILEOPTION)));
			int num6 = ((*(int*)(this._owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) & 8192) == 8192) ? 1 : 0;
			CodecsOptionsSerializer.WriteOption(dic, "Jpeg.Save.DisableMmx", (byte)num6 != 0);
			int num7 = ((*(int*)(this._owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) & 16384) == 16384) ? 1 : 0;
			CodecsOptionsSerializer.WriteOption(dic, "Jpeg.Save.SaveOldJtif", (byte)num7 != 0);
			int num8 = ((*(int*)(this._owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) & 65536) == 65536) ? 1 : 0;
			CodecsOptionsSerializer.WriteOption(dic, "Jpeg.Save.DisableP3", (byte)num8 != 0);
			CodecsOptionsSerializer.WriteOption(dic, "Jpeg.Save.Passes", *(int*)(this._owner.SaveFileOption + 16L / (long)sizeof(_SAVEFILEOPTION)));
		}

		// Token: 0x06000896 RID: 2198 RVA: 0x000214AC File Offset: 0x000208AC
		internal unsafe void ReadXml(Dictionary<string, string> dic)
		{
			int jpegQualityFactor = this._owner.JpegQualityFactor;
			int jpegQualityFactor2 = CodecsOptionsSerializer.ReadOption(dic, "Jpeg.Save.QualityFactor", jpegQualityFactor);
			this._owner.JpegQualityFactor = jpegQualityFactor2;
			CodecsCmpQualityFactorPredefined cmpQualityFactor = (CodecsCmpQualityFactorPredefined)this._owner.CmpQualityFactor;
			CodecsCmpQualityFactorPredefined cmpQualityFactor2 = (CodecsCmpQualityFactorPredefined)CodecsOptionsSerializer.ReadOption(dic, "Jpeg.Save.CmpQualityFactorPredefined", (int)cmpQualityFactor);
			this._owner.CmpQualityFactor = (int)cmpQualityFactor2;
			int num = ((*(int*)(this._owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) & 512) == 512) ? 1 : 0;
			bool flag = CodecsOptionsSerializer.ReadOption(dic, "Jpeg.Save.YccStamp", (byte)num != 0);
			CodecsOptions owner = this._owner;
			uint num2 = (uint)(*(int*)(owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)));
			if (flag)
			{
				num2 |= 512U;
			}
			else
			{
				num2 &= 4294966783U;
			}
			*(int*)(owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) = (int)num2;
			int num3 = ((*(int*)(this._owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) & 4096) == 4096) ? 1 : 0;
			bool flag2 = CodecsOptionsSerializer.ReadOption(dic, "Jpeg.Save.JpegStamp", (byte)num3 != 0);
			CodecsOptions owner2 = this._owner;
			uint num4 = (uint)(*(int*)(owner2.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)));
			if (flag2)
			{
				num4 |= 4096U;
			}
			else
			{
				num4 &= 4294963199U;
			}
			*(int*)(owner2.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) = (int)num4;
			int num5 = ((*(int*)(this._owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) & 128) == 128) ? 1 : 0;
			bool flag3 = CodecsOptionsSerializer.ReadOption(dic, "Jpeg.Save.SaveWithStamp", (byte)num5 != 0);
			CodecsOptions owner3 = this._owner;
			uint num6 = (uint)(*(int*)(owner3.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)));
			if (flag3)
			{
				num6 |= 128U;
			}
			else
			{
				num6 &= 4294967167U;
			}
			*(int*)(owner3.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) = (int)num6;
			int num7 = ((*(int*)(this._owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) & 256) == 256) ? 1 : 0;
			bool flag4 = CodecsOptionsSerializer.ReadOption(dic, "Jpeg.Save.FixedPaletteStamp", (byte)num7 != 0);
			CodecsOptions owner4 = this._owner;
			uint num8 = (uint)(*(int*)(owner4.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)));
			if (flag4)
			{
				num8 |= 256U;
			}
			else
			{
				num8 &= 4294967039U;
			}
			*(int*)(owner4.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) = (int)num8;
			int num9 = ((*(int*)(this._owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) & 524288) == 524288) ? 1 : 0;
			bool flag5 = CodecsOptionsSerializer.ReadOption(dic, "Jpeg.Save.SaveWithoutTimestamp", (byte)num9 != 0);
			CodecsOptions owner5 = this._owner;
			uint num10 = (uint)(*(int*)(owner5.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)));
			if (flag5)
			{
				num10 |= 524288U;
			}
			else
			{
				num10 &= 4294443007U;
			}
			*(int*)(owner5.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) = (int)num10;
			int defaultValue = *(int*)(this._owner.SaveFileOption + 1064L / (long)sizeof(_SAVEFILEOPTION));
			int num11 = CodecsOptionsSerializer.ReadOption(dic, "Jpeg.Save.StampWidth", defaultValue);
			*(int*)(this._owner.SaveFileOption + 1064L / (long)sizeof(_SAVEFILEOPTION)) = num11;
			int defaultValue2 = *(int*)(this._owner.SaveFileOption + 1068L / (long)sizeof(_SAVEFILEOPTION));
			int num12 = CodecsOptionsSerializer.ReadOption(dic, "Jpeg.Save.StampHeight", defaultValue2);
			*(int*)(this._owner.SaveFileOption + 1068L / (long)sizeof(_SAVEFILEOPTION)) = num12;
			int defaultValue3 = *(int*)(this._owner.SaveFileOption + 1072L / (long)sizeof(_SAVEFILEOPTION));
			int num13 = CodecsOptionsSerializer.ReadOption(dic, "Jpeg.Save.StampBitsPerPixel", defaultValue3);
			*(int*)(this._owner.SaveFileOption + 1072L / (long)sizeof(_SAVEFILEOPTION)) = num13;
			int num14 = ((*(int*)(this._owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) & 8192) == 8192) ? 1 : 0;
			bool flag6 = CodecsOptionsSerializer.ReadOption(dic, "Jpeg.Save.DisableMmx", (byte)num14 != 0);
			CodecsOptions owner6 = this._owner;
			uint num15 = (uint)(*(int*)(owner6.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)));
			if (flag6)
			{
				num15 |= 8192U;
			}
			else
			{
				num15 &= 4294959103U;
			}
			*(int*)(owner6.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) = (int)num15;
			int num16 = ((*(int*)(this._owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) & 16384) == 16384) ? 1 : 0;
			this.SaveOldJtif = CodecsOptionsSerializer.ReadOption(dic, "Jpeg.Save.SaveOldJtif", (byte)num16 != 0);
			int num17 = ((*(int*)(this._owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) & 65536) == 65536) ? 1 : 0;
			this.DisableP3 = CodecsOptionsSerializer.ReadOption(dic, "Jpeg.Save.DisableP3", (byte)num17 != 0);
			int defaultValue4 = *(int*)(this._owner.SaveFileOption + 16L / (long)sizeof(_SAVEFILEOPTION));
			int num18 = CodecsOptionsSerializer.ReadOption(dic, "Jpeg.Save.Passes", defaultValue4);
			*(int*)(this._owner.SaveFileOption + 16L / (long)sizeof(_SAVEFILEOPTION)) = num18;
		}

		/// <summary>Gets and sets the Quality Factor (QFactor) to use when saving JPEG, LEAD CMP and other compressed images that support Quality Factor. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>
		///       The Quality Factor to use when saving JPEG and LEAD CMP compressed images.
		///       </value>
		/// <remarks>
		///   <para>You can set a value from 2 to 255, where 2 is the highest quality and 255 is the most compression.</para>
		///   <para>You can also use a factor of 0 to produce lossless JPEG files.</para>
		///   <para>For information on formats that support quality factor, refer to <see cref="T:Leadtools.Topics.CompressionQualityFactors">Compression Quality Factors</see>.</para>
		/// </remarks>
		/// <seealso cref="T:L.Topics.CompressionUsingLEADandJPEGFormats">Compression Using LEAD and JPEG Formats</seealso>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJpegOptions" />.</example>
		// Token: 0x1700019D RID: 413
		// (get) Token: 0x06000897 RID: 2199 RVA: 0x00018F08 File Offset: 0x00018308
		// (set) Token: 0x06000898 RID: 2200 RVA: 0x00018F20 File Offset: 0x00018320
		public int QualityFactor
		{
			get
			{
				return this._owner.JpegQualityFactor;
			}
			set
			{
				this._owner.JpegQualityFactor = value;
			}
		}

		/// <summary>Gets and sets the pre-defined QFactor value when saving LEAD CMP compressed images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The LEAD CMP pre-defined QFactor.</value>
		/// <remarks>
		///   <para>When saving LEAD CMP compressed images, you can specify a pre-defined QFactor.</para>
		///   <para>If you set this property to
		///       <see cref="T:Leadtools.Codecs.CodecsCmpQualityFactorPredefined">CodecsCmpQualityFactorPredefined.Custom</see>, then you can set a custom
		///       QFactor in <see cref="P:Leadtools.Codecs.CodecsJpegSaveOptions.QualityFactor" />.</para>
		/// </remarks>
		/// <seealso cref="T:L.Topics.CompressionUsingLEADandJPEGFormats">Compression Using LEAD and JPEG Formats</seealso>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJpegOptions" />.</example>
		// Token: 0x1700019C RID: 412
		// (get) Token: 0x06000899 RID: 2201 RVA: 0x00018F3C File Offset: 0x0001833C
		// (set) Token: 0x0600089A RID: 2202 RVA: 0x00018F54 File Offset: 0x00018354
		public CodecsCmpQualityFactorPredefined CmpQualityFactorPredefined
		{
			get
			{
				return (CodecsCmpQualityFactorPredefined)this._owner.CmpQualityFactor;
			}
			set
			{
				this._owner.CmpQualityFactor = (int)value;
			}
		}

		/// <summary>Gets and sets a value indicating the color space to use when saving EXIF stamp images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true to save the stamp as YCC colorspace, false to save with RGB.</value>
		/// <seealso cref="T:L.Topics.CompressionUsingLEADandJPEGFormats">Compression Using LEAD and JPEG Formats</seealso>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJpegOptions" />.</example>
		// Token: 0x1700019B RID: 411
		// (get) Token: 0x0600089B RID: 2203 RVA: 0x00018F70 File Offset: 0x00018370
		// (set) Token: 0x0600089C RID: 2204 RVA: 0x00018FA0 File Offset: 0x000183A0
		public unsafe bool YccStamp
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((*(int*)(this._owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) & 512) == 512) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				CodecsOptions owner = this._owner;
				uint num = (uint)(*(int*)(owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)));
				if (value)
				{
					num |= 512U;
				}
				else
				{
					num &= 4294966783U;
				}
				*(int*)(owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) = (int)num;
			}
		}

		/// <summary>Gets and sets a value indicating the compression to use when saving EXIF stamp images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true to save the stamp as JPEG compressed, false to save uncompressed.</value>
		/// <seealso cref="T:L.Topics.CompressionUsingLEADandJPEGFormats">Compression Using LEAD and JPEG Formats</seealso>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJpegOptions" />.</example>
		// Token: 0x1700019A RID: 410
		// (get) Token: 0x0600089D RID: 2205 RVA: 0x00018FE8 File Offset: 0x000183E8
		// (set) Token: 0x0600089E RID: 2206 RVA: 0x00019018 File Offset: 0x00018418
		public unsafe bool JpegStamp
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((*(int*)(this._owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) & 4096) == 4096) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				CodecsOptions owner = this._owner;
				uint num = (uint)(*(int*)(owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)));
				if (value)
				{
					num |= 4096U;
				}
				else
				{
					num &= 4294963199U;
				}
				*(int*)(owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) = (int)num;
			}
		}

		/// <summary>Enables and disables saving stamp images when saving JPEG and LEAD CMP compressed images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true to save stamp images, false to not save stamp images.</value>
		/// <seealso cref="T:L.Topics.CompressionUsingLEADandJPEGFormats">Compression Using LEAD and JPEG Formats</seealso>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJpegOptions" />.</example>
		// Token: 0x17000199 RID: 409
		// (get) Token: 0x0600089F RID: 2207 RVA: 0x00019060 File Offset: 0x00018460
		// (set) Token: 0x060008A0 RID: 2208 RVA: 0x00019090 File Offset: 0x00018490
		public unsafe bool SaveWithStamp
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((*(int*)(this._owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) & 128) == 128) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				CodecsOptions owner = this._owner;
				uint num = (uint)(*(int*)(owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)));
				if (value)
				{
					num |= 128U;
				}
				else
				{
					num &= 4294967167U;
				}
				*(int*)(owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) = (int)num;
			}
		}

		/// <summary>Gets and sets a value which indicates the type of palette to use when saving stamp images that are 8-bit. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true to use the LEAD Fixed palette, false to use an optimized palette.</value>
		/// <seealso cref="T:L.Topics.CompressionUsingLEADandJPEGFormats">Compression Using LEAD and JPEG Formats</seealso>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJpegOptions" />.</example>
		// Token: 0x17000198 RID: 408
		// (get) Token: 0x060008A1 RID: 2209 RVA: 0x000190D8 File Offset: 0x000184D8
		// (set) Token: 0x060008A2 RID: 2210 RVA: 0x00019108 File Offset: 0x00018508
		public unsafe bool FixedPaletteStamp
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((*(int*)(this._owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) & 256) == 256) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				CodecsOptions owner = this._owner;
				uint num = (uint)(*(int*)(owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)));
				if (value)
				{
					num |= 256U;
				}
				else
				{
					num &= 4294967039U;
				}
				*(int*)(owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) = (int)num;
			}
		}

		/// <summary>Enables or disables saving the image file with a time stamp. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true to save without time stamp, false to save with time stamp.</value>
		/// <seealso cref="T:L.Topics.CompressionUsingLEADandJPEGFormats">Compression Using LEAD and JPEG Formats</seealso>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJpegOptions" />.</example>
		// Token: 0x17000197 RID: 407
		// (get) Token: 0x060008A3 RID: 2211 RVA: 0x00019150 File Offset: 0x00018550
		// (set) Token: 0x060008A4 RID: 2212 RVA: 0x00019180 File Offset: 0x00018580
		public unsafe bool SaveWithoutTimestamp
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((*(int*)(this._owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) & 524288) == 524288) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				CodecsOptions owner = this._owner;
				uint num = (uint)(*(int*)(owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)));
				if (value)
				{
					num |= 524288U;
				}
				else
				{
					num &= 4294443007U;
				}
				*(int*)(owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) = (int)num;
			}
		}

		/// <summary>Gets and sets the width for the stamp image. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The width for the stamp image.</value>
		/// <seealso cref="T:L.Topics.CompressionUsingLEADandJPEGFormats">Compression Using LEAD and JPEG Formats</seealso>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJpegOptions" />.</example>
		// Token: 0x17000196 RID: 406
		// (get) Token: 0x060008A5 RID: 2213 RVA: 0x000191C8 File Offset: 0x000185C8
		// (set) Token: 0x060008A6 RID: 2214 RVA: 0x000191EC File Offset: 0x000185EC
		public unsafe int StampWidth
		{
			get
			{
				return *(int*)(this._owner.SaveFileOption + 1064L / (long)sizeof(_SAVEFILEOPTION));
			}
			set
			{
				*(int*)(this._owner.SaveFileOption + 1064L / (long)sizeof(_SAVEFILEOPTION)) = value;
			}
		}

		/// <summary>Gets and sets the height for the stamp image. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The height for the stamp image.</value>
		/// <seealso cref="T:L.Topics.CompressionUsingLEADandJPEGFormats">Compression Using LEAD and JPEG Formats</seealso>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJpegOptions" />.</example>
		// Token: 0x17000195 RID: 405
		// (get) Token: 0x060008A7 RID: 2215 RVA: 0x00019210 File Offset: 0x00018610
		// (set) Token: 0x060008A8 RID: 2216 RVA: 0x00019234 File Offset: 0x00018634
		public unsafe int StampHeight
		{
			get
			{
				return *(int*)(this._owner.SaveFileOption + 1068L / (long)sizeof(_SAVEFILEOPTION));
			}
			set
			{
				*(int*)(this._owner.SaveFileOption + 1068L / (long)sizeof(_SAVEFILEOPTION)) = value;
			}
		}

		/// <summary>Gets and sets the bit depth for the stamp image. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The bit depth for the stamp image.</value>
		/// <seealso cref="T:L.Topics.CompressionUsingLEADandJPEGFormats">Compression Using LEAD and JPEG Formats</seealso>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJpegOptions" />.</example>
		// Token: 0x17000194 RID: 404
		// (get) Token: 0x060008A9 RID: 2217 RVA: 0x00019258 File Offset: 0x00018658
		// (set) Token: 0x060008AA RID: 2218 RVA: 0x0001927C File Offset: 0x0001867C
		public unsafe int StampBitsPerPixel
		{
			get
			{
				return *(int*)(this._owner.SaveFileOption + 1072L / (long)sizeof(_SAVEFILEOPTION));
			}
			set
			{
				*(int*)(this._owner.SaveFileOption + 1072L / (long)sizeof(_SAVEFILEOPTION)) = value;
			}
		}

		/// <summary>Enables or disables use of MMX optimized instructions when saving JPEG and LEAD CMP images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true to disable MMX, false to enable MMX.</value>
		/// <seealso cref="T:L.Topics.CompressionUsingLEADandJPEGFormats">Compression Using LEAD and JPEG Formats</seealso>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJpegOptions" />.</example>
		// Token: 0x17000193 RID: 403
		// (get) Token: 0x060008AB RID: 2219 RVA: 0x000192A0 File Offset: 0x000186A0
		// (set) Token: 0x060008AC RID: 2220 RVA: 0x000192D0 File Offset: 0x000186D0
		public unsafe bool DisableMmx
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((*(int*)(this._owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) & 8192) == 8192) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				CodecsOptions owner = this._owner;
				uint num = (uint)(*(int*)(owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)));
				if (value)
				{
					num |= 8192U;
				}
				else
				{
					num &= 4294959103U;
				}
				*(int*)(owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) = (int)num;
			}
		}

		/// <summary>Enables or disables saving of old style JTIF files. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true to save old style JTIF, false to save the new format.</value>
		/// <seealso cref="T:L.Topics.CompressionUsingLEADandJPEGFormats">Compression Using LEAD and JPEG Formats</seealso>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJpegOptions" />.</example>
		// Token: 0x17000192 RID: 402
		// (get) Token: 0x060008AD RID: 2221 RVA: 0x00019318 File Offset: 0x00018718
		// (set) Token: 0x060008AE RID: 2222 RVA: 0x00019348 File Offset: 0x00018748
		public unsafe bool SaveOldJtif
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((*(int*)(this._owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) & 16384) == 16384) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				CodecsOptions owner = this._owner;
				uint num = (uint)(*(int*)(owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)));
				if (value)
				{
					num |= 16384U;
				}
				else
				{
					num &= 4294950911U;
				}
				*(int*)(owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) = (int)num;
			}
		}

		/// <summary>Enables or disables use of PIII optimized instructions when saving JPEG and LEAD CMP images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true to disable PIII, false to enable PIII.</value>
		/// <seealso cref="T:L.Topics.CompressionUsingLEADandJPEGFormats">Compression Using LEAD and JPEG Formats</seealso>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJpegOptions" />.</example>
		// Token: 0x17000191 RID: 401
		// (get) Token: 0x060008AF RID: 2223 RVA: 0x00019390 File Offset: 0x00018790
		// (set) Token: 0x060008B0 RID: 2224 RVA: 0x000193C0 File Offset: 0x000187C0
		public unsafe bool DisableP3
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((*(int*)(this._owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) & 65536) == 65536) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				CodecsOptions owner = this._owner;
				uint num = (uint)(*(int*)(owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)));
				if (value)
				{
					num |= 65536U;
				}
				else
				{
					num &= 4294901759U;
				}
				*(int*)(owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) = (int)num;
			}
		}

		/// <summary>Gets and sets the number of passes when saving progressive JPEG and LEAD CMP images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>
		///   <para>The number of passes (scans through the image) when saving a progressive JPEG or LEAD CMP file.</para>
		///   <para>
		///     <list type="table">
		///       <listheader>
		///         <term>Value</term>
		///         <description>Meaning</description>
		///       </listheader>
		///       <item>
		///         <term>Any positive number &gt; 1.</term>
		///         <description>Save the file as a progressive file with the specified number of passes.</description>
		///       </item>
		///       <item>
		///         <term>1</term>
		///         <description>Save a regular file with optimized Huffman tables. 
		///            Use this for smaller file size (at the expense of speed).
		///            </description>
		///       </item>
		///       <item>
		///         <term>0</term>
		///         <description>Save the file as an ordinary JPEG or LEAD CMP file (not a progressive file).</description>
		///       </item>
		///       <item>
		///         <term>Any negative number.</term>
		///         <description>Save the file as a progressive file with the LEADTOOLS default number of passes.</description>
		///       </item>
		///     </list>
		///   </para>
		/// </value>
		/// <seealso cref="T:L.Topics.ControllingProgressiveLoadsAndSaves">Controlling Progressive Loads and Saves</seealso>
		/// <seealso cref="P:Leadtools.Codecs.CodecsLoadOptions.Passes">CodecsLoadOptions.Passes</seealso>
		/// <seealso cref="T:L.Topics.CompressionUsingLEADandJPEGFormats">Compression Using LEAD and JPEG Formats</seealso>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJpegOptions" />.</example>
		// Token: 0x17000190 RID: 400
		// (get) Token: 0x060008B1 RID: 2225 RVA: 0x00019408 File Offset: 0x00018808
		// (set) Token: 0x060008B2 RID: 2226 RVA: 0x00019428 File Offset: 0x00018828
		public unsafe int Passes
		{
			get
			{
				return *(int*)(this._owner.SaveFileOption + 16L / (long)sizeof(_SAVEFILEOPTION));
			}
			set
			{
				*(int*)(this._owner.SaveFileOption + 16L / (long)sizeof(_SAVEFILEOPTION)) = value;
			}
		}

		// Token: 0x0400085D RID: 2141
		private CodecsOptions _owner;
	}
}
