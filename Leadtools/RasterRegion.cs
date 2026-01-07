using System;
using System.IO;
using System.Runtime.InteropServices;
using Leadtools.Internal;

namespace Leadtools
{
	/// <summary>Describes a region of interest in a <see cref="T:Leadtools.RasterImage" /> object. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <remarks>
	///   <para>The <see cref="T:Leadtools.RasterImage" /> object contains a region of interest value that can be used to limit the portion
	///       available for updating when using the image processing command. The region can be set using a geometric shape such as
	///       <see cref="M:Leadtools.RasterImage.AddRectangleToRegion(Leadtools.RasterRegionXForm,Leadtools.LeadRect,Leadtools.RasterRegionCombineMode)">RasterImage.AddRectangleToRegion</see> and
	///       <see cref="M:Leadtools.RasterImage.AddEllipseToRegion(Leadtools.RasterRegionXForm,Leadtools.LeadRect,Leadtools.RasterRegionCombineMode)">RasterImage.AddEllipseToRegion</see> or with image data
	///       attributes such as <see cref="M:Leadtools.RasterImage.AddColorToRegion(Leadtools.RasterColor,Leadtools.RasterRegionCombineMode)">RasterImage.AddColorToRegion</see> and
	///       <see cref="M:Leadtools.RasterImage.AddMaskToRegion(Leadtools.RasterRegionXForm,Leadtools.RasterImage,Leadtools.RasterRegionCombineMode)">RasterImage.AddMaskToRegion</see>.</para>
	///   <para>At any point, you can get a copy of the region inside a <see cref="T:Leadtools.RasterImage" /> object using the
	///       <see cref="M:Leadtools.RasterImage.GetRegion(Leadtools.RasterRegionXForm)">RasterImage.GetRegion</see> method and update the region inside an image
	///       using the <see cref="M:Leadtools.RasterImage.SetRegion(Leadtools.RasterRegionXForm,Leadtools.RasterRegion,Leadtools.RasterRegionCombineMode)">RasterImage.SetRegion</see> method.</para>
	///   <para>The <see cref="T:Leadtools.RasterRegion" /> class provides a platform independent representation of a region of interest in an image that can be used in any
	///       platform supported by LEADTOOLS such as GDI, GDI+, WPF and Silverlight.</para>
	///   <para>To convert a LEADTOOLS <see cref="T:Leadtools.RasterRegion" /> object to/from a device dependent region, you can use the following helper classes:</para>
	///   <list type="bullet">
	///     <item>
	///       <description>
	///         <see cref="T:Leadtools.Drawing.RasterRegionConverter">Leadtools.Drawing.RasterRegionConverter</see> to convert to/from a System.Drawing (GDI+) <see cref="T:System.Drawing.Region">System.Drawing.Region</see> or Windows HRGN objects.</description>
	///     </item>
	///     <item>
	///       <description>
	///         <see cref="T:Leadtools.Windows.Media.RasterRegionConverter">Leadtools.Windows.Media.RasterRegionConverter</see> to convert to/from a WPF and Silverlight <see cref="T:System.Windows.Media.Geometry">System.Windows.Media.Geometry</see> object.</description>
	///     </item>
	///   </list>
	///   <para>The <see cref="T:Leadtools.RasterRegion" /> class implements the <see cref="T:System.IDisposable" /> interface, so you must call <see cref="M:System.IDisposable.Dispose" /> on any
	///       region objects you create after using it.</para>
	///   <para>For more information, refer to <see cref="T:Leadtools.Topics.CreatingaRegion">Creating a Region</see>.</para>
	///   <para>For more information, refer to <see cref="T:L.Topics.SavingARegion">Saving A Region</see>.</para>
	///   <para>For more information, refer to <see cref="T:Leadtools.Topics.WorkingWithTheExistingRegion">Working with the Existing Region</see>.</para>
	/// </remarks>
	/// <example>
	///   <para />
	///   <code lang="VB">      Public Sub RasterRegionExample()
	///    Dim codecs As New RasterCodecs()
	///
	///    Dim srcFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp")
	///    Dim destFileName1 As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1_WithRegion1.bmp")
	///    Dim destFileName2 As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1_WithRegion2.bmp")
	///
	///    ' Load the source image
	///    Using image As RasterImage = codecs.Load(srcFileName, 0, CodecsLoadByteOrder.BgrOrGray, 1, 1)
	///       ' Create a new rectangular RasterRegion
	///       Using region As New RasterRegion(New LeadRect(20, 30, 100, 200))
	///          ' Show this region properties
	///          Console.WriteLine("IsEmpty: {0}\nBounds: {1}", region.IsEmpty, region.GetBounds())
	///
	///          ' Set it into the image
	///          image.SetRegion(Nothing, region, RasterRegionCombineMode.Set)
	///
	///          ' Fill the image with a color and save it to disk to show the region
	///          Dim cmd As New FillCommand(RasterColor.FromKnownColor(RasterKnownColor.Yellow))
	///          cmd.Run(image)
	///
	///          codecs.Save(image, destFileName1, RasterImageFormat.Bmp, 24)
	///
	///          ' Clear this region
	///          region.MakeEmpty()
	///
	///          ' Show its properties
	///          Console.WriteLine("IsEmpty: {0}\nBounds: {1}", region.IsEmpty, region.GetBounds())
	///
	///          ' Set it into the image and fill again with red, notice
	///          ' that this will fill the whole image since
	///          ' the region is now empty
	///          image.SetRegion(Nothing, region, RasterRegionCombineMode.Set)
	///
	///          cmd = New FillCommand(RasterColor.FromKnownColor(RasterKnownColor.Red))
	///          cmd.Run(image)
	///
	///          codecs.Save(image, destFileName2, RasterImageFormat.Bmp, 24)
	///       End Using
	///    End Using
	///
	///    codecs.Dispose()
	/// End Sub
	///
	///    Public NotInheritable Class LEAD_VARS
	/// Public Const ImagesDir As String = "C:\Users\Public\Documents\LEADTOOLS Images"
	///    End Class</code>
	///   <code lang="CS">      public void RasterRegionExample()
	/// {
	///    RasterCodecs codecs = new RasterCodecs();
	///
	///    string srcFileName = Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp");
	///    string destFileName1 = Path.Combine(LEAD_VARS.ImagesDir, "Image1_WithRegion1.bmp");
	///    string destFileName2 = Path.Combine(LEAD_VARS.ImagesDir, "Image1_WithRegion2.bmp");
	///
	///    // Load the source image
	///    using(RasterImage image = codecs.Load(srcFileName, 0, CodecsLoadByteOrder.BgrOrGray, 1, 1))
	///    {
	///       // Create a new rectangular RasterRegion
	///       using(RasterRegion region = new RasterRegion(new LeadRect(20, 30, 100, 200)))
	///       {
	///          // Show this region properties
	///          Console.WriteLine("IsEmpty: {0}\nBounds: {1}", region.IsEmpty, region.GetBounds());
	///
	///          // Set it into the image
	///          image.SetRegion(null, region, RasterRegionCombineMode.Set);
	///
	///          // Fill the image with a color and save it to disk to show the region
	///          FillCommand cmd = new FillCommand(RasterColor.FromKnownColor(RasterKnownColor.Yellow));
	///          cmd.Run(image);
	///
	///          codecs.Save(image, destFileName1, RasterImageFormat.Bmp, 24);
	///
	///          // Clear this region
	///          region.MakeEmpty();
	///
	///          // Show its properties
	///          Console.WriteLine("IsEmpty: {0}\nBounds: {1}", region.IsEmpty, region.GetBounds());
	///
	///          // Set it into the image and fill again with red, notice
	///          // that this will fill the whole image since
	///          // the region is now empty
	///          image.SetRegion(null, region, RasterRegionCombineMode.Set);
	///
	///          cmd = new FillCommand(RasterColor.FromKnownColor(RasterKnownColor.Red));
	///          cmd.Run(image);
	///
	///          codecs.Save(image, destFileName2, RasterImageFormat.Bmp, 24);
	///       }
	///    }
	///
	///    codecs.Dispose();
	/// }
	///
	///    static class LEAD_VARS
	///    {
	/// public const string ImagesDir = @"C:\Users\Public\Documents\LEADTOOLS Images";
	///    }</code>
	/// </example>
	// Token: 0x0200025F RID: 607
	public class RasterRegion : IDisposable
	{
		/// <summary>Initializes a new <see cref="T:Leadtools.RasterRegion" /> from the specified data. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="data">A an array of <see cref="T:System.Byte" /> that defines the interior of the new <see cref="T:Leadtools.RasterRegion" /></param>
		/// <remarks>
		///   <para>You can get the data that defines a region by creating a <see cref="T:Leadtools.RasterRegion" /> using any of the region methods and using
		///       the <see cref="M:Leadtools.RasterRegion.GetData" /> method to obtain the data.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="M:Leadtools.RasterRegion.GetData" />.</example>
		// Token: 0x0600077C RID: 1916 RVA: 0x00017CC8 File Offset: 0x000170C8
		public RasterRegion(byte[] data)
		{
			this.SetData(data);
		}

