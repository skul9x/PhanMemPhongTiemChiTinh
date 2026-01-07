using System;
using System.Runtime.InteropServices;
using Leadtools.ImageProcessing;

namespace Leadtools.Codecs
{
	/// <summary>Options used when loading a thumbnail from an image file. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <remarks>
	///       This structure is used with the <see cref="M:Leadtools.Codecs.RasterCodecs.ReadThumbnail(System.String,Leadtools.Codecs.CodecsThumbnailOptions,System.Int32)">RasterCodecs.ReadThumbnail</see> method to set the
	///       options used when loading a thumbnail from an image file.
	///       </remarks>
	/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.ReadThumbnail(System.String,Leadtools.Codecs.CodecsThumbnailOptions,System.Int32)">RasterCodecs.ReadThumbnail</see>.</example>
	// Token: 0x02000214 RID: 532
	public struct CodecsThumbnailOptions
	{
		// Token: 0x060005F1 RID: 1521 RVA: 0x000161E4 File Offset: 0x000155E4
		internal CodecsThumbnailOptions(IntPtr value)
		{
			this.FromUnmanaged(value);
		}

		// Token: 0x060005F2 RID: 1522 RVA: 0x00016184 File Offset: 0x00015584
		private CodecsThumbnailOptions(int dummy)
		{
			this._nWidth = 80;
			this._nHeight = 80;
			this._nBits = 24;
			this._bMaintainAspect = 1;
			this._bForceSize = 0;
			this._crBackColor = 0U;
			this._bLoadStamp = 1;
			this._bResample = 0;
			this._order = RasterByteOrder.Bgr;
			this._ditheringMethod = RasterDitheringMethod.None;
			this._paletteFlags = ColorResolutionCommandPaletteFlags.None;
		}

		/// <summary>Gets the default settings for <see cref="T:Leadtools.Codecs.CodecsThumbnailOptions" />. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>
		///       The default settings for <see cref="T:Leadtools.Codecs.CodecsThumbnailOptions" />.
		///       </value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.ReadThumbnail(System.String,Leadtools.Codecs.CodecsThumbnailOptions,System.Int32)">RasterCodecs.ReadThumbnail</see>.</example>
		// Token: 0x1700012E RID: 302
		// (get) Token: 0x060005F3 RID: 1523 RVA: 0x00006C6C File Offset: 0x0000606C
		public static CodecsThumbnailOptions Default
		{
			get
			{
				CodecsThumbnailOptions result = new CodecsThumbnailOptions(0);
				return result;
			}
		}

