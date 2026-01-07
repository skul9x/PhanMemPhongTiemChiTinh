using System;

namespace Leadtools.Codecs
{
	/// <summary>Provides extra options for loading and saving JPEG 2000 and LEAD CMW images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <remarks>
	///   <p>The JPEG2000 image format offers both superior compression performance and robust file 
	///       handling. Some J2K options can have a direct impact on compression performance, while others 
	///       primarily affect resulting file size. Notes on Advanced options continue below.</p>
	///   <p>Main options (listed above) include:</p>
	///   <ul>
	///     <li>
	///       <p>Color Transforms</p>
	///     </li>
	///     <li>
	///       <p>Compression Settings</p>
	///     </li>
	///     <li>
	///       <p>Multiple resolution representation (Wavelet Decomposition Level)</p>
	///     </li>
	///     <li>
	///       <p>Random codestream access and processing (Progression Order)</p>
	///     </li>
	///     <li>
	///       <p>Progressive transmission (Advanced)</p>
	///     </li>
	///     <li>
	///       <p>Tile Size</p>
	///     </li>
	///     <li>
	///       <p>Error resilience for transmission in noisy environments, such as wireless and the 
	///       Internet.</p>
	///     </li>
	///     <li>
	///       <p>Region-of-Interest coding.</p>
	///     </li>
	///   </ul>
	///   <strong>
	///     <p>Using this structure with LEAD CMW (Cmw) or TIFF with LEAD Wavelet CMW compression (TifCmw) files</p>
	///   </strong>
	///   <p>When using this structure with Cmw or TifCmw files, only the following data 
	///       properties are required:</p>
	///   <p>
	///     <see cref="P:Leadtools.Codecs.CodecsJpeg2000SaveOptions.CompressionControl" />
	///   </p>
	///   <p>
	///     <see cref="P:Leadtools.Codecs.CodecsJpeg2000SaveOptions.CompressionRatio" />
	///   </p>
	///   <p>
	///     <see cref="P:Leadtools.Codecs.CodecsJpeg2000SaveOptions.TargetFileSize" />
	///   </p>
	///   <p>
	///     <see cref="P:Leadtools.Codecs.CodecsJpeg2000SaveOptions.ProgressingOrder" />
	///   </p>
	///   <p>The resulting file size/ compression ratio can be determined in several ways. Depending on 
	///       the value set in the CompressionControl property, the user can set the size of the target file, the 
	///       actual compression ratio to use during compression or the quality factor to use during compression. 
	///       If the 
	///       <see cref="P:Leadtools.Codecs.CodecsJpeg2000SaveOptions.CompressionControl" /> property is set to Ratio, 
	///       then the compression used is based on the 
	///       compression ratio in the <see cref="P:Leadtools.Codecs.CodecsJpeg2000SaveOptions.CompressionRatio" /> property. If the 
	///       <see cref="P:Leadtools.Codecs.CodecsJpeg2000SaveOptions.CompressionControl" /> property is set to 
	///       TargetSize, the compression used is based on the desired target file size in the 
	///       <see cref="P:Leadtools.Codecs.CodecsJpeg2000SaveOptions.TargetFileSize" /> property. If the 
	///       <see cref="P:Leadtools.Codecs.CodecsJpeg2000SaveOptions.CompressionControl" /> property is set to QualityFactor, then the
	///       compression used is based on the QualityFactor passed to the Save functions.</p>
	///   <strong>
	///     <p>Lossless Compression</p>
	///   </strong>
	///   <p>For lossless compression, set the <see cref="P:Leadtools.Codecs.CodecsJpeg2000SaveOptions.CompressionControl" /> property to Lossless.</p>
	///   <strong>
	///     <p>Lossy Compression Quantization</p>
	///   </strong>
	///   <p>There are two types of quantization for Lossy compression: Scalar Derived Quantization and 
	///       Scalar Expounded Quantization.</p>
	///   <p>The exponent/mantissa pairs are either signaled in the codestream for every sub-band 
	///       (expounded quantization) or else signaled only for the Low Pass sub-band and derived for all other 
	///       sub-bands (derived quantization). In the case of derived quantization, all exponent/mantissa pairs 
	///       are derived from the single exponent/mantissa pair corresponding to the Low pass sub-band.</p>
	///   <p>The quantization step size for a sub-band is calculated from the dynamic range of the 
	///       sub-band using the following equation, where R = bpp for the sub-band:</p>
	///   <p>
	///     <code>Quantization Step = (2 (R - Exponent) ) * [1 + (Mantissa / 2048)]</code>
	///   </p>
	///   <p>If the value of the <see cref="P:Leadtools.Codecs.CodecsJpeg2000SaveOptions.CompressionControl" /> property is Ratio, QualityFactor or 
	///       TargetSize, and the value of the 
	///       <see cref="P:Leadtools.Codecs.CodecsJpeg2000SaveOptions.AlphaChannelLossless" /> property is true, 
	///       the compressed J2K/JP2 
	///       file will have three lossy components (red, green and blue), in addition to the lossless alpha 
	///       component.</p>
	///   <p>If the value of the 
	///       <see cref="P:Leadtools.Codecs.CodecsJpeg2000SaveOptions.CompressionControl" /> property is Lossless, the value of 
	///       <see cref="P:Leadtools.Codecs.CodecsJpeg2000SaveOptions.AlphaChannelLossless" /> will be ignored and all the components will be lossless.</p>
	///   <p>The alpha channel can be dithered using <see cref="T:Leadtools.ImageProcessing.ColorResolutionCommand" /> and 
	///       <see cref="T:Leadtools.ImageProcessing.Color.DynamicBinaryCommand" /> externally, and before saving 
	///       a J2K/JP2 file, in case a better alpha channel quality is desired.</p>
	///   <strong>
	///     <p>Tile and Canvas Settings</p>
	///   </strong>
	///   <p>The values of the <see cref="P:Leadtools.Codecs.CodecsJpeg2000SaveOptions.ImageAreaHorizontalOffset" />, 
	///       <see cref="P:Leadtools.Codecs.CodecsJpeg2000SaveOptions.ImageAreaVerticalOffset" />, 
	///       <see cref="P:Leadtools.Codecs.CodecsJpeg2000SaveOptions.ReferenceTileHeight" />, 
	///       <see cref="P:Leadtools.Codecs.CodecsJpeg2000SaveOptions.ReferenceTileWidth" />, 
	///       <see cref="P:Leadtools.Codecs.CodecsJpeg2000SaveOptions.TileHorizontalOffset" /> and 
	///       <see cref="P:Leadtools.Codecs.CodecsJpeg2000SaveOptions.TileVerticalOffset" /> properties are 
	///       used to create tiles within the image. Arbitrary tile sizes are allowed. All tiles are the same 
	///       size, except for the border tiles. Each tile can be compressed individually. This can decrease 
	///       memory usage while the program is running, but can also generate artifacts at the edges of the 
	///       tiles. Artifacts generally increase as the size of the tile decreases. By default, there is one 
	///       tile that contains the entire image.</p>
	///   <p>The reference grid is a rectangular grid of points with the indices from (0, 0) to (Xsiz-1, 
	///       Ysiz-1). An "image area" is defined on the reference grid by the dimensional parameters, (Xsiz, 
	///       Ysiz) and (XOsiz, YOsiz). The various parameters defining the reference grid appear in the 
	///       figures below. </p>
	///   <p>Specifically, the image area on the reference grid is defined by its upper left hand 
	///       reference grid point at location (XOsiz, YOsiz), and its lower right hand reference grid point at 
	///       location (Xsiz-1, Ysiz-1).</p>
	///   <p>
	///     <img src="J2KCanvas.gif" />
	///   </p>
	///   <p>
	///     <img src="J2KTile.gif" />
	///   </p>
	///   <list type="table">
	///     <listheader>
	///       <term>Property Name</term>
	///       <description>Label In Diagram</description>
	///     </listheader>
	///     <item>
	///       <term>ImageAreaHorizontalOffset</term>
	///       <description>XOsiz</description>
	///     </item>
	///     <item>
	///       <term>ImageAreaVerticalOffset</term>
	///       <description>YOsiz</description>
	///     </item>
	///     <item>
	///       <term>ReferenceTileHeight</term>
	///       <description>XTsiz</description>
	///     </item>
	///     <item>
	///       <term>ReferenceTileWidth</term>
	///       <description>YTsiz</description>
	///     </item>
	///     <item>
	///       <term>TileHorizontalOffset</term>
	///       <description>XTOsiz</description>
	///     </item>
	///     <item>
	///       <term>TileVerticalOffset</term>
	///       <description>YTOsiz</description>
	///     </item>
	///   </list>
	///   <strong>
	///     <p>Progression Order</p>
	///   </strong>
	///   <p>For a given tile-part, the packets contain all compressed image data from a specific layer, 
	///       a specific component, a specific resolution level, and a specific precinct. The order in which 
	///       these packets are found in the codestream is called the progression order. Use the 
	///       <see cref="P:Leadtools.Codecs.CodecsJpeg2000SaveOptions.ProgressingOrder" /> property to set the progression order. The ProgressingOrder property 
	///       uses the <see cref="T:Leadtools.Codecs.CodecsJpeg2000ProgressionsOrder" /> enumeration to specify the progression
	///       The ordering of the 
	///       packets can progress along four axes: layer, component, resolution and position. The following progressions
	///       can be specified:</p>
	///   <ol>
	///     <li>
	///       <p>
	///         <strong>LayerResolutionComponentPosition.</strong> A progression of this type might be useful 
	///               when low sample accuracy is most desirable, but 
	///               information is needed for all components.</p>
	///     </li>
	///     <li>
	///       <p>
	///         <strong>ResolutionLayerComponentPosition.</strong> A progression of this type might 
	///               be useful in providing low-resolution level versions of all 
	///               image components.</p>
	///     </li>
	///     <li>
	///       <p>
	///         <strong>ResolutionPositionComponentLayer.</strong> A 
	///               progression of this type might be useful in providing low-resolution level versions of all image 
	///               components at a particular spatial location.</p>
	///     </li>
	///     <li>
	///       <p>
	///         <strong>PositionComponentResolutionLayer.</strong> A progression of this type 
	///               might be useful in providing high sample accuracy for a 
	///               particular spatial location in all components.</p>
	///     </li>
	///     <li>
	///       <p>
	///         <strong>ComponentPositionResolutionLayer.</strong> A progression of this 
	///               type might be useful in providing high accuracy for a particular 
	///               spatial location in a particular image component.</p>
	///     </li>
	///   </ol>
	///   <p>For more information, refer to:</p>
	///   <p>
	///     <a href="http://www.jpeg.org/public/wg1n1861.pdf">ISO/IEC JTC1/SC29/WG1 N1861: Coding of 
	///       Still Pictures</a>
	///   </p>
	/// </remarks>
	/// <seealso cref="T:L.Topics.ProgrammingWithJpeg2000Features">Programming With JPEG 2000 Features</seealso>
	/// <example>
	///   <para />
	///   <code lang="VB">      Public Sub CodecsJpeg2000OptionsExample()
	///    Dim codecs As RasterCodecs = New RasterCodecs()
	///
	///    Dim srcFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1.j2k")
	///
	///    'Setting the Jpeg2000 load options.
	///    codecs.Options.Jpeg2000.Load.J2kResolution = New LeadSize(800, 800)
	///    codecs.Options.Jpeg2000.Load.Jp2Resolution = New LeadSize(800, 800)
	///
	///    'loading a Jpeg2000 image.
	///    Dim srcImage As RasterImage = codecs.Load(srcFileName)
	///
	///    'Setting the Jpeg2000 save options 
	///    codecs.Options.Jpeg2000.Save.CodeBlockHeight = 32
	///    codecs.Options.Jpeg2000.Save.CodeBlockWidth = 32
	///    codecs.Options.Jpeg2000.Save.CompressionControl = CodecsJpeg2000CompressionControl.Ratio
	///    codecs.Options.Jpeg2000.Save.CompressionRatio = 15.0F
	///    codecs.Options.Jpeg2000.Save.DecompositionLevels = 5
	///    codecs.Options.Jpeg2000.Save.DerivedBaseExponent = 8
	///    codecs.Options.Jpeg2000.Save.DerivedBaseMantissa = 2
	///    codecs.Options.Jpeg2000.Save.DerivedQuantization = True
	///    codecs.Options.Jpeg2000.Save.ErrorResilienceSymbol = False
	///    codecs.Options.Jpeg2000.Save.GuardBits = 4
	///    codecs.Options.Jpeg2000.Save.ImageAreaHorizontalOffset = 0
	///    codecs.Options.Jpeg2000.Save.ImageAreaVerticalOffset = 0
	///    codecs.Options.Jpeg2000.Save.PredictableTermination = False
	///    codecs.Options.Jpeg2000.Save.ProgressingOrder = CodecsJpeg2000ProgressionsOrder.PositionComponentResolutionLayer
	///    codecs.Options.Jpeg2000.Save.ReferenceTileHeight = 240
	///    codecs.Options.Jpeg2000.Save.ReferenceTileWidth = 480
	///    codecs.Options.Jpeg2000.Save.RegionOfInterest = CodecsJpeg2000RegionOfInterest.UseLeadRegion
	///    codecs.Options.Jpeg2000.Save.RegionOfInterestRectangle = New LeadRect(0, 0, 0, 0)
	///    codecs.Options.Jpeg2000.Save.ResetContextOnBoundaries = False
	///    codecs.Options.Jpeg2000.Save.SelectiveAcBypass = False
	///    codecs.Options.Jpeg2000.Save.TargetFileSize = 10240
	///    codecs.Options.Jpeg2000.Save.TerminationOnEachPass = False
	///    codecs.Options.Jpeg2000.Save.TileHorizontalOffset = 0
	///    codecs.Options.Jpeg2000.Save.TileVerticalOffset = 0
	///    codecs.Options.Jpeg2000.Save.UseColorTransform = True
	///    codecs.Options.Jpeg2000.Save.UseEphMarker = False
	///    codecs.Options.Jpeg2000.Save.UseRegionOfInterest = False
	///    codecs.Options.Jpeg2000.Save.UseSopMarker = False
	///    codecs.Options.Jpeg2000.Save.VerticallyCausalContext = False
	///
	///    'Save the first sample.
	///    codecs.Save(srcImage, Path.Combine(LEAD_VARS.ImagesDir, "Image1_test.j2k"), RasterImageFormat.J2k, srcImage.BitsPerPixel)
	///
	///    'changing some of the Jpeg2000 save options
	///    codecs.Options.Jpeg2000.Save.CodeBlockHeight = 4
	///    codecs.Options.Jpeg2000.Save.CodeBlockWidth = 8
	///    codecs.Options.Jpeg2000.Save.CompressionRatio = 23.0F
	///    codecs.Options.Jpeg2000.Save.DecompositionLevels = 6
	///    codecs.Options.Jpeg2000.Save.DerivedBaseMantissa = 2
	///    codecs.Options.Jpeg2000.Save.ReferenceTileHeight = 320
	///    codecs.Options.Jpeg2000.Save.ReferenceTileWidth = 320
	///    codecs.Options.Jpeg2000.Save.UseEphMarker = True
	///    codecs.Options.Jpeg2000.Save.ProgressingOrder = CodecsJpeg2000ProgressionsOrder.ResolutionPositionComponentLayer
	///    codecs.Options.Jpeg2000.Save.UseSopMarker = True
	///    codecs.Options.Jpeg2000.Save.TargetFileSize = 102400
	///
	///    'Save the first sample.
	///    codecs.Save(srcImage, Path.Combine(LEAD_VARS.ImagesDir, "Image1_test.jp2"), RasterImageFormat.J2k, srcImage.BitsPerPixel)
	///
	///    ' Clean up
	///    srcImage.Dispose()
	///    codecs.Dispose()
	/// End Sub
	///
	///    Public NotInheritable Class LEAD_VARS
	/// Public Const ImagesDir As String = "C:\Users\Public\Documents\LEADTOOLS Images"
	///    End Class</code>
	///   <code lang="CS">      public void CodecsJpeg2000OptionsExample()
	/// {
	///    RasterCodecs codecs = new RasterCodecs();
	///
	///    string srcFileName = Path.Combine(LEAD_VARS.ImagesDir, "Image1.j2k");
	///
	///    //Setting the Jpeg2000 load options.
	///    codecs.Options.Jpeg2000.Load.J2kResolution = new LeadSize(800, 800);
	///    codecs.Options.Jpeg2000.Load.Jp2Resolution = new LeadSize(800, 800);
	///
	///    //loading a Jpeg2000 image.
	///    RasterImage srcImage = codecs.Load(srcFileName);
	///
	///    //Setting the Jpeg2000 save options 
	///    codecs.Options.Jpeg2000.Save.CodeBlockHeight = 32;
	///    codecs.Options.Jpeg2000.Save.CodeBlockWidth = 32;
	///    codecs.Options.Jpeg2000.Save.CompressionControl = CodecsJpeg2000CompressionControl.Ratio;
	///    codecs.Options.Jpeg2000.Save.CompressionRatio = 15.0f;
	///    codecs.Options.Jpeg2000.Save.DecompositionLevels = 5;
	///    codecs.Options.Jpeg2000.Save.DerivedBaseExponent = 8;
	///    codecs.Options.Jpeg2000.Save.DerivedBaseMantissa = 2;
	///    codecs.Options.Jpeg2000.Save.DerivedQuantization = true;
	///    codecs.Options.Jpeg2000.Save.ErrorResilienceSymbol = false;
	///    codecs.Options.Jpeg2000.Save.GuardBits = 4;
	///    codecs.Options.Jpeg2000.Save.ImageAreaHorizontalOffset = 0;
	///    codecs.Options.Jpeg2000.Save.ImageAreaVerticalOffset = 0;
	///    codecs.Options.Jpeg2000.Save.PredictableTermination = false;
	///    codecs.Options.Jpeg2000.Save.ProgressingOrder = CodecsJpeg2000ProgressionsOrder.PositionComponentResolutionLayer;
	///    codecs.Options.Jpeg2000.Save.ReferenceTileHeight = 240;
	///    codecs.Options.Jpeg2000.Save.ReferenceTileWidth = 480;
	///    codecs.Options.Jpeg2000.Save.RegionOfInterest = CodecsJpeg2000RegionOfInterest.UseLeadRegion;
	///    codecs.Options.Jpeg2000.Save.RegionOfInterestRectangle = new LeadRect(0, 0, 0, 0);
	///    codecs.Options.Jpeg2000.Save.ResetContextOnBoundaries = false;
	///    codecs.Options.Jpeg2000.Save.SelectiveAcBypass = false;
	///    codecs.Options.Jpeg2000.Save.TargetFileSize = 10240;
	///    codecs.Options.Jpeg2000.Save.TerminationOnEachPass = false;
	///    codecs.Options.Jpeg2000.Save.TileHorizontalOffset = 0;
	///    codecs.Options.Jpeg2000.Save.TileVerticalOffset = 0;
	///    codecs.Options.Jpeg2000.Save.UseColorTransform = true;
	///    codecs.Options.Jpeg2000.Save.UseEphMarker = false;
	///    codecs.Options.Jpeg2000.Save.UseRegionOfInterest = false;
	///    codecs.Options.Jpeg2000.Save.UseSopMarker = false;
	///    codecs.Options.Jpeg2000.Save.VerticallyCausalContext = false;
	///
	///    //Save the first sample.
	///    codecs.Save(srcImage,  Path.Combine(LEAD_VARS.ImagesDir, "Image1_test.j2k"), RasterImageFormat.J2k, srcImage.BitsPerPixel);
	///
	///    //changing some of the Jpeg2000 save options
	///    codecs.Options.Jpeg2000.Save.CodeBlockHeight = 4;
	///    codecs.Options.Jpeg2000.Save.CodeBlockWidth = 8;
	///    codecs.Options.Jpeg2000.Save.CompressionRatio = 23.0f;
	///    codecs.Options.Jpeg2000.Save.DecompositionLevels = 6;
	///    codecs.Options.Jpeg2000.Save.DerivedBaseMantissa = 2;
	///    codecs.Options.Jpeg2000.Save.ReferenceTileHeight = 320;
	///    codecs.Options.Jpeg2000.Save.ReferenceTileWidth = 320;
	///    codecs.Options.Jpeg2000.Save.UseEphMarker = true;
	///    codecs.Options.Jpeg2000.Save.ProgressingOrder = CodecsJpeg2000ProgressionsOrder.ResolutionPositionComponentLayer;
	///    codecs.Options.Jpeg2000.Save.UseSopMarker = true;
	///    codecs.Options.Jpeg2000.Save.TargetFileSize = 102400;
	///
	///    //Save the first sample.
	///    codecs.Save(srcImage,  Path.Combine(LEAD_VARS.ImagesDir, "Image1_test.jp2"), RasterImageFormat.J2k, srcImage.BitsPerPixel);
	///
	///    // Clean up
	///    srcImage.Dispose();
	///    codecs.Dispose();
	/// }
	///
	///    static class LEAD_VARS
	///    {
	/// public const string ImagesDir = @"C:\Users\Public\Documents\LEADTOOLS Images";
	///    }</code>
	///   <code lang="SilverlightCSharp">      public void CodecsJpeg2000OptionsExample(Stream inStream, Stream outStreamJ2k, Stream outStreamJp2)
	/// {
	///    RasterCodecs codecs = new RasterCodecs();
	///    //Setting the Jpeg2000 load options.
	///    codecs.Options.Jpeg2000.Load.J2kResolution = new LeadSize(800, 800);
	///    codecs.Options.Jpeg2000.Load.Jp2Resolution = new LeadSize(800, 800);
	///
	///    //loading a Jpeg2000 image.
	///    RasterImage srcImage = codecs.Load(inStream);
	///
	///    //Setting the Jpeg2000 save options 
	///    codecs.Options.Jpeg2000.Save.CodeBlockHeight = 32;
	///    codecs.Options.Jpeg2000.Save.CodeBlockWidth = 32;
	///    codecs.Options.Jpeg2000.Save.CompressionControl = CodecsJpeg2000CompressionControl.Ratio;
	///    codecs.Options.Jpeg2000.Save.CompressionRatio = 15.0f;
	///    codecs.Options.Jpeg2000.Save.DecompositionLevels = 5;
	///    codecs.Options.Jpeg2000.Save.DerivedBaseExponent = 8;
	///    codecs.Options.Jpeg2000.Save.DerivedBaseMantissa = 2;
	///    codecs.Options.Jpeg2000.Save.DerivedQuantization = true;
	///    codecs.Options.Jpeg2000.Save.ErrorResilienceSymbol = false;
	///    codecs.Options.Jpeg2000.Save.GuardBits = 4;
	///    codecs.Options.Jpeg2000.Save.ImageAreaHorizontalOffset = 0;
	///    codecs.Options.Jpeg2000.Save.ImageAreaVerticalOffset = 0;
	///    codecs.Options.Jpeg2000.Save.PredictableTermination = false;
	///    codecs.Options.Jpeg2000.Save.ProgressingOrder = CodecsJpeg2000ProgressionsOrder.PositionComponentResolutionLayer;
	///    codecs.Options.Jpeg2000.Save.ReferenceTileHeight = 240;
	///    codecs.Options.Jpeg2000.Save.ReferenceTileWidth = 480;
	///    codecs.Options.Jpeg2000.Save.RegionOfInterest = CodecsJpeg2000RegionOfInterest.UseLeadRegion;
	///    codecs.Options.Jpeg2000.Save.RegionOfInterestRectangle = new LeadRect(0, 0, 0, 0);
	///    codecs.Options.Jpeg2000.Save.ResetContextOnBoundaries = false;
	///    codecs.Options.Jpeg2000.Save.SelectiveAcBypass = false;
	///    codecs.Options.Jpeg2000.Save.TargetFileSize = 10240;
	///    codecs.Options.Jpeg2000.Save.TerminationOnEachPass = false;
	///    codecs.Options.Jpeg2000.Save.TileHorizontalOffset = 0;
	///    codecs.Options.Jpeg2000.Save.TileVerticalOffset = 0;
	///    codecs.Options.Jpeg2000.Save.UseColorTransform = true;
	///    codecs.Options.Jpeg2000.Save.UseEphMarker = false;
	///    codecs.Options.Jpeg2000.Save.UseRegionOfInterest = false;
	///    codecs.Options.Jpeg2000.Save.UseSopMarker = false;
	///    codecs.Options.Jpeg2000.Save.VerticallyCausalContext = false;
	///
	///    //Save the first sample.
	///    codecs.Save(srcImage, outStreamJ2k, RasterImageFormat.J2k, srcImage.BitsPerPixel);
	///
	///    //changing some of the Jpeg2000 save options
	///    codecs.Options.Jpeg2000.Save.CodeBlockHeight = 4;
	///    codecs.Options.Jpeg2000.Save.CodeBlockWidth = 8;
	///    codecs.Options.Jpeg2000.Save.CompressionRatio = 23.0f;
	///    codecs.Options.Jpeg2000.Save.DecompositionLevels = 6;
	///    codecs.Options.Jpeg2000.Save.DerivedBaseMantissa = 2;
	///    codecs.Options.Jpeg2000.Save.ReferenceTileHeight = 320;
	///    codecs.Options.Jpeg2000.Save.ReferenceTileWidth = 320;
	///    codecs.Options.Jpeg2000.Save.UseEphMarker = true;
	///    codecs.Options.Jpeg2000.Save.ProgressingOrder = CodecsJpeg2000ProgressionsOrder.ResolutionPositionComponentLayer;
	///    codecs.Options.Jpeg2000.Save.UseSopMarker = true;
	///    codecs.Options.Jpeg2000.Save.TargetFileSize = 102400;
	///
	///    //Save the second sample.
	///    codecs.Save(srcImage, outStreamJp2, RasterImageFormat.J2k, srcImage.BitsPerPixel);
	///
	///    // Clean up
	///    srcImage.Dispose();
	/// }</code>
	///   <code lang="SilverlightVB">      Public Sub CodecsJpeg2000OptionsExample(ByVal inStream As Stream, ByVal outStreamJ2k As Stream, ByVal outStreamJp2 As Stream)
	///    Dim codecs As RasterCodecs = New RasterCodecs()
	///    'Setting the Jpeg2000 load options.
	///    codecs.Options.Jpeg2000.Load.J2kResolution = New LeadSize(800, 800)
	///    codecs.Options.Jpeg2000.Load.Jp2Resolution = New LeadSize(800, 800)
	///
	///    'loading a Jpeg2000 image.
	///    Dim srcImage As RasterImage = codecs.Load(inStream)
	///
	///    'Setting the Jpeg2000 save options 
	///    codecs.Options.Jpeg2000.Save.CodeBlockHeight = 32
	///    codecs.Options.Jpeg2000.Save.CodeBlockWidth = 32
	///    codecs.Options.Jpeg2000.Save.CompressionControl = CodecsJpeg2000CompressionControl.Ratio
	///    codecs.Options.Jpeg2000.Save.CompressionRatio = 15.0f
	///    codecs.Options.Jpeg2000.Save.DecompositionLevels = 5
	///    codecs.Options.Jpeg2000.Save.DerivedBaseExponent = 8
	///    codecs.Options.Jpeg2000.Save.DerivedBaseMantissa = 2
	///    codecs.Options.Jpeg2000.Save.DerivedQuantization = True
	///    codecs.Options.Jpeg2000.Save.ErrorResilienceSymbol = False
	///    codecs.Options.Jpeg2000.Save.GuardBits = 4
	///    codecs.Options.Jpeg2000.Save.ImageAreaHorizontalOffset = 0
	///    codecs.Options.Jpeg2000.Save.ImageAreaVerticalOffset = 0
	///    codecs.Options.Jpeg2000.Save.PredictableTermination = False
	///    codecs.Options.Jpeg2000.Save.ProgressingOrder = CodecsJpeg2000ProgressionsOrder.PositionComponentResolutionLayer
	///    codecs.Options.Jpeg2000.Save.ReferenceTileHeight = 240
	///    codecs.Options.Jpeg2000.Save.ReferenceTileWidth = 480
	///    codecs.Options.Jpeg2000.Save.RegionOfInterest = CodecsJpeg2000RegionOfInterest.UseLeadRegion
	///    codecs.Options.Jpeg2000.Save.RegionOfInterestRectangle = New LeadRect(0, 0, 0, 0)
	///    codecs.Options.Jpeg2000.Save.ResetContextOnBoundaries = False
	///    codecs.Options.Jpeg2000.Save.SelectiveAcBypass = False
	///    codecs.Options.Jpeg2000.Save.TargetFileSize = 10240
	///    codecs.Options.Jpeg2000.Save.TerminationOnEachPass = False
	///    codecs.Options.Jpeg2000.Save.TileHorizontalOffset = 0
	///    codecs.Options.Jpeg2000.Save.TileVerticalOffset = 0
	///    codecs.Options.Jpeg2000.Save.UseColorTransform = True
	///    codecs.Options.Jpeg2000.Save.UseEphMarker = False
	///    codecs.Options.Jpeg2000.Save.UseRegionOfInterest = False
	///    codecs.Options.Jpeg2000.Save.UseSopMarker = False
	///    codecs.Options.Jpeg2000.Save.VerticallyCausalContext = False
	///
	///    'Save the first sample.
	///    codecs.Save(srcImage, outStreamJ2k, RasterImageFormat.J2k, srcImage.BitsPerPixel)
	///
	///    'changing some of the Jpeg2000 save options
	///    codecs.Options.Jpeg2000.Save.CodeBlockHeight = 4
	///    codecs.Options.Jpeg2000.Save.CodeBlockWidth = 8
	///    codecs.Options.Jpeg2000.Save.CompressionRatio = 23.0f
	///    codecs.Options.Jpeg2000.Save.DecompositionLevels = 6
	///    codecs.Options.Jpeg2000.Save.DerivedBaseMantissa = 2
	///    codecs.Options.Jpeg2000.Save.ReferenceTileHeight = 320
	///    codecs.Options.Jpeg2000.Save.ReferenceTileWidth = 320
	///    codecs.Options.Jpeg2000.Save.UseEphMarker = True
	///    codecs.Options.Jpeg2000.Save.ProgressingOrder = CodecsJpeg2000ProgressionsOrder.ResolutionPositionComponentLayer
	///    codecs.Options.Jpeg2000.Save.UseSopMarker = True
	///    codecs.Options.Jpeg2000.Save.TargetFileSize = 102400
	///
	///    'Save the second sample.
	///    codecs.Save(srcImage, outStreamJp2, RasterImageFormat.J2k, srcImage.BitsPerPixel)
	///
	///    ' Clean up
	///    srcImage.Dispose()
	/// End Sub</code>
	/// </example>
	// Token: 0x02000258 RID: 600
	public class CodecsJpeg2000Options
	{
		// Token: 0x060008FC RID: 2300 RVA: 0x00020D80 File Offset: 0x00020180
		internal CodecsJpeg2000Options(CodecsOptions owner)
		{
			this._owner = owner;
			this._load = new CodecsJpeg2000LoadOptions(owner);
			this._save = new CodecsJpeg2000SaveOptions(this._owner);
		}

