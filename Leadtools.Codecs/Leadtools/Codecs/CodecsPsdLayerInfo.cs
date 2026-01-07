using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Leadtools.Internal;

namespace Leadtools.Codecs
{
	/// <summary>Describes the layer position within a PSD file. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
	/// <remarks>
	///       For more information on PSD layers, refer to the FILE FORMATS SPECIFICATION from Adobe.
	///       </remarks>
	/// <example>
	///       For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.LoadPsdLayer(System.String,System.Int32,Leadtools.Codecs.CodecsLoadByteOrder,System.Int32,Leadtools.Codecs.CodecsPsdLayerInfo)">RasterCodecs.LoadPsdLayer</see> and
	///       <see cref="M:Leadtools.Codecs.RasterCodecs.SavePsdWithLayers(Leadtools.RasterImage,System.String,System.Int32,Leadtools.RasterImage,Leadtools.Codecs.CodecsPsdLayerInfo[])">RasterCodecs.SavePsdWithLayers</see>.
	///       </example>
	// Token: 0x0200020C RID: 524
	public class CodecsPsdLayerInfo
	{
		/// <summary>Initializes a new instance of the <see cref="T:Leadtools.Codecs.CodecsPsdLayerInfo" /> class. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <noremarks />
		/// <example>
		///       For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.LoadPsdLayer(System.String,System.Int32,Leadtools.Codecs.CodecsLoadByteOrder,System.Int32,Leadtools.Codecs.CodecsPsdLayerInfo)">RasterCodecs.LoadPsdLayer</see> and
		///       <see cref="M:Leadtools.Codecs.RasterCodecs.SavePsdWithLayers(Leadtools.RasterImage,System.String,System.Int32,Leadtools.RasterImage,Leadtools.Codecs.CodecsPsdLayerInfo[])">RasterCodecs.SavePsdWithLayers</see>.
		///       </example>
		// Token: 0x06000520 RID: 1312 RVA: 0x00006160 File Offset: 0x00005560
		public CodecsPsdLayerInfo()
		{
			this._left = 0;
			this._top = 0;
			this._opacity = 0;
			this._clipping = 0;
			this._blendModeKey = new byte[4];
			this._name = string.Empty;
			this._loadMaskImage = true;
			this._maskImage = null;
			this._transparencyProtected = false;
			this._visible = false;
			this._obsolete = false;
			this._psd5OrLater = false;
		}

		// Token: 0x06000521 RID: 1313 RVA: 0x000061D0 File Offset: 0x000055D0
		internal unsafe void ToUnmanaged(IntPtr value)
		{
			_LAYERINFO* ptr = (_LAYERINFO*)value.ToPointer();
			*(int*)ptr = 550;
			*(int*)(ptr + 4L / (long)sizeof(_LAYERINFO)) = this._left;
			*(int*)(ptr + 8L / (long)sizeof(_LAYERINFO)) = this._top;
			*(byte*)(ptr + 12L / (long)sizeof(_LAYERINFO)) = this._opacity;
			*(byte*)(ptr + 13L / (long)sizeof(_LAYERINFO)) = this._clipping;
			int num = 0;
			byte[] blendModeKey = this._blendModeKey;
			if (0 < blendModeKey.Length)
			{
				_LAYERINFO* ptr2 = ptr + 14L / (long)sizeof(_LAYERINFO);
				do
				{
					*(byte*)ptr2 = blendModeKey[num];
					num++;
					ptr2 += 1L / (long)sizeof(_LAYERINFO);
					blendModeKey = this._blendModeKey;
				}
				while (num < blendModeKey.Length);
			}
			*(long*)(ptr + 18L / (long)sizeof(_LAYERINFO)) = 0L;
			_LAYERINFO* ptr3 = ptr + 26L / (long)sizeof(_LAYERINFO);
			LtSystemExports.L_MemorySet((void*)ptr3, 0, 520UL);
			if (this._name != null && this._name.Length > 0)
			{
				ref byte ptr4 = this._name;
				if (ref ptr4 != null)
				{
					ptr4 = (ulong)RuntimeHelpers.OffsetToStringData + ref ptr4;
				}
				ref char char_u0020modopt(IsConst)& = ref ptr4;
				try
				{
					char* ptr5 = ref char_u0020modopt(IsConst)&;
					<Module>.wcsncpy_s((char*)ptr3, 260UL, (char*)ptr5, (ulong)((long)Math.Min(259, this._name.Length)));
				}
				catch
				{
					throw;
				}
			}
			*(int*)(ptr + 546L / (long)sizeof(_LAYERINFO)) = 0;
			if (this._transparencyProtected)
			{
				*(int*)(ptr + 546L / (long)sizeof(_LAYERINFO)) = 1;
			}
			if (this._visible)
			{
				*(int*)(ptr + 546L / (long)sizeof(_LAYERINFO)) = (*(int*)(ptr + 546L / (long)sizeof(_LAYERINFO)) | 2);
			}
			if (this._obsolete)
			{
				*(int*)(ptr + 546L / (long)sizeof(_LAYERINFO)) = (*(int*)(ptr + 546L / (long)sizeof(_LAYERINFO)) | 4);
			}
			if (this._psd5OrLater)
			{
				*(int*)(ptr + 546L / (long)sizeof(_LAYERINFO)) = (*(int*)(ptr + 546L / (long)sizeof(_LAYERINFO)) | 8);
			}
		}

