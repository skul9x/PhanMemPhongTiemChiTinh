using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using <CppImplementationDetails>;

namespace Leadtools
{
	/// <summary>Specifies the default extra values used when creating <see cref="T:Leadtools.RasterImage" /> objects. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <remarks>
	///   <para>
	///       You can use the <see cref="T:Leadtools.RasterDefaults" /> class to specify extra attributes used when creating a <see cref="T:Leadtools.RasterImage" /> object
	///       </para>
	///   <para>
	///       For example, you can use <see cref="P:Leadtools.RasterDefaults.XResolution" /> and <see cref="P:Leadtools.RasterDefaults.YResolution" /> to set the
	///       physical resolution (DPI) of all the <see cref="T:Leadtools.RasterImage" /> objects creates afterwards.
	///       </para>
	///   <para>
	///       You can use <see cref="P:Leadtools.RasterDefaults.DitheringMethod" /> to specifies the default dithering method to use when converting an
	///       image from 64, 48, 32, 24, or 16 bits per pixel to 8 bits per pixel or fewer.</para>
	///   <para>
	///     <see cref="P:Leadtools.RasterDefaults.MemoryFlags" /> and <see cref="P:Leadtools.RasterDefaults.MemoryThreshold" /> controls how newly created images
	///       use the system memory.  The <see cref="P:Leadtools.RasterDefaults.TemporaryDirectory" /> controls where disk-based images are stored.
	///       </para>
	/// </remarks>
	/// <example>
	///   <para />
	///   <code lang="VB">        Public Sub RasterDefaultsExample()
	///    ShowValues()
	///
	///    ' Create a raster image with current DPI
	///    Dim image1 As RasterImage = New RasterImage(RasterMemoryFlags.Conventional, 100, 100, 24, RasterByteOrder.Bgr, RasterViewPerspective.TopLeft, Nothing, IntPtr.Zero, 0)
	///    Console.WriteLine("Resolution of created image is {0} by {1} DPI", image1.XResolution, image1.YResolution)
	///
	///    ' Change the resolution
	///    Dim xOldResolution As Integer = RasterDefaults.XResolution
	///    Dim yOldResolution As Integer = RasterDefaults.YResolution
	///    Dim xNewResolution As Integer = 196
	///    Dim yNewResolution As Integer = 196
	///    RasterDefaults.XResolution = xNewResolution
	///    RasterDefaults.YResolution = yNewResolution
	///    ShowValues()
	///
	///    ' Create another raster image
	///    ' Create a raster image with current DPI
	///    Dim image2 As RasterImage = New RasterImage(RasterMemoryFlags.Conventional, 100, 100, 24, RasterByteOrder.Bgr, RasterViewPerspective.TopLeft, Nothing, IntPtr.Zero, 0)
	///    Console.WriteLine("Resolution of created image is {0} by {1} DPI", image2.XResolution, image2.YResolution)
	///    Debug.Assert(image2.XResolution = xNewResolution)
	///    Debug.Assert(image2.YResolution = yNewResolution)
	///
	///    ' Reset old values
	///    RasterDefaults.XResolution = xOldResolution
	///    RasterDefaults.YResolution = yOldResolution
	///
	///    image1.Dispose()
	///    image2.Dispose()
	/// End Sub
	///
	/// Private Sub ShowValues()
	///    Console.WriteLine("Current defaults:")
	///    Console.WriteLine("MaximumThreadCount: {0}", RasterDefaults.MaximumThreadCount)
	///    Console.WriteLine("XResolution: {0}", RasterDefaults.XResolution)
	///    Console.WriteLine("YResolution: {0}", RasterDefaults.YResolution)
	///    Console.WriteLine("DitheringMethod: {0}", RasterDefaults.DitheringMethod)
	///    Console.WriteLine("MemoryFlags: {0}", RasterDefaults.MemoryFlags)
	///
	///    Dim threshold As RasterMemoryThreshold = RasterDefaults.MemoryThreshold
	///    Console.WriteLine("MemoryThreshold.TiledThreshold: {0}", threshold.TiledThreshold)
	///    Console.WriteLine("MemoryThreshold.MaximumConventionalSize: {0}", threshold.MaximumConventionalSize)
	///    Console.WriteLine("MemoryThreshold.TileSize: {0}", threshold.TileSize)
	///    Console.WriteLine("MemoryThreshold.ConventionalTiles: {0}", threshold.ConventionalTiles)
	///    Console.WriteLine("MemoryThreshold.ConventionalBuffers: {0}", threshold.ConventionalBuffers)
	///
	///    Console.WriteLine("TemporaryDirectory: {0}", RasterDefaults.TemporaryDirectory)
	/// End Sub</code>
	///   <code lang="CS">      public void RasterDefaultsExample()
	/// {
	///    ShowValues();
	///
	///    // Create a raster image with current DPI
	///    RasterImage image1 = new RasterImage(
	///       RasterMemoryFlags.Conventional,
	///       100,
	///       100,
	///       24,
	///       RasterByteOrder.Bgr,
	///       RasterViewPerspective.TopLeft,
	///       null,
	///       IntPtr.Zero,
	///       0);
	///    Console.WriteLine("Resolution of created image is {0} by {1} DPI", image1.XResolution, image1.YResolution);
	///
	///    // Change the resolution
	///    int xOldResolution = RasterDefaults.XResolution;
	///    int yOldResolution = RasterDefaults.YResolution;
	///    int xNewResolution = 196;
	///    int yNewResolution = 196;
	///    RasterDefaults.XResolution = xNewResolution;
	///    RasterDefaults.YResolution = yNewResolution;
	///    ShowValues();
	///
	///    // Create another raster image
	///    // Create a raster image with current DPI
	///    RasterImage image2 = new RasterImage(
	///       RasterMemoryFlags.Conventional,
	///       100,
	///       100,
	///       24,
	///       RasterByteOrder.Bgr,
	///       RasterViewPerspective.TopLeft,
	///       null,
	///       IntPtr.Zero,
	///       0);
	///    Console.WriteLine("Resolution of created image is {0} by {1} DPI", image2.XResolution, image2.YResolution);
	///    Debug.Assert(image2.XResolution == xNewResolution);
	///    Debug.Assert(image2.YResolution == yNewResolution);
	///
	///    // Reset old values
	///    RasterDefaults.XResolution = xOldResolution;
	///    RasterDefaults.YResolution = yOldResolution;
	///
	///    image1.Dispose();
	///    image2.Dispose();
	/// }
	///
	/// void ShowValues()
	/// {
	///    Console.WriteLine("Current defaults:");
	///    Console.WriteLine("MaximumThreadCount: {0}", RasterDefaults.MaximumThreadCount);
	///    Console.WriteLine("XResolution: {0}", RasterDefaults.XResolution);
	///    Console.WriteLine("YResolution: {0}", RasterDefaults.YResolution);
	///    Console.WriteLine("DitheringMethod: {0}", RasterDefaults.DitheringMethod);
	///    Console.WriteLine("MemoryFlags: {0}", RasterDefaults.MemoryFlags);
	///
	///    RasterMemoryThreshold threshold = RasterDefaults.MemoryThreshold;
	///    Console.WriteLine("MemoryThreshold.TiledThreshold: {0}", threshold.TiledThreshold);
	///    Console.WriteLine("MemoryThreshold.MaximumConventionalSize: {0}", threshold.MaximumConventionalSize);
	///    Console.WriteLine("MemoryThreshold.TileSize: {0}", threshold.TileSize);
	///    Console.WriteLine("MemoryThreshold.ConventionalTiles: {0}", threshold.ConventionalTiles);
	///    Console.WriteLine("MemoryThreshold.ConventionalBuffers: {0}", threshold.ConventionalBuffers);
	///
	///    Console.WriteLine("TemporaryDirectory: {0}", RasterDefaults.TemporaryDirectory);
	/// }</code>
	///   <code lang="SilverlightCSharp">      [TestMethod]
	/// public void RasterDefaultsExample()
	/// {
	///    ShowValues();
	///    // Create a raster image with current DPI
	///    RasterImage image1 = new RasterImage(
	///       RasterMemoryFlags.Conventional,
	///       100,
	///       100,
	///       24,
	///       RasterByteOrder.Bgr,
	///       RasterViewPerspective.TopLeft,
	///       null,
	///       null,
	///       0);
	///    Console.WriteLine("Resolution of created image is {0} by {1} DPI", image1.XResolution, image1.YResolution);
	///
	///    // Change the resolution
	///    int xOldResolution = RasterDefaults.XResolution;
	///    int yOldResolution = RasterDefaults.YResolution;
	///    int xNewResolution = 196;
	///    int yNewResolution = 196;
	///    RasterDefaults.XResolution = xNewResolution;
	///    RasterDefaults.YResolution = yNewResolution;
	///    ShowValues();
	///
	///    // Create another raster image
	///    // Create a raster image with current DPI
	///    RasterImage image2 = new RasterImage(
	///       RasterMemoryFlags.Conventional,
	///       100,
	///       100,
	///       24,
	///       RasterByteOrder.Bgr,
	///       RasterViewPerspective.TopLeft,
	///       null,
	///       null,
	///       0);
	///    Console.WriteLine("Resolution of created image is {0} by {1} DPI", image2.XResolution, image2.YResolution);
	///    Debug.Assert(image2.XResolution == xNewResolution);
	///    Debug.Assert(image2.YResolution == yNewResolution);
	///
	///    // Reset old values
	///    RasterDefaults.XResolution = xOldResolution;
	///    RasterDefaults.YResolution = yOldResolution;
	///
	///    image1.Dispose();
	///    image2.Dispose();
	/// }
	///
	/// void ShowValues()
	/// {
	///    Console.WriteLine("Current defaults:");
	///    Console.WriteLine("XResolution: {0}", RasterDefaults.XResolution);
	///    Console.WriteLine("YResolution: {0}", RasterDefaults.YResolution);
	///    Console.WriteLine("DitheringMethod: {0}", RasterDefaults.DitheringMethod);
	/// }</code>
	///   <code lang="SilverlightVB">      &lt;TestMethod&gt; _
	/// Public Sub RasterDefaultsExample()
	///    ShowValues()
	///    ' Create a raster image with current DPI
	///    Dim image1 As RasterImage = New RasterImage(RasterMemoryFlags.Conventional, 100, 100, 24, RasterByteOrder.Bgr, RasterViewPerspective.TopLeft, Nothing, Nothing, 0)
	///    Console.WriteLine("Resolution of created image is {0} by {1} DPI", image1.XResolution, image1.YResolution)
	///
	///    ' Change the resolution
	///    Dim xOldResolution As Integer = RasterDefaults.XResolution
	///    Dim yOldResolution As Integer = RasterDefaults.YResolution
	///    Dim xNewResolution As Integer = 196
	///    Dim yNewResolution As Integer = 196
	///    RasterDefaults.XResolution = xNewResolution
	///    RasterDefaults.YResolution = yNewResolution
	///    ShowValues()
	///
	///    ' Create another raster image
	///    ' Create a raster image with current DPI
	///    Dim image2 As RasterImage = New RasterImage(RasterMemoryFlags.Conventional, 100, 100, 24, RasterByteOrder.Bgr, RasterViewPerspective.TopLeft, Nothing, Nothing, 0)
	///    Console.WriteLine("Resolution of created image is {0} by {1} DPI", image2.XResolution, image2.YResolution)
	///    Debug.Assert(image2.XResolution = xNewResolution)
	///    Debug.Assert(image2.YResolution = yNewResolution)
	///
	///    ' Reset old values
	///    RasterDefaults.XResolution = xOldResolution
	///    RasterDefaults.YResolution = yOldResolution
	///
	///    image1.Dispose()
	///    image2.Dispose()
	/// End Sub
	///
	/// Private Sub ShowValues()
	///    Console.WriteLine("Current defaults:")
	///    Console.WriteLine("XResolution: {0}", RasterDefaults.XResolution)
	///    Console.WriteLine("YResolution: {0}", RasterDefaults.YResolution)
	///    Console.WriteLine("DitheringMethod: {0}", RasterDefaults.DitheringMethod)
	/// End Sub</code>
	/// </example>
	// Token: 0x0200021D RID: 541
	public static class RasterDefaults
	{
		// Token: 0x060005D6 RID: 1494 RVA: 0x00003924 File Offset: 0x00002D24
		// Note: this type is marked as 'beforefieldinit'.
		unsafe static RasterDefaults()
		{
			RasterDefaults._maximumGlobalRasterImageMemory = 1536000000L;
			_MEMORYSTATUS memorystatus;
			<Module>.L_MemorySet((void*)(&memorystatus), 0, 56UL);
			memorystatus = 56;
			<Module>.GlobalMemoryStatus(&memorystatus);
			RasterDefaults._maximumGlobalRasterImageMemory = Math.Max(*(ref memorystatus + 8) / 4L * 3L, RasterDefaults._maximumGlobalRasterImageMemory);
		}

