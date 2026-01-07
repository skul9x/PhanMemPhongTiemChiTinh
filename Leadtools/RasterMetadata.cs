using System;

namespace Leadtools
{
	/// <summary>Provides base functionality for dealing with metadata stored in various image file formats. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <remarks>
	///   <para>"Metadata" refers to extra information that is stored with an image, but is not necessary for decoding the image.</para>
	///   <para>Metadata can contain information about the camera used to take the image, the author, date and time the image was taken,
	///       where the image was taken, whether the camera has GPS capabilities, etc. When an image is modified, you should 
	///       preserve the original information, if possible. Metadata includes <strong>markers</strong>, <strong>tags</strong> and
	///       <strong>comments</strong>.</para>
	///   <para>Classes which derive from <see cref="T:Leadtools.RasterMetadata" /> include:
	///       <list type="bullet"><item><description><see cref="T:Leadtools.RasterMarkerMetadata" /></description></item><item><description><see cref="T:Leadtools.RasterTagMetadata" /></description></item><item><description><see cref="T:Leadtools.RasterCommentMetadata" /></description></item></list></para>
	/// </remarks>
	/// <noexample />
	// Token: 0x02000250 RID: 592
	[Serializable]
	public abstract class RasterMetadata
	{
	}
}
