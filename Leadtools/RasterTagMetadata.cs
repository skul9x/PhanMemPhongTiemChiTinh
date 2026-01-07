using System;
using System.Text;

namespace Leadtools
{
	/// <summary>Extends the <see cref="T:Leadtools.RasterMetadata" /> class to provide functionality for dealing with tag metadata stored within various image file formats. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <remarks>
	///   <para>The TIFF file formats support a number of comments that are saved and loaded using predefined tags.</para>
	///   <para>If the comments do not meet your needs, you can define your own tag for saving additional non-raster data in a TIFF file. For example,
	///       you may want to define a tag to save annotations.</para>
	///   <para>The TIFF 6.0 Specification sets aside a range of private tags that developers can define. To avoid conflicts 
	///       with files created by other developers, you can register your tag by contacting Adobe Developer Relations. 
	///       The E-Mail address posted on The Unofficial TIFF Home Page is <strong>gapdevsup@adobe.com</strong>.</para>
	///   <p>Some restrictions apply to this function if you use an IFD to indicate to which page to write the metadata. 
	///       See the <see cref="T:L.Topics.LoadingAndSavingLargeTIFFFiles">Loading And Saving Large TIFF Files</see> topic for more information.</p>
	/// </remarks>
	/// <example>
	///   <para>This example will save then load some tags to/from a tif file.</para>
	///   <code lang="VB">        Public Sub RasterTagMetadataExample()
	///    Dim codecs As RasterCodecs = New RasterCodecs()
	///    codecs.ThrowExceptionsOnInvalidImages = True
	///
	///    Dim srcFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp")
	///    Dim destFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1_tags.tif")
	///
	///    ' Load the image
	///    Dim image As RasterImage = codecs.Load(srcFileName)
	///
	///    ' add the tags
	///    Const tagSoftware As Integer = &amp;H131
	///
	///    Dim tag As RasterTagMetadata
	///
	///    ' Ascii
	///    tag = New RasterTagMetadata()
	///    tag.Id = tagSoftware
	///    tag.DataType = RasterTagMetadataDataType.Ascii
	///    tag.FromAscii("Test String")
	///    image.Tags.Add(tag)
	///
	///    ' Byte
	///    tag = New RasterTagMetadata()
	///    tag.Id = tagSoftware
	///    tag.DataType = RasterTagMetadataDataType.Byte
	///    Dim byteArray As Byte() = New Byte(0) {}
	///    byteArray(0) = 10
	///    tag.FromByte(byteArray)
	///    image.Tags.Add(tag)
	///
	///    ' SByte
	///    tag = New RasterTagMetadata()
	///    tag.Id = tagSoftware
	///    tag.DataType = RasterTagMetadataDataType.SByte
	///    Dim sbyteArray As SByte() = New SByte(0) {}
	///    sbyteArray(0) = -45
	///    tag.FromSByte(sbyteArray)
	///    image.Tags.Add(tag)
	///
	///    ' Int16
	///    tag = New RasterTagMetadata()
	///    tag.Id = tagSoftware
	///    tag.DataType = RasterTagMetadataDataType.Int16
	///    Dim shortArray As Short() = New Short(0) {}
	///    shortArray(0) = 64
	///    tag.FromInt16(shortArray)
	///    image.Tags.Add(tag)
	///
	///    ' Uint16
	///    tag = New RasterTagMetadata()
	///    tag.Id = tagSoftware
	///    tag.DataType = RasterTagMetadataDataType.UInt16
	///    Dim uint16Array As System.UInt16() = New System.UInt16(0) {}
	///    uint16Array(0) = 50
	///    tag.FromUInt16(uint16Array)
	///    image.Tags.Add(tag)
	///
	///    ' Int32
	///    tag = New RasterTagMetadata()
	///    tag.Id = tagSoftware
	///    tag.DataType = RasterTagMetadataDataType.Int32
	///    Dim intArray As Integer() = New Integer(0) {}
	///    intArray(0) = -1326
	///    tag.FromInt32(intArray)
	///    image.Tags.Add(tag)
	///
	///    ' Uint32
	///    tag = New RasterTagMetadata()
	///    tag.Id = tagSoftware
	///    tag.DataType = RasterTagMetadataDataType.UInt32
	///    Dim uintArray As System.UInt32() = New System.UInt32(0) {}
	///    uintArray(0) = 1326
	///    tag.FromUInt32(uintArray)
	///    image.Tags.Add(tag)
	///
	///    ' single
	///    tag = New RasterTagMetadata()
	///    tag.Id = tagSoftware
	///    tag.DataType = RasterTagMetadataDataType.Single
	///    Dim singleArray As Single() = New Single(0) {}
	///    singleArray(0) = 4.53F
	///    tag.FromSingle(singleArray)
	///    image.Tags.Add(tag)
	///
	///    ' Double
	///    tag = New RasterTagMetadata()
	///    tag.Id = tagSoftware
	///    tag.DataType = RasterTagMetadataDataType.Double
	///    Dim doubleArray As Double() = New Double(0) {}
	///    doubleArray(0) = 7.1
	///    tag.FromDouble(doubleArray)
	///    image.Tags.Add(tag)
	///
	///    ' Rational
	///    tag = New RasterTagMetadata()
	///    tag.Id = tagSoftware
	///    tag.DataType = RasterTagMetadataDataType.Rational
	///    Dim rational As RasterMetadataRational() = New RasterMetadataRational(0) {}
	///    rational(0) = New RasterMetadataRational()
	///    rational(0).Numerator = 3
	///    rational(0).Denominator = 2
	///    tag.FromRational(rational)
	///    image.Tags.Add(tag)
	///
	///    ' URational
	///    tag = New RasterTagMetadata()
	///    tag.Id = tagSoftware
	///    tag.DataType = RasterTagMetadataDataType.URational
	///    Dim urational As RasterMetadataURational() = New RasterMetadataURational(0) {}
	///    urational(0) = New RasterMetadataURational(3, 2)
	///    tag.FromURational(urational)
	///    image.Tags.Add(tag)
	///
	///    ' Save the image and its tags to the destination tiff file
	///    codecs.Options.Save.Tags = True
	///    codecs.Save(image, destFileName, RasterImageFormat.Tif, 1)
	///
	///    ' Enumerate the tags from the file
	///    AddHandler codecs.TagFound, AddressOf codecs_TagFound
	///    codecs.EnumTags(destFileName, 1)
	///
	///    ' clean up
	///    image.Dispose()
	/// End Sub
	///
	/// Private Sub codecs_TagFound(ByVal sender As Object, ByVal e As CodecsEnumTagsEventArgs)
	///    Console.WriteLine("Found tag id = {0}, count = {1}, type = {2}", e.Id, e.Count, e.MetadataType)
	/// End Sub
	///
	///    Public NotInheritable Class LEAD_VARS
	/// Public Const ImagesDir As String = "C:\Users\Public\Documents\LEADTOOLS Images"
	///    End Class</code>
	///   <code lang="CS">      public void RasterTagMetadataExample()
	/// {
	///    RasterCodecs codecs = new RasterCodecs();
	///    codecs.ThrowExceptionsOnInvalidImages = true;
	///
	///    string srcFileName = Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp");
	///    string destFileName = Path.Combine(LEAD_VARS.ImagesDir, "Image1_tags.tif");
	///
	///    // Load the image
	///    RasterImage image = codecs.Load(srcFileName);
	///
	///    // add the tags
	///    const int tagSoftware = 0x131;
	///
	///    RasterTagMetadata tag;
	///
	///    // Ascii
	///    tag = new RasterTagMetadata();
	///    tag.Id = tagSoftware;
	///    tag.DataType = RasterTagMetadataDataType.Ascii;
	///    tag.FromAscii("Test String");
	///    image.Tags.Add(tag);
	///
	///    // Byte
	///    tag = new RasterTagMetadata();
	///    tag.Id = tagSoftware;
	///    tag.DataType = RasterTagMetadataDataType.Byte;
	///    byte[] byteArray = new byte[1];
	///    byteArray[0] = 10;
	///    tag.FromByte(byteArray);
	///    image.Tags.Add(tag);
	///
	///    // SByte
	///    tag = new RasterTagMetadata();
	///    tag.Id = tagSoftware;
	///    tag.DataType = RasterTagMetadataDataType.SByte;
	///    sbyte[] sbyteArray = new sbyte[1];
	///    sbyteArray[0] = -45;
	///    tag.FromSByte(sbyteArray);
	///    image.Tags.Add(tag);
	///
	///    // Int16
	///    tag = new RasterTagMetadata();
	///    tag.Id = tagSoftware;
	///    tag.DataType = RasterTagMetadataDataType.Int16;
	///    short[] shortArray = new short[1];
	///    shortArray[0] = 64;
	///    tag.FromInt16(shortArray);
	///    image.Tags.Add(tag);
	///
	///    // Uint16
	///    tag = new RasterTagMetadata();
	///    tag.Id = tagSoftware;
	///    tag.DataType = RasterTagMetadataDataType.UInt16;
	///    ushort[] uint16Array = new ushort[1];
	///    uint16Array[0] = 50;
	///    tag.FromUInt16(uint16Array);
	///    image.Tags.Add(tag);
	///
	///    // Int32
	///    tag = new RasterTagMetadata();
	///    tag.Id = tagSoftware;
	///    tag.DataType = RasterTagMetadataDataType.Int32;
	///    int[] intArray = new int[1];
	///    intArray[0] = -1326;
	///    tag.FromInt32(intArray);
	///    image.Tags.Add(tag);
	///
	///    // Uint32
	///    tag = new RasterTagMetadata();
	///    tag.Id = tagSoftware;
	///    tag.DataType = RasterTagMetadataDataType.UInt32;
	///    uint[] uintArray = new uint[1];
	///    uintArray[0] = 1326;
	///    tag.FromUInt32(uintArray);
	///    image.Tags.Add(tag);
	///
	///    // single
	///    tag = new RasterTagMetadata();
	///    tag.Id = tagSoftware;
	///    tag.DataType = RasterTagMetadataDataType.Single;
	///    float[] singleArray = new float[1];
	///    singleArray[0] = 4.53f;
	///    tag.FromSingle(singleArray);
	///    image.Tags.Add(tag);
	///
	///    // Double
	///    tag = new RasterTagMetadata();
	///    tag.Id = tagSoftware;
	///    tag.DataType = RasterTagMetadataDataType.Double;
	///    double[] doubleArray = new double[1];
	///    doubleArray[0] = 7.1;
	///    tag.FromDouble(doubleArray);
	///    image.Tags.Add(tag);
	///
	///    // Rational
	///    tag = new RasterTagMetadata();
	///    tag.Id = tagSoftware;
	///    tag.DataType = RasterTagMetadataDataType.Rational;
	///    RasterMetadataRational[] rational = new RasterMetadataRational[1];
	///    rational[0] = new RasterMetadataRational();
	///    rational[0].Numerator = 3;
	///    rational[0].Denominator = 2;
	///    tag.FromRational(rational);
	///    image.Tags.Add(tag);
	///
	///    // URational
	///    tag = new RasterTagMetadata();
	///    tag.Id = tagSoftware;
	///    tag.DataType = RasterTagMetadataDataType.URational;
	///    RasterMetadataURational[] urational = new RasterMetadataURational[1];
	///    urational[0] = new RasterMetadataURational(3, 2);
	///    tag.FromURational(urational);
	///    image.Tags.Add(tag);
	///
	///    // Save the image and its tags to the destination tiff file
	///    codecs.Options.Save.Tags = true;
	///    codecs.Save(image, destFileName, RasterImageFormat.Tif, 1);
	///
	///    // Enumerate the tags from the file
	///    codecs.TagFound += new EventHandler&lt;CodecsEnumTagsEventArgs&gt;(codecs_TagFound);
	///    codecs.EnumTags(destFileName, 1);
	///
	///    // clean up
	///    image.Dispose();
	/// }
	///
	/// void codecs_TagFound(object sender, CodecsEnumTagsEventArgs e)
	/// {
	///    Console.WriteLine("Found tag id = {0}, count = {1}, type = {2}", e.Id, e.Count, e.MetadataType);
	/// }
	///
	///    static class LEAD_VARS
	///    {
	/// public const string ImagesDir = @"C:\Users\Public\Documents\LEADTOOLS Images";
	///    }</code>
	///   <code lang="SilverlightCSharp">      public void RasterTagMetadataExample(RasterImage image, Stream destStream)
	/// {
	///    RasterCodecs codecs = new RasterCodecs();
	///    // add the tags
	///    const int tagSoftware = 0x131;
	///
	///    RasterTagMetadata tag;
	///
	///    // Ascii
	///    tag = new RasterTagMetadata();
	///    tag.Id = tagSoftware;
	///    tag.DataType = RasterTagMetadataDataType.Ascii;
	///    tag.FromAscii("Test String");
	///    image.Tags.Add(tag);
	///
	///    // Byte
	///    tag = new RasterTagMetadata();
	///    tag.Id = tagSoftware;
	///    tag.DataType = RasterTagMetadataDataType.Byte;
	///    byte[] byteArray = new byte[1];
	///    byteArray[0] = 10;
	///    tag.FromByte(byteArray);
	///    image.Tags.Add(tag);
	///
	///    // SByte
	///    tag = new RasterTagMetadata();
	///    tag.Id = tagSoftware;
	///    tag.DataType = RasterTagMetadataDataType.SByte;
	///    sbyte[] sbyteArray = new sbyte[1];
	///    sbyteArray[0] = -45;
	///    tag.FromSByte(sbyteArray);
	///    image.Tags.Add(tag);
	///
	///    // Int16
	///    tag = new RasterTagMetadata();
	///    tag.Id = tagSoftware;
	///    tag.DataType = RasterTagMetadataDataType.Int16;
	///    short[] shortArray = new short[1];
	///    shortArray[0] = 64;
	///    tag.FromInt16(shortArray);
	///    image.Tags.Add(tag);
	///
	///    // Uint16
	///    tag = new RasterTagMetadata();
	///    tag.Id = tagSoftware;
	///    tag.DataType = RasterTagMetadataDataType.UInt16;
	///    ushort[] uint16Array = new ushort[1];
	///    uint16Array[0] = 50;
	///    tag.FromUInt16(uint16Array);
	///    image.Tags.Add(tag);
	///
	///    // Int32
	///    tag = new RasterTagMetadata();
	///    tag.Id = tagSoftware;
	///    tag.DataType = RasterTagMetadataDataType.Int32;
	///    int[] intArray = new int[1];
	///    intArray[0] = -1326;
	///    tag.FromInt32(intArray);
	///    image.Tags.Add(tag);
	///
	///    // Uint32
	///    tag = new RasterTagMetadata();
	///    tag.Id = tagSoftware;
	///    tag.DataType = RasterTagMetadataDataType.UInt32;
	///    uint[] uintArray = new uint[1];
	///    uintArray[0] = 1326;
	///    tag.FromUInt32(uintArray);
	///    image.Tags.Add(tag);
	///
	///    // single
	///    tag = new RasterTagMetadata();
	///    tag.Id = tagSoftware;
	///    tag.DataType = RasterTagMetadataDataType.Single;
	///    float[] singleArray = new float[1];
	///    singleArray[0] = 4.53f;
	///    tag.FromSingle(singleArray);
	///    image.Tags.Add(tag);
	///
	///    // Double
	///    tag = new RasterTagMetadata();
	///    tag.Id = tagSoftware;
	///    tag.DataType = RasterTagMetadataDataType.Double;
	///    double[] doubleArray = new double[1];
	///    doubleArray[0] = 7.1;
	///    tag.FromDouble(doubleArray);
	///    image.Tags.Add(tag);
	///
	///    // Rational
	///    tag = new RasterTagMetadata();
	///    tag.Id = tagSoftware;
	///    tag.DataType = RasterTagMetadataDataType.Rational;
	///    RasterMetadataRational[] rational = new RasterMetadataRational[1];
	///    rational[0] = new RasterMetadataRational();
	///    rational[0].Numerator = 3;
	///    rational[0].Denominator = 2;
	///    tag.FromRational(rational);
	///    image.Tags.Add(tag);
	///
	///    // URational
	///    tag = new RasterTagMetadata();
	///    tag.Id = tagSoftware;
	///    tag.DataType = RasterTagMetadataDataType.URational;
	///    RasterMetadataURational[] urational = new RasterMetadataURational[1];
	///    urational[0] = new RasterMetadataURational(3, 2);
	///    tag.FromURational(urational);
	///    image.Tags.Add(tag);
	///
	///    // Save the image and its tags to the destination tiff file
	///    codecs.Options.Save.Tags = true;
	///    codecs.Save(image, destStream, RasterImageFormat.Tif, 1);
	///
	///    // Enumerate the tags from the file
	///    codecs.TagFound += new EventHandler&lt;CodecsEnumTagsEventArgs&gt;(codecs_TagFound);
	///    codecs.EnumTags(destStream, 1);
	///
	///    // clean up
	///    image.Dispose();
	/// }
	///
	/// void codecs_TagFound(object sender, CodecsEnumTagsEventArgs e)
	/// {
	///    Debug.WriteLine("Found tag id = {0}, count = {1}, type = {2}", e.Id, e.Count, e.MetadataType);
	/// }</code>
	///   <code lang="SilverlightVB">      Public Sub RasterTagMetadataExample(ByVal image As RasterImage, ByVal destStream As Stream)
	///    Dim codecs As RasterCodecs = New RasterCodecs()
	///    ' add the tags
	///    Const tagSoftware As Integer = &amp;H131
	///
	///    Dim tag As RasterTagMetadata
	///
	///    ' Ascii
	///    tag = New RasterTagMetadata()
	///    tag.Id = tagSoftware
	///    tag.DataType = RasterTagMetadataDataType.Ascii
	///    tag.FromAscii("Test String")
	///    image.Tags.Add(tag)
	///
	///    ' Byte
	///    tag = New RasterTagMetadata()
	///    tag.Id = tagSoftware
	///    tag.DataType = RasterTagMetadataDataType.Byte
	///    Dim byteArray As Byte() = New Byte(0){}
	///    byteArray(0) = 10
	///    tag.FromByte(byteArray)
	///    image.Tags.Add(tag)
	///
	///    ' SByte
	///    tag = New RasterTagMetadata()
	///    tag.Id = tagSoftware
	///    tag.DataType = RasterTagMetadataDataType.SByte
	///    Dim sbyteArray As SByte() = New SByte(0){}
	///    sbyteArray(0) = -45
	///    tag.FromSByte(sbyteArray)
	///    image.Tags.Add(tag)
	///
	///    ' Int16
	///    tag = New RasterTagMetadata()
	///    tag.Id = tagSoftware
	///    tag.DataType = RasterTagMetadataDataType.Int16
	///    Dim shortArray As Short() = New Short(0){}
	///    shortArray(0) = 64
	///    tag.FromInt16(shortArray)
	///    image.Tags.Add(tag)
	///
	///    ' Uint16
	///    tag = New RasterTagMetadata()
	///    tag.Id = tagSoftware
	///    tag.DataType = RasterTagMetadataDataType.UInt16
	///    Dim uint16Array As UShort() = New UShort(0){}
	///    uint16Array(0) = 50
	///    tag.FromUInt16(uint16Array)
	///    image.Tags.Add(tag)
	///
	///    ' Int32
	///    tag = New RasterTagMetadata()
	///    tag.Id = tagSoftware
	///    tag.DataType = RasterTagMetadataDataType.Int32
	///    Dim intArray As Integer() = New Integer(0){}
	///    intArray(0) = -1326
	///    tag.FromInt32(intArray)
	///    image.Tags.Add(tag)
	///
	///    ' Uint32
	///    tag = New RasterTagMetadata()
	///    tag.Id = tagSoftware
	///    tag.DataType = RasterTagMetadataDataType.UInt32
	///    Dim uintArray As UInteger() = New UInteger(0){}
	///    uintArray(0) = 1326
	///    tag.FromUInt32(uintArray)
	///    image.Tags.Add(tag)
	///
	///    ' single
	///    tag = New RasterTagMetadata()
	///    tag.Id = tagSoftware
	///    tag.DataType = RasterTagMetadataDataType.Single
	///    Dim singleArray As Single() = New Single(0){}
	///    singleArray(0) = 4.53f
	///    tag.FromSingle(singleArray)
	///    image.Tags.Add(tag)
	///
	///    ' Double
	///    tag = New RasterTagMetadata()
	///    tag.Id = tagSoftware
	///    tag.DataType = RasterTagMetadataDataType.Double
	///    Dim doubleArray As Double() = New Double(0){}
	///    doubleArray(0) = 7.1
	///    tag.FromDouble(doubleArray)
	///    image.Tags.Add(tag)
	///
	///    ' Rational
	///    tag = New RasterTagMetadata()
	///    tag.Id = tagSoftware
	///    tag.DataType = RasterTagMetadataDataType.Rational
	///    Dim rational As RasterMetadataRational() = New RasterMetadataRational(0){}
	///    rational(0) = New RasterMetadataRational()
	///    rational(0).Numerator = 3
	///    rational(0).Denominator = 2
	///    tag.FromRational(rational)
	///    image.Tags.Add(tag)
	///
	///    ' URational
	///    tag = New RasterTagMetadata()
	///    tag.Id = tagSoftware
	///    tag.DataType = RasterTagMetadataDataType.URational
	///    Dim urational As RasterMetadataURational() = New RasterMetadataURational(0){}
	///    urational(0) = New RasterMetadataURational(3, 2)
	///    tag.FromURational(urational)
	///    image.Tags.Add(tag)
	///
	///    ' Save the image and its tags to the destination tiff file
	///    codecs.Options.Save.Tags = True
	///    codecs.Save(image, destStream, RasterImageFormat.Tif, 1)
	///
	///    ' Enumerate the tags from the file
	///    AddHandler codecs.TagFound, AddressOf codecs_TagFound
	///    codecs.EnumTags(destStream, 1)
	///
	///    ' clean up
	///    image.Dispose()
	/// End Sub
	///
	/// Private Sub codecs_TagFound(ByVal sender As Object, ByVal e As CodecsEnumTagsEventArgs)
	///    Debug.WriteLine("Found tag id = {0}, count = {1}, type = {2}", e.Id, e.Count, e.MetadataType)
	/// End Sub</code>
	/// </example>
	// Token: 0x02000253 RID: 595
	[Serializable]
	public class RasterTagMetadata : RasterMetadata
	{
		// Token: 0x0600067F RID: 1663 RVA: 0x00015B5C File Offset: 0x00014F5C
		private void a(int A_1, RasterTagMetadataDataType A_2, byte[] A_3)
		{
			this.a = A_1;
			this.b = A_2;
			this.c = A_3;
		}

