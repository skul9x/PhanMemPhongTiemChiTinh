using System;

namespace Leadtools.ImageProcessing
{
	/// <summary>Scrambles all or a portion of an image. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
	/// <keywords>Scrambling|Encrypting</keywords>
	/// <remarks>
	///   <para>This command is available in the <see cref="T:Leadtools.Topics.DocumentMedicalEditionSupportAndLicensingRequirements">Document/Medical Imaging</see> editions toolkits.</para>
	///   <para>Scrambling a rectangular area means that the pixels in that area are shuffled around into a pseudo-random 
	///       location within the area.</para>
	///   <para>
	///     <list>
	///       <item>
	///         <description>No colors are introduced</description>
	///       </item>
	///       <item>
	///         <description>Color counts remain unchanged</description>
	///       </item>
	///     </list>
	///   </para>
	///   <para>Given the same encrypt area (defined by <see cref="P:Leadtools.ImageProcessing.ScrambleCommand.Rectangle">ScrambleCommand.Rectangle</see>) 
	///       and the same <see cref="P:Leadtools.ImageProcessing.ScrambleCommand.Key">ScrambleCommand.Key</see>, setting (
	///       <see cref="P:Leadtools.ImageProcessing.ScrambleCommand.Flags">ScrambleCommand.Flags</see> = <see cref="T:Leadtools.ImageProcessing.ScrambleCommandFlags">ScrambleCommandFlags.Encrypt</see>) 
	///       is the inverse of (<see cref="P:Leadtools.ImageProcessing.ScrambleCommand.Flags">ScrambleCommand.Flags</see> = <see cref="T:Leadtools.ImageProcessing.ScrambleCommandFlags">ScrambleCommandFlags.Decrypt</see>).</para>
	/// </remarks>
	/// <example>
	///   <para>This example will scramble the upper-left quadrant of an image using the key 123 and then save the image to disk. 
	///       It will then unscrambles it and saves it disk for comparism.</para>
	///   <code lang="VB">        Public Sub ScrambleCommandExample()
	///    Dim codecs As RasterCodecs = New RasterCodecs()
	///
	///    Dim srcFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp")
	///    Dim scrambledFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1_scrambled.bmp")
	///    Dim unscrambledFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1_unscrambled.bmp")
	///
	///    ' Load the source image from disk
	///    Dim image As RasterImage = codecs.Load(srcFileName)
	///
	///    Dim rc As LeadRect = New LeadRect(0, 0, image.Width \ 2, image.Height \ 2)
	///    Dim key As Integer = 123
	///
	///    ' Scramble it and save it to disk
	///    Dim command As ScrambleCommand = New ScrambleCommand()
	///    command.Flags = ScrambleCommandFlags.Encrypt
	///    command.Rectangle = rc
	///    command.Key = key
	///    command.Run(image)
	///    codecs.Save(image, scrambledFileName, RasterImageFormat.Bmp, 24)
	///
	///    ' Unscramble the image and save it to disk
	///    command.Flags = ScrambleCommandFlags.Decrypt
	///    command.Run(image)
	///    codecs.Save(image, unscrambledFileName, RasterImageFormat.Bmp, 24)
	///
	///    ' Clean Up
	///    image.Dispose()
	/// End Sub
	///
	///    Public NotInheritable Class LEAD_VARS
	/// Public Const ImagesDir As String = "C:\Users\Public\Documents\LEADTOOLS Images"
	///    End Class</code>
	///   <code lang="CS">      public void ScrambleCommandExample()
	/// {
	///    RasterCodecs codecs = new RasterCodecs();
	///
	///    string srcFileName = Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp");
	///    string scrambledFileName = Path.Combine(LEAD_VARS.ImagesDir, "Image1_scrambled.bmp");
	///    string unscrambledFileName = Path.Combine(LEAD_VARS.ImagesDir, "Image1_unscrambled.bmp");
	///
	///    // Load the source image from disk
	///    RasterImage image = codecs.Load(srcFileName);
	///
	///    LeadRect rc = new LeadRect(0, 0, image.Width / 2, image.Height / 2);
	///    int key = 123;
	///
	///    // Scramble it and save it to disk
	///    ScrambleCommand command = new ScrambleCommand();
	///    command.Flags = ScrambleCommandFlags.Encrypt;
	///    command.Rectangle = rc;
	///    command.Key = key;
	///    command.Run(image);
	///    codecs.Save(image, scrambledFileName, RasterImageFormat.Bmp, 24);
	///
	///    // Unscramble the image and save it to disk
	///    command.Flags = ScrambleCommandFlags.Decrypt;
	///    command.Run(image);
	///    codecs.Save(image, unscrambledFileName, RasterImageFormat.Bmp, 24);
	///
	///    // Clean Up
	///    image.Dispose();
	/// }
	///
	///    static class LEAD_VARS
	///    {
	/// public const string ImagesDir = @"C:\Users\Public\Documents\LEADTOOLS Images";
	///    }</code>
	/// </example>
	// Token: 0x020002C8 RID: 712
	public class ScrambleCommand : RasterCommand
	{
		/// <summary>Initializes a new instance of the <see cref="T:Leadtools.ImageProcessing.ScrambleCommand" /> class with explicit parameters. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <param name="rc">Rectangle which describes the area to scramble.</param>
		/// <param name="key">Key that determines the scramble.</param>
		/// <param name="flags">Flag that determines whether to encrypt or decrypt the area.</param>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.ScrambleCommand" />.</example>
		// Token: 0x06000A18 RID: 2584 RVA: 0x0001A708 File Offset: 0x00019B08
		public ScrambleCommand(LeadRect rc, int key, ScrambleCommandFlags flags)
		{
			this.a = rc;
			this.a = key;
			this.a = flags;
		}

