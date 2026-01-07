using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Leadtools.Codecs
{
	/// <summary>Provides access to generic file load options. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <seealso cref="T:L.Topics.LoadingAndSavingLargeTIFFFiles">Loading and Saving Large Tiff Files</seealso>
	/// <seealso cref="T:FO.Topics.SpeedingUp1BitDocuments">Speeding Up 1-Bit Documents</seealso>
	/// <noremarks />
	/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsOptions" />.</example>
	// Token: 0x0200020E RID: 526
	public class CodecsLoadOptions
	{
		// Token: 0x06000537 RID: 1335 RVA: 0x0001CAE8 File Offset: 0x0001BEE8
		internal CodecsLoadOptions(CodecsOptions owner)
		{
			this._owner = owner;
			this._markers = false;
			this._tags = false;
			this._geoKeys = false;
			this._comments = false;
			this._allocateImage = true;
			this._storeDataInImage = true;
			this._format = RasterImageFormat.Unknown;
			this._allPages = false;
		}

		// Token: 0x06000538 RID: 1336 RVA: 0x0001BD48 File Offset: 0x0001B148
		private CodecsLoadOptions()
		{
		}

		// Token: 0x06000539 RID: 1337 RVA: 0x0001C41C File Offset: 0x0001B81C
		internal unsafe void WriteXml(Dictionary<string, string> dic)
		{
			CodecsOptionsSerializer.WriteOption(dic, "Load.Markers", this._markers);
			CodecsOptionsSerializer.WriteOption(dic, "Load.Tags", this._tags);
			CodecsOptionsSerializer.WriteOption(dic, "Load.GeoKeys", this._geoKeys);
			CodecsOptionsSerializer.WriteOption(dic, "Load.Comments", this._comments);
			CodecsOptionsSerializer.WriteOption(dic, "Load.AllocateImage", this._allocateImage);
			CodecsOptionsSerializer.WriteOption(dic, "Load.StoreDataInImage", this._storeDataInImage);
			CodecsOptionsSerializer.WriteOption(dic, "Load.Format", (int)this._format);
			CodecsOptionsSerializer.WriteOption(dic, "Load.AllPages", this._allPages);
			CodecsOptionsSerializer.WriteOption(dic, "Load.XResolution", *(int*)(this._owner.LoadFileOption + 4L / (long)sizeof(_LOADFILEOPTION)));
			CodecsOptionsSerializer.WriteOption(dic, "Load.YResolution", *(int*)(this._owner.LoadFileOption + 8L / (long)sizeof(_LOADFILEOPTION)));
			CodecsOptionsSerializer.WriteOption(dic, "Load.Passes", *(int*)(this._owner.LoadFileOption + 16L / (long)sizeof(_LOADFILEOPTION)));
			int num = ((*(int*)(this._owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)) & 16) == 16) ? 1 : 0;
			CodecsOptionsSerializer.WriteOption(dic, "Load.Rotated", (byte)num != 0);
			int num2 = ((*(int*)(this._owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)) & 128) == 128) ? 1 : 0;
			CodecsOptionsSerializer.WriteOption(dic, "Load.Signed", (byte)num2 != 0);
			int num3 = ((*(int*)(this._owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)) & 16777216) == 16777216) ? 1 : 0;
			CodecsOptionsSerializer.WriteOption(dic, "Load.InitAlpha", (byte)num3 != 0);
			int num4 = ((*(int*)(this._owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)) & 1073741824) == 1073741824) ? 1 : 0;
			CodecsOptionsSerializer.WriteOption(dic, "Load.PremultiplyAlpha", (byte)num4 != 0);
			CodecsOptionsSerializer.WriteOption(dic, "Load.UseWriteableBitmap", false);
			CodecsOptionsSerializer.WriteOption(dic, "Load.UseNativeLoad", false);
			CodecsOptionsSerializer.WriteOption(dic, "Load.AutoDetectAlpha", false);
			int num5 = ((this._owner.LoadFlags & 4U) == 4U) ? 1 : 0;
			CodecsOptionsSerializer.WriteOption(dic, "Load.FixedPalette", (byte)num5 != 0);
			int num6 = ((this._owner.LoadFlags & 8U) == 8U) ? 1 : 0;
			CodecsOptionsSerializer.WriteOption(dic, "Load.NoInterlace", (byte)num6 != 0);
			int num7 = ((this._owner.LoadFlags & 64U) == 64U) ? 1 : 0;
			CodecsOptionsSerializer.WriteOption(dic, "Load.Compressed", (byte)num7 != 0);
			int num8 = ((this._owner.LoadFlags & 128U) == 128U) ? 1 : 0;
			CodecsOptionsSerializer.WriteOption(dic, "Load.SuperCompressed", (byte)num8 != 0);
			int num9 = ((this._owner.LoadFlags & 512U) == 512U) ? 1 : 0;
			CodecsOptionsSerializer.WriteOption(dic, "Load.TiledMemory", (byte)num9 != 0);
			int num10 = ((this._owner.LoadFlags & 1024U) == 1024U) ? 1 : 0;
			CodecsOptionsSerializer.WriteOption(dic, "Load.NoTiledMemory", (byte)num10 != 0);
			int num11 = ((this._owner.LoadFlags & 2048U) == 2048U) ? 1 : 0;
			CodecsOptionsSerializer.WriteOption(dic, "Load.DiskMemory", (byte)num11 != 0);
			int num12 = ((this._owner.LoadFlags & 4096U) == 4096U) ? 1 : 0;
			CodecsOptionsSerializer.WriteOption(dic, "Load.NoDiskMemory", (byte)num12 != 0);
			int num13 = ((*(int*)(this._owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)) & 65536) == 65536) ? 1 : 0;
			CodecsOptionsSerializer.WriteOption(dic, "Load.LoadCorrupted", (byte)num13 != 0);
		}

		// Token: 0x0600053A RID: 1338 RVA: 0x0001C73C File Offset: 0x0001BB3C
		internal unsafe void ReadXml(Dictionary<string, string> dic)
		{
			bool markers = this._markers;
			this._markers = CodecsOptionsSerializer.ReadOption(dic, "Load.Markers", markers);
			bool tags = this._tags;
			this._tags = CodecsOptionsSerializer.ReadOption(dic, "Load.Tags", tags);
			bool geoKeys = this._geoKeys;
			this._geoKeys = CodecsOptionsSerializer.ReadOption(dic, "Load.GeoKeys", geoKeys);
			bool comments = this._comments;
			this._comments = CodecsOptionsSerializer.ReadOption(dic, "Load.Comments", comments);
			bool allocateImage = this._allocateImage;
			this._allocateImage = CodecsOptionsSerializer.ReadOption(dic, "Load.AllocateImage", allocateImage);
			bool storeDataInImage = this._storeDataInImage;
			this._storeDataInImage = CodecsOptionsSerializer.ReadOption(dic, "Load.StoreDataInImage", storeDataInImage);
			RasterImageFormat format = this._format;
			this._format = (RasterImageFormat)CodecsOptionsSerializer.ReadOption(dic, "Load.Format", (int)format);
			bool allPages = this._allPages;
			this._allPages = CodecsOptionsSerializer.ReadOption(dic, "Load.AllPages", allPages);
			int defaultValue = *(int*)(this._owner.LoadFileOption + 4L / (long)sizeof(_LOADFILEOPTION));
			int num = CodecsOptionsSerializer.ReadOption(dic, "Load.XResolution", defaultValue);
			*(int*)(this._owner.LoadFileOption + 4L / (long)sizeof(_LOADFILEOPTION)) = num;
			int defaultValue2 = *(int*)(this._owner.LoadFileOption + 8L / (long)sizeof(_LOADFILEOPTION));
			int num2 = CodecsOptionsSerializer.ReadOption(dic, "Load.YResolution", defaultValue2);
			*(int*)(this._owner.LoadFileOption + 8L / (long)sizeof(_LOADFILEOPTION)) = num2;
			int defaultValue3 = *(int*)(this._owner.LoadFileOption + 16L / (long)sizeof(_LOADFILEOPTION));
			int num3 = CodecsOptionsSerializer.ReadOption(dic, "Load.Passes", defaultValue3);
			*(int*)(this._owner.LoadFileOption + 16L / (long)sizeof(_LOADFILEOPTION)) = num3;
			int num4 = ((*(int*)(this._owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)) & 16) == 16) ? 1 : 0;
			this.Rotated = CodecsOptionsSerializer.ReadOption(dic, "Load.Rotated", (byte)num4 != 0);
			int num5 = ((*(int*)(this._owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)) & 128) == 128) ? 1 : 0;
			this.Signed = CodecsOptionsSerializer.ReadOption(dic, "Load.Signed", (byte)num5 != 0);
			int num6 = ((*(int*)(this._owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)) & 16777216) == 16777216) ? 1 : 0;
			this.InitAlpha = CodecsOptionsSerializer.ReadOption(dic, "Load.InitAlpha", (byte)num6 != 0);
			int num7 = ((*(int*)(this._owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)) & 1073741824) == 1073741824) ? 1 : 0;
			this.PremultiplyAlpha = CodecsOptionsSerializer.ReadOption(dic, "Load.PremultiplyAlpha", (byte)num7 != 0);
			CodecsOptionsSerializer.ReadOption(dic, "Load.UseWriteableBitmap", false);
			CodecsOptionsSerializer.ReadOption(dic, "Load.UseNativeLoad", false);
			CodecsOptionsSerializer.ReadOption(dic, "Load.AutoDetectAlpha", false);
			int num8 = ((this._owner.LoadFlags & 4U) == 4U) ? 1 : 0;
			this.FixedPalette = CodecsOptionsSerializer.ReadOption(dic, "Load.FixedPalette", (byte)num8 != 0);
			int num9 = ((this._owner.LoadFlags & 8U) == 8U) ? 1 : 0;
			this.NoInterlace = CodecsOptionsSerializer.ReadOption(dic, "Load.NoInterlace", (byte)num9 != 0);
			int num10 = ((this._owner.LoadFlags & 64U) == 64U) ? 1 : 0;
			this.Compressed = CodecsOptionsSerializer.ReadOption(dic, "Load.Compressed", (byte)num10 != 0);
			int num11 = ((this._owner.LoadFlags & 128U) == 128U) ? 1 : 0;
			this.SuperCompressed = CodecsOptionsSerializer.ReadOption(dic, "Load.SuperCompressed", (byte)num11 != 0);
			int num12 = ((this._owner.LoadFlags & 512U) == 512U) ? 1 : 0;
			this.TiledMemory = CodecsOptionsSerializer.ReadOption(dic, "Load.TiledMemory", (byte)num12 != 0);
			this.NoTiledMemory = CodecsOptionsSerializer.ReadOption(dic, "Load.NoTiledMemory", this.NoTiledMemory);
			this.DiskMemory = CodecsOptionsSerializer.ReadOption(dic, "Load.DiskMemory", this.DiskMemory);
			this.NoDiskMemory = CodecsOptionsSerializer.ReadOption(dic, "Load.NoDiskMemory", this.NoDiskMemory);
			this.LoadCorrupted = CodecsOptionsSerializer.ReadOption(dic, "Load.LoadCorrupted", this.LoadCorrupted);
		}

		/// <summary>Resets this instance of <see cref="T:Leadtools.Codecs.CodecsLoadOptions" /> to the default values. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsOptions" />.</example>
		// Token: 0x0600053B RID: 1339 RVA: 0x0001CB3C File Offset: 0x0001BF3C
		public void Reset()
		{
			this._owner.ResetLoadFileOption(1);
			this._markers = false;
			this._tags = false;
			this._geoKeys = false;
			this._comments = false;
			this._allocateImage = true;
			this._storeDataInImage = true;
			this._allPages = false;
		}

		/// <summary>Enables or disables loading metadata markers during image file load. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true to enable loading metadata markers if present in the file, false to ignore them.</value>
		/// <remarks>
		///   <para>When the value of the <see cref="P:Leadtools.Codecs.CodecsLoadOptions.Markers" /> property is set to <strong>true</strong>, any subsequent load operation
		///       performed by this <see cref="T:Leadtools.Codecs.RasterCodecs" /> object will automatically try to load all the metadata (tags and comments)
		///       found in the file and store them in the <see cref="P:Leadtools.RasterImage.Markers">RasterImage.Markers</see> collection of the result image.</para>
		///   <para>Note that any load method that uses tiles, offset or resizing will not load any file metadata automatically regardless of
		///       the value of this property.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsOptions" />.</example>
		// Token: 0x170000DF RID: 223
		// (get) Token: 0x0600053C RID: 1340 RVA: 0x000064E4 File Offset: 0x000058E4
		// (set) Token: 0x0600053D RID: 1341 RVA: 0x000064F8 File Offset: 0x000058F8
		public bool Markers
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return this._markers;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				this._markers = value;
			}
		}

		/// <summary>Gets or sets a value that indicates whether any tags found in the file should be automatically loaded. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>
		///   <strong>true</strong> to automatically load any tags found in the file; otherwise it is <strong>false</strong>.</value>
		/// <remarks>
		///   <para>When the value of the <see cref="P:Leadtools.Codecs.CodecsLoadOptions.Tags" /> property is set to <strong>true</strong>, any subsequent load operation
		///       performed by this <see cref="T:Leadtools.Codecs.RasterCodecs" /> object will automatically try to load all the tags found in the file and
		///       store them in the <see cref="P:Leadtools.RasterImage.Tags">RasterImage.Tags</see> collection of the result image.</para>
		///   <para>Internally, the <see cref="T:Leadtools.Codecs.RasterCodecs" /> object will call <see cref="M:Leadtools.Codecs.RasterCodecs.TagsSupported(Leadtools.RasterImageFormat)" /> on the image and only
		///       tries to load the tags if the value returned was true.</para>
		///   <para>When loading more than one page from a multi-page file, only the tags found in the first page will be automatically
		///       loaded when the value of this property is set to true. To manually load all the tags in any page, use <see cref="M:Leadtools.Codecs.RasterCodecs.ReadTags(System.String,System.Int32)" />.</para>
		///   <para>You must set the value of the <see cref="P:Leadtools.Codecs.CodecsLoadOptions.Markers" /> property to <strong>false</strong> to enable automatically loading
		///       the tags. If the value of both <see cref="P:Leadtools.Codecs.CodecsLoadOptions.Markers" /> and <see cref="P:Leadtools.Codecs.CodecsLoadOptions.Tags" /> is set to true, then the markers will take
		///       take precedence and no tags will be loaded.</para>
		///   <para>Note that any load method that uses tiles, offset or resizing will not load any file metadata automatically regardless of
		///       the value of this property.</para>
		/// </remarks>
		/// <example>
		///   <para>
		///     <para>This example will browse to a file and load it along with any tags, geo-keys and comments found.</para>
		///   </para>
		///   <code lang="VB">      Public Sub MetadataAutoLoadExample()
		///    ' Prompt the user for an image file
		///    Dim imageFileName As String = PromptForFileName()
		///    ' Initialize LEADTOOLS
		///    Using codecs As New RasterCodecs()
		///       Dim loadOptions As CodecsLoadOptions = codecs.Options.Load
		///
		///       ' Make sure auto-loading of markers is turned off, otherwise,
		///       ' markers take precedence over loading the other metadata
		///       loadOptions.Markers = False
		///
		///       ' Automatically load any tags, comments and geokeys found in this file
		///       loadOptions.Tags = True
		///       loadOptions.Comments = True
		///       loadOptions.GeoKeys = True
		///
		///       ' Now load the image
		///       Using image As RasterImage = codecs.Load(imageFileName, 0, CodecsLoadByteOrder.BgrOrGray, 1, 1)
		///          Dim txtFileName As String = Path.Combine( _
		///             Path.GetDirectoryName(imageFileName), _
		///             Path.GetFileNameWithoutExtension(imageFileName) + "_metadata.txt")
		///
		///          Using writer As StreamWriter = File.CreateText(txtFileName)
		///             ' Show its tags
		///             ShowTags(writer, "Tags", image.Tags)
		///
		///             ' Show its comments
		///             ShowComments(writer, image.Comments)
		///
		///             ' Show its geo keys (tags and geokeys use the same data type)
		///             ShowTags(writer, "GeoKeys", image.GeoKeys)
		///          End Using
		///
		///          ' Show the text file we created
		///          System.Diagnostics.Process.Start(txtFileName)
		///       End Using
		///    End Using
		/// End Sub
		///
		/// Private Shared Sub ShowTags(ByVal writer As StreamWriter, ByVal name As String, ByVal tags As RasterCollection(Of RasterTagMetadata))
		///    writer.WriteLine("{0}:", name)
		///
		///    For Each tag As RasterTagMetadata In tags
		///       writer.WriteLine("Id: 0x{0}, data length: {1}", tag.Id.ToString("X"), tag.GetData().Length)
		///    Next
		///
		///    writer.WriteLine()
		/// End Sub
		///
		/// Private Shared Sub ShowComments(ByVal writer As StreamWriter, ByVal comments As RasterCollection(Of RasterCommentMetadata))
		///    writer.WriteLine("Comments:")
		///
		///    For Each comment As RasterCommentMetadata In comments
		///       writer.WriteLine("Type: 0x{0}, data length: {1}", comment.Type, comment.GetData().Length)
		///    Next
		///
		///    writer.WriteLine()
		/// End Sub</code>
		///   <code lang="CS">      public void MetadataAutoLoadExample()
		/// {
		///    // Prompt the user for an image file
		///    string imageFileName = PromptForFileName();
		///    // Initialize LEADTOOLS
		///    using(RasterCodecs codecs = new RasterCodecs())
		///    {
		///       CodecsLoadOptions loadOptions = codecs.Options.Load;
		///
		///       // Make sure auto-loading of markers is turned off, otherwise,
		///       // markers take precedence over loading the other metadata
		///       loadOptions.Markers = false;
		///
		///       // Automatically load any tags, comments and geokeys found in this file
		///       loadOptions.Tags = true;
		///       loadOptions.Comments = true;
		///       loadOptions.GeoKeys = true;
		///
		///       // Now load the image
		///       using(RasterImage image = codecs.Load(imageFileName, 0, CodecsLoadByteOrder.BgrOrGray, 1, 1))
		///       {
		///          string txtFileName = Path.Combine(
		///             Path.GetDirectoryName(imageFileName),
		///             Path.GetFileNameWithoutExtension(imageFileName) + "_metadata.txt");
		///
		///          using(StreamWriter writer = File.CreateText(txtFileName))
		///          {
		///             // Show its tags
		///             ShowTags(writer, "Tags", image.Tags);
		///
		///             // Show its comments
		///             ShowComments(writer, image.Comments);
		///
		///             // Show its geo keys (tags and geokeys use the same data type)
		///             ShowTags(writer, "GeoKeys", image.GeoKeys);
		///          }
		///
		///          // Show the text file we created
		///          System.Diagnostics.Process.Start(txtFileName);
		///       }
		///    }
		/// }
		///
		/// private static void ShowTags(StreamWriter writer, string name, RasterCollection&lt;RasterTagMetadata&gt; tags)
		/// {
		///    writer.WriteLine("{0}:", name);
		///
		///    foreach(RasterTagMetadata tag in tags)
		///    {
		///       writer.WriteLine("Id: 0x{0}, data length: {1}", tag.Id.ToString("X"), tag.GetData().Length);
		///    }
		///
		///    writer.WriteLine();
		/// }
		///
		/// private static void ShowComments(StreamWriter writer, RasterCollection&lt;RasterCommentMetadata&gt; comments)
		/// {
		///    writer.WriteLine("Comments:");
		///
		///    foreach(RasterCommentMetadata comment in comments)
		///    {
		///       writer.WriteLine("Type: 0x{0}, data length: {1}", comment.Type, comment.GetData().Length);
		///    }
		///
		///    writer.WriteLine();
		/// }</code>
		///   <code lang="SilverlightCSharp">      public void MetadataAutoLoadExample(Stream inStreamImage, StreamWriter outStreamText)
		/// {
		///    // Initialize LEADTOOLS
		///    RasterCodecs codecs = new RasterCodecs();
		///    {
		///       CodecsLoadOptions loadOptions = codecs.Options.Load;
		///       // Make sure auto-loading of markers is turned off, otherwise,
		///       // markers take precedence over loading the other metadata
		///       loadOptions.Markers = false;
		///
		///       // Automatically load any tags, comments and geokeys found in this file
		///       loadOptions.Tags = true;
		///       loadOptions.Comments = true;
		///       loadOptions.GeoKeys = true;
		///
		///       using (RasterImage image = codecs.Load(inStreamImage, 0, CodecsLoadByteOrder.BgrOrGray, 1, 1))
		///       {
		///          // Show its tags
		///          ShowTags(outStreamText, "Tags", image.Tags);
		///
		///          // Show its comments
		///          ShowComments(outStreamText, image.Comments);
		///
		///          // Show its geo keys (tags and geokeys use the same data type)
		///          ShowTags(outStreamText, "GeoKeys", image.GeoKeys);
		///       }
		///    }
		/// }
		///
		/// private static void ShowTags(StreamWriter writer, string name, RasterCollection&lt;RasterTagMetadata&gt; tags)
		/// {
		///    writer.WriteLine("{0}:", name);
		///
		///    foreach(RasterTagMetadata tag in tags)
		///    {
		///       writer.WriteLine("Id: 0x{0}, data length: {1}", tag.Id.ToString("X"), tag.GetData().Length);
		///    }
		///
		///    writer.WriteLine();
		/// }
		///
		/// private static void ShowComments(StreamWriter writer, RasterCollection&lt;RasterCommentMetadata&gt; comments)
		/// {
		///    writer.WriteLine("Comments:");
		///
		///    foreach(RasterCommentMetadata comment in comments)
		///    {
		///       writer.WriteLine("Type: 0x{0}, data length: {1}", comment.Type, comment.GetData().Length);
		///    }
		///
		///    writer.WriteLine();
		/// }</code>
		///   <code lang="SilverlightVB">      Public Sub MetadataAutoLoadExample(ByVal inStreamImage As Stream, ByVal outStreamText As StreamWriter)
		///    ' Initialize LEADTOOLS
		///    Dim codecs As RasterCodecs = New RasterCodecs()
		///       Dim loadOptions As CodecsLoadOptions = codecs.Options.Load
		///       ' Make sure auto-loading of markers is turned off, otherwise,
		///       ' markers take precedence over loading the other metadata
		///       loadOptions.Markers = False
		///
		///       ' Automatically load any tags, comments and geokeys found in this file
		///       loadOptions.Tags = True
		///       loadOptions.Comments = True
		///       loadOptions.GeoKeys = True
		///
		///       Using image As RasterImage = codecs.Load(inStreamImage, 0, CodecsLoadByteOrder.BgrOrGray, 1, 1)
		///          ' Show its tags
		///          ShowTags(outStreamText, "Tags", image.Tags)
		///
		///          ' Show its comments
		///          ShowComments(outStreamText, image.Comments)
		///
		///          ' Show its geo keys (tags and geokeys use the same data type)
		///          ShowTags(outStreamText, "GeoKeys", image.GeoKeys)
		///       End Using
		/// End Sub
		///
		/// Private Shared Sub ShowTags(ByVal writer As StreamWriter, ByVal name As String, ByVal tags As RasterCollection(Of RasterTagMetadata))
		///    writer.WriteLine("{0}:", name)
		///
		///    For Each tag As RasterTagMetadata In tags
		///       writer.WriteLine("Id: 0x{0}, data length: {1}", tag.Id.ToString("X"), tag.GetData().Length)
		///    Next tag
		///
		///    writer.WriteLine()
		/// End Sub
		///
		/// Private Shared Sub ShowComments(ByVal writer As StreamWriter, ByVal comments As RasterCollection(Of RasterCommentMetadata))
		///    writer.WriteLine("Comments:")
		///
		///    For Each comment As RasterCommentMetadata In comments
		///       writer.WriteLine("Type: 0x{0}, data length: {1}", comment.Type, comment.GetData().Length)
		///    Next comment
		///
		///    writer.WriteLine()
		/// End Sub</code>
		/// </example>
		// Token: 0x170000DE RID: 222
		// (get) Token: 0x0600053E RID: 1342 RVA: 0x0000650C File Offset: 0x0000590C
		// (set) Token: 0x0600053F RID: 1343 RVA: 0x00006520 File Offset: 0x00005920
		public bool Tags
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return this._tags;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				this._tags = value;
			}
		}

		/// <summary>Gets or sets a value that indicates whether any TIFF Geo key tags found in the file should be automatically loaded. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>
		///   <strong>true</strong> to automatically load any TIFF Geo key tags found in the file, otherwise; <strong>false</strong>.</value>
		/// <remarks>
		///   <para>When the value of the <see cref="P:Leadtools.Codecs.CodecsLoadOptions.GeoKeys" /> property is set to <strong>true</strong>, any subsequent load operation
		///       performed by this <see cref="T:Leadtools.Codecs.RasterCodecs" /> object will automatically try to load all the TIFF Geo key tags found in the file and
		///       store them in the <see cref="P:Leadtools.RasterImage.GeoKeys">RasterImage.GeoKeys</see> collection of the result image.</para>
		///   <para>Internally, the <see cref="T:Leadtools.Codecs.RasterCodecs" /> object will call <see cref="M:Leadtools.Codecs.RasterCodecs.GeoKeysSupported(Leadtools.RasterImageFormat)" /> on the image and only
		///       tries to load the geo keys if the value returned was true.</para>
		///   <para>When loading more than one page from a multi-page file, only the geo keys found in the first page will be automatically
		///       loaded when the value of this property is set to true. To manually load all the geo keys in any page, use <see cref="M:Leadtools.Codecs.RasterCodecs.ReadGeoKeys(System.String,System.Int32)" />.</para>
		///   <para>You must set the value of the <see cref="P:Leadtools.Codecs.CodecsLoadOptions.Markers" /> property to <strong>false</strong> to enable automatically loading
		///       the geo keys. If the value of both <see cref="P:Leadtools.Codecs.CodecsLoadOptions.Markers" /> and <see cref="P:Leadtools.Codecs.CodecsLoadOptions.GeoKeys" /> is set to true, then the markers will take
		///       take precedence and no geo keys will be loaded.</para>
		///   <para>Note that any load method that uses tiles, offset or resizing will not load any file metadata automatically regardless of
		///       the value of this property.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="P:Leadtools.Codecs.CodecsLoadOptions.Tags" />.</example>
		// Token: 0x170000DD RID: 221
		// (get) Token: 0x06000540 RID: 1344 RVA: 0x00006534 File Offset: 0x00005934
		// (set) Token: 0x06000541 RID: 1345 RVA: 0x00006548 File Offset: 0x00005948
		public bool GeoKeys
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return this._geoKeys;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				this._geoKeys = value;
			}
		}

		/// <summary>Gets or sets a value that indicate whether any comment fields found in the file should be automatically loaded. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>
		///   <strong>true</strong> to automatically load any comment fields found in the file; otherwise it is <strong>false</strong>.</value>
		/// <remarks>
		///   <para>When the value of the <see cref="P:Leadtools.Codecs.CodecsLoadOptions.Comments" /> property is set to <strong>true</strong>, any subsequent load operation
		///       performed by this <see cref="T:Leadtools.Codecs.RasterCodecs" /> object will automatically try to load all the comment fields found in the file and
		///       store them in the <see cref="P:Leadtools.RasterImage.Comments">RasterImage.Comments</see> collection of the result image.</para>
		///   <para>Internally, the <see cref="T:Leadtools.Codecs.RasterCodecs" /> object will call <see cref="M:Leadtools.Codecs.RasterCodecs.CommentsSupported(Leadtools.RasterImageFormat)" /> on the image and only
		///       try to load the comments if the value returned is true.</para>
		///   <para>When loading more than one page from a multi-page file, only the comments found in the first page will be automatically
		///       loaded when the value of this property is set to true. To manually load all the comments in any page, use <see cref="M:Leadtools.Codecs.RasterCodecs.ReadComments(System.String,System.Int32)" />.</para>
		///   <para>You must set the value of the <see cref="P:Leadtools.Codecs.CodecsLoadOptions.Markers" /> property to <strong>false</strong> to enable automatic loading
		///       the comments. If the value of both <see cref="P:Leadtools.Codecs.CodecsLoadOptions.Markers" /> and <see cref="P:Leadtools.Codecs.CodecsLoadOptions.Comments" /> is set to true, the markers will take
		///       take precedence and no comments will be loaded.</para>
		///   <para>Note that any load method that uses tiles, offset or resizing will not load any file metadata automatically regardless of
		///       the value of this property.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="P:Leadtools.Codecs.CodecsLoadOptions.Tags" />.</example>
		// Token: 0x170000DC RID: 220
		// (get) Token: 0x06000542 RID: 1346 RVA: 0x0000655C File Offset: 0x0000595C
		// (set) Token: 0x06000543 RID: 1347 RVA: 0x00006570 File Offset: 0x00005970
		public bool Comments
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return this._comments;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				this._comments = value;
			}
		}

		/// <summary>Enables or disables the allocation of memory for the storage of the image data. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true to have Leadtools do the necessary allocation, false to disable it.</value>
		/// <remarks>
		///       If you do not allow Leadtools to allocate the memory for the storage of the image data, then you should process the data
		///       manually using the <see cref="E:Leadtools.Codecs.RasterCodecs.LoadImage">RasterCodecs.LoadImage</see> event.
		///       </remarks>
		/// <example>
		///   <para />
		///   <code lang="VB">      Public Sub AllocateImageExample()
		///    Dim codecs As RasterCodecs = New RasterCodecs()
		///
		///    'Setting the loading options.
		///    'allow LEADTOOLS to allocate the image data
		///    codecs.Options.Load.AllocateImage = True
		///    'keeping the loaded image data compressed in memory.
		///    codecs.Options.Load.Compressed = True
		///    codecs.Options.Load.DiskMemory = False
		///    'force a palletized image to be dithered to the LEAD fixed palette.
		///    codecs.Options.Load.FixedPalette = True
		///    'we know the format of the file
		///    codecs.Options.Load.Format = RasterImageFormat.Cmp
		///    'disable loading metadata markers if present in the file, false to ignore them.
		///    codecs.Options.Load.Markers = False
		///    codecs.Options.Load.NoDiskMemory = True
		///    codecs.Options.Load.NoInterlace = False
		///    codecs.Options.Load.NoTiledMemory = True
		///    codecs.Options.Load.Passes = 0
		///    'ignore the view perspective stored in the file.
		///    codecs.Options.Load.Rotated = False
		///    'set negative pixel values to 0.
		///    codecs.Options.Load.Signed = False
		///    codecs.Options.Load.InitAlpha = True
		///    codecs.Options.Load.StoreDataInImage = True
		///    'load super-compressed in memory
		///    codecs.Options.Load.SuperCompressed = True
		///    codecs.Options.Load.TiledMemory = False
		///    codecs.Options.Load.XResolution = 350
		///    codecs.Options.Load.YResolution = 350
		///
		///    Dim image As RasterImage = codecs.Load(Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp"))
		///
		///    'Meta file's comments will be saved.
		///    codecs.Options.Save.Comments = True
		///    codecs.Options.Save.FixedPalette = True
		///    codecs.Options.Save.GeoKeys = False
		///    'Tiff file output will be gray.
		///    codecs.Options.Save.GrayOutput = True
		///    'Meta file's markers will be saved.
		///    codecs.Options.Save.Markers = True
		///    codecs.Options.Save.MotorolaOrder = False
		///    codecs.Options.Save.OptimizedPalette = True
		///    codecs.Options.Save.Password = "LEADTOOLS"
		///
		///    Dim resolutions As LeadSize() = New LeadSize(0) {}
		///    resolutions(0).Width = 350
		///    resolutions(0).Height = 350
		///
		///    codecs.Options.Save.SetResolutions(resolutions)
		///    'Meta file's tags will be saved.
		///    codecs.Options.Save.Tags = True
		///    codecs.Options.Save.UseImageDitheringMethod = True
		///
		///    codecs.Save(image, Path.Combine(LEAD_VARS.ImagesDir, "allocate_image.tif"), RasterImageFormat.Tif, 8, 1, image.PageCount, 1, CodecsSavePageMode.Overwrite)
		///
		///    ' Clean up
		///    image.Dispose()
		///    codecs.Dispose()
		/// End Sub
		///
		///    Public NotInheritable Class LEAD_VARS
		/// Public Const ImagesDir As String = "C:\Users\Public\Documents\LEADTOOLS Images"
		///    End Class</code>
		///   <code lang="CS">      public void AllocateImageExample()
		/// {
		///    RasterCodecs codecs = new RasterCodecs();
		///
		///    //Setting the loading options.
		///    //allow LEADTOOLS to allocate the image data
		///    codecs.Options.Load.AllocateImage = true;
		///    //keeping the loaded image data compressed in memory.
		///    codecs.Options.Load.Compressed = true;
		///    codecs.Options.Load.DiskMemory = false;
		///    //force a palletized image to be dithered to the LEAD fixed palette.
		///    codecs.Options.Load.FixedPalette = true;
		///    //we know the format of the file
		///    codecs.Options.Load.Format = RasterImageFormat.Cmp;
		///    //disable loading metadata markers if present in the file, false to ignore them.
		///    codecs.Options.Load.Markers = false;
		///    codecs.Options.Load.NoDiskMemory = true;
		///    codecs.Options.Load.NoInterlace = false;
		///    codecs.Options.Load.NoTiledMemory = true;
		///    codecs.Options.Load.Passes = 0;
		///    //ignore the view perspective stored in the file.
		///    codecs.Options.Load.Rotated = false;
		///    //set negative pixel values to 0.
		///    codecs.Options.Load.Signed = false;
		///    codecs.Options.Load.InitAlpha = true;
		///    codecs.Options.Load.StoreDataInImage = true;
		///    //load super-compressed in memory
		///    codecs.Options.Load.SuperCompressed = true;
		///    codecs.Options.Load.TiledMemory = false;
		///    codecs.Options.Load.XResolution = 350;
		///    codecs.Options.Load.YResolution = 350;
		///
		///    RasterImage image = codecs.Load(Path.Combine(LEAD_VARS.ImagesDir,"Image1.cmp"));
		///
		///    //Meta file's comments will be saved.
		///    codecs.Options.Save.Comments = true;
		///    codecs.Options.Save.FixedPalette = true;
		///    codecs.Options.Save.GeoKeys = false;
		///    //Tiff file output will be gray.
		///    codecs.Options.Save.GrayOutput = true;
		///    //Meta file's markers will be saved.
		///    codecs.Options.Save.Markers = true;
		///    codecs.Options.Save.MotorolaOrder = false;
		///    codecs.Options.Save.OptimizedPalette = true;
		///    codecs.Options.Save.Password = "LEADTOOLS";
		///
		///    LeadSize[] resolutions = new LeadSize[1];
		///    resolutions[0].Width = 350;
		///    resolutions[0].Height = 350;
		///
		///    codecs.Options.Save.SetResolutions(resolutions);
		///    //Meta file's tags will be saved.
		///    codecs.Options.Save.Tags = true;
		///    codecs.Options.Save.UseImageDitheringMethod = true;
		///
		///    codecs.Save(image,  Path.Combine(LEAD_VARS.ImagesDir, "allocate_image.tif"), RasterImageFormat.Tif, 8, 1, image.PageCount, 1, CodecsSavePageMode.Overwrite);
		///
		///    // Clean up
		///    image.Dispose();
		///    codecs.Dispose();
		/// }
		///
		///    static class LEAD_VARS
		///    {
		/// public const string ImagesDir = @"C:\Users\Public\Documents\LEADTOOLS Images";
		///    }</code>
		///   <code lang="SilverlightCSharp">      public void AllocateImageExample(Stream inStreamCmp, Stream outStreamTif)
		/// {
		///    RasterCodecs codecs = new RasterCodecs();
		///    //Setting the loading options.
		///    //allow LEADTOOLS to allocate the image data
		///    codecs.Options.Load.AllocateImage = true;
		///    //force a palletized image to be dithered to the LEAD fixed palette.
		///    codecs.Options.Load.FixedPalette = true;
		///    //we know the format of the file
		///    codecs.Options.Load.Format = RasterImageFormat.Cmp;
		///    //disable loading metadata markers if present in the file, false to ignore them.
		///    codecs.Options.Load.Markers = false;
		///    codecs.Options.Load.NoInterlace = false;
		///    codecs.Options.Load.Passes = 0;
		///    //ignore the view perspective stored in the file.
		///    codecs.Options.Load.Rotated = false;
		///    //set negative pixel values to 0.
		///    codecs.Options.Load.Signed = false;
		///    codecs.Options.Load.InitAlpha = true;
		///    codecs.Options.Load.StoreDataInImage = true;
		///    //load super-compressed in memory
		///    codecs.Options.Load.XResolution = 350;
		///    codecs.Options.Load.YResolution = 350;
		///
		///    RasterImage image = codecs.Load(inStreamCmp);
		///
		///    //Meta file's comments will be saved.
		///    codecs.Options.Save.Comments = true;
		///    codecs.Options.Save.FixedPalette = true;
		///    codecs.Options.Save.GeoKeys = false;
		///    //Tiff file output will be gray.
		///    codecs.Options.Save.GrayOutput = true;
		///    //Meta file's markers will be saved.
		///    codecs.Options.Save.Markers = true;
		///    codecs.Options.Save.MotorolaOrder = false;
		///    codecs.Options.Save.OptimizedPalette = true;
		///    codecs.Options.Save.Password = "LEADTOOLS";
		///
		///    LeadSize[] resolutions = new LeadSize[1];
		///    resolutions[0].Width = 350;
		///    resolutions[0].Height = 350;
		///
		///    codecs.Options.Save.SetResolutions(resolutions);
		///    //Meta file's tags will be saved.
		///    codecs.Options.Save.Tags = true;
		///    codecs.Options.Save.UseImageDitheringMethod = true;
		///
		///    codecs.Save(image, outStreamTif, RasterImageFormat.Tif, 8, 1, image.PageCount, 1, CodecsSavePageMode.Overwrite);
		///
		///    // Clean up
		///    image.Dispose();
		/// }</code>
		///   <code lang="SilverlightVB">      Public Sub AllocateImageExample(ByVal inStreamCmp As Stream, ByVal outStreamTif As Stream)
		///    Dim codecs As RasterCodecs = New RasterCodecs()
		///    'Setting the loading options.
		///    'allow LEADTOOLS to allocate the image data
		///    codecs.Options.Load.AllocateImage = True
		///    'force a palletized image to be dithered to the LEAD fixed palette.
		///    codecs.Options.Load.FixedPalette = True
		///    'we know the format of the file
		///    codecs.Options.Load.Format = RasterImageFormat.Cmp
		///    'disable loading metadata markers if present in the file, false to ignore them.
		///    codecs.Options.Load.Markers = False
		///    codecs.Options.Load.NoInterlace = False
		///    codecs.Options.Load.Passes = 0
		///    'ignore the view perspective stored in the file.
		///    codecs.Options.Load.Rotated = False
		///    'set negative pixel values to 0.
		///    codecs.Options.Load.Signed = False
		///    codecs.Options.Load.InitAlpha = True
		///    codecs.Options.Load.StoreDataInImage = True
		///    'load super-compressed in memory
		///    codecs.Options.Load.XResolution = 350
		///    codecs.Options.Load.YResolution = 350
		///
		///    Dim image As RasterImage = codecs.Load(inStreamCmp)
		///
		///    'Meta file's comments will be saved.
		///    codecs.Options.Save.Comments = True
		///    codecs.Options.Save.FixedPalette = True
		///    codecs.Options.Save.GeoKeys = False
		///    'Tiff file output will be gray.
		///    codecs.Options.Save.GrayOutput = True
		///    'Meta file's markers will be saved.
		///    codecs.Options.Save.Markers = True
		///    codecs.Options.Save.MotorolaOrder = False
		///    codecs.Options.Save.OptimizedPalette = True
		///    codecs.Options.Save.Password = "LEADTOOLS"
		///
		///    Dim resolutions As LeadSize() = New LeadSize(0){}
		///    resolutions(0).Width = 350
		///    resolutions(0).Height = 350
		///
		///    codecs.Options.Save.SetResolutions(resolutions)
		///    'Meta file's tags will be saved.
		///    codecs.Options.Save.Tags = True
		///    codecs.Options.Save.UseImageDitheringMethod = True
		///
		///    codecs.Save(image, outStreamTif, RasterImageFormat.Tif, 8, 1, image.PageCount, 1, CodecsSavePageMode.Overwrite)
		///
		///    ' Clean up
		///    image.Dispose()
		/// End Sub</code>
		/// </example>
		// Token: 0x170000DB RID: 219
		// (get) Token: 0x06000544 RID: 1348 RVA: 0x00006584 File Offset: 0x00005984
		// (set) Token: 0x06000545 RID: 1349 RVA: 0x00006598 File Offset: 0x00005998
		public bool AllocateImage
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return this._allocateImage;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				this._allocateImage = value;
			}
		}

		/// <summary>Enables or disables the automatic storage of the image data into the <see cref="T:Leadtools.RasterImage" /> during a file load process. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true to have Leadtools store the loaded image data into the <see cref="T:Leadtools.RasterImage" />, false to disable it.</value>
		/// <remarks>
		///       If you do not allow Leadtools to allocate the memory for the storage of the image data, then you should process the data
		///       manually using the <see cref="E:Leadtools.Codecs.RasterCodecs.LoadImage">RasterCodecs.LoadImage</see> event.
		///       </remarks>
		/// <example>For an example, refer to <see cref="P:Leadtools.Codecs.CodecsLoadOptions.AllocateImage" />.</example>
		// Token: 0x170000DA RID: 218
		// (get) Token: 0x06000546 RID: 1350 RVA: 0x000065AC File Offset: 0x000059AC
		// (set) Token: 0x06000547 RID: 1351 RVA: 0x000065C0 File Offset: 0x000059C0
		public bool StoreDataInImage
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return this._storeDataInImage;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				this._storeDataInImage = value;
			}
		}

		/// <summary>Gets or sets the load format. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>A <see cref="T:Leadtools.RasterImageFormat" /> enumeration value that specifies the load format.</value>
		/// <remarks>
		///       By default, the value of this property is set to false.  This means that the <see cref="T:Leadtools.Codecs.RasterCodecs" /> object should try
		///       and recognize the format of the image its trying to load itself.  If you know the format of the file, pass it to this member
		///       prior to calling <see cref="M:Leadtools.Codecs.RasterCodecs.Load(System.String)">RasterCodecs.Load</see> or <see cref="M:Leadtools.Codecs.RasterCodecs.LoadAsync(System.String,Leadtools.LeadRect,System.Int32,Leadtools.Codecs.CodecsLoadByteOrder,System.Int32,System.Int32,System.Object)">RasterCodecs.LoadAsync</see>, this will skip the format recognation process and
		///       speed up the load operation.
		///       </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsOptions" />.</example>
		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x06000548 RID: 1352 RVA: 0x000065D4 File Offset: 0x000059D4
		// (set) Token: 0x06000549 RID: 1353 RVA: 0x000065E8 File Offset: 0x000059E8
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

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x0600054A RID: 1354 RVA: 0x000065FC File Offset: 0x000059FC
		// (set) Token: 0x0600054B RID: 1355 RVA: 0x00006610 File Offset: 0x00005A10
		public bool AllPages
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return this._allPages;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				this._allPages = value;
			}
		}

		/// <summary>Gets or sets the horizontal resolution (DPI). <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The horizontal resolution (DPI).</value>
		/// <remarks>Use this property to set the X resolution member of the RasterImage when the file format being loaded either doesn’t support resolution 
		///       or the file has no value stored.</remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsOptions" />.</example>
		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x0600054C RID: 1356 RVA: 0x0001CB88 File Offset: 0x0001BF88
		// (set) Token: 0x0600054D RID: 1357 RVA: 0x0001CBA8 File Offset: 0x0001BFA8
		public unsafe int XResolution
		{
			get
			{
				return *(int*)(this._owner.LoadFileOption + 4L / (long)sizeof(_LOADFILEOPTION));
			}
			set
			{
				*(int*)(this._owner.LoadFileOption + 4L / (long)sizeof(_LOADFILEOPTION)) = value;
			}
		}

		/// <summary>Gets or sets the vertical resolution (DPI). <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The vertical resolution (DPI).</value>
		/// <remarks>Use this property to set the Y resolution member of the RasterImage when the file format being loaded either doesn’t support resolution 
		///       or the file has no value stored.</remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsOptions" />.</example>
		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x0600054E RID: 1358 RVA: 0x0001CBC8 File Offset: 0x0001BFC8
		// (set) Token: 0x0600054F RID: 1359 RVA: 0x0001CBE8 File Offset: 0x0001BFE8
		public unsafe int YResolution
		{
			get
			{
				return *(int*)(this._owner.LoadFileOption + 8L / (long)sizeof(_LOADFILEOPTION));
			}
			set
			{
				*(int*)(this._owner.LoadFileOption + 8L / (long)sizeof(_LOADFILEOPTION)) = value;
			}
		}

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x06000550 RID: 1360 RVA: 0x0001CC08 File Offset: 0x0001C008
		// (set) Token: 0x06000551 RID: 1361 RVA: 0x0001CC54 File Offset: 0x0001C054
		public unsafe int Resolution
		{
			get
			{
				CodecsOptions owner = this._owner;
				return (*(int*)(owner.LoadFileOption + 4L / (long)sizeof(_LOADFILEOPTION)) <= *(int*)(owner.LoadFileOption + 8L / (long)sizeof(_LOADFILEOPTION))) ? (*(int*)(owner.LoadFileOption + 8L / (long)sizeof(_LOADFILEOPTION))) : (*(int*)(owner.LoadFileOption + 4L / (long)sizeof(_LOADFILEOPTION)));
			}
			set
			{
				*(int*)(this._owner.LoadFileOption + 4L / (long)sizeof(_LOADFILEOPTION)) = value;
				*(int*)(this._owner.LoadFileOption + 8L / (long)sizeof(_LOADFILEOPTION)) = value;
			}
		}

		/// <summary>Gets or sets the number of passes (scans through the image) when loading a progressive image (JPEG mainly). <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>
		///   <para>The number of passes (scans through the image) when loading a progressive image.</para>
		///   <para>
		///     <list type="table">
		///       <listheader>
		///         <term>Value</term>
		///         <description>Meaning</description>
		///       </listheader>
		///       <item>
		///         <term>Any positive number.</term>
		///         <description>Load a progressive file showing at most the specified number of passes.</description>
		///       </item>
		///       <item>
		///         <term>0</term>
		///         <description>Load the file in one pass.</description>
		///       </item>
		///       <item>
		///         <term>-1</term>
		///         <description>Load a progressive file showing only significant scans.</description>
		///       </item>
		///       <item>
		///         <term>-2</term>
		///         <description>Load a progressive file showing all the scans.</description>
		///       </item>
		///     </list>
		///   </para>
		/// </value>
		/// <remarks>
		///   <para>This value is also used when loading JBIG files to determine the number of resolutions to load to create a
		///       progressive load effect.</para>
		///   <para>This property controls the number of times the <see cref="E:Leadtools.Codecs.RasterCodecs.LoadImage">RasterCodecs.LoadImage</see> event
		///       can be called for a particular row. If you do not use the <see cref="E:Leadtools.Codecs.RasterCodecs.LoadImage">RasterCodecs.LoadImage</see>
		///       event, this value is ignored.The <see cref="E:Leadtools.Codecs.RasterCodecs.LoadImage">RasterCodecs.LoadImage</see> event can be used to
		///       implement a paint while load feature. For progressive files, the event is called several times for the same image row. The
		///       quality of the row is improved with every call. The improvements in some passes do not have visual improvements, so it is
		///       recommended you show only the significant scans (-1).</para>
		/// </remarks>
		/// <seealso cref="T:L.Topics.ControllingProgressiveLoadsAndSaves">Controlling Progressive Loads and Saves</seealso>
		/// <seealso cref="T:L.Topics.ImplementingJbigFeatures">Implementing JBIG Features</seealso>
		/// <seealso cref="P:Leadtools.Codecs.CodecsJpegSaveOptions.Passes">CodecsJpegSaveOptions.Passes</seealso>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsOptions" />.</example>
		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x06000552 RID: 1362 RVA: 0x0001CC88 File Offset: 0x0001C088
		// (set) Token: 0x06000553 RID: 1363 RVA: 0x0001CCA8 File Offset: 0x0001C0A8
		public unsafe int Passes
		{
			get
			{
				return *(int*)(this._owner.LoadFileOption + 16L / (long)sizeof(_LOADFILEOPTION));
			}
			set
			{
				*(int*)(this._owner.LoadFileOption + 16L / (long)sizeof(_LOADFILEOPTION)) = value;
			}
		}

		/// <summary>Indicates whether or not to load files without rotating them. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true to load files rotated, false to ignore the view perspective stored in the file.</value>
		/// <remarks>This affects files that can be saved with a rotated view perspective.</remarks>
		/// <seealso cref="T:Leadtools.Topics.AccountingForViewPerspective">Accounting for View Perspective</seealso>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsOptions" />.</example>
		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x06000554 RID: 1364 RVA: 0x0001CCCC File Offset: 0x0001C0CC
		// (set) Token: 0x06000555 RID: 1365 RVA: 0x0001CCF4 File Offset: 0x0001C0F4
		public unsafe bool Rotated
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((*(int*)(this._owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)) & 16) == 16) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				CodecsOptions owner = this._owner;
				uint num = (uint)(*(int*)(owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)));
				if (value)
				{
					num |= 16U;
				}
				else
				{
					num &= 4294967279U;
				}
				*(int*)(owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)) = (int)num;
			}
		}

		/// <summary>Indicates whether or not to load the image with negative pixel values. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true to load and keep negative pixel values, false to set negative pixel values to 0.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsOptions" />.</example>
		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x06000556 RID: 1366 RVA: 0x0001CD38 File Offset: 0x0001C138
		// (set) Token: 0x06000557 RID: 1367 RVA: 0x0001CD68 File Offset: 0x0001C168
		public unsafe bool Signed
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((*(int*)(this._owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)) & 128) == 128) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				CodecsOptions owner = this._owner;
				uint num = (uint)(*(int*)(owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)));
				if (value)
				{
					num |= 128U;
				}
				else
				{
					num &= 4294967167U;
				}
				*(int*)(owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)) = (int)num;
			}
		}

		/// <summary>Indicates whether or not to initialize the alpha channel when loading images as 32 or 64-bit. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true to set the alpha channel to ones (0xFF for 8-bit and OxFFFF for 16-bit), false to set the alpha channel to zeros.</value>
		/// <remarks>
		///   <para>The default value for this property has changed from <strong>false</strong> to <strong>true</strong> in LEADTOOLS v16.5.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsOptions" />.</example>
		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x06000558 RID: 1368 RVA: 0x0001CDB0 File Offset: 0x0001C1B0
		// (set) Token: 0x06000559 RID: 1369 RVA: 0x0001CDE0 File Offset: 0x0001C1E0
		public unsafe bool InitAlpha
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((*(int*)(this._owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)) & 16777216) == 16777216) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				CodecsOptions owner = this._owner;
				uint num = (uint)(*(int*)(owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)));
				if (value)
				{
					num |= 16777216U;
				}
				else
				{
					num &= 4278190079U;
				}
				*(int*)(owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)) = (int)num;
			}
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x0600055A RID: 1370 RVA: 0x0001CE28 File Offset: 0x0001C228
		// (set) Token: 0x0600055B RID: 1371 RVA: 0x0001CE58 File Offset: 0x0001C258
		public unsafe bool PremultiplyAlpha
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((*(int*)(this._owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)) & 1073741824) == 1073741824) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				CodecsOptions owner = this._owner;
				uint num = (uint)(*(int*)(owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)));
				if (value)
				{
					num |= 1073741824U;
				}
				else
				{
					num &= 3221225471U;
				}
				*(int*)(owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)) = (int)num;
			}
		}

		/// <summary>Indicates whether or not to use a Silverlight <see cref="T:Leadtools.RasterMemoryFlags">WriteableBitmap</see> object for storing the image data. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true to use a Silverlight <see cref="T:Leadtools.RasterMemoryFlags">WriteableBitmap</see> object for storing the image data; false otherwise.</value>
		/// <remarks>
		///   <para>This property is only supported in Silverlght versions of LEADTOOLS.</para>
		///   <para>Setting this property to true can speed up image loading, image processing and image display by using a Silverlight <see cref="T:Leadtools.RasterMemoryFlags">WriteableBitmap</see> object for storing the image data.</para>
		///   <para>Setting this property to true will force the image data to be loaded as 32-bit, and will ignore the bitsPerPixel parameter passed to <see cref="M:Leadtools.Codecs.RasterCodecs.Load(System.String)">RasterCodecs.Load</see>.</para>
		/// </remarks>
		/// <noexample />
		/// <seealso cref="T:Leadtools.RasterMemoryFlags">RasterMemoryFlags.WriteableBitmap</seealso>
		/// <seealso cref="M:Leadtools.Windows.Media.RasterImageConverter.ConvertToSource(Leadtools.RasterImage,Leadtools.Windows.Media.ConvertToSourceOptions)">RasterImageConverter.ConvertToSource</seealso>
		/// <seealso cref="T:Leadtools.Windows.Media.ConvertToSourceOptions">ConvertToSourceOptions.AutoDetectAlpha</seealso>
		/// <seealso cref="T:Leadtools.Windows.Media.ConvertFromSourceOptions">ConvertFromSourceOptions.AutoDetectAlpha</seealso>
		/// <seealso cref="T:Leadtools.ImageProcessing.DetectAlphaCommand">DetectAlphaCommand</seealso>
		/// <seealso cref="P:Leadtools.Codecs.CodecsLoadOptions.AutoDetectAlpha">CodecsLoadOptions.AutoDetectAlpha</seealso>
		/// <seealso cref="P:Leadtools.RasterImage.PremultiplyAlpha">RasterImage.PremultiplyAlpha</seealso>
		// Token: 0x170000CF RID: 207
		// (get) Token: 0x0600055C RID: 1372 RVA: 0x0001CEA0 File Offset: 0x0001C2A0
		// (set) Token: 0x0600055D RID: 1373 RVA: 0x000047E4 File Offset: 0x00003BE4
		public bool UseWriteableBitmap
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return false;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
			}
		}

		/// <summary>Indicates whether or not to use the native image load capabilities of Silverlight. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true to use the native image load capabilities of Silverlight; false otherwise.</value>
		/// <remarks>
		///   <para>
		///     <strong>NOTE:</strong> This property is only supported in Silverlght versions of LEADTOOLS.</para>
		///   <para>When using this property, if the input image is of a format that is supported natively by Silverlight, then LEADTOOLS
		///       will use the native image load capabilities to decode the data.</para>
		///   <para>Setting this property to true will speed up image load times for natively supported file formats.</para>
		///   <para>If the input file is not a format natively supported by Silverlight, then the LEADTOOLS codecs will decode the file.</para>
		///   <para>When this property is true and the file is a format natively supported by Silverlight, the resulting image data will
		///       be stored in a Silverlight WriteableBitmap.  For more information, see <see cref="P:Leadtools.Codecs.CodecsLoadOptions.UseWriteableBitmap">CodecsLoadOptions.UseWriteableBitmap</see> 
		///       and <see cref="P:Leadtools.RasterImage.IsGlobalMemory">RasterImage.IsGlobalMemory</see>.</para>
		/// </remarks>
		/// <noexample />
		/// <seealso cref="T:Leadtools.RasterMemoryFlags">RasterMemoryFlags.WriteableBitmap</seealso>
		/// <seealso cref="M:Leadtools.Windows.Media.RasterImageConverter.ConvertToSource(Leadtools.RasterImage,Leadtools.Windows.Media.ConvertToSourceOptions)">RasterImageConverter.ConvertToSource</seealso>
		/// <seealso cref="P:Leadtools.Codecs.CodecsLoadOptions.UseWriteableBitmap">CodecsLoadOptions.UseWriteableBitmap</seealso>
		// Token: 0x170000CE RID: 206
		// (get) Token: 0x0600055E RID: 1374 RVA: 0x0001CEA0 File Offset: 0x0001C2A0
		// (set) Token: 0x0600055F RID: 1375 RVA: 0x000047E4 File Offset: 0x00003BE4
		public bool UseNativeLoad
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return false;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
			}
		}

		/// <summary>Indicates whether or not to automatically detect if the image has meaningful alpha channel values. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true automatically detect if the image has meaningful alpha channel values; false otherwise.</value>
		/// <remarks>
		///   <para>This property is only supported in Silverlght versions of LEADTOOLS.</para>
		///   <para>This property only has an effect when using a Silverlight <see cref="T:Leadtools.RasterMemoryFlags">WriteableBitmap</see> object for image data storage.</para>
		///   <para>Setting this property to true can slow down image loading and image processing.  If you know that your images have 
		///       meaningful alpha channel values or if you know that your images have only 0xFF for alpha channel values, set this property to false.</para>
		///   <para>When this property is true, LEADTOOLS will detect if the loaded image data contains meaningful alpha channel values and then set 
		///       the <see cref="P:Leadtools.RasterImage.PremultiplyAlpha">RasterImage.PremultiplyAlpha</see> property accordingly.</para>
		/// </remarks>
		/// <noexample />
		/// <seealso cref="T:Leadtools.RasterMemoryFlags">RasterMemoryFlags.WriteableBitmap</seealso>
		/// <seealso cref="M:Leadtools.Windows.Media.RasterImageConverter.ConvertToSource(Leadtools.RasterImage,Leadtools.Windows.Media.ConvertToSourceOptions)">RasterImageConverter.ConvertToSource</seealso>
		/// <seealso cref="T:Leadtools.Windows.Media.ConvertToSourceOptions">ConvertToSourceOptions.AutoDetectAlpha</seealso>
		/// <seealso cref="T:Leadtools.Windows.Media.ConvertFromSourceOptions">ConvertFromSourceOptions.AutoDetectAlpha</seealso>
		/// <seealso cref="T:Leadtools.ImageProcessing.DetectAlphaCommand">DetectAlphaCommand</seealso>
		/// <seealso cref="P:Leadtools.Codecs.CodecsLoadOptions.UseWriteableBitmap">CodecsLoadOptions.UseWriteableBitmap</seealso>
		/// <seealso cref="P:Leadtools.RasterImage.PremultiplyAlpha">RasterImage.PremultiplyAlpha</seealso>
		// Token: 0x170000CD RID: 205
		// (get) Token: 0x06000560 RID: 1376 RVA: 0x0001CEA0 File Offset: 0x0001C2A0
		// (set) Token: 0x06000561 RID: 1377 RVA: 0x000047E4 File Offset: 0x00003BE4
		public bool AutoDetectAlpha
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return false;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
			}
		}

		/// <summary>Enables or disables loading the image to the LEAD fixed palette. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true to force a palletized image to be dithered to the LEAD fixed palette.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsOptions" />.</example>
		// Token: 0x170000CC RID: 204
		// (get) Token: 0x06000562 RID: 1378 RVA: 0x0001CEB0 File Offset: 0x0001C2B0
		// (set) Token: 0x06000563 RID: 1379 RVA: 0x0001CED0 File Offset: 0x0001C2D0
		public bool FixedPalette
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((this._owner.LoadFlags & 4U) == 4U) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				CodecsOptions owner = this._owner;
				uint num = owner.LoadFlags;
				if (value)
				{
					num |= 4U;
				}
				else
				{
					num &= 4294967291U;
				}
				owner.LoadFlags = num;
			}
		}

		/// <summary>Enables or disables loading files as interlaced. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>When set to true, the Load methods pass image data in the order that is displayed, regardless of how it is
		///       stored in the file.</value>
		/// <remarks>
		///       Set this flag if your program does not handle interlaced file formats.
		///       </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsOptions" />.</example>
		// Token: 0x170000CB RID: 203
		// (get) Token: 0x06000564 RID: 1380 RVA: 0x0001CF00 File Offset: 0x0001C300
		// (set) Token: 0x06000565 RID: 1381 RVA: 0x0001CF20 File Offset: 0x0001C320
		public bool NoInterlace
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((this._owner.LoadFlags & 8U) == 8U) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				CodecsOptions owner = this._owner;
				uint num = owner.LoadFlags;
				if (value)
				{
					num |= 8U;
				}
				else
				{
					num &= 4294967287U;
				}
				owner.LoadFlags = num;
			}
		}

		/// <summary>Enables or disables keeping the loaded image data compressed in memory. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>true to keep loaded data compressed in memory.</value>
		/// <remarks>
		///   <para>If possible, load the file as a 1-bit RLE-compressed image.</para>
		///   <strong>Note:</strong> This requires <see cref="T:Leadtools.Topics.RasterProDocMed">Document and Medical</see> Support.
		///       </remarks>
		/// <seealso cref="T:FO.Topics.SpeedingUp1BitDocuments">Speeding Up 1-Bit Documents</seealso>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsOptions" />.</example>
		// Token: 0x170000CA RID: 202
		// (get) Token: 0x06000566 RID: 1382 RVA: 0x0001CF50 File Offset: 0x0001C350
		// (set) Token: 0x06000567 RID: 1383 RVA: 0x0001CF70 File Offset: 0x0001C370
		public bool Compressed
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((this._owner.LoadFlags & 64U) == 64U) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				CodecsOptions owner = this._owner;
				uint num = owner.LoadFlags;
				if (value)
				{
					num |= 64U;
				}
				else
				{
					num &= 4294967231U;
				}
				owner.LoadFlags = num;
			}
		}

		/// <summary>Enables or disables keeping the loaded image data compressed in memory. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>true to keep loaded data compressed in memory.</value>
		/// <remarks>
		///   <para>If possible, load the file as a 24-bit LEAD Super-compressed image.</para>
		///   <strong>Note:</strong> This requires <see cref="T:Leadtools.Topics.RasterProDocMed">Document and Medical</see> Support.
		///       </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsOptions" />.</example>
		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x06000568 RID: 1384 RVA: 0x0001CFA4 File Offset: 0x0001C3A4
		// (set) Token: 0x06000569 RID: 1385 RVA: 0x0001CFCC File Offset: 0x0001C3CC
		public bool SuperCompressed
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((this._owner.LoadFlags & 128U) == 128U) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				CodecsOptions owner = this._owner;
				uint num = owner.LoadFlags;
				if (value)
				{
					num |= 128U;
				}
				else
				{
					num &= 4294967167U;
				}
				owner.LoadFlags = num;
			}
		}

		/// <summary>Gets or sets a value indicating whether to use tiled memory when loading an image. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>true to load the image using tiled; false otherwise.</value>
		/// <remarks>
		///       When the value of this property is true, the image is created where the data pointers are maintained in tiles,
		///       useful for very large images.
		///       </remarks>
		/// <example>For an example on changing the default load memory mode, refer to <see cref="P:Leadtools.Codecs.CodecsLoadOptions.DiskMemory" />.</example>
		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x0600056A RID: 1386 RVA: 0x0001D004 File Offset: 0x0001C404
		// (set) Token: 0x0600056B RID: 1387 RVA: 0x0001D02C File Offset: 0x0001C42C
		public bool TiledMemory
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((this._owner.LoadFlags & 512U) == 512U) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				CodecsOptions owner = this._owner;
				uint num = owner.LoadFlags;
				if (value)
				{
					num |= 512U;
				}
				else
				{
					num &= 4294966783U;
				}
				owner.LoadFlags = num;
			}
		}

		/// <summary>Gets or sets a value indicating whether to allow tiled images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>true to prevent tiled image; false otherwise.</value>
		/// <remarks>
		///       When using tiled memory, the image is created where the data pointers are maintained in tiles,
		///       useful for very large images.  Setting the value of this property to true will prevent the image
		///       from being created in tiles.
		///       </remarks>
		/// <example>For an example on changing the default load memory mode, refer to <see cref="P:Leadtools.Codecs.CodecsLoadOptions.DiskMemory" />.</example>
		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x0600056C RID: 1388 RVA: 0x0001D064 File Offset: 0x0001C464
		// (set) Token: 0x0600056D RID: 1389 RVA: 0x0001D08C File Offset: 0x0001C48C
		public bool NoTiledMemory
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((this._owner.LoadFlags & 1024U) == 1024U) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				CodecsOptions owner = this._owner;
				uint num = owner.LoadFlags;
				if (value)
				{
					num |= 1024U;
				}
				else
				{
					num &= 4294966271U;
				}
				owner.LoadFlags = num;
			}
		}

		/// <summary>Gets or sets a value indicating whether to use disk memory when loading an image. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>true to load the image using disk memory; false otherwise.</value>
		/// <remarks>
		///       When the value of this property is true, the image is stored in disk and not in conventional memory.
		///       </remarks>
		/// <example>
		///   <para />
		///   <code lang="VB">      Public Sub DiskMemoryExample()
		///    Dim codecs As RasterCodecs = New RasterCodecs()
		///    Dim fileName As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp")
		///    ' first, load the image using the default
		///    Dim image As RasterImage = codecs.Load(fileName)
		///
		///    ' make sure the image uses conventional memory
		///    If image.IsConventionalMemory Then
		///       Console.WriteLine("This image uses conventional memory")
		///    Else
		///       Console.WriteLine("This should not happen!!")
		///    End If
		///
		///    image.Dispose()
		///
		///    ' now, load the same image this time using disk memory
		///    codecs.Options.Load.DiskMemory = True
		///    image = codecs.Load(fileName, 0, CodecsLoadByteOrder.BgrOrGray, 1, 1)
		///
		///    ' make sure the image uses unmanaged memory
		///    If image.IsDiskMemory Then
		///       Console.WriteLine("This image uses disk memory")
		///    Else
		///       Console.WriteLine("This should not happen!!")
		///    End If
		///
		///    ' Clean up
		///    image.Dispose()
		///    codecs.Dispose()
		/// End Sub
		///
		///    Public NotInheritable Class LEAD_VARS
		/// Public Const ImagesDir As String = "C:\Users\Public\Documents\LEADTOOLS Images"
		///    End Class</code>
		///   <code lang="CS">      public void DiskMemoryExample()
		/// {
		///    RasterCodecs codecs = new RasterCodecs();
		///    string fileName = Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp");
		///    // first, load the image using the default
		///    RasterImage image = codecs.Load(fileName);
		///
		///    // make sure the image uses conventional memory
		///    if(image.IsConventionalMemory)
		///       Console.WriteLine("This image uses conventional memory");
		///    else
		///       Console.WriteLine("This should not happen!!");
		///
		///    image.Dispose();
		///
		///    // now, load the same image this time using disk memory
		///    codecs.Options.Load.DiskMemory = true;
		///    image = codecs.Load(fileName, 0, CodecsLoadByteOrder.BgrOrGray, 1, 1);
		///
		///    // make sure the image uses unmanaged memory
		///    if(image.IsDiskMemory)
		///       Console.WriteLine("This image uses disk memory");
		///    else
		///       Console.WriteLine("This should not happen!!");
		///
		///    // Clean up
		///    image.Dispose();
		///    codecs.Dispose();
		/// }
		///
		///    static class LEAD_VARS
		///    {
		/// public const string ImagesDir = @"C:\Users\Public\Documents\LEADTOOLS Images";
		///    }</code>
		/// </example>
		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x0600056E RID: 1390 RVA: 0x0001D0C4 File Offset: 0x0001C4C4
		// (set) Token: 0x0600056F RID: 1391 RVA: 0x0001D0EC File Offset: 0x0001C4EC
		public bool DiskMemory
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((this._owner.LoadFlags & 2048U) == 2048U) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				CodecsOptions owner = this._owner;
				uint num = owner.LoadFlags;
				if (value)
				{
					num |= 2048U;
				}
				else
				{
					num &= 4294965247U;
				}
				owner.LoadFlags = num;
			}
		}

		/// <summary>Gets or sets a value indicating whether to allow disk memory when loading an image. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>true to prevent loading the image using disk memory; false otherwise.</value>
		/// <remarks>
		///       When using tiled memory, the image data is stored in disk and not in conventional memory.  Setting the
		///       value of this property to true will prevent the image from being created in disk.
		///       </remarks>
		/// <example>For an example on changing the default load memory mode, refer to <see cref="P:Leadtools.Codecs.CodecsLoadOptions.DiskMemory" />.</example>
		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x06000570 RID: 1392 RVA: 0x0001D124 File Offset: 0x0001C524
		// (set) Token: 0x06000571 RID: 1393 RVA: 0x0001D14C File Offset: 0x0001C54C
		public bool NoDiskMemory
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((this._owner.LoadFlags & 4096U) == 4096U) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				CodecsOptions owner = this._owner;
				uint num = owner.LoadFlags;
				if (value)
				{
					num |= 4096U;
				}
				else
				{
					num &= 4294963199U;
				}
				owner.LoadFlags = num;
			}
		}

		/// <summary>Indicates whether or not to load corrupted files without throwing an exception. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true to load corrupted files, false to throw an exception if the file cannot be completely loaded successfully.</value>
		/// <remarks>This mainly applies to JPEG compressed files that have corruption in the compressed data.  If this property is set to True, then LEADTOOLS will load as much of the image data as possible, and will not throw an exception.</remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsOptions" />.</example>
		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x06000572 RID: 1394 RVA: 0x0001D184 File Offset: 0x0001C584
		// (set) Token: 0x06000573 RID: 1395 RVA: 0x0001D1B4 File Offset: 0x0001C5B4
		public unsafe bool LoadCorrupted
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((*(int*)(this._owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)) & 65536) == 65536) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				CodecsOptions owner = this._owner;
				uint num = (uint)(*(int*)(owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)));
				if (value)
				{
					num |= 65536U;
				}
				else
				{
					num &= 4294901759U;
				}
				*(int*)(owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)) = (int)num;
			}
		}

		// Token: 0x0400071A RID: 1818
		private CodecsOptions _owner;

		// Token: 0x0400071B RID: 1819
		private bool _markers;

		// Token: 0x0400071C RID: 1820
		private bool _tags;

		// Token: 0x0400071D RID: 1821
		private bool _comments;

		// Token: 0x0400071E RID: 1822
		private bool _geoKeys;

		// Token: 0x0400071F RID: 1823
		private bool _allocateImage;

		// Token: 0x04000720 RID: 1824
		private bool _storeDataInImage;

		// Token: 0x04000721 RID: 1825
		private RasterImageFormat _format;

		// Token: 0x04000722 RID: 1826
		private bool _allPages;
	}
}
