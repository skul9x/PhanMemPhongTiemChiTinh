using System;

namespace Leadtools
{
	/// <summary>Extends the <see cref="T:Leadtools.RasterMetadata" /> class to provide functionality for dealing with marker metadata
	///       stored within various image file formats. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <remarks>
	///   <para>JPEG files contain metadata information in user-defined markers.</para>
	///   <para>The user-defined markers are in the range 0xE0 to 0xFE. These markers can have a maximum size of 0xFFFD, or 65533 bytes.</para>
	///   <para>The markers below 0xE0 are reserved for the encoding of the image and inserting a reserved marker can make a file invalid.
	///       Therefore, you should not use reserved markers unless you are well acquainted with markers and image encoding in JPEG files.</para>
	///   <para>TIFF files do not contain markers, however, Leadtools provides a "workaround" for transferring Exif comments from 
	///       JPEG files to TIFF files, and vice versa. The Exif metadata information from a TIFF file will be loaded as an 
	///       APP1 marker. Therefore, you can load Exif metadata from an uncompressed file and store it in a compressed Exif 
	///       file.</para>
	///   <para>You can also take metadata information from a compressed Exif file and store it in an uncompressed Exif 
	///       file. Please note however, that some information cannot be stored inside uncompressed Exif files. For example, 
	///       audio data is stored in APP2 markers and there is no built-in support for saving APP2 markers in TIFF files. 
	///       However, you can still save the audio data yourself, using a custom tag.</para>
	/// </remarks>
	/// <example>
	///   <para>This example will write different markers to an existing tif file then read them as a test.</para>
	///   <code lang="VB">        Public Sub RasterMarkerMetadataExample()
	///    Dim codecs As RasterCodecs = New RasterCodecs()
	///    codecs.ThrowExceptionsOnInvalidImages = True
	///
	///    Dim srcFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp")
	///    Dim destFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1_markers.tif")
	///
	///    ' Load the image
	///    Dim image As RasterImage = codecs.Load(srcFileName)
	///    codecs.Save(image, destFileName, RasterImageFormat.ExifJpeg, 24)
	///
	///    image.Dispose()
	///
	///    ' write a marker to the file
	///    Dim markerWrite As RasterMarkerMetadata = New RasterMarkerMetadata()
	///    Dim data As Byte() = New Byte(99) {}
	///    Dim i As Integer = 0
	///    Do While i &lt; data.Length
	///       data(i) = CByte(i + 1)
	///       i += 1
	///    Loop
	///    markerWrite.Id = &amp;HE0
	///    markerWrite.SetData(data)
	///
	///    Console.WriteLine("Writing the marker")
	///    codecs.WriteMarker(destFileName, 1, markerWrite)
	///
	///    ' read the markers from the file and check for ours
	///    Dim markers As RasterCollection(Of RasterMarkerMetadata) = codecs.ReadMarkers(destFileName)
	///    Dim markerRead As RasterMarkerMetadata = Nothing
	///    i = 0
	///    Do While i &lt; markers.Count AndAlso markerRead Is Nothing
	///       If markers(i).Id = markerWrite.Id Then
	///          markerRead = markers(i)
	///       End If
	///       i += 1
	///    Loop
	///
	///    Debug.Assert(markerRead.Id = markerWrite.Id)
	///    Dim dataRead As Byte() = markerRead.GetData()
	///    Dim dataWrite As Byte() = markerWrite.GetData()
	///    Debug.Assert(dataRead.Length = dataWrite.Length)
	///    i = 0
	///    Do While i &lt; dataRead.Length
	///       Debug.Assert(dataRead(i) = dataWrite(i))
	///       i += 1
	///    Loop
	/// End Sub
	///
	///    Public NotInheritable Class LEAD_VARS
	/// Public Const ImagesDir As String = "C:\Users\Public\Documents\LEADTOOLS Images"
	///    End Class</code>
	///   <code lang="CS">      public void RasterMarkerMetadataExample()
	/// {
	///    RasterCodecs codecs = new RasterCodecs();
	///    codecs.ThrowExceptionsOnInvalidImages = true;
	///
	///    string srcFileName = Path.Combine(LEAD_VARS.ImagesDir,"Image1.cmp");
	///    string destFileName = Path.Combine(LEAD_VARS.ImagesDir, "Image1_markers.tif");
	///
	///    // Load the image
	///    RasterImage image = codecs.Load(srcFileName);
	///    codecs.Save(image, destFileName, RasterImageFormat.ExifJpeg, 24);
	///
	///    image.Dispose();
	///
	///    // write a marker to the file
	///    RasterMarkerMetadata markerWrite = new RasterMarkerMetadata();
	///    byte[] data = new byte[100];
	///    for(int i=0; i &lt; data.Length; i++ )
	///       data[i] = (byte)(i + 1);
	///    markerWrite.Id = 0xE0;
	///    markerWrite.SetData(data);
	///
	///    Console.WriteLine("Writing the marker");
	///    codecs.WriteMarker(destFileName, 1, markerWrite);
	///
	///    // read the markers from the file and check for ours
	///    RasterCollection&lt;RasterMarkerMetadata&gt; markers = codecs.ReadMarkers(destFileName);
	///    RasterMarkerMetadata markerRead = null;
	///    for(int i = 0; i &lt; markers.Count &amp;&amp; markerRead == null; i++)
	///    {
	///       if(markers[i].Id == markerWrite.Id)
	///          markerRead = markers[i];
	///    }
	///
	///    Debug.Assert(markerRead.Id == markerWrite.Id);
	///    byte[] dataRead = markerRead.GetData();
	///    byte[] dataWrite = markerWrite.GetData();
	///    Debug.Assert(dataRead.Length == dataWrite.Length);
	///    for(int i = 0; i &lt; dataRead.Length; i++)
	///       Debug.Assert(dataRead[i] == dataWrite[i]);
	/// }
	///
	///    static class LEAD_VARS
	///    {
	/// public const string ImagesDir = @"C:\Users\Public\Documents\LEADTOOLS Images";
	///    }</code>
	///   <code lang="SilverlightCSharp">      public void RasterMarkerMetadataExample(RasterImage image, Stream destStream)
	/// {
	///    RasterCodecs codecs = new RasterCodecs();
	///    codecs.Save(image, destStream, RasterImageFormat.ExifJpeg, 24);
	///    image.Dispose();
	///
	///    // write a marker to the file
	///    RasterMarkerMetadata markerWrite = new RasterMarkerMetadata();
	///    byte[] data = new byte[100];
	///    for(int i=0; i &lt; data.Length; i++ )
	///       data[i] = (byte)(i + 1);
	///    markerWrite.Id = 0xE0;
	///    markerWrite.SetData(data);
	///
	///    Console.WriteLine("Writing the marker");
	///    codecs.WriteMarker(destStream, 1, markerWrite);
	///
	///    // read the markers from the file and check for ours
	///    RasterCollection&lt;RasterMarkerMetadata&gt; markers = codecs.ReadMarkers(destStream);
	///    RasterMarkerMetadata markerRead = null;
	///    for(int i = 0; i &lt; markers.Count &amp;&amp; markerRead == null; i++)
	///    {
	///       if(markers[i].Id == markerWrite.Id)
	///          markerRead = markers[i];
	///    }
	///
	///    Debug.Assert(markerRead.Id == markerWrite.Id);
	///    byte[] dataRead = markerRead.GetData();
	///    byte[] dataWrite = markerWrite.GetData();
	///    Debug.Assert(dataRead.Length == dataWrite.Length);
	///    for(int i = 0; i &lt; dataRead.Length; i++)
	///       Debug.Assert(dataRead[i] == dataWrite[i]);
	/// }</code>
	///   <code lang="SilverlightVB">      Public Sub RasterMarkerMetadataExample(ByVal image As RasterImage, ByVal destStream As Stream)
	///    Dim codecs As RasterCodecs = New RasterCodecs()
	///    codecs.Save(image, destStream, RasterImageFormat.ExifJpeg, 24)
	///    image.Dispose()
	///
	///    ' write a marker to the file
	///    Dim markerWrite As RasterMarkerMetadata = New RasterMarkerMetadata()
	///    Dim data As Byte() = New Byte(99){}
	///    Dim i As Integer=0
	///    Do While i &lt; data.Length
	///       data(i) = CByte(i + 1)
	///       i += 1
	///    Loop
	///    markerWrite.Id = &amp;HE0
	///    markerWrite.SetData(data)
	///
	///    Console.WriteLine("Writing the marker")
	///    codecs.WriteMarker(destStream, 1, markerWrite)
	///
	///    ' read the markers from the file and check for ours
	///    Dim markers As RasterCollection(Of RasterMarkerMetadata) = codecs.ReadMarkers(destStream)
	///    Dim markerRead As RasterMarkerMetadata = Nothing
	///    i = 0
	///    Do While i &lt; markers.Count AndAlso markerRead Is Nothing
	///       If markers(i).Id = markerWrite.Id Then
	///          markerRead = markers(i)
	///       End If
	///       i += 1
	///    Loop
	///
	///    Debug.Assert(markerRead.Id = markerWrite.Id)
	///    Dim dataRead As Byte() = markerRead.GetData()
	///    Dim dataWrite As Byte() = markerWrite.GetData()
	///    Debug.Assert(dataRead.Length = dataWrite.Length)
	///    i = 0
	///    Do While i &lt; dataRead.Length
	///       Debug.Assert(dataRead(i) = dataWrite(i))
	///       i += 1
	///    Loop
	/// End Sub</code>
	/// </example>
	// Token: 0x02000255 RID: 597
	[Serializable]
	public class RasterMarkerMetadata : RasterMetadata
	{
		// Token: 0x060006BC RID: 1724 RVA: 0x00015A4C File Offset: 0x00014E4C
		private void a(int A_1, byte[] A_2)
		{
			this.a = A_1;
			this.b = A_2;
		}