		/// <summary>Sets a global callback to be called whenever the toolkit is creating a new <see cref="T:Leadtools.RasterImage" /> object. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <param name="callback">Method to be called whenever the toolkit is creating a new <see cref="T:Leadtools.RasterImage" /> object. You
		///       can pass null (Nothing in Visual Basic) to stop the toolkit from calling any callback.</param>
		/// <returns>The previous global callback set, or null (Nothing in Visual Basic) if no callback was set before (default).</returns>
		/// <remarks>
		///   <para>This method allows you to inspect (and change the memory model being used) whenever the toolkit is creating a new
		///       <see cref="T:Leadtools.RasterImage" /> object. Generally, you can use the <see cref="T:Leadtools.RasterMemoryFlags" /> argument to the 
		///       <see cref="T:Leadtools.RasterImage" /> constructor when creating new objects, however, in some instances, the toolkit will create images
		///       internally and you have no control on the memory model being passed. The callback set is global to all LEADTOOLS used in current process.</para>
		///   <para>This can be useful for debugging purposes or to control the memory model of an image being creating internally
		///       in LEADTOOLS, for example, as a result of an image processing operation as described in the example.</para>
		///   <para>The return value is the old callback set previously by the user, if no callback was set previously, this method
		///       will return null (Nothing in Visual Basic), this allow you to cascade callbacks together.</para>
		///   <para>By default, the toolkit does not set a callback, and calling this method the first time will always
		///       return null (Nothing in Visual Basic).</para>
		///   <para>When you are done when the callback, you can call this method with a null (Nothing in Visual Basic) reference to
		///       stop the toolkit from calling any methods when creating <see cref="T:Leadtools.RasterImage" /> objects.</para>
		/// </remarks>
		/// <example>
		///   <para>
		///     <para>The following example will show how to use the <see cref="M:Leadtools.RasterDefaults.SetRasterImageAllocateCallback(Leadtools.RasterImageAllocateCallback)" /> method to 
		///       stop LEADTOOLS from creating any disk images whatever. The <see cref="T:Leadtools.ImageProcessing.RotateCommand" /> used in the example will
		///       internally create a new <see cref="T:Leadtools.RasterImage" /> object. By default, the user has no control on the memory
		///       model for this image, however, by using this callback, the user can control (and change) the memory model used.</para>
		///   </para>
		///   <code lang="VB">      Private Sub SetRasterImageAllocateCallbackExample()
		///    Try
		///       ' Set the LEADTOOLS temporary directory to a value we can watch easily
		///       RasterDefaults.TemporaryDirectory = "C:\Temp\LEADTOOLS"
		///       ' Install a callback to notify us when LEADTOOLS images are created
		///       ' IMPORTANT: SetRasterImageAllocateCallback is global and not thread safe. It will fire
		///       ' for each image being created after this point, so if the action you are performing in the
		///       ' callback requires synchronzation, add the required code. For what this sample is trying
		///       ' to accomplish, our solution is perfectly safe and no synchronization is needed.
		///       RasterDefaults.SetRasterImageAllocateCallback(AddressOf MyRasterImageAllocateCallback)
		///
		///       ' We want conventional memory and nothing else
		///       Dim flags As RasterMemoryFlags = RasterMemoryFlags.Conventional Or RasterMemoryFlags.NoDisk Or RasterMemoryFlags.NoTiled
		///       ' Create a huge RasterImage
		///       Using img As RasterImage = New RasterImage(flags, 20000, 20000, 24, RasterByteOrder.Bgr, RasterViewPerspective.TopLeft, Nothing, Nothing, 0)
		///          ' Rotate it 90 degrees, this will have a memory size greater than the default
		///          ' size of conventional memory and cause LEADTOOLS to switch to a disk or tiled memory
		///          ' model. In the callback below, we instruct LEADTOOLS to only use conventional memory so the command
		///          ' will throw an out of memory exception as expected.
		///          Dim cmd As New RotateCommand
		///          cmd.Angle = 90 * 100
		///          ' Exception will be thrown inside here: No Memory since our callback
		///          ' will be called and we instruct LEADTOOLS to not use disk
		///          cmd.Run(img)
		///       End Using
		///    Catch ex As Exception
		///       ' Show the error
		///       Console.WriteLine(ex.Message)
		///    End Try
		/// End Sub
		///
		/// Private Shared Function MyRasterImageAllocateCallback(ByVal data As RasterImageAllocateData) As RasterExceptionCode
		///    Console.WriteLine("Trying to allocate:")
		///    Console.WriteLine("   Memory: {0}", data.MemoryFlags)
		///    Console.WriteLine("   Size: {0} by {1}", data.Width, data.Height)
		///    Console.WriteLine("   BPP: {0}, Order: {1}", data.BitsPerPixel, data.Order)
		///    Console.WriteLine("   Size: {0}", data.Size)
		///
		///    ' Note, all values beside MemoryFlags are read only and cannot be changed
		///
		///    ' We want conventional memory and nothing else, so change this
		///    data.MemoryFlags = RasterMemoryFlags.Conventional Or RasterMemoryFlags.NoTiled Or RasterMemoryFlags.NoDisk
		///
		///    ' If you remove the code above, the toolkit will most probably switch to disk or tiled memory model
		///    ' and creating this huge image will be successful, however, we only want conventional
		///    ' memory in this example, and out of memory exception is the expected behavior of this
		///    ' example
		///
		///    ' Let LEADTOOLS continue with creating the image process
		///    ' You can return any other value to abort
		///    Return RasterExceptionCode.Success
		/// End Function</code>
		///   <code lang="CS">      private void SetRasterImageAllocateCallbackExample()
		/// {
		///    try
		///    {
		///       // Set the LEADTOOLS temporary directory to a value we can watch easily
		///       RasterDefaults.TemporaryDirectory = Path.Combine(LEAD_VARS.ImagesDir,@"Temp\LEADTOOLS");
		///       // Install a callback to notify us when LEADTOOLS images are created
		///       // IMPORTANT: SetRasterImageAllocateCallback is global and not thread safe. It will fire
		///       // for each image being created after this point, so if the action you are performing in the
		///       // callback requires synchronzation, add the required code. For what this sample is trying
		///       // to accomplish, our solution is perfectly safe and no synchronization is needed.
		///       RasterDefaults.SetRasterImageAllocateCallback(new RasterImageAllocateCallback(MyRasterImageAllocateCallback));
		///
		///       // We want conventional memory and nothing else
		///       RasterMemoryFlags flags = RasterMemoryFlags.Conventional | RasterMemoryFlags.NoDisk | RasterMemoryFlags.NoTiled;
		///       // Create a huge RasterImage
		///       using(RasterImage img = new RasterImage(flags, 20000, 20000, 24, RasterByteOrder.Bgr, RasterViewPerspective.TopLeft, null, null, 0))
		///       {
		///          // Rotate it 90 degrees, this will have a memory size greater than the default
		///          // size of conventional memory and cause LEADTOOLS to switch to a disk or tiled memory
		///          // model. In the callback below, we instruct LEADTOOLS to only use conventional memory so the command
		///          // will throw an out of memory exception as expected.
		///          Leadtools.ImageProcessing.RotateCommand cmd = new Leadtools.ImageProcessing.RotateCommand();
		///          cmd.Angle = 90 * 100;
		///          // Exception will be thrown inside here: No Memory since our callback
		///          // will be called and we instruct LEADTOOLS to not use disk
		///          cmd.Run(img);
		///       }
		///    }
		///    catch(Exception ex)
		///    {
		///       // Show the error
		///       Console.WriteLine(ex.Message);
		///    }
		/// }
		///
		/// private static RasterExceptionCode MyRasterImageAllocateCallback(RasterImageAllocateData data)
		/// {
		///    Console.WriteLine("Trying to allocate:");
		///    Console.WriteLine("   Memory: {0}", data.MemoryFlags);
		///    Console.WriteLine("   Size: {0} by {1}", data.Width, data.Height);
		///    Console.WriteLine("   BPP: {0}, Order: {1}", data.BitsPerPixel, data.Order);
		///    Console.WriteLine("   Size: {0}", data.Size);
		///
		///    // Note, all values beside MemoryFlags are read only and cannot be changed
		///
		///    // We want conventional memory and nothing else, so change this
		///    data.MemoryFlags = RasterMemoryFlags.Conventional | RasterMemoryFlags.NoTiled | RasterMemoryFlags.NoDisk;
		///
		///    // If you remove the code above, the toolkit will most probably switch to disk or tiled memory model
		///    // and creating this huge image will be successful, however, we only want conventional
		///    // memory in this example, and out of memory exception is the expected behavior of this
		///    // example
		///
		///    // Let LEADTOOLS continue with creating the image process
		///    // You can return any other value to abort
		///    return RasterExceptionCode.Success;
		/// }
		///
		///    static class LEAD_VARS
		///    {
		/// public const string ImagesDir = @"C:\Users\Public\Documents\LEADTOOLS Images";
		///    }</code>
		/// </example>
		// Token: 0x060005D7 RID: 1495 RVA: 0x000038A4 File Offset: 0x00002CA4
		public static RasterImageAllocateCallback SetRasterImageAllocateCallback(RasterImageAllocateCallback callback)
		{
			RasterImageAllocateCallback result = RasterDefaults.a;
			RasterDefaults.a = callback;
			if (RasterDefaults.a != null)
			{
				RasterDefaults.a = <Module>.__unep@?MyAllocateBitmapCallback@?A0xf9baeb41@Leadtools@@$$FYAHPEAU_ALLOCATEBITMAPCALLBACKDATA@@PEAX@Z;
			}
			else
			{
				RasterDefaults.a = 0L;
			}
			<Module>.L_SetAllocateBitmapCallback(RasterDefaults.a, null, null, null);
			return result;
		}