		// Token: 0x060005F4 RID: 1524 RVA: 0x000161F8 File Offset: 0x000155F8
		internal unsafe void FromUnmanaged(IntPtr value)
		{
			_THUMBOPTIONS* ptr = (_THUMBOPTIONS*)value.ToPointer();
			this._nWidth = *(int*)(ptr + 4L / (long)sizeof(_THUMBOPTIONS));
			this._nHeight = *(int*)(ptr + 8L / (long)sizeof(_THUMBOPTIONS));
			this._nBits = *(int*)(ptr + 12L / (long)sizeof(_THUMBOPTIONS));
			this._bMaintainAspect = *(int*)(ptr + 20L / (long)sizeof(_THUMBOPTIONS));
			this._bForceSize = *(int*)(ptr + 24L / (long)sizeof(_THUMBOPTIONS));
			this._crBackColor = (uint)(*(int*)(ptr + 28L / (long)sizeof(_THUMBOPTIONS)));
			this._bLoadStamp = *(int*)(ptr + 32L / (long)sizeof(_THUMBOPTIONS));
			this._bResample = *(int*)(ptr + 36L / (long)sizeof(_THUMBOPTIONS));
			this._order = RasterByteOrder.Bgr;
			this._ditheringMethod = RasterDitheringMethod.None;
			this._paletteFlags = ColorResolutionCommandPaletteFlags.None;
			if ((*(int*)(ptr + 16L / (long)sizeof(_THUMBOPTIONS)) & 4) == 4)
			{
				this._order = RasterByteOrder.Bgr;
			}
			else
			{
				this._order = RasterByteOrder.Rgb;
			}
			this._ditheringMethod = RasterDitheringMethod.None;
			if ((*(int*)(ptr + 16L / (long)sizeof(_THUMBOPTIONS)) & 1) == 1)
			{
				this._paletteFlags = ColorResolutionCommandPaletteFlags.Fixed;
			}
			if ((*(int*)(ptr + 16L / (long)sizeof(_THUMBOPTIONS)) & 2) == 2)
			{
				this._paletteFlags |= ColorResolutionCommandPaletteFlags.Optimized;
			}
			if ((*(int*)(ptr + 16L / (long)sizeof(_THUMBOPTIONS)) & 8) == 8)
			{
				this._paletteFlags |= ColorResolutionCommandPaletteFlags.Identity;
			}
			if ((*(int*)(ptr + 16L / (long)sizeof(_THUMBOPTIONS)) & 16) == 16)
			{
				this._paletteFlags |= ColorResolutionCommandPaletteFlags.UsePalette;
			}
			if ((*(int*)(ptr + 16L / (long)sizeof(_THUMBOPTIONS)) & 32) == 32)
			{
				this._paletteFlags |= ColorResolutionCommandPaletteFlags.FastMatch;
			}
			if ((*(int*)(ptr + 16L / (long)sizeof(_THUMBOPTIONS)) & 64) == 64)
			{
				this._paletteFlags |= ColorResolutionCommandPaletteFlags.Netscape;
			}
			if ((*(int*)(ptr + 16L / (long)sizeof(_THUMBOPTIONS)) & 512) == 512)
			{
				this._paletteFlags |= ColorResolutionCommandPaletteFlags.SlowMatch;
			}
			if ((*(int*)(ptr + 16L / (long)sizeof(_THUMBOPTIONS)) & 1024) == 1024)
			{
				this._paletteFlags |= ColorResolutionCommandPaletteFlags.FavorPureColors;
			}
		}

