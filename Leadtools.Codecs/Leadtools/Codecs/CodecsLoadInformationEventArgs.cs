using System;
using System.IO;
using System.Runtime.InteropServices;
using Leadtools.Internal;

namespace Leadtools.Codecs
{
	/// <summary>Provides information for the <see cref="E:Leadtools.Codecs.RasterCodecs.LoadInformation">RasterCodecs.LoadInformation</see> event. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <remarks>
	///       You can use the <see cref="E:Leadtools.Codecs.RasterCodecs.LoadInformation">RasterCodecs.LoadInformation</see> event and the
	///       <see cref="T:Leadtools.Codecs.CodecsLoadInformationEventArgs" /> class when loading image data in a format that LEADTOOLS does not recognize.
	///       </remarks>
	/// <example>For an example, refer to <see cref="E:Leadtools.Codecs.RasterCodecs.LoadInformation">RasterCodecs.LoadInformation</see>.</example>
	// Token: 0x02000201 RID: 513
	public class CodecsLoadInformationEventArgs : EventArgs
	{
		// Token: 0x060004D3 RID: 1235 RVA: 0x00005708 File Offset: 0x00004B08
		internal CodecsLoadInformationEventArgs(Stream stream, IntPtr value)
		{
			this._stream = stream;
			this.FromUnmanaged(value);
		}

		// Token: 0x060004D4 RID: 1236 RVA: 0x0000572C File Offset: 0x00004B2C
		internal unsafe void FromUnmanaged(IntPtr value)
		{
			_LOADINFO* ptr = (_LOADINFO*)value.ToPointer();
			this._Format = *(int*)(ptr + 4L / (long)sizeof(_LOADINFO));
			this._Width = *(int*)(ptr + 8L / (long)sizeof(_LOADINFO));
			this._Height = *(int*)(ptr + 12L / (long)sizeof(_LOADINFO));
			this._BitsPerPixel = *(int*)(ptr + 16L / (long)sizeof(_LOADINFO));
			this._XResolution = *(int*)(ptr + 20L / (long)sizeof(_LOADINFO));
			this._YResolution = *(int*)(ptr + 24L / (long)sizeof(_LOADINFO));
			this._Offset = *(long*)(ptr + 28L / (long)sizeof(_LOADINFO));
			this._Flags = (uint)(*(int*)(ptr + 36L / (long)sizeof(_LOADINFO)));
			this._uStripSize = (uint)(*(int*)(ptr + 1076L / (long)sizeof(_LOADINFO)));
			this._nPhotoInt = *(int*)(ptr + 1080L / (long)sizeof(_LOADINFO));
			this._nPlanarConfig = *(int*)(ptr + 1084L / (long)sizeof(_LOADINFO));
			if ((((this._Flags & 4096U) == 4096U) ? 1 : 0) != 0)
			{
				IntPtr src = new IntPtr((void*)(ptr + 40L / (long)sizeof(_LOADINFO)));
				this._palette = RasterColor.Convert(src, 256);
			}
			else
			{
				this._palette = null;
			}
			if ((((this._Flags & 8192U) == 8192U) ? 1 : 0) != 0)
			{
				this._colorMask = new RasterColor[3];
				int num = 0;
				_LOADINFO* ptr2 = ptr + 1064L / (long)sizeof(_LOADINFO);
				do
				{
					RasterColor rasterColor = RasterColor.FromColorRef((uint)(*(int*)ptr2));
					this._colorMask[num] = rasterColor;
					num++;
					ptr2 += 4L / (long)sizeof(_LOADINFO);
				}
				while (num < 3);
			}
			else
			{
				this._colorMask = null;
			}
		}