		// Token: 0x0600077D RID: 1917 RVA: 0x0001798C File Offset: 0x00016D8C
		internal unsafe RasterRegion(_LEADRGN* leadRegion, [MarshalAs(UnmanagedType.U1)] bool makeCopy)
		{
			_LEADRGN* ptr = null;
			if (makeCopy && leadRegion != null)
			{
				RasterException.CheckErrorCode(<Module>.L_CopyLeadRgn(&ptr, leadRegion));
			}
			else
			{
				ptr = leadRegion;
			}
			this.a = ptr;
		}

		/// <summary>Initializes a new <see cref="T:Leadtools.RasterRegion" /> from the specified <see cref="T:Leadtools.LeadRect" /> structure. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="rect">A <see cref="T:Leadtools.LeadRect" /> structure that defines the interior of the new <see cref="T:Leadtools.RasterRegion" />.</param>
		/// <remarks>
		///   <para>This method creates a new <see cref="T:Leadtools.RasterRegion" /> with a rectangular interior. The interior is defined by the <paramref name="rect" /> parameter.</para>
		///   <para>For more information, refer to <see cref="T:Leadtools.Topics.CreatingaRegion">Creating a Region</see>.</para>
		///   <para>For more information, refer to <see cref="T:L.Topics.SavingARegion">Saving A Region</see>.</para>
		///   <para>For more information, refer to <see cref="T:Leadtools.Topics.WorkingWithTheExistingRegion">Working with the Existing Region</see>.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterRegion" /></example>
		// Token: 0x0600077E RID: 1918 RVA: 0x00017950 File Offset: 0x00016D50
		public unsafe RasterRegion(LeadRect rect)
		{
			tagRECT tagRECT;
			IntPtr dest = new IntPtr((void*)(&tagRECT));
			GeneralConverter.ConvertRect(rect, dest);
			_LEADRGN* ptr = null;
			RasterException.CheckErrorCode(<Module>.CreateLeadRgnRect(&ptr, &tagRECT));
			this.a = ptr;
		}

		/// <summary>Initializes a new empty <see cref="T:Leadtools.RasterRegion" />. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <remarks>
		///   <para>This constructor initializes a new empty <see cref="T:Leadtools.RasterRegion" /> object. The <see cref="P:Leadtools.RasterRegion.IsEmpty" /> property will be <strong>true</strong> and <see cref="M:Leadtools.RasterRegion.GetBounds" /> will return an empty rectangle.</para>
		///   <para>For more information, refer to <see cref="T:Leadtools.Topics.CreatingaRegion">Creating a Region</see>.</para>
		///   <para>For more information, refer to <see cref="T:L.Topics.SavingARegion">Saving A Region</see>.</para>
		///   <para>For more information, refer to <see cref="T:Leadtools.Topics.WorkingWithTheExistingRegion">Working with the Existing Region</see>.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterRegion" /></example>
		// Token: 0x0600077F RID: 1919 RVA: 0x00017934 File Offset: 0x00016D34
		public RasterRegion()
		{
			this.a = null;
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x06000780 RID: 1920 RVA: 0x00006298 File Offset: 0x00005698
		internal unsafe _LEADRGN* LeadRegion
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x06000781 RID: 1921 RVA: 0x000179C0 File Offset: 0x00016DC0
		private unsafe void b()
		{
			_LEADRGN* ptr = this.a;
			if (ptr != null)
			{
				<Module>.L_DeleteLeadRgn((void*)ptr);
			}
		}

		// Token: 0x06000782 RID: 1922 RVA: 0x000179C0 File Offset: 0x00016DC0
		private unsafe void a()
		{
			_LEADRGN* ptr = this.a;
			if (ptr != null)
			{
				<Module>.L_DeleteLeadRgn((void*)ptr);
			}
		}

		/// <summary>Creates an exact copy if this <see cref="T:Leadtools.RasterRegion" />. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <returns>The <see cref="T:Leadtools.RasterRegion" /> that this method creates.</returns>
		/// <noremarks />
		/// <noexample />
		// Token: 0x06000783 RID: 1923 RVA: 0x000179E0 File Offset: 0x00016DE0
		public RasterRegion Clone()
		{
			return new RasterRegion(this.a, true);
		}

		/// <summary>Gets a <see cref="T:Leadtools.LeadRect" /> structure that represents a rectangle that bounds this <see cref="T:Leadtools.RasterRegion" /> in pixels. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <returns>A <see cref="T:Leadtools.LeadRect" /> structure that represents a rectangle that bounds this <see cref="T:Leadtools.RasterRegion" /> in pixels.</returns>
		/// <remarks>
		///   <para>The bounding rectangle is always the smallest possible bounding rectangle of this <see cref="T:Leadtools.RasterRegion" />. The returned rectangle
		///       is empty (all values equals to zero) if the region is empty.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterRegion" />.</example>
		// Token: 0x06000784 RID: 1924 RVA: 0x000179FC File Offset: 0x00016DFC
		public unsafe LeadRect GetBounds()
		{
			LeadRect result = default(LeadRect);
			_LEADRGN* ptr = this.a;
			if (ptr != null)
			{
				int num = *(int*)(ptr + 84L / (long)sizeof(_LEADRGN));
				int num2 = *(int*)(ptr + 80L / (long)sizeof(_LEADRGN));
				LeadRect leadRect = new LeadRect(num2, num, *(int*)(ptr + 88L / (long)sizeof(_LEADRGN)) - num2, *(int*)(ptr + 92L / (long)sizeof(_LEADRGN)) - num);
				result = leadRect;
			}
			else
			{
				LeadRect leadRect2 = new LeadRect(0, 0, 0, 0);
				result = leadRect2;
			}
			return result;
		}

		/// <summary>Tests whether this <see cref="T:Leadtools.RasterRegion" /> has an empty interior. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>
		///   <strong>true</strong> if the interior of this <see cref="T:Leadtools.RasterRegion" /> is empty; otherwise, <strong>false</strong>.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterRegion" />.</example>
		// Token: 0x17000089 RID: 137
		// (get) Token: 0x06000785 RID: 1925 RVA: 0x00017A64 File Offset: 0x00016E64
		public bool IsEmpty
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return ((this.a == null) ? 1 : 0) != 0;
			}
		}