		// Token: 0x060005D8 RID: 1496 RVA: 0x000038EC File Offset: 0x00002CEC
		internal unsafe static int DoRasterImageAllocateCallback(_ALLOCATEBITMAPCALLBACKDATA* pData)
		{
			if (RasterDefaults.a != null)
			{
				RasterImageAllocateData rasterImageAllocateData = new RasterImageAllocateData(pData);
				int result = (int)RasterDefaults.a(rasterImageAllocateData);
				rasterImageAllocateData.CopyTo(pData);
				return result;
			}
			return 1;
		}

		/// <summary>Gets or sets the maximum number of threads used during processing. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>An <see cref="T:System.Int32" /> value that represents the maximum number of threads used during processing. Must be a value greater than or equals to 0. Default
		///       value is the number of CPUs/Cores in the current machine (<see cref="P:System.Environment.ProcessorCount">System.Environment.ProcessorCount</see>).</value>
		/// <remarks>
		///   <para>
		///     <strong>Note:</strong> this property is currently supported by LEADTOOLS for Silverlight only.</para>
		///   <para>Using two threads with a dual core machine or two CPUs will increase the processing speed significantly if the processing supports parallel
		///       processing. Currently only the LEADTOOLS JPEG2000 Encoder and Decoder are using this property. More LEADTOOLS encoders/decoders may use this
		///       property in the future.</para>
		///   <para>Possible values are:</para>
		///   <list type="table">
		///     <listheader>
		///       <term>Value</term>
		///       <description>Description</description>
		///     </listheader>
		///     <item>
		///       <term>0</term>
		///       <description>
		///         <para>The toolkit will pick the proper number of running threads based on the number of CPUs/Cores of the current machines. Note:
		///       the toolkit will calculate this value internally and set it. Getting the value of this property will never return 0.</para>
		///       </description>
		///     </item>
		///     <item>
		///       <term>1</term>
		///       <description>Use one thread only. In this case, the toolkit will not create extra threads for the processing, instead, all operations
		///       will be performed in the main thread.</description>
		///     </item>
		///     <item>
		///       <term>2</term>
		///       <description>Use two threads. The toolkit will create a maximum of two threads for processing if needed.</description>
		///     </item>
		///     <item>
		///       <term>N</term>
		///       <description>Use N threads. The toolkit will create a maximum of N threads for processing if needed.</description>
		///     </item>
		///   </list>
		///   <para>Values less than zero will be rejected. Large values, more than the number of CPU/Cores, will not increase performance and might cause
		///       resource usage overload which could lead to processing failure.</para>
		///   <para>The <see cref="P:Leadtools.RasterDefaults.MaximumThreadCount" /> property is a global resource used by all LEADTOOLS and is not thread-safe. Make sure to
		///       use property thread synchronization if required.</para>
		/// </remarks>
		/// <example>
		///   <para />
		///   <code lang="VB">      Private Sub RasterDefaultsMaximumThreadCountExample()
		///    Using codecs As New RasterCodecs
		///       'This is a speed test using multithreading JPEG2000 load, to conduct this test correctly the machine has to have multiple CPUs/Cores.
		///       Dim image As RasterImage
		///
		///       'This is just load the binaries.
		///       image = codecs.Load(Path.Combine(LEAD_VARS.ImagesDir, "Image1.j2k"))
		///
		///       'Load with MaximumThreadCount equal to the number of CPUs/Cores first.
		///       RasterDefaults.MaximumThreadCount = 0
		///       Dim time As DateTime = DateTime.Now
		///       image = codecs.Load(Path.Combine(LEAD_VARS.ImagesDir, "Image1.j2k"))
		///       Console.WriteLine(" JPEG2000 load time {0} / thread {1}", DateTime.Now - time, RasterDefaults.MaximumThreadCount)
		///
		///       'Load with MaximumThreadCount equal one.
		///       RasterDefaults.MaximumThreadCount = 1
		///       time = DateTime.Now
		///       image = codecs.Load(Path.Combine(LEAD_VARS.ImagesDir, "Image1.j2k"))
		///       Console.WriteLine(" JPEG2000 load time {0} / thread {1}", DateTime.Now - time, RasterDefaults.MaximumThreadCount)
		///       image.Dispose()
		///    End Using
		/// End Sub
		///
		///    Public NotInheritable Class LEAD_VARS
		/// Public Const ImagesDir As String = "C:\Users\Public\Documents\LEADTOOLS Images"
		///    End Class</code>
		///   <code lang="CS">      private void RasterDefaultsMaximumThreadCountExample()
		/// {
		///    using (RasterCodecs codecs = new RasterCodecs())
		///    {
		///       //This is a speed test using multithreading JPEG2000 load, to conduct this test correctly the machine has to have multiple CPUs/Cores.
		///       RasterImage image;
		///       //This is just load the binaries.
		///       image = codecs.Load(Path.Combine(LEAD_VARS.ImagesDir, "Image1.j2k"));
		///
		///       // Load with MaximumThreadCount equal to the number of CPUs/Cores first.
		///       RasterDefaults.MaximumThreadCount = 0;
		///       DateTime time = DateTime.Now;
		///       image = codecs.Load(Path.Combine(LEAD_VARS.ImagesDir,"Image1.j2k"));
		///       Console.WriteLine(" JPEG2000 load time {0} / thread {1}", DateTime.Now - time, RasterDefaults.MaximumThreadCount);
		///
		///       // Load with MaximumThreadCount equal one.
		///       RasterDefaults.MaximumThreadCount = 1;
		///       time = DateTime.Now;
		///       image = codecs.Load(Path.Combine(LEAD_VARS.ImagesDir, "Image1.j2k"));
		///       Console.WriteLine(" JPEG2000 load time {0} / thread {1}", DateTime.Now - time, RasterDefaults.MaximumThreadCount);
		///       image.Dispose();
		///    }
		/// }
		///
		///    static class LEAD_VARS
		///    {
		/// public const string ImagesDir = @"C:\Users\Public\Documents\LEADTOOLS Images";
		///    }</code>
		/// </example>
		// Token: 0x17000025 RID: 37
		// (get) Token: 0x060005D9 RID: 1497 RVA: 0x00003988 File Offset: 0x00002D88
		// (set) Token: 0x060005DA RID: 1498 RVA: 0x000039D4 File Offset: 0x00002DD4
		public static int MaximumThreadCount
		{
			get
			{
				if (RasterDefaults.a == -1)
				{
					try
					{
						RasterDefaults.a = Environment.ProcessorCount;
					}
					catch (Exception)
					{
						RasterDefaults.a = 1;
					}
				}
				return RasterDefaults.a;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentOutOfRangeException("MaximumThreadCount", "Must be a value equals to or greater than 0");
				}
				int num = 1;
				if (value == 0)
				{
					try
					{
						num = Environment.ProcessorCount;
						goto IL_28;
					}
					catch (Exception)
					{
						num = 1;
						goto IL_28;
					}
				}
				num = value;
				IL_28:
				RasterDefaults.a = num;
			}
		}

