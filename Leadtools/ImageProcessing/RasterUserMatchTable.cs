using System;

namespace Leadtools.ImageProcessing
{
	/// <summary>Maintains a predefined table to speed conversion with a user palette when using <see cref="T:Leadtools.ImageProcessing.ColorResolutionCommand" />. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <remarks>
	///   <para>Use the <see cref="T:Leadtools.ImageProcessing.RasterUserMatchTable" /> class to create a predefined table to speed conversion with a user palette when using <see cref="T:Leadtools.ImageProcessing.ColorResolutionCommand" />.</para>
	///   <para>You should use the following sequense
	///       <list type="number"><item><description>Create a new instance of the <see cref="T:Leadtools.ImageProcessing.RasterUserMatchTable" /> class</description></item><item><description>Call the <see cref="M:Leadtools.ImageProcessing.RasterUserMatchTable.Create(Leadtools.RasterColor[])">RasterUserMatchTable.Create</see> method to create the table.</description></item><item><description>Call the <see cref="M:Leadtools.ImageProcessing.RasterUserMatchTable.Use">RasterUserMatchTable.Use</see> method to make this the current table. (Having this as a separate method allows you
	///       to save tables in files and get the one you need, without creating it again.)</description></item><item><description>Run <see cref="T:Leadtools.ImageProcessing.ColorResolutionCommand" /> with <see cref="T:Leadtools.ImageProcessing.ColorResolutionCommandPaletteFlags">ColorResolutionCommandPaletteFlags.UsePalette</see> or <see cref="T:Leadtools.ImageProcessing.ColorResolutionCommandPaletteFlags">ColorResolutionCommandPaletteFlags.FastMatch</see> set
	///       in the <see cref="P:Leadtools.ImageProcessing.ColorResolutionCommand.PaletteFlags">ColorResolutionCommand.PaletteFlags</see> property.</description></item><item><description>Call the <see cref="M:Leadtools.ImageProcessing.RasterUserMatchTable.Unuse" /> method when the table is no longer needed.</description></item></list></para>
	///   <para>The completed table is a 32K array of integers. On a 32-bit system, it occupies 128K bytes of memory. Creation of the table is a slow,
	///       memory-intensive process that is useful only if you are using your own palette more than once. For example, you may want to create the table
	///       once, save it to a file, and ship that file with your application.</para>
	/// </remarks>
	/// <example>
	///   <para>This example changes the color resolution of a bitmap, using a user-defined palette and a match table for fast color matching.</para>
	///   <code lang="VB">        Public Sub RasterUserMatchTableExample()
	///    Dim codecs As RasterCodecs = New RasterCodecs()
	///
	///    Dim srcFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp")
	///    Dim destFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "RasterUserMatchTable.bmp")
	///
	///    ' Load the image from disk
	///    Dim image As RasterImage = codecs.Load(srcFileName)
	///
	///    ' 64-color rainbow palette
	///    Dim colors As RasterColor() = {New RasterColor(0, 0, 0), New RasterColor(0, 0, 85), New RasterColor(0, 0, 170), New RasterColor(0, 0, 255), New RasterColor(85, 0, 0), New RasterColor(85, 0, 85), New RasterColor(85, 0, 170), New RasterColor(85, 0, 255), New RasterColor(170, 0, 0), New RasterColor(170, 0, 85), New RasterColor(170, 0, 170), New RasterColor(170, 0, 255), New RasterColor(255, 0, 0), New RasterColor(255, 0, 85), New RasterColor(255, 0, 170), New RasterColor(255, 0, 255), New RasterColor(0, 85, 0), New RasterColor(0, 85, 85), New RasterColor(0, 85, 170), New RasterColor(0, 85, 255), New RasterColor(85, 85, 0), New RasterColor(85, 85, 85), New RasterColor(85, 85, 170), New RasterColor(85, 85, 255), New RasterColor(170, 85, 0), New RasterColor(170, 85, 85), New RasterColor(170, 85, 170), New RasterColor(170, 85, 255), New RasterColor(255, 85, 0), New RasterColor(255, 85, 85), New RasterColor(255, 85, 170), New RasterColor(255, 85, 255), New RasterColor(0, 170, 0), New RasterColor(0, 170, 85), New RasterColor(0, 170, 170), New RasterColor(0, 170, 255), New RasterColor(85, 170, 0), New RasterColor(85, 170, 85), New RasterColor(85, 170, 170), New RasterColor(85, 170, 255), New RasterColor(170, 170, 0), New RasterColor(170, 170, 85), New RasterColor(170, 170, 170), New RasterColor(170, 170, 255), New RasterColor(255, 170, 0), New RasterColor(255, 170, 85), New RasterColor(255, 170, 170), New RasterColor(255, 170, 255), New RasterColor(0, 255, 0), New RasterColor(0, 255, 85), New RasterColor(0, 255, 170), New RasterColor(0, 255, 255), New RasterColor(85, 255, 0), New RasterColor(85, 255, 85), New RasterColor(85, 255, 170), New RasterColor(85, 255, 255), New RasterColor(170, 255, 0), New RasterColor(170, 255, 85), New RasterColor(170, 255, 170), New RasterColor(170, 255, 255), New RasterColor(255, 255, 0), New RasterColor(255, 255, 85), New RasterColor(255, 255, 170), New RasterColor(255, 255, 255)}
	///
	///    ' Create and set the user match table
	///    Dim userMatchTable As RasterUserMatchTable = New RasterUserMatchTable()
	///    userMatchTable.Create(colors)
	///    userMatchTable.Use()
	///
	///    ' Change the color resolution using the new palette. Note that the user match table
	///    ' is makes your code faster only if you use it more than once. It is included here only 
	///    ' to show how it can be coded.
	///
	///    Dim command As ColorResolutionCommand = New ColorResolutionCommand(ColorResolutionCommandMode.InPlace, 8, RasterByteOrder.Rgb, RasterDitheringMethod.FloydStein, ColorResolutionCommandPaletteFlags.UsePalette Or ColorResolutionCommandPaletteFlags.FastMatch, colors)
	///    command.Run(image)
	///
	///    ' Free the user match table when it is no longer needed
	///    userMatchTable.Unuse()
	///
	///    ' Save the image back to disk
	///    codecs.Save(image, destFileName, RasterImageFormat.Bmp, 8)
	///
	///    ' Clean up
	///    image.Dispose()
	/// End Sub
	///
	///    Public NotInheritable Class LEAD_VARS
	/// Public Const ImagesDir As String = "C:\Users\Public\Documents\LEADTOOLS Images"
	///    End Class</code>
	///   <code lang="CS">      public void RasterUserMatchTableExample()
	/// {
	///    RasterCodecs codecs = new RasterCodecs();
	///
	///    string srcFileName = Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp");
	///    string destFileName = Path.Combine(LEAD_VARS.ImagesDir, "RasterUserMatchTable.bmp");
	///
	///    // Load the image from disk
	///    RasterImage image = codecs.Load(srcFileName);
	///
	///    // 64-color rainbow palette
	///    RasterColor[] colors = 
	///    {
	///       new RasterColor(0, 0, 0), new RasterColor(0, 0, 85), new RasterColor(0, 0, 170), new RasterColor(0, 0, 255),
	///       new RasterColor(85, 0, 0), new RasterColor(85, 0, 85), new RasterColor(85, 0, 170), new RasterColor(85, 0, 255),
	///       new RasterColor(170, 0, 0), new RasterColor(170, 0, 85), new RasterColor(170, 0, 170), new RasterColor(170, 0, 255),
	///       new RasterColor(255, 0, 0), new RasterColor(255, 0, 85), new RasterColor(255, 0, 170), new RasterColor(255, 0, 255),
	///       new RasterColor(0, 85, 0), new RasterColor(0, 85, 85), new RasterColor(0, 85, 170), new RasterColor(0, 85, 255),
	///       new RasterColor(85, 85, 0), new RasterColor(85, 85, 85), new RasterColor(85, 85, 170), new RasterColor(85, 85, 255),
	///       new RasterColor(170, 85, 0), new RasterColor(170, 85, 85), new RasterColor(170, 85, 170), new RasterColor(170, 85, 255),
	///       new RasterColor(255, 85, 0), new RasterColor(255, 85, 85), new RasterColor(255, 85, 170), new RasterColor(255, 85, 255),
	///       new RasterColor(0, 170, 0), new RasterColor(0, 170, 85), new RasterColor(0, 170, 170), new RasterColor(0, 170, 255),
	///       new RasterColor(85, 170, 0), new RasterColor(85, 170, 85), new RasterColor(85, 170, 170), new RasterColor(85, 170, 255),
	///       new RasterColor(170, 170, 0), new RasterColor(170, 170, 85), new RasterColor(170, 170, 170), new RasterColor(170, 170, 255),
	///       new RasterColor(255, 170, 0), new RasterColor(255, 170, 85), new RasterColor(255, 170, 170), new RasterColor(255, 170, 255),
	///       new RasterColor(0, 255, 0), new RasterColor(0, 255, 85), new RasterColor(0, 255, 170), new RasterColor(0, 255, 255),
	///       new RasterColor(85, 255, 0), new RasterColor(85, 255, 85), new RasterColor(85, 255, 170), new RasterColor(85, 255, 255),
	///       new RasterColor(170, 255, 0), new RasterColor(170, 255, 85), new RasterColor(170, 255, 170), new RasterColor(170, 255, 255),
	///       new RasterColor(255, 255, 0), new RasterColor(255, 255, 85), new RasterColor(255, 255, 170), new RasterColor(255, 255, 255)
	///    };
	///
	///    // Create and set the user match table
	///    RasterUserMatchTable userMatchTable = new RasterUserMatchTable();
	///    userMatchTable.Create(colors);
	///    userMatchTable.Use();
	///
	///    // Change the color resolution using the new palette. Note that the user match table
	///    // is makes your code faster only if you use it more than once. It is included here only 
	///    // to show how it can be coded.
	///
	///    ColorResolutionCommand command = new ColorResolutionCommand(
	///       ColorResolutionCommandMode.InPlace,
	///       8,
	///       RasterByteOrder.Rgb,
	///       RasterDitheringMethod.FloydStein,
	///       ColorResolutionCommandPaletteFlags.UsePalette | ColorResolutionCommandPaletteFlags.FastMatch,
	///       colors);
	///    command.Run(image);
	///
	///    // Free the user match table when it is no longer needed
	///    userMatchTable.Unuse();
	///
	///    // Save the image back to disk
	///    codecs.Save(image, destFileName, RasterImageFormat.Bmp, 8);
	///
	///    // Clean up
	///    image.Dispose();
	/// }
	///
	///    static class LEAD_VARS
	///    {
	/// public const string ImagesDir = @"C:\Users\Public\Documents\LEADTOOLS Images";
	///    }</code>
	///   <code lang="SilverlightCSharp">      public void RasterUserMatchTableExample(RasterImage image, Stream destStream)
	/// {
	///    RasterCodecs codecs = new RasterCodecs();
	///    // 64-color rainbow palette
	///    RasterColor[] colors = 
	///    {
	///       new RasterColor(0, 0, 0), new RasterColor(0, 0, 85), new RasterColor(0, 0, 170), new RasterColor(0, 0, 255),
	///       new RasterColor(85, 0, 0), new RasterColor(85, 0, 85), new RasterColor(85, 0, 170), new RasterColor(85, 0, 255),
	///       new RasterColor(170, 0, 0), new RasterColor(170, 0, 85), new RasterColor(170, 0, 170), new RasterColor(170, 0, 255),
	///       new RasterColor(255, 0, 0), new RasterColor(255, 0, 85), new RasterColor(255, 0, 170), new RasterColor(255, 0, 255),
	///       new RasterColor(0, 85, 0), new RasterColor(0, 85, 85), new RasterColor(0, 85, 170), new RasterColor(0, 85, 255),
	///       new RasterColor(85, 85, 0), new RasterColor(85, 85, 85), new RasterColor(85, 85, 170), new RasterColor(85, 85, 255),
	///       new RasterColor(170, 85, 0), new RasterColor(170, 85, 85), new RasterColor(170, 85, 170), new RasterColor(170, 85, 255),
	///       new RasterColor(255, 85, 0), new RasterColor(255, 85, 85), new RasterColor(255, 85, 170), new RasterColor(255, 85, 255),
	///       new RasterColor(0, 170, 0), new RasterColor(0, 170, 85), new RasterColor(0, 170, 170), new RasterColor(0, 170, 255),
	///       new RasterColor(85, 170, 0), new RasterColor(85, 170, 85), new RasterColor(85, 170, 170), new RasterColor(85, 170, 255),
	///       new RasterColor(170, 170, 0), new RasterColor(170, 170, 85), new RasterColor(170, 170, 170), new RasterColor(170, 170, 255),
	///       new RasterColor(255, 170, 0), new RasterColor(255, 170, 85), new RasterColor(255, 170, 170), new RasterColor(255, 170, 255),
	///       new RasterColor(0, 255, 0), new RasterColor(0, 255, 85), new RasterColor(0, 255, 170), new RasterColor(0, 255, 255),
	///       new RasterColor(85, 255, 0), new RasterColor(85, 255, 85), new RasterColor(85, 255, 170), new RasterColor(85, 255, 255),
	///       new RasterColor(170, 255, 0), new RasterColor(170, 255, 85), new RasterColor(170, 255, 170), new RasterColor(170, 255, 255),
	///       new RasterColor(255, 255, 0), new RasterColor(255, 255, 85), new RasterColor(255, 255, 170), new RasterColor(255, 255, 255)
	///    };
	///
	///    // Create and set the user match table
	///    RasterUserMatchTable userMatchTable = new RasterUserMatchTable();
	///    userMatchTable.Create(colors);
	///    userMatchTable.Use();
	///
	///    // Change the color resolution using the new palette. Note that the user match table
	///    // is makes your code faster only if you use it more than once. It is included here only 
	///    // to show how it can be coded.
	///
	///    ColorResolutionCommand command = new ColorResolutionCommand(
	///       ColorResolutionCommandMode.InPlace,
	///       8,
	///       RasterByteOrder.Rgb,
	///       RasterDitheringMethod.FloydStein,
	///       ColorResolutionCommandPaletteFlags.UsePalette | ColorResolutionCommandPaletteFlags.FastMatch,
	///       colors);
	///    command.Run(image);
	///
	///    // Free the user match table when it is no longer needed
	///    userMatchTable.Unuse();
	///
	///    // Save the image back to disk
	///    codecs.Save(image, destStream, RasterImageFormat.Bmp, 8);
	///
	///    // Clean up
	///    image.Dispose();
	/// }</code>
	///   <code lang="SilverlightVB">      Public Sub RasterUserMatchTableExample(ByVal image As RasterImage, ByVal destStream As Stream)
	///    Dim codecs As RasterCodecs = New RasterCodecs()
	///    ' 64-color rainbow palette
	///    Dim colors As RasterColor() = { New RasterColor(0, 0, 0), New RasterColor(0, 0, 85), New RasterColor(0, 0, 170), New RasterColor(0, 0, 255), New RasterColor(85, 0, 0), New RasterColor(85, 0, 85), New RasterColor(85, 0, 170), New RasterColor(85, 0, 255), New RasterColor(170, 0, 0), New RasterColor(170, 0, 85), New RasterColor(170, 0, 170), New RasterColor(170, 0, 255), New RasterColor(255, 0, 0), New RasterColor(255, 0, 85), New RasterColor(255, 0, 170), New RasterColor(255, 0, 255), New RasterColor(0, 85, 0), New RasterColor(0, 85, 85), New RasterColor(0, 85, 170), New RasterColor(0, 85, 255), New RasterColor(85, 85, 0), New RasterColor(85, 85, 85), New RasterColor(85, 85, 170), New RasterColor(85, 85, 255), New RasterColor(170, 85, 0), New RasterColor(170, 85, 85), New RasterColor(170, 85, 170), New RasterColor(170, 85, 255), New RasterColor(255, 85, 0), New RasterColor(255, 85, 85), New RasterColor(255, 85, 170), New RasterColor(255, 85, 255), New RasterColor(0, 170, 0), New RasterColor(0, 170, 85), New RasterColor(0, 170, 170), New RasterColor(0, 170, 255), New RasterColor(85, 170, 0), New RasterColor(85, 170, 85), New RasterColor(85, 170, 170), New RasterColor(85, 170, 255), New RasterColor(170, 170, 0), New RasterColor(170, 170, 85), New RasterColor(170, 170, 170), New RasterColor(170, 170, 255), New RasterColor(255, 170, 0), New RasterColor(255, 170, 85), New RasterColor(255, 170, 170), New RasterColor(255, 170, 255), New RasterColor(0, 255, 0), New RasterColor(0, 255, 85), New RasterColor(0, 255, 170), New RasterColor(0, 255, 255), New RasterColor(85, 255, 0), New RasterColor(85, 255, 85), New RasterColor(85, 255, 170), New RasterColor(85, 255, 255), New RasterColor(170, 255, 0), New RasterColor(170, 255, 85), New RasterColor(170, 255, 170), New RasterColor(170, 255, 255), New RasterColor(255, 255, 0), New RasterColor(255, 255, 85), New RasterColor(255, 255, 170), New RasterColor(255, 255, 255) }
	///
	///    ' Create and set the user match table
	///    Dim userMatchTable As RasterUserMatchTable = New RasterUserMatchTable()
	///    userMatchTable.Create(colors)
	///    userMatchTable.Use()
	///
	///    ' Change the color resolution using the new palette. Note that the user match table
	///    ' is makes your code faster only if you use it more than once. It is included here only 
	///    ' to show how it can be coded.
	///
	///    Dim command As ColorResolutionCommand = New ColorResolutionCommand(ColorResolutionCommandMode.InPlace, 8, RasterByteOrder.Rgb, RasterDitheringMethod.FloydStein, ColorResolutionCommandPaletteFlags.UsePalette Or ColorResolutionCommandPaletteFlags.FastMatch, colors)
	///    command.Run(image)
	///
	///    ' Free the user match table when it is no longer needed
	///    userMatchTable.Unuse()
	///
	///    ' Save the image back to disk
	///    codecs.Save(image, destStream, RasterImageFormat.Bmp, 8)
	///
	///    ' Clean up
	///    image.Dispose()
	/// End Sub</code>
	/// </example>
	// Token: 0x020002B2 RID: 690
	public class RasterUserMatchTable
	{
		/// <summary>Initializes a new instance of the <see cref="T:Leadtools.ImageProcessing.RasterUserMatchTable" /> class. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.RasterUserMatchTable" />.</example>
		// Token: 0x060009AE RID: 2478 RVA: 0x00018858 File Offset: 0x00017C58
		public RasterUserMatchTable()
		{
			this.a = null;
			this.b = null;
		}