		// Token: 0x06000680 RID: 1664 RVA: 0x00015BC0 File Offset: 0x00014FC0
		private void a(RasterTagMetadataDataType A_1)
		{
			RasterTagMetadataDataType rasterTagMetadataDataType = this.b;
			if (rasterTagMetadataDataType != A_1)
			{
				throw new ArgumentException("Invalid data type", "dataType");
			}
		}

		// Token: 0x06000681 RID: 1665 RVA: 0x00015B80 File Offset: 0x00014F80
		private void a(RasterTagMetadataDataType[] A_1)
		{
			int num = 0;
			int num2 = A_1.Length;
			if (0 < num2)
			{
				RasterTagMetadataDataType rasterTagMetadataDataType = this.b;
				for (;;)
				{
					RasterTagMetadataDataType rasterTagMetadataDataType2 = A_1[num];
					if (rasterTagMetadataDataType == rasterTagMetadataDataType2)
					{
						break;
					}
					num++;
					if (num >= num2)
					{
						goto IL_22;
					}
				}
				return;
			}
			IL_22:
			throw new ArgumentException("Invalid data type", "dataType");
		}

		/// <summary>Initializes a new instance of <see cref="T:Leadtools.RasterTagMetadata" /> with the specified values. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="id">The tag id</param>
		/// <param name="dataType">The data type of the tag</param>
		/// <param name="data">The data for the tag</param>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterTagMetadata" />.</example>
		// Token: 0x06000682 RID: 1666 RVA: 0x00015C24 File Offset: 0x00015024
		public RasterTagMetadata(int id, RasterTagMetadataDataType dataType, byte[] data)
		{
			this.a = id;
			this.b = dataType;
			this.c = data;
		}