		/// <summary>Gets or sets the horizontal resolution used when creating new <see cref="T:Leadtools.RasterImage" /> objects. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>
		///       An integer value that specifies the horizontal resolution used when creating new <see cref="T:Leadtools.RasterImage" /> objects.
		///       This value must be an integer value greater than zero.
		///       </value>
		/// <noremarks />
		/// <example>
		///       For an example, refer to <see cref="T:Leadtools.RasterDefaults" />.
		///       </example>
		// Token: 0x17000024 RID: 36
		// (get) Token: 0x060005DB RID: 1499 RVA: 0x0001B7A8 File Offset: 0x0001ABA8
		// (set) Token: 0x060005DC RID: 1500 RVA: 0x00003A2C File Offset: 0x00002E2C
		public static int XResolution
		{
			get
			{
				return <Module>.L_GetDefaultXResolution();
			}
			set
			{
				<Module>.L_SetDefaultXResolution(value);
			}
		}

		/// <summary>Gets or sets the vertical resolution used when creating new <see cref="T:Leadtools.RasterImage" /> objects. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>
		///       An integer value that specifies the vertical resolution used when creating new <see cref="T:Leadtools.RasterImage" /> objects.
		///       This value must be an integer value greater than zero.
		///       </value>
		/// <noremarks />
		/// <example>
		///       For an example, refer to <see cref="T:Leadtools.RasterDefaults" />.
		///       </example>
		// Token: 0x17000023 RID: 35
		// (get) Token: 0x060005DD RID: 1501 RVA: 0x00003A40 File Offset: 0x00002E40
		// (set) Token: 0x060005DE RID: 1502 RVA: 0x00003A54 File Offset: 0x00002E54
		public static int YResolution
		{
			get
			{
				return <Module>.L_GetDefaultYResolution();
			}
			set
			{
				<Module>.L_SetDefaultYResolution(value);
			}
		}

