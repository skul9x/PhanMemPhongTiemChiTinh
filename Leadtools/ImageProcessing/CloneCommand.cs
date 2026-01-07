using System;
using System.Runtime.InteropServices;

namespace Leadtools.ImageProcessing
{
	/// <summary>Creates a copy of a a <see cref="T:Leadtools.RasterImage" /> object. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <keywords>Copying|Cloning</keywords>
	/// <remarks>
	///   <para>After the command is run, a copy of the current page of the source image will be in the <see cref="P:Leadtools.ImageProcessing.CloneCommand.DestinationImage">CloneCommand.DestinationImage</see> property. This property will
	///       hold a copy of the image, so the user is responsible for freeing this image after using it.</para>
	///   <para>If a region is defined for the image, the region is also copied.</para>
	///   <para>If the source image has more than one page, then you can use the <see cref="P:Leadtools.ImageProcessing.CloneCommand.AllPages">CloneCommand.AllPages</see> property
	///       to control whether to clone all the pages in the image or only the current page.</para>
	///   <para>You can use the <see cref="M:Leadtools.RasterImage.Clone">RasterImage.Clone</see> method instead of this command to create a clone of an image. If
	///       you need to clone a multi-page <see cref="T:Leadtools.RasterImage" /> object, then use the <see cref="M:Leadtools.RasterImage.CloneAll">RasterImage.CloneAll</see> method.
	///       These methods will also clone any metadata (tags, comments and markers) located in the source image however, you lose the benefit of using a progress monitor.</para>
	/// </remarks>
	/// <example>
	///   <para>
	///     <para>This example will load an image and then clone it before saving it back to disk. For an example on how to clone a multi-page image and
	///       show the overall progress monitor, refer to the <see cref="P:Leadtools.ImageProcessing.CloneCommand.AllPages">CloneCommand.AllPages</see> property.</para>
	///   </para>
	///   <code lang="VB">        Public Sub CloneCommandExample()
	///    Dim codecs As RasterCodecs = New RasterCodecs()
	///
	///    Dim srcFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp")
	///
	///    ' Load the source image from disk
	///    Dim image As RasterImage = codecs.Load(srcFileName)
	///
	///    ' Clone it, first, into conventional memory
	///    Dim command As CloneCommand = New CloneCommand()
	///    command.CreateFlags = RasterMemoryFlags.Conventional
	///    command.Run(image)
	///
	///    Dim destImage1 As RasterImage = command.DestinationImage
	///
	///    ' Make sure it is in conventional memory
	///    Console.WriteLine("Memory is: {0}", destImage1.MemoryInformation.MemoryFlags)
	///
	///    ' Clone it again this time to disk memory
	///    command.CreateFlags = RasterMemoryFlags.Disk
	///    command.Run(image)
	///
	///    Dim destImage2 As RasterImage = command.DestinationImage
	///
	///    ' Make sure it is in disk memory
	///    Console.WriteLine("Memory is: {0}", destImage2.MemoryInformation.MemoryFlags)
	///
	///    ' Clean Up
	///    destImage1.Dispose()
	///    destImage2.Dispose()
	///    image.Dispose()
	/// End Sub
	///
	///    Public NotInheritable Class LEAD_VARS
	/// Public Const ImagesDir As String = "C:\Users\Public\Documents\LEADTOOLS Images"
	///    End Class</code>
	///   <code lang="CS">      public void CloneCommandExample()
	/// {
	///    RasterCodecs codecs = new RasterCodecs();
	///
	///    string srcFileName = Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp");
	///
	///    // Load the source image from disk
	///    RasterImage image = codecs.Load(srcFileName);
	///
	///    // Clone it, first, into conventional memory
	///    CloneCommand command = new CloneCommand();
	///    command.CreateFlags = RasterMemoryFlags.Conventional;
	///    command.Run(image);
	///
	///    RasterImage destImage1 = command.DestinationImage;
	///
	///    // Make sure it is in conventional memory
	///    Console.WriteLine("Memory is: {0}", destImage1.MemoryInformation.MemoryFlags);
	///
	///    // Clone it again this time to disk memory
	///    command.CreateFlags = RasterMemoryFlags.Disk;
	///    command.Run(image);
	///
	///    RasterImage destImage2 = command.DestinationImage;
	///
	///    // Make sure it is in disk memory
	///    Console.WriteLine("Memory is: {0}", destImage2.MemoryInformation.MemoryFlags);
	///
	///    // Clean Up
	///    destImage1.Dispose();
	///    destImage2.Dispose();
	///    image.Dispose();
	/// }
	///
	///    static class LEAD_VARS
	///    {
	/// public const string ImagesDir = @"C:\Users\Public\Documents\LEADTOOLS Images";
	///    }</code>
	///   <code lang="SilverlightCSharp">      public void CloneCommandExample(RasterImage image)
	/// {
	///    // Clone it, first, into conventional memory
	///    CloneCommand command = new CloneCommand();
	///    command.CreateFlags = RasterMemoryFlags.Conventional;
	///    command.Run(image);
	///    RasterImage destImage1 = command.DestinationImage;
	///
	///    // Make sure it is in conventional memory
	///    Debug.WriteLine("Memory is: {0}", destImage1.IsConventionalMemory);
	///    Debug.Assert(destImage1.IsConventionalMemory);
	///
	///    // Clone it again this time to disk memory
	///    command.CreateFlags = RasterMemoryFlags.Disk;
	///    command.Run(image);
	///
	///    RasterImage destImage2 = command.DestinationImage;
	///
	///    // Make sure it is in disk memory
	///    Debug.WriteLine("Memory is: {0}", destImage2.IsDiskMemory);
	///    Debug.Assert(destImage1.IsDiskMemory);
	///
	///    // Clean Up
	///    destImage1.Dispose();
	///    destImage2.Dispose();
	///    image.Dispose();
	/// }</code>
	///   <code lang="SilverlightVB">      Public Sub CloneCommandExample(ByVal image As RasterImage)
	///    ' Clone it, first, into conventional memory
	///    Dim command As CloneCommand = New CloneCommand()
	///    command.CreateFlags = RasterMemoryFlags.Conventional
	///    command.Run(image)
	///    Dim destImage1 As RasterImage = command.DestinationImage
	///
	///    ' Make sure it is in conventional memory
	///    Debug.WriteLine("Memory is: {0}", destImage1.IsConventionalMemory)
	///    Debug.Assert(destImage1.IsConventionalMemory)
	///
	///    ' Clone it again this time to disk memory
	///    command.CreateFlags = RasterMemoryFlags.Disk
	///    command.Run(image)
	///
	///    Dim destImage2 As RasterImage = command.DestinationImage
	///
	///    ' Make sure it is in disk memory
	///    Debug.WriteLine("Memory is: {0}", destImage2.IsDiskMemory)
	///    Debug.Assert(destImage1.IsDiskMemory)
	///
	///    ' Clean Up
	///    destImage1.Dispose()
	///    destImage2.Dispose()
	///    image.Dispose()
	/// End Sub</code>
	/// </example>
	// Token: 0x02000264 RID: 612
	public class CloneCommand : RasterCommand
	{
		/// <summary>Initializes a new instance of the <see cref="T:Leadtools.ImageProcessing.CloneCommand" /> class with explicit parameters. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="createFlags">Flags that control memory allocation for the destination image.</param>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.CloneCommand" />.</example>
		// Token: 0x060008BA RID: 2234 RVA: 0x00018BAC File Offset: 0x00017FAC
		public CloneCommand(RasterMemoryFlags createFlags)
		{
			this.a = null;
			this.a = createFlags;
		}