		// Token: 0x06000522 RID: 1314 RVA: 0x00006380 File Offset: 0x00005780
		internal unsafe void FromUnmanaged(IntPtr value)
		{
			_LAYERINFO* ptr = (_LAYERINFO*)value.ToPointer();
			this._left = *(int*)(ptr + 4L / (long)sizeof(_LAYERINFO));
			this._top = *(int*)(ptr + 8L / (long)sizeof(_LAYERINFO));
			this._opacity = *(byte*)(ptr + 12L / (long)sizeof(_LAYERINFO));
			this._clipping = *(byte*)(ptr + 13L / (long)sizeof(_LAYERINFO));
			int num = 0;
			if (0 < this._blendModeKey.Length)
			{
				_LAYERINFO* ptr2 = ptr + 14L / (long)sizeof(_LAYERINFO);
				do
				{
					this._blendModeKey[num] = *(byte*)ptr2;
					num++;
					ptr2 += 1L / (long)sizeof(_LAYERINFO);
				}
				while (num < this._blendModeKey.Length);
			}
			if (this._loadMaskImage)
			{
				ulong num2 = (ulong)(*(long*)(ptr + 18L / (long)sizeof(_LAYERINFO)));
				if (num2 != 0UL && (*(num2 + 48UL) & 1) != 0)
				{
					IntPtr bitmapHandle = new IntPtr(num2);
					this._maskImage = RasterImage.CreateFromBitmapHandle(bitmapHandle);
				}
			}
			this._name = new string((char*)(ptr + 26L / (long)sizeof(_LAYERINFO)));
			int transparencyProtected = ((*(int*)(ptr + 546L / (long)sizeof(_LAYERINFO)) & 1) == 1) ? 1 : 0;
			this._transparencyProtected = (transparencyProtected != 0);
			int visible = ((*(int*)(ptr + 546L / (long)sizeof(_LAYERINFO)) & 2) == 2) ? 1 : 0;
			this._visible = (visible != 0);
			int obsolete = ((*(int*)(ptr + 546L / (long)sizeof(_LAYERINFO)) & 4) == 4) ? 1 : 0;
			this._obsolete = (obsolete != 0);
			int psd5OrLater = ((*(int*)(ptr + 546L / (long)sizeof(_LAYERINFO)) & 8) == 8) ? 1 : 0;
			this._psd5OrLater = (psd5OrLater != 0);
		}

		/// <summary>Left layer position. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>An integer value that represents the left postion of this <see cref="T:Leadtools.Codecs.CodecsPsdLayerInfo" /></value>
		/// <remarks>
		///       For more information, refer to the FILE FORMATS SPECIFICATION from Adobe.
		///       </remarks>
		/// <example>
		///       For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.LoadPsdLayer(System.String,System.Int32,Leadtools.Codecs.CodecsLoadByteOrder,System.Int32,Leadtools.Codecs.CodecsPsdLayerInfo)">RasterCodecs.LoadPsdLayer</see> and
		///       <see cref="M:Leadtools.Codecs.RasterCodecs.SavePsdWithLayers(Leadtools.RasterImage,System.String,System.Int32,Leadtools.RasterImage,Leadtools.Codecs.CodecsPsdLayerInfo[])">RasterCodecs.SavePsdWithLayers</see>.
		///       </example>
		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x06000523 RID: 1315 RVA: 0x00005FE4 File Offset: 0x000053E4
		// (set) Token: 0x06000524 RID: 1316 RVA: 0x00005FF8 File Offset: 0x000053F8
		public int Left
		{
			get
			{
				return this._left;
			}
			set
			{
				this._left = value;
			}
		}