		/// <summary>Creates a table that speeds color conversion when using a palette that you create. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="palette">An array of <see cref="T:Leadtools.RasterColor" /> that is your palette.</param>
		/// <remarks>
		///   <para>The table is referenced by <see cref="T:Leadtools.ImageProcessing.ColorResolutionCommand" />.</para>
		///   <para>For more information, refer to <see cref="T:Leadtools.ImageProcessing.RasterUserMatchTable" />.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.RasterUserMatchTable" />.</example>
		// Token: 0x060009AF RID: 2479 RVA: 0x0001887C File Offset: 0x00017C7C
		public unsafe void Create(RasterColor[] palette)
		{
			if (this.a == null && this.b == null)
			{
				if (palette == null)
				{
					throw new ArgumentNullException("palette");
				}
				if (palette.Length == 0)
				{
					throw new ArgumentException("The palette must have at least one item", "palette");
				}
				this.b = null;
				tagRGBQUAD* ptr = (tagRGBQUAD*)RasterColor.Convert(palette).ToPointer();
				try
				{
					uint* value = <Module>.L_CreateUserMatchTable(ptr, (uint)palette.Length);
					this.a = value;
					IntPtr data = new IntPtr((void*)value);
					RasterNativeBuffer rasterNativeBuffer = new RasterNativeBuffer(data, 131072L);
					this.a = rasterNativeBuffer;
					return;
				}
				finally
				{
					if (ptr != null)
					{
						<Module>.L_ResourceRemove((RESOURCE_TYPE)5, (void*)ptr, 36, (char*)(&<Module>.??_C@_1EE@CDMCDMCK@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAR?$AAa?$AAs?$AAt?$AAe?$AAr?$AAU?$AAs?$AAe?$AAr?$AAM?$AAa?$AAt?$AAc?$AAh?$AAT?$AAa?$AAb?$AAl?$AAe?$AA?4?$AAc?$AAp@));
					}
					<Module>.delete[]((void*)ptr);
				}
			}
			throw new InvalidOperationException("User match table is in use");
		}