		/// <summary>Gets or sets a value that specifies the default dithering method to use when converting an image from 64, 48, 32, 24, or
		///       16 bits per pixel to 8 bits per pixel or fewer. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>
		///       A <see cref="T:Leadtools.RasterDitheringMethod" /> enumeration value that specifies the default dithering method to use when converting an image from 64, 48, 32, 24, or
		///       16 bits per pixel to 8 bits per pixel or fewer.
		///       </value>
		/// <noremarks />
		/// <example>
		///       For an example, refer to <see cref="T:Leadtools.RasterDefaults" />.
		///       </example>
		// Token: 0x17000022 RID: 34
		// (get) Token: 0x060005DF RID: 1503 RVA: 0x00003A68 File Offset: 0x00002E68
		// (set) Token: 0x060005E0 RID: 1504 RVA: 0x00003A7C File Offset: 0x00002E7C
		public static RasterDitheringMethod DitheringMethod
		{
			get
			{
				return <Module>.L_GetDefaultDithering();
			}
			set
			{
				RasterException.CheckErrorCode(<Module>.L_DefaultDithering((uint)value));
			}
		}

		/// <summary>Gets or sets a value that specifies the type of memory to use when creating new <see cref="T:Leadtools.RasterImage" /> objects. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>
		///       A <see cref="T:Leadtools.RasterMemoryFlags" /> enumeration value that specifies the type of memory to use when creating new
		///       <see cref="T:Leadtools.RasterImage" /> objects.
		///       </value>
		/// <noremarks />
		/// <example>
		///       For an example, refer to <see cref="T:Leadtools.RasterDefaults" />.
		///       </example>
		// Token: 0x17000021 RID: 33
		// (get) Token: 0x060005E1 RID: 1505 RVA: 0x00003A94 File Offset: 0x00002E94
		// (set) Token: 0x060005E2 RID: 1506 RVA: 0x00003AB0 File Offset: 0x00002EB0
		public unsafe static RasterMemoryFlags MemoryFlags
		{
			get
			{
				uint result = 0U;
				RasterException.CheckErrorCode(<Module>.L_GetDefaultMemoryType(&result));
				return (RasterMemoryFlags)result;
			}
			set
			{
				RasterException.CheckErrorCode(<Module>.L_SetDefaultMemoryType((uint)value));
			}
		}