		/// <summary>Top layer position. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>An integer value that represents the top postion of this <see cref="T:Leadtools.Codecs.CodecsPsdLayerInfo" /></value>
		/// <remarks>
		///       For more information, refer to the FILE FORMATS SPECIFICATION from Adobe.
		///       </remarks>
		/// <example>
		///       For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.LoadPsdLayer(System.String,System.Int32,Leadtools.Codecs.CodecsLoadByteOrder,System.Int32,Leadtools.Codecs.CodecsPsdLayerInfo)">RasterCodecs.LoadPsdLayer</see> and
		///       <see cref="M:Leadtools.Codecs.RasterCodecs.SavePsdWithLayers(Leadtools.RasterImage,System.String,System.Int32,Leadtools.RasterImage,Leadtools.Codecs.CodecsPsdLayerInfo[])">RasterCodecs.SavePsdWithLayers</see>.
		///       </example>
		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x06000525 RID: 1317 RVA: 0x0000600C File Offset: 0x0000540C
		// (set) Token: 0x06000526 RID: 1318 RVA: 0x00006020 File Offset: 0x00005420
		public int Top
		{
			get
			{
				return this._top;
			}
			set
			{
				this._top = value;
			}
		}

		/// <summary>Opacity value of the layer. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>Possible values are between 0 and 255, where a value of 0 is completely transparent and a value of 255 is
		///       completely opaque.</value>
		/// <remarks>
		///       For more information, refer to the FILE FORMATS SPECIFICATION from Adobe.
		///       </remarks>
		/// <example>
		///       For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.LoadPsdLayer(System.String,System.Int32,Leadtools.Codecs.CodecsLoadByteOrder,System.Int32,Leadtools.Codecs.CodecsPsdLayerInfo)">RasterCodecs.LoadPsdLayer</see> and
		///       <see cref="M:Leadtools.Codecs.RasterCodecs.SavePsdWithLayers(Leadtools.RasterImage,System.String,System.Int32,Leadtools.RasterImage,Leadtools.Codecs.CodecsPsdLayerInfo[])">RasterCodecs.SavePsdWithLayers</see>.
		///       </example>
		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x06000527 RID: 1319 RVA: 0x00006034 File Offset: 0x00005434
		// (set) Token: 0x06000528 RID: 1320 RVA: 0x00006048 File Offset: 0x00005448
		public byte Opacity
		{
			get
			{
				return this._opacity;
			}
			set
			{
				this._opacity = value;
			}
		}

		/// <summary>Clipping value for the layer. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>A value of 0 represents base. A value of 1 represents non-base.</value>
		/// <remarks>
		///       For more information, refer to the FILE FORMATS SPECIFICATION from Adobe.
		///       </remarks>
		/// <example>
		///       For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.LoadPsdLayer(System.String,System.Int32,Leadtools.Codecs.CodecsLoadByteOrder,System.Int32,Leadtools.Codecs.CodecsPsdLayerInfo)">RasterCodecs.LoadPsdLayer</see> and
		///       <see cref="M:Leadtools.Codecs.RasterCodecs.SavePsdWithLayers(Leadtools.RasterImage,System.String,System.Int32,Leadtools.RasterImage,Leadtools.Codecs.CodecsPsdLayerInfo[])">RasterCodecs.SavePsdWithLayers</see>.
		///       </example>
		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x06000529 RID: 1321 RVA: 0x0000605C File Offset: 0x0000545C
		// (set) Token: 0x0600052A RID: 1322 RVA: 0x00006070 File Offset: 0x00005470
		public byte Clipping
		{
			get
			{
				return this._clipping;
			}
			set
			{
				this._clipping = value;
			}
		}

