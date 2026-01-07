using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Leadtools.Codecs
{
	/// <summary>Provides options specifically for loading TIFF images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <noremarks />
	/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsTiffOptions" />.</example>
	// Token: 0x02000268 RID: 616
	public class CodecsTiffLoadOptions
	{
		// Token: 0x0600098B RID: 2443 RVA: 0x00024AF0 File Offset: 0x00023EF0
		internal CodecsTiffLoadOptions(CodecsOptions owner)
		{
			this._owner = owner;
		}

		// Token: 0x0600098C RID: 2444 RVA: 0x0001BD48 File Offset: 0x0001B148
		private CodecsTiffLoadOptions()
		{
		}

		// Token: 0x0600098D RID: 2445 RVA: 0x00024770 File Offset: 0x00023B70
		internal unsafe void WriteXml(Dictionary<string, string> dic)
		{
			CodecsOptionsSerializer.WriteOption(dic, "Tiff.Load.ImageFileDirectoryOffset", *(long*)(this._owner.LoadFileOption + 28L / (long)sizeof(_LOADFILEOPTION)));
			int num = ((*(int*)(this._owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)) & 1024) == 1024) ? 1 : 0;
			CodecsOptionsSerializer.WriteOption(dic, "Tiff.Load.UseImageFileDirectoryOffset", (byte)num != 0);
			int num2 = ((*(int*)(this._owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)) & 2097152) == 2097152) ? 1 : 0;
			CodecsOptionsSerializer.WriteOption(dic, "Tiff.Load.IgnoreViewPerspective", (byte)num2 != 0);
			int num3 = ((*(int*)(this._owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)) & 64) == 64) ? 1 : 0;
			CodecsOptionsSerializer.WriteOption(dic, "Tiff.Load.IgnorePhotometricInterpretation", (byte)num3 != 0);
			int num4 = ((*(int*)(this._owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)) & 4194304) == 4194304) ? 1 : 0;
			CodecsOptionsSerializer.WriteOption(dic, "Tiff.Load.UseFastConversion", (byte)num4 != 0);
			int num5 = ((*(int*)(this._owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)) & 67108864) == 67108864) ? 1 : 0;
			CodecsOptionsSerializer.WriteOption(dic, "Tiff.Load.IgnoreAdobeColorTransform", (byte)num5 != 0);
		}

		// Token: 0x0600098E RID: 2446 RVA: 0x00024880 File Offset: 0x00023C80
		internal unsafe void ReadXml(Dictionary<string, string> dic)
		{
			long defaultValue = *(long*)(this._owner.LoadFileOption + 28L / (long)sizeof(_LOADFILEOPTION));
			long num = CodecsOptionsSerializer.ReadOption(dic, "Tiff.Load.ImageFileDirectoryOffset", defaultValue);
			*(long*)(this._owner.LoadFileOption + 28L / (long)sizeof(_LOADFILEOPTION)) = num;
			int num2 = ((*(int*)(this._owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)) & 1024) == 1024) ? 1 : 0;
			bool flag = CodecsOptionsSerializer.ReadOption(dic, "Tiff.Load.UseImageFileDirectoryOffset", (byte)num2 != 0);
			CodecsOptions owner = this._owner;
			uint num3 = (uint)(*(int*)(owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)));
			if (flag)
			{
				num3 |= 1024U;
			}
			else
			{
				num3 &= 4294966271U;
			}
			*(int*)(owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)) = (int)num3;
			int num4 = ((*(int*)(this._owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)) & 2097152) == 2097152) ? 1 : 0;
			bool flag2 = CodecsOptionsSerializer.ReadOption(dic, "Tiff.Load.IgnoreViewPerspective", (byte)num4 != 0);
			CodecsOptions owner2 = this._owner;
			uint num5 = (uint)(*(int*)(owner2.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)));
			if (flag2)
			{
				num5 |= 2097152U;
			}
			else
			{
				num5 &= 4292870143U;
			}
			*(int*)(owner2.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)) = (int)num5;
			int num6 = ((*(int*)(this._owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)) & 64) == 64) ? 1 : 0;
			bool flag3 = CodecsOptionsSerializer.ReadOption(dic, "Tiff.Load.IgnorePhotometricInterpretation", (byte)num6 != 0);
			CodecsOptions owner3 = this._owner;
			uint num7 = (uint)(*(int*)(owner3.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)));
			if (flag3)
			{
				num7 |= 64U;
			}
			else
			{
				num7 &= 4294967231U;
			}
			*(int*)(owner3.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)) = (int)num7;
			int num8 = ((*(int*)(this._owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)) & 4194304) == 4194304) ? 1 : 0;
			bool flag4 = CodecsOptionsSerializer.ReadOption(dic, "Tiff.Load.UseFastConversion", (byte)num8 != 0);
			CodecsOptions owner4 = this._owner;
			uint num9 = (uint)(*(int*)(owner4.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)));
			if (flag4)
			{
				num9 |= 4194304U;
			}
			else
			{
				num9 &= 4290772991U;
			}
			*(int*)(owner4.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)) = (int)num9;
			int num10 = ((*(int*)(this._owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)) & 67108864) == 67108864) ? 1 : 0;
			bool flag5 = CodecsOptionsSerializer.ReadOption(dic, "Tiff.Load.IgnoreAdobeColorTransform", (byte)num10 != 0);
			CodecsOptions owner5 = this._owner;
			uint num11 = (uint)(*(int*)(owner5.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)));
			if (flag5)
			{
				num11 |= 67108864U;
			}
			else
			{
				num11 &= 4227858431U;
			}
			*(int*)(owner5.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)) = (int)num11;
		}

		/// <summary>Gets or sets the offset within a TIFF file where a page starts. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The offset within a TIFF file where the page starts.</value>
		/// <remarks>
		///   <para>This serves as a reference page for loading pages from a large TIFF file.</para>
		///   <para>The value of the <see cref="P:Leadtools.Codecs.CodecsTiffLoadOptions.UseImageFileDirectoryOffset" /> must be set to true in order for the toolkit to use
		///       the <see cref="P:Leadtools.Codecs.CodecsTiffLoadOptions.ImageFileDirectoryOffset" /> value when loading TIFF images.</para>
		///   <p>Some restrictions apply to this function if you use an IFD to indicate to which page to write a comment, tag, metadata, or GeoKey. 
		///       See the <see cref="T:L.Topics.LoadingAndSavingLargeTIFFFiles">Loading And Saving Large TIFF Files</see> topic for more information.</p>
		/// </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsTiffOptions" />.</example>
		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x0600098F RID: 2447 RVA: 0x0001AEE4 File Offset: 0x0001A2E4
		// (set) Token: 0x06000990 RID: 2448 RVA: 0x0001AF04 File Offset: 0x0001A304
		public unsafe long ImageFileDirectoryOffset
		{
			get
			{
				return *(long*)(this._owner.LoadFileOption + 28L / (long)sizeof(_LOADFILEOPTION));
			}
			set
			{
				*(long*)(this._owner.LoadFileOption + 28L / (long)sizeof(_LOADFILEOPTION)) = value;
			}
		}

		/// <summary>Enables or disables using the IFD offset. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true to use the <see cref="P:Leadtools.Codecs.CodecsTiffLoadOptions.ImageFileDirectoryOffset" /> when loading TIFF images.</value>
		/// <remarks>
		///   <p>Some restrictions apply to this function if you use an IFD to indicate to which page to write a comment, tag, metadata, or GeoKey. 
		///       See the <see cref="T:L.Topics.LoadingAndSavingLargeTIFFFiles">Loading And Saving Large TIFF Files</see> topic for more information.</p>
		/// </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsTiffOptions" />.</example>
		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x06000991 RID: 2449 RVA: 0x0001AF28 File Offset: 0x0001A328
		// (set) Token: 0x06000992 RID: 2450 RVA: 0x0001AF58 File Offset: 0x0001A358
		public unsafe bool UseImageFileDirectoryOffset
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((*(int*)(this._owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)) & 1024) == 1024) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				CodecsOptions owner = this._owner;
				uint num = (uint)(*(int*)(owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)));
				if (value)
				{
					num |= 1024U;
				}
				else
				{
					num &= 4294966271U;
				}
				*(int*)(owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)) = (int)num;
			}
		}

		/// <summary>Indicates whether or not to ignore the view perspective stored in the file. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true to load the file as <see cref="T:Leadtools.RasterViewPerspective">RasterViewPerspective.TopLeft</see>.</value>
		/// <remarks>
		///       If you are loading a TIFF or Exif file that looks rotated or flipped, try setting this property before loading the file.
		///       </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsTiffOptions" />.</example>
		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x06000993 RID: 2451 RVA: 0x0001AFA0 File Offset: 0x0001A3A0
		// (set) Token: 0x06000994 RID: 2452 RVA: 0x0001AFD0 File Offset: 0x0001A3D0
		public unsafe bool IgnoreViewPerspective
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((*(int*)(this._owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)) & 2097152) == 2097152) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				CodecsOptions owner = this._owner;
				uint num = (uint)(*(int*)(owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)));
				if (value)
				{
					num |= 2097152U;
				}
				else
				{
					num &= 4292870143U;
				}
				*(int*)(owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)) = (int)num;
			}
		}

		/// <summary>Enables or disables loading Flash-Pix files without the color transforms. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true to ignore the color transforms.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsTiffOptions" />.</example>
		// Token: 0x170001EF RID: 495
		// (get) Token: 0x06000995 RID: 2453 RVA: 0x0001B018 File Offset: 0x0001A418
		// (set) Token: 0x06000996 RID: 2454 RVA: 0x0001B040 File Offset: 0x0001A440
		public unsafe bool IgnorePhotometricInterpretation
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((*(int*)(this._owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)) & 64) == 64) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				CodecsOptions owner = this._owner;
				uint num = (uint)(*(int*)(owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)));
				if (value)
				{
					num |= 64U;
				}
				else
				{
					num &= 4294967231U;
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
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsTiffOptions" />.</example>
		// Token: 0x170001EE RID: 494
		// (get) Token: 0x06000997 RID: 2455 RVA: 0x0001B084 File Offset: 0x0001A484
		// (set) Token: 0x06000998 RID: 2456 RVA: 0x0001B0B4 File Offset: 0x0001A4B4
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
		// Token: 0x170001ED RID: 493
		// (get) Token: 0x06000999 RID: 2457 RVA: 0x0001B0FC File Offset: 0x0001A4FC
		// (set) Token: 0x0600099A RID: 2458 RVA: 0x0001B12C File Offset: 0x0001A52C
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

		// Token: 0x0400087E RID: 2174
		private CodecsOptions _owner;
	}
}