		/// <summary>Initializes this <see cref="T:Leadtools.RasterRegion" /> to an empty interior. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterRegion" />.</example>
		// Token: 0x06000786 RID: 1926 RVA: 0x00017A7C File Offset: 0x00016E7C
		public unsafe void MakeEmpty()
		{
			_LEADRGN* ptr = this.a;
			if (ptr != null)
			{
				<Module>.L_DeleteLeadRgn((void*)ptr);
				this.a = null;
			}
		}

		/// <summary>Updates this <see cref="T:Leadtools.RasterRegion" /> to a combination of itself and the specified <see cref="T:Leadtools.RasterRegion" /><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="region">The <see cref="T:Leadtools.RasterRegion" /> to combine with this <see cref="T:Leadtools.RasterRegion" />.</param>
		/// <param name="combineMode">One of the <see cref="T:Leadtools.RasterRegionCombineMode" /> enumeration members that describes the combine method to use. This cannot be
		///       <see cref="T:Leadtools.RasterRegionCombineMode">RasterRegionCombineMode.AndNotImage</see> or <see cref="T:Leadtools.RasterRegionCombineMode">RasterRegionCombineMode.AndNotRegion</see>. Using
		///       any of these combine method will result in an exception.</param>
		/// <remarks>
		///   <para>For more information, refer to <see cref="T:Leadtools.RasterRegionCombineMode" />.</para>
		/// </remarks>
		/// <example>
		///   <para />
		///   <code lang="VB">      Public Sub RasterRegionCombineRegionExample()
		///    Dim codecs As New RasterCodecs()
		///
		///    Dim srcFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp")
		///    Dim destFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1_CombineRegion.bmp")
		///
		///    ' Load the source image
		///    Using image As RasterImage = codecs.Load(srcFileName, 0, CodecsLoadByteOrder.BgrOrGray, 1, 1)
		///       ' Add a small elliptical region
		///       image.AddEllipseToRegion(Nothing, New LeadRect(0, 0, image.ImageWidth \ 3, image.ImageHeight \ 3), RasterRegionCombineMode.Set)
		///
		///       ' Get this region
		///       Dim region1 As RasterRegion = image.GetRegion(Nothing)
		///       image.MakeRegionEmpty()
		///
		///       ' Add a smaller elliptical region
		///       image.AddEllipseToRegion(Nothing, New LeadRect(0, 0, image.ImageWidth \ 4, image.ImageHeight \ 4), RasterRegionCombineMode.Set)
		///
		///       ' Get this region
		///       Dim region2 As RasterRegion = image.GetRegion(Nothing)
		///       image.MakeRegionEmpty()
		///
		///       ' Combine both regions to contain only the difference between the two
		///       region1.Combine(region2, RasterRegionCombineMode.Xor)
		///       region2.Dispose()
		///
		///       ' Set this region to the image and fill it with yellow
		///       image.SetRegion(Nothing, region1, RasterRegionCombineMode.Set)
		///       region1.Dispose()
		///
		///       Dim cmd As New FillCommand(RasterColor.FromKnownColor(RasterKnownColor.Yellow))
		///       cmd.Run(image)
		///
		///       codecs.Save(image, destFileName, RasterImageFormat.Bmp, 24)
		///    End Using
		///
		///    codecs.Dispose()
		/// End Sub
		///
		///    Public NotInheritable Class LEAD_VARS
		/// Public Const ImagesDir As String = "C:\Users\Public\Documents\LEADTOOLS Images"
		///    End Class</code>
		///   <code lang="CS">      public void RasterRegionCombineRegionExample()
		/// {
		///    RasterCodecs codecs = new RasterCodecs();
		///
		///    string srcFileName = Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp");
		///    string destFileName = Path.Combine(LEAD_VARS.ImagesDir, "Image1_CombineRegion.bmp");
		///
		///    // Load the source image
		///    using(RasterImage image = codecs.Load(srcFileName, 0, CodecsLoadByteOrder.BgrOrGray, 1, 1))
		///    {
		///       // Add a small elliptical region
		///       image.AddEllipseToRegion(null, new LeadRect(0, 0, image.ImageWidth / 3, image.ImageHeight / 3), RasterRegionCombineMode.Set);
		///
		///       // Get this region
		///       RasterRegion region1 = image.GetRegion(null);
		///       image.MakeRegionEmpty();
		///
		///       // Add a smaller elliptical region
		///       image.AddEllipseToRegion(null, new LeadRect(0, 0, image.ImageWidth / 4, image.ImageHeight / 4), RasterRegionCombineMode.Set);
		///
		///       // Get this region
		///       RasterRegion region2 = image.GetRegion(null);
		///       image.MakeRegionEmpty();
		///
		///       // Combine both regions to contain only the difference between the two
		///       region1.Combine(region2, RasterRegionCombineMode.Xor);
		///       region2.Dispose();
		///
		///       // Set this region to the image and fill it with yellow
		///       image.SetRegion(null, region1, RasterRegionCombineMode.Set);
		///       region1.Dispose();
		///
		///       FillCommand cmd = new FillCommand(RasterColor.FromKnownColor(RasterKnownColor.Yellow));
		///       cmd.Run(image);
		///
		///       codecs.Save(image, destFileName, RasterImageFormat.Bmp, 24);
		///    }
		///
		///    codecs.Dispose();
		/// }
		///
		///    static class LEAD_VARS
		///    {
		/// public const string ImagesDir = @"C:\Users\Public\Documents\LEADTOOLS Images";
		///    }</code>
		/// </example>
		// Token: 0x06000787 RID: 1927 RVA: 0x00017B48 File Offset: 0x00016F48
		public unsafe void Combine(RasterRegion region, RasterRegionCombineMode combineMode)
		{
			if (region == null)
			{
				throw new ArgumentNullException("region");
			}
			if (combineMode >= RasterRegionCombineMode.And && (combineMode <= RasterRegionCombineMode.Set || (combineMode > RasterRegionCombineMode.AndNotRegion && combineMode <= RasterRegionCombineMode.SetNot)))
			{
				_LEADRGN* ptr = null;
				RasterException.CheckErrorCode(<Module>.CombineLeadRgn(&ptr, this.a, region.a, (uint)combineMode));
				_LEADRGN* ptr2 = this.a;
				if (ptr2 != null)
				{
					<Module>.L_DeleteLeadRgn((void*)ptr2);
				}
				this.a = ptr;
				return;
			}
			throw new ArgumentException(((RasterRegionCombineMode)combineMode).ToString() + " combine mode is not supported by this method", "combineMode");
		}

