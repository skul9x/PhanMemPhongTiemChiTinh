using System;

namespace Leadtools.Codecs
{
	/// <summary>Flags that indicate the type of data contained in the  Exif extensions. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
	/// <seealso cref="T:L.Topics.ExifFileExtensions">Exif File Extensions</seealso>
	/// <noremarks />
	/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.ReadExtensions(System.String,System.Int32)">RasterCodecs.ReadExtensions</see>.</example>
	// Token: 0x020001EE RID: 494
	[Flags]
	public enum CodecsExtensionListFlags
	{
		/// <summary>
		///       Embedded audio data is present. The <see cref="M:Leadtools.Codecs.CodecsExtensionList.GetAudioData(System.Int32)">CodecsExtensionList.GetAudioData</see>
		///       method can be called to get to the audio data.
		///       </summary>
		// Token: 0x04000676 RID: 1654
		Audio = 2,
		/// <summary>
		///   <para>A stamp is present. Most likely suitable for LCD displays (and bigger than the stamp stored in the Exif data).</para>
		///   <para>The stamp can be loaded with <see cref="M:Leadtools.Codecs.CodecsExtensionList.CreateStamp">CodecsExtensionList.CreateStamp</see>.</para>
		///   <para>Note that this stamp is independent of the regular stamp present in Exif files. Some Exif files have two stamps. The
		///       regular stamp is loaded with <see cref="M:Leadtools.Codecs.RasterCodecs.ReadStamp(System.String,System.Int32)">RasterCodecs.ReadStamp</see>, while the extension stamp is
		///       loaded with <see cref="M:Leadtools.Codecs.CodecsExtensionList.CreateStamp">CodecsExtensionList.CreateStamp</see>.</para>
		/// </summary>
		// Token: 0x04000677 RID: 1655
		Stamp = 1,
		/// <summary>
		///       No flags being used.
		///       </summary>
		// Token: 0x04000678 RID: 1656
		None = 0
	}
}
