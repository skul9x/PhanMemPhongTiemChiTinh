using System;
using System.Runtime.InteropServices;
using Leadtools.Internal;

namespace Leadtools.Codecs
{
	/// <summary>Provides information and parameters for the <see cref="M:Leadtools.Codecs.RasterCodecs.StartDecompress(Leadtools.Codecs.CodecsStartDecompressOptions)">RasterCodecs.StartDecompress</see> method. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <seealso cref="T:Leadtools.Topics.CompressingAndDecompressingBuffers">Compressing and Decompressing Buffers</seealso>
	/// <noremarks />
	/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.StartDecompress(Leadtools.Codecs.CodecsStartDecompressOptions)">RasterCodecs.StartDecompress</see>.</example>
	// Token: 0x020001F9 RID: 505
	public struct CodecsStartDecompressOptions
	{
		// Token: 0x06000483 RID: 1155 RVA: 0x00004BD0 File Offset: 0x00003FD0
		private CodecsStartDecompressOptions(int dummy)
		{
			this._dataType = CodecsStartDecompressDataType.Strips;
			this._format = RasterImageFormat.Unknown;
			this._width = 0;
			this._height = 0;
			this._bitsPerPixel = 0;
			this._viewPerspective = RasterViewPerspective.TopLeft;
			this._rawOrder = RasterByteOrder.Bgr;
			this._loadOrder = CodecsLoadByteOrder.BgrOrGray;
			this._xResolution = 0;
			this._yResolution = 0;
			this._palette = null;
			this._leastSignificantBitFirst = false;
			this._pad4 = false;
			this._usePalette = false;
			this._colorMask = null;
			this._tiffPhotometricInterpretation = CodecsTiffPhotometricInterpretation.MinimumIsWhite;
			this._planarConfiguration = CodecsPlanarConfiguration.Chunky;
		}

		/// <summary>Initializes a new instance of <see cref="T:Leadtools.Codecs.CodecsStartDecompressOptions" /> with empty parameters. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>
		///       A new instance of <see cref="T:Leadtools.Codecs.CodecsStartDecompressOptions" /> with empty parameters.
		///       </value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.StartDecompress(Leadtools.Codecs.CodecsStartDecompressOptions)">RasterCodecs.StartDecompress</see>.</example>
		// Token: 0x17000078 RID: 120
		// (get) Token: 0x06000484 RID: 1156 RVA: 0x00004938 File Offset: 0x00003D38
		public static CodecsStartDecompressOptions Empty
		{
			get
			{
				CodecsStartDecompressOptions result = new CodecsStartDecompressOptions(0);
				return result;
			}
		}

