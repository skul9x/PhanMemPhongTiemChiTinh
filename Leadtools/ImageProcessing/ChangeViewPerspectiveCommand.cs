using System;
using System.Runtime.InteropServices;

namespace Leadtools.ImageProcessing
{
	/// <summary>Rotates and flips the image data as necessary to achieve the desired view perspective. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <keywords>View perspective|Rotating|Flipping|Images|Image coordinates|Display coordinates</keywords>
	/// <remarks>
	///   <para>The <see cref="P:Leadtools.ImageProcessing.ChangeViewPerspectiveCommand.ViewPerspective" /> is the arrangement of pixels in the image. 
	///       This command references image coordinates, which are often different 
	///       from the display coordinates of an image. </para>
	///   <para>Use this command to change the data and the <see cref="P:Leadtools.ImageProcessing.ChangeViewPerspectiveCommand.ViewPerspective" /> to simplify
	///       calculations that involve image coordinates. 
	///       This method does not affect the image display. 
	///       For more information, refer to <see cref="T:Leadtools.Topics.AccountingForViewPerspective">Accounting for View Perspective</see>.</para>
	/// </remarks>
	/// <example>
	///   <para>This example will load an image and then change its view perspective.</para>
	///   <code lang="VB">        Public Sub ChangeViewPerspectiveCommandExample()
	///    Dim codecs As RasterCodecs = New RasterCodecs()
	///
	///    Dim srcFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp")
	///
	///    ' Load the source image from disk
	///    Dim image As RasterImage = codecs.Load(srcFileName)
	///
	///    ' Check the view perspective
	///    Console.WriteLine("Original view perspective = {0}", image.ViewPerspective)
	///
	///    ' If the view perspective is TopLeft, change to BottomLeft and vise versa
	///    Dim viewPerspective As RasterViewPerspective = image.ViewPerspective
	///    If viewPerspective = RasterViewPerspective.TopLeft Then
	///       viewPerspective = RasterViewPerspective.BottomLeft
	///    Else
	///       viewPerspective = RasterViewPerspective.TopLeft
	///    End If
	///
	///    ' Change the image view perspective
	///    Dim command As ChangeViewPerspectiveCommand = New ChangeViewPerspectiveCommand()
	///    command.ViewPerspective = viewPerspective
	///    command.InPlace = True
	///
	///    command.Run(image)
	///
	///    ' Re-check the view perspective
	///    Console.WriteLine("New view perspective = {0}", image.ViewPerspective)
	///    Debug.Assert(image.ViewPerspective = viewPerspective)
	///
	///    ' Clean up
	///    image.Dispose()
	/// End Sub
	///
	///    Public NotInheritable Class LEAD_VARS
	/// Public Const ImagesDir As String = "C:\Users\Public\Documents\LEADTOOLS Images"
	///    End Class</code>
	///   <code lang="CS">      public void ChangeViewPerspectiveCommandExample()
	/// {
	///    RasterCodecs codecs = new RasterCodecs();
	///
	///    string srcFileName = Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp");
	///
	///    // Load the source image from disk
	///    RasterImage image = codecs.Load(srcFileName);
	///
	///    // Check the view perspective
	///    Console.WriteLine("Original view perspective = {0}", image.ViewPerspective);
	///
	///    // If the view perspective is TopLeft, change to BottomLeft and vise versa
	///    RasterViewPerspective viewPerspective = image.ViewPerspective;
	///    if(viewPerspective == RasterViewPerspective.TopLeft)
	///       viewPerspective = RasterViewPerspective.BottomLeft;
	///    else
	///       viewPerspective = RasterViewPerspective.TopLeft;
	///
	///    // Change the image view perspective
	///    ChangeViewPerspectiveCommand command = new ChangeViewPerspectiveCommand();
	///    command.ViewPerspective = viewPerspective;
	///    command.InPlace = true;
	///
	///    command.Run(image);
	///
	///    // Re-check the view perspective
	///    Console.WriteLine("New view perspective = {0}", image.ViewPerspective);
	///    Debug.Assert(image.ViewPerspective == viewPerspective);
	///
	///    // Clean up
	///    image.Dispose();
	/// }
	///
	///    static class LEAD_VARS
	///    {
	/// public const string ImagesDir = @"C:\Users\Public\Documents\LEADTOOLS Images";
	///    }</code>
	///   <code lang="SilverlightCSharp">      public void ChangeViewPerspectiveCommandExample(RasterImage image)
	/// {
	///    RasterCodecs codecs = new RasterCodecs();
	///    // Check the view perspective
	///    Debug.WriteLine("Original view perspective = {0}", image.ViewPerspective);
	///
	///    // If the view perspective is TopLeft, change to BottomLeft and vise versa
	///    RasterViewPerspective viewPerspective = image.ViewPerspective;
	///    if(viewPerspective == RasterViewPerspective.TopLeft)
	///       viewPerspective = RasterViewPerspective.BottomLeft;
	///    else
	///       viewPerspective = RasterViewPerspective.TopLeft;
	///
	///    // Change the image view perspective
	///    ChangeViewPerspectiveCommand command = new ChangeViewPerspectiveCommand();
	///    command.ViewPerspective = viewPerspective;
	///    command.InPlace = true;
	///
	///    command.Run(image);
	///
	///    // Re-check the view perspective
	///    Debug.WriteLine("New view perspective = {0}", image.ViewPerspective);
	///    Debug.Assert(image.ViewPerspective == viewPerspective);
	///
	///    // Clean up
	///    image.Dispose();
	/// }</code>
	///   <code lang="SilverlightVB">      Public Sub ChangeViewPerspectiveCommandExample(ByVal image As RasterImage)
	///    Dim codecs As RasterCodecs = New RasterCodecs()
	///    ' Check the view perspective
	///    Debug.WriteLine("Original view perspective = {0}", image.ViewPerspective)
	///
	///    ' If the view perspective is TopLeft, change to BottomLeft and vise versa
	///    Dim viewPerspective As RasterViewPerspective = image.ViewPerspective
	///    If viewPerspective = RasterViewPerspective.TopLeft Then
	///       viewPerspective = RasterViewPerspective.BottomLeft
	///    Else
	///       viewPerspective = RasterViewPerspective.TopLeft
	///    End If
	///
	///    ' Change the image view perspective
	///    Dim command As ChangeViewPerspectiveCommand = New ChangeViewPerspectiveCommand()
	///    command.ViewPerspective = viewPerspective
	///    command.InPlace = True
	///
	///    command.Run(image)
	///
	///    ' Re-check the view perspective
	///    Debug.WriteLine("New view perspective = {0}", image.ViewPerspective)
	///    Debug.Assert(image.ViewPerspective = viewPerspective)
	///
	///    ' Clean up
	///    image.Dispose()
	/// End Sub</code>
	/// </example>
	// Token: 0x02000269 RID: 617
	public class ChangeViewPerspectiveCommand : RasterCommand
	{
		/// <summary>Initializes a new instance of the <see cref="T:Leadtools.ImageProcessing.ChangeViewPerspectiveCommand" /> class with explicit parameters. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="inPlace">true to convert the source image in place (no copy will be made). false, to
		///       leave the source image unchanged and place the result in the <see cref="P:Leadtools.ImageProcessing.ChangeViewPerspectiveCommand.DestinationImage" /> property.</param>
		/// <param name="viewPerspective">The desired view perspective.</param>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.ChangeViewPerspectiveCommand" />.</example>
		// Token: 0x06000907 RID: 2311 RVA: 0x00018A08 File Offset: 0x00017E08
		public ChangeViewPerspectiveCommand([MarshalAs(UnmanagedType.U1)] bool inPlace, RasterViewPerspective viewPerspective)
		{
			this.a = null;
			this.a = inPlace;
			this.a = viewPerspective;
		}