		/// <summary>Initializes a new instance of the <see cref="T:Leadtools.RasterMarkerMetadata" /> class with the specified values. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="id">The marker id.</param>
		/// <param name="data">The data for the marker.</param>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterMarkerMetadata" /></example>
		// Token: 0x060006BD RID: 1725 RVA: 0x00015A8C File Offset: 0x00014E8C
		public RasterMarkerMetadata(int id, byte[] data)
		{
			this.a = id;
			this.b = data;
		}

		/// <summary>Initializes a new instance of the <see cref="T:Leadtools.RasterMarkerMetadata" /> class with default values. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterMarkerMetadata" /></example>
		// Token: 0x060006BE RID: 1726 RVA: 0x00015A68 File Offset: 0x00014E68
		public RasterMarkerMetadata()
		{
			this.a = 0;
			this.b = null;
		}

		/// <summary>Makes an exact copy of this <see cref="T:Leadtools.RasterMarkerMetadata" /> object. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <returns>The <see cref="T:Leadtools.RasterMarkerMetadata" /> that this method creates.</returns>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterMarkerMetadata" /></example>
		// Token: 0x060006BF RID: 1727 RVA: 0x00015AB0 File Offset: 0x00014EB0
		public RasterMarkerMetadata Clone()
		{
			byte[] array = this.b;
			byte[] data;
			if (array != null)
			{
				data = (array.Clone() as byte[]);
			}
			else
			{
				data = null;
			}
			return new RasterMarkerMetadata(this.a, data);
		}