		// Token: 0x060004D5 RID: 1237 RVA: 0x0000588C File Offset: 0x00004C8C
		internal unsafe void ToUnmanaged(IntPtr value)
		{
			_LOADINFO* ptr = (_LOADINFO*)value.ToPointer();
			*(int*)ptr = 1088;
			*(int*)(ptr + 4L / (long)sizeof(_LOADINFO)) = this._Format;
			*(int*)(ptr + 8L / (long)sizeof(_LOADINFO)) = this._Width;
			*(int*)(ptr + 12L / (long)sizeof(_LOADINFO)) = this._Height;
			*(int*)(ptr + 16L / (long)sizeof(_LOADINFO)) = this._BitsPerPixel;
			*(int*)(ptr + 20L / (long)sizeof(_LOADINFO)) = this._XResolution;
			*(int*)(ptr + 24L / (long)sizeof(_LOADINFO)) = this._YResolution;
			*(long*)(ptr + 28L / (long)sizeof(_LOADINFO)) = this._Offset;
			*(int*)(ptr + 36L / (long)sizeof(_LOADINFO)) = (int)this._Flags;
			*(int*)(ptr + 1076L / (long)sizeof(_LOADINFO)) = (int)this._uStripSize;
			*(int*)(ptr + 1080L / (long)sizeof(_LOADINFO)) = this._nPhotoInt;
			*(int*)(ptr + 1084L / (long)sizeof(_LOADINFO)) = this._nPlanarConfig;
			_LOADINFO* ptr2 = ptr + 40L / (long)sizeof(_LOADINFO);
			LtSystemExports.L_MemorySet((void*)ptr2, 0, 1024UL);
			RasterColor[] palette = this._palette;
			if (palette != null && palette.Length > 0)
			{
				IntPtr dest = new IntPtr((void*)ptr2);
				palette = this._palette;
				RasterColor.Convert(palette, dest, palette.Length);
				this._Flags |= 4096U;
			}
			else
			{
				this._Flags &= 4294963199U;
			}
			if (this._colorMask != null)
			{
				int num = 0;
				_LOADINFO* ptr3 = ptr + 1064L / (long)sizeof(_LOADINFO);
				do
				{
					*(int*)ptr3 = (int)this._colorMask[num].ColorRef;
					num++;
					ptr3 += 4L / (long)sizeof(_LOADINFO);
				}
				while (num < 3);
				this._Flags |= 8192U;
			}
			else
			{
				this._Flags &= 4294959103U;
			}
		}

		/// <summary>Gets the stream used by the load process. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The <see cref="P:Leadtools.Codecs.CodecsLoadInformationEventArgs.Stream" /> object used by the load process.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="E:Leadtools.Codecs.RasterCodecs.LoadInformation">RasterCodecs.LoadInformation</see>.</example>
		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x060004D6 RID: 1238 RVA: 0x0000538C File Offset: 0x0000478C
		public Stream Stream
		{
			get
			{
				return this._stream;
			}
		}

		/// <summary>Gets the image file format. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>
		///   <para>The image file format. The following are valid formats:</para>
		///   <para>
		///     <list type="table">
		///       <listheader>
		///         <term>Value</term>
		///         <description>Meaning</description>
		///       </listheader>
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
		///     </list>
		///   </para>
		/// </value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="E:Leadtools.Codecs.RasterCodecs.LoadInformation">RasterCodecs.LoadInformation</see>.</example>
		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x060004D7 RID: 1239 RVA: 0x000053A0 File Offset: 0x000047A0
		// (set) Token: 0x060004D8 RID: 1240 RVA: 0x000053B4 File Offset: 0x000047B4
		public RasterImageFormat Format
		{
			get
			{
				return (RasterImageFormat)this._Format;
			}
			set
			{
				this._Format = (int)value;
			}
		}

		/// <summary>Gets or sets the image width in pixels. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The image width in pixels.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="E:Leadtools.Codecs.RasterCodecs.LoadInformation">RasterCodecs.LoadInformation</see>.</example>
		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x060004D9 RID: 1241 RVA: 0x000053C8 File Offset: 0x000047C8
		// (set) Token: 0x060004DA RID: 1242 RVA: 0x000053DC File Offset: 0x000047DC
		public int Width
		{
			get
			{
				return this._Width;
			}
			set
			{
				this._Width = value;
			}
		}