		/// <summary>Gets the blend mode key for the layer. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>
		///   <para>A four byte character array that represents the blend mode key for the layer. Possible values are:</para>
		///   <para>
		///     <list type="table">
		///       <listheader>
		///         <term>Value</term>
		///         <description>Meaning</description>
		///       </listheader>
		///       <item>
		///         <term>'norm'</term>
		///         <description>Normal.</description>
		///       </item>
		///       <item>
		///         <term>'dark'</term>
		///         <description>Darken.</description>
		///       </item>
		///       <item>
		///         <term>'lite'</term>
		///         <description>Lighten.</description>
		///       </item>
		///       <item>
		///         <term>'hue '</term>
		///         <description>Hue.</description>
		///       </item>
		///       <item>
		///         <term>'sat '</term>
		///         <description>Saturation.</description>
		///       </item>
		///       <item>
		///         <term>'colr'</term>
		///         <description>Color.</description>
		///       </item>
		///       <item>
		///         <term>'lum '</term>
		///         <description>Luminosity.</description>
		///       </item>
		///       <item>
		///         <term>'mul '</term>
		///         <description>Multiply.</description>
		///       </item>
		///       <item>
		///         <term>'scrn'</term>
		///         <description>Screen.</description>
		///       </item>
		///       <item>
		///         <term>'diss'</term>
		///         <description>Dissolve.</description>
		///       </item>
		///       <item>
		///         <term>'over'</term>
		///         <description>Overlay.</description>
		///       </item>
		///       <item>
		///         <term>'hLit'</term>
		///         <description>Hard light.</description>
		///       </item>
		///       <item>
		///         <term>sLit'</term>
		///         <description>Soft light.</description>
		///       </item>
		///       <item>
		///         <term>'diff'</term>
		///         <description>Difference.</description>
		///       </item>
		///       <item>
		///         <term>'smud'</term>
		///         <description>Exclusion.</description>
		///       </item>
		///       <item>
		///         <term>'div '</term>
		///         <description>Dodge.</description>
		///       </item>
		///       <item>
		///         <term>'idiv'</term>
		///         <description>Color burn.</description>
		///       </item>
		///     </list>
		///   </para>
		/// </value>
		/// <remarks>
		///       For more information, refer to the FILE FORMATS SPECIFICATION from Adobe.
		///       </remarks>
		/// <example>
		///       For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.LoadPsdLayer(System.String,System.Int32,Leadtools.Codecs.CodecsLoadByteOrder,System.Int32,Leadtools.Codecs.CodecsPsdLayerInfo)">RasterCodecs.LoadPsdLayer</see> and
		///       <see cref="M:Leadtools.Codecs.RasterCodecs.SavePsdWithLayers(Leadtools.RasterImage,System.String,System.Int32,Leadtools.RasterImage,Leadtools.Codecs.CodecsPsdLayerInfo[])">RasterCodecs.SavePsdWithLayers</see>.
		///       </example>
		// Token: 0x0600052B RID: 1323 RVA: 0x00006084 File Offset: 0x00005484
		public byte[] GetBlendModeKey()
		{
			return this._blendModeKey;
		}

		/// <summary>Sets the blend mode key for the layer. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <param name="blendModeKey">
		///   <para>A four byte character array that represents the blend mode key for the layer. Possible values are:</para>
		///   <para>
		///     <list type="table">
		///       <listheader>
		///         <term>Value</term>
		///         <description>Meaning</description>
		///       </listheader>
		///       <item>
		///         <term>'norm'</term>
		///         <description>Normal.</description>
		///       </item>
		///       <item>
		///         <term>'dark'</term>
		///         <description>Darken.</description>
		///       </item>
		///       <item>
		///         <term>'lite'</term>
		///         <description>Lighten.</description>
		///       </item>
		///       <item>
		///         <term>'hue '</term>
		///         <description>Hue.</description>
		///       </item>
		///       <item>
		///         <term>'sat '</term>
		///         <description>Saturation.</description>
		///       </item>
		///       <item>
		///         <term>'colr'</term>
		///         <description>Color.</description>
		///       </item>
		///       <item>
		///         <term>'lum '</term>
		///         <description>Luminosity.</description>
		///       </item>
		///       <item>
		///         <term>'mul '</term>
		///         <description>Multiply.</description>
		///       </item>
		///       <item>
		///         <term>'scrn'</term>
		///         <description>Screen.</description>
		///       </item>
		///       <item>
		///         <term>'diss'</term>
		///         <description>Dissolve.</description>
		///       </item>
		///       <item>
		///         <term>'over'</term>
		///         <description>Overlay.</description>
		///       </item>
		///       <item>
		///         <term>'hLit'</term>
		///         <description>Hard light.</description>
		///       </item>
		///       <item>
		///         <term>sLit'</term>
		///         <description>Soft light.</description>
		///       </item>
		///       <item>
		///         <term>'diff'</term>
		///         <description>Difference.</description>
		///       </item>
		///       <item>
		///         <term>'smud'</term>
		///         <description>Exclusion.</description>
		///       </item>
		///       <item>
		///         <term>'div '</term>
		///         <description>Dodge.</description>
		///       </item>
		///       <item>
		///         <term>'idiv'</term>
		///         <description>Color burn.</description>
		///       </item>
		///     </list>
		///   </para>
		/// </param>
		/// <remarks>
		///       For more information, refer to the FILE FORMATS SPECIFICATION from Adobe.
		///       </remarks>
		/// <example>
		///       For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.LoadPsdLayer(System.String,System.Int32,Leadtools.Codecs.CodecsLoadByteOrder,System.Int32,Leadtools.Codecs.CodecsPsdLayerInfo)">RasterCodecs.LoadPsdLayer</see> and
		///       <see cref="M:Leadtools.Codecs.RasterCodecs.SavePsdWithLayers(Leadtools.RasterImage,System.String,System.Int32,Leadtools.RasterImage,Leadtools.Codecs.CodecsPsdLayerInfo[])">RasterCodecs.SavePsdWithLayers</see>.
		///       </example>
		// Token: 0x0600052C RID: 1324 RVA: 0x000064AC File Offset: 0x000058AC
		public void SetBlendModeKey(byte[] blendModeKey)
		{
			if (blendModeKey == null)
			{
				throw new ArgumentNullException("blendModeKey");
			}
			if (blendModeKey.Length != 4)
			{
				throw new ArgumentException("Must be an array of 4 elements", "blendModeKey");
			}
			this._blendModeKey = blendModeKey;
		}

