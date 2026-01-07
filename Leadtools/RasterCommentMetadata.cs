using System;
using System.Text;

namespace Leadtools
{
	/// <summary>Extends the <see cref="T:Leadtools.RasterMetadata" /> class to provide functionality for dealing with comment metadata stored within various image file
	///       formats. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <remarks>
	///   <para>The TIFF file formats support a number of comments that are saved and loaded using predefined tags.</para>
	///   <para>If the comments do not meet your needs, you can define your own tag for saving additional non-raster data in a TIFF file. For example,
	///       you may want to define a tag to save annotations.</para>
	///   <para>The TIFF 6.0 Specification sets aside a range of private tags that developers can define. To avoid conflicts with files created by other
	///       developers, you can register your tag by contacting Adobe Developer Relations.  The E-Mail address posted on The Unofficial TIFF Home Page
	///       is <strong>gapdevsup@adobe.com</strong>.</para>
	///   <p>Some restrictions apply to this function if you use an IFD to indicate to which page to write the metadata. 
	///       See the <see cref="T:L.Topics.LoadingAndSavingLargeTIFFFiles">Loading And Saving Large TIFF Files</see> topic for more information.</p>
	/// </remarks>
	/// <example>
	///   <para>This example will write comments of different data types to an existing tif file then read them as a test.</para>
	///   <code lang="VB">        Public Sub RasterCommentMetadataExample()
	///    Dim codecs As RasterCodecs = New RasterCodecs()
	///    codecs.ThrowExceptionsOnInvalidImages = True
	///
	///    Dim srcFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp")
	///    Dim destFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1_comments.tif")
	///
	///    ' Load the image
	///    Dim image As RasterImage = codecs.Load(srcFileName)
	///    codecs.Save(image, destFileName, RasterImageFormat.Tif, 24)
	///
	///    image.Dispose()
	///
	///    ' Write some comments to the existing tif file
	///    Dim comment As RasterCommentMetadata = New RasterCommentMetadata()
	///    comment.Type = RasterCommentMetadataType.Artist
	///    Dim artistNameWrite As String = "Artist name"
	///    comment.FromAscii(artistNameWrite)
	///    Console.WriteLine("Writing Artist")
	///    codecs.WriteComment(destFileName, 1, comment)
	///
	///    comment.Type = RasterCommentMetadataType.GpsLatitude
	///    Dim rationalsWrite As RasterMetadataRational() = New RasterMetadataRational(2) {}
	///    Dim i As Integer = 0
	///    Do While i &lt; rationalsWrite.Length
	///       rationalsWrite(i) = New RasterMetadataRational(i + 3, i + 2)
	///       i += 1
	///    Loop
	///
	///    comment.FromRational(rationalsWrite)
	///    Console.WriteLine("Writing GpsLatitude")
	///    codecs.WriteComment(destFileName, 1, comment)
	///
	///    ' Now read the comments from the tif file
	///
	///    ' read ASCII
	///    comment = codecs.ReadComment(destFileName, 1, RasterCommentMetadataType.Artist)
	///    Dim artistNameRead As String = comment.ToAscii()
	///    Console.WriteLine("Artist: {0}", artistNameRead)
	///    Debug.Assert(artistNameRead = artistNameWrite)
	///
	///    ' read rationals
	///    comment = codecs.ReadComment(destFileName, 1, RasterCommentMetadataType.GpsLatitude)
	///    Dim rationalsRead As RasterMetadataRational() = comment.ToRational()
	///
	///    Dim size As Integer = rationalsRead.Length
	///    Console.WriteLine("GpsLatitude: size = {0} ", size)
	///    i = 0
	///    Do While i &lt; size
	///       Console.WriteLine("{0}/{1}", rationalsRead(i).Numerator, rationalsRead(i).Denominator)
	///       i += 1
	///    Loop
	///
	///    Debug.Assert(rationalsRead.Length = rationalsWrite.Length)
	///    i = 0
	///    Do While i &lt; rationalsRead.Length
	///       Debug.Assert(rationalsRead(i).Numerator = rationalsWrite(i).Numerator)
	///       Debug.Assert(rationalsRead(i).Denominator = rationalsWrite(i).Denominator)
	///       i += 1
	///    Loop
	/// End Sub
	///
	///    Public NotInheritable Class LEAD_VARS
	/// Public Const ImagesDir As String = "C:\Users\Public\Documents\LEADTOOLS Images"
	///    End Class</code>
	///   <code lang="CS">      public void RasterCommentMetadataExample()
	/// {
	///    RasterCodecs codecs = new RasterCodecs();
	///    codecs.ThrowExceptionsOnInvalidImages = true;
	///
	///    string srcFileName = Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp");
	///    string destFileName = Path.Combine(LEAD_VARS.ImagesDir, "Image1_comments.tif");
	///
	///    // Load the image
	///    RasterImage image = codecs.Load(srcFileName);
	///    codecs.Save(image, destFileName, RasterImageFormat.Tif, 24);
	///
	///    image.Dispose();
	///
	///    // Write some comments to the existing tif file
	///    RasterCommentMetadata comment = new RasterCommentMetadata();
	///    comment.Type = RasterCommentMetadataType.Artist;
	///    string artistNameWrite = "Artist name";
	///    comment.FromAscii(artistNameWrite);
	///    Console.WriteLine("Writing Artist");
	///    codecs.WriteComment(destFileName, 1, comment);
	///
	///    comment.Type = RasterCommentMetadataType.GpsLatitude;
	///    RasterMetadataRational[] rationalsWrite = new RasterMetadataRational[3];
	///    for(int i = 0; i &lt; rationalsWrite.Length; i++)
	///       rationalsWrite[i] = new RasterMetadataRational(i + 3, i + 2);
	///
	///    comment.FromRational(rationalsWrite);
	///    Console.WriteLine("Writing GpsLatitude");
	///    codecs.WriteComment(destFileName, 1, comment);
	///
	///    // Now read the comments from the tif file
	///
	///    // read ASCII
	///    comment = codecs.ReadComment(destFileName, 1, RasterCommentMetadataType.Artist);
	///    string artistNameRead = comment.ToAscii();
	///    Console.WriteLine("Artist: {0}", artistNameRead);
	///    Debug.Assert(artistNameRead == artistNameWrite);
	///
	///    // read rationals
	///    comment = codecs.ReadComment(destFileName, 1, RasterCommentMetadataType.GpsLatitude);
	///    RasterMetadataRational[] rationalsRead = comment.ToRational();
	///
	///    int size = rationalsRead.Length;
	///    Console.WriteLine("GpsLatitude: size = {0} ", size);
	///    for(int i = 0; i &lt; size; i++)
	///       Console.WriteLine("{0}/{1}", rationalsRead[i].Numerator, rationalsRead[i].Denominator);
	///
	///    Debug.Assert(rationalsRead.Length == rationalsWrite.Length);
	///    for(int i = 0; i &lt; rationalsRead.Length; i++)
	///    {
	///       Debug.Assert(rationalsRead[i].Numerator == rationalsWrite[i].Numerator);
	///       Debug.Assert(rationalsRead[i].Denominator == rationalsWrite[i].Denominator);
	///    }
	/// }
	///
	///    static class LEAD_VARS
	///    {
	/// public const string ImagesDir = @"C:\Users\Public\Documents\LEADTOOLS Images";
	///    }</code>
	///   <code lang="SilverlightCSharp">      public void RasterCommentMetadataExample(RasterImage image, Stream destStream)
	/// {
	///    RasterCodecs codecs = new RasterCodecs();
	///    codecs.Save(image, destStream, RasterImageFormat.Tif, 24);
	///    image.Dispose();
	///    // Write some comments to the existing tif file
	///    RasterCommentMetadata comment = new RasterCommentMetadata();
	///    comment.Type = RasterCommentMetadataType.Artist;
	///    string artistNameWrite = "Artist name";
	///    comment.FromAscii(artistNameWrite);
	///    Debug.WriteLine("Writing Artist");
	///    codecs.WriteComment(destStream, 1, comment);
	///
	///    comment.Type = RasterCommentMetadataType.GpsLatitude;
	///    RasterMetadataRational[] rationalsWrite = new RasterMetadataRational[3];
	///    for(int i = 0; i &lt; rationalsWrite.Length; i++)
	///       rationalsWrite[i] = new RasterMetadataRational(i + 3, i + 2);
	///
	///    comment.FromRational(rationalsWrite);
	///    Debug.WriteLine("Writing GpsLatitude");
	///    codecs.WriteComment(destStream, 1, comment);
	///
	///    // Now read the comments from the tif file
	///
	///    // read ASCII
	///    comment = codecs.ReadComment(destStream, 1, RasterCommentMetadataType.Artist);
	///    string artistNameRead = comment.ToAscii();
	///    Debug.WriteLine("Artist: {0}", artistNameRead);
	///    Debug.Assert(artistNameRead == artistNameWrite);
	///
	///    // read rationals
	///    comment = codecs.ReadComment(destStream, 1, RasterCommentMetadataType.GpsLatitude);
	///    RasterMetadataRational[] rationalsRead = comment.ToRational();
	///
	///    int size = rationalsRead.Length;
	///    Debug.WriteLine("GpsLatitude: size = {0} ", size);
	///    for(int i = 0; i &lt; size; i++)
	///       Debug.WriteLine("{0}/{1}", rationalsRead[i].Numerator, rationalsRead[i].Denominator);
	///
	///    Debug.Assert(rationalsRead.Length == rationalsWrite.Length);
	///    for(int i = 0; i &lt; rationalsRead.Length; i++)
	///    {
	///       Debug.Assert(rationalsRead[i].Numerator == rationalsWrite[i].Numerator);
	///       Debug.Assert(rationalsRead[i].Denominator == rationalsWrite[i].Denominator);
	///    }
	/// }</code>
	///   <code lang="SilverlightVB">      Public Sub RasterCommentMetadataExample(ByVal image As RasterImage, ByVal destStream As Stream)
	///    Dim codecs As RasterCodecs = New RasterCodecs()
	///    codecs.Save(image, destStream, RasterImageFormat.Tif, 24)
	///    image.Dispose()
	///    ' Write some comments to the existing tif file
	///    Dim comment As RasterCommentMetadata = New RasterCommentMetadata()
	///    comment.Type = RasterCommentMetadataType.Artist
	///    Dim artistNameWrite As String = "Artist name"
	///    comment.FromAscii(artistNameWrite)
	///    Debug.WriteLine("Writing Artist")
	///    codecs.WriteComment(destStream, 1, comment)
	///
	///    comment.Type = RasterCommentMetadataType.GpsLatitude
	///    Dim rationalsWrite As RasterMetadataRational() = New RasterMetadataRational(2){}
	///    Dim i As Integer = 0
	///    Do While i &lt; rationalsWrite.Length
	///       rationalsWrite(i) = New RasterMetadataRational(i + 3, i + 2)
	///       i += 1
	///    Loop
	///
	///    comment.FromRational(rationalsWrite)
	///    Debug.WriteLine("Writing GpsLatitude")
	///    codecs.WriteComment(destStream, 1, comment)
	///
	///    ' Now read the comments from the tif file
	///
	///    ' read ASCII
	///    comment = codecs.ReadComment(destStream, 1, RasterCommentMetadataType.Artist)
	///    Dim artistNameRead As String = comment.ToAscii()
	///    Debug.WriteLine("Artist: {0}", artistNameRead)
	///    Debug.Assert(artistNameRead = artistNameWrite)
	///
	///    ' read rationals
	///    comment = codecs.ReadComment(destStream, 1, RasterCommentMetadataType.GpsLatitude)
	///    Dim rationalsRead As RasterMetadataRational() = comment.ToRational()
	///
	///    Dim size As Integer = rationalsRead.Length
	///    Debug.WriteLine("GpsLatitude: size = {0} ", size)
	///    i = 0
	///    Do While i &lt; size
	///       Debug.WriteLine("{0}/{1}", rationalsRead(i).Numerator, rationalsRead(i).Denominator)
	///       i += 1
	///    Loop
	///
	///    Debug.Assert(rationalsRead.Length = rationalsWrite.Length)
	///    i = 0
	///    Do While i &lt; rationalsRead.Length
	///       Debug.Assert(rationalsRead(i).Numerator = rationalsWrite(i).Numerator)
	///       Debug.Assert(rationalsRead(i).Denominator = rationalsWrite(i).Denominator)
	///       i += 1
	///    Loop
	/// End Sub</code>
	/// </example>
	// Token: 0x02000254 RID: 596
	[Serializable]
	public class RasterCommentMetadata : RasterMetadata
	{
		// Token: 0x060006A4 RID: 1700 RVA: 0x00014E18 File Offset: 0x00014218
		private void a(RasterCommentMetadataType A_1, byte[] A_2)
		{
			this.a = A_1;
			this.b = A_2;
		}