		/// <summary>Gets or sets the image height in pixels. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The image height in pixels.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="E:Leadtools.Codecs.RasterCodecs.LoadInformation">RasterCodecs.LoadInformation</see>.</example>
		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x060004DB RID: 1243 RVA: 0x000053F0 File Offset: 0x000047F0
		// (set) Token: 0x060004DC RID: 1244 RVA: 0x00005404 File Offset: 0x00004804
		public int Height
		{
			get
			{
				return this._Height;
			}
			set
			{
				this._Height = value;
			}
		}

		/// <summary>Gets or sets the bits per pixel of the image data in the file. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The bits per pixel of the image data in the file.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="E:Leadtools.Codecs.RasterCodecs.LoadInformation">RasterCodecs.LoadInformation</see>.</example>
		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x060004DD RID: 1245 RVA: 0x00005418 File Offset: 0x00004818
		// (set) Token: 0x060004DE RID: 1246 RVA: 0x0000542C File Offset: 0x0000482C
		public int BitsPerPixel
		{
			get
			{
				return this._BitsPerPixel;
			}
			set
			{
				this._BitsPerPixel = value;
			}
		}

		/// <summary>Gets or sets the horizontal resolution for rendering the image, specified in dots per inch. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The horizontal resolution for rendering the image, specified in dots per inch. Setting this property is optional.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="E:Leadtools.Codecs.RasterCodecs.LoadInformation">RasterCodecs.LoadInformation</see>.</example>
		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x060004DF RID: 1247 RVA: 0x00005440 File Offset: 0x00004840
		// (set) Token: 0x060004E0 RID: 1248 RVA: 0x00005454 File Offset: 0x00004854
		public int XResolution
		{
			get
			{
				return this._XResolution;
			}
			set
			{
				this._XResolution = value;
			}
		}

		/// <summary>Gets or sets the vertical resolution for rendering the image, specified in dots per inch. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The vertical resolution for rendering the image, specified in dots per inch. Setting this property is optional.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="E:Leadtools.Codecs.RasterCodecs.LoadInformation">RasterCodecs.LoadInformation</see>.</example>
		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x060004E1 RID: 1249 RVA: 0x00005468 File Offset: 0x00004868
		// (set) Token: 0x060004E2 RID: 1250 RVA: 0x0000547C File Offset: 0x0000487C
		public int YResolution
		{
			get
			{
				return this._YResolution;
			}
			set
			{
				this._YResolution = value;
			}
		}

		/// <summary>Gets or sets the position of the first byte of image data. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The position of the first byte of image data. This can be 0 if your file does not have a header.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="E:Leadtools.Codecs.RasterCodecs.LoadInformation">RasterCodecs.LoadInformation</see>.</example>
		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x060004E3 RID: 1251 RVA: 0x00005490 File Offset: 0x00004890
		// (set) Token: 0x060004E4 RID: 1252 RVA: 0x000054A8 File Offset: 0x000048A8
		public long Offset
		{
			get
			{
				return (long)((int)this._Offset);
			}
			set
			{
				this._Offset = value;
			}
		}

		/// <summary>Gets the palette for uncompressed data that is 8 bits per pixel or less. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <returns>An array of <see cref="T:Leadtools.RasterColor" /> object that represents the palette for uncompressed data that is 8 bits per
		///       pixel or less.</returns>
		/// <remarks>
		///       The first 1 &gt;&gt; <see cref="P:Leadtools.Codecs.CodecsLoadInformationEventArgs.BitsPerPixel" /> entries in this palette is used.
		///       </remarks>
		/// <example>For an example, refer to <see cref="E:Leadtools.Codecs.RasterCodecs.LoadInformation">RasterCodecs.LoadInformation</see>.</example>
		// Token: 0x060004E5 RID: 1253 RVA: 0x00005A18 File Offset: 0x00004E18
		public RasterColor[] GetPalette()
		{
			return this._palette;
		}