		// Token: 0x060005F5 RID: 1525 RVA: 0x000163B8 File Offset: 0x000157B8
		internal unsafe void ToUnmanaged(IntPtr value)
		{
			_THUMBOPTIONS* ptr = (_THUMBOPTIONS*)value.ToPointer();
			*(int*)ptr = 40;
			*(int*)(ptr + 4L / (long)sizeof(_THUMBOPTIONS)) = this._nWidth;
			*(int*)(ptr + 8L / (long)sizeof(_THUMBOPTIONS)) = this._nHeight;
			*(int*)(ptr + 12L / (long)sizeof(_THUMBOPTIONS)) = this._nBits;
			*(int*)(ptr + 20L / (long)sizeof(_THUMBOPTIONS)) = this._bMaintainAspect;
			*(int*)(ptr + 24L / (long)sizeof(_THUMBOPTIONS)) = this._bForceSize;
			*(int*)(ptr + 28L / (long)sizeof(_THUMBOPTIONS)) = (int)this._crBackColor;
			*(int*)(ptr + 32L / (long)sizeof(_THUMBOPTIONS)) = this._bLoadStamp;
			*(int*)(ptr + 36L / (long)sizeof(_THUMBOPTIONS)) = this._bResample;
			*(int*)(ptr + 16L / (long)sizeof(_THUMBOPTIONS)) = 0;
			RasterByteOrder order = this._order;
			if (order != RasterByteOrder.Rgb)
			{
				if (order != RasterByteOrder.Bgr)
				{
					if (order != RasterByteOrder.Gray)
					{
						if (order != RasterByteOrder.Romm)
						{
							if (order == RasterByteOrder.Rgb565)
							{
								*(int*)(ptr + 16L / (long)sizeof(_THUMBOPTIONS)) = 16384;
							}
						}
						else
						{
							*(int*)(ptr + 16L / (long)sizeof(_THUMBOPTIONS)) = 2048;
						}
					}
					else
					{
						*(int*)(ptr + 16L / (long)sizeof(_THUMBOPTIONS)) = 128;
					}
				}
				else
				{
					*(int*)(ptr + 16L / (long)sizeof(_THUMBOPTIONS)) = 4;
				}
			}
			else
			{
				*(int*)(ptr + 16L / (long)sizeof(_THUMBOPTIONS)) = 0;
			}
			switch (this._ditheringMethod)
			{
			case RasterDitheringMethod.FloydStein:
				*(int*)(ptr + 16L / (long)sizeof(_THUMBOPTIONS)) = (*(int*)(ptr + 16L / (long)sizeof(_THUMBOPTIONS)) | 65536);
				break;
			case RasterDitheringMethod.Stucki:
				*(int*)(ptr + 16L / (long)sizeof(_THUMBOPTIONS)) = (*(int*)(ptr + 16L / (long)sizeof(_THUMBOPTIONS)) | 131072);
				break;
			case RasterDitheringMethod.Burkes:
				*(int*)(ptr + 16L / (long)sizeof(_THUMBOPTIONS)) = (*(int*)(ptr + 16L / (long)sizeof(_THUMBOPTIONS)) | 196608);
				break;
			case RasterDitheringMethod.Sierra:
				*(int*)(ptr + 16L / (long)sizeof(_THUMBOPTIONS)) = (*(int*)(ptr + 16L / (long)sizeof(_THUMBOPTIONS)) | 262144);
				break;
			case RasterDitheringMethod.StevensonArce:
				*(int*)(ptr + 16L / (long)sizeof(_THUMBOPTIONS)) = (*(int*)(ptr + 16L / (long)sizeof(_THUMBOPTIONS)) | 327680);
				break;
			case RasterDitheringMethod.Jarvis:
				*(int*)(ptr + 16L / (long)sizeof(_THUMBOPTIONS)) = (*(int*)(ptr + 16L / (long)sizeof(_THUMBOPTIONS)) | 393216);
				break;
			case RasterDitheringMethod.Ordered:
				*(int*)(ptr + 16L / (long)sizeof(_THUMBOPTIONS)) = (*(int*)(ptr + 16L / (long)sizeof(_THUMBOPTIONS)) | 458752);
				break;
			case RasterDitheringMethod.Clustered:
				*(int*)(ptr + 16L / (long)sizeof(_THUMBOPTIONS)) = (*(int*)(ptr + 16L / (long)sizeof(_THUMBOPTIONS)) | 524288);
				break;
			}
			*(int*)(ptr + 16L / (long)sizeof(_THUMBOPTIONS)) = (*(int*)(ptr + 16L / (long)sizeof(_THUMBOPTIONS)) | (int)this._paletteFlags);
		}

		/// <summary>Gets or sets the desired thumbnail width in pixels. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The desired thumbnail width in pixels.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.ReadThumbnail(System.String,Leadtools.Codecs.CodecsThumbnailOptions,System.Int32)">RasterCodecs.ReadThumbnail</see>.</example>
		// Token: 0x1700012D RID: 301
		// (get) Token: 0x060005F6 RID: 1526 RVA: 0x00006C84 File Offset: 0x00006084
		// (set) Token: 0x060005F7 RID: 1527 RVA: 0x00006C98 File Offset: 0x00006098
		public int Width
		{
			get
			{
				return this._nWidth;
			}
			set
			{
				this._nWidth = value;
			}
		}

		/// <summary>Gets or sets the desired thumbnail height in pixels. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The desired thumbnail height in pixels.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.ReadThumbnail(System.String,Leadtools.Codecs.CodecsThumbnailOptions,System.Int32)">RasterCodecs.ReadThumbnail</see>.</example>
		// Token: 0x1700012C RID: 300
		// (get) Token: 0x060005F8 RID: 1528 RVA: 0x00006CAC File Offset: 0x000060AC
		// (set) Token: 0x060005F9 RID: 1529 RVA: 0x00006CC0 File Offset: 0x000060C0
		public int Height
		{
			get
			{
				return this._nHeight;
			}
			set
			{
				this._nHeight = value;
			}
		}