		/// <summary>Gets or sets a value that specifies the memory restrictions for allocating new <see cref="T:Leadtools.RasterImage" /> objects. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>
		///       A <see cref="T:Leadtools.RasterMemoryThreshold" /> object that specifies the memory restrictions for allocating new
		///       <see cref="T:Leadtools.RasterImage" /> objects.
		///       </value>
		/// <noremarks />
		/// <example>
		///       For an example, refer to <see cref="T:Leadtools.RasterDefaults" />.
		///       </example>
		// Token: 0x17000020 RID: 32
		// (get) Token: 0x060005E3 RID: 1507 RVA: 0x00003AC8 File Offset: 0x00002EC8
		// (set) Token: 0x060005E4 RID: 1508 RVA: 0x00003B24 File Offset: 0x00002F24
		public unsafe static RasterMemoryThreshold MemoryThreshold
		{
			get
			{
				int tiledThreshold = 0;
				long maximumConventionalSize = 0L;
				long num = 0L;
				int conventionalTiles = 0;
				int conventionalBuffers = 0;
				<Module>.L_GetMemoryThresholds(&tiledThreshold, &maximumConventionalSize, &num, &conventionalTiles, &conventionalBuffers);
				RasterMemoryThreshold empty = RasterMemoryThreshold.Empty;
				empty.TiledThreshold = tiledThreshold;
				empty.MaximumConventionalSize = maximumConventionalSize;
				empty.TileSize = (int)num;
				empty.ConventionalTiles = conventionalTiles;
				empty.ConventionalBuffers = conventionalBuffers;
				return empty;
			}
			set
			{
				RasterException.CheckErrorCode(<Module>.L_SetMemoryThresholds(value.TiledThreshold, value.MaximumConventionalSize, (long)value.TileSize, value.ConventionalTiles, value.ConventionalBuffers, 31U));
			}
		}