		/// <summary>Sets the palette for uncompressed data that is 8 bits per pixel or less. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="palette">An array of <see cref="T:Leadtools.RasterColor" /> object that represents the palette for uncompressed data that
		///       is 8 bits per pixel or less.</param>
		/// <remarks>
		///       Fill in the first 1 &gt;&gt; <see cref="P:Leadtools.Codecs.CodecsLoadInformationEventArgs.BitsPerPixel" /> entries in this palette.
		///       </remarks>
		/// <example>For an example, refer to <see cref="E:Leadtools.Codecs.RasterCodecs.LoadInformation">RasterCodecs.LoadInformation</see>.</example>
		// Token: 0x060004E6 RID: 1254 RVA: 0x00005A2C File Offset: 0x00004E2C
		public void SetPalette(RasterColor[] palette)
		{
			if (palette != null && palette.Length > 256)
			{
				throw new ArgumentOutOfRangeException("palette", "Must be either null or an array of 256 or less values");
			}
			this._palette = palette;
			bool flag = palette != null;
			uint num = this._Flags;
			if (flag)
			{
				num |= 4096U;
			}
			else
			{
				num &= 4294963199U;
			}
			this._Flags = num;
		}

		/// <summary>Gets an array of integer values that represent RGB color masks. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <returns>An array of 3 integers as follows: ColorMask[0] is the red mask; ColorMask[1] is the green mask;
		///       ColorMask[2] is the blue mask.</returns>
		/// <remarks>
		///   <para>The color mask is valid only if <see cref="P:Leadtools.Codecs.CodecsLoadInformationEventArgs.Format" /> is set to <see cref="T:Leadtools.RasterImageFormat">RasterImageFormat.RawBitfields</see>.</para>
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
		/// <noexample />
		// Token: 0x060004E7 RID: 1255 RVA: 0x00005A88 File Offset: 0x00004E88
		public RasterColor[] GetColorMask()
		{
			return this._colorMask;
		}

		/// <summary>Sets the array of integer values that represent RGB color masks. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="colorMask">An array of 3 integers as follows: ColorMask[0] is the red mask; ColorMask[1] is the green mask;
		///       ColorMask[2] is the blue mask.</param>
		/// <remarks>
		///   <para>The color mask is valid only if <see cref="P:Leadtools.Codecs.CodecsLoadInformationEventArgs.Format" /> is set to <see cref="T:Leadtools.RasterImageFormat">RasterImageFormat.RawBitfields</see>.</para>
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
		/// <example>For an example, refer to <see cref="E:Leadtools.Codecs.RasterCodecs.LoadInformation">RasterCodecs.LoadInformation</see>.</example>
		// Token: 0x060004E8 RID: 1256 RVA: 0x00005A9C File Offset: 0x00004E9C
		public void SetColorMask(RasterColor[] colorMask)
		{
			if (colorMask != null && colorMask.Length != 3)
			{
				throw new ArgumentOutOfRangeException("colorMask", "Must be either null or an array of 3 values");
			}
			this._colorMask = colorMask;
		}

		/// <summary>Gets or sets the size of the data strip before it is decompressed. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The size of the data strip before it is decompressed.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="E:Leadtools.Codecs.RasterCodecs.LoadInformation">RasterCodecs.LoadInformation</see>.</example>
		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x060004E9 RID: 1257 RVA: 0x000054BC File Offset: 0x000048BC
		// (set) Token: 0x060004EA RID: 1258 RVA: 0x000054D0 File Offset: 0x000048D0
		public int StripSize
		{
			get
			{
				return (int)this._uStripSize;
			}
			set
			{
				this._uStripSize = (uint)value;
			}
		}

