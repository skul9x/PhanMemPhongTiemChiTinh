using System;
using System.Runtime.InteropServices;

namespace Leadtools.Codecs
{
	/// <summary>Provides data for the <see cref="E:Leadtools.Codecs.RasterCodecs.GeoKeyFound">RasterCodecs.GeoKeyFound</see> event. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <noremarks />
	/// <example>For an example, refer to <see cref="E:Leadtools.Codecs.RasterCodecs.GeoKeyFound">RasterCodecs.GeoKeyFound</see>.</example>
	// Token: 0x020001FD RID: 509
	public class CodecsEnumGeoKeysEventArgs : EventArgs
	{
		// Token: 0x060004A8 RID: 1192 RVA: 0x000160A8 File Offset: 0x000154A8
		internal CodecsEnumGeoKeysEventArgs()
		{
		}

		// Token: 0x060004A9 RID: 1193 RVA: 0x00004F4C File Offset: 0x0000434C
		internal void Init(int id, int type, int count, IntPtr data, long dataLength)
		{
			this._id = id;
			this._type = type;
			this._count = count;
			this._cancel = false;
			RasterNativeBuffer buffer = new RasterNativeBuffer(data, dataLength);
			this._buffer = buffer;
		}

		/// <summary>Gets the GeoKey ID identifying the GeoTIFF key. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The GeoKey ID identifying the GeoTIFF key.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="E:Leadtools.Codecs.RasterCodecs.GeoKeyFound">RasterCodecs.GeoKeyFound</see>.</example>
		// Token: 0x1700007D RID: 125
		// (get) Token: 0x060004AA RID: 1194 RVA: 0x00004ED0 File Offset: 0x000042D0
		public int Id
		{
			get
			{
				return this._id;
			}
		}

		/// <summary>Gets the type of GeoKey. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>
		///   <para>The type of the GeoKey This indicates whether the data pointed to by <see cref="P:Leadtools.Codecs.CodecsEnumGeoKeysEventArgs.Buffer" /> is SHORT, DOUBLE or ASCII.
		///       Possible values are:</para>
		///   <para>
		///     <list type="table">
		///       <listheader>
		///         <term>Value</term>
		///         <description>Meaning</description>
		///       </listheader>
		///       <item>
		///         <term>
		///           <see cref="T:Leadtools.RasterTagMetadataDataType">RasterTagMetadataDataType.Int16</see>
		///         </term>
		///         <description>Two bytes, unsigned.</description>
		///       </item>
		///       <item>
		///         <term>
		///           <see cref="T:Leadtools.RasterTagMetadataDataType">RasterTagMetadataDataType.Double</see>
		///         </term>
		///         <description>Eight bytes used as a double-precision floating-point number</description>
		///       </item>
		///       <item>
		///         <term>
		///           <see cref="T:Leadtools.RasterTagMetadataDataType">RasterTagMetadataDataType.Ascii</see>
		///         </term>
		///         <description>Byte in the range of 0 to 255. Null-terminated</description>
		///       </item>
		///     </list>
		///   </para>
		///   <para>You can also construct a new <see cref="T:Leadtools.RasterTagMetadata" /> object from the data stored in this <see cref="T:Leadtools.Codecs.CodecsEnumGeoKeysEventArgs" /> using
		///       the <see cref="M:Leadtools.Codecs.CodecsEnumGeoKeysEventArgs.ToRasterTagMetadata" /> method.</para>
		/// </value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="E:Leadtools.Codecs.RasterCodecs.GeoKeyFound">RasterCodecs.GeoKeyFound</see>.</example>
		// Token: 0x1700007C RID: 124
		// (get) Token: 0x060004AB RID: 1195 RVA: 0x00004EE4 File Offset: 0x000042E4
		public RasterTagMetadataDataType MetadataType
		{
			get
			{
				return (RasterTagMetadataDataType)this._type;
			}
		}

		/// <summary>Gets the number of items in <see cref="P:Leadtools.Codecs.CodecsEnumGeoKeysEventArgs.Buffer" />. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>
		///   <para>The number of items in the <see cref="P:Leadtools.Codecs.CodecsEnumGeoKeysEventArgs.Buffer" /> buffer. Note that this doesn't describe the number of bytes. For example,
		///       <see cref="P:Leadtools.Codecs.CodecsEnumGeoKeysEventArgs.Count" /> is 10 and <see cref="P:Leadtools.Codecs.CodecsEnumGeoKeysEventArgs.MetadataType" /> is
		///       <see cref="T:Leadtools.RasterTagMetadataDataType">RasterTagMetadataDataType.Double</see>, you will need 10 x 8 = 80 bytes to read the
		///       tag data.</para>
		///   <para>You can also construct a new <see cref="T:Leadtools.RasterTagMetadata" /> object from the data stored in this <see cref="T:Leadtools.Codecs.CodecsEnumGeoKeysEventArgs" /> using
		///       the <see cref="M:Leadtools.Codecs.CodecsEnumGeoKeysEventArgs.ToRasterTagMetadata" /> method.</para>
		/// </value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="E:Leadtools.Codecs.RasterCodecs.GeoKeyFound">RasterCodecs.GeoKeyFound</see>.</example>
		// Token: 0x1700007B RID: 123
		// (get) Token: 0x060004AC RID: 1196 RVA: 0x00004EF8 File Offset: 0x000042F8
		public int Count
		{
			get
			{
				return this._count;
			}
		}

