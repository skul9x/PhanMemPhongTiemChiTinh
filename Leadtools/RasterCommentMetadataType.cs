using System;

namespace Leadtools
{
	/// <summary>List of available metadata comments. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <keywords>Exif file comments|Exif files|TIFF files|JPEG files|GPS|DICOM</keywords>
	/// <remarks>
	///   <para>When reading or updating Exif comments, you must specify the comment type. Comment fields are constrained by their Exif data type.</para>
	///   <para>
	///       All Exif files (TIFF and JPG) can contain the designated TIFF comments. Each TIFF comment field can contain a character string. The maximum field size is 32K, except for the date-time field, which is always 20.</para>
	///   <para>
	///     <strong>NOTE:</strong> Please refer to the EXIF specification for all possible values for EXIF comments.</para>
	///   <para>For more information, refer to <see cref="T:L.Topics.GIFFileComments">GIF File Comments</see>.</para>
	///   <para>For more information, refer to <see cref="T:L.Topics.PNGFileComments">PNG File Comments</see>.</para>
	///   <para>For more information, refer to <see cref="T:L.Topics.TIFFFileComments">TIFF File Comments</see>.</para>
	/// </remarks>
	/// <noexample />
	// Token: 0x02000270 RID: 624
	public enum RasterCommentMetadataType
	{
		/// <summary>
		///       The last IPTC comment.
		///       </summary>
		// Token: 0x040009AD RID: 2477
		IptcLast = 226,
		/// <summary>
		///       2:135, Language identifier. Non repeatable. Length = 2..3.
		///       </summary>
		// Token: 0x040009AE RID: 2478
		IptcLanguageIdentifier = 226,
		/// <summary>
		///       2:122, Writer/Editor. Repeatable. Length = 1..32.
		///       </summary>
		// Token: 0x040009AF RID: 2479
		IptcAuthor = 225,
		/// <summary>
		///       2:120, Caption/Abstract. Non repeatable. Length = 1..2000.
		///       </summary>
		// Token: 0x040009B0 RID: 2480
		IptcCaption = 224,
		/// <summary>
		///       2:118, Contact. Repeatable. Length = 1..128.
		///       </summary>
		// Token: 0x040009B1 RID: 2481
		IptcContact = 223,
		/// <summary>
		///       2:116, Copyright Notice. Non repeatable. Length = 1..128.
		///       </summary>
		// Token: 0x040009B2 RID: 2482
		IptcCopyright = 222,
		/// <summary>
		///       2:115, Source. Non repeatable. Length = 1..32.
		///       </summary>
		// Token: 0x040009B3 RID: 2483
		IptcSource = 221,
		/// <summary>
		///       2:110, Credit. Non repeatable. Length = 1..32.
		///       </summary>
		// Token: 0x040009B4 RID: 2484
		IptcCredit = 220,
		/// <summary>
		///       2:105, Headline. Non repeatable. Length = 1..256.                      
		///       </summary>
		// Token: 0x040009B5 RID: 2485
		IptcHeadline = 219,
		/// <summary>
		///       2:103, Original transmission reference. Non repeatable. Length = 1..32.
		///       </summary>
		// Token: 0x040009B6 RID: 2486
		IptcOriginalTransmissionReference = 218,
		/// <summary>
		///       2:101, Country/Primary location name. Non repeatable. Length = 1..64.
		///       </summary>
		// Token: 0x040009B7 RID: 2487
		IptcPrimaryLocationName = 217,
		/// <summary>
		///       2:100, Country/Primary location code. Non repeatable. Length = 3..3.
		///       </summary>
		// Token: 0x040009B8 RID: 2488
		IptcPrimaryLocationCode = 216,
		/// <summary>
		///       2:95, Province/State. Non repeatable. Length = 1..32.
		///       </summary>
		// Token: 0x040009B9 RID: 2489
		IptcProvinceState = 215,
		/// <summary>
		///       2:92, Sub-location. Non repeatable. Length = 1..32.
		///       </summary>
		// Token: 0x040009BA RID: 2490
		IptcSubLocation = 214,
		/// <summary>
		///       2:90, City Non repeatable. Length = 1..32.
		///       </summary>
		// Token: 0x040009BB RID: 2491
		IptcCity = 213,
		/// <summary>
		///       2:85, By-line title. Repeatable. Length = 1..32.
		///       </summary>
		// Token: 0x040009BC RID: 2492
		IptcBylineTitle = 212,
		/// <summary>
		///       2:80, By-line. Repeatable. Length = 1..32.
		///       </summary>
		// Token: 0x040009BD RID: 2493
		IptcByline = 211,
		/// <summary>
		///       2:75, Object cycle. Non repeatable. Length = 1..1.
		///       </summary>
		// Token: 0x040009BE RID: 2494
		IptcObjectCycle = 210,
		/// <summary>
		///       2:70, Program version. Non repeatable. Length = 1..10.
		///       </summary>
		// Token: 0x040009BF RID: 2495
		IptcProgramVersion = 209,
		/// <summary>
		///       2:65, Originating program. Non repeatable. Length = 1..32.
		///       </summary>
		// Token: 0x040009C0 RID: 2496
		IptcOriginatingProgram = 208,
		/// <summary>
		///       2:63, Digital creation time. Non repeatable. Length = 11..11.
		///       </summary>
		// Token: 0x040009C1 RID: 2497
		IptcDigitalCreationTime = 207,
		/// <summary>
		///       2:62, Digital creation date. Non repeatable. Length = 8..8.
		///       </summary>
		// Token: 0x040009C2 RID: 2498
		IptcDigitalCreationDate = 206,
		/// <summary>
		///       2:60, Time created. Non repeatable. Length = 11..11.
		///       </summary>
		// Token: 0x040009C3 RID: 2499
		IptcTimeCreated = 205,
		/// <summary>
		///       2:55, Date created. Non repeatable. Length = 8..8.
		///       </summary>
		// Token: 0x040009C4 RID: 2500
		IptcDateCreated = 204,
		/// <summary>
		///       2:50, Reference number. Repeatable. Length = 8..8.
		///       </summary>
		// Token: 0x040009C5 RID: 2501
		IptcReferenceNumber = 203,
		/// <summary>
		///       2:47, Reference date. Repeatable. Length = 8..8.
		///       </summary>
		// Token: 0x040009C6 RID: 2502
		IptcReferenceDate = 202,
		/// <summary>
		///       2:45, Reference service. Repeatable. Length = 1..10.
		///       </summary>
		// Token: 0x040009C7 RID: 2503
		IptcReferenceService = 201,
		/// <summary>
		///       2:42, Action advised. Non repeatable. Length = 2..2.
		///       </summary>
		// Token: 0x040009C8 RID: 2504
		IptcActionAdvised = 200,
		/// <summary>
		///       2:40, Special instructions. Non repeatable. Length = 1..256.
		///       </summary>
		// Token: 0x040009C9 RID: 2505
		IptcSpecialInstructions = 199,
		/// <summary>
		///       2:38, Expiration time. Non repeatable. Length = 11..11.
		///       </summary>
		// Token: 0x040009CA RID: 2506
		IptcExpirationTime = 198,
		/// <summary>
		///       2:37, Expiration date. Non repeatable. Length = 8..8.
		///       </summary>
		// Token: 0x040009CB RID: 2507
		IptcExpirationDate = 197,
		/// <summary>
		///       2:35, Release time. Non repeatable. Length = 11..11.
		///       </summary>
		// Token: 0x040009CC RID: 2508
		IptcReleaseTime = 196,
		/// <summary>
		///       2:30, Release date. Non repeatable. Length = 8..8.
		///       </summary>
		// Token: 0x040009CD RID: 2509
		IptcReleaseDate = 195,
		/// <summary>
		///       2:27, Content location name. Repeatable. Length = 1..64.
		///       </summary>
		// Token: 0x040009CE RID: 2510
		IptcContentLocationName = 194,
		/// <summary>
		///       2:26, Content location code. Repeatable. Length = 3..3.
		///       </summary>
		// Token: 0x040009CF RID: 2511
		IptcContentLocationCode = 193,
		/// <summary>
		///       2:25, Keywords. Repeatable. Length = 1..64.
		///       </summary>
		// Token: 0x040009D0 RID: 2512
		IptcKeywords = 192,
		/// <summary>
		///       2:22, Fixture identifier. Non repeatable. Length = 1..32.
		///       </summary>
		// Token: 0x040009D1 RID: 2513
		IptcFixtureIdentifier = 191,
		/// <summary>
		///       2:20, Supplemental category. Repeatable. Length = 1..32.
		///       </summary>
		// Token: 0x040009D2 RID: 2514
		IptcSupplementalCategory = 190,
		/// <summary>
		///       2:15, Category. Non repeatable. Length = 1..3.
		///       </summary>
		// Token: 0x040009D3 RID: 2515
		IptcCategory = 189,
		/// <summary>
		///       2:12, Subject reference. Repeatable. Length = 13..236.
		///       </summary>
		// Token: 0x040009D4 RID: 2516
		IptcSubjectReference = 188,
		/// <summary>
		///       2:10, Urgency. Non repeatable. '1' is most urgent, '5' = Normal, '8' is least urgent. Length = 1..1.
		///       </summary>
		// Token: 0x040009D5 RID: 2517
		IptcUrgency = 187,
		/// <summary>
		///       2:8, Editorial update. Non repeatable. Length = 2..2.
		///       </summary>
		// Token: 0x040009D6 RID: 2518
		IptcEditorialUpdate = 186,
		/// <summary>
		///       2:7, Edit status. Non repeatable. Length = 1..64.
		///       </summary>
		// Token: 0x040009D7 RID: 2519
		IptcEditStatus = 185,
		/// <summary>
		///       2:5, Object name. Non repeatable. Length = 1..64.
		///       </summary>
		// Token: 0x040009D8 RID: 2520
		IptcObjectName = 184,
		/// <summary>
		///       2:4, Object Attribute Reference. Repeatable. Length = 4..68.
		///       </summary>
		// Token: 0x040009D9 RID: 2521
		IptcObjectAttributeReference = 183,
		/// <summary>
		///       2:3, Object type reference. Non repeatable. Length = 3..67.
		///       </summary>
		// Token: 0x040009DA RID: 2522
		IptcObjectTypeReference = 182,
		/// <summary>
		///       2:0, the version of IPTC comments (read-only). Non-repeatable, (min=2 bytes, max=2). This is the only comment that is binary. The first byte is the lower version number (usually 0) and the second byte is the high version number (the current version is 4 - binary 4, not ascii '4'). LEADTOOLS writes 4 here.
		///       </summary>
		// Token: 0x040009DB RID: 2523
		IptcVersion = 181,
		/// <summary>
		///       The first IPTC comment To get all IPTC comments, use the comment type constant as a loop counter. The first constant is RasterCommentMetadataType.IptcFirst and the last is RasterCommentMetadataType.IptcLast.
		///       </summary>
		// Token: 0x040009DC RID: 2524
		IptcFirst = 181,
		/// <summary>
		///       JPEG 2000 Latin comment.                          
		///       </summary>
		// Token: 0x040009DD RID: 2525
		Jpeg2000Latin = 180,
		/// <summary>
		///       JPEG 2000 binary comment.                         
		///       </summary>
		// Token: 0x040009DE RID: 2526
		Jpeg2000Binary = 179,
		/// <summary>
		///       Miscellaneous information.
		///       </summary>
		// Token: 0x040009DF RID: 2527
		Misc = 178,
		/// <summary>
		///       Warning statement associated with the software that created the image.
		///       </summary>
		// Token: 0x040009E0 RID: 2528
		Warning = 177,
		/// <summary>
		///       String containing the disclaimer of the software used to create the image.
		///       </summary>
		// Token: 0x040009E1 RID: 2529
		Disclaimer = 176,
		/// <summary>
		///       Differential. Data type: Short. Length: 1.
		///       </summary>
		// Token: 0x040009E2 RID: 2530
		GpsDifferential = 244,
		/// <summary>
		///       Date. Data type: SZ. Length: 11.
		///       </summary>
		// Token: 0x040009E3 RID: 2531
		GpsDateStamp = 243,
		/// <summary>
		///       Area. Data type: <see cref="T:Leadtools.RasterCommentMetadataDataType">RasterCommentMetadataDataType.Byte</see>. Length: Any.
		///       </summary>
		// Token: 0x040009E4 RID: 2532
		GpsAreaInformation = 242,
		/// <summary>
		///       Processing method. Data type: <see cref="T:Leadtools.RasterCommentMetadataDataType">RasterCommentMetadataDataType.Byte</see>. Length: Any.
		///       </summary>
		// Token: 0x040009E5 RID: 2533
		GpsProcessingMethod = 241,
		/// <summary>
		///       Distance to the destination point. Data type: <see cref="T:Leadtools.RasterCommentMetadataDataType">RasterCommentMetadataDataType.URational</see>. Length: 1.
		///       </summary>
		// Token: 0x040009E6 RID: 2534
		GpsDestinationDistance = 67,
		/// <summary>
		///       Unit for measuring distance to the destination point. Possible values are "K" for kilometers, "M" for miles, and "N" for nautical miles. Data type: <see cref="T:Leadtools.RasterCommentMetadataDataType">RasterCommentMetadataDataType.Ascii</see>. Length: 2.
		///       </summary>
		// Token: 0x040009E7 RID: 2535
		GpsDestinationDistanceRef = 66,
		/// <summary>
		///       Bearing to the destination point. The range of values is 0.00 to 359.00. Data type: <see cref="T:Leadtools.RasterCommentMetadataDataType">RasterCommentMetadataDataType.URational</see>. Length: 1.
		///       </summary>
		// Token: 0x040009E8 RID: 2536
		GpsDestinationBearing = 65,
		/// <summary>
		///       Reference for the bearing to the destination point. Possible values are "T" for a true direction and "M" for a magnetic. Data type: <see cref="T:Leadtools.RasterCommentMetadataDataType">RasterCommentMetadataDataType.Ascii</see>. Length: 2.
		///       </summary>
		// Token: 0x040009E9 RID: 2537
		GpsDestinationBearingRef = 64,
		/// <summary>
		///       Longitude of the destination point. The longitude is expressed as three RasterCommentMetadataDataType.URationalvalues, indicating degrees, minutes and seconds. Data type: <see cref="T:Leadtools.RasterCommentMetadataDataType">RasterCommentMetadataDataType.URational</see>. Length: 3.
		///       </summary>
		// Token: 0x040009EA RID: 2538
		GpsDestinationLongitude = 63,
		/// <summary>
		///       East or west longitude for the destination point. Possible values are "E" for east and "W" for west. Data type: <see cref="T:Leadtools.RasterCommentMetadataDataType">RasterCommentMetadataDataType.Ascii</see>. Length: 2.
		///       </summary>
		// Token: 0x040009EB RID: 2539
		GpsDestinationLongitudeRef = 62,
		/// <summary>
		///       Latitude of the destination point. The latitude is expressed as three RasterCommentMetadataDataType.URationalvalues, indicating degrees, minutes and seconds. Data type: <see cref="T:Leadtools.RasterCommentMetadataDataType">RasterCommentMetadataDataType.URational</see>. Length: 3.
		///       </summary>
		// Token: 0x040009EC RID: 2540
		GpsDestinationLatitude = 61,
		/// <summary>
		///       North or south latitude for the destination point. Possible values are "N" for north and "S" for south. Data type: <see cref="T:Leadtools.RasterCommentMetadataDataType">RasterCommentMetadataDataType.Ascii</see>. Length: 2.
		///       </summary>
		// Token: 0x040009ED RID: 2541
		GpsDestinationLatitudeRef = 60,
		/// <summary>
		///       Geodetic survey data used by the receiver. If the geodetic survey data is restricted to Japan, this tag value is " TOKYO " or "WGS-84". Data type: <see cref="T:Leadtools.RasterCommentMetadataDataType">RasterCommentMetadataDataType.Ascii</see>. Length: variable.
		///       </summary>
		// Token: 0x040009EE RID: 2542
		GpsMapDatum = 59,
		/// <summary>
		///       Direction of photography in the recorded image. The range of values is 0.00 to 359.00. Data type: <see cref="T:Leadtools.RasterCommentMetadataDataType">RasterCommentMetadataDataType.URational</see>. Length: 1.
		///       </summary>
		// Token: 0x040009EF RID: 2543
		GpsImageDirection = 58,
		/// <summary>
		///       Reference for the direction of photography in the recorded image. Possible values are "T" for a true direction and "M" for a magnetic. Data type: <see cref="T:Leadtools.RasterCommentMetadataDataType">RasterCommentMetadataDataType.Ascii</see>. Length: 2.
		///       </summary>
		// Token: 0x040009F0 RID: 2544
		GpsImageDirectionRef = 57,
		/// <summary>
		///       Direction of GPS receiver movement. The range of values is 0.00 to 359.00. Data type: <see cref="T:Leadtools.RasterCommentMetadataDataType">RasterCommentMetadataDataType.URational</see>. Length: 1.
		///       </summary>
		// Token: 0x040009F1 RID: 2545
		GpsTrack = 56,
		/// <summary>
		///       Reference for direction of movement. Possible values are "T" for a true direction and "M" for a magnetic. Data type: <see cref="T:Leadtools.RasterCommentMetadataDataType">RasterCommentMetadataDataType.Ascii</see>. Length: 2
		///       </summary>
		// Token: 0x040009F2 RID: 2546
		GpsTrackRef = 55,
		/// <summary>
		///       Speed of the GPS receiver. Data type: <see cref="T:Leadtools.RasterCommentMetadataDataType">RasterCommentMetadataDataType.URational</see>. Length: 1.
		///       </summary>
		// Token: 0x040009F3 RID: 2547
		GpsSpeed = 54,
		/// <summary>
		///       Unit for measuring speed. Possible values are "K" for kilometers, "M" for miles, and "N" for knots. Data type: <see cref="T:Leadtools.RasterCommentMetadataDataType">RasterCommentMetadataDataType.Ascii</see>. Length: 2.
		///       </summary>
		// Token: 0x040009F4 RID: 2548
		GpsSpeedRef = 53,
		/// <summary>
		///       DOP (data precision) value. This comment is an HDOP value during two-dimensional measurement and a PDOP value during three-dimensional measurement. Data type: <see cref="T:Leadtools.RasterCommentMetadataDataType">RasterCommentMetadataDataType.URational</see>. Length: 1.
		///       </summary>
		// Token: 0x040009F5 RID: 2549
		GpsDop = 52,
		/// <summary>
		///       GPS measurement mode. A value of "2" denotes two-dimensional measurement, and "3" denotes three-dimensional measurement. Data type: <see cref="T:Leadtools.RasterCommentMetadataDataType">RasterCommentMetadataDataType.Ascii</see>. Length: 2.
		///       </summary>
		// Token: 0x040009F6 RID: 2550
		GpsMeasureMode = 51,
		/// <summary>
		///       Status of the GPS receiver at when the image is recorded. Possible values are "A" when measurement in progress and "V" when measurement is interrupted. Data type: <see cref="T:Leadtools.RasterCommentMetadataDataType">RasterCommentMetadataDataType.Ascii</see>. Length: 2.
		///       </summary>
		// Token: 0x040009F7 RID: 2551
		GpsStatus = 50,
		/// <summary>
		///       GPS satellites used for measurement. The coding format is not stipulated. This comment can be used to code information such as the number of satellites, the satellite number, the satellite angle of elevation, its azimuth, and its SNR. If the GPS receiver cannot make a measurement, this comment is NULL. Data type: <see cref="T:Leadtools.RasterCommentMetadataDataType">RasterCommentMetadataDataType.Ascii</see>. Length: variable.
		///       </summary>
		// Token: 0x040009F8 RID: 2552
		GpsSatellites = 49,
		/// <summary>
		///       Time stamp in UTC (Coordinated Universal Time) time. The time is expressed as three <see cref="T:Leadtools.RasterCommentMetadataDataType">RasterCommentMetadataDataType.URational</see> values, for hours, minutes, and seconds. Data type: <see cref="T:Leadtools.RasterCommentMetadataDataType">RasterCommentMetadataDataType.URational</see>. Length: 3.
		///       </summary>
		// Token: 0x040009F9 RID: 2553
		GpsTimestamp = 48,
		/// <summary>
		///       Altitude, in meters, relative to the reference altitude. Data type: <see cref="T:Leadtools.RasterCommentMetadataDataType">RasterCommentMetadataDataType.URational</see>. Length: 1.
		///       </summary>
		// Token: 0x040009FA RID: 2554
		GpsAltitude = 47,
		/// <summary>
		///       Reference altitude. In the current version, sea level is used as the reference, which must be zero. The reference unit is meters. Data type: BYTE. Length: 1.
		///       </summary>
		// Token: 0x040009FB RID: 2555
		GpsAltitudeRef = 46,
		/// <summary>
		///       The longitude, expressed as three <see cref="T:Leadtools.RasterCommentMetadataDataType">RasterCommentMetadataDataType.URational</see> values. When expressed in degrees, minutes and seconds, longitude is written as ddd/1,mm/1,ss/1. If degrees and minutes are used as the units, and minutes are written with fractions to two decimal places, then longitude is expressed as dd/1,mmmm/100,0/1. Data type: <see cref="T:Leadtools.RasterCommentMetadataDataType">RasterCommentMetadataDataType.URational</see>. Length: 3.
		///       </summary>
		// Token: 0x040009FC RID: 2556
		GpsLongitude = 45,
		/// <summary>
		///       East or west longitude. Possible values are "E" for east and "W" for west. Data type: <see cref="T:Leadtools.RasterCommentMetadataDataType">RasterCommentMetadataDataType.Ascii</see>. Length: 2.
		///       </summary>
		// Token: 0x040009FD RID: 2557
		GpsLongitudeRef = 44,
		/// <summary>
		///       Latitude, expressed as three <see cref="T:Leadtools.RasterCommentMetadataDataType">RasterCommentMetadataDataType.URational</see> values. When expressed in degrees, minutes, and seconds, latitude is written as dd/1,mm/1,ss/1. If degrees and minutes are used as the units, and minutes are written with fractions to two decimal places, then latitude is expressed as dd/1,mmmm/100,0/1. Data type: <see cref="T:Leadtools.RasterCommentMetadataDataType">RasterCommentMetadataDataType.URational</see>. Length: 3.
		///       </summary>
		// Token: 0x040009FE RID: 2558
		GpsLatitude = 43,
		/// <summary>
		///       North or south latitude. Possible values are "N" for north and "S" for south. Data type: <see cref="T:Leadtools.RasterCommentMetadataDataType">RasterCommentMetadataDataType.Ascii</see>. Length: 2.
		///       </summary>
		// Token: 0x040009FF RID: 2559
		GpsLatitudeRef = 42,
		/// <summary>
		///       Version number of the GPS image file directory (IFD). The current version is 2.0.0.0. This comment must be included when any GPS comments are used. Unlike the RasterCommentMetadataType.ExifVersion comment, this comment is written in bytes. A version written as 2.0.0.0 is actually 0x02000000 when coded. Data type: BYTE. Length: 4.
		///       </summary>
		// Token: 0x04000A00 RID: 2560
		GpsVersionId = 41,
		/// <summary>
		///        Indicates the value of coefficient gamma. The formula of transfer function used for image reproduction is expressed as follows:<br />
		///        (Reproduced value) = (Input value) ^ (gamma).<br />
		///        (The Reproduced and Input values are normalized to be between 0 and 1). The gamma must be positive. Tag: 42240; Data Type: <see cref="T:Leadtools.RasterCommentMetadataDataType">RasterCommentMetadataDataType.Rational</see>; Count: 1; Default: none.
		///        </summary>
		// Token: 0x04000A01 RID: 2561
		Gamma = 246,
		/// <summary>
		///       Identifier assigned uniquely to each image. It is recorded as an ASCII string equivalent to hexadecimal notation and 128-bit fixed length. Tag: 42016; Data type: <see cref="T:Leadtools.RasterCommentMetadataDataType">RasterCommentMetadataDataType.Ascii</see>; Count: 33; Default: none
		///       </summary>
		// Token: 0x04000A02 RID: 2562
		ImageUniqueId = 240,
		/// <summary>
		///       Distance to the subject. Data type: SHORT; Count: 1; Possible values are: 0 (Unknown), 1 (Macro), 2 (Close view), 3 (Distant view), Other (Reserved); Default: none.
		///       </summary>
		// Token: 0x04000A03 RID: 2563
		SubjectDistanceRange = 239,
		/// <summary>
		///       Information on the picture-taking conditions of a particular camera model. Used only to indicate the picture-taking conditions in the reader. Data type: <see cref="T:Leadtools.RasterCommentMetadataDataType">RasterCommentMetadataDataType.Ascii</see>; Count: Any; The data is recorded in Unicode using SHORT fro the number of display rows and columns and <see cref="T:Leadtools.RasterCommentMetadataDataType">RasterCommentMetadataDataType.Ascii</see> for the camera settings. The Unicode (UCS -2) string including Signature is NULL terminated. The specifics of the Unicode string are as given in ISO/IEC 10464-1. Default: none.
		///       </summary>
		// Token: 0x04000A04 RID: 2564
		DeviceSettingDescription = 238,
		/// <summary>
		///       Direction of sharpness processing applied by the camera when the image was shot. Data type: SHORT; Count: 1; Possible values are: 0 ( Normal), 1 (Soft), 2 (Hard), Other (Reserved); Default: 0.
		///       </summary>
		// Token: 0x04000A05 RID: 2565
		Sharpness = 237,
		/// <summary>
		///       Direction of saturation processing applied by the camera when the image was shot. Data type: SHORT; Count: 1; Possible values are: 0 ( Normal), 1 (Low saturation), 2 (High saturation), Other (Reserved); Default: 0.
		///       </summary>
		// Token: 0x04000A06 RID: 2566
		Saturation = 236,
		/// <summary>
		///       Direction of contrast processing applied by the camera when the image was shot. Data type: SHORT; Count: 1; Possible values are: 0 ( Normal), 1 (Soft), 2 (Hard), Other (Reserved); Default: 0.
		///       </summary>
		// Token: 0x04000A07 RID: 2567
		Contrast = 235,
		/// <summary>
		///       Degree of overall image gain adjustment. Data type: SHORT; Count: 1; Possible values are: 0 (None), 1 (Low gain up), 2 (High gain up), 3 (Low gain down), 4 (High gain down), Other (Reserved); Default: none.
		///       </summary>
		// Token: 0x04000A08 RID: 2568
		GainControl = 234,
		/// <summary>
		///       Type of scene that was shot. It can also be used to record the mode in which the image was shot. Note that this differs from the RasterCommentMetadataType.SceneType comment. Data type: SHORT; Count: 1; Possible values are: 0 (Standard), 1 (Landscape), 2 (Portrait), 3 (Night scene), Other (Reserved); Default: 0.
		///       </summary>
		// Token: 0x04000A09 RID: 2569
		SceneCaptureType = 233,
		/// <summary>
		///       Equivalent focal length, assuming a 35mm film camera, in mm. A value of 0 means the focal length is unknown. Note that this comment is different from the RasterCommentMetadataType.FocalLength comment. Data type: SHORT; Count: 1; Default: none.
		///       </summary>
		// Token: 0x04000A0A RID: 2570
		FocalLengthIn35MMFilm = 232,
		/// <summary>
		///       Digital zoom ratio set when the image was shot. If the numerator of the recorded value is 0, the digital zoom was not used. Data type: <see cref="T:Leadtools.RasterCommentMetadataDataType">RasterCommentMetadataDataType.URational</see>; Count: 1; Default: none.
		///       </summary>
		// Token: 0x04000A0B RID: 2571
		DigitalZoomRatio = 231,
		/// <summary>
		///       White balance mode set when the image was shot. Data type: SHORT; Count: 1; Possible values are: 0 (Auto white balance), 1 (Manual white balance), Other (Reserved); Default: none.
		///       </summary>
		// Token: 0x04000A0C RID: 2572
		WhiteBalance = 230,
		/// <summary>
		///       Exposure mode set when the image was shot. In auto-bracketing mode the camera shoots a series of frames of the same scene at different exposure settings. Tag: 41986; Data type: SHORT; Count: 1; Possible values are: 0 (Auto exposure), 1 (Manual exposure), 2 (Auto-bracket), Other (Reserved); Default: none.
		///       </summary>
		// Token: 0x04000A0D RID: 2573
		ExposureMode = 229,
		/// <summary>
		///       Use of special processing on image data, such as rendering geared toward output. When special processing is performed, the reader is expected to disable or minimize any further processing. Data type: SHORT; Count: 1; Possible Values: 0 ( Normal process), 1 (Custom process), Other (Reserved). Default: 0;
		///       </summary>
		// Token: 0x04000A0E RID: 2574
		CustomRendered = 228,
		/// <summary>
		///       Location and area of the main subject in the overall scene. Data type: SHORT. Count: 2 (Location of the subject is given in X, Y coordinates), 3 (Area of the main subject is given as a circle, X, Y, D, where X and Y are the center coordinates and D is the diameter.) and 4 (Area of the main subject is given as a rectangle, X, Y, W, H, where X and Y are the center coordinates, W is the width or the rectangle and H is the height of the rectangle.).
		///       </summary>
		// Token: 0x04000A0F RID: 2575
		SubjectArea = 227,
		/// <summary>
		///       CFA Pattern (Exif) - the color filter array (CFA) geometric pattern of the image sensor when a one-chip color sensor was applied. It does not apply to any other sensing methods. Data type: RasterCommentMetadataDataType. Undefined. Length: ANY This is an array m x n (horz x vertical), where the pattern is repeated every m pixels on the horizontal and n pixels on the vertical.
		///       </summary>
		// Token: 0x04000A10 RID: 2576
		CfaPattern = 174,
		/// <summary>
		///   <para>Scene type (Exif) - the type of scene. If a DSC recorded the image, this value will always be 1, indicating that the image was
		///       directly photographed. Data type: <see cref="T:Leadtools.RasterCommentMetadataDataType">RasterCommentMetadataDataType.Ascii</see>. Length: 1 Possible values are:</para>
		///   <para>
		///     <list type="table">
		///       <item>
		///         <term>1</term>
		///         <description>A directly photographed image</description>
		///       </item>
		///       <item>
		///         <term>Other</term>
		///         <description>Reserved</description>
		///       </item>
		///     </list>
		///   </para>
		/// </summary>
		// Token: 0x04000A11 RID: 2577
		SceneType = 173,
		/// <summary>
		///   <para>File source (Exif) - the image source. If a digital camera recorded the image, the value will always be 3, to indicate that the image
		///       was recorded on a digital camera. Data type: SHORT. Length: 1 Possible values are:</para>
		///   <para>
		///     <list type="table">
		///       <item>
		///         <term>3</term>
		///         <description>Image recorded on a DSC (Digital Still Camera)</description>
		///       </item>
		///       <item>
		///         <term>Other</term>
		///         <description>Reserved</description>
		///       </item>
		///     </list>
		///   </para>
		/// </summary>
		// Token: 0x04000A12 RID: 2578
		FileSource = 172,
		/// <summary>
		///   <para>Sensing method (Exif) - the image sensor type on the camera or input device. Data type: SHORT. Length: 1 Possible values are:</para>
		///   <para>
		///     <list type="table">
		///       <item>
		///         <term>1</term>
		///         <description>Not defined</description>
		///       </item>
		///       <item>
		///         <term>2</term>
		///         <description>One-chip color area sensor</description>
		///       </item>
		///       <item>
		///         <term>3</term>
		///         <description>Two-chip color area sensor</description>
		///       </item>
		///       <item>
		///         <term>4</term>
		///         <description>Three-chip color area sensor</description>
		///       </item>
		///       <item>
		///         <term>5</term>
		///         <description>Color sequential area sensor</description>
		///       </item>
		///       <item>
		///         <term>7</term>
		///         <description>Trilinear sensor</description>
		///       </item>
		///       <item>
		///         <term>8</term>
		///         <description>Color sequential sensor</description>
		///       </item>
		///       <item>
		///         <term>other</term>
		///         <description>Reserved</description>
		///       </item>
		///     </list>
		///   </para>
		/// </summary>
		// Token: 0x04000A13 RID: 2579
		SensingMethod = 171,
		/// <summary>
		///       Exposure index (Exif) - the image sensor type on the camera or input device. Data type: SHORT. Length: 1
		///       </summary>
		// Token: 0x04000A14 RID: 2580
		ExposureIndex = 170,
		/// <summary>
		///       Subject location (Exif) - the location of the main subject in the scene. The first value is the X column number and the second is the Y row number. Data type: SHORT. Length: 2
		///       </summary>
		// Token: 0x04000A15 RID: 2581
		SubjectLocation = 169,
		/// <summary>
		///       Focal plane Y Resolution (Exif) - the number of dots per inch on the camera focal plane in the image height (Y) direction
		///       </summary>
		// Token: 0x04000A16 RID: 2582
		FocalPlaneYResolution = 168,
		/// <summary>
		///       Focal plane resolution unit (Exif). This is the resolution unit for the <see cref="T:Leadtools.RasterCommentMetadataType">RasterCommentMetadataType.FocalPlaneXResolution</see>
		///       and <see cref="T:Leadtools.RasterCommentMetadataType">RasterCommentMetadataType.FocalPlaneYResolution</see> comments.
		///       </summary>
		// Token: 0x04000A17 RID: 2583
		FocalPlaneResolutionUnit = 245,
		/// <summary>
		///       Focal plane X Resolution (Exif) - the number of dots per resolution unit on the camera focal plane in the image width (X) direction
		///       </summary>
		// Token: 0x04000A18 RID: 2584
		FocalPlaneXResolution = 167,
		/// <summary>
		///       Spatial frequency response (Exif) - the camera or input device spatial frequency table and SFR values in the direction of image width, image height and diagonal direction, as specified in ISO 12233. Data type: <see cref="T:Leadtools.RasterCommentMetadataDataType">RasterCommentMetadataDataType.Ascii</see>. Length: ANY  This is an array of m rows and n columns.
		///       </summary>
		// Token: 0x04000A19 RID: 2585
		SpatialFrequencyResponse = 166,
		/// <summary>
		///       Flash energy (Exif) - the strobe energy at the time the image iscaptured, as measured in Beam Candle Power Seconds (BPCS) Data type: <see cref="T:Leadtools.RasterCommentMetadataDataType">RasterCommentMetadataDataType.URational</see>. Length: 1
		///       </summary>
		// Token: 0x04000A1A RID: 2586
		FlashEnergy = 165,
		/// <summary>
		///       Related audio file (Exif) - the name of an audio file related to the image data. The name should be 8 ASCII chars + '.' + 3 chars for extension + NULL. Data type: <see cref="T:Leadtools.RasterCommentMetadataDataType">RasterCommentMetadataDataType.Ascii</see>. Length: 13.
		///       </summary>
		// Token: 0x04000A1B RID: 2587
		RelatedSoundFile = 164,
		/// <summary>
		///       Optoelectric coefficient (Exif) - Opto-Electric Conversion function specified in ISO 14524. OECF is the relationship between the camera optical input and the image values. Data type: RasterCommentMetadataDataType. Undefined. Length: ANY. This is an array of m rows and n columns.
		///       </summary>
		// Token: 0x04000A1C RID: 2588
		OptoElectricCoefficient = 163,
		/// <summary>
		///       ISO speed ratings (Exif) - the ISO speed and the ISO Latitude of the camera or input device as specified in ISO 12232 Data type: SHORT. Length: any
		///       </summary>
		// Token: 0x04000A1D RID: 2589
		IsoSpeedRatings = 162,
		/// <summary>
		///       Spectral sensitivity (Exif) - The spectral sensitivity of each channel of the camera used. It is an ASCII string compatible with the standard developed by the ASTM technical committee. Data type: <see cref="T:Leadtools.RasterCommentMetadataDataType">RasterCommentMetadataDataType.Ascii</see>. Length: any
		///       </summary>
		// Token: 0x04000A1E RID: 2590
		SpectralSensitivity = 161,
		/// <summary>
		///   <para>Exposure program (Exif 2.0) The class of the program used by the camera to set exposure when the picture is taken. Data type: SHORT.
		///       Length = 1. Possible values are:</para>
		///   <para>
		///     <list type="table">
		///       <item>
		///         <term>0</term>
		///         <description>Not defined</description>
		///       </item>
		///       <item>
		///         <term>1</term>
		///         <description>Manual</description>
		///       </item>
		///       <item>
		///         <term>2</term>
		///         <description>Aperture priority</description>
		///       </item>
		///       <item>
		///         <term>4</term>
		///         <description>Shutter priority</description>
		///       </item>
		///       <item>
		///         <term>5</term>
		///         <description>Creative program (biased toward depth of field)</description>
		///       </item>
		///       <item>
		///         <term>6</term>
		///         <description>Action program (biased toward fast shutter speed)</description>
		///       </item>
		///       <item>
		///         <term>7</term>
		///         <description>Portrait mode (for closeup photos with the background out of focus)</description>
		///       </item>
		///       <item>
		///         <term>Other</term>
		///         <description>Reserved</description>
		///       </item>
		///     </list>
		///   </para>
		/// </summary>
		// Token: 0x04000A1F RID: 2591
		ExposureProgram = 160,
		/// <summary>
		///       Supported FlashPix version (Exif 2.0). LEADTOOLS always writes 0100 here. Data type: RasterCommentMetadataDataType. Undefined. Length: 4
		///       </summary>
		// Token: 0x04000A20 RID: 2592
		SupportedFlashPixVersion = 158,
		/// <summary>
		///       Decimal extension for seconds that are specified in the RasterCommentMetadataType. DateTimeDigitized field. Data type: <see cref="T:Leadtools.RasterCommentMetadataDataType">RasterCommentMetadataDataType.Ascii</see>. Length: variable.
		///       </summary>
		// Token: 0x04000A21 RID: 2593
		SubSecTimeDigitized = 40,
		/// <summary>
		///       Decimal extension for seconds that are specified in the RasterCommentMetadataType.DateTimeOriginal field. Data type: <see cref="T:Leadtools.RasterCommentMetadataDataType">RasterCommentMetadataDataType.Ascii</see>. Length: variable.
		///       </summary>
		// Token: 0x04000A22 RID: 2594
		SubSecTimeOriginal = 39,
		/// <summary>
		///       Decimal extension for seconds that are specified in the RasterCommentMetadataType.DateTime field. Data type: <see cref="T:Leadtools.RasterCommentMetadataDataType">RasterCommentMetadataDataType.Ascii</see>. Length: variable.                       
		///       </summary>
		// Token: 0x04000A23 RID: 2595
		SubSecTime = 38,
		/// <summary>
		///   <para>User comment. Data type: <see cref="T:Leadtools.RasterCommentMetadataDataType">RasterCommentMetadataDataType.Ascii</see>. Length: variable. The first eight bytes specify the data format, and the
		///       remainder of the comment is in the specified format. The first eight bytes can be any of the following:</para>
		///   <para>
		///     <list type="table">
		///       <item>
		///         <term>41 53 43 49 49 00 00 00</term>
		///         <description>ASCII</description>
		///       </item>
		///       <item>
		///         <term>4A 49 53 00 00 00 00 00</term>
		///         <description>JIS (Japanese)</description>
		///       </item>
		///       <item>
		///         <term>00 00 00 00 00 00 00 00</term>
		///         <description>Undefined</description>
		///       </item>
		///     </list>
		///   </para>
		/// </summary>
		// Token: 0x04000A24 RID: 2596
		UserComment = 37,
		/// <summary>
		///       Maker note. Data type: <see cref="T:Leadtools.RasterCommentMetadataDataType">RasterCommentMetadataDataType.Ascii</see>. The creator of the file determines the data format.
		///       </summary>
		// Token: 0x04000A25 RID: 2597
		MakerNote = 36,
		/// <summary>
		///       The actual lens F stop (ratio of lens aperture to focal length). Data type: <see cref="T:Leadtools.RasterCommentMetadataDataType">RasterCommentMetadataDataType.URational</see>. Length: 1.
		///       </summary>
		// Token: 0x04000A26 RID: 2598
		FNumber = 35,
		/// <summary>
		///       Exposure time, expressed as a fraction of a second. Data type: <see cref="T:Leadtools.RasterCommentMetadataDataType">RasterCommentMetadataDataType.URational</see>. Length: 1.
		///       </summary>
		// Token: 0x04000A27 RID: 2599
		ExposureTime = 34,
		/// <summary>
		///       Focal length, measured in millimeters. Data type: <see cref="T:Leadtools.RasterCommentMetadataDataType">RasterCommentMetadataDataType.URational</see>. Length: 1.
		///       </summary>
		// Token: 0x04000A28 RID: 2600
		FocalLength = 33,
		/// <summary>
		///       Flash On/Off. Possible values are 1 for on or 0 for off. Data type: SHORT. Length: 1.<br></br>
		///       Please refer to the EXIF specification for all possible values for EXIF comments.
		///       </summary>
		// Token: 0x04000A29 RID: 2601
		Flash = 32,
		/// <summary>
		///   <para>Light source. Possible values are:</para>
		///   <para>
		///     <list type="table">
		///       <item>
		///         <term>0</term>
		///         <description>Unidentified</description>
		///       </item>
		///       <item>
		///         <term>1</term>
		///         <description>Daylight</description>
		///       </item>
		///       <item>
		///         <term>2</term>
		///         <description>Florescence light</description>
		///       </item>
		///       <item>
		///         <term>3</term>
		///         <description>Tungsten Lamp</description>
		///       </item>
		///       <item>
		///         <term>17</term>
		///         <description>Standard light source A</description>
		///       </item>
		///       <item>
		///         <term>18</term>
		///         <description>Standard light source B</description>
		///       </item>
		///       <item>
		///         <term>19</term>
		///         <description>Standard light source C</description>
		///       </item>
		///       <item>
		///         <term>20</term>
		///         <description>D55</description>
		///       </item>
		///       <item>
		///         <term>21</term>
		///         <description>D65</description>
		///       </item>
		///       <item>
		///         <term>22</term>
		///         <description>D75</description>
		///       </item>
		///       <item>
		///         <term>255</term>
		///         <description>Others</description>
		///       </item>
		///     </list>
		///   </para>
		///   <para>Data type: SHORT. Length: 1.</para>
		/// </summary>
		// Token: 0x04000A2A RID: 2602
		LightSource = 31,
		/// <summary>
		///   <para>Photometry mode. Possible values are:</para>
		///   <para>
		///     <list type="table">
		///       <item>
		///         <term>0</term>
		///         <description>Unidentified</description>
		///       </item>
		///       <item>
		///         <term>1</term>
		///         <description>Average</description>
		///       </item>
		///       <item>
		///         <term>2</term>
		///         <description>Center Weighted Average</description>
		///       </item>
		///       <item>
		///         <term>3</term>
		///         <description>Spot</description>
		///       </item>
		///       <item>
		///         <term>4</term>
		///         <description>MultiSpot</description>
		///       </item>
		///       <item>
		///         <term>5</term>
		///         <description>Pattern</description>
		///       </item>
		///       <item>
		///         <term>6</term>
		///         <description>Partial</description>
		///       </item>
		///       <item>
		///         <term>255</term>
		///         <description>Others</description>
		///       </item>
		///     </list>
		///   </para>
		///   <para>Data type: SHORT. Length: 1.</para>
		/// </summary>
		// Token: 0x04000A2B RID: 2603
		MeteringMode = 30,
		/// <summary>
		///       Distance from lens to subject (in meters). Data type: <see cref="T:Leadtools.RasterCommentMetadataDataType">RasterCommentMetadataDataType.URational</see>. Length: 1.
		///       </summary>
		// Token: 0x04000A2C RID: 2604
		SubjectDistance = 29,
		/// <summary>
		///       Minimum lens f-number. Data type: <see cref="T:Leadtools.RasterCommentMetadataDataType">RasterCommentMetadataDataType.URational</see>. Length: 1.
		///       </summary>
		// Token: 0x04000A2D RID: 2605
		MaxAperture = 28,
		/// <summary>
		///       Exposure bias. This is the value for correcting a biased exposure. The unit of measure is APEX. Data type: RasterCommentMetadataDataType.Rational. Length: 1.
		///       </summary>
		// Token: 0x04000A2E RID: 2606
		ExposureBias = 27,
		/// <summary>
		///       Brightness value. Data type: RasterCommentMetadataDataType.Rational. Length: 1.
		///       </summary>
		// Token: 0x04000A2F RID: 2607
		Brightness = 26,
		/// <summary>
		///       Aperture value. This is the ratio of lens aperture for the focal length. The unit of measure is APEX. Data type: <see cref="T:Leadtools.RasterCommentMetadataDataType">RasterCommentMetadataDataType.URational</see>. Length: 1.
		///       </summary>
		// Token: 0x04000A30 RID: 2608
		Aperture = 25,
		/// <summary>
		///       Shutter speed. The unit of measure is APEX. Data type: RasterCommentMetadataDataType.Rational. Length: 1.
		///       </summary>
		// Token: 0x04000A31 RID: 2609
		ShutterSpeedValue = 24,
		/// <summary>
		///       Date and time the file is generated. If the file is generated directly, as with a digital camera, this is the same as the time the original image is captured. Data type: <see cref="T:Leadtools.RasterCommentMetadataDataType">RasterCommentMetadataDataType.Ascii</see>. Length: 20.
		///       </summary>
		// Token: 0x04000A32 RID: 2610
		DateTimeDigitized = 23,
		/// <summary>
		///       Date and time the original image is captured. The format is YYYY:MM:DD HH:MM:SS. The time is in a 24-hour format, and a blank space is left between the date and the time. Data type: <see cref="T:Leadtools.RasterCommentMetadataDataType">RasterCommentMetadataDataType.Ascii</see>. Length: 20.
		///       </summary>
		// Token: 0x04000A33 RID: 2611
		DateTimeOriginal = 22,
		/// <summary>
		///       Exif version. LEADTOOLS always writes this value as 0110, meaning version 1.1. Data type: <see cref="T:Leadtools.RasterCommentMetadataDataType">RasterCommentMetadataDataType.Ascii</see>. Length: 4.
		///       </summary>
		// Token: 0x04000A34 RID: 2612
		ExifVersion = 21,
		/// <summary>
		///       Series number (DICOM)
		///       </summary>
		// Token: 0x04000A35 RID: 2613
		SeriesNumber = 20,
		/// <summary>
		///       Series ID (DICOM)
		///       </summary>
		// Token: 0x04000A36 RID: 2614
		SeriesId = 19,
		/// <summary>
		///       Series modality (DICOM)
		///       </summary>
		// Token: 0x04000A37 RID: 2615
		SeriesModality = 18,
		/// <summary>
		///       Referring physician (DICOM)
		///       </summary>
		// Token: 0x04000A38 RID: 2616
		StudyReferringPhysician = 17,
		/// <summary>
		///       Study time (DICOM)
		///       </summary>
		// Token: 0x04000A39 RID: 2617
		StudyTime = 16,
		/// <summary>
		///       Study date (DICOM)
		///       </summary>
		// Token: 0x04000A3A RID: 2618
		StudyDate = 15,
		/// <summary>
		///       Study instance ID (DICOM)
		///       </summary>
		// Token: 0x04000A3B RID: 2619
		StudyInstance = 14,
		/// <summary>
		///       Patient sex (DICOM)
		///       </summary>
		// Token: 0x04000A3C RID: 2620
		PatientSex = 13,
		/// <summary>
		///       Patient birth date (DICOM)
		///       </summary>
		// Token: 0x04000A3D RID: 2621
		PatientBirthdate = 12,
		/// <summary>
		///       Patient ID (DICOM)
		///       </summary>
		// Token: 0x04000A3E RID: 2622
		PatientId = 11,
		/// <summary>
		///       Patient name (DICOM)
		///       </summary>
		// Token: 0x04000A3F RID: 2623
		PatientName = 10,
		/// <summary>
		///       Name and version of the software package used to create the image. (TIFF Comment)
		///       </summary>
		// Token: 0x04000A40 RID: 2624
		Software = 9,
		/// <summary>
		///       Page name from which the image was scanned. (TIFF Comment)
		///       </summary>
		// Token: 0x04000A41 RID: 2625
		NameOfPage = 8,
		/// <summary>
		///       Name of the document from which the image was scanned. (TIFF Comment)
		///       </summary>
		// Token: 0x04000A42 RID: 2626
		NameOfDocument = 7,
		/// <summary>
		///       Model name and number of the equipment. (TIFF Comment)
		///       </summary>
		// Token: 0x04000A43 RID: 2627
		Model = 6,
		/// <summary>
		///       Manufacturer of the equipment used to create the image. (TIFF Comment)
		///       </summary>
		// Token: 0x04000A44 RID: 2628
		Make = 5,
		/// <summary>
		///       Computer and operating system in use. (TIFF Comment)
		///       </summary>
		// Token: 0x04000A45 RID: 2629
		HostComputer = 4,
		/// <summary>
		///       Date and time (YYYY:MM:DD HH:MM:SS). The field length is 20, counting the NULL terminator. (TIFF Comment)
		///       </summary>
		// Token: 0x04000A46 RID: 2630
		DateTime = 2,
		/// <summary>
		///       Copyright notice. (TIFF Comment)
		///       </summary>
		// Token: 0x04000A47 RID: 2631
		Copyright = 1,
		/// <summary>
		///       Person who created the image. (TIFF Comment)
		///       </summary>
		// Token: 0x04000A48 RID: 2632
		Artist = 0,
		/// <summary>
		///       Title of the image.
		///       </summary>
		// Token: 0x04000A49 RID: 2633
		Title = 175,
		/// <summary>
		///   <para>Color space (Exif 2.0). Specifies whether the color is calibrated or not. LEADTOOLS always writes this value as 1. Data type: SHORT.
		///       Length: 1 Possible values are:</para>
		///   <para>
		///     <list type="table">
		///       <item>
		///         <term>1</term>
		///         <description>sRGB (PC monitor conditions)</description>
		///       </item>
		///       <item>
		///         <term>0xFFFF</term>
		///         <description>Uncalibrated</description>
		///       </item>
		///       <item>
		///         <term>Other</term>
		///         <description>reserved</description>
		///       </item>
		///     </list>
		///   </para>
		/// </summary>
		// Token: 0x04000A4A RID: 2634
		ColorSpace = 159,
		/// <summary>
		///       Description of the image. (TIFF Comment)
		///       </summary>
		// Token: 0x04000A4B RID: 2635
		Description = 3
	}
}