		/// <summary>Updates this <see cref="T:Leadtools.RasterRegion" /> to a combination of itself and the specified <see cref="T:Leadtools.LeadRect" /><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="rect">The <see cref="T:Leadtools.LeadRect" /> structure to combine with this <see cref="T:Leadtools.RasterRegion" />.</param>
		/// <param name="combineMode">One of the <see cref="T:Leadtools.RasterRegionCombineMode" /> enumeration members that describes the combine method to use. This cannot be
		///       <see cref="T:Leadtools.RasterRegionCombineMode">RasterRegionCombineMode.AndNotImage</see> or <see cref="T:Leadtools.RasterRegionCombineMode">RasterRegionCombineMode.AndNotRegion</see>. Using
		///       any of these combine method will result in an exception.</param>
		/// <remarks>
		///   <para>For more information, refer to <see cref="T:Leadtools.RasterRegionCombineMode" />.</para>
		/// </remarks>
		/// <example>
		///   <para />
		///   <code lang="VB">      Public Sub RasterRegionCombineRectExample()
		///    Dim codecs As New RasterCodecs()
		///
		///    Dim srcFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp")
		///    Dim destFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1_CombineRect.bmp")
		///
		///    ' Load the source image
		///    Using image As RasterImage = codecs.Load(srcFileName, 0, CodecsLoadByteOrder.BgrOrGray, 1, 1)
		///       ' Add a small elliptical region
		///       image.AddEllipseToRegion(Nothing, New LeadRect(0, 0, image.ImageWidth \ 3, image.ImageHeight \ 3), RasterRegionCombineMode.Set)
		///
		///       ' Get this region
		///       Dim region As RasterRegion = image.GetRegion(Nothing)
		///       image.MakeRegionEmpty()
		///
		///       ' Create a rectangle that fits in this region area
		///       Dim rc As New LeadRect(0, 0, image.ImageWidth \ 4, image.ImageHeight \ 4)
		///
		///       ' Combine the region to contain only the difference between the it and the rectangle
		///       region.Combine(rc, RasterRegionCombineMode.Xor)
		///
		///       ' Set this region to the image and fill it with yellow
		///       image.SetRegion(Nothing, region, RasterRegionCombineMode.Set)
		///
		///       Dim cmd As New FillCommand(RasterColor.FromKnownColor(RasterKnownColor.Yellow))
		///       cmd.Run(image)
		///
		///       codecs.Save(image, destFileName, RasterImageFormat.Bmp, 24)
		///    End Using
		///
		///    codecs.Dispose()
		/// End Sub
		///
		///    Public NotInheritable Class LEAD_VARS
		/// Public Const ImagesDir As String = "C:\Users\Public\Documents\LEADTOOLS Images"
		///    End Class</code>
		///   <code lang="CS">      public void RasterRegionCombineRectExample()
		/// {
		///    RasterCodecs codecs = new RasterCodecs();
		///
		///    string srcFileName = Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp");
		///    string destFileName = Path.Combine(LEAD_VARS.ImagesDir, "Image1_CombineRect.bmp");
		///
		///    // Load the source image
		///    using(RasterImage image = codecs.Load(srcFileName, 0, CodecsLoadByteOrder.BgrOrGray, 1, 1))
		///    {
		///       // Add a small elliptical region
		///       image.AddEllipseToRegion(null, new LeadRect(0, 0, image.ImageWidth / 3, image.ImageHeight / 3), RasterRegionCombineMode.Set);
		///
		///       // Get this region
		///       RasterRegion region = image.GetRegion(null);
		///       image.MakeRegionEmpty();
		///
		///       // Create a rectangle that fits in this region area
		///       LeadRect rc = new LeadRect(0, 0, image.ImageWidth / 4, image.ImageHeight / 4);
		///
		///       // Combine the region to contain only the difference between the it and the rectangle
		///       region.Combine(rc, RasterRegionCombineMode.Xor);
		///
		///       // Set this region to the image and fill it with yellow
		///       image.SetRegion(null, region, RasterRegionCombineMode.Set);
		///
		///       FillCommand cmd = new FillCommand(RasterColor.FromKnownColor(RasterKnownColor.Yellow));
		///       cmd.Run(image);
		///
		///       codecs.Save(image, destFileName, RasterImageFormat.Bmp, 24);
		///    }
		///
		///    codecs.Dispose();
		/// }
		///
		///    static class LEAD_VARS
		///    {
		/// public const string ImagesDir = @"C:\Users\Public\Documents\LEADTOOLS Images";
		///    }</code>
		/// </example>
		// Token: 0x06000788 RID: 1928 RVA: 0x00017AA4 File Offset: 0x00016EA4
		public unsafe void Combine(LeadRect rect, RasterRegionCombineMode combineMode)
		{
			if (combineMode >= RasterRegionCombineMode.And && (combineMode <= RasterRegionCombineMode.Set || (combineMode > RasterRegionCombineMode.AndNotRegion && combineMode <= RasterRegionCombineMode.SetNot)))
			{
				tagRECT tagRECT;
				IntPtr dest = new IntPtr((void*)(&tagRECT));
				GeneralConverter.ConvertRect(rect, dest);
				_LEADRGN* ptr = null;
				RasterException.CheckErrorCode(<Module>.CreateLeadRgnRect(&ptr, &tagRECT));
				_LEADRGN* ptr2 = null;
				int code = <Module>.CombineLeadRgn(&ptr2, this.a, ptr, (uint)combineMode);
				<Module>.L_DeleteLeadRgn((void*)ptr);
				RasterException.CheckErrorCode(code);
				_LEADRGN* ptr3 = this.a;
				if (ptr3 != null)
				{
					<Module>.L_DeleteLeadRgn((void*)ptr3);
				}
				this.a = ptr2;
				return;
			}
			throw new ArgumentException(((RasterRegionCombineMode)combineMode).ToString() + " combine mode is not supported by this method", "combineMode");
		}