		// Token: 0x06000485 RID: 1157 RVA: 0x00004C54 File Offset: 0x00004054
		internal unsafe void ToUnmanaged(IntPtr value)
		{
			_STARTDECOMPRESSDATA* ptr = (_STARTDECOMPRESSDATA*)value.ToPointer();
			LtSystemExports.L_MemorySet((void*)ptr, 0, 1124UL);
			*(int*)ptr = 1124;
			*(long*)(ptr + 4L / (long)sizeof(_STARTDECOMPRESSDATA)) = 0L;
			*(int*)(ptr + 12L / (long)sizeof(_STARTDECOMPRESSDATA)) = 284;
			if (this._dataType != CodecsStartDecompressDataType.Tiles)
			{
				*(int*)(ptr + 16L / (long)sizeof(_STARTDECOMPRESSDATA)) = 0;
			}
			else
			{
				*(int*)(ptr + 16L / (long)sizeof(_STARTDECOMPRESSDATA)) = 2;
			}
			*(int*)(ptr + 20L / (long)sizeof(_STARTDECOMPRESSDATA)) = (int)this._format;
			*(int*)(ptr + 24L / (long)sizeof(_STARTDECOMPRESSDATA)) = this._width;
			*(int*)(ptr + 28L / (long)sizeof(_STARTDECOMPRESSDATA)) = this._height;
			*(int*)(ptr + 32L / (long)sizeof(_STARTDECOMPRESSDATA)) = this._bitsPerPixel;
			*(int*)(ptr + 36L / (long)sizeof(_STARTDECOMPRESSDATA)) = (int)this._viewPerspective;
			*(int*)(ptr + 40L / (long)sizeof(_STARTDECOMPRESSDATA)) = (int)this._rawOrder;
			*(int*)(ptr + 44L / (long)sizeof(_STARTDECOMPRESSDATA)) = (int)this._loadOrder;
			*(int*)(ptr + 48L / (long)sizeof(_STARTDECOMPRESSDATA)) = this._xResolution;
			*(int*)(ptr + 52L / (long)sizeof(_STARTDECOMPRESSDATA)) = this._yResolution;
			*(int*)(ptr + 1088L / (long)sizeof(_STARTDECOMPRESSDATA)) = 0;
			if (this._leastSignificantBitFirst)
			{
				*(int*)(ptr + 1088L / (long)sizeof(_STARTDECOMPRESSDATA)) = 8;
			}
			if (this._pad4)
			{
				*(int*)(ptr + 1088L / (long)sizeof(_STARTDECOMPRESSDATA)) = (*(int*)(ptr + 1088L / (long)sizeof(_STARTDECOMPRESSDATA)) | 2048);
			}
			RasterColor[] palette = this._palette;
			if (palette != null && palette.Length > 0)
			{
				*(int*)(ptr + 1088L / (long)sizeof(_STARTDECOMPRESSDATA)) = (*(int*)(ptr + 1088L / (long)sizeof(_STARTDECOMPRESSDATA)) | 4096);
			}
			RasterColor[] palette2 = this._palette;
			if (palette2 != null && palette2.Length > 0)
			{
				IntPtr dest = new IntPtr((void*)(ptr + 64L / (long)sizeof(_STARTDECOMPRESSDATA)));
				palette2 = this._palette;
				RasterColor.Convert(palette2, dest, palette2.Length);
			}
			else
			{
				LtSystemExports.L_MemorySet((void*)(ptr + 64L / (long)sizeof(_STARTDECOMPRESSDATA)), 0, 1024UL);
			}
			int[] colorMask = this._colorMask;
			if (colorMask != null)
			{
				int num = 0;
				if (0 < colorMask.Length)
				{
					_STARTDECOMPRESSDATA* ptr2 = ptr + 1100L / (long)sizeof(_STARTDECOMPRESSDATA);
					do
					{
						*(int*)ptr2 = colorMask[num];
						num++;
						ptr2 += 4L / (long)sizeof(_STARTDECOMPRESSDATA);
						colorMask = this._colorMask;
					}
					while (num < colorMask.Length);
				}
			}
			else
			{
				LtSystemExports.L_MemorySet((void*)(ptr + 1100L / (long)sizeof(_STARTDECOMPRESSDATA)), 0, 12UL);
			}
			*(int*)(ptr + 1112L / (long)sizeof(_STARTDECOMPRESSDATA)) = (int)this._tiffPhotometricInterpretation;
			*(int*)(ptr + 1116L / (long)sizeof(_STARTDECOMPRESSDATA)) = (int)this._planarConfiguration;
			*(int*)(ptr + 1120L / (long)sizeof(_STARTDECOMPRESSDATA)) = 0;
		}

		/// <summary>Gets or sets a value indicating whether strips or tiles are being decompressed. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>A value indicating whether strips or tiles are being decompressed.</value>
		/// <remarks>
		///       Strips have a width equal to the image width, but tiles can have a width that is less than the image width.
		///       </remarks>
		/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.StartDecompress(Leadtools.Codecs.CodecsStartDecompressOptions)">RasterCodecs.StartDecompress</see>.</example>
		// Token: 0x17000077 RID: 119
		// (get) Token: 0x06000486 RID: 1158 RVA: 0x00004950 File Offset: 0x00003D50
		// (set) Token: 0x06000487 RID: 1159 RVA: 0x00004964 File Offset: 0x00003D64
		public CodecsStartDecompressDataType DataType
		{
			get
			{
				return this._dataType;
			}
			set
			{
				this._dataType = value;
			}
		}

