using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using Leadtools.Codecs.Internal;
using Leadtools.Internal;

namespace Leadtools.Codecs
{
	/// <summary>
	///   <see cref="T:Leadtools.Codecs.RasterImageTypeConverter" /> is a class that can be used to convert <see cref="T:Leadtools.RasterImage" /> objects from other data types. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <remarks>
	///   <para>This class derives from the standard .NET <see cref="T:System.ComponentModel.TypeConverter" /> class to provides functionality for converting
	///       <see cref="T:Leadtools.RasterImage" /> objects from other data types.</para>
	///   <para>The following data types are supported:
	///       <list type="bullet"><item><description><see cref="T:System.Uri" /> containing the URL to the image file with optional parameters.</description></item><item><description><see cref="T:System.String" /> containing the path to the image file with optional parameters.</description></item><item><description><see cref="T:System.IO.Stream" /> containing the data of the image file.</description></item><item><description>An array of <see cref="T:System.Byte" /> containing the data of the image file.</description></item></list></para>
	///   <para>The <see cref="M:Leadtools.Codecs.RasterImageTypeConverter.CanConvertFrom(System.ComponentModel.ITypeDescriptorContext,System.Type)" /> method will return <strong>true</strong> if any of the supported object types is passed into
	///       the <i>sourceType</i> parameter. However, this does not mean that the conversion operation will succeed, this depends on whether the data contains
	///       a valid image that LEADTOOLS can load.</para>
	///   <para>The <see cref="M:Leadtools.Codecs.RasterImageTypeConverter.ConvertFrom(System.ComponentModel.ITypeDescriptorContext,System.Globalization.CultureInfo,System.Object)" /> method will try to convert the object passed into the <i>value</i> parameter to a valid <see cref="T:Leadtools.RasterImage" /> object.</para>
	///   <para>For <see cref="T:System.Uri" /> and <see cref="T:System.String" /> source objects, LEADTOOLS supports optional extra parameters passed as standard HTML query string to fine tune the loading of
	///       <see cref="T:Leadtools.RasterImage" /> objects. The following table lists these parameters:</para>
	///   <list type="table">
	///     <listheader>
	///       <term>Parameter</term>
	///       <description>Description</description>
	///     </listheader>
	///     <item>
	///       <term>LeadBitsPerPixel</term>
	///       <description>
	///         <para>Resulting image pixel depth.  This should be a string representation of an integer. Valid values are:</para>
	///         <para>
	///           <list type="table">
	///             <listheader>
	///               <term>value</term>
	///               <description>meaning</description>
	///             </listheader>
	///             <item>
	///               <term>0</term>
	///               <description>Keep the original file's pixel depth (Do not convert).</description>
	///             </item>
	///             <item>
	///               <term>1 to 8</term>
	///               <description>The specified bits per pixel in the resulting image.</description>
	///             </item>
	///             <item>
	///               <term>12</term>
	///               <description>12 bits per pixel in the resulting image.</description>
	///             </item>
	///             <item>
	///               <term>16</term>
	///               <description>16 bits per pixel in the resulting image.</description>
	///             </item>
	///             <item>
	///               <term>24</term>
	///               <description>24 bits per pixel in the resulting image.</description>
	///             </item>
	///             <item>
	///               <term>32</term>
	///               <description>32 bits per pixel in the resulting image.</description>
	///             </item>
	///             <item>
	///               <term>48</term>
	///               <description>48 bits per pixel in the resulting image.</description>
	///             </item>
	///             <item>
	///               <term>64</term>
	///               <description>64 bits per pixel in the resulting image.</description>
	///             </item>
	///           </list>
	///         </para>
	///       </description>
	///     </item>
	///     <item>
	///       <term>LeadOrder</term>
	///       <description>
	///         <para>Color order for 16-, 24-, 32-, 48-, and 64-bit images. If the resulting image is less than 16 bits per pixel, this
	///       will have no effect since palletized images have no order. This must be one of the following string values:</para>
	///         <para>
	///           <list type="table">
	///             <listheader>
	///               <term>Value</term>
	///               <description>Meaning</description>
	///             </listheader>
	///             <item>
	///               <term>Rgb</term>
	///               <description>Red, green, and blue color order in memory</description>
	///             </item>
	///             <item>
	///               <term>Bgr</term>
	///               <description>Blue, green, and red color order in memory</description>
	///             </item>
	///             <item>
	///               <term>Gray</term>
	///               <description>12 or 16-bit grayscale image. 12 and 16-bit grayscale images are only supported in the
	///       <see cref="T:Leadtools.Topics.DocumentMedicalEditionSupportAndLicensingRequirements">Document/Medical Imaging</see> editions.</description>
	///             </item>
	///             <item>
	///               <term>RgbOrGray</term>
	///               <description>Load the image as red, green, blue OR as a 12 or 16-bit grayscale image. 12 and 16-bit grayscale
	///       images are supported in the <see cref="T:Leadtools.Topics.DocumentMedicalEditionSupportAndLicensingRequirements">Document/Medical Imaging</see> editions</description>
	///             </item>
	///             <item>
	///               <term>BgrOrGray</term>
	///               <description>Load the image as blue, green, red OR as a 12 or 16-bit grayscale image. 12 and 16-bit grayscale
	///       images are supported in the <see cref="T:Leadtools.Topics.DocumentMedicalEditionSupportAndLicensingRequirements">Document/Medical Imaging</see> editions</description>
	///             </item>
	///             <item>
	///               <term>Romm</term>
	///               <description>ROMM order. ROMM only supports 24 and 48-bit images</description>
	///             </item>
	///             <item>
	///               <term>BgrOrGrayOrRomm</term>
	///               <description>Load the image as red, green, blue OR as a 12 or 16-bit grayscale image OR as ROMM. 12 and 16-bit grayscale
	///       images are supported in the <see cref="T:Leadtools.Topics.DocumentMedicalEditionSupportAndLicensingRequirements">Document/Medical Imaging</see> editions only.
	///       ROMM only supports 24 and 48-bit color images.</description>
	///             </item>
	///           </list>
	///         </para>
	///       </description>
	///     </item>
	///     <item>
	///       <term>LeadFirstPage</term>
	///       <description>
	///         <para>A string that contains an integer representation of the 1-based index of the first page to load.</para>
	///       </description>
	///     </item>
	///     <item>
	///       <term>LeadLastPage</term>
	///       <description>
	///         <para>A string that contains an integer representation of the 1-based index of last page to load. Must be greater than or equal to "LeadFirstPage" if specified.</para>
	///       </description>
	///     </item>
	///     <item>
	///       <term>LeadUseWriteableBitmap</term>
	///       <description>
	///         <para>
	///           <strong>For Silverlight only:</strong> a string that contains a boolean representation of a value that will be used to set <see cref="P:Leadtools.Codecs.CodecsLoadOptions.UseWriteableBitmap">CodecsLoadOptions.UseWriteableBitmap</see>. If this
	///       is omitted, <strong>false</strong> will be used. If you add this parameter with a <strong>true</strong> value, then the result <see cref="T:Leadtools.RasterImage" /> will be loaded with a
	///       "WriteableBitmap" as the backend data. Refer to <see cref="P:Leadtools.Codecs.CodecsLoadOptions.UseWriteableBitmap">CodecsLoadOptions.UseWriteableBitmap</see> for more information.</para>
	///       </description>
	///     </item>
	///     <item>
	///       <term>LeadUseNativeLoad</term>
	///       <description>
	///         <para>
	///           <strong>For Silverlight only:</strong> a string that contains a boolean representation of a value that will be used to set <see cref="P:Leadtools.Codecs.CodecsLoadOptions.UseNativeLoad">CodecsLoadOptions.UseNativeLoad</see>. If this
	///       is omitted, <strong>false</strong> will be used. If you add this parameter with a <strong>true</strong> value, then the result <see cref="T:Leadtools.RasterImage" /> will be loaded with the native
	///       filter codecs instead of LEADTOOLS. Refer to <see cref="P:Leadtools.Codecs.CodecsLoadOptions.UseNativeLoad">CodecsLoadOptions.UseNativeLoad</see> for more information.</para>
	///       </description>
	///     </item>
	///   </list>
	///   <para>All these parameters are optional and should be passed as a standard HTML query string. The order is not important. Here are a few examples of valid strings:</para>
	///   <para>
	///     <code>
	///       // Load all the pages in the TIF file hosted at an HTTP URL
	///       http://tempuri.org/MyImage.tif
	///       // Load the first page only of the multi-page TIF file hosted at an HTTP URL
	///       http://tempuri.org/MyImage.tif?LeadFirstPage=1&amp;LeadLastPage=1
	///       // Load the second and third page of the multi-page TIF file hosted at an HTTP URL as 24 bits/pixel with RGB color order
	///       http://tempuri.org/MyImage.tif?LeadBitsPerPixel=24&amp;LeadOrder=Rgb&amp;LeadFirstPage=2&amp;LeadLastPage=3
	///       // Load all the pages in the TIF file hosted at an FTP site
	///       ftp://tempuri.org/MyImage.tif
	///       // Load all the pages in the TIF file in a disk file
	///       C:\Dir\MyImage.tif
	///       file:://C:/Dir/MyImage.tif
	///       file:://myserver/MyImage.tif
	///       // Load the second and third page of the multi-page TIF file in a disk file as 24 bits/pixel with RGB color order
	///       C:\Dir\MyImage\MyImage.tif?LeadBitsPerPixel=24&amp;LeadOrder=Rgb&amp;LeadFirstPage=2&amp;LeadLastPage=3
	///       </code>
	///   </para>
	///       The <see cref="T:Leadtools.Codecs.RasterImageTypeConverter" /> is also used when loading a resource image from XAML as a <see cref="T:Leadtools.RasterImage" />. Here are a few example:
	///       <para><code>
	///       // Load all the pages in the TIF file set as resource
	///       "MyImage.tif"
	///       // Load the first page only of the multi-page TIF file set as a resource
	///       "MyImage.tif?LeadFirstPage=1&amp;LeadLastPage=1"
	///       // Load the second and third page of the multi-page TIF file set as a resouce as 24 bits/pixel with RGB color order
	///       "MyImage.tif?LeadBitsPerPixel=24&amp;LeadOrder=Rgb&amp;LeadFirstPage=2&amp;LeadLastPage=3"
	///       // Load the second and third page of the multi-page TIF file set as a resource as 24 bits/pixel with RGB color order
	///       "MyImage.tif?LeadBitsPerPixel=24&amp;LeadOrder=Rgb&amp;LeadFirstPage=2&amp;LeadLastPage=3"
	///       // Silverlight only: Load the image and set it as a WriteableBitmap in a RasterImage
	///       "MyImage.tif?LeadUseWriteableBitmap=True"
	///       // Silverlight only: Load the PNG image using Silverlight and set it as a WriteableBitmap in a RasterImage
	///       "MyImage.tif?LeadUseWriteableBitmap=True&amp;LeadUseNativeLoad=True"
	///       </code></para><para>Query string are not supported for <see cref="T:System.String" /> and an array of <see cref="T:System.Byte" /> data types.</para><para>The LEADTOOLS WPF and Silverlight controls use the <see cref="T:Leadtools.Codecs.RasterImageTypeConverter" /> to load a <see cref="T:Leadtools.RasterImage" /> from a XAML file.</para><para>The image returned from the <see cref="M:Leadtools.Codecs.RasterImageTypeConverter.ConvertFrom(System.ComponentModel.ITypeDescriptorContext,System.Globalization.CultureInfo,System.Object)" /> method will have its <see cref="P:Leadtools.RasterImage.IsLoading">RasterImage.IsLoading</see> property set to
	///       true since this method will load the image asynchronously. To get notified when the image has finished loading, create the <see cref="T:Leadtools.Codecs.RasterImageTypeConverter" /> with
	///       your own <see cref="T:Leadtools.Codecs.RasterCodecs" /> instance and subscribe to the <see cref="E:Leadtools.Codecs.RasterCodecs.LoadAsyncCompleted">RasterCodecs.LoadAsyncCompleted</see> event
	///       before calling <see cref="M:Leadtools.Codecs.RasterImageTypeConverter.ConvertFrom(System.ComponentModel.ITypeDescriptorContext,System.Globalization.CultureInfo,System.Object)" /> as show in the example below.</para></remarks>
	/// <example>
	///   <para>
	///     <para>This example will use the <see cref="T:Leadtools.Codecs.RasterImageTypeConverter" /> to load a image from a URL.</para>
	///   </para>
	///   <code lang="VB">      Public Sub RasterImageTypeConverterExample()
	///    Dim srcFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "Ocr1.tif")
	///
	///    ' Construct the source URL to use the source file and load the image
	///    Dim uri As New Uri(srcFileName)
	///
	///    Dim codecs As New RasterCodecs()
	///
	///    ' Create a new instance of the RasterImageTypeConverter class
	///    Dim rasterImageConverter As New RasterImageTypeConverter(codecs)
	///
	///    ' We should be able to convert from a URL
	///    Debug.Assert(rasterImageConverter.CanConvertFrom(uri.GetType()))
	///
	///    ' Convert the image
	///
	///    ' The return value from RasterImageTypeConverter.ConvertFrom might be an image that is
	///    ' still loading. So, we must subscribe to the RasterCodecs.LoadAsyncCompleteted
	///    ' event to obtain the finished image
	///    AddHandler codecs.LoadAsyncCompleted, AddressOf rasterImageTypeConverterExample_LoadAsyncCompleted
	///    Dim rasterImageObject As Object = rasterImageConverter.ConvertFrom(uri)
	///
	///    ' Notice that the returned rasterImageObject is a RasterImage with IsLoading set to true at this point
	///    ' The IsLoading will be false (and hence, the object will be usable) when the LoadAsyncCompleteted
	///    ' fires.
	/// End Sub
	///
	/// Private Sub rasterImageTypeConverterExample_LoadAsyncCompleted(ByVal sender As Object, ByVal e As CodecsLoadAsyncCompletedEventArgs)
	///    ' Check if the user canceled or if we have errors
	///    If e.Cancelled Then
	///       Console.WriteLine("Canceled by the user")
	///    ElseIf Not IsNothing(e.Error) Then
	///       Console.WriteLine("Error: " + e.Error.Message)
	///    Else
	///       ' Everything is OK, get the image
	///       Dim image As RasterImage = e.Image
	///
	///       Console.WriteLine("Image at {0} loaded OK, size: {1} by {2}", e.Uri, image.Width, image.Height)
	///
	///       image.Dispose()
	///    End If
	///
	///    ' Unsubscribe to the event and dispose the RasterCodecs object
	///    Dim codecs As RasterCodecs = DirectCast(sender, RasterCodecs)
	///    RemoveHandler codecs.LoadAsyncCompleted, AddressOf rasterImageTypeConverterExample_LoadAsyncCompleted
	///    codecs.Dispose()
	/// End Sub
	///
	///    Public NotInheritable Class LEAD_VARS
	/// Public Const ImagesDir As String = "C:\Users\Public\Documents\LEADTOOLS Images"
	///    End Class</code>
	///   <code lang="CS">      public void RasterImageTypeConverterExample()
	/// {
	///    string srcFileName = Path.Combine(LEAD_VARS.ImagesDir, "Ocr1.tif");
	///
	///    // Construct the source URL to use the source file and load the image
	///    Uri uri = new Uri(srcFileName);
	///
	///    RasterCodecs codecs = new RasterCodecs();
	///
	///    // Create a new instance of the RasterImageTypeConverter class
	///    RasterImageTypeConverter rasterImageConverter = new RasterImageTypeConverter(codecs);
	///
	///    // We should be able to convert from a URL
	///    Debug.Assert(rasterImageConverter.CanConvertFrom(uri.GetType()));
	///
	///    // Convert the image
	///
	///    // The return value from RasterImageTypeConverter.ConvertFrom might be an image that is
	///    // still loading. So, we must subscribe to the RasterCodecs.LoadAsyncCompleteted
	///    // event to obtain the finished image
	///    codecs.LoadAsyncCompleted += new EventHandler&lt;CodecsLoadAsyncCompletedEventArgs&gt;(rasterImageTypeConverterExample_LoadAsyncCompleted);
	///    object rasterImageObject = rasterImageConverter.ConvertFrom(uri);
	///
	///    // Notice that the returned rasterImageObject is a RasterImage with IsLoading set to true at this point
	///    // The IsLoading will be false (and hence, the object will be usable) when the LoadAsyncCompleteted
	///    // fires.
	/// }
	///
	/// private void rasterImageTypeConverterExample_LoadAsyncCompleted(object sender, CodecsLoadAsyncCompletedEventArgs e)
	/// {
	///    // Check if the user canceled or if we have errors
	///    if(e.Cancelled)
	///    {
	///       Console.WriteLine("Canceled by the user");
	///    }
	///    else if(e.Error != null)
	///    {
	///       Console.WriteLine("Error: " + e.Error.Message);
	///    }
	///    else
	///    {
	///       // Everything is OK, get the image
	///       RasterImage image = e.Image;
	///
	///       Console.WriteLine("Image at {0} loaded OK, size: {1} by {2}", e.Uri, image.Width, image.Height);
	///
	///       image.Dispose();
	///    }
	///
	///    // Unsubscribe to the event and dispose the RasterCodecs object
	///    RasterCodecs codecs = sender as RasterCodecs;
	///    codecs.LoadAsyncCompleted -= new EventHandler&lt;CodecsLoadAsyncCompletedEventArgs&gt;(rasterImageTypeConverterExample_LoadAsyncCompleted);
	///    codecs.Dispose();
	/// }
	///
	///    static class LEAD_VARS
	///    {
	/// public const string ImagesDir = @"C:\Users\Public\Documents\LEADTOOLS Images";
	///    }</code>
	/// </example>
	// Token: 0x020002A3 RID: 675
	public class RasterImageTypeConverter : TypeConverter
	{
		/// <summary>Initializes a new instance of the <see cref="T:Leadtools.Codecs.RasterImageTypeConverter" /> class with a given <see cref="T:Leadtools.Codecs.RasterCodecs" /> object. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="codecs">The <see cref="T:Leadtools.Codecs.RasterCodecs" /> object. </param>
		/// <remarks>
		///   <para>The image returned from the <see cref="M:Leadtools.Codecs.RasterImageTypeConverter.ConvertFrom(System.ComponentModel.ITypeDescriptorContext,System.Globalization.CultureInfo,System.Object)" /> method will have its <see cref="P:Leadtools.RasterImage.IsLoading">RasterImage.IsLoading</see> property set to
		///       true since this method will load the image asynchronously. To get notified when the image has finished loading, create the <see cref="T:Leadtools.Codecs.RasterImageTypeConverter" /> with
		///       your own <see cref="T:Leadtools.Codecs.RasterCodecs" /> instance and subscribe to the <see cref="E:Leadtools.Codecs.RasterCodecs.LoadAsyncCompleted">RasterCodecs.LoadAsyncCompleted</see> event
		///       before calling <see cref="M:Leadtools.Codecs.RasterImageTypeConverter.ConvertFrom(System.ComponentModel.ITypeDescriptorContext,System.Globalization.CultureInfo,System.Object)" /> as show in the example of <see cref="T:Leadtools.Codecs.RasterImageTypeConverter" />.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.RasterImageTypeConverter" />.</example>
		// Token: 0x06000B01 RID: 2817 RVA: 0x000275E4 File Offset: 0x000269E4
		public RasterImageTypeConverter(RasterCodecs codecs)
		{
			this._codecs = codecs;
		}