		/// <summary>Gets a pointer to the unmanaged memory containing the GeoKey data. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>A pointer to the unmanaged memory containing the GeoKey data.</value>
		/// <remarks>
		///   <para>The number of bytes in <see cref="P:Leadtools.Codecs.CodecsEnumGeoKeysEventArgs.Buffer" /> can be obtained by <see cref="P:Leadtools.RasterNativeBuffer.Length">RasterNativeBuffer.Length</see>, while the number of items can
		///       be obtained by <see cref="P:Leadtools.Codecs.CodecsEnumGeoKeysEventArgs.Count" />.</para>
		///   <para>You can also construct a new <see cref="T:Leadtools.RasterTagMetadata" /> object from the data stored in this <see cref="T:Leadtools.Codecs.CodecsEnumGeoKeysEventArgs" /> using
		///       the <see cref="M:Leadtools.Codecs.CodecsEnumGeoKeysEventArgs.ToRasterTagMetadata" /> method.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="E:Leadtools.Codecs.RasterCodecs.GeoKeyFound">RasterCodecs.GeoKeyFound</see>.</example>
		// Token: 0x1700007A RID: 122
		// (get) Token: 0x060004AD RID: 1197 RVA: 0x00004F0C File Offset: 0x0000430C
		public RasterNativeBuffer Buffer
		{
			get
			{
				return this._buffer;
			}
		}

		/// <summary>Constructs a <see cref="T:Leadtools.RasterTagMetadata" /> from this GeoKey data. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <returns>A <see cref="T:Leadtools.RasterTagMetadata" /> object that contains the data stored in this GeoKey.</returns>
		/// <remarks>
		///   <para>The number of bytes in <see cref="P:Leadtools.Codecs.CodecsEnumGeoKeysEventArgs.Buffer" /> can be obtained by <see cref="P:Leadtools.RasterNativeBuffer.Length">RasterNativeBuffer.Length</see>, while the number of items can
		///       be obtained by <see cref="P:Leadtools.Codecs.CodecsEnumGeoKeysEventArgs.Count" />.</para>
		///   <para>You can also construct a new <see cref="T:Leadtools.RasterTagMetadata" /> object from the data stored in this <see cref="T:Leadtools.Codecs.CodecsEnumGeoKeysEventArgs" /> using
		///       the <see cref="M:Leadtools.Codecs.CodecsEnumGeoKeysEventArgs.ToRasterTagMetadata" /> method.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="E:Leadtools.Codecs.RasterCodecs.GeoKeyFound">RasterCodecs.GeoKeyFound</see>.</example>
		// Token: 0x060004AE RID: 1198 RVA: 0x00004F88 File Offset: 0x00004388
		public RasterTagMetadata ToRasterTagMetadata()
		{
			RasterTagMetadata rasterTagMetadata = new RasterTagMetadata();
			rasterTagMetadata.Id = this._id;
			rasterTagMetadata.DataType = (RasterTagMetadataDataType)this._type;
			byte[] array = new byte[RasterTagMetadata.GetDataTypeSize(rasterTagMetadata.DataType) * this._count];
			this._buffer.GetData(0L, array, 0, array.Length);
			rasterTagMetadata.SetData(array);
			return rasterTagMetadata;
		}

		/// <summary>Gets or sets a value which allows the user to abort the enumeration process. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true to abort the enumeration process, false to continue normally.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="E:Leadtools.Codecs.RasterCodecs.GeoKeyFound">RasterCodecs.GeoKeyFound</see>.</example>
		// Token: 0x17000079 RID: 121
		// (get) Token: 0x060004AF RID: 1199 RVA: 0x00004F24 File Offset: 0x00004324
		// (set) Token: 0x060004B0 RID: 1200 RVA: 0x00004F38 File Offset: 0x00004338
		public bool Cancel
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return this._cancel;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				this._cancel = value;
			}
		}

		// Token: 0x040006B0 RID: 1712
		private int _id;

		// Token: 0x040006B1 RID: 1713
		private int _type;

		// Token: 0x040006B2 RID: 1714
		private int _count;

		// Token: 0x040006B3 RID: 1715
		private bool _cancel;

		// Token: 0x040006B4 RID: 1716
		private RasterNativeBuffer _buffer;
	}
}