		/// <summary>Tests whether the specified <see cref="T:Leadtools.LeadPoint" /> structure is contained within this <see cref="T:Leadtools.RasterRegion" />. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="point">The <see cref="T:Leadtools.LeadPoint" /> structure to test.</param>
		/// <returns>
		///   <strong>true</strong> when point is contained within this <see cref="T:Leadtools.RasterRegion" />; otherwise, <strong>false</strong>.</returns>
		/// <noremarks />
		/// <example>
		///   <para>
		///     <para>This example will create a small elliptical region in an image, gets the <see cref="T:Leadtools.RasterRegion" /> object before resetting the image region. It will
		///       then switch the red and blue component of every pixel inside the region data.</para>
		///   </para>
		///   <code lang="VB">      Public Sub RasterRegionIsVisibleExample()
		///    Dim codecs As New RasterCodecs()
		///
		///    Dim srcFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp")
		///    Dim destFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1_IsVisibleRegion.bmp")
		///
		///    ' Load the source image
		///    Using image As RasterImage = codecs.Load(srcFileName, 0, CodecsLoadByteOrder.BgrOrGray, 1, 1)
		///       ' Add a small elliptical region
		///       image.AddEllipseToRegion(Nothing, New LeadRect(image.ImageWidth \ 3, image.ImageHeight \ 3, image.ImageWidth \ 3, image.ImageHeight \ 3), RasterRegionCombineMode.Set)
		///
		///       ' Get the region
		///       Using region As RasterRegion = image.GetRegion(Nothing)
		///          ' Remove the region from the image
		///          image.MakeRegionEmpty()
		///
		///          ' Loop the image pixels, if it is inside the region, switch
		///          ' the red and blue component of the pixel color
		///          For y As Integer = 0 To image.Height - 1
		///             For x As Integer = 0 To image.Width - 1
		///                ' Check if this pixel is inside the region
		///                If (region.IsVisible(New LeadPoint(x, y))) Then
		///                   ' Yes, flip its R and B component
		///                   Dim color As RasterColor = image.GetPixelColor(y, x)
		///                   color = New RasterColor(color.B, color.G, color.R)
		///                   image.SetPixelColor(y, x, color)
		///                End If
		///             Next
		///          Next
		///       End Using
		///
		///       codecs.Save(image, destFileName, RasterImageFormat.Bmp, 24)
		///    End Using
		///
		///    codecs.Dispose()
		/// End Sub
		///
		///    Public NotInheritable Class LEAD_VARS
		/// Public Const ImagesDir As String = "C:\Users\Public\Documents\LEADTOOLS Images"
		///    End Class</code>
		///   <code lang="CS">      public void RasterRegionIsVisibleExample()
		/// {
		///    RasterCodecs codecs = new RasterCodecs();
		///
		///    string srcFileName = Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp");
		///    string destFileName = Path.Combine(LEAD_VARS.ImagesDir, "Image1_IsVisibleRegion.bmp");
		///
		///    // Load the source image
		///    using(RasterImage image = codecs.Load(srcFileName, 0, CodecsLoadByteOrder.BgrOrGray, 1, 1))
		///    {
		///       // Add a small elliptical region
		///       image.AddEllipseToRegion(null, new LeadRect(image.ImageWidth / 3, image.ImageHeight / 3, image.ImageWidth / 3, image.ImageHeight / 3), RasterRegionCombineMode.Set);
		///
		///       // Get the region
		///       using(RasterRegion region = image.GetRegion(null))
		///       {
		///          // Remove the region from the image
		///          image.MakeRegionEmpty();
		///
		///          // Loop the image pixels, if it is inside the region, switch
		///          // the red and blue component of the pixel color
		///          for(int y = 0; y &lt; image.Height; y++)
		///          {
		///             for(int x = 0; x &lt; image.Width; x++)
		///             {
		///                // Check if this pixel is inside the region
		///                if(region.IsVisible(new LeadPoint(x, y)))
		///                {
		///                   // Yes, flip its R and B component
		///                   RasterColor color = image.GetPixelColor(y, x);
		///                   color = new RasterColor(color.B, color.G, color.R);
		///                   image.SetPixelColor(y, x, color);
		///                }
		///             }
		///          }
		///       }
		///
		///       codecs.Save(image, destFileName, RasterImageFormat.Bmp, 24);
		///    }
		///
		///    codecs.Dispose();
		/// }
		///
		///    static class LEAD_VARS
		///    {
		/// public const string ImagesDir = @"C:\Users\Public\Documents\LEADTOOLS Images";
		///    }</code>
		/// </example>
		// Token: 0x06000789 RID: 1929 RVA: 0x00017BD4 File Offset: 0x00016FD4
		[return: MarshalAs(UnmanagedType.U1)]
		public unsafe bool IsVisible(LeadPoint point)
		{
			_LEADRGN* ptr = this.a;
			return ptr != null && <Module>.L_IsPtInRgn(ptr, point.X, point.Y) != 0;
		}

		/// <summary>Trims this <see cref="T:Leadtools.RasterRegion" /> to fit inside a specified <see cref="T:Leadtools.LeadRect" />. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="rect">A <see cref="T:Leadtools.LeadRect" /> that defines the clipping boundaries.</param>
		/// <noremarks />
		/// <example>
		///   <para>
		///     <para>This example will create a large elliptical region in an image and fill it with yellow. It will then clip this region by 10 pixels from
		///       each side and fill the new region with red.</para>
		///   </para>
		///   <code lang="VB">      Public Sub RasterRegionClipExample()
		///    Dim codecs As New RasterCodecs()
		///
		///    Dim srcFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp")
		///    Dim destFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1_ClipRegion.bmp")
		///
		///    ' Load the source image
		///    Using image As RasterImage = codecs.Load(srcFileName, 0, CodecsLoadByteOrder.BgrOrGray, 1, 1)
		///       ' Add a large elliptical region 
		///       image.AddEllipseToRegion(Nothing, New LeadRect(0, 0, image.ImageWidth, image.ImageHeight), RasterRegionCombineMode.Set)
		///
		///       ' Fill the image with yellow
		///       Dim cmd As New FillCommand(RasterColor.FromKnownColor(RasterKnownColor.Yellow))
		///       cmd.Run(image)
		///
		///       ' Get the region
		///       Using region As RasterRegion = image.GetRegion(Nothing)
		///          ' Clip this region by 10 pixels from each end
		///          Dim bounds As LeadRect = region.GetBounds()
		///          bounds.Inflate(-10, -10)
		///
		///          region.Clip(bounds)
		///
		///          ' Re-set this region into the image
		///          image.SetRegion(Nothing, region, RasterRegionCombineMode.Set)
		///       End Using
		///
		///       ' Now fill with red and save
		///       cmd = New FillCommand(RasterColor.FromKnownColor(RasterKnownColor.Red))
		///       cmd.Run(image)
		///
		///       codecs.Save(image, destFileName, RasterImageFormat.Bmp, 24)
		///    End Using
		///
		///    codecs.Dispose()
		/// End Sub
		///
		///    Public NotInheritable Class LEAD_VARS
		/// Public Const ImagesDir As String = "C:\Users\Public\Documents\LEADTOOLS Images"
		///    End Class</code>
		///   <code lang="CS">      public void RasterRegionClipExample()
		/// {
		///    RasterCodecs codecs = new RasterCodecs();
		///
		///    string srcFileName = Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp");
		///    string destFileName = Path.Combine(LEAD_VARS.ImagesDir, "Image1_ClipRegion.bmp");
		///
		///    // Load the source image
		///    using(RasterImage image = codecs.Load(srcFileName, 0, CodecsLoadByteOrder.BgrOrGray, 1, 1))
		///    {
		///       // Add a large elliptical region 
		///       image.AddEllipseToRegion(null, new LeadRect(0, 0, image.ImageWidth, image.ImageHeight), RasterRegionCombineMode.Set);
		///
		///       // Fill the image with yellow
		///       FillCommand cmd = new FillCommand(RasterColor.FromKnownColor(RasterKnownColor.Yellow));
		///       cmd.Run(image);
		///
		///       // Get the region
		///       using(RasterRegion region = image.GetRegion(null))
		///       {
		///          // Clip this region by 10 pixels from each end
		///          LeadRect bounds = region.GetBounds();
		///          bounds.Inflate(-10, -10);
		///
		///          region.Clip(bounds);
		///
		///          // Re-set this region into the image
		///          image.SetRegion(null, region, RasterRegionCombineMode.Set);
		///       }
		///
		///       // Now fill with red and save
		///       cmd = new FillCommand(RasterColor.FromKnownColor(RasterKnownColor.Red));
		///       cmd.Run(image);
		///
		///       codecs.Save(image, destFileName, RasterImageFormat.Bmp, 24);
		///    }
		///
		///    codecs.Dispose();
		/// }
		///
		///    static class LEAD_VARS
		///    {
		/// public const string ImagesDir = @"C:\Users\Public\Documents\LEADTOOLS Images";
		///    }</code>
		/// </example>
		// Token: 0x0600078A RID: 1930 RVA: 0x00017C0C File Offset: 0x0001700C
		public unsafe void Clip(LeadRect rect)
		{
			if (this.a != null)
			{
				tagRECT tagRECT;
				IntPtr dest = new IntPtr((void*)(&tagRECT));
				GeneralConverter.ConvertRect(rect, dest);
				RasterException.CheckErrorCode(<Module>.ClipLeadRgnRect(this.a, &tagRECT));
			}
		}