		/// <summary>Initializes a new instance of the <see cref="T:Leadtools.Codecs.RasterImageTypeConverter" /> class. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <remarks>
		///   <para>This constructor should not be used by code outside of LEADTOOLS.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.RasterImageTypeConverter" />.</example>
		// Token: 0x06000B02 RID: 2818 RVA: 0x000275C8 File Offset: 0x000269C8
		public RasterImageTypeConverter()
		{
			this._codecs = null;
		}

		/// <summary>Determines whether the converter can convert an object of the given type to an instance of <see cref="T:Leadtools.RasterImage" />. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="context">Type context information used to evaluate conversion.</param>
		/// <param name="sourceType">The type of the source that is being evaluated for conversion.</param>
		/// <returns>
		///   <strong>true</strong> if the converter can convert the provided type to an instance of <see cref="T:Leadtools.RasterImage" />; otherwise, <strong>false</strong>.</returns>
		/// <remarks>
		///   <para>The <see cref="M:Leadtools.Codecs.RasterImageTypeConverter.CanConvertFrom(System.ComponentModel.ITypeDescriptorContext,System.Type)" /> method will return <strong>true</strong> if any of the supported object types is passed into
		///       the <paramref name="sourceType" /> parameter. However, this does not mean that the conversion operation will succeed, this depends on whether the data
		///       contains a valid image that LEADTOOLS can load. For more information, refer to <see cref="T:Leadtools.Codecs.RasterImageTypeConverter" />.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.RasterImageTypeConverter" />.</example>
		// Token: 0x06000B03 RID: 2819 RVA: 0x00027600 File Offset: 0x00026A00
		[return: MarshalAs(UnmanagedType.U1)]
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return (sourceType != null && (sourceType == typeof(Uri) || sourceType == typeof(string) || sourceType == typeof(Stream) || sourceType == typeof(byte[]))) || base.CanConvertFrom(context, sourceType);
		}