		/// <summary>Initializes a new instance of <see cref="T:Leadtools.RasterTagMetadata" /> with default values. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterTagMetadata" />.</example>
		// Token: 0x06000683 RID: 1667 RVA: 0x00015BEC File Offset: 0x00014FEC
		public RasterTagMetadata()
		{
			byte[] array = new byte[]
			{
				0
			};
			this.a = 32768;
			this.b = RasterTagMetadataDataType.Byte;
			this.c = array;
		}

		/// <summary>Makes an exact copy of this <see cref="T:Leadtools.RasterTagMetadata" /> object. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <returns>The <see cref="T:Leadtools.RasterTagMetadata" /> that this method creates.</returns>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="M:Leadtools.RasterTagMetadata.#ctor" />.</example>
		// Token: 0x06000684 RID: 1668 RVA: 0x00015C4C File Offset: 0x0001504C
		public RasterTagMetadata Clone()
		{
			byte[] array = this.c;
			byte[] data;
			if (array != null)
			{
				data = (array.Clone() as byte[]);
			}
			else
			{
				data = null;
			}
			RasterTagMetadataDataType dataType = this.b;
			return new RasterTagMetadata(this.a, dataType, data);
		}

		/// <summary>Gets or sets the tag id. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The tag id.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.WriteTag(System.IO.Stream,System.Int32,Leadtools.RasterTagMetadata)" />.</example>
		// Token: 0x17000057 RID: 87
		// (get) Token: 0x06000685 RID: 1669 RVA: 0x000043F8 File Offset: 0x000037F8
		// (set) Token: 0x06000686 RID: 1670 RVA: 0x0000440C File Offset: 0x0000380C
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