		/// <summary>Gets or sets a value indicating the format of the image to decompress. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>
		///   <para>A <see cref="T:Leadtools.RasterImageFormat" /> value indicating the format of the image to decompress.</para>
		///   <para>Possible values are:</para>
		///   <para>
		///     <list type="table">
		///       <listheader>
		///         <term>Value</term>
		///         <description>Meaning</description>
		///       </listheader>
		///       <item>
		///         <term>
		///           <see cref="T:Leadtools.RasterImageFormat">RasterImageFormat.Jpeg</see>
		///         </term>
		///         <description>JPEG file</description>
		///       </item>
		///       <item>
		///         <term>
		///           <see cref="T:Leadtools.RasterImageFormat">RasterImageFormat.RawRle4</see>
		///         </term>
		///         <description>RAW file with RLE compression, 4 bits per pixel</description>
		///       </item>
		///       <item>
		///         <term>
		///           <see cref="T:Leadtools.RasterImageFormat">RasterImageFormat.RawRle8</see>
		///         </term>
		///         <description>RAW file with RLE compression, 8 bits per pixel</description>
		///       </item>
		///       <item>
		///         <term>
		///           <see cref="T:Leadtools.RasterImageFormat">RasterImageFormat.RawBitfields</see>
		///         </term>
		///         <description>RAW file with bitfield compression</description>
		///       </item>
		///       <item>
		///         <term>
		///           <see cref="T:Leadtools.RasterImageFormat">RasterImageFormat.RawPackBits</see>
		///         </term>
		///         <description>RAW file with packed bits compression</description>
		///       </item>
		///       <item>
		///         <term>
		///           <see cref="T:Leadtools.RasterImageFormat">RasterImageFormat.RawCcitt</see>
		///         </term>
		///         <description>RAW file with CCITT compression</description>
		///       </item>
		///       <item>
		///         <term>
		///           <see cref="T:Leadtools.RasterImageFormat">RasterImageFormat.FaxG31Dim</see>
		///         </term>
		///         <description>Fax file with G3 one-dimensional compression</description>
		///       </item>
		///       <item>
		///         <term>
		///           <see cref="T:Leadtools.RasterImageFormat">RasterImageFormat.FaxG32Dim</see>
		///         </term>
		///         <description>Fax file with G3 two-dimensional compression</description>
		///       </item>
		///       <item>
		///         <term>
		///           <see cref="T:Leadtools.RasterImageFormat">RasterImageFormat.FaxG4</see>
		///         </term>
		///         <description>Fax file with G4 compression</description>
		///       </item>
		///     </list>
		///   </para>
		/// </value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.StartDecompress(Leadtools.Codecs.CodecsStartDecompressOptions)">RasterCodecs.StartDecompress</see>.</example>
		// Token: 0x17000076 RID: 118
		// (get) Token: 0x06000488 RID: 1160 RVA: 0x00004978 File Offset: 0x00003D78
		// (set) Token: 0x06000489 RID: 1161 RVA: 0x0000498C File Offset: 0x00003D8C
		public RasterImageFormat Format
		{
			get
			{
				return this._format;
			}
			set
			{
				this._format = value;
			}
		}

		/// <summary>Gets or sets a value indicating the width in pixels of the compressed data image. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The width in pixels of the compressed data image.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.StartDecompress(Leadtools.Codecs.CodecsStartDecompressOptions)">RasterCodecs.StartDecompress</see>.</example>
		// Token: 0x17000075 RID: 117
		// (get) Token: 0x0600048A RID: 1162 RVA: 0x000049A0 File Offset: 0x00003DA0
		// (set) Token: 0x0600048B RID: 1163 RVA: 0x000049B4 File Offset: 0x00003DB4
		public int Width
		{
			get
			{
				return this._width;
			}
			set
			{
				this._width = value;
			}
		}