		// Token: 0x060006A5 RID: 1701 RVA: 0x00014E78 File Offset: 0x00014278
		private void a(RasterCommentMetadataDataType A_1)
		{
			RasterCommentMetadataType type = this.a;
			if (A_1 != RasterCommentMetadata.GetDataType(type))
			{
				throw new ArgumentException("Invalid data type", "dataType");
			}
		}

		// Token: 0x060006A6 RID: 1702 RVA: 0x00014E34 File Offset: 0x00014234
		private void a(RasterCommentMetadataDataType[] A_1)
		{
			int num = 0;
			if (0 < A_1.Length)
			{
				for (;;)
				{
					RasterCommentMetadataDataType rasterCommentMetadataDataType = A_1[num];
					RasterCommentMetadataType type = this.a;
					if (RasterCommentMetadata.GetDataType(type) == rasterCommentMetadataDataType)
					{
						break;
					}
					num++;
					if (num >= A_1.Length)
					{
						goto IL_26;
					}
				}
				return;
			}
			IL_26:
			throw new ArgumentException("Invalid data type", "dataType");
		}

		/// <summary>Gets the size (in bytes) of the specified <see cref="T:Leadtools.RasterCommentMetadataDataType" />. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="dataType">The <see cref="T:Leadtools.RasterCommentMetadataDataType" /> for which to get the size.</param>
		/// <returns>The size (in bytes) of <paramref name="dataType" />.</returns>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="F:Leadtools.RasterCommentMetadata.IptcSeparator" />.</example>
		// Token: 0x060006A7 RID: 1703 RVA: 0x00014EA8 File Offset: 0x000142A8
		public static int GetDataTypeSize(RasterCommentMetadataDataType dataType)
		{
			if (dataType > RasterCommentMetadataDataType.Ascii)
			{
				if (dataType <= RasterCommentMetadataDataType.Rational)
				{
					return 8;
				}
				if (dataType == RasterCommentMetadataDataType.Int16)
				{
					return 2;
				}
			}
			return 1;
		}