		/// <summary>Gets or sets the photometric interpolation for the load process. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>
		///   <para>The photometric interpolation for the load process. Possible values are:</para>
		///   <para>When <see cref="P:Leadtools.Codecs.CodecsLoadInformationEventArgs.Format" /> is one of the following:</para>
		///   <para>
		///     <list type="bullet">
		///       <item>
		///         <description>
		///           <see cref="T:Leadtools.RasterImageFormat">RasterImageFormat.RawCcitt</see>
		///         </description>
		///       </item>
		///       <item>
		///         <description>
		///           <see cref="T:Leadtools.RasterImageFormat">RasterImageFormat.FaxG31Dim</see>
		///         </description>
		///       </item>
		///       <item>
		///         <description>
		///           <see cref="T:Leadtools.RasterImageFormat">RasterImageFormat.FaxG32Dim</see>
		///         </description>
		///       </item>
		///       <item>
		///         <description>
		///           <see cref="T:Leadtools.RasterImageFormat">RasterImageFormat.FaxG4</see>
		///         </description>
		///       </item>
		///     </list>
		///   </para>
		///   <para>The value of <see cref="P:Leadtools.Codecs.CodecsLoadInformationEventArgs.PhotoInterpolation" /> is as follows:</para>
		///   <para>
		///     <list type="table">
		///       <listheader>
		///         <term>Value</term>
		///         <description>Meaning</description>
		///       </listheader>
		///       <item>
		///         <term>
		///           <see cref="T:Leadtools.Codecs.CodecsPhotoInterpolation">CodecsPhotoInterpolation.WhiteIsZero</see>
		///         </term>
		///         <description>White is zero</description>
		///       </item>
		///       <item>
		///         <term>
		///           <see cref="T:Leadtools.Codecs.CodecsPhotoInterpolation">CodecsPhotoInterpolation.BlackIsZero</see>
		///         </term>
		///         <description>Black is zero</description>
		///       </item>
		///     </list>
		///   </para>
		///   <para>When <see cref="P:Leadtools.Codecs.CodecsLoadInformationEventArgs.Format" /> is <see cref="T:Leadtools.RasterImageFormat">RasterImageFormat.RawPackBits</see>, the value of
		///       <see cref="P:Leadtools.Codecs.CodecsLoadInformationEventArgs.PhotoInterpolation" /> is as follows:</para>
		///   <para>
		///     <list type="table">
		///       <listheader>
		///         <term>Value</term>
		///         <description>Meaning</description>
		///       </listheader>
		///       <item>
		///         <term>
		///           <see cref="T:Leadtools.Codecs.CodecsPhotoInterpolation">CodecsPhotoInterpolation.NoColorMap</see>
		///         </term>
		///         <description>There is no color map (RGB)</description>
		///       </item>
		///       <item>
		///         <term>
		///           <see cref="T:Leadtools.Codecs.CodecsPhotoInterpolation">CodecsPhotoInterpolation.Cmyk</see>
		///         </term>
		///         <description>Separated CMYK</description>
		///       </item>
		///       <item>
		///         <term>
		///           <see cref="T:Leadtools.Codecs.CodecsPhotoInterpolation">CodecsPhotoInterpolation.YcbCr</see>
		///         </term>
		///         <description>YC b C r color space</description>
		///       </item>
		///       <item>
		///         <term>
		///           <see cref="T:Leadtools.Codecs.CodecsPhotoInterpolation">CodecsPhotoInterpolation.CieLab</see>
		///         </term>
		///         <description>1976 CIE L*a*b</description>
		///       </item>
		///     </list>
		///   </para>
		/// </value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="E:Leadtools.Codecs.RasterCodecs.LoadInformation">RasterCodecs.LoadInformation</see>.</example>
		// Token: 0x1700009F RID: 159
		// (get) Token: 0x060004EB RID: 1259 RVA: 0x000054E4 File Offset: 0x000048E4
		// (set) Token: 0x060004EC RID: 1260 RVA: 0x000054F8 File Offset: 0x000048F8
		public CodecsPhotoInterpolation PhotoInterpolation
		{
			get
			{
				return (CodecsPhotoInterpolation)this._nPhotoInt;
			}
			set
			{
				this._nPhotoInt = (int)value;
			}
		}