		/// <summary>Gets or sets the data type for the tag. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The data type for the tag.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.WriteTag(System.IO.Stream,System.Int32,Leadtools.RasterTagMetadata)" />.</example>
		// Token: 0x17000056 RID: 86
		// (get) Token: 0x06000687 RID: 1671 RVA: 0x00004420 File Offset: 0x00003820
		// (set) Token: 0x06000688 RID: 1672 RVA: 0x00004434 File Offset: 0x00003834
		public RasterTagMetadataDataType DataType
		{
			get
			{
				return this.b;
			}
			set
			{
				this.b = value;
			}
		}

		/// <summary>Gets the tag data. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <returns>An array of bytes containing the data for the tag.</returns>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.ReadTag(System.IO.Stream,System.Int32,System.Int32)" />.</example>
		// Token: 0x06000689 RID: 1673 RVA: 0x00004448 File Offset: 0x00003848
		public byte[] GetData()
		{
			return this.c;
		}

		/// <summary>Sets the tag data. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="value">An array of bytes containing the data for the tag.</param>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.ReadTag(System.IO.Stream,System.Int32,System.Int32)" />.</example>
		// Token: 0x0600068A RID: 1674 RVA: 0x0000445C File Offset: 0x0000385C
		public void SetData(byte[] value)
		{
			this.c = value;
		}

		/// <summary>Gets the size (in bytes) of the tag data. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The size in bytes of the tag data.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.ReadTag(System.IO.Stream,System.Int32,System.Int32)" />.</example>
		// Token: 0x17000055 RID: 85
		// (get) Token: 0x0600068B RID: 1675 RVA: 0x00015C8C File Offset: 0x0001508C
		public int Count
		{
			get
			{
				byte[] array = this.c;
				if (array != null)
				{
					int num;
					switch (this.b)
					{
					case RasterTagMetadataDataType.Byte:
					case RasterTagMetadataDataType.Ascii:
					case RasterTagMetadataDataType.SByte:
					case RasterTagMetadataDataType.Undefined:
						num = 1;
						break;
					case RasterTagMetadataDataType.UInt16:
					case RasterTagMetadataDataType.Int16:
						num = 2;
						break;
					case RasterTagMetadataDataType.UInt32:
					case RasterTagMetadataDataType.Int32:
					case RasterTagMetadataDataType.Single:
						num = 4;
						break;
					case RasterTagMetadataDataType.URational:
					case RasterTagMetadataDataType.Rational:
					case RasterTagMetadataDataType.Double:
						num = 8;
						break;
					default:
						num = 0;
						break;
					}
					return array.Length / num;
				}
				return 0;
			}
		}

		/// <summary>Gets the size of the specified <see cref="T:Leadtools.RasterTagMetadataDataType" />. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="dataType">The <see cref="T:Leadtools.RasterTagMetadataDataType" /> for which to get the size.</param>
		/// <returns>The size in bytes of the specified <see cref="T:Leadtools.RasterTagMetadataDataType" />.</returns>
		/// <noremarks />
		/// <noexample />
		// Token: 0x0600068C RID: 1676 RVA: 0x00015CFC File Offset: 0x000150FC
		public static int GetDataTypeSize(RasterTagMetadataDataType dataType)
		{
			switch (dataType)
			{
			case RasterTagMetadataDataType.Byte:
			case RasterTagMetadataDataType.Ascii:
			case RasterTagMetadataDataType.SByte:
			case RasterTagMetadataDataType.Undefined:
				return 1;
			case RasterTagMetadataDataType.UInt16:
			case RasterTagMetadataDataType.Int16:
				return 2;
			case RasterTagMetadataDataType.UInt32:
			case RasterTagMetadataDataType.Int32:
			case RasterTagMetadataDataType.Single:
				return 4;
			case RasterTagMetadataDataType.URational:
			case RasterTagMetadataDataType.Rational:
			case RasterTagMetadataDataType.Double:
				return 8;
			default:
				return 0;
			}
		}

		/// <summary>Converts the tag data to an array of bytes. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <returns>The tag data converted to an arry of bytes.</returns>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterTagMetadata" /></example>
		// Token: 0x0600068D RID: 1677 RVA: 0x00015D4C File Offset: 0x0001514C
		public byte[] ToByte()
		{
			this.a(new RasterTagMetadataDataType[]
			{
				RasterTagMetadataDataType.Byte,
				RasterTagMetadataDataType.SByte
			});
			return this.c;
		}

		/// <summary>Sets the tag data to the specified array of bytes. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="value">The data to set.</param>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="M:Leadtools.RasterTagMetadata.#ctor" /></example>
		// Token: 0x0600068E RID: 1678 RVA: 0x00015D78 File Offset: 0x00015178
		public void FromByte(byte[] value)
		{
			RasterTagMetadataDataType rasterTagMetadataDataType = this.b;
			if (rasterTagMetadataDataType != RasterTagMetadataDataType.Byte)
			{
				throw new ArgumentException("Invalid data type", "dataType");
			}
			this.c = value;
		}

		/// <summary>Converts the tag data to an array of signed bytes. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <returns>The tag data converted to an arry of signed bytes.</returns>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterTagMetadata" /></example>
		// Token: 0x0600068F RID: 1679 RVA: 0x00015DAC File Offset: 0x000151AC
		[CLSCompliant(false)]
		public sbyte[] ToSByte()
		{
			RasterTagMetadataDataType rasterTagMetadataDataType = this.b;
			RasterTagMetadataDataType rasterTagMetadataDataType2 = rasterTagMetadataDataType;
			if (rasterTagMetadataDataType2 != RasterTagMetadataDataType.SByte)
			{
				throw new ArgumentException("Invalid data type", "dataType");
			}
			byte[] array = this.c;
			if (array != null)
			{
				int num;
				switch (rasterTagMetadataDataType)
				{
				case RasterTagMetadataDataType.Byte:
				case RasterTagMetadataDataType.Ascii:
				case RasterTagMetadataDataType.SByte:
				case RasterTagMetadataDataType.Undefined:
					num = 1;
					break;
				case RasterTagMetadataDataType.UInt16:
				case RasterTagMetadataDataType.Int16:
					num = 2;
					break;
				case RasterTagMetadataDataType.UInt32:
				case RasterTagMetadataDataType.Int32:
				case RasterTagMetadataDataType.Single:
					num = 4;
					break;
				case RasterTagMetadataDataType.URational:
				case RasterTagMetadataDataType.Rational:
				case RasterTagMetadataDataType.Double:
					num = 8;
					break;
				default:
					num = 0;
					break;
				}
				sbyte[] array2 = new sbyte[array.Length / num];
				int num2 = 0;
				if (0 < array2.Length)
				{
					do
					{
						array2[num2] = (sbyte)this.c[num2];
						num2++;
					}
					while (num2 < array2.Length);
				}
				return array2;
			}
			return null;
		}

		/// <summary>Sets the tag data to the specified array of signed bytes. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="value">The data to set.</param>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterTagMetadata" /></example>
		// Token: 0x06000690 RID: 1680 RVA: 0x00015E60 File Offset: 0x00015260
		[CLSCompliant(false)]
		public void FromSByte(sbyte[] value)
		{
			RasterTagMetadataDataType rasterTagMetadataDataType = this.b;
			if (rasterTagMetadataDataType != RasterTagMetadataDataType.SByte)
			{
				throw new ArgumentException("Invalid data type", "dataType");
			}
			if (value != null)
			{
				this.c = new byte[value.Length];
				int num = 0;
				if (0 < value.Length)
				{
					do
					{
						this.c[num] = (byte)value[num];
						num++;
					}
					while (num < value.Length);
				}
			}
			else
			{
				this.c = null;
			}
		}