		/// <summary>Gets the <see cref="T:Leadtools.RasterCommentMetadataDataType" /> of the specified <see cref="T:Leadtools.RasterCommentMetadataType" />. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="type">The <see cref="T:Leadtools.RasterCommentMetadataType" /> for which to get its <see cref="T:Leadtools.RasterCommentMetadataDataType" />.</param>
		/// <returns>The <see cref="T:Leadtools.RasterCommentMetadataDataType" /> for the specified <see cref="T:Leadtools.RasterCommentMetadataType" />.</returns>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="F:Leadtools.RasterCommentMetadata.IptcSeparator" />.</example>
		// Token: 0x060006A8 RID: 1704 RVA: 0x00014EC8 File Offset: 0x000142C8
		public static RasterCommentMetadataDataType GetDataType(RasterCommentMetadataType type)
		{
			switch (type)
			{
			case RasterCommentMetadataType.Artist:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.Copyright:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.DateTime:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.Description:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.HostComputer:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.Make:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.Model:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.NameOfDocument:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.NameOfPage:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.Software:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.PatientName:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.PatientId:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.PatientBirthdate:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.PatientSex:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.StudyInstance:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.StudyDate:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.StudyTime:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.StudyReferringPhysician:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.SeriesModality:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.SeriesId:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.SeriesNumber:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.ExifVersion:
				return RasterCommentMetadataDataType.Byte;
			case RasterCommentMetadataType.DateTimeOriginal:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.DateTimeDigitized:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.ShutterSpeedValue:
				return RasterCommentMetadataDataType.Rational;
			case RasterCommentMetadataType.Aperture:
				return RasterCommentMetadataDataType.URational;
			case RasterCommentMetadataType.Brightness:
				return RasterCommentMetadataDataType.Rational;
			case RasterCommentMetadataType.ExposureBias:
				return RasterCommentMetadataDataType.Rational;
			case RasterCommentMetadataType.MaxAperture:
				return RasterCommentMetadataDataType.URational;
			case RasterCommentMetadataType.SubjectDistance:
				return RasterCommentMetadataDataType.URational;
			case RasterCommentMetadataType.MeteringMode:
				return RasterCommentMetadataDataType.Int16;
			case RasterCommentMetadataType.LightSource:
				return RasterCommentMetadataDataType.Int16;
			case RasterCommentMetadataType.Flash:
				return RasterCommentMetadataDataType.Int16;
			case RasterCommentMetadataType.FocalLength:
				return RasterCommentMetadataDataType.URational;
			case RasterCommentMetadataType.ExposureTime:
				return RasterCommentMetadataDataType.URational;
			case RasterCommentMetadataType.FNumber:
				return RasterCommentMetadataDataType.URational;
			case RasterCommentMetadataType.MakerNote:
				return RasterCommentMetadataDataType.Byte;
			case RasterCommentMetadataType.UserComment:
				return RasterCommentMetadataDataType.Byte;
			case RasterCommentMetadataType.SubSecTime:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.SubSecTimeOriginal:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.SubSecTimeDigitized:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.GpsVersionId:
				return RasterCommentMetadataDataType.Byte;
			case RasterCommentMetadataType.GpsLatitudeRef:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.GpsLatitude:
				return RasterCommentMetadataDataType.URational;
			case RasterCommentMetadataType.GpsLongitudeRef:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.GpsLongitude:
				return RasterCommentMetadataDataType.URational;
			case RasterCommentMetadataType.GpsAltitudeRef:
				return RasterCommentMetadataDataType.Byte;
			case RasterCommentMetadataType.GpsAltitude:
				return RasterCommentMetadataDataType.URational;
			case RasterCommentMetadataType.GpsTimestamp:
				return RasterCommentMetadataDataType.URational;
			case RasterCommentMetadataType.GpsSatellites:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.GpsStatus:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.GpsMeasureMode:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.GpsDop:
				return RasterCommentMetadataDataType.URational;
			case RasterCommentMetadataType.GpsSpeedRef:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.GpsSpeed:
				return RasterCommentMetadataDataType.URational;
			case RasterCommentMetadataType.GpsTrackRef:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.GpsTrack:
				return RasterCommentMetadataDataType.URational;
			case RasterCommentMetadataType.GpsImageDirectionRef:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.GpsImageDirection:
				return RasterCommentMetadataDataType.URational;
			case RasterCommentMetadataType.GpsMapDatum:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.GpsDestinationLatitudeRef:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.GpsDestinationLatitude:
				return RasterCommentMetadataDataType.URational;
			case RasterCommentMetadataType.GpsDestinationLongitudeRef:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.GpsDestinationLongitude:
				return RasterCommentMetadataDataType.URational;
			case RasterCommentMetadataType.GpsDestinationBearingRef:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.GpsDestinationBearing:
				return RasterCommentMetadataDataType.URational;
			case RasterCommentMetadataType.GpsDestinationDistanceRef:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.GpsDestinationDistance:
				return RasterCommentMetadataDataType.URational;
			case RasterCommentMetadataType.ColorSpace:
				return RasterCommentMetadataDataType.Int16;
			case RasterCommentMetadataType.ExposureProgram:
				return RasterCommentMetadataDataType.Int16;
			case RasterCommentMetadataType.SpectralSensitivity:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.IsoSpeedRatings:
				return RasterCommentMetadataDataType.Int16;
			case RasterCommentMetadataType.OptoElectricCoefficient:
				return RasterCommentMetadataDataType.Byte;
			case RasterCommentMetadataType.RelatedSoundFile:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.FlashEnergy:
				return RasterCommentMetadataDataType.URational;
			case RasterCommentMetadataType.SpatialFrequencyResponse:
				return RasterCommentMetadataDataType.Byte;
			case RasterCommentMetadataType.FocalPlaneXResolution:
				return RasterCommentMetadataDataType.URational;
			case RasterCommentMetadataType.FocalPlaneYResolution:
				return RasterCommentMetadataDataType.URational;
			case RasterCommentMetadataType.SubjectLocation:
				return RasterCommentMetadataDataType.Int16;
			case RasterCommentMetadataType.ExposureIndex:
				return RasterCommentMetadataDataType.Int16;
			case RasterCommentMetadataType.SensingMethod:
				return RasterCommentMetadataDataType.Int16;
			case RasterCommentMetadataType.FileSource:
				return RasterCommentMetadataDataType.Int16;
			case RasterCommentMetadataType.SceneType:
				return RasterCommentMetadataDataType.Byte;
			case RasterCommentMetadataType.CfaPattern:
				return RasterCommentMetadataDataType.Byte;
			case RasterCommentMetadataType.Title:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.Disclaimer:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.Warning:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.Misc:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.Jpeg2000Binary:
				return RasterCommentMetadataDataType.Byte;
			case RasterCommentMetadataType.Jpeg2000Latin:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.IptcVersion:
				return RasterCommentMetadataDataType.Byte;
			case RasterCommentMetadataType.IptcObjectTypeReference:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.IptcObjectAttributeReference:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.IptcObjectName:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.IptcEditStatus:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.IptcEditorialUpdate:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.IptcUrgency:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.IptcSubjectReference:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.IptcCategory:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.IptcSupplementalCategory:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.IptcFixtureIdentifier:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.IptcKeywords:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.IptcContentLocationCode:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.IptcContentLocationName:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.IptcReleaseDate:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.IptcReleaseTime:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.IptcExpirationDate:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.IptcExpirationTime:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.IptcSpecialInstructions:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.IptcActionAdvised:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.IptcReferenceService:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.IptcReferenceDate:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.IptcReferenceNumber:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.IptcDateCreated:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.IptcTimeCreated:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.IptcDigitalCreationDate:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.IptcDigitalCreationTime:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.IptcOriginatingProgram:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.IptcProgramVersion:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.IptcObjectCycle:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.IptcByline:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.IptcBylineTitle:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.IptcCity:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.IptcSubLocation:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.IptcProvinceState:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.IptcPrimaryLocationCode:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.IptcPrimaryLocationName:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.IptcOriginalTransmissionReference:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.IptcHeadline:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.IptcCredit:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.IptcSource:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.IptcCopyright:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.IptcContact:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.IptcCaption:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.IptcAuthor:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.IptcLast:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.SubjectArea:
				return RasterCommentMetadataDataType.Int16;
			case RasterCommentMetadataType.CustomRendered:
				return RasterCommentMetadataDataType.Int16;
			case RasterCommentMetadataType.ExposureMode:
				return RasterCommentMetadataDataType.Int16;
			case RasterCommentMetadataType.WhiteBalance:
				return RasterCommentMetadataDataType.Int16;
			case RasterCommentMetadataType.DigitalZoomRatio:
				return RasterCommentMetadataDataType.Rational;
			case RasterCommentMetadataType.FocalLengthIn35MMFilm:
				return RasterCommentMetadataDataType.Int16;
			case RasterCommentMetadataType.SceneCaptureType:
				return RasterCommentMetadataDataType.Int16;
			case RasterCommentMetadataType.GainControl:
				return RasterCommentMetadataDataType.Int16;
			case RasterCommentMetadataType.Contrast:
				return RasterCommentMetadataDataType.Int16;
			case RasterCommentMetadataType.Saturation:
				return RasterCommentMetadataDataType.Int16;
			case RasterCommentMetadataType.Sharpness:
				return RasterCommentMetadataDataType.Int16;
			case RasterCommentMetadataType.DeviceSettingDescription:
				return RasterCommentMetadataDataType.Byte;
			case RasterCommentMetadataType.SubjectDistanceRange:
				return RasterCommentMetadataDataType.Int16;
			case RasterCommentMetadataType.ImageUniqueId:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.GpsProcessingMethod:
				return RasterCommentMetadataDataType.Byte;
			case RasterCommentMetadataType.GpsAreaInformation:
				return RasterCommentMetadataDataType.Byte;
			case RasterCommentMetadataType.GpsDateStamp:
				return RasterCommentMetadataDataType.Ascii;
			case RasterCommentMetadataType.GpsDifferential:
				return RasterCommentMetadataDataType.Int16;
			case RasterCommentMetadataType.Gamma:
				return RasterCommentMetadataDataType.Rational;
			}
			return RasterCommentMetadataDataType.Byte;
		}