		/// <summary>Initializes a new instance of the <see cref="T:Leadtools.ImageProcessing.CloneCommand" /> class with default parameters. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.CloneCommand" />.</example>
		// Token: 0x060008BB RID: 2235 RVA: 0x00018B88 File Offset: 0x00017F88
		public CloneCommand()
		{
			this.a = null;
			this.a = RasterMemoryFlags.None;
		}

		/// <summary>Overridden. Returns a meaningful name for this command. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <returns>string that is the name of this method.</returns>
		/// <noremarks />
		/// <noexample />
		// Token: 0x060008BC RID: 2236 RVA: 0x00006B98 File Offset: 0x00005F98
		public override string ToString()
		{
			return "Clone";
		}

		/// <summary>Gets the resulting image of this command <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The resulting <see cref="T:Leadtools.RasterImage" />.</value>
		/// <remarks>
		///       After the <see cref="M:Leadtools.ImageProcessing.RasterCommand.Run(Leadtools.RasterImage)" /> method is executed, the result cloned image is in located in the <see cref="P:Leadtools.ImageProcessing.CloneCommand.DestinationImage" />
		///       property.
		///       </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.CloneCommand" /> (or <see cref="P:Leadtools.ImageProcessing.CloneCommand.AllPages" /> for an example on cloning a multi-page image).</example>
		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x060008BD RID: 2237 RVA: 0x00006BAC File Offset: 0x00005FAC
		public RasterImage DestinationImage
		{
			get
			{
				return this.a;
			}
		}