		/// <summary>Gets or sets the planar configuration. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>
		///   <para>The planar configuration. This value is used only if <see cref="P:Leadtools.Codecs.CodecsLoadInformationEventArgs.Format" /> is
		///       <see cref="T:Leadtools.RasterImageFormat">RasterImageFormat.RawPackBits</see>. Otherwise, it is ignored. Possible values are</para>
		///   <para>
		///     <list type="table">
		///       <listheader>
		///         <term>Value</term>
		///         <description>Meaning</description>
		///       </listheader>
		///       <item>
		///         <term>
		///           <see cref="T:Leadtools.Codecs.CodecsPlanarConfiguration">CodecsPlanarConfiguration.Chunky</see>
		///         </term>
		///         <description>Chunky</description>
		///       </item>
		///       <item>
		///         <term>
		///           <see cref="T:Leadtools.Codecs.CodecsPlanarConfiguration">CodecsPlanarConfiguration.PlanarFormat</see>
		///         </term>
		///         <description>Planar format</description>
		///       </item>
		///     </list>
		///   </para>
		/// </value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="E:Leadtools.Codecs.RasterCodecs.LoadInformation">RasterCodecs.LoadInformation</see>.</example>
		// Token: 0x1700009E RID: 158
		// (get) Token: 0x060004ED RID: 1261 RVA: 0x0000550C File Offset: 0x0000490C
		// (set) Token: 0x060004EE RID: 1262 RVA: 0x00005520 File Offset: 0x00004920
		public CodecsPlanarConfiguration PlanarConfiguration
		{
			get
			{
				return (CodecsPlanarConfiguration)this._nPlanarConfig;
			}
			set
			{
				this._nPlanarConfig = (int)value;
			}
		}

		/// <summary>Gets or sets the byte order for the load process. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The byte order for the load process.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="E:Leadtools.Codecs.RasterCodecs.LoadInformation">RasterCodecs.LoadInformation</see>.</example>
		// Token: 0x1700009D RID: 157
		// (get) Token: 0x060004EF RID: 1263 RVA: 0x00005AC8 File Offset: 0x00004EC8
		// (set) Token: 0x060004F0 RID: 1264 RVA: 0x00005B10 File Offset: 0x00004F10
		public RasterByteOrder Order
		{
			get
			{
				uint flags = this._Flags;
				if ((((flags & 2U) == 2U) ? 1 : 0) != 0)
				{
					return RasterByteOrder.Rgb;
				}
				if ((((flags & 16384U) == 16384U) ? 1 : 0) != 0)
				{
					return RasterByteOrder.Gray;
				}
				return ((((flags & 65536U) == 65536U) ? 1 : 0) != 0) ? RasterByteOrder.Romm : RasterByteOrder.Bgr;
			}
			set
			{
				uint num = this._Flags & 4294885373U;
				this._Flags = num;
				if (value != RasterByteOrder.Rgb)
				{
					if (value != RasterByteOrder.Gray)
					{
						if (value == RasterByteOrder.Romm)
						{
							this._Flags = (num | 65536U);
						}
					}
					else
					{
						this._Flags = (num | 16384U);
					}
				}
				else
				{
					this._Flags = (num | 2U);
				}
			}
		}