		// Token: 0x060008FD RID: 2301 RVA: 0x0001BD48 File Offset: 0x0001B148
		private CodecsJpeg2000Options()
		{
		}

		/// <summary>Gets the options for loading JPEG 2000 and LEAD CMW images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The JPEG 2000 load options.</value>
		/// <seealso cref="T:L.Topics.ProgrammingWithJpeg2000Features">Programming With JPEG 2000 Features</seealso>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJpeg2000Options" />.</example>
		// Token: 0x170001BC RID: 444
		// (get) Token: 0x060008FE RID: 2302 RVA: 0x00019C94 File Offset: 0x00019094
		public CodecsJpeg2000LoadOptions Load
		{
			get
			{
				return this._load;
			}
		}

		/// <summary>Gets the options for saving JPEG 2000 and LEAD CMW images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The JPEG 2000 save options.</value>
		/// <seealso cref="T:L.Topics.ProgrammingWithJpeg2000Features">Programming With JPEG 2000 Features</seealso>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJpeg2000Options" />.</example>
		// Token: 0x170001BB RID: 443
		// (get) Token: 0x060008FF RID: 2303 RVA: 0x00019CA8 File Offset: 0x000190A8
		public CodecsJpeg2000SaveOptions Save
		{
			get
			{
				return this._save;
			}
		}

		// Token: 0x04000863 RID: 2147
		private CodecsOptions _owner;

		// Token: 0x04000864 RID: 2148
		private CodecsJpeg2000LoadOptions _load;

		// Token: 0x04000865 RID: 2149
		private CodecsJpeg2000SaveOptions _save;
	}
}