		/// <summary>Gets the source image used in this <see cref="T:Leadtools.ImageProcessing.CloneCommand" /><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>A <see cref="T:Leadtools.RasterImage" /> object that references the source image used in this command (the image passed to the <see cref="M:Leadtools.ImageProcessing.RasterCommand.Run(Leadtools.RasterImage)">RasterCommand.Run</see> method).</value>
		/// <remarks>
		///   <para>If the source image (the image passed to the <see cref="M:Leadtools.ImageProcessing.RasterCommand.Run(Leadtools.RasterImage)">RasterCommand.Run</see> method) contains multiple pages, then you can use the <see cref="P:Leadtools.ImageProcessing.CloneCommand.AllPages" />
		///       property to control whether the <see cref="T:Leadtools.ImageProcessing.CloneCommand" /> will create a copy of the current active page or all the pages in the image.</para>
		///   <para>Note that when the source image has multiple pages and the value of <see cref="P:Leadtools.ImageProcessing.CloneCommand.AllPages" /> was set to <strong>true</strong>, then the <see cref="E:Leadtools.ImageProcessing.RasterCommand.Progress">RasterCommand.Progress</see>
		///       event will fire from 0 to 100 for each page processed. If an overall progress percentage is desired, then you can inspect the
		///       <see cref="P:Leadtools.RasterImage.Page">RasterImage.Page</see> and <see cref="P:Leadtools.RasterImage.PageCount">RasterImage.PageCount</see> properties of the
		///       <see cref="P:Leadtools.ImageProcessing.CloneCommand.SourceImage" /> property to calculate this value as shown in the <see cref="P:Leadtools.ImageProcessing.CloneCommand.AllPages" /> example.</para>
		///   <para>The default value of this property is <strong>false</strong>.</para>
		/// </remarks>
		/// <example>
		///   <para>For an example, refer to <see cref="P:Leadtools.ImageProcessing.CloneCommand.AllPages" />.</para>
		/// </example>
		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x060008BE RID: 2238 RVA: 0x00006BC0 File Offset: 0x00005FC0
		public RasterImage SourceImage
		{
			get
			{
				return this.b;
			}
		}

		/// <summary>Gets or sets the flags that control memory allocation for the destination image. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>
		///   <see cref="T:Leadtools.RasterMemoryFlags" /> flags that control memory allocation for the destination image.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.CloneCommand" />.</example>
		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x060008BF RID: 2239 RVA: 0x00006BD4 File Offset: 0x00005FD4
		// (set) Token: 0x060008C0 RID: 2240 RVA: 0x00006BE8 File Offset: 0x00005FE8
		public RasterMemoryFlags CreateFlags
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