		/// <summary>Initializes a new instance of the <see cref="T:Leadtools.ImageProcessing.ScrambleCommand" /> class with default parameters. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.ScrambleCommand" />.</example>
		// Token: 0x06000A19 RID: 2585 RVA: 0x0001A6D0 File Offset: 0x00019AD0
		public ScrambleCommand()
		{
			LeadRect leadRect = new LeadRect(0, 0, 0, 0);
			LeadRect leadRect2 = leadRect;
			this.a = leadRect2;
			this.a = 0;
			this.a = ScrambleCommandFlags.None;
		}

		/// <summary>Overridden. Returns a meaningful name for this command. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <returns>string that is the name of this method.</returns>
		/// <noremarks />
		/// <noexample />
		// Token: 0x06000A1A RID: 2586 RVA: 0x0001A640 File Offset: 0x00019A40
		public override string ToString()
		{
			return "Scramble";
		}

		/// <summary>Gets or sets the rectangle which describes the area to scramble. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>The rectangle which describes the area to scramble.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.ScrambleCommand" />.</example>
		// Token: 0x17000129 RID: 297
		// (get) Token: 0x06000A1B RID: 2587 RVA: 0x0001A654 File Offset: 0x00019A54
		// (set) Token: 0x06000A1C RID: 2588 RVA: 0x0001A66C File Offset: 0x00019A6C
		public LeadRect Rectangle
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

		/// <summary>Gets or sets the key that determines the scramble. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>Key that determines the scramble.</value>
		/// <remarks>
		///       This is an unsigned integer with a minimum value of 0 and a maximum value of 4294967295 (0xffffffff).
		///       </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.ScrambleCommand" />.</example>
		// Token: 0x17000128 RID: 296
		// (get) Token: 0x06000A1D RID: 2589 RVA: 0x0001A680 File Offset: 0x00019A80
		// (set) Token: 0x06000A1E RID: 2590 RVA: 0x0001A694 File Offset: 0x00019A94
		public int Key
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

		/// <summary>Gets or sets the flag that determines whether to encrypt or decrypt the area. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>Flag that determines whether to encrypt or decrypt the area.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.ScrambleCommand" />.</example>
		// Token: 0x17000127 RID: 295
		// (get) Token: 0x06000A1F RID: 2591 RVA: 0x0001A6A8 File Offset: 0x00019AA8
		// (set) Token: 0x06000A20 RID: 2592 RVA: 0x0001A6BC File Offset: 0x00019ABC
		public ScrambleCommandFlags Flags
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
		// Token: 0x06000A21 RID: 2593 RVA: 0x0001A730 File Offset: 0x00019B30
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			int result;
			try
			{
				LeadRect leadRect = this.a;
				LeadRect leadRect2 = this.a;
				LeadRect leadRect3 = this.a;
				LeadRect leadRect4 = this.a;
				ScrambleCommandFlags scrambleCommandFlags = this.a;
				int num = this.a;
				int y = leadRect3.Y;
				int x = leadRect4.X;
				result = <Module>.L_ScrambleBitmap((_BITMAPHANDLE*)bitmap.ToPointer(), x, y, leadRect2.Width, leadRect.Height, (uint)num, (uint)scrambleCommandFlags);
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x04000B48 RID: 2888
		private LeadRect a;

		// Token: 0x04000B49 RID: 2889
		private int a;

		// Token: 0x04000B4A RID: 2890
		private ScrambleCommandFlags a;
	}
}
