using System;

namespace Leadtools.ImageProcessing
{
	/// <summary>Allows an inheriting class to implement a <see cref="T:Leadtools.ImageProcessing.RasterCommand" /> class which, provides functionality for
	///       performing an image processing command on an image. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <remarks>
	///       The <see cref="T:Leadtools.ImageProcessing.RasterCommand" /> class is the main image processing class, and implements the
	///       <see cref="T:Leadtools.ImageProcessing.IRasterCommand" /> interface.
	///       </remarks>
	/// <example>
	///       For an example, refer to <see cref="T:Leadtools.ImageProcessing.RasterCommand" />.
	///       </example>
	// Token: 0x02000262 RID: 610
	public interface IRasterCommand
	{
		/// <summary>Occurs during the image processing command, to provide status on the progress of the command. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <event>
		///       The event handler receives an argument of type <see cref="T:Leadtools.ImageProcessing.RasterCommandProgressEventArgs" /> containing
		///       data related to this event.
		///       </event>
		/// <remarks>You can use this event to get progress status, or to cancel the process.</remarks>
		/// <example>
		///       For an example, refer to <see cref="T:Leadtools.ImageProcessing.RasterCommand" />.
		///       </example>
		// Token: 0x14000007 RID: 7
		// (add) Token: 0x060008A9 RID: 2217
		// (remove) Token: 0x060008AA RID: 2218
		event EventHandler<RasterCommandProgressEventArgs> Progress;

		/// <summary>Runs the image processing command. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="image">The image on which the image processing command should be performed.</param>
		/// <returns>
		///   <see cref="T:Leadtools.RasterImageChangedFlags" /> flags which indicate the changes made to the specified
		///       image.</returns>
		/// <remarks>
		///   <para>Call this method to start the image processing command.</para>
		///   <para>Each derived class must override this method to provide the actual image processing algorithm.</para>
		/// </remarks>
		/// <example>
		///       For an example, refer to <see cref="T:Leadtools.ImageProcessing.RasterCommand" />.
		///       </example>
		// Token: 0x060008AB RID: 2219
		RasterImageChangedFlags Run(RasterImage image);

		/// <summary>Raises the <see cref="E:Leadtools.ImageProcessing.IRasterCommand.Progress" /> event. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="e">A <see cref="T:Leadtools.ImageProcessing.RasterCommandProgressEventArgs" /> that contains the event data. </param>
		/// <remarks>
		///   <para>Raising an event invokes the event handler through a delegate.</para>
		///   <para>The <see cref="M:Leadtools.ImageProcessing.IRasterCommand.OnProgress(Leadtools.ImageProcessing.RasterCommandProgressEventArgs)" /> method also allows derived classes to handle the event without attaching
		///       a delegate. This is the preferred technique for handling the event in a derived class.</para>
		///   <para>Notes to Inheritors: When overriding <see cref="M:Leadtools.ImageProcessing.IRasterCommand.OnProgress(Leadtools.ImageProcessing.RasterCommandProgressEventArgs)" /> in a derived class, be sure to call the base
		///       class <see cref="M:Leadtools.ImageProcessing.IRasterCommand.OnProgress(Leadtools.ImageProcessing.RasterCommandProgressEventArgs)" /> method so that registered delegates receive the event.</para>
		/// </remarks>
		/// <example>
		///       For an example, refer to <see cref="T:Leadtools.ImageProcessing.RasterCommand" />.
		///       </example>
		// Token: 0x060008AC RID: 2220
		void OnProgress(RasterCommandProgressEventArgs e);
	}
}
