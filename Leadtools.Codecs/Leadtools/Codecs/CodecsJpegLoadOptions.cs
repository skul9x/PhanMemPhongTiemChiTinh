using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Leadtools.Codecs
{
	/// <summary>Provides options specifically for loading JPEG and LEAD CMP images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <seealso cref="T:L.Topics.CompressionUsingLEADandJPEGFormats">Compression Using LEAD and JPEG Formats</seealso>
	/// <noremarks />
	/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJpegOptions" />.</example>
	// Token: 0x02000252 RID: 594
	public class CodecsJpegLoadOptions
	{
		// Token: 0x0600087F RID: 2175 RVA: 0x00021240 File Offset: 0x00020640
		internal CodecsJpegLoadOptions(CodecsOptions owner)
		{
			this._owner = owner;
		}

		// Token: 0x06000880 RID: 2176 RVA: 0x0001BD48 File Offset: 0x0001B148
		private CodecsJpegLoadOptions()
		{
		}

		// Token: 0x06000881 RID: 2177 RVA: 0x00020DB8 File Offset: 0x000201B8
		internal unsafe void WriteXml(Dictionary<string, string> dic)
		{
			int num = ((*(int*)(this._owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)) & 256) == 256) ? 1 : 0;
			CodecsOptionsSerializer.WriteOption(dic, "Jpeg.Load.DisableMmx", (byte)num != 0);
			int num2 = ((*(int*)(this._owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)) & 512) == 512) ? 1 : 0;
			CodecsOptionsSerializer.WriteOption(dic, "Jpeg.Load.DisableP3", (byte)num2 != 0);
			int num3 = ((*(int*)(this._owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)) & 2048) == 2048) ? 1 : 0;
			CodecsOptionsSerializer.WriteOption(dic, "Jpeg.Load.ForceCieLab", (byte)num3 != 0);
			int num4 = ((*(int*)(this._owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)) & 4096) == 4096) ? 1 : 0;
			CodecsOptionsSerializer.WriteOption(dic, "Jpeg.Load.UseBadJpegPredictor", (byte)num4 != 0);
			int num5 = ((*(int*)(this._owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)) & 16384) == 16384) ? 1 : 0;
			CodecsOptionsSerializer.WriteOption(dic, "Jpeg.Load.ForceRgbFile", (byte)num5 != 0);
			int num6 = ((*(int*)(this._owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)) & 4194304) == 4194304) ? 1 : 0;
			CodecsOptionsSerializer.WriteOption(dic, "Jpeg.Load.UseFastConversion", (byte)num6 != 0);
			int num7 = ((*(int*)(this._owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)) & 67108864) == 67108864) ? 1 : 0;
			CodecsOptionsSerializer.WriteOption(dic, "Jpeg.Load.IgnoreAdobeColorTransform", (byte)num7 != 0);
		}

		// Token: 0x06000882 RID: 2178 RVA: 0x00020F10 File Offset: 0x00020310
		internal unsafe void ReadXml(Dictionary<string, string> dic)
		{
			int num = ((*(int*)(this._owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)) & 256) == 256) ? 1 : 0;
			bool flag = CodecsOptionsSerializer.ReadOption(dic, "Jpeg.Load.DisableMmx", (byte)num != 0);
			CodecsOptions owner = this._owner;
			uint num2 = (uint)(*(int*)(owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)));
			if (flag)
			{
				num2 |= 256U;
			}
			else
			{
				num2 &= 4294967039U;
			}
			*(int*)(owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)) = (int)num2;
			int num3 = ((*(int*)(this._owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)) & 512) == 512) ? 1 : 0;
			bool flag2 = CodecsOptionsSerializer.ReadOption(dic, "Jpeg.Load.DisableP3", (byte)num3 != 0);
			CodecsOptions owner2 = this._owner;
			uint num4 = (uint)(*(int*)(owner2.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)));
			if (flag2)
			{
				num4 |= 512U;
			}
			else
			{
				num4 &= 4294966783U;
			}
			*(int*)(owner2.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)) = (int)num4;
			int num5 = ((*(int*)(this._owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)) & 2048) == 2048) ? 1 : 0;
			bool flag3 = CodecsOptionsSerializer.ReadOption(dic, "Jpeg.Load.ForceCieLab", (byte)num5 != 0);
			CodecsOptions owner3 = this._owner;
			uint num6 = (uint)(*(int*)(owner3.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)));
			if (flag3)
			{
				num6 |= 2048U;
			}
			else
			{
				num6 &= 4294965247U;
			}
			*(int*)(owner3.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)) = (int)num6;
			int num7 = ((*(int*)(this._owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)) & 4096) == 4096) ? 1 : 0;
			bool flag4 = CodecsOptionsSerializer.ReadOption(dic, "Jpeg.Load.UseBadJpegPredictor", (byte)num7 != 0);
			CodecsOptions owner4 = this._owner;
			uint num8 = (uint)(*(int*)(owner4.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)));
			if (flag4)
			{
				num8 |= 4096U;
			}
			else
			{
				num8 &= 4294963199U;
			}
			*(int*)(owner4.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)) = (int)num8;
			int num9 = ((*(int*)(this._owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)) & 16384) == 16384) ? 1 : 0;
			bool flag5 = CodecsOptionsSerializer.ReadOption(dic, "Jpeg.Load.ForceRgbFile", (byte)num9 != 0);
			CodecsOptions owner5 = this._owner;
			uint num10 = (uint)(*(int*)(owner5.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)));
			if (flag5)
			{
				num10 |= 16384U;
			}
			else
			{
				num10 &= 4294950911U;
			}
			*(int*)(owner5.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)) = (int)num10;
			int num11 = ((*(int*)(this._owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)) & 4194304) == 4194304) ? 1 : 0;
			bool flag6 = CodecsOptionsSerializer.ReadOption(dic, "Jpeg.Load.UseFastConversion", (byte)num11 != 0);
			CodecsOptions owner6 = this._owner;
			uint num12 = (uint)(*(int*)(owner6.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)));
			if (flag6)
			{
				num12 |= 4194304U;
			}
			else
			{
				num12 &= 4290772991U;
			}
			*(int*)(owner6.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)) = (int)num12;
			int num13 = ((*(int*)(this._owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)) & 67108864) == 67108864) ? 1 : 0;
			bool flag7 = CodecsOptionsSerializer.ReadOption(dic, "Jpeg.Load.IgnoreAdobeColorTransform", (byte)num13 != 0);
			CodecsOptions owner7 = this._owner;
			uint num14 = (uint)(*(int*)(owner7.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)));
			if (flag7)
			{
				num14 |= 67108864U;
			}
			else
			{
				num14 &= 4227858431U;
			}
			*(int*)(owner7.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)) = (int)num14;
		}

		/// <summary>Enables or disables use of MMX optimized instructions when loading JPEG and LEAD CMP images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true to disable MMX, false to enable it.</value>
		/// <seealso cref="T:L.Topics.CompressionUsingLEADandJPEGFormats">Compression Using LEAD and JPEG Formats</seealso>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJpegOptions" />.</example>
		// Token: 0x1700018F RID: 399
		// (get) Token: 0x06000883 RID: 2179 RVA: 0x00018B58 File Offset: 0x00017F58
		// (set) Token: 0x06000884 RID: 2180 RVA: 0x00018B88 File Offset: 0x00017F88
		public unsafe bool DisableMmx
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((*(int*)(this._owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)) & 256) == 256) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				CodecsOptions owner = this._owner;
				uint num = (uint)(*(int*)(owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)));
				if (value)
				{
					num |= 256U;
				}
				else
				{
					num &= 4294967039U;
				}
				*(int*)(owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)) = (int)num;
			}
		}

		/// <summary>Enables or disables use of PIII optimized instructions when loading JPEG and LEAD CMP images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true to disable PIII, false to enable it.</value>
		/// <seealso cref="T:L.Topics.CompressionUsingLEADandJPEGFormats">Compression Using LEAD and JPEG Formats</seealso>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJpegOptions" />.</example>
		// Token: 0x1700018E RID: 398
		// (get) Token: 0x06000885 RID: 2181 RVA: 0x00018BD0 File Offset: 0x00017FD0
		// (set) Token: 0x06000886 RID: 2182 RVA: 0x00018C00 File Offset: 0x00018000
		public unsafe bool DisableP3
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((*(int*)(this._owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)) & 512) == 512) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				CodecsOptions owner = this._owner;
				uint num = (uint)(*(int*)(owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)));
				if (value)
				{
					num |= 512U;
				}
				else
				{
					num &= 4294966783U;
				}
				*(int*)(owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)) = (int)num;
			}
		}

		/// <summary>Forces the load process to expect CIELAB colorspace data in the file. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true to force the load process to expect CIELAB colorspace data in the file.</value>
		/// <seealso cref="T:L.Topics.CompressionUsingLEADandJPEGFormats">Compression Using LEAD and JPEG Formats</seealso>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJpegOptions" />.</example>
		// Token: 0x1700018D RID: 397
		// (get) Token: 0x06000887 RID: 2183 RVA: 0x00018C48 File Offset: 0x00018048
		// (set) Token: 0x06000888 RID: 2184 RVA: 0x00018C78 File Offset: 0x00018078
		public unsafe bool ForceCieLab
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((*(int*)(this._owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)) & 2048) == 2048) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				CodecsOptions owner = this._owner;
				uint num = (uint)(*(int*)(owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)));
				if (value)
				{
					num |= 2048U;
				}
				else
				{
					num &= 4294965247U;
				}
				*(int*)(owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)) = (int)num;
			}
		}

		/// <summary>Forces the loading of lossless JPEG files that contain incorrect predictors. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true to force the loading of lossless JPEG files that contain incorrect predictors.</value>
		/// <seealso cref="T:L.Topics.CompressionUsingLEADandJPEGFormats">Compression Using LEAD and JPEG Formats</seealso>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJpegOptions" />.</example>
		// Token: 0x1700018C RID: 396
		// (get) Token: 0x06000889 RID: 2185 RVA: 0x00018CC0 File Offset: 0x000180C0
		// (set) Token: 0x0600088A RID: 2186 RVA: 0x00018CF0 File Offset: 0x000180F0
		public unsafe bool UseBadJpegPredictor
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((*(int*)(this._owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)) & 4096) == 4096) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				CodecsOptions owner = this._owner;
				uint num = (uint)(*(int*)(owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)));
				if (value)
				{
					num |= 4096U;
				}
				else
				{
					num &= 4294963199U;
				}
				*(int*)(owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)) = (int)num;
			}
		}

		/// <summary>Forces the load process to expect RGB colorspace data in the file. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true to force the load process to expect RGB colorspace data in the file.</value>
		/// <seealso cref="T:L.Topics.CompressionUsingLEADandJPEGFormats">Compression Using LEAD and JPEG Formats</seealso>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJpegOptions" />.</example>
		// Token: 0x1700018B RID: 395
		// (get) Token: 0x0600088B RID: 2187 RVA: 0x00018D38 File Offset: 0x00018138
		// (set) Token: 0x0600088C RID: 2188 RVA: 0x00018D68 File Offset: 0x00018168
		public unsafe bool ForceRgbFile
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((*(int*)(this._owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)) & 16384) == 16384) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				CodecsOptions owner = this._owner;
				uint num = (uint)(*(int*)(owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)));
				if (value)
				{
					num |= 16384U;
				}
				else
				{
					num &= 4294950911U;
				}
				*(int*)(owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)) = (int)num;
			}
		}

		/// <summary>Enables or disables use of the fast color conversions when loading CMYK or CIELab files. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true to enable fast color conversion, false to disable it.</value>
		/// <remarks>
		///       Setting this property to true will greatly speed up the loading of CMYK and CIELab files,
		///       but it will reduce the image quality.
		///       </remarks>
		/// <seealso cref="T:L.Topics.CompressionUsingLEADandJPEGFormats">Compression Using LEAD and JPEG Formats</seealso>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJpegOptions" />.</example>
		// Token: 0x1700018A RID: 394
		// (get) Token: 0x0600088D RID: 2189 RVA: 0x00018DB0 File Offset: 0x000181B0
		// (set) Token: 0x0600088E RID: 2190 RVA: 0x00018DE0 File Offset: 0x000181E0
		public unsafe bool UseFastConversion
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((*(int*)(this._owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)) & 4194304) == 4194304) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				CodecsOptions owner = this._owner;
				uint num = (uint)(*(int*)(owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)));
				if (value)
				{
					num |= 4194304U;
				}
				else
				{
					num &= 4290772991U;
				}
				*(int*)(owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)) = (int)num;
			}
		}

		/// <summary>Ignore the Adobe marker containing color transformations. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true to ignore the Adobe marker, false to use it.</value>
		/// <remarks>
		///       Set this property to True load corrupt files with wrong APPE marker which have incorrect colors.
		///       </remarks>
		/// <seealso cref="T:L.Topics.CompressionUsingLEADandJPEGFormats">Compression Using LEAD and JPEG Formats</seealso>
		/// <seealso cref="P:Leadtools.Codecs.CodecsLoadOptions.LoadCorrupted" />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJpegOptions" />.</example>
		// Token: 0x17000189 RID: 393
		// (get) Token: 0x0600088F RID: 2191 RVA: 0x00018E28 File Offset: 0x00018228
		// (set) Token: 0x06000890 RID: 2192 RVA: 0x00018E58 File Offset: 0x00018258
		public unsafe bool IgnoreAdobeColorTransform
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((*(int*)(this._owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)) & 67108864) == 67108864) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				CodecsOptions owner = this._owner;
				uint num = (uint)(*(int*)(owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)));
				if (value)
				{
					num |= 67108864U;
				}
				else
				{
					num &= 4227858431U;
				}
				*(int*)(owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)) = (int)num;
			}
		}

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x06000891 RID: 2193 RVA: 0x00018EA0 File Offset: 0x000182A0
		// (set) Token: 0x06000892 RID: 2194 RVA: 0x00018EC8 File Offset: 0x000182C8
		public unsafe bool Multithreaded
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((*(int*)(this._owner.LoadFileOption + 56L / (long)sizeof(_LOADFILEOPTION)) & 1) == 1) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				CodecsOptions owner = this._owner;
				uint num = (uint)(*(int*)(owner.LoadFileOption + 56L / (long)sizeof(_LOADFILEOPTION)));
				if (value)
				{
					num |= 1U;
				}
				else
				{
					num &= 4294967294U;
				}
				*(int*)(owner.LoadFileOption + 56L / (long)sizeof(_LOADFILEOPTION)) = (int)num;
			}
		}

		// Token: 0x0400085C RID: 2140
		private CodecsOptions _owner;
	}
}