		/// <summary>Selects a table that speeds conversion when using a palette that you create <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <remarks>
		///       For more information, refer to <see cref="T:Leadtools.ImageProcessing.RasterUserMatchTable" />.
		///       </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.RasterUserMatchTable" />.</example>
		// Token: 0x060009B0 RID: 2480 RVA: 0x00018948 File Offset: 0x00017D48
		public unsafe void Use()
		{
			uint* ptr = this.a;
			if (ptr == null)
			{
				throw new InvalidOperationException("User match table has not been created");
			}
			this.b = <Module>.L_SetUserMatchTable(ptr);
		}

		/// <summary>Frees the table that is used to speed conversion when using a palette that you create. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <remarks>
		///       For more information, refer to <see cref="T:Leadtools.ImageProcessing.RasterUserMatchTable" />.
		///       </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.RasterUserMatchTable" />.</example>
		// Token: 0x060009B1 RID: 2481 RVA: 0x00018978 File Offset: 0x00017D78
		public void Unuse()
		{
			if (this.a == null)
			{
				throw new InvalidOperationException("User match table has not been created");
			}
			try
			{
				<Module>.L_SetUserMatchTable(this.b);
				<Module>.L_FreeUserMatchTable(this.a);
			}
			finally
			{
				this.b = null;
				this.a = null;
			}
		}

