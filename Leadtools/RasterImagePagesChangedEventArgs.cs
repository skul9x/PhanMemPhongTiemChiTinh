using System;

namespace Leadtools
{
	/// <summary>Provides data for the <see cref="E:Leadtools.RasterImage.PagesChanged" /> event. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <remarks>
	///   <para>When images are added/inserted or removed from a <see cref="T:Leadtools.RasterImage" /> object, the <see cref="E:Leadtools.RasterImage.PagesChanged">RasterImage.PagesChanged</see>
	///       event will fire with an instance of the <see cref="T:Leadtools.RasterImagePagesChangedEventArgs" /> class. This instance contains information on what pages has been changed.
	///       The following table will list the methods that would invoke the <see cref="E:Leadtools.RasterImage.PagesChanged">RasterImage.PagesChanged</see> event and what values are
	///       expected.
	///       </para>
	///   <para>
	///     <list type="table">
	///       <listheader>
	///         <term>Method</term>
	///         <description>Values Expected</description>
	///       </listheader>
	///       <item>
	///         <term>
	///           <see cref="M:Leadtools.RasterImage.AddPage(Leadtools.RasterImage)">RasterImage.AddPage</see>
	///         </term>
	///         <description>
	///           <para>For the source image (the <strong>image</strong> parameter):
	///       <see cref="P:Leadtools.RasterImagePagesChangedEventArgs.Action" /> is
	///       <see cref="T:Leadtools.RasterImagePagesChangedAction">RasterImagePagesChangedAction.Removed</see>,
	///       <see cref="P:Leadtools.RasterImagePagesChangedEventArgs.StartIndex" /> is the current page (<see cref="P:Leadtools.RasterImage.Page">RasterImage.Page</see>) and
	///       <see cref="P:Leadtools.RasterImagePagesChangedEventArgs.Count" /> is 1.
	///       </para>
	///           <para>
	///       For the destination image (The this or Me in Visual basic image):
	///       <see cref="P:Leadtools.RasterImagePagesChangedEventArgs.Action" /> is
	///       <see cref="T:Leadtools.RasterImagePagesChangedAction">RasterImagePagesChangedAction.Added</see>,
	///       <see cref="P:Leadtools.RasterImagePagesChangedEventArgs.StartIndex" /> is <see cref="P:Leadtools.RasterImage.PageCount">RasterImage.PageCount</see> since the pages are added at the end and
	///       <see cref="P:Leadtools.RasterImagePagesChangedEventArgs.Count" /> is 1.
	///       </para>
	///         </description>
	///       </item>
	///       <item>
	///         <term>
	///           <see cref="M:Leadtools.RasterImage.AddPages(Leadtools.RasterImage,System.Int32,System.Int32)">RasterImage.AddPages</see>
	///         </term>
	///         <description>
	///           <para>For the source image (the <strong>image</strong> parameter):
	///       <see cref="P:Leadtools.RasterImagePagesChangedEventArgs.Action" /> is
	///       <see cref="T:Leadtools.RasterImagePagesChangedAction">RasterImagePagesChangedAction.Removed</see>,
	///       <see cref="P:Leadtools.RasterImagePagesChangedEventArgs.StartIndex" /> is the value of the <strong>startIndex</strong> parameter and
	///       <see cref="P:Leadtools.RasterImagePagesChangedEventArgs.Count" /> is the value of the <strong>count</strong> parameter.
	///       </para>
	///           <para>
	///       For the destination image (The this or Me in Visual basic image):
	///       <see cref="P:Leadtools.RasterImagePagesChangedEventArgs.Action" /> is
	///       <see cref="T:Leadtools.RasterImagePagesChangedAction">RasterImagePagesChangedAction.Added</see>,
	///       <see cref="P:Leadtools.RasterImagePagesChangedEventArgs.StartIndex" /> is <see cref="P:Leadtools.RasterImage.PageCount">RasterImage.PageCount</see> since the pages are added at the end and
	///       <see cref="P:Leadtools.RasterImagePagesChangedEventArgs.Count" /> is the value of the <strong>count</strong> parameter.
	///       </para>
	///         </description>
	///       </item>
	///       <item>
	///         <term>
	///           <see cref="M:Leadtools.RasterImage.RemovePageAt(System.Int32)">RasterImage.RemovePageAt</see>
	///         </term>
	///         <description>
	///           <see cref="P:Leadtools.RasterImagePagesChangedEventArgs.Action" /> is
	///       <see cref="T:Leadtools.RasterImagePagesChangedAction">RasterImagePagesChangedAction.Removed</see>,
	///       <see cref="P:Leadtools.RasterImagePagesChangedEventArgs.StartIndex" /> is the value of the <strong>pageIndex</strong> and
	///       <see cref="P:Leadtools.RasterImagePagesChangedEventArgs.Count" /> is 1.
	///         </description>
	///       </item>
	///       <item>
	///         <term>
	///           <see cref="M:Leadtools.RasterImage.RemovePages(System.Int32,System.Int32)">RasterImage.RemovePages</see>
	///         </term>
	///         <description>
	///           <see cref="P:Leadtools.RasterImagePagesChangedEventArgs.Action" /> is
	///       <see cref="T:Leadtools.RasterImagePagesChangedAction">RasterImagePagesChangedAction.Removed</see>,
	///       <see cref="P:Leadtools.RasterImagePagesChangedEventArgs.StartIndex" /> is the value of the <strong>startIndex</strong> parameter and
	///       <see cref="P:Leadtools.RasterImagePagesChangedEventArgs.Count" /> is the value of the <strong>count</strong> parameter.
	///         </description>
	///       </item>
	///       <item>
	///         <term>
	///           <see cref="M:Leadtools.RasterImage.RemoveAllPages">RasterImage.RemoveAllPages</see>
	///         </term>
	///         <description>
	///           <see cref="P:Leadtools.RasterImagePagesChangedEventArgs.Action" /> is
	///       <see cref="T:Leadtools.RasterImagePagesChangedAction">RasterImagePagesChangedAction.Removed</see>,
	///       <see cref="P:Leadtools.RasterImagePagesChangedEventArgs.StartIndex" /> is 1 and
	///       <see cref="P:Leadtools.RasterImagePagesChangedEventArgs.Count" /> is <see cref="P:Leadtools.RasterImage.PageCount">RasterImage.PageCount</see>.
	///         </description>
	///       </item>
	///       <item>
	///         <term>
	///           <see cref="M:Leadtools.RasterImage.InsertPage(System.Int32,Leadtools.RasterImage)">RasterImage.InsertPage</see> and <see cref="M:Leadtools.RasterImage.ReplacePage(System.Int32,Leadtools.RasterImage)">RasterImage.ReplacePages</see></term>
	///         <description>
	///           <para>For the source image (the <strong>image</strong> parameter):
	///       <see cref="P:Leadtools.RasterImagePagesChangedEventArgs.Action" /> is
	///       <see cref="T:Leadtools.RasterImagePagesChangedAction">RasterImagePagesChangedAction.Removed</see>,
	///       <see cref="P:Leadtools.RasterImagePagesChangedEventArgs.StartIndex" /> is the current page (<see cref="P:Leadtools.RasterImage.Page">RasterImage.Page</see>) and
	///       <see cref="P:Leadtools.RasterImagePagesChangedEventArgs.Count" /> is 1.
	///       </para>
	///           <para>
	///       For the destination image (The this or Me in Visual basic image):
	///       <see cref="P:Leadtools.RasterImagePagesChangedEventArgs.Action" /> is
	///       <see cref="T:Leadtools.RasterImagePagesChangedAction">RasterImagePagesChangedAction.Added</see>,
	///       <see cref="P:Leadtools.RasterImagePagesChangedEventArgs.StartIndex" /> is the value of the <strong>index</strong> parameter and
	///       <see cref="P:Leadtools.RasterImagePagesChangedEventArgs.Count" /> is 1.
	///       </para>
	///         </description>
	///       </item>
	///       <item>
	///         <term>
	///           <see cref="M:Leadtools.RasterImage.InsertPages(System.Int32,Leadtools.RasterImage,System.Int32,System.Int32)">RasterImage.InsertPages</see> and <see cref="M:Leadtools.RasterImage.ReplacePages(System.Int32,Leadtools.RasterImage,System.Int32,System.Int32)">RasterImage.ReplacePages</see></term>
	///         <description>
	///           <para>For the source image (the <strong>image</strong> parameter):
	///       <see cref="P:Leadtools.RasterImagePagesChangedEventArgs.Action" /> is
	///       <see cref="T:Leadtools.RasterImagePagesChangedAction">RasterImagePagesChangedAction.Removed</see>,
	///       <see cref="P:Leadtools.RasterImagePagesChangedEventArgs.StartIndex" /> is the value of the <strong>startIndex</strong> parameter and
	///       <see cref="P:Leadtools.RasterImagePagesChangedEventArgs.Count" /> is the value of the <strong>count</strong> parameter.
	///       </para>
	///           <para>
	///       For the destination image (The this or Me in Visual basic image):
	///       <see cref="P:Leadtools.RasterImagePagesChangedEventArgs.Action" /> is
	///       <see cref="T:Leadtools.RasterImagePagesChangedAction">RasterImagePagesChangedAction.Added</see>,
	///       <see cref="P:Leadtools.RasterImagePagesChangedEventArgs.StartIndex" /> is the value of the <strong>index</strong> parameter and
	///       <see cref="P:Leadtools.RasterImagePagesChangedEventArgs.Count" /> is the value of the <strong>count</strong> parameter.
	///       </para>
	///         </description>
	///       </item>
	///       <item>
	///         <term>
	///           <see cref="M:Leadtools.RasterImage.Dispose">RasterImage.Dispose</see>
	///         </term>
	///         <description>
	///           <see cref="P:Leadtools.RasterImagePagesChangedEventArgs.Action" /> is
	///       <see cref="T:Leadtools.RasterImagePagesChangedAction">RasterImagePagesChangedAction.Removed</see>,
	///       <see cref="P:Leadtools.RasterImagePagesChangedEventArgs.StartIndex" /> is 1 and
	///       <see cref="P:Leadtools.RasterImagePagesChangedEventArgs.Count" /> is the number of pages in the current <see cref="T:Leadtools.RasterImage" />.
	///         </description>
	///       </item>
	///     </list>
	///   </para>
	/// </remarks>
	/// <example>
	///   <para />
	///   <code lang="VB">      Public Sub PagesChangedExample()
	///    Dim codecs As New RasterCodecs()
	///
	///    Dim srcFileName1 As String = Path.Combine(LEAD_VARS.ImagesDir, "eye.gif")
	///    Dim srcFileName2 As String = Path.Combine(LEAD_VARS.ImagesDir, "image1.cmp")
	///
	///    ' Load the multi-page image
	///    Dim srcImage As RasterImage = codecs.Load(srcFileName1)
	///    AddHandler srcImage.PagesChanged, AddressOf Image_PagesChanged
	///
	///    ' Show the number of pages in this file
	///    Console.WriteLine("Pages in the image: {0}", srcImage.PageCount)
	///
	///    ' Show and change the active page
	///    Console.WriteLine("Active page: {0}", srcImage.Page)
	///    srcImage.Page = 3
	///    Console.WriteLine("Active page: {0}", srcImage.Page)
	///    srcImage.Page = 1
	///
	///    ' Load a single page image and add it to the end
	///    Dim pageImage As RasterImage = codecs.Load(srcFileName2)
	///    AddHandler pageImage.PagesChanged, AddressOf Image_PagesChanged
	///    Console.WriteLine("Adding a single page")
	///    srcImage.AddPage(pageImage)
	///    Console.WriteLine("Pages in the image: {0}", srcImage.PageCount)
	///
	///    ' Load a multi page image and add a few pages to this image
	///    pageImage = codecs.Load(srcFileName1)
	///    AddHandler pageImage.PagesChanged, AddressOf Image_PagesChanged
	///    Console.WriteLine("Adding multi-pages")
	///    srcImage.AddPages(pageImage, 1, 2)
	///    Console.WriteLine("Pages in the image: {0}", srcImage.PageCount)
	///
	///    ' Insert a page in the middle
	///    Console.WriteLine("Inserting a page")
	///    srcImage.InsertPage(4, pageImage)
	///    Console.WriteLine("Pages in the image: {0}", srcImage.PageCount)
	///
	///    ' Insert the rest of the pages at the beginning
	///    Console.WriteLine("Inserting pages")
	///    srcImage.InsertPages(0, pageImage, 1, -1)
	///    Console.WriteLine("Pages in the image: {0}", srcImage.PageCount)
	///
	///    ' Remove the first page
	///    Console.WriteLine("Removing a page")
	///    srcImage.RemovePageAt(1)
	///    Console.WriteLine("Pages in the image: {0}", srcImage.PageCount)
	///
	///    ' Remove the last 3 pages
	///    Console.WriteLine("Removing pages")
	///    srcImage.RemovePages(srcImage.PageCount - 3, -1)
	///    Console.WriteLine("Pages in the image: {0}", srcImage.PageCount)
	///
	///    ' Remove all the pages (leaves 1)
	///    Console.WriteLine("Removing all pages")
	///    srcImage.RemoveAllPages()
	///    Console.WriteLine("Pages in the image: {0}", srcImage.PageCount)
	///
	///    srcImage.Dispose()
	///    codecs.Dispose()
	/// End Sub
	///
	/// Private Sub Image_PagesChanged(ByVal sender As Object, ByVal e As RasterImagePagesChangedEventArgs)
	///    Console.WriteLine("Added = {0}, Index = {1}, Count = {2}", e.Action, e.StartIndex, e.Count)
	/// End Sub
	///
	///    Public NotInheritable Class LEAD_VARS
	/// Public Const ImagesDir As String = "C:\Users\Public\Documents\LEADTOOLS Images"
	///    End Class</code>
	///   <code lang="CS">      public void PagesChangedExample()
	/// {
	///    RasterCodecs codecs = new RasterCodecs();
	///
	///    string srcFileName1 = Path.Combine(LEAD_VARS.ImagesDir, "eye.gif");
	///    string srcFileName2 = Path.Combine(LEAD_VARS.ImagesDir,"image1.cmp");
	///
	///    // Load the multi-page image
	///    RasterImage srcImage = codecs.Load(srcFileName1);
	///    srcImage.PagesChanged += new EventHandler&lt;RasterImagePagesChangedEventArgs&gt;(Image_PagesChanged);
	///
	///    // Show the number of pages in this file
	///    Console.WriteLine("Pages in the image: {0}", srcImage.PageCount);
	///
	///    // Show and change the active page
	///    Console.WriteLine("Active page: {0}", srcImage.Page);
	///    srcImage.Page = 3;
	///    Console.WriteLine("Active page: {0}", srcImage.Page);
	///    srcImage.Page = 1;
	///
	///    // Load a single page image and add it to the end
	///    RasterImage pageImage = codecs.Load(srcFileName2);
	///    pageImage.PagesChanged += new EventHandler&lt;RasterImagePagesChangedEventArgs&gt;(Image_PagesChanged);
	///    Console.WriteLine("Adding a single page");
	///    srcImage.AddPage(pageImage);
	///    Console.WriteLine("Pages in the image: {0}", srcImage.PageCount);
	///
	///    // Load a multi page image and add a few pages to this image
	///    pageImage = codecs.Load(srcFileName1);
	///    pageImage.PagesChanged += new EventHandler&lt;RasterImagePagesChangedEventArgs&gt;(Image_PagesChanged);
	///    Console.WriteLine("Adding multi-pages");
	///    srcImage.AddPages(pageImage, 1, 2);
	///    Console.WriteLine("Pages in the image: {0}", srcImage.PageCount);
	///
	///    // Insert a page in the middle
	///    Console.WriteLine("Inserting a page");
	///    srcImage.InsertPage(4, pageImage);
	///    Console.WriteLine("Pages in the image: {0}", srcImage.PageCount);
	///
	///    // Insert the rest of the pages at the beginning
	///    Console.WriteLine("Inserting pages");
	///    srcImage.InsertPages(0, pageImage, 1, -1);
	///    Console.WriteLine("Pages in the image: {0}", srcImage.PageCount);
	///
	///    // Remove the first page
	///    Console.WriteLine("Removing a page");
	///    srcImage.RemovePageAt(1);
	///    Console.WriteLine("Pages in the image: {0}", srcImage.PageCount);
	///
	///    // Remove the last 3 pages
	///    Console.WriteLine("Removing pages");
	///    srcImage.RemovePages(srcImage.PageCount - 3, -1);
	///    Console.WriteLine("Pages in the image: {0}", srcImage.PageCount);
	///
	///    // Remove all the pages (leaves 1)
	///    Console.WriteLine("Removing all pages");
	///    srcImage.RemoveAllPages();
	///    Console.WriteLine("Pages in the image: {0}", srcImage.PageCount);
	///
	///    srcImage.Dispose();
	///    codecs.Dispose();
	/// }
	///
	/// void Image_PagesChanged(object sender, RasterImagePagesChangedEventArgs e)
	/// {
	///    Console.WriteLine("Added = {0}, Index = {1}, Count = {2}", e.Action, e.StartIndex, e.Count);
	/// }
	///
	///    static class LEAD_VARS
	///    {
	/// public const string ImagesDir = @"C:\Users\Public\Documents\LEADTOOLS Images";
	///    }</code>
	///   <code lang="SilverlightCSharp">      public void PagesChangedExample(RasterImage srcImage, RasterImage pageImage1, RasterImage pageImage2)
	/// {
	///    // srcImage is the multi-page image
	///    srcImage.PagesChanged += new EventHandler&lt;RasterImagePagesChangedEventArgs&gt;(Image_PagesChanged);
	///    // Show the number of pages in this file
	///    Debug.WriteLine("Pages in the image: {0}", srcImage.PageCount);
	///
	///    // Show and change the active page
	///    Debug.WriteLine("Active page: {0}", srcImage.Page);
	///    srcImage.Page = 3;
	///    Debug.WriteLine("Active page: {0}", srcImage.Page);
	///    srcImage.Page = 1;
	///
	///    // pageImage1 is a single page image, add it to the end
	///    pageImage1.PagesChanged += new EventHandler&lt;RasterImagePagesChangedEventArgs&gt;(Image_PagesChanged);
	///    Debug.WriteLine("Adding a single page");
	///    srcImage.AddPage(pageImage1);
	///    Debug.WriteLine("Pages in the image: {0}", srcImage.PageCount);
	///
	///    // Load a multi page image and add a few pages to this image
	///    pageImage2.PagesChanged += new EventHandler&lt;RasterImagePagesChangedEventArgs&gt;(Image_PagesChanged);
	///    Debug.WriteLine("Adding multi-pages");
	///    srcImage.AddPages(pageImage2, 1, 2);
	///    Debug.WriteLine("Pages in the image: {0}", srcImage.PageCount);
	///
	///    // Insert a page in the middle
	///    Debug.WriteLine("Inserting a page");
	///    srcImage.InsertPage(4, pageImage2);
	///    Debug.WriteLine("Pages in the image: {0}", srcImage.PageCount);
	///
	///    // Insert the rest of the pages at the beginning
	///    Debug.WriteLine("Inserting pages");
	///    srcImage.InsertPages(0, pageImage2, 1, -1);
	///    Debug.WriteLine("Pages in the image: {0}", srcImage.PageCount);
	///
	///    // Remove the first page
	///    Debug.WriteLine("Removing a page");
	///    srcImage.RemovePageAt(1);
	///    Debug.WriteLine("Pages in the image: {0}", srcImage.PageCount);
	///
	///    // Remove the last 3 pages
	///    Debug.WriteLine("Removing pages");
	///    srcImage.RemovePages(srcImage.PageCount - 3, -1);
	///    Debug.WriteLine("Pages in the image: {0}", srcImage.PageCount);
	///
	///    // Remove all the pages (leaves 1)
	///    Debug.WriteLine("Removing all pages");
	///    srcImage.RemoveAllPages();
	///    Debug.WriteLine("Pages in the image: {0}", srcImage.PageCount);
	///
	///    srcImage.Dispose();
	///    pageImage1.Dispose();
	///    pageImage2.Dispose();
	/// }
	///
	/// void Image_PagesChanged(object sender, RasterImagePagesChangedEventArgs e)
	/// {
	///    Debug.WriteLine("Added = {0}, Index = {1}, Count = {2}", e.Action, e.StartIndex, e.Count);
	/// }</code>
	///   <code lang="SilverlightVB">      Public Sub PagesChangedExample(ByVal srcImage As RasterImage, ByVal pageImage1 As RasterImage, ByVal pageImage2 As RasterImage)
	///    ' srcImage is the multi-page image
	///    AddHandler srcImage.PagesChanged, AddressOf Image_PagesChanged
	///    ' Show the number of pages in this file
	///    Debug.WriteLine("Pages in the image: {0}", srcImage.PageCount)
	///
	///    ' Show and change the active page
	///    Debug.WriteLine("Active page: {0}", srcImage.Page)
	///    srcImage.Page = 3
	///    Debug.WriteLine("Active page: {0}", srcImage.Page)
	///    srcImage.Page = 1
	///
	///    ' pageImage1 is a single page image, add it to the end
	///    AddHandler pageImage1.PagesChanged, AddressOf Image_PagesChanged
	///    Debug.WriteLine("Adding a single page")
	///    srcImage.AddPage(pageImage1)
	///    Debug.WriteLine("Pages in the image: {0}", srcImage.PageCount)
	///
	///    ' Load a multi page image and add a few pages to this image
	///    AddHandler pageImage2.PagesChanged, AddressOf Image_PagesChanged
	///    Debug.WriteLine("Adding multi-pages")
	///    srcImage.AddPages(pageImage2, 1, 2)
	///    Debug.WriteLine("Pages in the image: {0}", srcImage.PageCount)
	///
	///    ' Insert a page in the middle
	///    Debug.WriteLine("Inserting a page")
	///    srcImage.InsertPage(4, pageImage2)
	///    Debug.WriteLine("Pages in the image: {0}", srcImage.PageCount)
	///
	///    ' Insert the rest of the pages at the beginning
	///    Debug.WriteLine("Inserting pages")
	///    srcImage.InsertPages(0, pageImage2, 1, -1)
	///    Debug.WriteLine("Pages in the image: {0}", srcImage.PageCount)
	///
	///    ' Remove the first page
	///    Debug.WriteLine("Removing a page")
	///    srcImage.RemovePageAt(1)
	///    Debug.WriteLine("Pages in the image: {0}", srcImage.PageCount)
	///
	///    ' Remove the last 3 pages
	///    Debug.WriteLine("Removing pages")
	///    srcImage.RemovePages(srcImage.PageCount - 3, -1)
	///    Debug.WriteLine("Pages in the image: {0}", srcImage.PageCount)
	///
	///    ' Remove all the pages (leaves 1)
	///    Debug.WriteLine("Removing all pages")
	///    srcImage.RemoveAllPages()
	///    Debug.WriteLine("Pages in the image: {0}", srcImage.PageCount)
	///
	///    srcImage.Dispose()
	///    pageImage1.Dispose()
	///    pageImage2.Dispose()
	/// End Sub
	///
	/// Private Sub Image_PagesChanged(ByVal sender As Object, ByVal e As RasterImagePagesChangedEventArgs)
	///    Debug.WriteLine("Added = {0}, Index = {1}, Count = {2}", e.Action, e.StartIndex, e.Count)
	/// End Sub</code>
	/// </example>
	// Token: 0x02000247 RID: 583
	public class RasterImagePagesChangedEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:Leadtools.RasterImagePagesChangedEventArgs" /> class. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="action">Indicates whether pages are added, removed or inserted.</param>
		/// <param name="startIndex">The index of the first page being added, removed or inserted.</param>
		/// <param name="count">The number of pages being added, removed or inserted.</param>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterImagePagesChangedEventArgs" />.</example>
		// Token: 0x0600060C RID: 1548 RVA: 0x0000DA80 File Offset: 0x0000CE80
		public RasterImagePagesChangedEventArgs(RasterImagePagesChangedAction action, int startIndex, int count)
		{
			this.a = action;
			this.a = startIndex;
			this.b = count;
		}