		/// <summary>Gets or sets Sets a value that specifies the directory in which LEADTOOLS will create temporary files when creating
		///       disk-based <see cref="T:Leadtools.RasterImage" /> objects. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>
		///       A value that specifies the directory in which LEADTOOLS will create temporary files when creating
		///       disk-based <see cref="T:Leadtools.RasterImage" /> objects.
		///       </value>
		/// <noremarks />
		/// <example>
		///       For an example, refer to <see cref="T:Leadtools.RasterDefaults" />.
		///       </example>
		// Token: 0x1700001F RID: 31
		// (get) Token: 0x060005E5 RID: 1509 RVA: 0x00003B64 File Offset: 0x00002F64
		// (set) Token: 0x060005E6 RID: 1510 RVA: 0x00003B8C File Offset: 0x00002F8C
		public unsafe static string TemporaryDirectory
		{
			get
			{
				$ArrayType$$$BY0BAI@_W $ArrayType$$$BY0BAI@_W;
				RasterException.CheckErrorCode(<Module>.L_GetTempDirectory((char*)(&$ArrayType$$$BY0BAI@_W), 264UL));
				return new string((char*)(&$ArrayType$$$BY0BAI@_W));
			}
			set
			{
				ref byte ptr = value;
				if (ref ptr != null)
				{
					ptr = (ulong)RuntimeHelpers.OffsetToStringData + ref ptr;
				}
				ref char char_u0020modopt(IsConst)& = ref ptr;
				RasterException.CheckErrorCode(<Module>.L_SetTempDirectory(ref char_u0020modopt(IsConst)&));
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x060005E7 RID: 1511 RVA: 0x0000184C File Offset: 0x00000C4C
		// (set) Token: 0x060005E8 RID: 1512 RVA: 0x00001860 File Offset: 0x00000C60
		public static bool CompressOnSerialize
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return RasterDefaults.a;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				RasterDefaults.a = value;
			}
		}

		// Token: 0x0400054A RID: 1354
		private static RasterImageAllocateCallback a = null;

		// Token: 0x0400054B RID: 1355
		private static method a = 0L;

		// Token: 0x0400054C RID: 1356
		internal static long _maximumGlobalRasterImageMemory;

		// Token: 0x0400054D RID: 1357
		private static int a = -1;

		// Token: 0x0400054E RID: 1358
		private static bool a = true;
	}
}
