using System;
using Leadtools.Internal;

namespace Leadtools
{
	/// <summary>Indicates the image file format. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <keywords>AFP for IM1|AFP|IM for AFP|IM1|IM</keywords>
	/// <noremarks />
	/// <noexample />
	// Token: 0x0200026D RID: 621
	[DataContract]
	public enum RasterImageFormat
	{
		// Token: 0x04000875 RID: 2165
		RasPdfJpx = 388,
		// Token: 0x04000876 RID: 2166
		Eml = 387,
		// Token: 0x04000877 RID: 2167
		Msg = 386,
		// Token: 0x04000878 RID: 2168
		Pst = 385,
		// Token: 0x04000879 RID: 2169
		RawRle = 382,
		// Token: 0x0400087A RID: 2170
		RawFlate = 381,
		// Token: 0x0400087B RID: 2171
		DcfDng = 380,
		// Token: 0x0400087C RID: 2172
		Plt = 137,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsIOCAFormat">IOCA, compressed using JPEG 4:2:2, with MO:DCA wrapper (multipage). </see>
		/// </summary>
		// Token: 0x0400087D RID: 2173
		IcaJpeg422 = 379,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsIOCAFormat">IOCA, compressed using JPEG 4:1:1, with MO:DCA wrapper (multipage).</see>
		/// </summary>
		// Token: 0x0400087E RID: 2174
		IcaJpeg411 = 378,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsFIT">FITS Format (FIT)</see>.
		///       </summary>
		// Token: 0x0400087F RID: 2175
		Fit = 295,
		/// <summary>
		///       Unknown (or RAW Data).
		///       </summary>
		// Token: 0x04000880 RID: 2176
		Unknown = 0,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsIOCAFormat">IOCA, compressed using JPEG, with MO:DCA wrapper (multipage).</see>
		/// </summary>
		// Token: 0x04000881 RID: 2177
		IcaJpeg = 377,
		// Token: 0x04000882 RID: 2178
		Dwfx = 376,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsITG">CIT, CCITT G4 compression</see>
		/// </summary>
		// Token: 0x04000883 RID: 2179
		IngG4 = 375,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsITG">T27, Uncompressed (color or gray)</see>
		/// </summary>
		// Token: 0x04000884 RID: 2180
		IngAdaptiveRle = 374,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsITG">RLE, RLE compression</see>
		/// </summary>
		// Token: 0x04000885 RID: 2181
		IngRle = 373,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsITG">COT, Uncompressed (color or gray)</see>
		/// </summary>
		// Token: 0x04000886 RID: 2182
		Ing = 372,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsEPUB">ePub format for files to be displayed on different devices.</see>
		/// </summary>
		// Token: 0x04000887 RID: 2183
		Pub = 371,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsMOBI">MOBI format for e-book readers such as the Kindle.</see>
		/// </summary>
		// Token: 0x04000888 RID: 2184
		Mob = 370,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsHTM">HyperText Markup Language</see>
		/// </summary>
		// Token: 0x04000889 RID: 2185
		Htm = 369,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsJPEGAndLEADCompressed">JPEG LS Sample interleaved file format</see>
		/// </summary>
		// Token: 0x0400088A RID: 2186
		JlsSample = 368,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsJPEGAndLEADCompressed">JPEG LS Line interleaved file format</see>
		/// </summary>
		// Token: 0x0400088B RID: 2187
		JlsLine = 367,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsDCF">Pentax Digital Camera Format (DCF)</see>.
		///       </summary>
		// Token: 0x0400088C RID: 2188
		DcfPentax = 366,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsDCF">Casio Digital Camera Format (DCF)</see>.
		///       </summary>
		// Token: 0x0400088D RID: 2189
		DcfCasio = 365,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsDCF">Panasonic Digital Camera Format (DCF)</see>.
		///       </summary>
		// Token: 0x0400088E RID: 2190
		DcfRw2 = 364,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsDCF">Nikon Digital Camera Format (DCF)</see>.
		///       </summary>
		// Token: 0x0400088F RID: 2191
		DcfNef = 363,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsDCF">Canon Digital Camera Format (DCF)</see>.
		///       </summary>
		// Token: 0x04000890 RID: 2192
		DcfCr2 = 362,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsDCF">Olympus Digital Camera Format (DCF)</see>.
		///       </summary>
		// Token: 0x04000891 RID: 2193
		DcfOrf = 361,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsDCF">Fujifilm Digital Camera Format (DCF)</see>.
		///       </summary>
		// Token: 0x04000892 RID: 2194
		DcfRaf = 360,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsDCF">Sony Digital Camera Format (DCF)</see>.
		///       </summary>
		// Token: 0x04000893 RID: 2195
		DcfArw = 359,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsHDP">JPEG XR / Microsoft HD Photo File Format - YUV 4:2:0</see>
		/// </summary>
		// Token: 0x04000894 RID: 2196
		Jxr420 = 358,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsHDP">JPEG XR / Microsoft HD Photo File Format - YUV 4:2:2</see>
		/// </summary>
		// Token: 0x04000895 RID: 2197
		Jxr422 = 357,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsJPEGAndLEADCompressed">JPEG LS file format</see>
		/// </summary>
		// Token: 0x04000896 RID: 2198
		Jls = 356,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsHDP">JPEG XR / Microsoft HD Photo File Format - CMYK</see>
		/// </summary>
		// Token: 0x04000897 RID: 2199
		JxrCmyk = 355,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsHDP">JPEG XR / Microsoft HD Photo File Format - Grayscale</see>
		/// </summary>
		// Token: 0x04000898 RID: 2200
		JxrGray = 354,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsHDP">JPEG XR / Microsoft HD Photo File Format</see>
		/// </summary>
		// Token: 0x04000899 RID: 2201
		Jxr = 353,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsPPT">Microsoft Office 2007 PowerPoint file format (PPTX)</see>
		/// </summary>
		// Token: 0x0400089A RID: 2202
		Pptx = 352,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsXLS">Microsoft Office 2007 Excel file format (XLSX)</see>
		/// </summary>
		// Token: 0x0400089B RID: 2203
		Xlsx = 351,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsDOC">Microsoft Office 2007 Word file format (DOCX)</see>
		/// </summary>
		// Token: 0x0400089C RID: 2204
		Docx = 350,
		// Token: 0x0400089D RID: 2205
		PclXl = 349,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsVff">Sun TAAC Bitmap file format</see>
		/// </summary>
		// Token: 0x0400089E RID: 2206
		Vff = 348,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsJPEGAndLEADCompressed">JPEG 2000 JPM file format</see>
		/// </summary>
		// Token: 0x0400089F RID: 2207
		Jpm = 347,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsPPT">Microsoft Power Point 2003 file format</see> with PNG compression
		///       </summary>
		// Token: 0x040008A0 RID: 2208
		PptPng = 346,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsPPT">Microsoft Power Point 2003 file format</see> with JPEG compression
		///       </summary>
		// Token: 0x040008A1 RID: 2209
		PptJpeg = 345,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsPPT">Microsoft Power Point 2003 file format (PPT)</see>
		/// </summary>
		// Token: 0x040008A2 RID: 2210
		Ppt = 344,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsANZ">Analyze file format</see>
		/// </summary>
		// Token: 0x040008A3 RID: 2211
		Anz = 343,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsDOC">Microsoft Word 2003 file format (DOC)</see>
		/// </summary>
		// Token: 0x040008A4 RID: 2212
		Doc = 342,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsXLS">Microsoft Excel 2003 file format (XLS)</see>
		/// </summary>
		/// <isnew>10/26/2009</isnew>
		// Token: 0x040008A5 RID: 2213
		Xls = 341,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsAFP">AFP Format (AFP) IOCA MMR Compressed</see>.
		///       </summary>
		// Token: 0x040008A6 RID: 2214
		AfpIm1 = 340,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsSNP">MS Access Report Snapshots Format</see>.
		///       </summary>
		/// <isnew>2/28/2009</isnew>
		// Token: 0x040008A7 RID: 2215
		Snp = 339,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsTDB">Windows Vista Thumbnail Cache</see>.
		///       </summary>
		/// <isnew>2/28/2009</isnew>
		// Token: 0x040008A8 RID: 2216
		TdbVista = 338,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsTDB">Windows XP Thumbnail Cache</see>.
		///       </summary>
		/// <isnew>2/28/2009</isnew>
		// Token: 0x040008A9 RID: 2217
		Tdb = 337,
		// Token: 0x040008AA RID: 2218
		E00 = 336,
		// Token: 0x040008AB RID: 2219
		Mif = 335,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsMNG">Multiple Network Graphics (MNG) - YUV 4-2-2</see>.
		///       </summary>
		// Token: 0x040008AC RID: 2220
		MngJng422 = 332,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsMNG">Multiple Network Graphics (MNG) - YUV 4-1-1</see>.
		///       </summary>
		// Token: 0x040008AD RID: 2221
		MngJng411 = 331,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsMNG">Multiple Network Graphics (MNG) - YUV 4-4-4</see>.
		///       </summary>
		// Token: 0x040008AE RID: 2222
		MngJng = 330,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsMNG">Multiple Network Graphics (MNG) - Gray</see>.
		///       </summary>
		// Token: 0x040008AF RID: 2223
		MngGray = 329,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsMNG">Multiple Network Graphics (MNG)</see>.
		///       </summary>
		// Token: 0x040008B0 RID: 2224
		Mng = 327,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsXPSFormat">XML Paper Specification (XPS) - with JPEG (4-1-1) Compression</see>.
		///       </summary>
		// Token: 0x040008B1 RID: 2225
		XpsJpeg411 = 326,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsXPSFormat">XML Paper Specification (XPS) - with JPEG (4-2-2) Compression</see>.
		///       </summary>
		// Token: 0x040008B2 RID: 2226
		XpsJpeg422 = 325,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsXPSFormat">XML Paper Specification (XPS) - with JPEG (4-4-4) Compression</see>.
		///       </summary>
		// Token: 0x040008B3 RID: 2227
		XpsJpeg = 324,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsJPEGAndLEADCompressed">Jpeg 2000 extension part 2 (JPX)</see>.
		///       </summary>
		// Token: 0x040008B4 RID: 2228
		Jpx = 323,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsXPSFormat">Microsoft XML Paper Specification (XPS)</see>.
		///       </summary>
		// Token: 0x040008B5 RID: 2229
		Xps = 322,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsTIFF">TIFF (with ZIP compression)</see>.
		///       </summary>
		// Token: 0x040008B6 RID: 2230
		TifZip = 189,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsIconsAndCursors">Windows Icon (ICO), PNG Compressed (VISTA)</see>.
		///       </summary>
		// Token: 0x040008B7 RID: 2231
		PngIco = 321,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsHDP">JPEG XR / Microsoft HD Photo File Format</see>.
		///       </summary>
		// Token: 0x040008B8 RID: 2232
		HdpCmyk = 320,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsHDP">JPEG XR / Microsoft HD Photo File Format</see>.
		///       </summary>
		// Token: 0x040008B9 RID: 2233
		HdpGray = 319,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsHDP">JPEG XR / Microsoft HD Photo File Format</see>.
		///       </summary>
		// Token: 0x040008BA RID: 2234
		Hdp = 318,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsFax">Xerox Internet Fax File Format</see>.
		///       </summary>
		// Token: 0x040008BB RID: 2235
		TifxJpeg = 276,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsFax">Xerox Internet Fax File Format</see>.
		///       </summary>
		// Token: 0x040008BC RID: 2236
		TifxFaxG32D = 275,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsFax">Xerox Internet Fax File Format</see>.
		///       </summary>
		// Token: 0x040008BD RID: 2237
		TifxFaxG31D = 274,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsFax">Xerox Internet Fax File Format</see>.
		///       </summary>
		// Token: 0x040008BE RID: 2238
		TifxFaxG4 = 273,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsFax">Xerox Internet Fax File Format</see>.
		///       </summary>
		// Token: 0x040008BF RID: 2239
		TifxJbigT43Gs = 272,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsFax">Xerox Internet Fax File Format</see>.
		///       </summary>
		// Token: 0x040008C0 RID: 2240
		TifxJbigT43ItuLab = 271,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsFax">Xerox Internet Fax File Format</see>.
		///       </summary>
		// Token: 0x040008C1 RID: 2241
		TifxJbigT43 = 270,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsFax">Xerox Internet Fax File Format</see>.
		///       </summary>
		// Token: 0x040008C2 RID: 2242
		TifxJbig = 269,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsPCT">Macintosh Pict Format (PCT)</see>.
		///       </summary>
		// Token: 0x040008C3 RID: 2243
		Pct = 56,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsWMZ">Compressed Windows Metafile Format (WMZ)</see>.
		///       </summary>
		// Token: 0x040008C4 RID: 2244
		Wmz = 307,
		// Token: 0x040008C5 RID: 2245
		DicomJpxColor = 390,
		// Token: 0x040008C6 RID: 2246
		DicomJpxGray = 389,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsDICOM">DICOM Format (DIC)</see>.
		///       </summary>
		// Token: 0x040008C7 RID: 2247
		DicomJ2kColor = 294,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsDICOM">DICOM Format (DIC)</see>.
		///       </summary>
		// Token: 0x040008C8 RID: 2248
		DicomJ2kGray = 293,
		// Token: 0x040008C9 RID: 2249
		DicomJlsColor = 384,
		// Token: 0x040008CA RID: 2250
		DicomJlsGray = 383,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsDICOM">DICOM Format (DIC)</see>.
		///       </summary>
		// Token: 0x040008CB RID: 2251
		DicomJpegColor = 128,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsDICOM">DICOM Format (DIC)</see>.
		///       </summary>
		// Token: 0x040008CC RID: 2252
		DicomJpegGray = 127,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsDICOM">DICOM Format (DIC)</see>.
		///       </summary>
		// Token: 0x040008CD RID: 2253
		DicomRleColor = 126,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsDICOM">DICOM Format (DIC)</see>.
		///       </summary>
		// Token: 0x040008CE RID: 2254
		DicomRleGray = 125,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsDICOM">DICOM Format (DIC)</see>.
		///       </summary>
		// Token: 0x040008CF RID: 2255
		DicomColor = 90,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsDICOM">DICOM Format (DIC)</see>.
		///       </summary>
		// Token: 0x040008D0 RID: 2256
		DicomGray = 89,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsFPX">Kodak Formats (PCD and FPX)</see>.
		///       </summary>
		// Token: 0x040008D1 RID: 2257
		FpxJpegQFactor = 83,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsFPX">Kodak Formats (PCD and FPX)</see>.
		///       </summary>
		// Token: 0x040008D2 RID: 2258
		FpxJpeg = 82,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsFPX">Kodak Formats (PCD and FPX)</see>.
		///       </summary>
		// Token: 0x040008D3 RID: 2259
		FpxSingleColor = 81,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsFPX">Kodak Formats (PCD and FPX)</see>.
		///       </summary>
		// Token: 0x040008D4 RID: 2260
		Fpx = 80,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsTXT">Text Format</see>. LEADTOOLS can load ASCII and Uncide text files as raster images. Refer to <see cref="T:Leadtools.Codecs.CodecsTxtLoadOptions" />.
		///       </summary>
		// Token: 0x040008D5 RID: 2261
		Txt = 316,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsPdfLeadMrc">PDF format with image segmentation using MRC</see>.
		///       </summary>
		// Token: 0x040008D6 RID: 2262
		PdfLeadMrc,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsRAW">LZW Image Data</see>. LEADTOOLS can save raw lzw compressed data.
		///       </summary>
		// Token: 0x040008D7 RID: 2263
		RawLzw = 178,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsTIFF">TIFF with JBIG2 compression</see>.
		///       </summary>
		// Token: 0x040008D8 RID: 2264
		TifJbig2 = 187,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsTIFF">TIFF with ABIC compression</see>.
		///       </summary>
		// Token: 0x040008D9 RID: 2265
		TifAbic = 186,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsIOCAFormat">IOCA with ABIC compression</see>.
		///       </summary>
		// Token: 0x040008DA RID: 2266
		IcaAbic = 190,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsABIC">Raw ABIC Format (ABIC)</see>.
		///       </summary>
		// Token: 0x040008DB RID: 2267
		Abic = 185,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsFax">Microsoft Fax (AWD)</see>.
		///       </summary>
		// Token: 0x040008DC RID: 2268
		Awd = 99,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsRTF">Rich Text Format (RTF)</see>.
		///       </summary>
		// Token: 0x040008DD RID: 2269
		RtfRaster = 305,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsKDC">Kodak Digital Camera Format (KDC) (50)</see>.
		///       </summary>
		// Token: 0x040008DE RID: 2270
		Kdc50 = 265,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsKDC">Kodak Digital Camera Format (KDC) (40)</see>.
		///       </summary>
		// Token: 0x040008DF RID: 2271
		Kdc40 = 264,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsKDC">Kodak Digital Camera Format (KDC) (120)</see>.
		///       </summary>
		// Token: 0x040008E0 RID: 2272
		Kdc120 = 263,
		// Token: 0x040008E1 RID: 2273
		Dxf = 58,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsFPX">PhotoCD (PCD)</see>.
		///       </summary>
		// Token: 0x040008E2 RID: 2274
		Pcd = 57,
		// Token: 0x040008E3 RID: 2275
		Drw = 136,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsKDC">Kodak Digital Camera Format (KDC)</see>.
		///       </summary>
		// Token: 0x040008E4 RID: 2276
		Kdc = 135,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsECW">Enhanced Compressed Wavelet Format (ECW)</see>.
		///       </summary>
		// Token: 0x040008E5 RID: 2277
		Ecw = 277,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsDCS">Kodak Professional Digital Camera System Format (DCS)</see>.
		///       </summary>
		// Token: 0x040008E6 RID: 2278
		Dcs = 266,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsDCR">Kodak Professional Digital Camera System Format (DCR)</see>.
		///       </summary>
		// Token: 0x040008E7 RID: 2279
		Dcr = 292,
		// Token: 0x040008E8 RID: 2280
		DwfTextAsPolyline = 297,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsCRW">AFP Format (AFP) IOCA MMR Compressed</see>.
		///       </summary>
		// Token: 0x040008E9 RID: 2281
		Crw = 296,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsJBIG2Format">JBIG2 (JB2)</see>.
		///       </summary>
		// Token: 0x040008EA RID: 2282
		Jbig2 = 183,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsPSDFormat">Photoshop 3.0 (PSD)</see>.
		///       </summary>
		// Token: 0x040008EB RID: 2283
		Psd = 76,
		// Token: 0x040008EC RID: 2284
		AfpIcaAbic = 191,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsAFP">AFP Format (AFP) IOCA MMR Compressed</see>.
		///       </summary>
		// Token: 0x040008ED RID: 2285
		AfpIcaIbmMmr = 313,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsAFP">AFP Format (AFP) IOCA Uncompressed</see>.
		///       </summary>
		// Token: 0x040008EE RID: 2286
		AfpIcaUncompressed = 312,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsAFP">AFP Format (AFP) IOCA Group4</see>.
		///       </summary>
		// Token: 0x040008EF RID: 2287
		AfpIcaG4 = 311,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsAFP">AFP Format (AFP) IOCA Group3 2 Dimensional</see>.
		///       </summary>
		// Token: 0x040008F0 RID: 2288
		AfpIcaG32Dim = 310,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsAFP">AFP Format (AFP) IOCA Group3 1 Dimensional</see>.
		///       </summary>
		// Token: 0x040008F1 RID: 2289
		AfpIcaG31Dim = 309,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsIFF">IFF (Amiga Interchange) (CAT uncompressed)</see>.
		///       </summary>
		// Token: 0x040008F2 RID: 2290
		IffCatUncompressed = 304,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsIFF">IFF (Amiga Interchange) (ILBM uncompressed)</see>.
		///       </summary>
		// Token: 0x040008F3 RID: 2291
		IffIlbmUncompressed = 303,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsSFF">Structured Fax File Format (SFF)</see>.
		///       </summary>
		// Token: 0x040008F4 RID: 2292
		Sff = 302,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsITG">IntergraphRLE (ITG) (CCITT Group 4 compressed)</see>.
		///       </summary>
		// Token: 0x040008F5 RID: 2293
		IntergraphCcittG4 = 301,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsEPS">PostScript Raster (Encapsulated PostScript)</see>.
		///       </summary>
		// Token: 0x040008F6 RID: 2294
		EpsPostscript = 300,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsKODAKCineon">Cineon Format (CIN)</see>.
		///       </summary>
		// Token: 0x040008F7 RID: 2295
		Cin = 298,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsCLP">Microsoft Windows Clipboard (CLP)(RLE compressed)</see>.
		///       </summary>
		// Token: 0x040008F8 RID: 2296
		ClpRle = 291,
		// Token: 0x040008F9 RID: 2297
		Dxf13 = 290,
		// Token: 0x040008FA RID: 2298
		Dxf12 = 58,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsSun">SUN Raster Format (RAS) (RLE)</see>.
		///       </summary>
		// Token: 0x040008FB RID: 2299
		RasRle = 288,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsTargaFormat">Truevision TGA (TARGA) (RLE)</see>.
		///       </summary>
		// Token: 0x040008FC RID: 2300
		TgaRle = 262,
		// Token: 0x040008FD RID: 2301
		Cmx = 261,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsSMP">SMP Format (SMP) (Group 4)</see>.
		///       </summary>
		// Token: 0x040008FE RID: 2302
		SmpG4 = 259,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsSMP">SMP Format (SMP) (Group 3 2-Dimensional)</see>.
		///       </summary>
		// Token: 0x040008FF RID: 2303
		SmpG32Dim = 258,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsSMP">SMP Format (SMP) (Group 3 1-Dimensional)</see>.
		///       </summary>
		// Token: 0x04000900 RID: 2304
		SmpG31Dim = 257,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsSMP">SMP Format (SMP)</see>.
		///       </summary>
		// Token: 0x04000901 RID: 2305
		Smp = 256,
		// Token: 0x04000902 RID: 2306
		Shp = 255,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsIOCAFormat">IOCA (ICA) (raw uncompressed)</see>.
		///       </summary>
		// Token: 0x04000903 RID: 2307
		RawIcaUncompressed = 254,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsIOCAFormat">IOCA (ICA) (uncompressed)</see>.
		///       </summary>
		// Token: 0x04000904 RID: 2308
		IcaUncompressed = 253,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsAFP">AFP Format (AFP)</see>.
		///       </summary>
		// Token: 0x04000905 RID: 2309
		Afp = 252,
		// Token: 0x04000906 RID: 2310
		Pcl = 251,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsSCT">Scitex Continuous Tone Format (SCT)</see>.
		///       </summary>
		// Token: 0x04000907 RID: 2311
		Sct = 250,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsPTOCA">PTOCA Format (PTOCA)</see>.
		///       </summary>
		// Token: 0x04000908 RID: 2312
		Ptoca = 249,
		// Token: 0x04000909 RID: 2313
		Svg = 247,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsPostScriptDoc">PostScript Document Format (PS)</see>.
		///       </summary>
		// Token: 0x0400090A RID: 2314
		Postscript = 222,
		// Token: 0x0400090B RID: 2315
		Nap = 181,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsTIFF">TIFF with LEAD ABC 1-bit compression</see>.
		///       </summary>
		// Token: 0x0400090C RID: 2316
		TifAbc = 180,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsTIFF">TIFF with LEAD 1-bit compression</see>.
		///       </summary>
		// Token: 0x0400090D RID: 2317
		TifLead1Bit = 175,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsTIFF">TIFF (GeoTIFF)</see>.
		///       </summary>
		// Token: 0x0400090E RID: 2318
		GeoTiff = 174,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsJPEGAndLEADCompressed">JPEG File Interchange Format (JFIF) (LAB 4-2-2)</see>.
		///       </summary>
		// Token: 0x0400090F RID: 2319
		JpegLab422 = 173,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsJPEGAndLEADCompressed">JPEG File Interchange Format (JFIF) (LAB 4-1-1)</see>.
		///       </summary>
		// Token: 0x04000910 RID: 2320
		JpegLab411 = 172,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsJPEGAndLEADCompressed">JPEG File Interchange Format (JFIF) (LAB)</see>.
		///       </summary>
		// Token: 0x04000911 RID: 2321
		JpegLab = 171,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsWBMP">Wireless Bitmap Format (WBMP)</see>.
		///       </summary>
		// Token: 0x04000912 RID: 2322
		Wbmp = 170,
		// Token: 0x04000913 RID: 2323
		Gerber = 169,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsTIFF">TIFF with LEAD MRC compression</see>.
		///       </summary>
		// Token: 0x04000914 RID: 2324
		TifLeadMrc = 315,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsTIFF">TIFF with standard MRC compression</see>.
		///       </summary>
		// Token: 0x04000915 RID: 2325
		TifMrc = 177,
		/// <summary>
		///   <see cref="T:L.Topics.LeadMrcFmt">LEADTOOLS MRC format</see>.
		///       </summary>
		// Token: 0x04000916 RID: 2326
		LeadMrc = 314,
		/// <summary>
		///   <see cref="T:L.Topics.MrcT44Fmt">Standard MRC T44 format</see>.
		///       </summary>
		// Token: 0x04000917 RID: 2327
		Mrc = 168,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsTIFF">TIFF with LEAD Wavelet CMW compression</see>.
		///       </summary>
		// Token: 0x04000918 RID: 2328
		TifCmw = 167,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsTIFF">TIFF with JPEG 2000 compression</see>.
		///       </summary>
		// Token: 0x04000919 RID: 2329
		TifJ2k = 166,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsJPEGAndLEADCompressed">LEAD CMW</see>.
		///       </summary>
		// Token: 0x0400091A RID: 2330
		Cmw = 165,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsJPEGAndLEADCompressed">J2K – Lossy or Lossless</see>.
		///       </summary>
		// Token: 0x0400091B RID: 2331
		J2k = 164,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsJPEGAndLEADCompressed">JP2 – Lossy or Lossless</see>.
		///       </summary>
		// Token: 0x0400091C RID: 2332
		Jp2 = 163,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsRAW">Raw Image Data</see> (CCITT compressed). LEADTOOLS can load and save raw compressed or uncompressed data.
		///       </summary>
		// Token: 0x0400091D RID: 2333
		RawCcitt = 162,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsFax">FAX Group 3 (1 Dimensional) - with no EOL</see>.
		///       </summary>
		// Token: 0x0400091E RID: 2334
		FaxG31DimNoEol = 162,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsRAW">Raw Image Data</see> (JPEG compressed).
		///       </summary>
		// Token: 0x0400091F RID: 2335
		RawJpeg = 161,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsRAW">Raw Image Data</see> (Packbits compressed). LEADTOOLS can load and save raw compressed or uncompressed data.
		///       </summary>
		// Token: 0x04000920 RID: 2336
		RawPackBits = 160,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsRAW">Raw Image Data</see> (BitField compressed). LEADTOOLS can load and save raw compressed or uncompressed data.
		///       </summary>
		// Token: 0x04000921 RID: 2337
		RawBitfields = 159,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsRAW">Raw Image Data</see> (RLE 8-bit).LEADTOOLS can load and save raw compressed or uncompressed data.
		///       </summary>
		// Token: 0x04000922 RID: 2338
		RawRle8 = 158,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsRAW">Raw Image Data</see> (RLE 4-bit). LEADTOOLS can load and save raw compressed or uncompressed data.
		///       </summary>
		// Token: 0x04000923 RID: 2339
		RawRle4 = 157,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsRAW">Raw Image Data</see>. LEADTOOLS can load and save raw compressed or uncompressed data.
		///       </summary>
		// Token: 0x04000924 RID: 2340
		RawRgb = 156,
		/// <summary>
		///       Unsupported.
		///       </summary>
		// Token: 0x04000925 RID: 2341
		TifCustom = 155,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsRAW">Raw Image Data</see>. LEADTOOLS can load and save raw compressed or uncompressed data.
		///       </summary>
		// Token: 0x04000926 RID: 2342
		Raw = 153,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsPDF">Portable Document Format (PDF) (CMYK data - LZW Compression)</see>.
		///       </summary>
		// Token: 0x04000927 RID: 2343
		RasPdfLzwCmyk = 334,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsPDF">Portable Document Format (PDF) (CMYK data)</see>.
		///       </summary>
		// Token: 0x04000928 RID: 2344
		RasPdfCmyk = 333,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsPDF">Portable Document Format (PDF) (JBIG2 Compression)</see>.
		///       </summary>
		// Token: 0x04000929 RID: 2345
		RasPdfJbig2 = 188,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsPDF">Portable Document Format (PDF) (LZW Compression)</see>.
		///       </summary>
		// Token: 0x0400092A RID: 2346
		RasPdfLzw = 179,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsPDF">Portable Document Format (PDF) (JPEG 4-1-1)</see>.
		///       </summary>
		// Token: 0x0400092B RID: 2347
		RasPdfJpeg411 = 152,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsPDF">Portable Document Format (PDF) (JPEG 4-2-2)</see>.
		///       </summary>
		// Token: 0x0400092C RID: 2348
		RasPdfJpeg422 = 151,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsPDF">Portable Document Format (PDF) (JPEG)</see>.
		///       </summary>
		// Token: 0x0400092D RID: 2349
		RasPdfJpeg = 150,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsPDF">Portable Document Format (PDF) (Group 4)</see>.
		///       </summary>
		// Token: 0x0400092E RID: 2350
		RasPdfG4 = 149,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsPDF">Portable Document Format (PDF) (Group 3 2-Dimensional)</see>.
		///       </summary>
		// Token: 0x0400092F RID: 2351
		RasPdfG32Dim = 148,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsPDF">Portable Document Format (PDF) (Group 3 1-Dimensional)</see>.
		///       </summary>
		// Token: 0x04000930 RID: 2352
		RasPdfG31Dim = 147,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsPDF">Adobe Portable Document Format (PDF)</see>.
		///       </summary>
		// Token: 0x04000931 RID: 2353
		RasPdf = 146,
		// Token: 0x04000932 RID: 2354
		Dwf = 145,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsSGI">Silicon Graphics Image Format (SGI) (RLE)</see>.
		///       </summary>
		// Token: 0x04000933 RID: 2355
		SgiRle = 143,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsSGI">Silicon Graphics Image Format (SGI)</see>.
		///       </summary>
		// Token: 0x04000934 RID: 2356
		Sgi = 142,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsTIFF">TIFF (Unknown image data)</see>.
		///       </summary>
		// Token: 0x04000935 RID: 2357
		TifUnknown = 141,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsTIFF">TIFF (with JBIG compression)</see>.
		///       </summary>
		// Token: 0x04000936 RID: 2358
		TifJbig = 139,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsTIFF">TIFF (with LEAD CMP compression)</see>.
		///       </summary>
		// Token: 0x04000937 RID: 2359
		TifCmp = 138,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsFLC">Flic Animation (FLC)</see>.
		///       </summary>
		// Token: 0x04000938 RID: 2360
		Flc = 134,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsXWD">X Window Dump (XWD 11)</see>.
		///       </summary>
		// Token: 0x04000939 RID: 2361
		Xwd11 = 133,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsXWD">X Window Dump (XWD 10)</see>.
		///       </summary>
		// Token: 0x0400093A RID: 2362
		Xwd10 = 132,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsFax">CALS Raster (Type 3)</see>.
		///       </summary>
		// Token: 0x0400093B RID: 2363
		Cals3 = 131,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsFax">CALS Raster (Type 2)</see>.
		///       </summary>
		// Token: 0x0400093C RID: 2364
		Cals2 = 130,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsFax">CALS Raster (Type 4)</see>.
		///       </summary>
		// Token: 0x0400093D RID: 2365
		Cals4 = 129,
		// Token: 0x0400093E RID: 2366
		Dwg = 124,
		// Token: 0x0400093F RID: 2367
		IntergraphVector = 123,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsITG">IntergraphRLE (ITG) (RLE compressed)</see>.
		///       </summary>
		// Token: 0x04000940 RID: 2368
		IntergraphRle = 122,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsFax">LaserView LaserData</see>.
		///       </summary>
		// Token: 0x04000941 RID: 2369
		LaserData = 121,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsWindowsAnimatedCursorFormat">Windows Animated Cursor (ANI)</see>.
		///       </summary>
		// Token: 0x04000942 RID: 2370
		Ani = 119,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsIOCAFormat">IOCA (ICA) (Raw MMR Compressed)</see>.
		///       </summary>
		// Token: 0x04000943 RID: 2371
		RawIcaIbmMmr = 118,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsIOCAFormat">IOCA (ICA) (MMR Compressed)</see>.
		///       </summary>
		// Token: 0x04000944 RID: 2372
		IcaIbmMmr = 117,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsWindowsMetafileFormats">Windows Enhanced Metafile (EMF)</see>.
		///       </summary>
		// Token: 0x04000945 RID: 2373
		Emf = 116,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsJBIGFormat">JBIG (JBG)</see>.
		///       </summary>
		// Token: 0x04000946 RID: 2374
		Jbig = 115,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsCLP">Microsoft Windows Clipboard (CLP)</see>.
		///       </summary>
		// Token: 0x04000947 RID: 2375
		Clp = 114,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsXWD">X Window Dump (XWD)</see>.
		///       </summary>
		// Token: 0x04000948 RID: 2376
		Xwd = 113,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsIFF">IFF (Amiga Interchange) (CAT)</see>.
		///       </summary>
		// Token: 0x04000949 RID: 2377
		IffCat = 112,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsIFF">IFF (Amiga Interchange) (ILBM)</see>.
		///       </summary>
		// Token: 0x0400094A RID: 2378
		IffIlbm = 111,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsXBitMap">XWindows BitMap (XBM)</see>.
		///       </summary>
		// Token: 0x0400094B RID: 2379
		Xbm = 110,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsXPicMapFormat">XPM Window PixMap</see>.
		///       </summary>
		// Token: 0x0400094C RID: 2380
		Xpm = 109,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsCUT">Dr. Halo</see>.
		///       </summary>
		// Token: 0x0400094D RID: 2381
		Cut = 108,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsPortableBitmapUtilities">PPM Binary</see>.
		///       </summary>
		// Token: 0x0400094E RID: 2382
		PpmBinary = 107,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsPortableBitmapUtilities">PPM Ascii</see>.
		///       </summary>
		// Token: 0x0400094F RID: 2383
		PpmAscii = 106,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsPortableBitmapUtilities">PPGM Binary</see>.
		///       </summary>
		// Token: 0x04000950 RID: 2384
		PgmBinary = 105,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsPortableBitmapUtilities">PGM Ascii</see>.
		///       </summary>
		// Token: 0x04000951 RID: 2385
		PgmAscii = 104,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsPortableBitmapUtilities">PBM Binary</see>.
		///       </summary>
		// Token: 0x04000952 RID: 2386
		PbmBinary = 103,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsPortableBitmapUtilities">PBM Ascii</see>.
		///       </summary>
		// Token: 0x04000953 RID: 2387
		PbmAscii = 102,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsExifFormats">Exif (JPEG 4-1-1)</see>.
		///       </summary>
		// Token: 0x04000954 RID: 2388
		ExifJpeg411 = 101,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsExifFormats">Exif (JPEG 4-2-2)</see>. This is the same as <see cref="T:Leadtools.RasterImageFormat">RasterImageFormat.ExifJpeg422</see>.
		///       </summary>
		// Token: 0x04000955 RID: 2389
		ExifJpeg = 98,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsExifFormats">Exif (JPEG 4-2-2)</see>.
		///       </summary>
		// Token: 0x04000956 RID: 2390
		ExifJpeg422 = 98,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsExifFormats">Exif (YCC)</see>.
		///       </summary>
		// Token: 0x04000957 RID: 2391
		ExifYcc = 97,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsExifFormats">Exif</see>.
		///       </summary>
		// Token: 0x04000958 RID: 2392
		Exif = 96,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsTIFF">TIFF Packbits (YCC)</see>.
		///       </summary>
		// Token: 0x04000959 RID: 2393
		TifPackbitsYcc = 95,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsTIFF">TIFF LZW YCC</see>.
		///       </summary>
		// Token: 0x0400095A RID: 2394
		TifLzwYcc = 94,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsTIFF">TIFF YCC</see>.
		///       </summary>
		// Token: 0x0400095B RID: 2395
		TifYcc = 93,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsIconsAndCursors">Windows Cursor (CUR)</see>.
		///       </summary>
		// Token: 0x0400095C RID: 2396
		WinCur = 92,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsIconsAndCursors">Windows Icon (ICO)</see>.
		///       </summary>
		// Token: 0x0400095D RID: 2397
		WinIco = 91,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsTIFF">TIFF with embedded DXF</see>.
		///       </summary>
		// Token: 0x0400095E RID: 2398
		TifDxf = 140,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsTIFF">TIFF Packbits (CMYK)</see>.
		///       </summary>
		// Token: 0x0400095F RID: 2399
		TifPackBitsCmyk = 88,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsTIFF">TIFF Packbits</see>.
		///       </summary>
		// Token: 0x04000960 RID: 2400
		TifPackBits = 87,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsTIFF">TIFF LZW (CMYK)</see>.
		///       </summary>
		// Token: 0x04000961 RID: 2401
		TifLzwCmyk = 86,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsTIFF">TIFF CMYK (With CMYK colorspace)</see>.
		///       </summary>
		// Token: 0x04000962 RID: 2402
		TifCmyk = 85,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatBMPFormats">Bitmap (BMP) (With RLE)</see>.
		///       </summary>
		// Token: 0x04000963 RID: 2403
		BmpRle = 84,
		// Token: 0x04000964 RID: 2404
		RawIcaAbic = 184,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsIOCAFormat">IOCA (ICA) (Group 4)</see>.
		///       </summary>
		// Token: 0x04000965 RID: 2405
		RawIcaG4 = 79,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsIOCAFormat">IOCA (ICA) (Group 3 2Dimensional)</see>.
		///       </summary>
		// Token: 0x04000966 RID: 2406
		RawIcaG32Dim = 78,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsIOCAFormat">IOCA (ICA) (Group 3 1Dimensional)</see>.
		///       </summary>
		// Token: 0x04000967 RID: 2407
		RawIcaG31Dim = 77,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsPNGFormat">PNG (Portable Network Graphics)</see>.
		///       </summary>
		// Token: 0x04000968 RID: 2408
		Png = 75,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatBMPFormats">OS/2 Bitmap (OS/2 BMP)</see>.
		///       </summary>
		// Token: 0x04000969 RID: 2409
		Os22 = 74,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsIOCAFormat">IOCA (ICA) (Group 4)</see>.
		///       </summary>
		// Token: 0x0400096A RID: 2410
		IcaG4 = 73,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsIOCAFormat">IOCA (ICA) (2 Dimensional)</see>.
		///       </summary>
		// Token: 0x0400096B RID: 2411
		IcaG32Dim = 72,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsIOCAFormat">IOCA (ICA) (1 Dimensional)</see>.
		///       </summary>
		// Token: 0x0400096C RID: 2412
		IcaG31Dim = 71,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsFax">WinFax Group 4</see>.
		///       </summary>
		// Token: 0x0400096D RID: 2413
		WfxG4 = 70,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsFax">WinFax Group 3 (1 Dimensional)</see>.
		///       </summary>
		// Token: 0x0400096E RID: 2414
		WfxG31Dim = 69,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsFax">FAX Group 4</see>.
		///       </summary>
		// Token: 0x0400096F RID: 2415
		FaxG4 = 68,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsFax">FAX Group 3 (2 Dimensional)</see>.
		///       </summary>
		// Token: 0x04000970 RID: 2416
		FaxG32Dim = 67,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsFax">FAX Group 3 (1 Dimensional)</see>.
		///       </summary>
		// Token: 0x04000971 RID: 2417
		FaxG31Dim = 66,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsEPS">PostScript Raster WMF(Encapsulated PostScript WMF)</see>.
		///       </summary>
		// Token: 0x04000972 RID: 2418
		EpsWmf = 64,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsEPS">PostScript Raster TIFF (Encapsulated PostScript TIFF)</see>.
		///       </summary>
		// Token: 0x04000973 RID: 2419
		EpsTiff = 63,
		// Token: 0x04000974 RID: 2420
		Cgm = 62,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsFLC">Flic Animation (FLI)</see>.
		///       </summary>
		// Token: 0x04000975 RID: 2421
		Fli = 61,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsSun">SUN Raster Format (RAS)</see>.
		///       </summary>
		// Token: 0x04000976 RID: 2422
		Ras = 55,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsWPG">WordPerfect (WPG)</see>.
		///       </summary>
		// Token: 0x04000977 RID: 2423
		Wpg = 54,
		/// <summary>
		///   <see cref="T:L.Topics.Miscellaneous1BitFormats">Microsoft Paint (MSP)</see>.
		///       </summary>
		// Token: 0x04000978 RID: 2424
		Msp = 53,
		/// <summary>
		///   <see cref="T:L.Topics.Miscellaneous1BitFormats">GEM Image (IMG)</see>.
		///       </summary>
		// Token: 0x04000979 RID: 2425
		Img = 52,
		/// <summary>
		///   <see cref="T:L.Topics.Miscellaneous1BitFormats">MacPaint (MAC)</see>.
		///       </summary>
		// Token: 0x0400097A RID: 2426
		Mac = 51,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsFax">CALS Raster (Type 1)</see>.
		///       </summary>
		// Token: 0x0400097B RID: 2427
		Cals = 50,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsABC">LEAD Advanced Bitonal Compression</see>.
		///       </summary>
		// Token: 0x0400097C RID: 2428
		Abc = 32,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsFax">TIFF CCITT Group4 two dimensions 4</see>.
		///       </summary>
		// Token: 0x0400097D RID: 2429
		CcittGroup4 = 29,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsFax">TIFF CCITT Group3 two dimensions</see>.
		///       </summary>
		// Token: 0x0400097E RID: 2430
		CcittGroup32Dim = 28,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsFax">TIFF CCITT Group 3 (1 Dimensional)</see>.
		///       </summary>
		// Token: 0x0400097F RID: 2431
		CcittGroup31Dim = 27,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsLEAD1BitFormat">LEAD 1-bit lossless format</see>.
		///       </summary>
		// Token: 0x04000980 RID: 2432
		Lead1Bit = 26,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsFax">TIFF CCITT</see>.
		///       </summary>
		// Token: 0x04000981 RID: 2433
		Ccitt = 25,
		// Token: 0x04000982 RID: 2434
		TifJpegCmyk422 = 396,
		// Token: 0x04000983 RID: 2435
		TifJpegCmyk411 = 395,
		// Token: 0x04000984 RID: 2436
		TifJpegCmyk = 394,
		// Token: 0x04000985 RID: 2437
		JpegCmyk422 = 393,
		// Token: 0x04000986 RID: 2438
		JpegCmyk411 = 392,
		// Token: 0x04000987 RID: 2439
		JpegCmyk = 391,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsTIFF">TIFF with JPEG compression</see>.
		///       </summary>
		// Token: 0x04000988 RID: 2440
		TifJpeg422 = 24,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsJPEGAndLEADCompressed">JPEG File Interchange Format (4-2-2)</see>.
		///       </summary>
		// Token: 0x04000989 RID: 2441
		Jpeg422 = 23,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsTIFF">TIFF with JPEG compression</see>.
		///       </summary>
		// Token: 0x0400098A RID: 2442
		TifJpeg411 = 22,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsJPEGAndLEADCompressed">JPEG File Interchange Format (4-1-1)</see>.
		///       </summary>
		// Token: 0x0400098B RID: 2443
		Jpeg411 = 21,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsTIFF">TIFF with LZW Compression</see>.
		///       </summary>
		// Token: 0x0400098C RID: 2444
		TifLzw = 17,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsEPS">PostScript Raster (Encapsulated PostScript)</see>.
		///       </summary>
		// Token: 0x0400098D RID: 2445
		Eps = 16,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsWindowsMetafileFormats">Windows Metafile (WMF)</see>.
		///       </summary>
		// Token: 0x0400098E RID: 2446
		Wmf = 15,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatBMPFormats">OS/2 Bitmap (OS/2 BMP)</see>.
		///       </summary>
		// Token: 0x0400098F RID: 2447
		Os2 = 14,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsTIFF">TIFF with JPEG compression</see>.
		///       </summary>
		// Token: 0x04000990 RID: 2448
		TifJpeg = 11,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsJPEGAndLEADCompressed">JPEG File Interchange Format (JFIF) (RGB)</see>.
		///       </summary>
		// Token: 0x04000991 RID: 2449
		JpegRgb = 182,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsJPEGAndLEADCompressed">JPEG File Interchange Format (JFIF)</see>.
		///       </summary>
		// Token: 0x04000992 RID: 2450
		Jpeg = 10,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatBMPFormats">Bitmap (BMP)</see>.
		///       </summary>
		// Token: 0x04000993 RID: 2451
		Bmp = 6,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsJPEGAndLEADCompressed">LEAD Compressed (CMP)</see>.
		///       </summary>
		// Token: 0x04000994 RID: 2452
		Cmp = 5,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsTargaFormat">Truevision TGA (TARGA)</see>.
		///       </summary>
		// Token: 0x04000995 RID: 2453
		Tga = 4,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsTIFF">TIFF (Tagged Image File Format)</see>.
		///       </summary>
		// Token: 0x04000996 RID: 2454
		Tif = 3,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsGif">GIF</see>.
		///       </summary>
		// Token: 0x04000997 RID: 2455
		Gif = 2,
		/// <summary>
		///   <see cref="T:L.Topics.FileFormatsPCXFormats">ZSoft PCX</see>.
		///       </summary>
		// Token: 0x04000998 RID: 2456
		Pcx = 1
	}
}