		/// <summary>Gets or sets the desired thumbnail bits per pixel. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>
		///   <para>The desired thumbnail bits per pixel.  The following are valid values:</para>
		///   <para>
		///     <list type="table">
		///       <listheader>
		///         <term>Value</term>
		///         <description>Meaning</description>
		///       </listheader>
		///       <item>
		///         <term>0</term>
		///         <description>Default bits per pixel stored in the file.</description>
		///       </item>
		///       <item>
		///         <term>1 to 8</term>
		///         <description>The specified bits per pixel in the resulting image.</description>
		///       </item>
		///       <item>
		///         <term>12</term>
		///         <description>12 bits per pixel in the resulting image.</description>
		///       </item>
		///       <item>
		///         <term>16</term>
		///         <description>16 bits per pixel in the resulting image.</description>
		///       </item>
		///       <item>
		///         <term>24</term>
		///         <description>24 bits per pixel in the resulting image.</description>
		///       </item>
		///       <item>
		///         <term>32</term>
		///         <description>32 bits per pixel in the resulting image.</description>
		///       </item>
		///       <item>
		///         <term>48</term>
		///         <description>48 bits per pixel in the resulting image.</description>
		///       </item>
		///       <item>
		///         <term>64</term>
		///         <description>64 bits per pixel in the resulting image.</description>
		///       </item>
		///     </list>
		///   </para>
		/// </value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.ReadThumbnail(System.String,Leadtools.Codecs.CodecsThumbnailOptions,System.Int32)">RasterCodecs.ReadThumbnail</see>.</example>
		// Token: 0x1700012B RID: 299
		// (get) Token: 0x060005FA RID: 1530 RVA: 0x00006CD4 File Offset: 0x000060D4
		// (set) Token: 0x060005FB RID: 1531 RVA: 0x00006CE8 File Offset: 0x000060E8
		public int BitsPerPixel
		{
			get
			{
				return this._nBits;
			}
			set
			{
				this._nBits = value;
			}
		}

		/// <summary>Gets or sets the desired color order for the thumbnail image. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The desired color order for the thumbnail image.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.ReadThumbnail(System.String,Leadtools.Codecs.CodecsThumbnailOptions,System.Int32)">RasterCodecs.ReadThumbnail</see>.</example>
		// Token: 0x1700012A RID: 298
		// (get) Token: 0x060005FC RID: 1532 RVA: 0x00006CFC File Offset: 0x000060FC
		// (set) Token: 0x060005FD RID: 1533 RVA: 0x00006D10 File Offset: 0x00006110
		public RasterByteOrder Order
		{
			get
			{
				return this._order;
			}
			set
			{
				this._order = value;
			}
		}

		/// <summary>Gets or sets the dithering method to use. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The dithering method to use.</value>
		/// <remarks>
		///       The <see cref="P:Leadtools.Codecs.CodecsThumbnailOptions.DitheringMethod" /> will be passed to <see cref="T:Leadtools.ImageProcessing.ColorResolutionCommand" /> internally when
		///       <see cref="P:Leadtools.Codecs.CodecsThumbnailOptions.MaintainAspectRatio" /> is true, <see cref="P:Leadtools.Codecs.CodecsThumbnailOptions.ForceSize" /> is true, and the source image is not 24-bit. In this
		///       case, the thumbnail image is converted to 24-bit, then, combined with a "background" image. The resulting image is then
		///       returned to the thumbnail image's original bit-depth using <see cref="P:Leadtools.Codecs.CodecsThumbnailOptions.DitheringMethod" />.
		///       </remarks>
		/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.ReadThumbnail(System.String,Leadtools.Codecs.CodecsThumbnailOptions,System.Int32)">RasterCodecs.ReadThumbnail</see>.</example>
		// Token: 0x17000129 RID: 297
		// (get) Token: 0x060005FE RID: 1534 RVA: 0x00006D24 File Offset: 0x00006124
		// (set) Token: 0x060005FF RID: 1535 RVA: 0x00006D38 File Offset: 0x00006138
		public RasterDitheringMethod DitheringMethod
		{
			get
			{
				return this._ditheringMethod;
			}
			set
			{
				this._ditheringMethod = value;
			}
		}