		/// <summary>Gets or sets a value indicating the height in pixels of the compressed data image. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The height in pixels of the compressed data image.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.StartDecompress(Leadtools.Codecs.CodecsStartDecompressOptions)">RasterCodecs.StartDecompress</see>.</example>
		// Token: 0x17000074 RID: 116
		// (get) Token: 0x0600048C RID: 1164 RVA: 0x000049C8 File Offset: 0x00003DC8
		// (set) Token: 0x0600048D RID: 1165 RVA: 0x000049DC File Offset: 0x00003DDC
		public int Height
		{
			get
			{
				return this._height;
			}
			set
			{
				this._height = value;
			}
		}

		/// <summary>Gets or sets a value indicating the bits per pixel of the compressed data <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The bits per pixel of the compressed data.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.StartDecompress(Leadtools.Codecs.CodecsStartDecompressOptions)">RasterCodecs.StartDecompress</see>.</example>
		// Token: 0x17000073 RID: 115
		// (get) Token: 0x0600048E RID: 1166 RVA: 0x000049F0 File Offset: 0x00003DF0
		// (set) Token: 0x0600048F RID: 1167 RVA: 0x00004A04 File Offset: 0x00003E04
		public int BitsPerPixel
		{
			get
			{
				return this._bitsPerPixel;
			}
			set
			{
				this._bitsPerPixel = value;
			}
		}

		/// <summary>Gets or sets a value indicating the view perspective of the compressed data. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>
		///   <para>A <see cref="T:Leadtools.RasterViewPerspective" /> that indicates the view perspective of the compressed data.</para>
		///   <para>Possible values are:</para>
		///   <para>
		///     <list type="table">
		///       <listheader>
		///         <term>Value</term>
		///         <description>Meaning</description>
		///       </listheader>
		///       <item>
		///         <term>
		///           <see cref="T:Leadtools.RasterViewPerspective">RasterViewPerspective.TopLeft</see>
		///         </term>
		///         <description>Top-left of image is first in memory</description>
		///       </item>
		///       <item>
		///         <term>
		///           <see cref="T:Leadtools.RasterViewPerspective">RasterViewPerspective.TopLeft90</see>
		///         </term>
		///         <description>
		///           <see cref="T:Leadtools.RasterViewPerspective">RasterViewPerspective.TopLeft</see> rotated clockwise by 90 degrees</description>
		///       </item>
		///       <item>
		///         <term>
		///           <see cref="T:Leadtools.RasterViewPerspective">RasterViewPerspective.TopLeft180</see>
		///         </term>
		///         <description>
		///           <see cref="T:Leadtools.RasterViewPerspective">RasterViewPerspective.TopLeft</see> rotated clockwise by 180 degrees</description>
		///       </item>
		///       <item>
		///         <term>
		///           <see cref="T:Leadtools.RasterViewPerspective">RasterViewPerspective.TopLeft270</see>
		///         </term>
		///         <description>
		///           <see cref="T:Leadtools.RasterViewPerspective">RasterViewPerspective.TopLeft</see> rotated clockwise by 270 degrees</description>
		///       </item>
		///       <item>
		///         <term>
		///           <see cref="T:Leadtools.RasterViewPerspective">RasterViewPerspective.BottomLeft</see>
		///         </term>
		///         <description>Bottom-left of image is first in memory</description>
		///       </item>
		///       <item>
		///         <term>
		///           <see cref="T:Leadtools.RasterViewPerspective">RasterViewPerspective.BottomLeft90</see>
		///         </term>
		///         <description>
		///           <see cref="T:Leadtools.RasterViewPerspective">RasterViewPerspective.BottomLeft</see> rotated clockwise by 90 degrees</description>
		///       </item>
		///       <item>
		///         <term>
		///           <see cref="T:Leadtools.RasterViewPerspective">RasterViewPerspective.BottomLeft180</see>
		///         </term>
		///         <description>
		///           <see cref="T:Leadtools.RasterViewPerspective">RasterViewPerspective.BottomLeft</see> rotated clockwise by 180 degrees</description>
		///       </item>
		///       <item>
		///         <term>
		///           <see cref="T:Leadtools.RasterViewPerspective">RasterViewPerspective.BottomLeft270</see>
		///         </term>
		///         <description>
		///           <see cref="T:Leadtools.RasterViewPerspective">RasterViewPerspective.BottomLeft</see> rotated clockwise by 270 degrees</description>
		///       </item>
		///     </list>
		///   </para>
		/// </value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.StartDecompress(Leadtools.Codecs.CodecsStartDecompressOptions)">RasterCodecs.StartDecompress</see>.</example>
		// Token: 0x17000072 RID: 114
		// (get) Token: 0x06000490 RID: 1168 RVA: 0x00004A18 File Offset: 0x00003E18
		// (set) Token: 0x06000491 RID: 1169 RVA: 0x00004A2C File Offset: 0x00003E2C
		public RasterViewPerspective ViewPerspective
		{
			get
			{
				return this._viewPerspective;
			}
			set
			{
				this._viewPerspective = value;
			}
		}