		/// <summary>Converts the tag data to a string. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <returns>The comment data converted to a string.</returns>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.WriteTag(System.IO.Stream,System.Int32,Leadtools.RasterTagMetadata)" />.</example>
		// Token: 0x06000691 RID: 1681 RVA: 0x00015EC0 File Offset: 0x000152C0
		public string ToAscii()
		{
			RasterTagMetadataDataType rasterTagMetadataDataType = this.b;
			if (rasterTagMetadataDataType != RasterTagMetadataDataType.Ascii)
			{
				throw new ArgumentException("Invalid data type", "dataType");
			}
			byte[] array = this.c;
			if (array != null && array.Length > 0)
			{
				string text = (Encoding.ASCII as ASCIIEncoding).GetString(this.c);
				int num = text.IndexOf('\0', 0, text.Length);
				if (num != -1)
				{
					text = text.Remove(num, 1);
				}
				return text;
			}
			return string.Empty;
		}

		/// <summary>Sets the tag data to the specified string. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="value">The data to set.</param>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.WriteTag(System.IO.Stream,System.Int32,Leadtools.RasterTagMetadata)" />.</example>
		// Token: 0x06000692 RID: 1682 RVA: 0x00015F34 File Offset: 0x00015334
		public void FromAscii(string value)
		{
			RasterTagMetadataDataType rasterTagMetadataDataType = this.b;
			if (rasterTagMetadataDataType != RasterTagMetadataDataType.Ascii)
			{
				throw new ArgumentException("Invalid data type", "dataType");
			}
			if (value != null)
			{
				ASCIIEncoding asciiencoding = Encoding.ASCII as ASCIIEncoding;
				this.c = asciiencoding.GetBytes(value);
			}
			else
			{
				this.c = null;
			}
		}

		/// <summary>Converts the tag data to an array of unsigned integer values. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <returns>The tag data converted to an array of unsigned integer values.</returns>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterTagMetadata" /></example>
		// Token: 0x06000693 RID: 1683 RVA: 0x00015F88 File Offset: 0x00015388
		[CLSCompliant(false)]
		public ushort[] ToUInt16()
		{
			RasterTagMetadataDataType rasterTagMetadataDataType = this.b;
			RasterTagMetadataDataType rasterTagMetadataDataType2 = rasterTagMetadataDataType;
			if (rasterTagMetadataDataType2 != RasterTagMetadataDataType.UInt16)
			{
				throw new ArgumentException("Invalid data type", "dataType");
			}
			byte[] array = this.c;
			if (array != null)
			{
				int num;
				switch (rasterTagMetadataDataType)
				{
				case RasterTagMetadataDataType.Byte:
				case RasterTagMetadataDataType.Ascii:
				case RasterTagMetadataDataType.SByte:
				case RasterTagMetadataDataType.Undefined:
					num = 1;
					break;
				case RasterTagMetadataDataType.UInt16:
				case RasterTagMetadataDataType.Int16:
					num = 2;
					break;
				case RasterTagMetadataDataType.UInt32:
				case RasterTagMetadataDataType.Int32:
				case RasterTagMetadataDataType.Single:
					num = 4;
					break;
				case RasterTagMetadataDataType.URational:
				case RasterTagMetadataDataType.Rational:
				case RasterTagMetadataDataType.Double:
					num = 8;
					break;
				default:
					num = 0;
					break;
				}
				ushort[] array2 = new ushort[array.Length / num];
				int num2 = 0;
				if (0 < array2.Length)
				{
					int num3 = 0;
					do
					{
						array2[num2] = BitConverter.ToUInt16(this.c, num3);
						num2++;
						num3 += num;
					}
					while (num2 < array2.Length);
				}
				return array2;
			}
			return null;
		}

		/// <summary>Sets the tag data to the specified unsigned integer values. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="value">The data to set.</param>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterTagMetadata" /></example>
		// Token: 0x06000694 RID: 1684 RVA: 0x00016048 File Offset: 0x00015448
		[CLSCompliant(false)]
		public void FromUInt16(ushort[] value)
		{
			RasterTagMetadataDataType rasterTagMetadataDataType = this.b;
			RasterTagMetadataDataType rasterTagMetadataDataType2 = rasterTagMetadataDataType;
			if (rasterTagMetadataDataType2 != RasterTagMetadataDataType.UInt16)
			{
				throw new ArgumentException("Invalid data type", "dataType");
			}
			if (value != null)
			{
				int num;
				switch (rasterTagMetadataDataType)
				{
				case RasterTagMetadataDataType.Byte:
				case RasterTagMetadataDataType.Ascii:
				case RasterTagMetadataDataType.SByte:
				case RasterTagMetadataDataType.Undefined:
					num = 1;
					break;
				case RasterTagMetadataDataType.UInt16:
				case RasterTagMetadataDataType.Int16:
					num = 2;
					break;
				case RasterTagMetadataDataType.UInt32:
				case RasterTagMetadataDataType.Int32:
				case RasterTagMetadataDataType.Single:
					num = 4;
					break;
				case RasterTagMetadataDataType.URational:
				case RasterTagMetadataDataType.Rational:
				case RasterTagMetadataDataType.Double:
					num = 8;
					break;
				default:
					num = 0;
					break;
				}
				this.c = new byte[value.Length * num];
				int num2 = 0;
				if (0 < value.Length)
				{
					int num3 = 0;
					do
					{
						byte[] bytes = BitConverter.GetBytes(value[num2]);
						Array.Copy(bytes, 0, this.c, num3, bytes.Length);
						num2++;
						num3 += num;
					}
					while (num2 < value.Length);
				}
			}
			else
			{
				this.c = null;
			}
		}

		/// <summary>Converts the tag data to an array of integer values. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <returns>The tag data converted to an array of integer values.</returns>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterTagMetadata" /></example>
		// Token: 0x06000695 RID: 1685 RVA: 0x00016114 File Offset: 0x00015514
		public short[] ToInt16()
		{
			this.a(new RasterTagMetadataDataType[]
			{
				RasterTagMetadataDataType.Int16,
				RasterTagMetadataDataType.UInt16
			});
			byte[] array = this.c;
			if (array != null)
			{
				int num;
				switch (this.b)
				{
				case RasterTagMetadataDataType.Byte:
				case RasterTagMetadataDataType.Ascii:
				case RasterTagMetadataDataType.SByte:
				case RasterTagMetadataDataType.Undefined:
					num = 1;
					break;
				case RasterTagMetadataDataType.UInt16:
				case RasterTagMetadataDataType.Int16:
					num = 2;
					break;
				case RasterTagMetadataDataType.UInt32:
				case RasterTagMetadataDataType.Int32:
				case RasterTagMetadataDataType.Single:
					num = 4;
					break;
				case RasterTagMetadataDataType.URational:
				case RasterTagMetadataDataType.Rational:
				case RasterTagMetadataDataType.Double:
					num = 8;
					break;
				default:
					num = 0;
					break;
				}
				short[] array2 = new short[array.Length / num];
				int num2 = 0;
				if (0 < array2.Length)
				{
					int num3 = 0;
					do
					{
						array2[num2] = BitConverter.ToInt16(this.c, num3);
						num2++;
						num3 += num;
					}
					while (num2 < array2.Length);
				}
				return array2;
			}
			return null;
		}

		/// <summary>Sets the tag data to the specified integer values. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="value">The data to set.</param>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterTagMetadata" /></example>
		// Token: 0x06000696 RID: 1686 RVA: 0x000161D0 File Offset: 0x000155D0
		public void FromInt16(short[] value)
		{
			RasterTagMetadataDataType rasterTagMetadataDataType = this.b;
			RasterTagMetadataDataType rasterTagMetadataDataType2 = rasterTagMetadataDataType;
			if (rasterTagMetadataDataType2 != RasterTagMetadataDataType.Int16)
			{
				throw new ArgumentException("Invalid data type", "dataType");
			}
			if (value != null)
			{
				int num;
				switch (rasterTagMetadataDataType)
				{
				case RasterTagMetadataDataType.Byte:
				case RasterTagMetadataDataType.Ascii:
				case RasterTagMetadataDataType.SByte:
				case RasterTagMetadataDataType.Undefined:
					num = 1;
					break;
				case RasterTagMetadataDataType.UInt16:
				case RasterTagMetadataDataType.Int16:
					num = 2;
					break;
				case RasterTagMetadataDataType.UInt32:
				case RasterTagMetadataDataType.Int32:
				case RasterTagMetadataDataType.Single:
					num = 4;
					break;
				case RasterTagMetadataDataType.URational:
				case RasterTagMetadataDataType.Rational:
				case RasterTagMetadataDataType.Double:
					num = 8;
					break;
				default:
					num = 0;
					break;
				}
				this.c = new byte[value.Length * num];
				int num2 = 0;
				if (0 < value.Length)
				{
					int num3 = 0;
					do
					{
						byte[] bytes = BitConverter.GetBytes(value[num2]);
						Array.Copy(bytes, 0, this.c, num3, bytes.Length);
						num2++;
						num3 += num;
					}
					while (num2 < value.Length);
				}
			}
			else
			{
				this.c = null;
			}
		}