		/// <summary>Gets or sets a value that indicates whether to clone all the pages if the source image is multi-page. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>
		///   <strong>true</strong> to clone all the pages if the source image is multi-page, otherwise; <strong>false</strong>.</value>
		/// <remarks>
		///   <para>If the source image (the image passed to the <see cref="M:Leadtools.ImageProcessing.RasterCommand.Run(Leadtools.RasterImage)">RasterCommand.Run</see> method) contains multiple pages, then you can use the <see cref="P:Leadtools.ImageProcessing.CloneCommand.AllPages" />
		///       property to control whether the <see cref="T:Leadtools.ImageProcessing.CloneCommand" /> will create a copy of the current active page or all the pages in the image.</para>
		///   <para>Note that when the source image has multiple pages and the value of <see cref="P:Leadtools.ImageProcessing.CloneCommand.AllPages" /> was set to <strong>true</strong>, then the <see cref="E:Leadtools.ImageProcessing.RasterCommand.Progress">RasterCommand.Progress</see>
		///       event will fire from 0 to 100 for each page processed. If an overall progress percentage is desired, then you can inspect the
		///       <see cref="P:Leadtools.RasterImage.Page">RasterImage.Page</see> and <see cref="P:Leadtools.RasterImage.PageCount">RasterImage.PageCount</see> properties of the
		///       <see cref="P:Leadtools.ImageProcessing.CloneCommand.SourceImage" /> property to calculate this value as shown in the example below.</para>
		///   <para>The default value of this property is <strong>false</strong> to clone only the current page.</para>
		/// </remarks>
		/// <example>
		///   <para>
		///     <para>This example will clone a multi-page image and shows the over-all progress value.</para>
		///   </para>
		///   <code lang="VB">      Private Sub CloneAllTest()
		///    Dim codecs As New RasterCodecs()
		///    ' Create a multi-page image for testing purposes
		///    Dim image As RasterImage = Nothing
		///    For i As Integer = 1 To 4
		///       Dim pageImage As RasterImage = codecs.Load(Path.Combine(LEAD_VARS.ImagesDir, "\OCR" + i.ToString() + ".tif"))
		///       If IsNothing(image) Then
		///          image = pageImage
		///       Else
		///          image.AddPage(pageImage)
		///          pageImage.Dispose()
		///       End If
		///    next
		///
		///    Console.WriteLine("Input image has {0} pages", image.PageCount)
		///
		///    ' Clone all pages
		///    Dim cloneCmd As New CloneCommand()
		///    cloneCmd.AllPages = True
		///    AddHandler cloneCmd.Progress, AddressOf cloneCmd_Progress
		///    cloneCmd.Run(image)
		///    RemoveHandler cloneCmd.Progress, AddressOf cloneCmd_Progress
		///
		///    Dim destinationImage As RasterImage = cloneCmd.DestinationImage
		///    Console.WriteLine("Cloned image has {0} pages", destinationImage.PageCount)
		///
		///    destinationImage.Dispose()
		///    image.Dispose()
		///    codecs.Dispose()
		/// End Sub
		///
		/// Private Sub cloneCmd_Progress(ByVal sender As Object, ByVal e As RasterCommandProgressEventArgs)
		///    ' By using the SourceImage property of the CloneCommand we can find out
		///    ' the progress for the current page as well as the overall
		///    Dim cmd As CloneCommand = DirectCast(sender, CloneCommand)
		///
		///    Dim overallPercent As Integer
		///
		///    If cmd.AllPages AndAlso cmd.SourceImage.PageCount &gt; 1 Then
		///       ' For multiple-pages, the command will fire the Progress event from 0 to 100 for each page
		///       ' Use the source image Page property to find out where we are in overall completetion
		///       overallPercent = ((cmd.SourceImage.Page - 1) * 100 + e.Percent) \ cmd.SourceImage.PageCount
		///    Else
		///       ' Otherwise, the percent is the same as the current page
		///       overallPercent = e.Percent
		///    End If
		///
		///    Console.WriteLine("Current page completion: {0} of {1} - {2}% - Overall image completion {3}%", cmd.SourceImage.Page, cmd.SourceImage.PageCount, e.Percent, overallPercent)
		/// End Sub
		///
		///    Public NotInheritable Class LEAD_VARS
		/// Public Const ImagesDir As String = "C:\Users\Public\Documents\LEADTOOLS Images"
		///    End Class</code>
		///   <code lang="CS">      private void CloneAllTest()
		/// {
		///    RasterCodecs codecs = new RasterCodecs();
		///    // Create a multi-page image for testing purposes
		///    RasterImage image = null;
		///    for(int i = 1; i &lt;= 4; i++)
		///    {
		///       RasterImage pageImage = codecs.Load(Path.Combine(LEAD_VARS.ImagesDir,"OCR" + i.ToString() + ".tif"));
		///       if(image == null)
		///          image = pageImage;
		///       else
		///       {
		///          image.AddPage(pageImage);
		///          pageImage.Dispose();
		///       }
		///    }
		///
		///    Console.WriteLine("Input image has {0} pages", image.PageCount);
		///
		///    // Clone all pages
		///    CloneCommand cloneCmd = new CloneCommand();
		///    cloneCmd.AllPages = true;
		///    cloneCmd.Progress += new EventHandler&lt;RasterCommandProgressEventArgs&gt;(cloneCmd_Progress);
		///    cloneCmd.Run(image);
		///    cloneCmd.Progress -= new EventHandler&lt;RasterCommandProgressEventArgs&gt;(cloneCmd_Progress);
		///
		///    RasterImage destinationImage = cloneCmd.DestinationImage;
		///    Console.WriteLine("Cloned image has {0} pages", destinationImage.PageCount);
		///
		///    destinationImage.Dispose();
		///    image.Dispose();
		///    codecs.Dispose();
		/// }
		///
		/// private void cloneCmd_Progress(object sender, RasterCommandProgressEventArgs e)
		/// {
		///    // By using the SourceImage property of the CloneCommand we can find out
		///    // the progress for the current page as well as the overall
		///    CloneCommand cmd = sender as CloneCommand;
		///
		///    int overallPercent;
		///
		///    if(cmd.AllPages &amp;&amp; cmd.SourceImage.PageCount &gt; 1)
		///    {
		///       // For multiple-pages, the command will fire the Progress event from 0 to 100 for each page
		///       // Use the source image Page property to find out where we are in overall completetion
		///       overallPercent = ((cmd.SourceImage.Page - 1) * 100 + e.Percent) / cmd.SourceImage.PageCount;
		///    }
		///    else
		///    {
		///       // Otherwise, the percent is the same as the current page
		///       overallPercent = e.Percent;
		///    }
		///
		///    Console.WriteLine("Current page completion: {0} of {1} - {2}% - Overall image completion {3}%", cmd.SourceImage.Page, cmd.SourceImage.PageCount, e.Percent, overallPercent);
		/// }
		///
		///    static class LEAD_VARS
		///    {
		/// public const string ImagesDir = @"C:\Users\Public\Documents\LEADTOOLS Images";
		///    }</code>
		///   <code lang="SilverlightCSharp">      private void CloneAllTest(RasterImage image1, RasterImage image2, RasterImage image3, RasterImage image4)
		/// {
		///    // Create a multi-page image for testing purposes
		///    RasterImage image = null;
		///    image = image1;
		///    image.AddPage(image2);
		///    image.AddPage(image3);
		///    image.AddPage(image4);
		///    Debug.WriteLine("Input image has {0} pages", image.PageCount);
		///
		///    // Clone all pages
		///    CloneCommand cloneCmd = new CloneCommand();
		///    cloneCmd.AllPages = true;
		///    cloneCmd.Progress += new EventHandler&lt;RasterCommandProgressEventArgs&gt;(cloneCmd_Progress);
		///    cloneCmd.Run(image);
		///    cloneCmd.Progress -= new EventHandler&lt;RasterCommandProgressEventArgs&gt;(cloneCmd_Progress);
		///
		///    RasterImage destinationImage = cloneCmd.DestinationImage;
		///    Debug.WriteLine("Cloned image has {0} pages", destinationImage.PageCount);
		///
		///    destinationImage.Dispose();
		///    image.Dispose();
		///    image1.Dispose();
		///    image2.Dispose();
		///    image3.Dispose();
		///    image4.Dispose();
		/// }
		///
		/// private void cloneCmd_Progress(object sender, RasterCommandProgressEventArgs e)
		/// {
		///    // By using the SourceImage property of the CloneCommand we can find out
		///    // the progress for the current page as well as the overall
		///    CloneCommand cmd = sender as CloneCommand;
		///
		///    int overallPercent;
		///
		///    if(cmd.AllPages &amp;&amp; cmd.SourceImage.PageCount &gt; 1)
		///    {
		///       // For multiple-pages, the command will fire the Progress event from 0 to 100 for each page
		///       // Use the source image Page property to find out where we are in overall completetion
		///       overallPercent = ((cmd.SourceImage.Page - 1) * 100 + e.Percent) / cmd.SourceImage.PageCount;
		///    }
		///    else
		///    {
		///       // Otherwise, the percent is the same as the current page
		///       overallPercent = e.Percent;
		///    }
		///
		///    Debug.WriteLine("Current page completion: {0} of {1} - {2}% - Overall image completion {3}%", cmd.SourceImage.Page, cmd.SourceImage.PageCount, e.Percent, overallPercent);
		/// }</code>
		///   <code lang="SilverlightVB">      Private Sub CloneAllTest(ByVal image1 As RasterImage, ByVal image2 As RasterImage, ByVal image3 As RasterImage, ByVal image4 As RasterImage)
		///    ' Create a multi-page image for testing purposes
		///    Dim image As RasterImage = Nothing
		///    image = image1
		///    image.AddPage(image2)
		///    image.AddPage(image3)
		///    image.AddPage(image4)
		///    Debug.WriteLine("Input image has {0} pages", image.PageCount)
		///
		///    ' Clone all pages
		///    Dim cloneCmd As CloneCommand = New CloneCommand()
		///    cloneCmd.AllPages = True
		///    AddHandler cloneCmd.Progress, AddressOf cloneCmd_Progress
		///    cloneCmd.Run(image)
		///    RemoveHandler cloneCmd.Progress, AddressOf cloneCmd_Progress
		///
		///    Dim destinationImage As RasterImage = cloneCmd.DestinationImage
		///    Debug.WriteLine("Cloned image has {0} pages", destinationImage.PageCount)
		///
		///    destinationImage.Dispose()
		///    image.Dispose()
		///    image1.Dispose()
		///    image2.Dispose()
		///    image3.Dispose()
		///    image4.Dispose()
		/// End Sub
		///
		/// Private Sub cloneCmd_Progress(ByVal sender As Object, ByVal e As RasterCommandProgressEventArgs)
		///    ' By using the SourceImage property of the CloneCommand we can find out
		///    ' the progress for the current page as well as the overall
		///    Dim cmd As CloneCommand = TryCast(sender, CloneCommand)
		///
		///    Dim overallPercent As Integer
		///
		///    If cmd.AllPages AndAlso cmd.SourceImage.PageCount &gt; 1 Then
		///       ' For multiple-pages, the command will fire the Progress event from 0 to 100 for each page
		///       ' Use the source image Page property to find out where we are in overall completetion
		///       overallPercent = ((cmd.SourceImage.Page - 1) * 100 + e.Percent) / cmd.SourceImage.PageCount
		///    Else
		///       ' Otherwise, the percent is the same as the current page
		///       overallPercent = e.Percent
		///    End If
		///
		///    Debug.WriteLine("Current page completion: {0} of {1} - {2}% - Overall image completion {3}%", cmd.SourceImage.Page, cmd.SourceImage.PageCount, e.Percent, overallPercent)
		/// End Sub</code>
		/// </example>
		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x060008C1 RID: 2241 RVA: 0x00006BFC File Offset: 0x00005FFC
		// (set) Token: 0x060008C2 RID: 2242 RVA: 0x00006C10 File Offset: 0x00006010
		public bool AllPages
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return this.a;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				this.a = value;
			}
		}

		/// <exclude />
		// Token: 0x060008C3 RID: 2243 RVA: 0x00018BD0 File Offset: 0x00017FD0
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			int num = 1;
			this.a = null;
			this.b = image;
			int result;
			try
			{
				bool flag = this.a;
				if (flag && image.PageCount != 1)
				{
					int page = image.Page;
					RasterImage rasterImage = null;
					try
					{
						int num2 = 1;
						while (num2 <= image.PageCount && num == 1)
						{
							image.Page = num2;
							_BITMAPHANDLE* ptr = (_BITMAPHANDLE*)image.CurrentBitmapHandle.ToPointer();
							_BITMAPHANDLE bitmaphandle;
							<Module>.LT_Namespace.L_SetMemory<struct\u0020_BITMAPHANDLE>(&bitmaphandle, 0, 284UL);
							RasterMemoryFlags rasterMemoryFlags = this.a;
							if (rasterMemoryFlags == RasterMemoryFlags.None)
							{
								num = <Module>.L_CopyBitmap(&bitmaphandle, ptr, 284U);
							}
							else
							{
								RasterMemoryFlags rasterMemoryFlags2 = rasterMemoryFlags;
								num = <Module>.L_CopyBitmap2(&bitmaphandle, ptr, 284U, (uint)rasterMemoryFlags2);
							}
							if (num == 1)
							{
								if (rasterImage == null)
								{
									IntPtr bitmapHandle = new IntPtr((void*)(&bitmaphandle));
									rasterImage = RasterImage.CreateFromBitmapHandle(bitmapHandle);
								}
								else
								{
									IntPtr bitmapHandle2 = new IntPtr((void*)(&bitmaphandle));
									RasterImage rasterImage2 = RasterImage.CreateFromBitmapHandle(bitmapHandle2, true);
									rasterImage.AddPage(rasterImage2);
									CloneCommand.a(rasterImage2);
								}
							}
							num2++;
						}
						this.a = rasterImage;
					}
					finally
					{
						image.Page = page;
					}
					if (num != 1 && rasterImage != null)
					{
						CloneCommand.a(rasterImage);
					}
				}
				else
				{
					_BITMAPHANDLE* ptr2 = (_BITMAPHANDLE*)bitmap.ToPointer();
					_BITMAPHANDLE bitmaphandle2;
					<Module>.LT_Namespace.L_SetMemory<struct\u0020_BITMAPHANDLE>(&bitmaphandle2, 0, 284UL);
					RasterMemoryFlags rasterMemoryFlags = this.a;
					if (rasterMemoryFlags == RasterMemoryFlags.None)
					{
						num = <Module>.L_CopyBitmap(&bitmaphandle2, ptr2, 284U);
					}
					else
					{
						RasterMemoryFlags rasterMemoryFlags3 = rasterMemoryFlags;
						num = <Module>.L_CopyBitmap2(&bitmaphandle2, ptr2, 284U, (uint)rasterMemoryFlags3);
					}
					if (num == 1)
					{
						IntPtr bitmapHandle3 = new IntPtr((void*)(&bitmaphandle2));
						this.a = RasterImage.CreateFromBitmapHandle(bitmapHandle3);
					}
					else
					{
						<Module>.L_FreeBitmap(&bitmaphandle2);
					}
				}
				result = num;
			}
			finally
			{
				this.b = null;
			}
			return result;
		}

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x060008C4 RID: 2244 RVA: 0x00098E78 File Offset: 0x00098278
		internal override bool UseCopyStatusCallback
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return true;
			}
		}

		// Token: 0x060008C5 RID: 2245 RVA: 0x00018DB0 File Offset: 0x000181B0
		private static void a(RasterImage A_0)
		{
			if (A_0 != null)
			{
				((IDisposable)A_0).Dispose();
			}
		}

		// Token: 0x04000849 RID: 2121
		private RasterImage a;

		// Token: 0x0400084A RID: 2122
		private RasterMemoryFlags a;

		// Token: 0x0400084B RID: 2123
		private bool a;

		// Token: 0x0400084C RID: 2124
		private RasterImage b;
	}
}