		/// <summary>Gets or sets the palette flags to use. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The palette flags to use.</value>
		/// <remarks>
		///       The <see cref="P:Leadtools.Codecs.CodecsThumbnailOptions.PaletteFlags" /> will be passed to <see cref="T:Leadtools.ImageProcessing.ColorResolutionCommand" /> internally when
		///       <see cref="P:Leadtools.Codecs.CodecsThumbnailOptions.MaintainAspectRatio" /> is true, <see cref="P:Leadtools.Codecs.CodecsThumbnailOptions.ForceSize" /> is true, and the source image is not 24-bit. In this
		///       case, the thumbnail image is converted to 24-bit, then, combined with a "background" image. The resulting image is then
		///       returned to the thumbnail image's original bit-depth using <see cref="P:Leadtools.Codecs.CodecsThumbnailOptions.PaletteFlags" />.
		///       </remarks>
		/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.ReadThumbnail(System.String,Leadtools.Codecs.CodecsThumbnailOptions,System.Int32)">RasterCodecs.ReadThumbnail</see>.</example>
		// Token: 0x17000128 RID: 296
		// (get) Token: 0x06000600 RID: 1536 RVA: 0x00006D4C File Offset: 0x0000614C
		// (set) Token: 0x06000601 RID: 1537 RVA: 0x00006D60 File Offset: 0x00006160
		public ColorResolutionCommandPaletteFlags PaletteFlags
		{
			get
			{
				return this._paletteFlags;
			}
			set
			{
				this._paletteFlags = value;
			}
		}