		/// <summary>Gets or sets a value indicating the color order of 24-bit raw data. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>
		///   <para>A <see cref="T:Leadtools.RasterByteOrder" /> that indicates the color order of 24-bit raw data.</para>
		///   <para>This is ignored if the image is palettized. Possible values are:</para>
		///   <para>
		///     <list type="table">
		///       <listheader>
		///         <term>Value</term>
		///         <description>Meaning</description>
		///       </listheader>
		///       <item>
		///         <term>
		///           <see cref="T:Leadtools.RasterByteOrder">RasterByteOrder.Rgb</see>
		///         </term>
		///         <description>Data is RGB</description>
		///       </item>
		///       <item>
		///         <term>
		///           <see cref="T:Leadtools.RasterByteOrder">RasterByteOrder.Bgr</see>
		///         </term>
		///         <description>Data is BGR</description>
		///       </item>
		///     </list>
		///   </para>
		/// </value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.StartDecompress(Leadtools.Codecs.CodecsStartDecompressOptions)">RasterCodecs.StartDecompress</see>.</example>
		// Token: 0x17000071 RID: 113
		// (get) Token: 0x06000492 RID: 1170 RVA: 0x00004A40 File Offset: 0x00003E40
		// (set) Token: 0x06000493 RID: 1171 RVA: 0x00004A54 File Offset: 0x00003E54
		public RasterByteOrder RawOrder
		{
			get
			{
				return this._rawOrder;
			}
			set
			{
				this._rawOrder = value;
			}
		}

		/// <summary>Gets or sets a value indicating the color order after a 24-bit image is loaded. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>
		///   <para>A <see cref="T:Leadtools.RasterByteOrder" /> that indicates the color order after a 24-bit image is loaded.</para>
		///   <para>This is ignored if the image is palettized. Possible values are:</para>
		///   <para>
		///     <list type="table">
		///       <listheader>
		///         <term>Value</term>
		///         <description>Meaning</description>
		///       </listheader>
		///       <item>
		///         <term>
		///           <see cref="T:Leadtools.RasterByteOrder">RasterByteOrder.Rgb</see>
		///         </term>
		///         <description>Data is RGB</description>
		///       </item>
		///       <item>
		///         <term>
		///           <see cref="T:Leadtools.RasterByteOrder">RasterByteOrder.Bgr</see>
		///         </term>
		///         <description>Data is BGR</description>
		///       </item>
		///     </list>
		///   </para>
		/// </value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.StartDecompress(Leadtools.Codecs.CodecsStartDecompressOptions)">RasterCodecs.StartDecompress</see>.</example>
		// Token: 0x17000070 RID: 112
		// (get) Token: 0x06000494 RID: 1172 RVA: 0x00004A68 File Offset: 0x00003E68
		// (set) Token: 0x06000495 RID: 1173 RVA: 0x00004A7C File Offset: 0x00003E7C
		public CodecsLoadByteOrder LoadOrder
		{
			get
			{
				return this._loadOrder;
			}
			set
			{
				this._loadOrder = value;
			}
		}