		/// <summary>Indicates whether pages are added, removed or inserted. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>A <see cref="T:Leadtools.RasterImagePagesChangedAction" /> enumeration that specifies whether pages are added, removed or inserted.</value>
		/// <remarks>
		///       For more information, refer to <see cref="T:Leadtools.RasterImagePagesChangedEventArgs" />.
		///       </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterImagePagesChangedEventArgs" />.</example>
		// Token: 0x17000030 RID: 48
		// (get) Token: 0x0600060D RID: 1549 RVA: 0x00003CB4 File Offset: 0x000030B4
		public RasterImagePagesChangedAction Action
		{
			get
			{
				return this.a;
			}
		}

		/// <summary>The index of the index of the first page being added, removed inserted. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>A integer value that specifies the index of the first page being added, removed or inserted.</value>
		/// <remarks>
		///       For more information, refer to <see cref="T:Leadtools.RasterImagePagesChangedEventArgs" />.
		///       </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterImagePagesChangedEventArgs" />.</example>
		// Token: 0x1700002F RID: 47
		// (get) Token: 0x0600060E RID: 1550 RVA: 0x00003CC8 File Offset: 0x000030C8
		public int StartIndex
		{
			get
			{
				return this.a;
			}
		}

		/// <summary>The number of pages being added, removed inserted. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>A integer value that specifies the number of pages added, removed or inserted.</value>
		/// <remarks>
		///       For more information, refer to <see cref="T:Leadtools.RasterImagePagesChangedEventArgs" />.
		///       </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterImagePagesChangedEventArgs" />.</example>
		// Token: 0x1700002E RID: 46
		// (get) Token: 0x0600060F RID: 1551 RVA: 0x00003CDC File Offset: 0x000030DC
		public int Count
		{
			get
			{
				return this.b;
			}
		}

		// Token: 0x040007C1 RID: 1985
		private RasterImagePagesChangedAction a;

		// Token: 0x040007C2 RID: 1986
		private int a;

		// Token: 0x040007C3 RID: 1987
		private int b;
	}
}
