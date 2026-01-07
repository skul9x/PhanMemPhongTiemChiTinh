using System;
using System.Runtime.InteropServices;

namespace Leadtools.Codecs
{
	/// <summary>Provides data for the <see cref="E:Leadtools.Codecs.RasterCodecs.TagFound">RasterCodecs.TagFound</see> event. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <noremarks />
	/// <example>For an example, refer to <see cref="E:Leadtools.Codecs.RasterCodecs.TagFound">RasterCodecs.TagFound</see>.</example>
	// Token: 0x020001FE RID: 510
	public class CodecsEnumTagsEventArgs : EventArgs
	{
		// Token: 0x060004B1 RID: 1201 RVA: 0x000160A8 File Offset: 0x000154A8
		internal CodecsEnumTagsEventArgs()
		{
		}

		// Token: 0x060004B2 RID: 1202 RVA: 0x00005048 File Offset: 0x00004448
		internal void Init(int id, int type, long count)
		{
			this._id = id;
			this._type = type;
			this._count = count;
			this._cancel = false;
		}

		/// <summary>Gets the tag id. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>Tag to identify the data in the TIFF file. This may be any tag specified in
		///       <see cref="M:Leadtools.Codecs.RasterCodecs.WriteTag(System.String,System.Int32,Leadtools.RasterTagMetadata)">RasterCodecs.WriteTag</see>, or any other tag added by the TIFF filter when saving
		///       the file. For example, all of the TIFF comments would generate a particular TIFF tag.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="E:Leadtools.Codecs.RasterCodecs.TagFound">RasterCodecs.TagFound</see>.</example>
		// Token: 0x17000081 RID: 129
		// (get) Token: 0x060004B3 RID: 1203 RVA: 0x00004FE4 File Offset: 0x000043E4
		public int Id
		{
			get
			{
				return this._id;
			}
		}

		/// <summary>Gets the tagged data type. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>
		///   <para>The tagged data type. Valid values are:</para>
		///   <para>
		///     <list type="table">
		///       <listheader>
		///         <term>Value</term>
		///         <description>Meaning</description>
		///       </listheader>
		///       <item>
		///         <term>
		///           <see cref="T:Leadtools.RasterTagMetadataDataType">RasterTagMetadataDataType.Byte</see>
		///         </term>
		///         <description>Byte</description>
		///       </item>
		///       <item>
		///         <term>
		///           <see cref="T:Leadtools.RasterTagMetadataDataType">RasterTagMetadataDataType.Ascii</see>
		///         </term>
		///         <description>Byte in the range of 0 to 255</description>
		///       </item>
		///       <item>
		///         <term>
		///           <see cref="T:Leadtools.RasterTagMetadataDataType">RasterTagMetadataDataType.SByte</see>
		///         </term>
		///         <description>Byte used as signed number in the range of -128 to +127</description>
		///       </item>
		///       <item>
		///         <term>
		///           <see cref="T:Leadtools.RasterTagMetadataDataType">RasterTagMetadataDataType.Undefined</see>
		///         </term>
		///         <description>Byte, with application-defined usage</description>
		///       </item>
		///       <item>
		///         <term>
		///           <see cref="T:Leadtools.RasterTagMetadataDataType">RasterTagMetadataDataType.UInt16</see>
		///         </term>
		///         <description>Two bytes, unsigned</description>
		///       </item>
		///       <item>
		///         <term>
		///           <see cref="T:Leadtools.RasterTagMetadataDataType">RasterTagMetadataDataType.Int16</see>
		///         </term>
		///         <description>Two bytes, signed</description>
		///       </item>
		///       <item>
		///         <term>
		///           <see cref="T:Leadtools.RasterTagMetadataDataType">RasterTagMetadataDataType.UInt32</see>
		///         </term>
		///         <description>Four bytes, unsigned</description>
		///       </item>
		///       <item>
		///         <term>
		///           <see cref="T:Leadtools.RasterTagMetadataDataType">RasterTagMetadataDataType.Int32</see>
		///         </term>
		///         <description>Four bytes, signed</description>
		///       </item>
		///       <item>
		///         <term>
		///           <see cref="T:Leadtools.RasterTagMetadataDataType">RasterTagMetadataDataType.Single</see>
		///         </term>
		///         <description>Four bytes used as a floating point number</description>
		///       </item>
		///       <item>
		///         <term>
		///           <see cref="T:Leadtools.RasterTagMetadataDataType">RasterTagMetadataDataType.Double</see>
		///         </term>
		///         <description>Eight bytes used as a double-precision floating point number</description>
		///       </item>
		///       <item>
		///         <term>
		///           <see cref="T:Leadtools.RasterTagMetadataDataType">RasterTagMetadataDataType.URational</see>
		///         </term>
		///         <description>Eight bytes, used as a pair of unsigned long integers, where the first number is the numerator and the
		///            second is the denominator of a fraction</description>
		///       </item>
		///       <item>
		///         <term>
		///           <see cref="T:Leadtools.RasterTagMetadataDataType">RasterTagMetadataDataType.Rational</see>
		///         </term>
		///         <description>Eight bytes, used as a pair of signed long integers, where the first number is the numerator and the
		///            second is the denominator of a fraction</description>
		///       </item>
		///     </list>
		///   </para>
		/// </value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="E:Leadtools.Codecs.RasterCodecs.TagFound">RasterCodecs.TagFound</see>.</example>
		// Token: 0x17000080 RID: 128
		// (get) Token: 0x060004B4 RID: 1204 RVA: 0x00004FF8 File Offset: 0x000043F8
		public RasterTagMetadataDataType MetadataType
		{
			get
			{
				return (RasterTagMetadataDataType)this._type;
			}
		}

		/// <summary>Gets the number of elements. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The number of elements of type <see cref="P:Leadtools.Codecs.CodecsEnumTagsEventArgs.MetadataType" />. Note that this is not the same as the number of bytes. For
		///       example, if <see cref="P:Leadtools.Codecs.CodecsEnumTagsEventArgs.Count" />is 10 and <see cref="P:Leadtools.Codecs.CodecsEnumTagsEventArgs.MetadataType" /> is <see cref="T:Leadtools.RasterTagMetadataDataType">RasterTagMetadataDataType.Int32</see>, you
		///       will need 10 x 4 = 40 bytes to read the tag data</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="E:Leadtools.Codecs.RasterCodecs.TagFound">RasterCodecs.TagFound</see>.</example>
		// Token: 0x1700007F RID: 127
		// (get) Token: 0x060004B5 RID: 1205 RVA: 0x0000500C File Offset: 0x0000440C
		public int Count
		{
			get
			{
				return (int)this._count;
			}
		}

		/// <summary>Gets or sets a value which allows the user to abort the enumeration process. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true to abort the enumeration process, false to continue normally.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="E:Leadtools.Codecs.RasterCodecs.TagFound">RasterCodecs.TagFound</see>.</example>
		// Token: 0x1700007E RID: 126
		// (get) Token: 0x060004B6 RID: 1206 RVA: 0x00005020 File Offset: 0x00004420
		// (set) Token: 0x060004B7 RID: 1207 RVA: 0x00005034 File Offset: 0x00004434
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

		// Token: 0x040006B5 RID: 1717
		private int _id;

		// Token: 0x040006B6 RID: 1718
		private int _type;

		// Token: 0x040006B7 RID: 1719
		private long _count;

		// Token: 0x040006B8 RID: 1720
		private bool _cancel;
	}
}