		/// <summary>Attempts to convert a specified object to an instance of <see cref="T:Leadtools.RasterImage" />. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="context">Type context information used for conversion.</param>
		/// <param name="culture">Cultural information that is respected during conversion.</param>
		/// <param name="value">The object being converted.</param>
		/// <returns>A new instance of <see cref="T:Leadtools.RasterImage" />.</returns>
		/// <remarks>
		///   <para>The <see cref="M:Leadtools.Codecs.RasterImageTypeConverter.ConvertFrom(System.ComponentModel.ITypeDescriptorContext,System.Globalization.CultureInfo,System.Object)" /> method will try to convert the object passed into the <paramref name="value" /> parameter to a valid
		///       <see cref="T:Leadtools.RasterImage" /> object. For more information, refer to <see cref="T:Leadtools.Codecs.RasterImageTypeConverter" />.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.RasterImageTypeConverter" />.</example>
		// Token: 0x06000B04 RID: 2820 RVA: 0x00027650 File Offset: 0x00026A50
		[MethodImpl(MethodImplOptions.NoInlining)]
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			RasterImage rasterImage = null;
			Type type = value.GetType();
			if (type == typeof(Uri))
			{
				rasterImage = this.BeginLoad(value as Uri);
			}
			else if (type == typeof(string))
			{
				string text = value as string;
				Stream stream = RasterImageTypeConverter.TryLoadResourceStream(text);
				if (stream != null)
				{
					rasterImage = this.Load(stream, text);
				}
				else
				{
					rasterImage = this.BeginLoad(new Uri(text, UriKind.RelativeOrAbsolute));
				}
			}
			else
			{
				if (type == typeof(byte[]))
				{
					MemoryStream memoryStream = new MemoryStream(value as byte[]);
					try
					{
						rasterImage = this.Load(memoryStream, null);
						goto IL_B8;
					}
					finally
					{
						memoryStream.Close();
					}
				}
				if (type == typeof(Stream))
				{
					rasterImage = this.Load(value as Stream, null);
				}
			}
			IL_B8:
			if (rasterImage != null)
			{
				return rasterImage;
			}
			return base.ConvertFrom(context, culture, value);
		}

		// Token: 0x06000B05 RID: 2821 RVA: 0x00027A80 File Offset: 0x00026E80
		private RasterImage Load(Stream stream, string query)
		{
			RasterImageTypeConverter.LeadParameters leadParameters = new RasterImageTypeConverter.LeadParameters();
			if (!string.IsNullOrEmpty(query))
			{
				int num = query.IndexOf('?');
				if (num != -1)
				{
					if (num > 0)
					{
						query = query.Substring(num);
					}
				}
				else
				{
					query = null;
				}
				RasterImageTypeConverter.ReadLeadParameters(null, query, leadParameters);
			}
			RasterCodecs rasterCodecs = this.SetupLeadParameters(leadParameters);
			RasterImage result;
			try
			{
				result = rasterCodecs.Load(stream, leadParameters.BitsPerPixel, leadParameters.Order, leadParameters.FirstPage, leadParameters.LastPage);
			}
			finally
			{
				if (this._codecs == null)
				{
					Tools.Dispose(rasterCodecs);
				}
			}
			return result;
		}

		// Token: 0x06000B06 RID: 2822 RVA: 0x00027BA8 File Offset: 0x00026FA8
		private RasterImage BeginLoad(Uri uri, RasterImageTypeConverter.LeadParameters leadParams)
		{
			RasterCodecs rasterCodecs = this.SetupLeadParameters(leadParams);
			RasterCodecs userState;
			if (this._codecs == null)
			{
				userState = rasterCodecs;
			}
			else
			{
				userState = null;
			}
			return rasterCodecs.LoadAsync(uri, leadParams.BitsPerPixel, leadParams.Order, leadParams.FirstPage, leadParams.LastPage, userState);
		}

		// Token: 0x06000B07 RID: 2823 RVA: 0x00027B1C File Offset: 0x00026F1C
		private RasterImage BeginLoad(Uri uri)
		{
			if (uri == null)
			{
				return null;
			}
			RasterImageTypeConverter.LeadParameters leadParams = new RasterImageTypeConverter.LeadParameters();
			uri = RasterImageTypeConverter.ReadLeadParameters(uri, null, leadParams);
			return this.BeginLoad(uri, leadParams);
		}

		// Token: 0x06000B08 RID: 2824 RVA: 0x00027BEC File Offset: 0x00026FEC
		private static Stream TryLoadResourceStream(string str)
		{
			IWPFResourceLoader wpfresourceLoader = RasterImageTypeConverter.GetWPFResourceLoader();
			if (wpfresourceLoader != null)
			{
				try
				{
					return wpfresourceLoader.Load(str);
				}
				catch (Exception)
				{
				}
			}
			return null;
		}

		// Token: 0x06000B09 RID: 2825 RVA: 0x00027C30 File Offset: 0x00027030
		private static IWPFResourceLoader GetWPFResourceLoader()
		{
			RasterImageTypeConverter._lock.AcquireWriterLock(-1);
			IWPFResourceLoader result;
			try
			{
				if (RasterImageTypeConverter._wpfResourceLoader != null)
				{
					result = RasterImageTypeConverter._wpfResourceLoader;
				}
				else if (RasterImageTypeConverter._triedButFailed)
				{
					result = null;
				}
				else
				{
					string assemblyString = Assembly.GetExecutingAssembly().FullName.Replace("Leadtools.Codecs", "Leadtools.Windows.Media");
					try
					{
						Assembly assembly = Assembly.Load(assemblyString);
						IWPFResourceLoader iwpfresourceLoader = assembly.CreateInstance("Leadtools.Windows.Media.WPFResourceLoader", false, BindingFlags.Instance | BindingFlags.Public | BindingFlags.CreateInstance, null, null, null, null) as IWPFResourceLoader;
						if (iwpfresourceLoader != null)
						{
							RasterImageTypeConverter._wpfResourceLoader = iwpfresourceLoader;
						}
					}
					catch (Exception)
					{
						RasterImageTypeConverter._triedButFailed = true;
					}
					result = RasterImageTypeConverter._wpfResourceLoader;
				}
			}
			finally
			{
				RasterImageTypeConverter._lock.ReleaseWriterLock();
			}
			return result;
		}

		// Token: 0x06000B0A RID: 2826 RVA: 0x00027740 File Offset: 0x00026B40
		private static Uri ReadLeadParameters(Uri uri, string str, RasterImageTypeConverter.LeadParameters leadParams)
		{
			Uri result = uri;
			try
			{
				string text = null;
				if (str != null)
				{
					text = str;
				}
				else if (uri != null)
				{
					string fileUri = RasterCodecs.GetFileUri(uri);
					if (fileUri != null)
					{
						int num = fileUri.IndexOf('?');
						if (num != -1)
						{
							text = fileUri.Substring(num);
							result = new Uri(fileUri.Remove(num));
							uri = null;
						}
					}
					else if (uri.IsAbsoluteUri && !string.IsNullOrEmpty(uri.Query))
					{
						text = uri.Query.ToString();
					}
				}
				if (text != null)
				{
					Dictionary<string, string> dictionary = MyHttpUtility.ParseQueryString(text, Encoding.UTF8);
					bool flag = false;
					Dictionary<string, string> dictionary2 = new Dictionary<string, string>();
					foreach (KeyValuePair<string, string> keyValuePair in dictionary)
					{
						if (string.Compare(keyValuePair.Key, "LeadBitsPerPixel", StringComparison.InvariantCultureIgnoreCase) == 0)
						{
							leadParams.BitsPerPixel = int.Parse(keyValuePair.Value);
							leadParams.BitsPerPixel_Found = true;
							flag = true;
						}
						else if (string.Compare(keyValuePair.Key, "LeadOrder", StringComparison.InvariantCultureIgnoreCase) == 0)
						{
							leadParams.Order = (CodecsLoadByteOrder)Enum.Parse(typeof(CodecsLoadByteOrder), keyValuePair.Value, true);
							leadParams.Order_Found = true;
							flag = true;
						}
						else if (string.Compare(keyValuePair.Key, "LeadFirstPage", StringComparison.InvariantCultureIgnoreCase) == 0)
						{
							leadParams.FirstPage = int.Parse(keyValuePair.Value);
							leadParams.FirstPage_Found = true;
							flag = true;
						}
						else if (string.Compare(keyValuePair.Key, "LeadLastPage", StringComparison.InvariantCultureIgnoreCase) == 0)
						{
							leadParams.LastPage = int.Parse(keyValuePair.Value);
							leadParams.LastPage_Found = true;
							flag = true;
						}
						else if (string.Compare(keyValuePair.Key, "LeadPage", StringComparison.InvariantCultureIgnoreCase) == 0)
						{
							int num2 = int.Parse(keyValuePair.Value);
							leadParams.FirstPage = num2;
							leadParams.LastPage = num2;
							leadParams.FirstPage_Found = true;
							leadParams.LastPage_Found = true;
							flag = true;
						}
						else if (string.Compare(keyValuePair.Key, "LeadUseWriteableBitmap", StringComparison.InvariantCultureIgnoreCase) == 0)
						{
							leadParams.UseWriteableBitmap = bool.Parse(keyValuePair.Value);
							leadParams.UseWriteableBitmap_Found = true;
							flag = true;
						}
						else if (string.Compare(keyValuePair.Key, "LeadUseNativeLoad", StringComparison.InvariantCultureIgnoreCase) == 0)
						{
							leadParams.UseNativeLoad = bool.Parse(keyValuePair.Value);
							leadParams.UseNativeLoad_Found = true;
							flag = true;
						}
						else
						{
							dictionary2.Add(keyValuePair.Key, keyValuePair.Value);
						}
					}
					if (flag && uri != null)
					{
						if (leadParams.FirstPage_Found && !leadParams.LastPage_Found)
						{
							leadParams.LastPage = leadParams.FirstPage;
							leadParams.LastPage_Found = true;
						}
						string text2 = uri.ToString();
						StringBuilder stringBuilder = new StringBuilder();
						StringBuilder stringBuilder2 = stringBuilder;
						string text3 = text2;
						stringBuilder2.Append(text3.Remove(text3.IndexOf(uri.Query)));
						if (dictionary2.Count > 0)
						{
							stringBuilder.Append("?");
							foreach (KeyValuePair<string, string> keyValuePair2 in dictionary2)
							{
								stringBuilder.AppendFormat("{0}={1}", keyValuePair2.Key, keyValuePair2.Value);
							}
						}
						result = new Uri(stringBuilder.ToString());
					}
				}
			}
			catch (Exception)
			{
			}
			return result;
		}

		// Token: 0x06000B0B RID: 2827 RVA: 0x00027B4C File Offset: 0x00026F4C
		private RasterCodecs SetupLeadParameters(RasterImageTypeConverter.LeadParameters leadParams)
		{
			RasterCodecs codecs = this._codecs;
			RasterCodecs result = (codecs == null) ? new RasterCodecs() : codecs;
			if (!leadParams.BitsPerPixel_Found)
			{
				leadParams.BitsPerPixel = 0;
			}
			if (!leadParams.Order_Found)
			{
				leadParams.Order = CodecsLoadByteOrder.BgrOrGray;
			}
			if (!leadParams.FirstPage_Found)
			{
				leadParams.FirstPage = 1;
			}
			if (!leadParams.LastPage_Found)
			{
				leadParams.LastPage = -1;
			}
			return result;
		}

		// Token: 0x040008DF RID: 2271
		private RasterCodecs _codecs;

		// Token: 0x040008E0 RID: 2272
		private static IWPFResourceLoader _wpfResourceLoader = null;

		// Token: 0x040008E1 RID: 2273
		private static bool _triedButFailed = false;

		// Token: 0x040008E2 RID: 2274
		private static ReaderWriterLock _lock = new ReaderWriterLock();

		// Token: 0x020002A4 RID: 676
		private class LeadParameters
		{
			// Token: 0x040008E3 RID: 2275
			public int BitsPerPixel;

			// Token: 0x040008E4 RID: 2276
			public bool BitsPerPixel_Found;

			// Token: 0x040008E5 RID: 2277
			public int FirstPage;

			// Token: 0x040008E6 RID: 2278
			public bool FirstPage_Found;

			// Token: 0x040008E7 RID: 2279
			public int LastPage;

			// Token: 0x040008E8 RID: 2280
			public bool LastPage_Found;

			// Token: 0x040008E9 RID: 2281
			public bool UseWriteableBitmap;

			// Token: 0x040008EA RID: 2282
			public bool UseWriteableBitmap_Found;

			// Token: 0x040008EB RID: 2283
			public bool UseNativeLoad;

			// Token: 0x040008EC RID: 2284
			public bool UseNativeLoad_Found;

			// Token: 0x040008ED RID: 2285
			public CodecsLoadByteOrder Order;

			// Token: 0x040008EE RID: 2286
			public bool Order_Found;
		}
	}
}