		/// <summary>Gets or sets the view perspective for the load process. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The view perspective for the load process.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="E:Leadtools.Codecs.RasterCodecs.LoadInformation">RasterCodecs.LoadInformation</see>.</example>
		// Token: 0x1700009C RID: 156
		// (get) Token: 0x060004F1 RID: 1265 RVA: 0x00005B64 File Offset: 0x00004F64
		// (set) Token: 0x060004F2 RID: 1266 RVA: 0x00005BEC File Offset: 0x00004FEC
		public RasterViewPerspective ViewPerspective
		{
			get
			{
				uint flags = this._Flags;
				if ((((flags & 1U) == 1U) ? 1 : 0) != 0)
				{
					return RasterViewPerspective.TopLeft;
				}
				if ((((flags & 16U) == 16U) ? 1 : 0) != 0)
				{
					return RasterViewPerspective.TopLeft90;
				}
				if ((((flags & 32U) == 32U) ? 1 : 0) != 0)
				{
					return RasterViewPerspective.TopLeft270;
				}
				if ((((flags & 128U) == 128U) ? 1 : 0) != 0)
				{
					return RasterViewPerspective.TopLeft180;
				}
				if ((((flags & 256U) == 256U) ? 1 : 0) != 0)
				{
					return RasterViewPerspective.BottomLeft90;
				}
				if ((((flags & 512U) == 512U) ? 1 : 0) != 0)
				{
					return RasterViewPerspective.BottomLeft180;
				}
				return ((((flags & 1024U) == 1024U) ? 1 : 0) != 0) ? RasterViewPerspective.BottomLeft270 : RasterViewPerspective.BottomLeft;
			}
			set
			{
				uint num = this._Flags & 4294965326U;
				this._Flags = num;
				switch (value)
				{
				case RasterViewPerspective.TopLeft:
					this._Flags = (num | 1U);
					break;
				case RasterViewPerspective.BottomLeft180:
					this._Flags = (num | 512U);
					break;
				case RasterViewPerspective.TopLeft180:
					this._Flags = (num | 128U);
					break;
				case RasterViewPerspective.BottomLeft90:
					this._Flags = (num | 256U);
					break;
				case RasterViewPerspective.TopLeft90:
					this._Flags = (num | 16U);
					break;
				case RasterViewPerspective.BottomLeft270:
					this._Flags = (num | 1024U);
					break;
				case RasterViewPerspective.TopLeft270:
					this._Flags = (num | 32U);
					break;
				}
			}
		}