		/// <summary>Initializes a new instance of the <see cref="T:Leadtools.RasterCommentMetadata" /> class with the specified values. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="type">The type of comment to create.</param>
		/// <param name="data">The data for the comment.</param>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.WriteComment(System.IO.Stream,System.Int32,Leadtools.RasterCommentMetadata)" />.</example>
		// Token: 0x060006A9 RID: 1705 RVA: 0x00015418 File Offset: 0x00014818
		public RasterCommentMetadata(RasterCommentMetadataType type, byte[] data)
		{
			this.a = type;
			this.b = data;
		}

		/// <summary>Initializes a new instance of the <see cref="T:Leadtools.RasterCommentMetadata" /> class with default values. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.WriteComment(System.IO.Stream,System.Int32,Leadtools.RasterCommentMetadata)" />.</example>
		// Token: 0x060006AA RID: 1706 RVA: 0x000153F4 File Offset: 0x000147F4
		public RasterCommentMetadata()
		{
			this.a = RasterCommentMetadataType.Description;
			this.b = null;
		}

		/// <summary>Makes an exact copy of this <see cref="T:Leadtools.RasterCommentMetadata" /> object. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <returns>The <see cref="T:Leadtools.RasterCommentMetadata" /> object that this method creates.</returns>
		/// <noremarks />
		/// <noexample />
		// Token: 0x060006AB RID: 1707 RVA: 0x0001543C File Offset: 0x0001483C
		public RasterCommentMetadata Clone()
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
			RasterCommentMetadataType type = this.a;
			return new RasterCommentMetadata(type, data);
		}