		/// <summary>Gets or sets a value indicating the horizontal resolution, in dots per inch of the image data. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The horizontal resolution, in dots per inch of the image data.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.StartDecompress(Leadtools.Codecs.CodecsStartDecompressOptions)">RasterCodecs.StartDecompress</see>.</example>
		// Token: 0x1700006F RID: 111
		// (get) Token: 0x06000496 RID: 1174 RVA: 0x00004A90 File Offset: 0x00003E90
		// (set) Token: 0x06000497 RID: 1175 RVA: 0x00004AA4 File Offset: 0x00003EA4
		public int XResolution
		{
			get
			{
				return this._xResolution;
			}
			set
			{
				this._xResolution = value;
			}
		}

		/// <summary>Gets or sets a value indicating the vertical, in dots per inch of the image data. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The vertical resolution, in dots per inch of the image data.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.StartDecompress(Leadtools.Codecs.CodecsStartDecompressOptions)">RasterCodecs.StartDecompress</see>.</example>
		// Token: 0x1700006E RID: 110
		// (get) Token: 0x06000498 RID: 1176 RVA: 0x00004AB8 File Offset: 0x00003EB8
		// (set) Token: 0x06000499 RID: 1177 RVA: 0x00004ACC File Offset: 0x00003ECC
		public int YResolution
		{
			get
			{
				return this._yResolution;
			}
			set
			{
				this._yResolution = value;
			}
		}

		/// <summary>Gets the palette used for uncompressed data that is 8 bits per pixel or less. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <returns>An array of <see cref="T:Leadtools.RasterColor" /> structures that represents the palette used for uncompressed data that is 8 bits
		///       per pixel or less.</returns>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.StartDecompress(Leadtools.Codecs.CodecsStartDecompressOptions)">RasterCodecs.StartDecompress</see>.</example>
		// Token: 0x0600049A RID: 1178 RVA: 0x00004AE0 File Offset: 0x00003EE0
		public RasterColor[] GetPalette()
		{
			return this._palette;
		}

		/// <summary>Sets the palette used for uncompressed data that is 8 bits per pixel or less. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="palette">An array of <see cref="T:Leadtools.RasterColor" /> structures that represents the palette used for uncompressed data that is 8 bits
		///       per pixel or less</param>
		/// <remarks>
		///   <para>The toolkit will use the first 2 &gt;&gt; <see cref="P:Leadtools.Codecs.CodecsStartDecompressOptions.BitsPerPixel" /> entries from the palette.</para>
		///   <para>The <see cref="P:Leadtools.Codecs.CodecsStartDecompressOptions.UsePalette" /> property must be set to true in order for the decompress operation to use the
		///       palette.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.StartDecompress(Leadtools.Codecs.CodecsStartDecompressOptions)">RasterCodecs.StartDecompress</see>.</example>
		// Token: 0x0600049B RID: 1179 RVA: 0x00004E74 File Offset: 0x00004274
		public void SetPalette(RasterColor[] palette)
		{
			if (palette != null && palette.Length > 256)
			{
				throw new ArgumentException("Must not have more than 256 values", "palette");
			}
			this._palette = palette;
		}