		/// <summary>Converts the tag data to an array of unsigned integer values. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <returns>The tag data converted to an array of unsigned integer values.</returns>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterTagMetadata" /></example>
		// Token: 0x06000697 RID: 1687 RVA: 0x0001629C File Offset: 0x0001569C
		[CLSCompliant(false)]
		public uint[] ToUInt32()
		{
			RasterTagMetadataDataType rasterTagMetadataDataType = this.b;
			RasterTagMetadataDataType rasterTagMetadataDataType2 = rasterTagMetadataDataType;
			if (rasterTagMetadataDataType2 != RasterTagMetadataDataType.UInt32)
			{
				throw new ArgumentException("Invalid data type", "dataType");
			}
			byte[] array = this.c;
			if (array != null)
			{
				int num;
				switch (rasterTagMetadataDataType)
				{
				case RasterTagMetadataDataType.Byte:
				case RasterTagMetadataDataType.Ascii:
				case RasterTagMetadataDataType.SByte:
				case RasterTagMetadataDataType.Undefined:
					num = 1;
					break;
				case RasterTagMetadataDataType.UInt16:
				case RasterTagMetadataDataType.Int16:
					num = 2;
					break;
				case RasterTagMetadataDataType.UInt32:
				case RasterTagMetadataDataType.Int32:
				case RasterTagMetadataDataType.Single:
					num = 4;
					break;
				case RasterTagMetadataDataType.URational:
				case RasterTagMetadataDataType.Rational:
				case RasterTagMetadataDataType.Double:
					num = 8;
					break;
				default:
					num = 0;
					break;
				}
				uint[] array2 = new uint[array.Length / num];
				int num2 = 0;
				if (0 < array2.Length)
				{
					int num3 = 0;
					do
					{
						array2[num2] = BitConverter.ToUInt32(this.c, num3);
						num2++;
						num3 += num;
					}
					while (num2 < array2.Length);
				}
				return array2;
			}
			return null;
		}

		/// <summary>Sets the tag data to the specified unsigned integer values. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="value">The data to set.</param>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterTagMetadata" /></example>
		// Token: 0x06000698 RID: 1688 RVA: 0x0001635C File Offset: 0x0001575C
		[CLSCompliant(false)]
		public void FromUInt32(uint[] value)
		{
			RasterTagMetadataDataType rasterTagMetadataDataType = this.b;
			RasterTagMetadataDataType rasterTagMetadataDataType2 = rasterTagMetadataDataType;
			if (rasterTagMetadataDataType2 != RasterTagMetadataDataType.UInt32)
			{
				throw new ArgumentException("Invalid data type", "dataType");
			}
			if (value != null)
			{
				int num;
				switch (rasterTagMetadataDataType)
				{
				case RasterTagMetadataDataType.Byte:
				case RasterTagMetadataDataType.Ascii:
				case RasterTagMetadataDataType.SByte:
				case RasterTagMetadataDataType.Undefined:
					num = 1;
					break;
				case RasterTagMetadataDataType.UInt16:
				case RasterTagMetadataDataType.Int16:
					num = 2;
					break;
				case RasterTagMetadataDataType.UInt32:
				case RasterTagMetadataDataType.Int32:
				case RasterTagMetadataDataType.Single:
					num = 4;
					break;
				case RasterTagMetadataDataType.URational:
				case RasterTagMetadataDataType.Rational:
				case RasterTagMetadataDataType.Double:
					num = 8;
					break;
				default:
					num = 0;
					break;
				}
				this.c = new byte[value.Length * num];
				int num2 = 0;
				if (0 < value.Length)
				{
					int num3 = 0;
					do
					{
						byte[] bytes = BitConverter.GetBytes(value[num2]);
						Array.Copy(bytes, 0, this.c, num3, bytes.Length);
						num2++;
						num3 += num;
					}
					while (num2 < value.Length);
				}
			}
			else
			{
				this.c = null;
			}
		}

		/// <summary>Converts the tag data to an array of integer values. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <returns>The tag data converted to an array of integer values.</returns>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.StartDecompress(Leadtools.Codecs.CodecsStartDecompressOptions)" />.</example>
		// Token: 0x06000699 RID: 1689 RVA: 0x00016428 File Offset: 0x00015828
		public int[] ToInt32()
		{
			this.a(new RasterTagMetadataDataType[]
			{
				RasterTagMetadataDataType.Int32,
				RasterTagMetadataDataType.UInt32
			});
			byte[] array = this.c;
			if (array != null)
			{
				int num;
				switch (this.b)
				{
				case RasterTagMetadataDataType.Byte:
				case RasterTagMetadataDataType.Ascii:
				case RasterTagMetadataDataType.SByte:
				case RasterTagMetadataDataType.Undefined:
					num = 1;
					break;
				case RasterTagMetadataDataType.UInt16:
				case RasterTagMetadataDataType.Int16:
					num = 2;
					break;
				case RasterTagMetadataDataType.UInt32:
				case RasterTagMetadataDataType.Int32:
				case RasterTagMetadataDataType.Single:
					num = 4;
					break;
				case RasterTagMetadataDataType.URational:
				case RasterTagMetadataDataType.Rational:
				case RasterTagMetadataDataType.Double:
					num = 8;
					break;
				default:
					num = 0;
					break;
				}
				int[] array2 = new int[array.Length / num];
				int num2 = 0;
				if (0 < array2.Length)
				{
					int num3 = 0;
					do
					{
						array2[num2] = BitConverter.ToInt32(this.c, num3);
						num2++;
						num3 += num;
					}
					while (num2 < array2.Length);
				}
				return array2;
			}
			return null;
		}

		/// <summary>Sets the tag data to the specified unsigned integer values. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="value">The data to set.</param>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterTagMetadata" /></example>
		// Token: 0x0600069A RID: 1690 RVA: 0x000164E4 File Offset: 0x000158E4
		public void FromInt32(int[] value)
		{
			RasterTagMetadataDataType rasterTagMetadataDataType = this.b;
			RasterTagMetadataDataType rasterTagMetadataDataType2 = rasterTagMetadataDataType;
			if (rasterTagMetadataDataType2 != RasterTagMetadataDataType.Int32)
			{
				throw new ArgumentException("Invalid data type", "dataType");
			}
			if (value != null)
			{
				int num;
				switch (rasterTagMetadataDataType)
				{
				case RasterTagMetadataDataType.Byte:
				case RasterTagMetadataDataType.Ascii:
				case RasterTagMetadataDataType.SByte:
				case RasterTagMetadataDataType.Undefined:
					num = 1;
					break;
				case RasterTagMetadataDataType.UInt16:
				case RasterTagMetadataDataType.Int16:
					num = 2;
					break;
				case RasterTagMetadataDataType.UInt32:
				case RasterTagMetadataDataType.Int32:
				case RasterTagMetadataDataType.Single:
					num = 4;
					break;
				case RasterTagMetadataDataType.URational:
				case RasterTagMetadataDataType.Rational:
				case RasterTagMetadataDataType.Double:
					num = 8;
					break;
				default:
					num = 0;
					break;
				}
				this.c = new byte[value.Length * num];
				int num2 = 0;
				if (0 < value.Length)
				{
					int num3 = 0;
					do
					{
						byte[] bytes = BitConverter.GetBytes(value[num2]);
						Array.Copy(bytes, 0, this.c, num3, bytes.Length);
						num2++;
						num3 += num;
					}
					while (num2 < value.Length);
				}
			}
			else
			{
				this.c = null;
			}
		}