		/// <summary>Gets or sets the type of comment. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The type of comment.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.WriteComment(System.IO.Stream,System.Int32,Leadtools.RasterCommentMetadata)" />.</example>
		// Token: 0x17000059 RID: 89
		// (get) Token: 0x060006AC RID: 1708 RVA: 0x000044A8 File Offset: 0x000038A8
		// (set) Token: 0x060006AD RID: 1709 RVA: 0x000044BC File Offset: 0x000038BC
		public RasterCommentMetadataType Type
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

		/// <summary>Gets the data type for this comment. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The data type for this comment.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterCommentMetadata" />.</example>
		// Token: 0x17000058 RID: 88
		// (get) Token: 0x060006AE RID: 1710 RVA: 0x000044D0 File Offset: 0x000038D0
		public RasterCommentMetadataDataType DataType
		{
			get
			{
				RasterCommentMetadataType type = this.a;
				return RasterCommentMetadata.GetDataType(type);
			}
		}

		/// <summary>Gets the data (an arry of bytes) for this comment. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <returns>The data for this comment, stored as an array of bytes.</returns>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterCommentMetadata" />.</example>
		// Token: 0x060006AF RID: 1711 RVA: 0x000044EC File Offset: 0x000038EC
		public byte[] GetData()
		{
			return this.b;
		}

		/// <summary>Sets the data (an arry of bytes) for this comment. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="value">The data for this comment, stored as an array of bytes.</param>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterCommentMetadata" />.</example>
		// Token: 0x060006B0 RID: 1712 RVA: 0x00004500 File Offset: 0x00003900
		public void SetData(byte[] value)
		{
			this.b = value;
		}

		/// <summary>Converts the comment data to an array of bytes. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <returns>The comment data converted to an arry of bytes.</returns>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterCommentMetadata" />.</example>
		// Token: 0x060006B1 RID: 1713 RVA: 0x00015474 File Offset: 0x00014874
		public byte[] ToByte()
		{
			RasterCommentMetadataType type = this.a;
			if (RasterCommentMetadataDataType.Byte != RasterCommentMetadata.GetDataType(type))
			{
				throw new ArgumentException("Invalid data type", "dataType");
			}
			byte[] array = this.b;
			return (array == null) ? new byte[0] : (array.Clone() as byte[]);
		}

		/// <summary>Sets the comment data to the specified array of bytes. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="value">The data to set.</param>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterCommentMetadata" />.</example>
		// Token: 0x060006B2 RID: 1714 RVA: 0x000154C0 File Offset: 0x000148C0
		public void FromByte(byte[] value)
		{
			RasterCommentMetadataType type = this.a;
			if (RasterCommentMetadataDataType.Byte != RasterCommentMetadata.GetDataType(type))
			{
				throw new ArgumentException("Invalid data type", "dataType");
			}
			byte[] array;
			if (value != null)
			{
				array = (value.Clone() as byte[]);
			}
			else
			{
				array = null;
			}
			this.b = array;
		}