		/// <summary>Gets or sets a value specifying whether to save the image data with least significant bit first or last. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true to save to save the image data with least significant bit first (LSB) or last (MSB).</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.StartDecompress(Leadtools.Codecs.CodecsStartDecompressOptions)">RasterCodecs.StartDecompress</see>.</example>
		// Token: 0x1700006D RID: 109
		// (get) Token: 0x0600049C RID: 1180 RVA: 0x00004AF4 File Offset: 0x00003EF4
		// (set) Token: 0x0600049D RID: 1181 RVA: 0x00004B08 File Offset: 0x00003F08
		public bool LeastSignificantBitFirst
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return this._leastSignificantBitFirst;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				this._leastSignificantBitFirst = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether to save the data padded to 4-byte boundary. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true to save the data padded to 4-byte boundary, false otherwise.</value>
		/// <remarks>
		///       This property is used when saving raw data only.
		///       </remarks>
		/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.StartDecompress(Leadtools.Codecs.CodecsStartDecompressOptions)">RasterCodecs.StartDecompress</see>.</example>
		// Token: 0x1700006C RID: 108
		// (get) Token: 0x0600049E RID: 1182 RVA: 0x00004B1C File Offset: 0x00003F1C
		// (set) Token: 0x0600049F RID: 1183 RVA: 0x00004B30 File Offset: 0x00003F30
		public bool Pad4
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return this._pad4;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				this._pad4 = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether to use the palette when saving images to formats that
		///       require a palette. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true to use the palette set in <see cref="M:Leadtools.Codecs.CodecsStartDecompressOptions.SetPalette(Leadtools.RasterColor[])" />, false to use the <see cref="T:Leadtools.RasterImage" />'s own palette.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.StartDecompress(Leadtools.Codecs.CodecsStartDecompressOptions)">RasterCodecs.StartDecompress</see>.</example>
		// Token: 0x1700006B RID: 107
		// (get) Token: 0x060004A0 RID: 1184 RVA: 0x00004B44 File Offset: 0x00003F44
		// (set) Token: 0x060004A1 RID: 1185 RVA: 0x00004B58 File Offset: 0x00003F58
		public bool UsePalette
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return this._usePalette;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				this._usePalette = value;
			}
		}

		/// <summary>Gets an array of integer values that represent RGB color masks. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <returns>An array of 3 integers as follows: ColorMask[0] is the red mask; ColorMask[1] is the green mask;
		///       ColorMask[2] is the blue mask.</returns>
		/// <remarks>
		///   <para>The color mask is valid only if <see cref="P:Leadtools.Codecs.CodecsStartDecompressOptions.Format" /> is set to <see cref="T:Leadtools.RasterImageFormat">RasterImageFormat.RawBitfields</see>.</para>
		///   <para>As an example, with 16-bit data arranged as RRR RRGG GGGB BBBB, the masks would be:</para>
		///   <para>
		///     <pre>
		///       <code>
		///       ColorMask[0] = 0x7C00
		///       ColorMask[1] = 0x0E30
		///       ColorMask[2] = 0x001F
		///       </code>
		///     </pre>
		///   </para>
		///   <para>For 32-bit data, the only valid data is RRRR RRRR GGGG GGGG BBBB BBBB. The masks would be:</para>
		///   <para>
		///     <pre>
		///       <code>
		///       ColorMask[0] = 0xFF0000
		///       ColorMask[1] = 0x00FF00
		///       ColorMask[2] = 0x0000FF
		///       </code>
		///     </pre>
		///   </para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.StartDecompress(Leadtools.Codecs.CodecsStartDecompressOptions)">RasterCodecs.StartDecompress</see>.</example>
		// Token: 0x060004A2 RID: 1186 RVA: 0x00004B6C File Offset: 0x00003F6C
		public int[] GetColorMask()
		{
			return this._colorMask;
		}

		/// <summary>Sets the array of integer values that represent RGB color masks. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="colorMask">An array of 3 integers as follows: ColorMask[0] is the red mask; ColorMask[1] is the green mask;
		///       ColorMask[2] is the blue mask.</param>
		/// <remarks>
		///   <para>The color mask is valid only if <see cref="P:Leadtools.Codecs.CodecsStartDecompressOptions.Format" /> is set to <see cref="T:Leadtools.RasterImageFormat">RasterImageFormat.RawBitfields</see>.</para>
		///   <para>As an example, with 16-bit data arranged as RRR RRGG GGGB BBBB, the masks would be:</para>
		///   <para>
		///     <pre>
		///       <code>
		///       ColorMask[0] = 0x7C00
		///       ColorMask[1] = 0x0E30
		///       ColorMask[2] = 0x001F
		///       </code>
		///     </pre>
		///   </para>
		///   <para>For 32-bit data, the only valid data is RRRR RRRR GGGG GGGG BBBB BBBB. The masks would be:</para>
		///   <para>
		///     <pre>
		///       <code>
		///       ColorMask[0] = 0xFF0000
		///       ColorMask[1] = 0x00FF00
		///       ColorMask[2] = 0x0000FF
		///       </code>
		///     </pre>
		///   </para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.StartDecompress(Leadtools.Codecs.CodecsStartDecompressOptions)">RasterCodecs.StartDecompress</see>.</example>
		// Token: 0x060004A3 RID: 1187 RVA: 0x00004EA4 File Offset: 0x000042A4
		public void SetColorMask(int[] colorMask)
		{
			if (colorMask != null && colorMask.Length != 3)
			{
				throw new ArgumentException("Must be an array of 3 values", "colorMask");
			}
			this._colorMask = colorMask;
		}

		/// <summary>Gets or sets the desiired photometric interpretation value for the save process. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The desiired photometric interpretation value for the save process.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.StartDecompress(Leadtools.Codecs.CodecsStartDecompressOptions)">RasterCodecs.StartDecompress</see>.</example>
		// Token: 0x1700006A RID: 106
		// (get) Token: 0x060004A4 RID: 1188 RVA: 0x00004B80 File Offset: 0x00003F80
		// (set) Token: 0x060004A5 RID: 1189 RVA: 0x00004B94 File Offset: 0x00003F94
		public CodecsTiffPhotometricInterpretation TiffPhotometricInterpretation
		{
			get
			{
				return this._tiffPhotometricInterpretation;
			}
			set
			{
				this._tiffPhotometricInterpretation = value;
			}
		}

		/// <summary>Gets or sets a value indicating the desired planar configuration for the save process. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The desired planar configuration for the save process.</value>
		/// <remarks>
		///       This value is used only if <see cref="P:Leadtools.Codecs.CodecsStartDecompressOptions.Format" /> is <see cref="T:Leadtools.RasterImageFormat">RasterImageFormat.RawPackBits</see>.
		///       </remarks>
		/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.StartDecompress(Leadtools.Codecs.CodecsStartDecompressOptions)">RasterCodecs.StartDecompress</see>.</example>
		// Token: 0x17000069 RID: 105
		// (get) Token: 0x060004A6 RID: 1190 RVA: 0x00004BA8 File Offset: 0x00003FA8
		// (set) Token: 0x060004A7 RID: 1191 RVA: 0x00004BBC File Offset: 0x00003FBC
		public CodecsPlanarConfiguration PlanarConfiguration
		{
			get
			{
				return this._planarConfiguration;
			}
			set
			{
				this._planarConfiguration = value;
			}
		}

		// Token: 0x04000697 RID: 1687
		private CodecsStartDecompressDataType _dataType;

		// Token: 0x04000698 RID: 1688
		private RasterImageFormat _format;

		// Token: 0x04000699 RID: 1689
		private int _width;

		// Token: 0x0400069A RID: 1690
		private int _height;

		// Token: 0x0400069B RID: 1691
		private int _bitsPerPixel;

		// Token: 0x0400069C RID: 1692
		private RasterViewPerspective _viewPerspective;

		// Token: 0x0400069D RID: 1693
		private RasterByteOrder _rawOrder;

		// Token: 0x0400069E RID: 1694
		private CodecsLoadByteOrder _loadOrder;

		// Token: 0x0400069F RID: 1695
		private int _xResolution;

		// Token: 0x040006A0 RID: 1696
		private int _yResolution;

		// Token: 0x040006A1 RID: 1697
		private RasterColor[] _palette;

		// Token: 0x040006A2 RID: 1698
		private bool _leastSignificantBitFirst;

		// Token: 0x040006A3 RID: 1699
		private bool _pad4;

		// Token: 0x040006A4 RID: 1700
		private bool _usePalette;

		// Token: 0x040006A5 RID: 1701
		private int[] _colorMask;

		// Token: 0x040006A6 RID: 1702
		private CodecsTiffPhotometricInterpretation _tiffPhotometricInterpretation;

		// Token: 0x040006A7 RID: 1703
		private CodecsPlanarConfiguration _planarConfiguration;
	}
}