		/// <summary>Converts the tag data to an array of <see cref="T:Leadtools.RasterMetadataURational" /> values. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <returns>The tag data converted to an array of <see cref="T:Leadtools.RasterMetadataURational" /> values.</returns>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterTagMetadata" /></example>
		// Token: 0x0600069B RID: 1691 RVA: 0x000165B0 File Offset: 0x000159B0
		public RasterMetadataURational[] ToURational()
		{
			RasterTagMetadataDataType rasterTagMetadataDataType = this.b;
			RasterTagMetadataDataType rasterTagMetadataDataType2 = rasterTagMetadataDataType;
			if (rasterTagMetadataDataType2 != RasterTagMetadataDataType.URational)
			{
				throw new ArgumentException("Invalid data type", "dataType");
			}
			byte[] array = this.c;
			if (array != null)
			{
				int num;
				switch (rasterTagMetadataDataType)
				{
				case RasterTagMetadataDataType.Byte:
				case RasterTagMetadataDataType.Ascii:
				case RasterTagMetadataDataType.SByte:
				case RasterTagMetadataDataType.Undefined:
					num = 1;
					break;
				case RasterTagMetadataDataType.UInt16:
				case RasterTagMetadataDataType.Int16:
					num = 2;
					break;
				case RasterTagMetadataDataType.UInt32:
				case RasterTagMetadataDataType.Int32:
				case RasterTagMetadataDataType.Single:
					num = 4;
					break;
				case RasterTagMetadataDataType.URational:
				case RasterTagMetadataDataType.Rational:
				case RasterTagMetadataDataType.Double:
					num = 8;
					break;
				default:
					num = 0;
					break;
				}
				RasterMetadataURational[] array2 = new RasterMetadataURational[array.Length / num];
				int num2 = 0;
				if (0 < array2.Length)
				{
					int num3 = num / 2;
					int num4 = 0;
					do
					{
						RasterMetadataURational rasterMetadataURational = new RasterMetadataURational(BitConverter.ToUInt32(this.c, num4), BitConverter.ToUInt32(this.c, num4 + num3));
						array2[num2] = rasterMetadataURational;
						num2++;
						num4 += num;
					}
					while (num2 < array2.Length);
				}
				return array2;
			}
			return null;
		}

		/// <summary>Sets the tag data to the specified <see cref="T:Leadtools.RasterMetadataURational" /> values. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="value">The data to set.</param>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterTagMetadata" /></example>
		// Token: 0x0600069C RID: 1692 RVA: 0x00016698 File Offset: 0x00015A98
		public void FromURational(RasterMetadataURational[] value)
		{
			RasterTagMetadataDataType rasterTagMetadataDataType = this.b;
			RasterTagMetadataDataType rasterTagMetadataDataType2 = rasterTagMetadataDataType;
			if (rasterTagMetadataDataType2 != RasterTagMetadataDataType.URational)
			{
				throw new ArgumentException("Invalid data type", "dataType");
			}
			if (value != null)
			{
				int num;
				switch (rasterTagMetadataDataType)
				{
				case RasterTagMetadataDataType.Byte:
				case RasterTagMetadataDataType.Ascii:
				case RasterTagMetadataDataType.SByte:
				case RasterTagMetadataDataType.Undefined:
					num = 1;
					break;
				case RasterTagMetadataDataType.UInt16:
				case RasterTagMetadataDataType.Int16:
					num = 2;
					break;
				case RasterTagMetadataDataType.UInt32:
				case RasterTagMetadataDataType.Int32:
				case RasterTagMetadataDataType.Single:
					num = 4;
					break;
				case RasterTagMetadataDataType.URational:
				case RasterTagMetadataDataType.Rational:
				case RasterTagMetadataDataType.Double:
					num = 8;
					break;
				default:
					num = 0;
					break;
				}
				this.c = new byte[value.Length * num];
				int num2 = 0;
				if (0 < value.Length)
				{
					int num3 = num / 2;
					int num4 = 0;
					do
					{
						byte[] bytes = BitConverter.GetBytes(value[num2].Numerator);
						Array.Copy(bytes, 0, this.c, num4, bytes.Length);
						byte[] bytes2 = BitConverter.GetBytes(value[num2].Denominator);
						Array.Copy(bytes2, 0, this.c, num4 + num3, bytes2.Length);
						num2++;
						num4 += num;
					}
					while (num2 < value.Length);
				}
			}
			else
			{
				this.c = null;
			}
		}

		/// <summary>Converts the tag data to an array of <see cref="T:Leadtools.RasterMetadataRational" /> values. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <returns>The tag data converted to an array of <see cref="T:Leadtools.RasterMetadataRational" /> values.</returns>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterTagMetadata" /></example>
		// Token: 0x0600069D RID: 1693 RVA: 0x0001679C File Offset: 0x00015B9C
		public RasterMetadataRational[] ToRational()
		{
			RasterTagMetadataDataType rasterTagMetadataDataType = this.b;
			RasterTagMetadataDataType rasterTagMetadataDataType2 = rasterTagMetadataDataType;
			if (rasterTagMetadataDataType2 != RasterTagMetadataDataType.Rational)
			{
				throw new ArgumentException("Invalid data type", "dataType");
			}
			byte[] array = this.c;
			if (array != null)
			{
				int num;
				switch (rasterTagMetadataDataType)
				{
				case RasterTagMetadataDataType.Byte:
				case RasterTagMetadataDataType.Ascii:
				case RasterTagMetadataDataType.SByte:
				case RasterTagMetadataDataType.Undefined:
					num = 1;
					break;
				case RasterTagMetadataDataType.UInt16:
				case RasterTagMetadataDataType.Int16:
					num = 2;
					break;
				case RasterTagMetadataDataType.UInt32:
				case RasterTagMetadataDataType.Int32:
				case RasterTagMetadataDataType.Single:
					num = 4;
					break;
				case RasterTagMetadataDataType.URational:
				case RasterTagMetadataDataType.Rational:
				case RasterTagMetadataDataType.Double:
					num = 8;
					break;
				default:
					num = 0;
					break;
				}
				RasterMetadataRational[] array2 = new RasterMetadataRational[array.Length / num];
				int num2 = 0;
				if (0 < array2.Length)
				{
					int num3 = num / 2;
					int num4 = 0;
					do
					{
						RasterMetadataRational rasterMetadataRational = new RasterMetadataRational(BitConverter.ToInt32(this.c, num4), BitConverter.ToInt32(this.c, num4 + num3));
						array2[num2] = rasterMetadataRational;
						num2++;
						num4 += num;
					}
					while (num2 < array2.Length);
				}
				return array2;
			}
			return null;
		}

		/// <summary>Sets the tag data to the specified <see cref="T:Leadtools.RasterMetadataRational" /> values. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="value">The data to set.</param>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterTagMetadata" /></example>
		// Token: 0x0600069E RID: 1694 RVA: 0x00016884 File Offset: 0x00015C84
		public void FromRational(RasterMetadataRational[] value)
		{
			RasterTagMetadataDataType rasterTagMetadataDataType = this.b;
			RasterTagMetadataDataType rasterTagMetadataDataType2 = rasterTagMetadataDataType;
			if (rasterTagMetadataDataType2 != RasterTagMetadataDataType.Rational)
			{
				throw new ArgumentException("Invalid data type", "dataType");
			}
			if (value != null)
			{
				int num;
				switch (rasterTagMetadataDataType)
				{
				case RasterTagMetadataDataType.Byte:
				case RasterTagMetadataDataType.Ascii:
				case RasterTagMetadataDataType.SByte:
				case RasterTagMetadataDataType.Undefined:
					num = 1;
					break;
				case RasterTagMetadataDataType.UInt16:
				case RasterTagMetadataDataType.Int16:
					num = 2;
					break;
				case RasterTagMetadataDataType.UInt32:
				case RasterTagMetadataDataType.Int32:
				case RasterTagMetadataDataType.Single:
					num = 4;
					break;
				case RasterTagMetadataDataType.URational:
				case RasterTagMetadataDataType.Rational:
				case RasterTagMetadataDataType.Double:
					num = 8;
					break;
				default:
					num = 0;
					break;
				}
				this.c = new byte[value.Length * num];
				int num2 = 0;
				if (0 < value.Length)
				{
					int num3 = num / 2;
					int num4 = 0;
					do
					{
						byte[] bytes = BitConverter.GetBytes(value[num2].Numerator);
						Array.Copy(bytes, 0, this.c, num4, bytes.Length);
						byte[] bytes2 = BitConverter.GetBytes(value[num2].Denominator);
						Array.Copy(bytes2, 0, this.c, num4 + num3, bytes2.Length);
						num2++;
						num4 += num;
					}
					while (num2 < value.Length);
				}
			}
			else
			{
				this.c = null;
			}
		}