		/// <summary>Transforms this <see cref="T:Leadtools.RasterRegion" /> by the specified <see cref="T:Leadtools.RasterRegionXForm" />. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="xform">The <see cref="T:Leadtools.RasterRegionXForm" /> by which to transform this region</param>
		/// <remarks>
		///   <para>The <see cref="P:Leadtools.RasterRegionXForm.ViewPerspective">RasterRegionXForm.ViewPerspective</see> member of <paramref name="xform" /> is ignored
		///       by this method. For more information, refer to <see cref="T:Leadtools.RasterRegionXForm" />.</para>
		/// </remarks>
		/// <example>
		///   <para>
		///     <para>This example will create a large elliptical region in an image and fill it with yellow. It will then transform this region by making it twice
		///       as small and fill the new region with red.</para>
		///   </para>
		///   <code lang="VB">      Public Sub RasterRegionTransformExample()
		///    Dim codecs As New RasterCodecs()
		///
		///    Dim srcFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp")
		///    Dim destFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1_TransformRegion.bmp")
		///
		///    ' Load the source image
		///    Using image As RasterImage = codecs.Load(srcFileName, 0, CodecsLoadByteOrder.BgrOrGray, 1, 1)
		///       ' Add a large elliptical region 
		///       image.AddEllipseToRegion(Nothing, New LeadRect(0, 0, image.ImageWidth, image.ImageHeight), RasterRegionCombineMode.Set)
		///
		///       ' Fill the image with yellow
		///       Dim cmd As New FillCommand(RasterColor.FromKnownColor(RasterKnownColor.Yellow))
		///       cmd.Run(image)
		///
		///       ' Get the region
		///       Using region As RasterRegion = image.GetRegion(Nothing)
		///          ' Transform this region by making it twice as small
		///          Dim bounds As LeadRect = region.GetBounds()
		///
		///          Dim xform As RasterRegionXForm = RasterRegionXForm.Default
		///
		///          xform.XScalarNumerator = 1
		///          xform.XScalarDenominator = 2
		///          xform.YScalarNumerator = 1
		///          xform.YScalarDenominator = 2
		///
		///          xform.XOffset = bounds.Width \ 2
		///          xform.YOffset = bounds.Height \ 2
		///
		///          region.Transform(xform)
		///
		///          ' Re-set this region into the image
		///          image.SetRegion(Nothing, region, RasterRegionCombineMode.Set)
		///       End Using
		///
		///       ' Now fill with red and save
		///       cmd = New FillCommand(RasterColor.FromKnownColor(RasterKnownColor.Red))
		///       cmd.Run(image)
		///
		///       codecs.Save(image, destFileName, RasterImageFormat.Bmp, 24)
		///    End Using
		///
		///    codecs.Dispose()
		/// End Sub
		///
		///    Public NotInheritable Class LEAD_VARS
		/// Public Const ImagesDir As String = "C:\Users\Public\Documents\LEADTOOLS Images"
		///    End Class</code>
		///   <code lang="CS">      public void RasterRegionTransformExample()
		/// {
		///    RasterCodecs codecs = new RasterCodecs();
		///
		///    string srcFileName = Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp");
		///    string destFileName = Path.Combine(LEAD_VARS.ImagesDir, "Image1_TransformRegion.bmp");
		///
		///    // Load the source image
		///    using(RasterImage image = codecs.Load(srcFileName, 0, CodecsLoadByteOrder.BgrOrGray, 1, 1))
		///    {
		///       // Add a large elliptical region 
		///       image.AddEllipseToRegion(null, new LeadRect(0, 0, image.ImageWidth, image.ImageHeight), RasterRegionCombineMode.Set);
		///
		///       // Fill the image with yellow
		///       FillCommand cmd = new FillCommand(RasterColor.FromKnownColor(RasterKnownColor.Yellow));
		///       cmd.Run(image);
		///
		///       // Get the region
		///       using(RasterRegion region = image.GetRegion(null))
		///       {
		///          // Transform this region by making it twice as small
		///          LeadRect bounds = region.GetBounds();
		///
		///          RasterRegionXForm xform = RasterRegionXForm.Default;
		///
		///          xform.XScalarNumerator = 1;
		///          xform.XScalarDenominator = 2;
		///          xform.YScalarNumerator = 1;
		///          xform.YScalarDenominator = 2;
		///
		///          xform.XOffset = bounds.Width / 2;
		///          xform.YOffset = bounds.Height / 2;
		///
		///          region.Transform(xform);
		///
		///          // Re-set this region into the image
		///          image.SetRegion(null, region, RasterRegionCombineMode.Set);
		///       }
		///
		///       // Now fill with red and save
		///       cmd = new FillCommand(RasterColor.FromKnownColor(RasterKnownColor.Red));
		///       cmd.Run(image);
		///
		///       codecs.Save(image, destFileName, RasterImageFormat.Bmp, 24);
		///    }
		///
		///    codecs.Dispose();
		/// }
		///
		///    static class LEAD_VARS
		///    {
		/// public const string ImagesDir = @"C:\Users\Public\Documents\LEADTOOLS Images";
		///    }</code>
		/// </example>
		// Token: 0x0600078B RID: 1931 RVA: 0x00017C44 File Offset: 0x00017044
		public unsafe void Transform(RasterRegionXForm xform)
		{
			if (xform == null)
			{
				throw new ArgumentNullException("xform");
			}
			_LEADRGN* ptr = this.a;
			if (ptr != null)
			{
				if (xform.XScalarDenominator == 0 || xform.YScalarDenominator == 0)
				{
					throw new ArgumentException("RasterRegionXForm.XScalarDenominator and RasterRegionXForm.YScalarDenominator cannot be zero");
				}
				RasterException.CheckErrorCode(<Module>.L_OffsetLeadRgn(ptr, xform.XOffset, xform.YOffset));
				RasterException.CheckErrorCode(<Module>.ScaleLeadRgn(this.a, xform.XScalarNumerator, xform.XScalarDenominator, xform.YScalarNumerator, xform.YScalarDenominator));
			}
		}

