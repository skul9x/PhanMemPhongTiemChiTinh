using System;
using System.Runtime.InteropServices;

namespace Leadtools.ImageProcessing
{
	/// <summary>Determines if the image has meaningful alpha channel values. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <keywords>Alpha Channel</keywords>
	/// <noremarks />
	/// <seealso cref="T:Leadtools.Topics.ProcessingAnImage">Introduction to Image Processing With LEADTOOLS</seealso>
	/// <noexample />
	// Token: 0x020002BF RID: 703
	public class DetectAlphaCommand : RasterCommand
	{
		/// <summary>Initializes a new instance of the <see cref="T:Leadtools.ImageProcessing.DetectAlphaCommand" /> class with default parameters. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <noremarks />
		/// <noexample />
		// Token: 0x060009EA RID: 2538 RVA: 0x00019EE8 File Offset: 0x000192E8
		public DetectAlphaCommand()
		{
			this.a = false;
		}

		/// <summary>Overridden. Returns a meaningful name for this command. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <returns>string that is the name of this method.</returns>
		/// <noremarks />
		/// <noexample />
		// Token: 0x060009EB RID: 2539 RVA: 0x00019EC0 File Offset: 0x000192C0
		public override string ToString()
		{
			return "Detect Alpha";
		}

		/// <summary>Specifies whether or not the image contains meaningful alpha channel values. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true if at least one alpha channel value is not equal to 0xFF, false if all alpha channel values are equal to 0xFF.</value>
		/// <noremarks />
		/// <noexample />
		// Token: 0x1700011D RID: 285
		// (get) Token: 0x060009EC RID: 2540 RVA: 0x00019ED4 File Offset: 0x000192D4
		public bool HasMeaningfulAlpha
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return this.a;
			}
		}

		/// <exclude />
		// Token: 0x060009ED RID: 2541 RVA: 0x00019F04 File Offset: 0x00019304
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			int result;
			try
			{
				bool flag = <Module>.L_BitmapHasMeaningfulAlpha((_BITMAPHANDLE*)bitmap.ToPointer()) != 0;
				this.a = flag;
				result = 1;
			}
			finally
			{
			}
			return result;
		}

		// Token: 0x04000B39 RID: 2873
		private bool a;
	}
}