		/// <summary>Converts the comment data to a string. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <returns>The comment data converted to a string.</returns>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.WriteComment(System.IO.Stream,System.Int32,Leadtools.RasterCommentMetadata)" />.</example>
		// Token: 0x060006B3 RID: 1715 RVA: 0x0001550C File Offset: 0x0001490C
		public string ToAscii()
		{
			RasterCommentMetadataType type = this.a;
			if (RasterCommentMetadataDataType.Ascii != RasterCommentMetadata.GetDataType(type))
			{
				throw new ArgumentException("Invalid data type", "dataType");
			}
			byte[] array = this.b;
			if (array != null)
			{
				int num = array.Length;
				if (num > 0)
				{
					do
					{
						int num2 = num - 1;
						if (array[num2] != 0)
						{
							break;
						}
						num = num2;
					}
					while (num > 0);
				}
				return (Encoding.ASCII as ASCIIEncoding).GetString(this.b, 0, num);
			}
			return string.Empty;
		}

		/// <summary>Sets the comment data to the specified string. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="value">The data to set.</param>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.WriteComment(System.IO.Stream,System.Int32,Leadtools.RasterCommentMetadata)" />.</example>
		// Token: 0x060006B4 RID: 1716 RVA: 0x00015578 File Offset: 0x00014978
		public void FromAscii(string value)
		{
			RasterCommentMetadataType type = this.a;
			if (RasterCommentMetadataDataType.Ascii != RasterCommentMetadata.GetDataType(type))
			{
				throw new ArgumentException("Invalid data type", "dataType");
			}
			ASCIIEncoding asciiencoding = Encoding.ASCII as ASCIIEncoding;
			string s;
			if (value != null)
			{
				s = value;
			}
			else
			{
				s = string.Empty;
			}
			this.b = asciiencoding.GetBytes(s);
		}

		/// <summary>Converts the comment data to an array of <see cref="T:Leadtools.RasterMetadataURational" /> values. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <returns>The comment data converted to an array of <see cref="T:Leadtools.RasterMetadataURational" /> values.</returns>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterCommentMetadata" />.</example>
		// Token: 0x060006B5 RID: 1717 RVA: 0x000155D4 File Offset: 0x000149D4
		public RasterMetadataURational[] ToURational()
		{
			RasterCommentMetadataType type = this.a;
			if (RasterCommentMetadataDataType.URational != RasterCommentMetadata.GetDataType(type))
			{
				throw new ArgumentException("Invalid data type", "dataType");
			}
			RasterCommentMetadataType type2 = this.a;
			RasterCommentMetadataDataType dataType = RasterCommentMetadata.GetDataType(type2);
			int num;
			if (dataType > RasterCommentMetadataDataType.Ascii)
			{
				if (dataType <= RasterCommentMetadataDataType.Rational)
				{
					num = 8;
					goto IL_51;
				}
				if (dataType == RasterCommentMetadataDataType.Int16)
				{
					num = 2;
					goto IL_51;
				}
			}
			num = 1;
			IL_51:
			byte[] array = this.b;
			RasterMetadataURational[] array2 = new RasterMetadataURational[(array == null) ? 0 : (array.Length / num)];
			int num2 = 0;
			if (0 < array2.Length)
			{
				int num3 = num / 2;
				int num4 = 0;
				do
				{
					RasterMetadataURational rasterMetadataURational = new RasterMetadataURational(BitConverter.ToUInt32(this.b, num4), BitConverter.ToUInt32(this.b, num4 + num3));
					array2[num2] = rasterMetadataURational;
					num2++;
					num4 += num;
				}
				while (num2 < array2.Length);
			}
			return array2;
		}

		/// <summary>Sets the comment data to the specified <see cref="T:Leadtools.RasterMetadataURational" /> values. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="value">The data to set.</param>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterCommentMetadata" />.</example>
		// Token: 0x060006B6 RID: 1718 RVA: 0x00015698 File Offset: 0x00014A98
		public void FromURational(RasterMetadataURational[] value)
		{
			RasterCommentMetadataType type = this.a;
			if (RasterCommentMetadataDataType.URational != RasterCommentMetadata.GetDataType(type))
			{
				throw new ArgumentException("Invalid data type", "dataType");
			}
			RasterCommentMetadataType type2 = this.a;
			RasterCommentMetadataDataType dataType = RasterCommentMetadata.GetDataType(type2);
			int num;
			if (dataType > RasterCommentMetadataDataType.Ascii)
			{
				if (dataType <= RasterCommentMetadataDataType.Rational)
				{
					num = 8;
					goto IL_51;
				}
				if (dataType == RasterCommentMetadataDataType.Int16)
				{
					num = 2;
					goto IL_51;
				}
			}
			num = 1;
			IL_51:
			int num2;
			if (value != null)
			{
				num2 = value.Length;
			}
			else
			{
				num2 = 0;
			}
			this.b = new byte[num2 * num];
			int num3 = 0;
			if (0 < num2)
			{
				int num4 = num / 2;
				int num5 = 0;
				do
				{
					byte[] bytes = BitConverter.GetBytes(value[num3].Numerator);
					Array.Copy(bytes, 0, this.b, num5, bytes.Length);
					byte[] bytes2 = BitConverter.GetBytes(value[num3].Denominator);
					Array.Copy(bytes2, 0, this.b, num5 + num4, bytes2.Length);
					num3++;
					num5 += num;
				}
				while (num3 < num2);
			}
		}

		/// <summary>Converts the comment data to an array of <see cref="T:Leadtools.RasterMetadataRational" /> values. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <returns>The comment data converted to an array of <see cref="T:Leadtools.RasterMetadataRational" /> values.</returns>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.WriteComment(System.IO.Stream,System.Int32,Leadtools.RasterCommentMetadata)" />.</example>
		// Token: 0x060006B7 RID: 1719 RVA: 0x00015774 File Offset: 0x00014B74
		public RasterMetadataRational[] ToRational()
		{
			this.a(new RasterCommentMetadataDataType[]
			{
				RasterCommentMetadataDataType.Rational,
				RasterCommentMetadataDataType.URational
			});
			RasterCommentMetadataType type = this.a;
			RasterCommentMetadataDataType dataType = RasterCommentMetadata.GetDataType(type);
			int num;
			if (dataType > RasterCommentMetadataDataType.Ascii)
			{
				if (dataType <= RasterCommentMetadataDataType.Rational)
				{
					num = 8;
					goto IL_48;
				}
				if (dataType == RasterCommentMetadataDataType.Int16)
				{
					num = 2;
					goto IL_48;
				}
			}
			num = 1;
			IL_48:
			byte[] array = this.b;
			RasterMetadataRational[] array2 = new RasterMetadataRational[(array == null) ? 0 : (array.Length / num)];
			int num2 = 0;
			if (0 < array2.Length)
			{
				int num3 = num / 2;
				int num4 = 0;
				do
				{
					RasterMetadataRational rasterMetadataRational = new RasterMetadataRational(BitConverter.ToInt32(this.b, num4), BitConverter.ToInt32(this.b, num4 + num3));
					array2[num2] = rasterMetadataRational;
					num2++;
					num4 += num;
				}
				while (num2 < array2.Length);
			}
			return array2;
		}

