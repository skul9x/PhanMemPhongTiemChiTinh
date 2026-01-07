using System;

namespace Leadtools.Codecs
{
	/// <summary>Handles the processing of every JPEG marker present in the file transformed by <see cref="M:Leadtools.Codecs.RasterCodecs.Transform(System.String,System.String,Leadtools.Codecs.CodecsTransformFlags,System.Int32,Leadtools.Codecs.CodecsTransformMarkerCallback)">RasterCodecs.Transform</see>. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
	/// <returns>
	///   <para>
	///               A <see cref="T:Leadtools.Codecs.CodecsTransformMarkerAction" /> enumeration member that
	///               determines the action taken by the <see cref="T:Leadtools.Codecs.RasterCodecs" /> after the
	///               callback is called. Possible values are:
	///           </para>
	///   <para>
	///     <list type="table">
	///       <listheader>
	///         <term>Value</term>
	///         <description>Description</description>
	///       </listheader>
	///       <item>
	///         <term>
	///           <see cref="T:Leadtools.Codecs.CodecsTransformMarkerAction">CodecsTransformMarkerAction.Default</see>
	///         </term>
	///         <description>Successful. The default processing for this marker can be
	///                       performed</description>
	///       </item>
	///       <item>
	///         <term>
	///           <see cref="T:Leadtools.Codecs.CodecsTransformMarkerAction">CodecsTransformMarkerAction.Ignore</see>
	///         </term>
	///         <description>Successful. Do not process this marker and do not write it
	///                       to the file</description>
	///       </item>
	///       <item>
	///         <term>
	///           <see cref="T:Leadtools.Codecs.CodecsTransformMarkerAction">CodecsTransformMarkerAction.Abort</see>
	///         </term>
	///         <description>Abort the process and do not transform anymore
	///                       markers</description>
	///       </item>
	///     </list>
	///   </para>
	/// </returns>
	/// <noremarks />
	/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.Transform(System.String,System.String,Leadtools.Codecs.CodecsTransformFlags,System.Int32,Leadtools.Codecs.CodecsTransformMarkerCallback)">RasterCodecs.Transform</see>.</example>
	/// <param name="id">ID of the JPEG marker. The JPEG markers are uniquely identified by a byte value. Possible values are
	///       1 to 254. (0 and 255 are not allowed.)</param>
	/// <param name="buffer">A pointer to the memory buffer containing the marker data. <see cref="P:Leadtools.RasterNativeBuffer.Length">RasterNativeBuffer.Length</see>
	///       contains the size in bytes of the JPEG marker. The size will be less than 65535. If this value is 0, then the
	///       marker does not have any extra data and <paramref name="buffer" /> should be ignored.</param>
	/// <param name="transform">Flags that indicate the transform to be performed. These are the same flags passed to the
	///       <see cref="M:Leadtools.Codecs.RasterCodecs.Transform(System.String,System.String,Leadtools.Codecs.CodecsTransformFlags,System.Int32,Leadtools.Codecs.CodecsTransformMarkerCallback)">RasterCodecs.Transform</see> method.</param>
	// Token: 0x02000215 RID: 533
	// (Invoke) Token: 0x0600060D RID: 1549
	public delegate CodecsTransformMarkerAction CodecsTransformMarkerCallback(int id, RasterNativeBuffer buffer, CodecsTransformFlags transform);
}