		/// <summary>Gets or sets a value that determines if the image is black-on-white or white on black. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true if the image is white-on-black, false if the image is black on white.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="E:Leadtools.Codecs.RasterCodecs.LoadInformation">RasterCodecs.LoadInformation</see>.</example>
		// Token: 0x1700009B RID: 155
		// (get) Token: 0x060004F3 RID: 1267 RVA: 0x00005534 File Offset: 0x00004934
		// (set) Token: 0x060004F4 RID: 1268 RVA: 0x00005550 File Offset: 0x00004950
		public bool WhiteOnBlack
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((this._Flags & 4U) == 4U) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				uint num = this._Flags;
				if (value)
				{
					num |= 4U;
				}
				else
				{
					num &= 4294967291U;
				}
				this._Flags = num;
			}
		}

		/// <summary>Gets or sets a value specifying whether the image data was saved with least significant bit first or last. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true if the image data was saved LSB, false if the image data was saved MSB.</value>
		/// <remarks>
		///       This property is used when loading raw data and some formats that support motorola byte order.
		///       </remarks>
		/// <example>For an example, refer to <see cref="E:Leadtools.Codecs.RasterCodecs.LoadInformation">RasterCodecs.LoadInformation</see>.</example>
		// Token: 0x1700009A RID: 154
		// (get) Token: 0x060004F5 RID: 1269 RVA: 0x0000557C File Offset: 0x0000497C
		// (set) Token: 0x060004F6 RID: 1270 RVA: 0x00005598 File Offset: 0x00004998
		public bool LeastSignificantBitFirst
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((this._Flags & 8U) == 8U) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				uint num = this._Flags;
				if (value)
				{
					num |= 8U;
				}
				else
				{
					num &= 4294967287U;
				}
				this._Flags = num;
			}
		}

		/// <summary>Gets or sets a value that determines whether each line is reversed (mirrored). <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true if each line is reversed (mirrored), otherwise false.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="E:Leadtools.Codecs.RasterCodecs.LoadInformation">RasterCodecs.LoadInformation</see>.</example>
		// Token: 0x17000099 RID: 153
		// (get) Token: 0x060004F7 RID: 1271 RVA: 0x000055C4 File Offset: 0x000049C4
		// (set) Token: 0x060004F8 RID: 1272 RVA: 0x000055E0 File Offset: 0x000049E0
		public bool Reverse
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((this._Flags & 64U) == 64U) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				uint num = this._Flags;
				if (value)
				{
					num |= 64U;
				}
				else
				{
					num &= 4294967231U;
				}
				this._Flags = num;
			}
		}

		/// <summary>Gets or sets a value indicating whether the image data was saved padded to 4-byte boundary. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true if the data was padded to 4-byte boundary, false otherwise.</value>
		/// <remarks>
		///       This property is used when loading raw data.
		///       </remarks>
		/// <example>For an example, refer to <see cref="E:Leadtools.Codecs.RasterCodecs.LoadInformation">RasterCodecs.LoadInformation</see>.</example>
		// Token: 0x17000098 RID: 152
		// (get) Token: 0x060004F9 RID: 1273 RVA: 0x0000560C File Offset: 0x00004A0C
		// (set) Token: 0x060004FA RID: 1274 RVA: 0x00005630 File Offset: 0x00004A30
		public bool Pad4
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((this._Flags & 2048U) == 2048U) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				uint num = this._Flags;
				if (value)
				{
					num |= 2048U;
				}
				else
				{
					num &= 4294965247U;
				}
				this._Flags = num;
			}
		}

		/// <summary>Gets or sets a value that determines whether or not image data is in Motorola byte order. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true if image data is in Motorola byte order, false if in Intel byte order.</value>
		/// <remarks>
		///       Valid only for 16, 48 and 64-bit image data.
		///       </remarks>
		/// <example>For an example, refer to <see cref="E:Leadtools.Codecs.RasterCodecs.LoadInformation">RasterCodecs.LoadInformation</see>.</example>
		// Token: 0x17000097 RID: 151
		// (get) Token: 0x060004FB RID: 1275 RVA: 0x00005660 File Offset: 0x00004A60
		// (set) Token: 0x060004FC RID: 1276 RVA: 0x00005684 File Offset: 0x00004A84
		public bool MotorolaOrder
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((this._Flags & 32768U) == 32768U) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				uint num = this._Flags;
				if (value)
				{
					num |= 32768U;
				}
				else
				{
					num &= 4294934527U;
				}
				this._Flags = num;
			}
		}

		/// <summary>Gets or sets a value that determines whether or not the image data is signed. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>true if image data is signed, false if it is not.</value>
		/// <noremarks />
		/// <noexample />
		// Token: 0x17000096 RID: 150
		// (get) Token: 0x060004FD RID: 1277 RVA: 0x000056B4 File Offset: 0x00004AB4
		// (set) Token: 0x060004FE RID: 1278 RVA: 0x000056D8 File Offset: 0x00004AD8
		public bool Signed
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((this._Flags & 131072U) == 131072U) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				uint num = this._Flags;
				if (value)
				{
					num |= 131072U;
				}
				else
				{
					num &= 4294836223U;
				}
				this._Flags = num;
			}
		}

		// Token: 0x040006D4 RID: 1748
		private Stream _stream;

		// Token: 0x040006D5 RID: 1749
		private RasterColor[] _palette;

		// Token: 0x040006D6 RID: 1750
		private RasterColor[] _colorMask;

		// Token: 0x040006D7 RID: 1751
		private int _Format;

		// Token: 0x040006D8 RID: 1752
		private int _Width;

		// Token: 0x040006D9 RID: 1753
		private int _Height;

		// Token: 0x040006DA RID: 1754
		private int _BitsPerPixel;

		// Token: 0x040006DB RID: 1755
		private int _XResolution;

		// Token: 0x040006DC RID: 1756
		private int _YResolution;

		// Token: 0x040006DD RID: 1757
		private long _Offset;

		// Token: 0x040006DE RID: 1758
		private uint _Flags;

		// Token: 0x040006DF RID: 1759
		private uint _uStripSize;

		// Token: 0x040006E0 RID: 1760
		private int _nPhotoInt;

		// Token: 0x040006E1 RID: 1761
		private int _nPlanarConfig;
	}
}