		/// <summary>Sets the comment data to the specified <see cref="T:Leadtools.RasterMetadataRational" /> values. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="value">The data to set.</param>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.WriteComment(System.IO.Stream,System.Int32,Leadtools.RasterCommentMetadata)" />.</example>
		// Token: 0x060006B8 RID: 1720 RVA: 0x00015830 File Offset: 0x00014C30
		public void FromRational(RasterMetadataRational[] value)
		{
			this.a(new RasterCommentMetadataDataType[]
			{
				RasterCommentMetadataDataType.Rational,
				RasterCommentMetadataDataType.URational
			});
			RasterCommentMetadataType type = this.a;
			RasterCommentMetadataDataType dataType = RasterCommentMetadata.GetDataType(type);
			int num;
			if (dataType > RasterCommentMetadataDataType.Ascii)
			{
				if (dataType <= RasterCommentMetadataDataType.Rational)
				{
					num = 8;
					goto IL_48;
				}
				if (dataType == RasterCommentMetadataDataType.Int16)
				{
					num = 2;
					goto IL_48;
				}
			}
			num = 1;
			IL_48:
			int num2;
			if (value != null)
			{
				num2 = value.Length;
			}
			else
			{
				num2 = 0;
			}
			this.b = new byte[num2 * num];
			int num3 = 0;
			if (0 < num2)
			{
				int num4 = num / 2;
				int num5 = 0;
				do
				{
					byte[] bytes = BitConverter.GetBytes(value[num3].Numerator);
					Array.Copy(bytes, 0, this.b, num5, bytes.Length);
					byte[] bytes2 = BitConverter.GetBytes(value[num3].Denominator);
					Array.Copy(bytes2, 0, this.b, num5 + num4, bytes2.Length);
					num3++;
					num5 += num;
				}
				while (num3 < num2);
			}
		}

		/// <summary>Converts the comment data to an array of integer values. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <returns>The comment data converted to an array of integer values.</returns>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterCommentMetadata" />.</example>
		// Token: 0x060006B9 RID: 1721 RVA: 0x00015904 File Offset: 0x00014D04
		public short[] ToInt16()
		{
			RasterCommentMetadataType type = this.a;
			if (RasterCommentMetadataDataType.Int16 != RasterCommentMetadata.GetDataType(type))
			{
				throw new ArgumentException("Invalid data type", "dataType");
			}
			RasterCommentMetadataType type2 = this.a;
			RasterCommentMetadataDataType dataType = RasterCommentMetadata.GetDataType(type2);
			int num;
			if (dataType > RasterCommentMetadataDataType.Ascii)
			{
				if (dataType <= RasterCommentMetadataDataType.Rational)
				{
					num = 8;
					goto IL_51;
				}
				if (dataType == RasterCommentMetadataDataType.Int16)
				{
					num = 2;
					goto IL_51;
				}
			}
			num = 1;
			IL_51:
			byte[] array = this.b;
			short[] array2 = new short[(array == null) ? 0 : (array.Length / num)];
			int num2 = 0;
			if (0 < array2.Length)
			{
				int num3 = 0;
				do
				{
					array2[num2] = BitConverter.ToInt16(this.b, num3);
					num2++;
					num3 += num;
				}
				while (num2 < array2.Length);
			}
			return array2;
		}

		/// <summary>Sets the comment data to the specified integer values. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="value">The data to set.</param>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterCommentMetadata" />.</example>
		// Token: 0x060006BA RID: 1722 RVA: 0x000159A4 File Offset: 0x00014DA4
		public void FromInt16(short[] value)
		{
			RasterCommentMetadataType type = this.a;
			if (RasterCommentMetadataDataType.Int16 != RasterCommentMetadata.GetDataType(type))
			{
				throw new ArgumentException("Invalid data type", "dataType");
			}
			if (value != null)
			{
				RasterCommentMetadataType type2 = this.a;
				RasterCommentMetadataDataType dataType = RasterCommentMetadata.GetDataType(type2);
				int num;
				if (dataType > RasterCommentMetadataDataType.Ascii)
				{
					if (dataType <= RasterCommentMetadataDataType.Rational)
					{
						num = 8;
						goto IL_54;
					}
					if (dataType == RasterCommentMetadataDataType.Int16)
					{
						num = 2;
						goto IL_54;
					}
				}
				num = 1;
				IL_54:
				this.b = new byte[value.Length * num];
				int num2 = 0;
				if (0 < value.Length)
				{
					int num3 = 0;
					do
					{
						byte[] bytes = BitConverter.GetBytes(value[num2]);
						Array.Copy(bytes, 0, this.b, num3, bytes.Length);
						num2++;
						num3 += num;
					}
					while (num2 < value.Length);
				}
			}
			else
			{
				this.b = null;
			}
		}

		// Token: 0x040007EE RID: 2030
		private RasterCommentMetadataType a;

		// Token: 0x040007EF RID: 2031
		private byte[] b;