		/// <summary>Returns an array of <see cref="T:System.Byte" /> that represents the information that describes this <see cref="T:Leadtools.RasterRegion" />. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <returns>An array of <see cref="T:System.Byte" /> that represents the information that describes this <see cref="T:Leadtools.RasterRegion" />.</returns>
		/// <remarks>
		///   <para>You can use the <see cref="M:Leadtools.RasterRegion.GetData" /> and <see cref="M:Leadtools.RasterRegion.SetData(System.Byte[])" /> methods to save and load the content of a region to disk or memory.</para>
		///   <para>If this <see cref="T:Leadtools.RasterRegion" /> is empty, then this method will return an array of 0 items.</para>
		/// </remarks>
		/// <example>
		///   <para>
		///     <para>This example will loads an image, adds a region to it, gets the <see cref="T:Leadtools.RasterRegion" /> object from the image and set it to disk. It will
		///       then re-load this data from disk and set it back to another image.</para>
		///   </para>
		///   <code lang="VB">      Public Sub RasterRegionDataExample()
		///    Dim codecs As New RasterCodecs()
		///
		///    Dim srcFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp")
		///    Dim destFileName1 As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1_WithRegion1.bmp")
		///    Dim regionFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1_Region.bin")
		///    Dim destFileName2 As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1_WithRegion2.bmp")
		///
		///    Dim region As RasterRegion = Nothing
		///
		///    ' Load the source image
		///    Using image As RasterImage = codecs.Load(srcFileName, 0, CodecsLoadByteOrder.BgrOrGray, 1, 1)
		///       ' Add an elliptical region to it
		///       image.AddEllipseToRegion(Nothing, New LeadRect(0, 0, image.ImageWidth, image.ImageHeight), RasterRegionCombineMode.Set)
		///
		///       ' Fill the image with a color and save it to disk to show the region
		///       Dim cmd As New FillCommand(RasterColor.FromKnownColor(RasterKnownColor.Yellow))
		///       cmd.Run(image)
		///
		///       codecs.Save(image, destFileName1, RasterImageFormat.Bmp, 24)
		///
		///       ' Get the region
		///       region = image.GetRegion(Nothing)
		///    End Using
		///
		///    ' Save this region to disk
		///    Dim data() As Byte = region.GetData()
		///    File.WriteAllBytes(regionFileName, data)
		///
		///    ' Dispose the region
		///    region.Dispose()
		///
		///    ' Now, reload the image and region from disk, set the region into the image directly
		///    ' from the data we save, re-fill and save again
		///    Using image As RasterImage = codecs.Load(srcFileName, 0, CodecsLoadByteOrder.BgrOrGray, 1, 1)
		///       ' Create a region from the data we saved on disk
		///       data = File.ReadAllBytes(regionFileName)
		///       region = New RasterRegion(data)
		///       ' Set this region into the image
		///       image.SetRegion(Nothing, region, RasterRegionCombineMode.Set)
		///       region.Dispose()
		///
		///       ' Fill the image with a color and save it to disk to show the region
		///       Dim cmd As New FillCommand(RasterColor.FromKnownColor(RasterKnownColor.Yellow))
		///       cmd.Run(image)
		///
		///       codecs.Save(image, destFileName2, RasterImageFormat.Bmp, 24)
		///    End Using
		///
		///    codecs.Dispose()
		/// End Sub
		///
		///    Public NotInheritable Class LEAD_VARS
		/// Public Const ImagesDir As String = "C:\Users\Public\Documents\LEADTOOLS Images"
		///    End Class</code>
		///   <code lang="CS">      public void RasterRegionDataExample()
		/// {
		///    RasterCodecs codecs = new RasterCodecs();
		///
		///    string srcFileName = Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp");
		///    string destFileName1 = Path.Combine(LEAD_VARS.ImagesDir, "Image1_WithRegion1.bmp");
		///    string regionFileName = Path.Combine(LEAD_VARS.ImagesDir, "Image1_Region.bin");
		///    string destFileName2 = Path.Combine(LEAD_VARS.ImagesDir, "Image1_WithRegion2.bmp");
		///
		///    RasterRegion region = null;
		///
		///    // Load the source image
		///    using(RasterImage image = codecs.Load(srcFileName, 0, CodecsLoadByteOrder.BgrOrGray, 1, 1))
		///    {
		///       // Add an elliptical region to it
		///       image.AddEllipseToRegion(null, new LeadRect(0, 0, image.ImageWidth, image.ImageHeight), RasterRegionCombineMode.Set);
		///
		///       // Fill the image with a color and save it to disk to show the region
		///       FillCommand cmd = new FillCommand(RasterColor.FromKnownColor(RasterKnownColor.Yellow));
		///       cmd.Run(image);
		///
		///       codecs.Save(image, destFileName1, RasterImageFormat.Bmp, 24);
		///
		///       // Get the region
		///       region = image.GetRegion(null);
		///    }
		///
		///    // Save this region to disk
		///    byte[] data = region.GetData();
		///    File.WriteAllBytes(regionFileName, data);
		///
		///    // Dispose the region
		///    region.Dispose();
		///
		///    // Now, reload the image and region from disk, set the region into the image directly
		///    // from the data we save, re-fill and save again
		///    using(RasterImage image = codecs.Load(srcFileName, 0, CodecsLoadByteOrder.BgrOrGray, 1, 1))
		///    {
		///       // Create a region from the data we saved on disk
		///       data = File.ReadAllBytes(regionFileName);
		///       using(region = new RasterRegion(data))
		///       {
		///          // Set this region into the image
		///          image.SetRegion(null, region, RasterRegionCombineMode.Set);
		///       }
		///
		///       // Fill the image with a color and save it to disk to show the region
		///       FillCommand cmd = new FillCommand(RasterColor.FromKnownColor(RasterKnownColor.Yellow));
		///       cmd.Run(image);
		///
		///       codecs.Save(image, destFileName2, RasterImageFormat.Bmp, 24);
		///    }
		///
		///    codecs.Dispose();
		/// }
		///
		///    static class LEAD_VARS
		///    {
		/// public const string ImagesDir = @"C:\Users\Public\Documents\LEADTOOLS Images";
		///    }</code>
		/// </example>
		// Token: 0x0600078C RID: 1932 RVA: 0x00017CE4 File Offset: 0x000170E4
		public unsafe byte[] GetData()
		{
			if (this.a == null)
			{
				return new byte[0];
			}
			byte[] buffer;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
				binaryWriter.Write(*(int*)(this.a + 80L / (long)sizeof(_LEADRGN)));
				binaryWriter.Write(*(int*)(this.a + 84L / (long)sizeof(_LEADRGN)));
				binaryWriter.Write(*(int*)(this.a + 88L / (long)sizeof(_LEADRGN)));
				binaryWriter.Write(*(int*)(this.a + 92L / (long)sizeof(_LEADRGN)));
				uint num = (uint)(*(long*)(this.a + 96L / (long)sizeof(_LEADRGN)) / 12L);
				binaryWriter.Write(num);
				for (uint num2 = 0U; num2 < num; num2 += 1U)
				{
					long num3 = (long)((ulong)num2 * 12UL);
					binaryWriter.Write((uint)(*(*(long*)(this.a + 104L / (long)sizeof(_LEADRGN)) + num3)));
					binaryWriter.Write((uint)(*(num3 + *(long*)(this.a + 104L / (long)sizeof(_LEADRGN)) + 4L)));
				}
				uint num4 = (uint)((ulong)(*(long*)(this.a + 112L / (long)sizeof(_LEADRGN))) >> 2);
				binaryWriter.Write(num4);
				for (uint num5 = 0U; num5 < num4; num5 += 1U)
				{
					binaryWriter.Write((uint)(*(*(long*)(this.a + 120L / (long)sizeof(_LEADRGN)) + (long)((ulong)num5 * 4UL))));
				}
				buffer = memoryStream.GetBuffer();
			}
			return buffer;
		}

		/// <summary>Ovrrides the data of this <see cref="T:Leadtools.RasterRegion" /> from an array of <see cref="T:System.Byte" />. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="data">An array of <see cref="T:System.Byte" /> that represents the information that describes a <see cref="T:Leadtools.RasterRegion" />.</param>
		/// <remarks>
		///   <para>You can use the <see cref="M:Leadtools.RasterRegion.GetData" /> and <see cref="M:Leadtools.RasterRegion.SetData(System.Byte[])" /> methods to save and load the content of a region to disk or memory.</para>
		///   <para>If <paramref name="data" /> is an array of 0 items or is null (Nothing in Visual Basic), then this method will make the <see cref="T:Leadtools.RasterRegion" />
		///       object empty. This is the equivalant of calling <see cref="M:Leadtools.RasterRegion.MakeEmpty" />.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="M:Leadtools.RasterRegion.GetData" />.</example>
		// Token: 0x0600078D RID: 1933 RVA: 0x00017E40 File Offset: 0x00017240
		public unsafe void SetData(byte[] data)
		{
			_LEADRGN* ptr = this.a;
			if (ptr != null)
			{
				<Module>.L_DeleteLeadRgn((void*)ptr);
				this.a = null;
			}
			if (data != null && data.Length != 0)
			{
				MemoryStream memoryStream = new MemoryStream(data);
				_LEADRGN* ptr2 = null;
				try
				{
					ptr2 = <Module>.L_GlobalAllocInit(1UL, 128UL, 277, (char*)(&<Module>.??_C@_1DE@FIBCAKKB@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAR?$AAa?$AAs?$AAt?$AAe?$AAr?$AAR?$AAe?$AAg?$AAi?$AAo?$AAn?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@));
					if (ptr2 == null)
					{
						throw new RasterException(RasterExceptionCode.NoMemory);
					}
					BinaryReader binaryReader = new BinaryReader(memoryStream);
					*(int*)(ptr2 + 80L / (long)sizeof(_LEADRGN)) = binaryReader.ReadInt32();
					*(int*)(ptr2 + 84L / (long)sizeof(_LEADRGN)) = binaryReader.ReadInt32();
					*(int*)(ptr2 + 88L / (long)sizeof(_LEADRGN)) = binaryReader.ReadInt32();
					*(int*)(ptr2 + 92L / (long)sizeof(_LEADRGN)) = binaryReader.ReadInt32();
					uint num = binaryReader.ReadUInt32();
					if (num > 0U)
					{
						ulong num2 = (ulong)num * 12UL;
						*(long*)(ptr2 + 96L / (long)sizeof(_LEADRGN)) = (long)num2;
						void* ptr3 = <Module>.L_GlobalAlloc(num2, 1UL, 294, (char*)(&<Module>.??_C@_1DE@FIBCAKKB@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAR?$AAa?$AAs?$AAt?$AAe?$AAr?$AAR?$AAe?$AAg?$AAi?$AAo?$AAn?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@));
						_LEADRGN* ptr4 = ptr2 + 104L / (long)sizeof(_LEADRGN);
						*(long*)ptr4 = ptr3;
						if (ptr3 == null)
						{
							throw new RasterException(RasterExceptionCode.NoMemory);
						}
						for (uint num3 = 0U; num3 < num; num3 += 1U)
						{
							long num4 = (long)((ulong)num3 * 12UL);
							*(*(long*)ptr4 + num4) = (int)binaryReader.ReadUInt32();
							*(num4 + *(long*)ptr4 + 4L) = (long)((ulong)binaryReader.ReadUInt32());
						}
					}
					else
					{
						*(long*)(ptr2 + 96L / (long)sizeof(_LEADRGN)) = 0L;
						*(long*)(ptr2 + 104L / (long)sizeof(_LEADRGN)) = 0L;
					}
					uint num5 = binaryReader.ReadUInt32();
					if (num5 > 0U)
					{
						ulong num6 = (ulong)num5 * 4UL;
						*(long*)(ptr2 + 112L / (long)sizeof(_LEADRGN)) = (long)num6;
						void* ptr5 = <Module>.L_GlobalAlloc(num6, 1UL, 316, (char*)(&<Module>.??_C@_1DE@FIBCAKKB@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAR?$AAa?$AAs?$AAt?$AAe?$AAr?$AAR?$AAe?$AAg?$AAi?$AAo?$AAn?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@));
						_LEADRGN* ptr6 = ptr2 + 120L / (long)sizeof(_LEADRGN);
						*(long*)ptr6 = ptr5;
						if (ptr5 == null)
						{
							throw new RasterException(RasterExceptionCode.NoMemory);
						}
						for (uint num7 = 0U; num7 < num5; num7 += 1U)
						{
							uint num8 = binaryReader.ReadUInt32();
							*((ulong)num7 * 4UL + (ulong)(*(long*)ptr6)) = (int)num8;
						}
					}
					else
					{
						*(long*)(ptr2 + 112L / (long)sizeof(_LEADRGN)) = 0L;
						*(long*)(ptr2 + 120L / (long)sizeof(_LEADRGN)) = 0L;
					}
					this.a = ptr2;
					ptr2 = null;
				}
				finally
				{
					if (ptr2 != null)
					{
						<Module>.L_DeleteLeadRgn((void*)ptr2);
					}
					if (memoryStream != null)
					{
						((IDisposable)memoryStream).Dispose();
					}
				}
			}
		}

		/// <summary>Releases all the resources used by this <see cref="T:Leadtools.RasterRegion" />. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="disposing">
		///   <strong>true</strong> to release both managed and unmanaged resources; <strong>false</strong> to release only unmanaged resources.</param>
		/// <remarks>
		///   <para>The <see cref="T:Leadtools.RasterRegion" /> class implements the <see cref="T:System.IDisposable" /> interface, it is recommended that you
		///       follow the standard .NET dispose pattern when using the <see cref="T:Leadtools.RasterRegion" /> class. For more information, refer to
		///       the <see cref="T:System.IDisposable" /> interface documentation in MSDN.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterRegion" />.</example>
		// Token: 0x0600078E RID: 1934 RVA: 0x000062C8 File Offset: 0x000056C8
		protected unsafe virtual void Dispose([MarshalAs(UnmanagedType.U1)] bool A_1)
		{
			if (A_1)
			{
				_LEADRGN* ptr = this.a;
				if (ptr != null)
				{
					<Module>.L_DeleteLeadRgn((void*)ptr);
				}
			}
			else
			{
				try
				{
					this.a();
				}
				finally
				{
					base.Finalize();
				}
			}
		}

		/// <summary>Releases all resources used by this <see cref="T:Leadtools.RasterRegion" />. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <remarks>
		///   <para>The <see cref="T:Leadtools.RasterRegion" /> class implements the <see cref="T:System.IDisposable" /> interface, it is recommended that you
		///       follow the standard .NET dispose pattern when using the <see cref="T:Leadtools.RasterRegion" /> class. For more information, refer to
		///       the <see cref="T:System.IDisposable" /> interface documentation in MSDN.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterRegion" />.</example>
		// Token: 0x0600078F RID: 1935 RVA: 0x000062AC File Offset: 0x000056AC
		public sealed void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		/// <summary>This member overrides <see cref="M:System.Object.Finalize" />. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <remarks>
		///   <para>The <see cref="T:Leadtools.RasterRegion" /> class implements the <see cref="T:System.IDisposable" /> interface, it is recommended that you
		///       follow the standard .NET dispose pattern when using the <see cref="T:Leadtools.RasterRegion" /> class. For more information, refer to
		///       the <see cref="T:System.IDisposable" /> interface documentation in MSDN.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterRegion" />.</example>
		// Token: 0x06000790 RID: 1936 RVA: 0x00006318 File Offset: 0x00005718
		protected override void Finalize()
		{
			this.Dispose(false);
		}

		// Token: 0x04000828 RID: 2088
		private unsafe _LEADRGN* a;
	}
}