		/// <summary>Gets the user match table data. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>A <see cref="T:Leadtools.RasterNativeBuffer" /> object that contains the internal user match table.</value>
		/// <remarks>
		///   <para>When you call the <see cref="M:Leadtools.ImageProcessing.RasterUserMatchTable.Create(Leadtools.RasterColor[])" /> method, this property will return a pointer to the internal created match table.</para>
		///   <para>The completed table is a 32K array of integers. On a 32-bit system, it occupies 128K bytes of memory. Creation of the table is
		///       a slow, memory-intensive process that is useful only if you are using your own palette more than once. For example, you may want to
		///       create the table once, save it to a file, and ship that file with your application.</para>
		///   <para>For more information, refer to <see cref="T:Leadtools.ImageProcessing.RasterUserMatchTable" />.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.RasterUserMatchTable" />.</example>
		// Token: 0x1700010D RID: 269
		// (get) Token: 0x060009B2 RID: 2482 RVA: 0x00018840 File Offset: 0x00017C40
		public RasterNativeBuffer Buffer
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x04000B04 RID: 2820
		private unsafe uint* a;

		// Token: 0x04000B05 RID: 2821
		private unsafe uint* b;

		// Token: 0x04000B06 RID: 2822
		private RasterNativeBuffer a;
	}
}