		/// <summary>The separator when a file has two or more IPTC comments. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <remarks>
		///   <para>
		///     <see cref="F:Leadtools.RasterCommentMetadata.IptcSeparator" /> has an Ascii code of 1 and cannot appear in any comment, so there is not a possibility of 
		///       confusion about this character is the separator or part of the comment. Do not confuse this with the character '1', whose Ascii code
		///       is 49!</para>
		///   <para>For more information, refer to <see cref="T:L.Topics.IPTCComments">IPTC Comments</see>.</para>
		/// </remarks>
		/// <example>
		///   <para />
		///   <code lang="VB">        Public Sub CommentsSizeAndTypeExample()
		///    Console.WriteLine("IptcSeparator : {0}", RasterCommentMetadata.IptcSeparator)
		///
		///    Console.WriteLine("Data type sizes:")
		///    Console.WriteLine("------------------")
		///    Dim dataTypes As Array = System.Enum.GetValues(GetType(RasterCommentMetadataDataType))
		///    For Each dataType As RasterCommentMetadataDataType In dataTypes
		///       Dim size As Integer = RasterCommentMetadata.GetDataTypeSize(dataType)
		///       Console.WriteLine("{0}: {1} bytes", dataType, size)
		///    Next dataType
		///
		///    Console.WriteLine("Comment data types:")
		///    Console.WriteLine("------------------")
		///    Dim types As Array = System.Enum.GetValues(GetType(RasterCommentMetadataType))
		///    For Each type As RasterCommentMetadataType In types
		///       Dim dataType As RasterCommentMetadataDataType = RasterCommentMetadata.GetDataType(type)
		///       Console.WriteLine("{0}: {1}", type, dataType)
		///    Next type
		/// End Sub</code>
		///   <code lang="CS">      public void CommentsSizeAndTypeExample()
		/// {
		///    Console.WriteLine("IptcSeparator : {0}", RasterCommentMetadata.IptcSeparator);
		///
		///    Console.WriteLine("Data type sizes:");
		///    Console.WriteLine("------------------");
		///    Array dataTypes = Enum.GetValues(typeof(RasterCommentMetadataDataType));
		///    foreach(RasterCommentMetadataDataType dataType in dataTypes)
		///    {
		///       int size = RasterCommentMetadata.GetDataTypeSize(dataType);
		///       Console.WriteLine("{0}: {1} bytes", dataType, size);
		///    }
		///
		///    Console.WriteLine("Comment data types:");
		///    Console.WriteLine("------------------");
		///    Array types = Enum.GetValues(typeof(RasterCommentMetadataType));
		///    foreach(RasterCommentMetadataType type in types)
		///    {
		///       RasterCommentMetadataDataType dataType = RasterCommentMetadata.GetDataType(type);
		///       Console.WriteLine("{0}: {1}", type, dataType);
		///    }
		/// }</code>
		///   <code lang="SilverlightCSharp">      private static T[] GetEnumValues&lt;T&gt;()
		/// {
		///    Type enumType = typeof(T);
		///    if (!enumType.IsEnum)
		///    {
		///       throw new ArgumentException("Not an enum type: " + enumType.Name);
		///    }
		///    List&lt;T&gt; values = new List&lt;T&gt;();
		///    foreach (System.Reflection.FieldInfo field in enumType.GetFields())
		///    {
		///       if (field.IsLiteral)
		///          values.Add((T)field.GetValue(enumType));
		///    }
		///    return values.ToArray();
		/// }
		/// public void CommentsSizeAndTypeExample()
		/// {
		///    Debug.WriteLine("IptcSeparator : {0}", RasterCommentMetadata.IptcSeparator);
		///
		///    Debug.WriteLine("Data type sizes:");
		///    Debug.WriteLine("------------------");
		///    RasterCommentMetadataType[] dataTypes = GetEnumValues&lt;RasterCommentMetadataType&gt;();
		///    foreach(RasterCommentMetadataDataType dataType in dataTypes)
		///    {
		///       int size = RasterCommentMetadata.GetDataTypeSize(dataType);
		///       Debug.WriteLine("{0}: {1} bytes", dataType, size);
		///    }
		///
		///    Debug.WriteLine("Comment data types:");
		///    Debug.WriteLine("------------------");
		///    RasterCommentMetadataType[] types = GetEnumValues&lt;RasterCommentMetadataType&gt;();
		///    foreach (RasterCommentMetadataType type in types)
		///    {
		///       RasterCommentMetadataDataType dataType = RasterCommentMetadata.GetDataType(type);
		///       Debug.WriteLine("{0}: {1}", type, dataType);
		///    }
		/// }</code>
		///   <code lang="SilverlightVB">      Private Shared Function GetEnumValues(Of T)() As T()
		///    Dim enumType As Type = GetType(T)
		///    If (Not enumType.IsEnum) Then
		///       Throw New ArgumentException("Not an enum type: " &amp; enumType.Name)
		///    End If
		///    Dim values As List(Of T) = New List(Of T)()
		///    For Each field As System.Reflection.FieldInfo In enumType.GetFields()
		///       If field.IsLiteral Then
		///          values.Add(CType(field.GetValue(enumType), T))
		///       End If
		///    Next field
		///    Return values.ToArray()
		/// End Function
		/// Public Sub CommentsSizeAndTypeExample()
		///    Debug.WriteLine("IptcSeparator : {0}", RasterCommentMetadata.IptcSeparator)
		///
		///    Debug.WriteLine("Data type sizes:")
		///    Debug.WriteLine("------------------")
		///    Dim dataTypes As RasterCommentMetadataType() = GetEnumValues(Of RasterCommentMetadataType)()
		///    For Each dataType As RasterCommentMetadataDataType In dataTypes
		///       Dim size As Integer = RasterCommentMetadata.GetDataTypeSize(dataType)
		///       Debug.WriteLine("{0}: {1} bytes", dataType, size)
		///    Next dataType
		///
		///    Debug.WriteLine("Comment data types:")
		///    Debug.WriteLine("------------------")
		///    Dim types As RasterCommentMetadataType() = GetEnumValues(Of RasterCommentMetadataType)()
		///    For Each type As RasterCommentMetadataType In types
		///       Dim dataType As RasterCommentMetadataDataType = RasterCommentMetadata.GetDataType(type)
		///       Debug.WriteLine("{0}: {1}", type, dataType)
		///    Next type
		/// End Sub</code>
		/// </example>
		// Token: 0x040007F0 RID: 2032
		public static readonly int IptcSeparator = 1;
	}
}
