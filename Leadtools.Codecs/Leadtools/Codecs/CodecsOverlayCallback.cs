using System;

namespace Leadtools.Codecs
{
	/// <summary>Provides a callback method that gets called when loading a file containing an overlay. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <param name="data">
	///       A <see cref="T:Leadtools.Codecs.CodecsOverlayData" /> object that contains information for the callback. Some members of this object are for
	///       input, some are for output. For more information, refer to <see cref="T:Leadtools.Codecs.CodecsOverlayData" />.
	///       </param>
	/// <remarks>
	///       The <see cref="T:Leadtools.Codecs.CodecsOverlayCallback" /> delegate is passed to
	///       <see cref="M:Leadtools.Codecs.RasterCodecs.StartOverlay(Leadtools.Codecs.CodecsOverlayCallback,Leadtools.Codecs.CodecsOverlayCallbackMode)">RasterCodecs.StartOverlay</see> to get the overlay image and other information from the
	///       user when loading a file containing an overlay.
	///       </remarks>
	/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.StartOverlay(Leadtools.Codecs.CodecsOverlayCallback,Leadtools.Codecs.CodecsOverlayCallbackMode)">RasterCodecs.StartOverlay</see></example>
	// Token: 0x02000205 RID: 517
	// (Invoke) Token: 0x0600050F RID: 1295
	public delegate void CodecsOverlayCallback(CodecsOverlayData data);
}
