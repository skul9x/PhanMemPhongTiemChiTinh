using System;

namespace Leadtools.Codecs
{
	/// <summary>Exif extension information. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
	/// <remarks>
	///       For more information on this class members and their use, refer to the Exif documentation for the "FlashPix" extensions,
	///       inside the APP2 markers.
	///       </remarks>
	/// <seealso cref="T:L.Topics.ExifFileExtensions">Exif File Extensions</seealso>
	/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.ReadExtensions(System.String,System.Int32)">RasterCodecs.ReadExtensions</see>.</example>
	// Token: 0x020001EB RID: 491
	public struct CodecsExtension
	{
		// Token: 0x06000445 RID: 1093 RVA: 0x000042A4 File Offset: 0x000036A4
		internal unsafe void FromUnmanaged(IntPtr value)
		{
			this._extension = (_LTEXTENSION*)value.ToPointer();
		}

		/// <summary>Gets the name of the extension. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>A <see cref="T:System.String" /> that represents the name of the extension.</value>
		/// <seealso cref="T:L.Topics.ExifFileExtensions">Exif File Extensions</seealso>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.ReadExtensions(System.String,System.Int32)">RasterCodecs.ReadExtensions</see>.</example>
		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06000446 RID: 1094 RVA: 0x0000418C File Offset: 0x0000358C
		public unsafe string Name
		{
			get
			{
				return new string(*(long*)this._extension);
			}
		}

		/// <summary>Gets an unmanaged pointer to the extension data. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>An <see cref="T:System.IntPtr" /> that points to the unmanaged extension data. If the extension data is a stream, this
		///       property will be IntPtr.Zero.</value>
		/// <seealso cref="T:L.Topics.ExifFileExtensions">Exif File Extensions</seealso>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.ReadExtensions(System.String,System.Int32)">RasterCodecs.ReadExtensions</see>.</example>
		// Token: 0x17000050 RID: 80
		// (get) Token: 0x06000447 RID: 1095 RVA: 0x000041A8 File Offset: 0x000035A8
		public unsafe IntPtr Data
		{
			get
			{
				IntPtr result = new IntPtr(*(long*)(this._extension + 16L / (long)sizeof(_LTEXTENSION)));
				return result;
			}
		}

		/// <summary>Gets the size in bytes of the extension data. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>The size in bytes of the extension data. If the extension data is a stream, this value should be 0xFFFFFFFF</value>
		/// <seealso cref="T:L.Topics.ExifFileExtensions">Exif File Extensions</seealso>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.ReadExtensions(System.String,System.Int32)">RasterCodecs.ReadExtensions</see>.</example>
		// Token: 0x1700004F RID: 79
		// (get) Token: 0x06000448 RID: 1096 RVA: 0x000041CC File Offset: 0x000035CC
		public unsafe int DataLength
		{
			get
			{
				return (int)(*(long*)(this._extension + 8L / (long)sizeof(_LTEXTENSION)));
			}
		}

		/// <summary>Gets the CLSID that describes the extension data. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>A <see cref="T:System.Guid" /> that describes the extension data.  This is valid only if <see cref="P:Leadtools.Codecs.CodecsExtension.DataLength" /> is 0xFFFFFFFF.</value>
		/// <seealso cref="T:L.Topics.ExifFileExtensions">Exif File Extensions</seealso>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.ReadExtensions(System.String,System.Int32)">RasterCodecs.ReadExtensions</see>.</example>
		// Token: 0x1700004E RID: 78
		// (get) Token: 0x06000449 RID: 1097 RVA: 0x000042C0 File Offset: 0x000036C0
		public unsafe Guid Clsid
		{
			get
			{
				_LTEXTENSION* ptr = this._extension + 24L / (long)sizeof(_LTEXTENSION);
				if (*(long*)ptr != 0L)
				{
					long num = *(long*)ptr;
					Guid result = new Guid((uint)(*num), *(num + 4L), *(num + 6L), *(num + 8L), *(num + 9L), *(num + 10L), *(num + 11L), *(num + 12L), *(num + 13L), *(num + 14L), *(num + 15L));
					return result;
				}
				return Guid.Empty;
			}
		}

		/// <summary>Reserved for internal use. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>
		///       Reserved for internal use.
		///       </value>
		/// <noremarks />
		/// <noexample />
		// Token: 0x1700004D RID: 77
		// (get) Token: 0x0600044A RID: 1098 RVA: 0x000041E8 File Offset: 0x000035E8
		public unsafe byte UCDefault
		{
			get
			{
				return *(byte*)(this._extension + 32L / (long)sizeof(_LTEXTENSION));
			}
		}

		// Token: 0x04000673 RID: 1651
		private unsafe _LTEXTENSION* _extension;
	}
}