		/// <summary>Converts the tag data to an array of single precision values. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <returns>The tag data converted to an array of single precision values.</returns>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterTagMetadata" /></example>
		// Token: 0x0600069F RID: 1695 RVA: 0x00016988 File Offset: 0x00015D88
		public float[] ToSingle()
		{
			RasterTagMetadataDataType rasterTagMetadataDataType = this.b;
			RasterTagMetadataDataType rasterTagMetadataDataType2 = rasterTagMetadataDataType;
			if (rasterTagMetadataDataType2 != RasterTagMetadataDataType.Single)
			{
				throw new ArgumentException("Invalid data type", "dataType");
			}
			byte[] array = this.c;
			if (array != null)
			{
				int num;
				switch (rasterTagMetadataDataType)
				{
				case RasterTagMetadataDataType.Byte:
				case RasterTagMetadataDataType.Ascii:
				case RasterTagMetadataDataType.SByte:
				case RasterTagMetadataDataType.Undefined:
					num = 1;
					break;
				case RasterTagMetadataDataType.UInt16:
				case RasterTagMetadataDataType.Int16:
					num = 2;
					break;
				case RasterTagMetadataDataType.UInt32:
				case RasterTagMetadataDataType.Int32:
				case RasterTagMetadataDataType.Single:
					num = 4;
					break;
				case RasterTagMetadataDataType.URational:
				case RasterTagMetadataDataType.Rational:
				case RasterTagMetadataDataType.Double:
					num = 8;
					break;
				default:
					num = 0;
					break;
				}
				float[] array2 = new float[array.Length / num];
				int num2 = 0;
				if (0 < array2.Length)
				{
					int num3 = 0;
					do
					{
						array2[num2] = BitConverter.ToSingle(this.c, num3);
						num2++;
						num3 += num;
					}
					while (num2 < array2.Length);
				}
				return array2;
			}
			return null;
		}

		/// <summary>Sets the tag data to the specified single precision values. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="value">The data to set.</param>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterTagMetadata" /></example>
		// Token: 0x060006A0 RID: 1696 RVA: 0x00016A4C File Offset: 0x00015E4C
		public void FromSingle(float[] value)
		{
			RasterTagMetadataDataType rasterTagMetadataDataType = this.b;
			RasterTagMetadataDataType rasterTagMetadataDataType2 = rasterTagMetadataDataType;
			if (rasterTagMetadataDataType2 != RasterTagMetadataDataType.Single)
			{
				throw new ArgumentException("Invalid data type", "dataType");
			}
			if (value != null)
			{
				int num;
				switch (rasterTagMetadataDataType)
				{
				case RasterTagMetadataDataType.Byte:
				case RasterTagMetadataDataType.Ascii:
				case RasterTagMetadataDataType.SByte:
				case RasterTagMetadataDataType.Undefined:
					num = 1;
					break;
				case RasterTagMetadataDataType.UInt16:
				case RasterTagMetadataDataType.Int16:
					num = 2;
					break;
				case RasterTagMetadataDataType.UInt32:
				case RasterTagMetadataDataType.Int32:
				case RasterTagMetadataDataType.Single:
					num = 4;
					break;
				case RasterTagMetadataDataType.URational:
				case RasterTagMetadataDataType.Rational:
				case RasterTagMetadataDataType.Double:
					num = 8;
					break;
				default:
					num = 0;
					break;
				}
				this.c = new byte[value.Length * num];
				int num2 = 0;
				if (0 < value.Length)
				{
					int num3 = 0;
					do
					{
						byte[] bytes = BitConverter.GetBytes(value[num2]);
						Array.Copy(bytes, 0, this.c, num3, bytes.Length);
						num2++;
						num3 += num;
					}
					while (num2 < value.Length);
				}
			}
			else
			{
				this.c = null;
			}
		}

		/// <summary>Converts the tag data to an array of double precision values. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <returns>The tag data converted to an array of double precision values.</returns>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterTagMetadata" /></example>
		// Token: 0x060006A1 RID: 1697 RVA: 0x00016B18 File Offset: 0x00015F18
		public double[] ToDouble()
		{
			RasterTagMetadataDataType rasterTagMetadataDataType = this.b;
			RasterTagMetadataDataType rasterTagMetadataDataType2 = rasterTagMetadataDataType;
			if (rasterTagMetadataDataType2 != RasterTagMetadataDataType.Double)
			{
				throw new ArgumentException("Invalid data type", "dataType");
			}
			byte[] array = this.c;
			if (array != null)
			{
				int num;
				switch (rasterTagMetadataDataType)
				{
				case RasterTagMetadataDataType.Byte:
				case RasterTagMetadataDataType.Ascii:
				case RasterTagMetadataDataType.SByte:
				case RasterTagMetadataDataType.Undefined:
					num = 1;
					break;
				case RasterTagMetadataDataType.UInt16:
				case RasterTagMetadataDataType.Int16:
					num = 2;
					break;
				case RasterTagMetadataDataType.UInt32:
				case RasterTagMetadataDataType.Int32:
				case RasterTagMetadataDataType.Single:
					num = 4;
					break;
				case RasterTagMetadataDataType.URational:
				case RasterTagMetadataDataType.Rational:
				case RasterTagMetadataDataType.Double:
					num = 8;
					break;
				default:
					num = 0;
					break;
				}
				double[] array2 = new double[array.Length / num];
				int num2 = 0;
				if (0 < array2.Length)
				{
					int num3 = 0;
					do
					{
						array2[num2] = BitConverter.ToDouble(this.c, num3);
						num2++;
						num3 += num;
					}
					while (num2 < array2.Length);
				}
				return array2;
			}
			return null;
		}

		/// <summary>Sets the tag data to the specified double precision values. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="value">The data to set.</param>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterTagMetadata" /></example>
		// Token: 0x060006A2 RID: 1698 RVA: 0x00016BDC File Offset: 0x00015FDC
		public void FromDouble(double[] value)
		{
			RasterTagMetadataDataType rasterTagMetadataDataType = this.b;
			RasterTagMetadataDataType rasterTagMetadataDataType2 = rasterTagMetadataDataType;
			if (rasterTagMetadataDataType2 != RasterTagMetadataDataType.Double)
			{
				throw new ArgumentException("Invalid data type", "dataType");
			}
			if (value != null)
			{
				int num;
				switch (rasterTagMetadataDataType)
				{
				case RasterTagMetadataDataType.Byte:
				case RasterTagMetadataDataType.Ascii:
				case RasterTagMetadataDataType.SByte:
				case RasterTagMetadataDataType.Undefined:
					num = 1;
					break;
				case RasterTagMetadataDataType.UInt16:
				case RasterTagMetadataDataType.Int16:
					num = 2;
					break;
				case RasterTagMetadataDataType.UInt32:
				case RasterTagMetadataDataType.Int32:
				case RasterTagMetadataDataType.Single:
					num = 4;
					break;
				case RasterTagMetadataDataType.URational:
				case RasterTagMetadataDataType.Rational:
				case RasterTagMetadataDataType.Double:
					num = 8;
					break;
				default:
					num = 0;
					break;
				}
				this.c = new byte[value.Length * num];
				int num2 = 0;
				if (0 < value.Length)
				{
					int num3 = 0;
					do
					{
						byte[] bytes = BitConverter.GetBytes(value[num2]);
						Array.Copy(bytes, 0, this.c, num3, bytes.Length);
						num2++;
						num3 += num;
					}
					while (num2 < value.Length);
				}
			}
			else
			{
				this.c = null;
			}
		}

		// Token: 0x040007E7 RID: 2023
		private int a;

		// Token: 0x040007E8 RID: 2024
		private RasterTagMetadataDataType b;

		// Token: 0x040007E9 RID: 2025
		private byte[] c;

		/// <summary>Constant which represents the Copyright tag. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <noremarks />
		/// <noexample />
		// Token: 0x040007EA RID: 2026
		public static readonly int Copyright = 33432;

		/// <summary>Constant which represents the General Exif tag. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <noremarks />
		/// <noexample />
		// Token: 0x040007EB RID: 2027
		public static readonly int GeneralExif = 34665;

		/// <summary>Constant which represents the Exif Gps tag. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <noremarks />
		/// <noexample />
		// Token: 0x040007EC RID: 2028
		public static readonly int ExifGps = 34853;

		/// <summary>Constant which represents the Annotation tag. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <noremarks />
		/// <noexample />
		// Token: 0x040007ED RID: 2029
		public static readonly int AnnotationTiff = 32932;
	}
}