		/// <summary>Gets or sets a value which indicates whether the aspect ratio of the image should be maintained when creating the thumbnail. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true to indicates that the aspect ratio of the image should be maintained when creating the thumbnail, otherwise; false.</value>
		/// <remarks>
		///   <para>When set to true, the generated thumbnail's width and height will not match both <see cref="P:Leadtools.Codecs.CodecsThumbnailOptions.Width" /> and
		///       <see cref="P:Leadtools.Codecs.CodecsThumbnailOptions.Height" /> if the original aspect ratio was not 1:1.</para>
		///   <para>If you desire the thumbnail be generated with exactly the requested width and height while still maintaining the
		///       aspect ratio of the actual image, set both <see cref="P:Leadtools.Codecs.CodecsThumbnailOptions.MaintainAspectRatio" /> and <see cref="P:Leadtools.Codecs.CodecsThumbnailOptions.ForceSize" /> to true.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.ReadThumbnail(System.String,Leadtools.Codecs.CodecsThumbnailOptions,System.Int32)">RasterCodecs.ReadThumbnail</see>.</example>
		// Token: 0x17000127 RID: 295
		// (get) Token: 0x06000602 RID: 1538 RVA: 0x00006D74 File Offset: 0x00006174
		// (set) Token: 0x06000603 RID: 1539 RVA: 0x00006D90 File Offset: 0x00006190
		public bool MaintainAspectRatio
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return this._bMaintainAspect != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				int bMaintainAspect = value ? 1 : 0;
				this._bMaintainAspect = bMaintainAspect;
			}
		}

		/// <summary>Gets or sets a value which indicates whether the generated thumbnail should be forced to the requested size, even if
		///       <see cref="P:Leadtools.Codecs.CodecsThumbnailOptions.MaintainAspectRatio" /> is set to true. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true to indicate that the thumbnail image will be generated by creating a "canvas" image with the requested size, and then
		///       centering the actual image inside that image.  Note this is a slower process.</value>
		/// <remarks>
		///       This parameter is ignored if <see cref="P:Leadtools.Codecs.CodecsThumbnailOptions.MaintainAspectRatio" /> is false.
		///       </remarks>
		/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.ReadThumbnail(System.String,Leadtools.Codecs.CodecsThumbnailOptions,System.Int32)">RasterCodecs.ReadThumbnail</see>.</example>
		// Token: 0x17000126 RID: 294
		// (get) Token: 0x06000604 RID: 1540 RVA: 0x00006DB0 File Offset: 0x000061B0
		// (set) Token: 0x06000605 RID: 1541 RVA: 0x00006DCC File Offset: 0x000061CC
		public bool ForceSize
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return this._bForceSize != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				int bForceSize = value ? 1 : 0;
				this._bForceSize = bForceSize;
			}
		}

		/// <summary>Gets or sets the background color to use if both <see cref="P:Leadtools.Codecs.CodecsThumbnailOptions.ForceSize" /> and <see cref="P:Leadtools.Codecs.CodecsThumbnailOptions.MaintainAspectRatio" /> are true. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>A <see cref="T:Leadtools.RasterColor" /> to use as the background color to use if both <see cref="P:Leadtools.Codecs.CodecsThumbnailOptions.ForceSize" /> and
		///       <see cref="P:Leadtools.Codecs.CodecsThumbnailOptions.MaintainAspectRatio" /> are true.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.ReadThumbnail(System.String,Leadtools.Codecs.CodecsThumbnailOptions,System.Int32)">RasterCodecs.ReadThumbnail</see>.</example>
		// Token: 0x17000125 RID: 293
		// (get) Token: 0x06000606 RID: 1542 RVA: 0x00006DEC File Offset: 0x000061EC
		// (set) Token: 0x06000607 RID: 1543 RVA: 0x00006E04 File Offset: 0x00006204
		public RasterColor BackColor
		{
			get
			{
				return RasterColor.FromColorRef(this._crBackColor);
			}
			set
			{
				this._crBackColor = value.ColorRef;
			}
		}

		/// <summary>Gets or sets a value which indicates whether or not to attempt to load stamps from file formats that support preview images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true to load the stamp from the file if present, false to ignore the stamp.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.ReadThumbnail(System.String,Leadtools.Codecs.CodecsThumbnailOptions,System.Int32)">RasterCodecs.ReadThumbnail</see>.</example>
		// Token: 0x17000124 RID: 292
		// (get) Token: 0x06000608 RID: 1544 RVA: 0x00006E20 File Offset: 0x00006220
		// (set) Token: 0x06000609 RID: 1545 RVA: 0x00006E3C File Offset: 0x0000623C
		public bool LoadStamp
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return this._bLoadStamp != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				int bLoadStamp = value ? 1 : 0;
				this._bLoadStamp = bLoadStamp;
			}
		}

		/// <summary>Gets or sets a value whether or not to use interpolated resize when generating thumbnails. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true to use interpolated resize, false to use normal resize.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.ReadThumbnail(System.String,Leadtools.Codecs.CodecsThumbnailOptions,System.Int32)">RasterCodecs.ReadThumbnail</see>.</example>
		// Token: 0x17000123 RID: 291
		// (get) Token: 0x0600060A RID: 1546 RVA: 0x00006E5C File Offset: 0x0000625C
		// (set) Token: 0x0600060B RID: 1547 RVA: 0x00006E78 File Offset: 0x00006278
		public bool Resample
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return this._bResample != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				int bResample = value ? 1 : 0;
				this._bResample = bResample;
			}
		}

		// Token: 0x0400077F RID: 1919
		private int _nWidth;

		// Token: 0x04000780 RID: 1920
		private int _nHeight;

		// Token: 0x04000781 RID: 1921
		private int _nBits;

		// Token: 0x04000782 RID: 1922
		private int _bMaintainAspect;

		// Token: 0x04000783 RID: 1923
		private int _bForceSize;

		// Token: 0x04000784 RID: 1924
		private uint _crBackColor;

		// Token: 0x04000785 RID: 1925
		private int _bLoadStamp;

		// Token: 0x04000786 RID: 1926
		private int _bResample;

		// Token: 0x04000787 RID: 1927
		private RasterByteOrder _order;

		// Token: 0x04000788 RID: 1928
		private RasterDitheringMethod _ditheringMethod;

		// Token: 0x04000789 RID: 1929
		private ColorResolutionCommandPaletteFlags _paletteFlags;
	}
}