		/// <summary>Determines whether to load the mask image when loading PSD files with <see cref="M:Leadtools.Codecs.RasterCodecs.LoadPsdLayer(System.String,System.Int32,Leadtools.Codecs.CodecsLoadByteOrder,System.Int32,Leadtools.Codecs.CodecsPsdLayerInfo)">RasterCodecs.LoadPsdLayer</see>. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>true load to load the mask image when loading PSD files with <see cref="M:Leadtools.Codecs.RasterCodecs.LoadPsdLayer(System.String,System.Int32,Leadtools.Codecs.CodecsLoadByteOrder,System.Int32,Leadtools.Codecs.CodecsPsdLayerInfo)">RasterCodecs.LoadPsdLayer</see>;
		///       otherwise, false.</value>
		/// <remarks>
		///   <para>When tha value of this property is true and you call <see cref="M:Leadtools.Codecs.RasterCodecs.LoadPsdLayer(System.String,System.Int32,Leadtools.Codecs.CodecsLoadByteOrder,System.Int32,Leadtools.Codecs.CodecsPsdLayerInfo)">RasterCodecs.LoadPsdLayer</see>
		///       to load a PSD file, then the transparency mask channel image will bei in the <see cref="P:Leadtools.Codecs.CodecsPsdLayerInfo.MaskImage" /> property.</para>
		///   <para>This property is not used when calling <see cref="M:Leadtools.Codecs.RasterCodecs.SavePsdWithLayers(Leadtools.RasterImage,System.String,System.Int32,Leadtools.RasterImage,Leadtools.Codecs.CodecsPsdLayerInfo[])">RasterCodecs.SavePsdWithLayers</see>
		///       to save a PSD file.</para>
		///   <para>Default value is true.</para>
		///   <para>For more information, refer to the FILE FORMATS SPECIFICATION from Adobe.</para>
		/// </remarks>
		/// <example>
		///       For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.LoadPsdLayer(System.String,System.Int32,Leadtools.Codecs.CodecsLoadByteOrder,System.Int32,Leadtools.Codecs.CodecsPsdLayerInfo)">RasterCodecs.LoadPsdLayer</see> and
		///       <see cref="M:Leadtools.Codecs.RasterCodecs.SavePsdWithLayers(Leadtools.RasterImage,System.String,System.Int32,Leadtools.RasterImage,Leadtools.Codecs.CodecsPsdLayerInfo[])">RasterCodecs.SavePsdWithLayers</see>.
		///       </example>
		// Token: 0x170000BF RID: 191
		// (get) Token: 0x0600052D RID: 1325 RVA: 0x00006098 File Offset: 0x00005498
		// (set) Token: 0x0600052E RID: 1326 RVA: 0x000060AC File Offset: 0x000054AC
		public bool LoadMaskImage
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return this._loadMaskImage;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				this._loadMaskImage = value;
			}
		}

		/// <summary>The transparency mask channel of the saved PSD layer. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>A <see cref="T:Leadtools.RasterImage" /> object that specifies the transparency mask channel of the saved PSD layer.</value>
		/// <remarks>
		///   <para>This is an 8-bit grayscale image. The value of each pixel indicates the amount of transparency the data
		///       of the original image has at this point. For example, if the value is 0xFF at a certain point, the pixel value
		///       of the layer image at that point is not transparent at all. If the value was 0x00, the pixel value of the
		///       layer image at that point is fully transparent. If the value is between these two, it indicates the degree of
		///       transparency the pixel value of the layer image has at that point.</para>
		///   <para>When loading, if you set the <see cref="P:Leadtools.Codecs.CodecsPsdLayerInfo.LoadMaskImage" /> property to true, then this property will hold an
		///       <see cref="T:Leadtools.RasterImage" /> object that represents the transparency mask channel found in the PSD file.</para>
		///   <para>If the mask image does not need to be loaded, pass false to <see cref="P:Leadtools.Codecs.CodecsPsdLayerInfo.LoadMaskImage" />.  The value of
		///       <see cref="P:Leadtools.Codecs.CodecsPsdLayerInfo.MaskImage" /> will not be used.  Passing false to <see cref="P:Leadtools.Codecs.CodecsPsdLayerInfo.LoadMaskImage" /> saves the transparency mask
		///       as full white image, which represents full visibility of the layer.</para>
		///   <para>When saving, if this is a valid image, then it should be of the same width and height as the corresponding
		///       layer image. It should also be an 8-bit grayscale image.</para>
		///   <para>For more information, refer to FILE FORMATS SPECIFICATION from Adobe.</para>
		/// </remarks>
		/// <example>
		///       For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.LoadPsdLayer(System.String,System.Int32,Leadtools.Codecs.CodecsLoadByteOrder,System.Int32,Leadtools.Codecs.CodecsPsdLayerInfo)">RasterCodecs.LoadPsdLayer</see> and
		///       <see cref="M:Leadtools.Codecs.RasterCodecs.SavePsdWithLayers(Leadtools.RasterImage,System.String,System.Int32,Leadtools.RasterImage,Leadtools.Codecs.CodecsPsdLayerInfo[])">RasterCodecs.SavePsdWithLayers</see>.
		///       </example>
		// Token: 0x170000BE RID: 190
		// (get) Token: 0x0600052F RID: 1327 RVA: 0x000060C0 File Offset: 0x000054C0
		// (set) Token: 0x06000530 RID: 1328 RVA: 0x000060D4 File Offset: 0x000054D4
		public RasterImage MaskImage
		{
			get
			{
				return this._maskImage;
			}
			set
			{
				this._maskImage = value;
			}
		}

		/// <summary>Gets or sets the name for the layer. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>A <see cref="T:System.String" /> which contains the name for the layer.</value>
		/// <remarks>
		///   <para>The layer name will be stored in the file.  The maximum size for this string is 256 characters.</para>
		///   <para>For more information, refer to the FILE FORMATS SPECIFICATION from Adobe.</para>
		/// </remarks>
		/// <example>
		///       For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.LoadPsdLayer(System.String,System.Int32,Leadtools.Codecs.CodecsLoadByteOrder,System.Int32,Leadtools.Codecs.CodecsPsdLayerInfo)">RasterCodecs.LoadPsdLayer</see> and
		///       <see cref="M:Leadtools.Codecs.RasterCodecs.SavePsdWithLayers(Leadtools.RasterImage,System.String,System.Int32,Leadtools.RasterImage,Leadtools.Codecs.CodecsPsdLayerInfo[])">RasterCodecs.SavePsdWithLayers</see>.
		///       </example>
		// Token: 0x170000BD RID: 189
		// (get) Token: 0x06000531 RID: 1329 RVA: 0x000060E8 File Offset: 0x000054E8
		// (set) Token: 0x06000532 RID: 1330 RVA: 0x000060FC File Offset: 0x000054FC
		public string Name
		{
			get
			{
				return this._name;
			}
			set
			{
				this._name = value;
			}
		}

		/// <summary>Gets a value that indicates whether the PSD layer transparency data is locked. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>
		///   <strong>true</strong> if the PSD layer transparency data is locked, otherwise; <strong>false</strong></value>
		/// <remarks>
		///   <para>The following are values are only when layer information is obtained from a PSD file using <see cref="M:Leadtools.Codecs.RasterCodecs.LoadPsdLayer(System.String,System.Int32,Leadtools.Codecs.CodecsLoadByteOrder,System.Int32,Leadtools.Codecs.CodecsPsdLayerInfo)">RasterCodecs.LoadPsdLayer</see>. These properties
		///       are not used and will be ignored when saving PSD layers using <see cref="M:Leadtools.Codecs.RasterCodecs.SavePsdWithLayers(Leadtools.RasterImage,System.String,System.Int32,Leadtools.RasterImage,Leadtools.Codecs.CodecsPsdLayerInfo[])">RasterCodecs.SavePsdWithLayers</see>:
		///       <list type="bullet"><item><description><see cref="P:Leadtools.Codecs.CodecsPsdLayerInfo.TransparencyProtected" /></description></item><item><description><see cref="P:Leadtools.Codecs.CodecsPsdLayerInfo.Visible" /></description></item><item><description><see cref="P:Leadtools.Codecs.CodecsPsdLayerInfo.Obsolete" /></description></item><item><description><see cref="P:Leadtools.Codecs.CodecsPsdLayerInfo.Psd5OrLater" /></description></item></list></para>
		/// </remarks>
		/// <example>
		///       For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.LoadPsdLayer(System.String,System.Int32,Leadtools.Codecs.CodecsLoadByteOrder,System.Int32,Leadtools.Codecs.CodecsPsdLayerInfo)">RasterCodecs.LoadPsdLayer</see>.
		///       </example>
		// Token: 0x170000BC RID: 188
		// (get) Token: 0x06000533 RID: 1331 RVA: 0x00006110 File Offset: 0x00005510
		public bool TransparencyProtected
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return this._transparencyProtected;
			}
		}

		/// <summary>Gets a value that indicates whether the PSD layer is visible. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>
		///   <strong>true</strong> if the PSD layer is visible, otherwise; <strong>false</strong></value>
		/// <remarks>
		///   <para>The following are values are only when layer information is obtained from a PSD file using <see cref="M:Leadtools.Codecs.RasterCodecs.LoadPsdLayer(System.String,System.Int32,Leadtools.Codecs.CodecsLoadByteOrder,System.Int32,Leadtools.Codecs.CodecsPsdLayerInfo)">RasterCodecs.LoadPsdLayer</see>. These properties
		///       are not used and will be ignored when saving PSD layers using <see cref="M:Leadtools.Codecs.RasterCodecs.SavePsdWithLayers(Leadtools.RasterImage,System.String,System.Int32,Leadtools.RasterImage,Leadtools.Codecs.CodecsPsdLayerInfo[])">RasterCodecs.SavePsdWithLayers</see>:</para>
		///   <ul>
		///     <li>
		///       <see cref="P:Leadtools.Codecs.CodecsPsdLayerInfo.TransparencyProtected" />
		///     </li>
		///     <li>
		///       <see cref="P:Leadtools.Codecs.CodecsPsdLayerInfo.Visible" />
		///     </li>
		///     <li>
		///       <see cref="P:Leadtools.Codecs.CodecsPsdLayerInfo.Obsolete" />
		///     </li>
		///     <li>
		///       <see cref="P:Leadtools.Codecs.CodecsPsdLayerInfo.Psd5OrLater" />
		///     </li>
		///   </ul>
		/// </remarks>
		/// <example>
		///       For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.LoadPsdLayer(System.String,System.Int32,Leadtools.Codecs.CodecsLoadByteOrder,System.Int32,Leadtools.Codecs.CodecsPsdLayerInfo)">RasterCodecs.LoadPsdLayer</see>.
		///       </example>
		// Token: 0x170000BB RID: 187
		// (get) Token: 0x06000534 RID: 1332 RVA: 0x00006124 File Offset: 0x00005524
		public bool Visible
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return this._visible;
			}
		}

		/// <summary>Gets a value that indicates whether the PSD layer is obsolete. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>
		///   <strong>true</strong> if the PSD layer is obsolete, otherwise; <strong>false</strong></value>
		/// <remarks>
		///   <para>The following are values are only when layer information is obtained from a PSD file using <see cref="M:Leadtools.Codecs.RasterCodecs.LoadPsdLayer(System.String,System.Int32,Leadtools.Codecs.CodecsLoadByteOrder,System.Int32,Leadtools.Codecs.CodecsPsdLayerInfo)">RasterCodecs.LoadPsdLayer</see>. These properties
		///       are not used and will be ignored when saving PSD layers using <see cref="M:Leadtools.Codecs.RasterCodecs.SavePsdWithLayers(Leadtools.RasterImage,System.String,System.Int32,Leadtools.RasterImage,Leadtools.Codecs.CodecsPsdLayerInfo[])">RasterCodecs.SavePsdWithLayers</see>:
		///       <list type="bullet"><item><description><see cref="P:Leadtools.Codecs.CodecsPsdLayerInfo.TransparencyProtected" /></description></item><item><description><see cref="P:Leadtools.Codecs.CodecsPsdLayerInfo.Visible" /></description></item><item><description><see cref="P:Leadtools.Codecs.CodecsPsdLayerInfo.Obsolete" /></description></item><item><description><see cref="P:Leadtools.Codecs.CodecsPsdLayerInfo.Psd5OrLater" /></description></item></list></para>
		/// </remarks>
		/// <example>
		///       For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.LoadPsdLayer(System.String,System.Int32,Leadtools.Codecs.CodecsLoadByteOrder,System.Int32,Leadtools.Codecs.CodecsPsdLayerInfo)">RasterCodecs.LoadPsdLayer</see>.
		///       </example>
		// Token: 0x170000BA RID: 186
		// (get) Token: 0x06000535 RID: 1333 RVA: 0x00006138 File Offset: 0x00005538
		public bool Obsolete
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return this._obsolete;
			}
		}

		/// <summary>Gets a value that indicates whether the PSD layer is generated or modified using Photoshop 5 or later. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>
		///   <strong>true</strong> if the PSD layer is generated or modified using Photoshop 5 or later, otherwise; <strong>false</strong></value>
		/// <remarks>
		///   <para>The following are values are only when layer information is obtained from a PSD file using <see cref="M:Leadtools.Codecs.RasterCodecs.LoadPsdLayer(System.String,System.Int32,Leadtools.Codecs.CodecsLoadByteOrder,System.Int32,Leadtools.Codecs.CodecsPsdLayerInfo)">RasterCodecs.LoadPsdLayer</see>. These properties
		///       are not used and will be ignored when saving PSD layers using <see cref="M:Leadtools.Codecs.RasterCodecs.SavePsdWithLayers(Leadtools.RasterImage,System.String,System.Int32,Leadtools.RasterImage,Leadtools.Codecs.CodecsPsdLayerInfo[])">RasterCodecs.SavePsdWithLayers</see>:
		///       <list type="bullet"><item><description><see cref="P:Leadtools.Codecs.CodecsPsdLayerInfo.TransparencyProtected" /></description></item><item><description><see cref="P:Leadtools.Codecs.CodecsPsdLayerInfo.Visible" /></description></item><item><description><see cref="P:Leadtools.Codecs.CodecsPsdLayerInfo.Obsolete" /></description></item><item><description><see cref="P:Leadtools.Codecs.CodecsPsdLayerInfo.Psd5OrLater" /></description></item></list></para>
		/// </remarks>
		/// <example>
		///       For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.LoadPsdLayer(System.String,System.Int32,Leadtools.Codecs.CodecsLoadByteOrder,System.Int32,Leadtools.Codecs.CodecsPsdLayerInfo)">RasterCodecs.LoadPsdLayer</see>.
		///       </example>
		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x06000536 RID: 1334 RVA: 0x0000614C File Offset: 0x0000554C
		public bool Psd5OrLater
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return this._psd5OrLater;
			}
		}

		// Token: 0x0400070E RID: 1806
		private int _left;

		// Token: 0x0400070F RID: 1807
		private int _top;

		// Token: 0x04000710 RID: 1808
		private byte _opacity;

		// Token: 0x04000711 RID: 1809
		private byte _clipping;

		// Token: 0x04000712 RID: 1810
		private byte[] _blendModeKey;

		// Token: 0x04000713 RID: 1811
		private string _name;

		// Token: 0x04000714 RID: 1812
		private bool _loadMaskImage;

		// Token: 0x04000715 RID: 1813
		private RasterImage _maskImage;

		// Token: 0x04000716 RID: 1814
		private bool _transparencyProtected;

		// Token: 0x04000717 RID: 1815
		private bool _visible;

		// Token: 0x04000718 RID: 1816
		private bool _obsolete;

		// Token: 0x04000719 RID: 1817
		private bool _psd5OrLater;
	}
}