		/// <summary>Gets or sets the marker id. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>ID of the JPEG marker to write. The JPEG markers are uniquely identified by a byte value.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterMarkerMetadata" /></example>
		// Token: 0x1700005A RID: 90
		// (get) Token: 0x060006C0 RID: 1728 RVA: 0x00004528 File Offset: 0x00003928
		// (set) Token: 0x060006C1 RID: 1729 RVA: 0x0000453C File Offset: 0x0000393C
		public int Id
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		/// <summary>Gets the marker data. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <returns>An array of bytes which contains the marker data.</returns>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterMarkerMetadata" /></example>
		// Token: 0x060006C2 RID: 1730 RVA: 0x00004550 File Offset: 0x00003950
		public byte[] GetData()
		{
			return this.b;
		}

		/// <summary>Sets the marker data. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="value">An array of bytes which contains the marker data</param>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterMarkerMetadata" /></example>
		// Token: 0x060006C3 RID: 1731 RVA: 0x00004564 File Offset: 0x00003964
		public void SetData(byte[] value)
		{
			this.b = value;
		}

		// Token: 0x040007F1 RID: 2033
		private int a;

		// Token: 0x040007F2 RID: 2034
		private byte[] b;

		/// <summary>Constant which represents the SOS marker. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterMarkerMetadata" /></example>
		// Token: 0x040007F3 RID: 2035
		public static readonly int Sos = 218;

		/// <summary>Constant which represents the APP0 marker. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterMarkerMetadata" /></example>
		// Token: 0x040007F4 RID: 2036
		public static readonly int App0 = 224;

		/// <summary>Constant which represents the APP1 marker. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterMarkerMetadata" /></example>
		// Token: 0x040007F5 RID: 2037
		public static readonly int App1 = 225;

		/// <summary>Constant which represents the APP2 marker. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterMarkerMetadata" /></example>
		// Token: 0x040007F6 RID: 2038
		public static readonly int App2 = 226;

		/// <summary>Constant which represents the COM marker. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterMarkerMetadata" /></example>
		// Token: 0x040007F7 RID: 2039
		public static readonly int Com = 254;

		/// <summary>Constant which represents the RST0 marker. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterMarkerMetadata" /></example>
		// Token: 0x040007F8 RID: 2040
		public static readonly int Rst0 = 208;

		/// <summary>Constant which represents the RST7 marker. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterMarkerMetadata" /></example>
		// Token: 0x040007F9 RID: 2041
		public static readonly int Rst7 = 215;

		/// <summary>Constant which represents the SOI marker. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterMarkerMetadata" /></example>
		// Token: 0x040007FA RID: 2042
		public static readonly int Soi = 216;

		/// <summary>Constant which represents the EOI marker. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterMarkerMetadata" /></example>
		// Token: 0x040007FB RID: 2043
		public static readonly int Eoi = 217;
	}
}