		/// <summary>Initializes a new instance of the <see cref="T:Leadtools.ImageProcessing.ChangeViewPerspectiveCommand" /> class with default parameters. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.ChangeViewPerspectiveCommand" />.</example>
		// Token: 0x06000908 RID: 2312 RVA: 0x000189E0 File Offset: 0x00017DE0
		public ChangeViewPerspectiveCommand()
		{
			this.a = null;
			this.a = true;
			this.a = RasterViewPerspective.TopLeft;
		}

		/// <summary>Overridden. Returns a meaningful name for this command. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <returns>string that is the name of this method.</returns>
		/// <noremarks />
		/// <noexample />
		// Token: 0x06000909 RID: 2313 RVA: 0x00006ED4 File Offset: 0x000062D4
		public override string ToString()
		{
			return "Change View Perspective";
		}

		/// <summary>Gets the resulting image, if <see cref="P:Leadtools.ImageProcessing.ChangeViewPerspectiveCommand.InPlace" /> is set to true. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>
		///       The resulting image, if <see cref="P:Leadtools.ImageProcessing.ChangeViewPerspectiveCommand.InPlace" /> is set to true.
		///       </value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.ChangeViewPerspectiveCommand" />.</example>
		// Token: 0x170000EA RID: 234
		// (get) Token: 0x0600090A RID: 2314 RVA: 0x00006EE8 File Offset: 0x000062E8
		public RasterImage DestinationImage
		{
			get
			{
				return this.a;
			}
		}

