using System;

namespace Leadtools
{
	/// <summary>Provides data for the <see cref="E:Leadtools.RasterImage.Changed" /> event. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <remarks>
	///       Whenever the properties or data of a <see cref="T:Leadtools.RasterImage" /> is changed programatically, the <see cref="E:Leadtools.RasterImage.Changed">RasterImage.Changed</see>
	///       event will fire with an instance of the <see cref="T:Leadtools.RasterImageChangedEventArgs" /> class.  This instance contains the <see cref="P:Leadtools.RasterImageChangedEventArgs.Flags" />
	///       property that holds information on what has changed in the image.
	///       </remarks>
	/// <example>For an example, refer to <see cref="E:Leadtools.RasterImage.Changed">RasterImage.Changed</see>.</example>
	// Token: 0x02000246 RID: 582
	public class RasterImageChangedEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:Leadtools.RasterImageChangedEventArgs" /> class. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="flags">Flags which indicate the type of change.</param>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="E:Leadtools.RasterImage.Changed">RasterImage.Changed</see>.</example>
		// Token: 0x0600060A RID: 1546 RVA: 0x0000DA64 File Offset: 0x0000CE64
		public RasterImageChangedEventArgs(RasterImageChangedFlags flags)
		{
			this.a = flags;
		}

		/// <summary>Gets the flags for the <see cref="E:Leadtools.RasterImage.Changed" /> event. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>One or two members of the <see cref="T:Leadtools.RasterImageChangedFlags" /> enumeration that indicates what has changed in the image.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="E:Leadtools.RasterImage.Changed">RasterImage.Changed</see>.</example>
		// Token: 0x1700002D RID: 45
		// (get) Token: 0x0600060B RID: 1547 RVA: 0x00003CA0 File Offset: 0x000030A0
		public RasterImageChangedFlags Flags
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x040007C0 RID: 1984
		private RasterImageChangedFlags a;
	}
}