		/// <summary>Determines whether or not the source image is converted in place (or a new image is created). <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true to convert the source image in place (no copy will be made). false, to leave the source image unchanged
		///       and place the result in the <see cref="P:Leadtools.ImageProcessing.ChangeViewPerspectiveCommand.DestinationImage" /> property.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.ChangeViewPerspectiveCommand" />.</example>
		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x0600090B RID: 2315 RVA: 0x00006EFC File Offset: 0x000062FC
		// (set) Token: 0x0600090C RID: 2316 RVA: 0x00006F10 File Offset: 0x00006310
		public bool InPlace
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

		/// <summary>The desired view perspective. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>
		///       The desired view perspective.
		///       </value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.ChangeViewPerspectiveCommand" />.</example>
		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x0600090D RID: 2317 RVA: 0x00006F24 File Offset: 0x00006324
		// (set) Token: 0x0600090E RID: 2318 RVA: 0x00006F38 File Offset: 0x00006338
		public RasterViewPerspective ViewPerspective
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

		/// <exclude />
		// Token: 0x0600090F RID: 2319 RVA: 0x00018A30 File Offset: 0x00017E30
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			this.a = null;
			int result;
			try
			{
				_BITMAPHANDLE* ptr = (_BITMAPHANDLE*)bitmap.ToPointer();
				_BITMAPHANDLE bitmaphandle;
				<Module>.LT_Namespace.L_SetMemory<struct\u0020_BITMAPHANDLE>(&bitmaphandle, 0, 284UL);
				bool flag = this.a;
				_BITMAPHANDLE* ptr2 = flag ? null : (&bitmaphandle);
				RasterViewPerspective rasterViewPerspective = this.a;
				int num = <Module>.L_ChangeBitmapViewPerspective(ptr2, ptr, 284U, (int)rasterViewPerspective);
				if (!this.a)
				{
					IntPtr bitmapHandle = new IntPtr((void*)(&bitmaphandle));
					this.a = RasterImage.CreateFromBitmapHandle(bitmapHandle);
				}
				result = num;
			}
			finally
			{
				bool flag2 = this.a;
				if (flag2)
				{
					changedFlags |= RasterImageChangedFlags.ViewPerspective;
				}
			}
			return result;
		}

		// Token: 0x04000861 RID: 2145
		private RasterImage a;

		// Token: 0x04000862 RID: 2146
		private bool a;

		// Token: 0x04000863 RID: 2147
		private RasterViewPerspective a;
	}
}
