using System;
using System.IO;

namespace Leadtools.Codecs
{
	/// <summary>Information for the <see cref="E:Leadtools.Codecs.RasterCodecs.RedirectSeek">RasterCodecs.RedirectSeek</see> event. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
	/// <noremarks />
	/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.StartRedirecting">RasterCodecs.StartRedirecting</see></example>
	// Token: 0x020001F7 RID: 503
	public class CodecsRedirectSeekEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:Leadtools.Codecs.CodecsRedirectSeekEventArgs" /> class. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.StartRedirecting">RasterCodecs.StartRedirecting</see></example>
		// Token: 0x0600047C RID: 1148 RVA: 0x000048F8 File Offset: 0x00003CF8
		public CodecsRedirectSeekEventArgs()
		{
			this._offset = 0L;
			this._origin = SeekOrigin.Begin;
		}

		// Token: 0x0600047D RID: 1149 RVA: 0x0000491C File Offset: 0x00003D1C
		internal void Init(long offset, SeekOrigin origin)
		{
			this._offset = offset;
			this._origin = origin;
		}

		/// <summary>Gets or sets the byte offset relative to <see cref="P:Leadtools.Codecs.CodecsRedirectSeekEventArgs.Origin" />. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>The byte offset relative to <see cref="P:Leadtools.Codecs.CodecsRedirectSeekEventArgs.Origin" /> this seek operation should move. After the seek operation is done.
		///       This property should updated with the new offset value.</value>
		/// <remarks>
		///       If <see cref="P:Leadtools.Codecs.CodecsRedirectSeekEventArgs.Offset" /> is negative, the new position is required to precede the position specified by <see cref="P:Leadtools.Codecs.CodecsRedirectSeekEventArgs.Origin" />
		///       by the number of bytes specified by <see cref="P:Leadtools.Codecs.CodecsRedirectSeekEventArgs.Offset" />. If <see cref="P:Leadtools.Codecs.CodecsRedirectSeekEventArgs.Offset" /> is zero (0), the new position is required
		///       to be the position specified by <see cref="P:Leadtools.Codecs.CodecsRedirectSeekEventArgs.Origin" />. If <see cref="P:Leadtools.Codecs.CodecsRedirectSeekEventArgs.Offset" /> is positive, the new position is required to
		///       follow the position specified by <see cref="P:Leadtools.Codecs.CodecsRedirectSeekEventArgs.Origin" /> by the number of bytes specified by <see cref="P:Leadtools.Codecs.CodecsRedirectSeekEventArgs.Offset" />.
		///       </remarks>
		/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.StartRedirecting">RasterCodecs.StartRedirecting</see></example>
		// Token: 0x17000068 RID: 104
		// (get) Token: 0x0600047E RID: 1150 RVA: 0x000047A8 File Offset: 0x00003BA8
		// (set) Token: 0x0600047F RID: 1151 RVA: 0x000047BC File Offset: 0x00003BBC
		public long Offset
		{
			get
			{
				return this._offset;
			}
			set
			{
				this._offset = value;
			}
		}

		/// <summary>Gets a value indicating the reference point used to obtain the new position. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>A <see cref="T:System.IO.SeekOrigin" /> value indicating the reference point used to obtain the new position.</value>
		/// <remarks>
		///       If <see cref="P:Leadtools.Codecs.CodecsRedirectSeekEventArgs.Offset" /> is negative, the new position is required to precede the position specified by <see cref="P:Leadtools.Codecs.CodecsRedirectSeekEventArgs.Origin" />
		///       by the number of bytes specified by <see cref="P:Leadtools.Codecs.CodecsRedirectSeekEventArgs.Offset" />. If <see cref="P:Leadtools.Codecs.CodecsRedirectSeekEventArgs.Offset" /> is zero (0), the new position is required
		///       to be the position specified by <see cref="P:Leadtools.Codecs.CodecsRedirectSeekEventArgs.Origin" />. If <see cref="P:Leadtools.Codecs.CodecsRedirectSeekEventArgs.Offset" /> is positive, the new position is required to
		///       follow the position specified by <see cref="P:Leadtools.Codecs.CodecsRedirectSeekEventArgs.Origin" /> by the number of bytes specified by <see cref="P:Leadtools.Codecs.CodecsRedirectSeekEventArgs.Offset" />.
		///       </remarks>
		/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.StartRedirecting">RasterCodecs.StartRedirecting</see></example>
		// Token: 0x17000067 RID: 103
		// (get) Token: 0x06000480 RID: 1152 RVA: 0x000047D0 File Offset: 0x00003BD0
		public SeekOrigin Origin
		{
			get
			{
				return this._origin;
			}
		}

		// Token: 0x04000695 RID: 1685
		private long _offset;

		// Token: 0x04000696 RID: 1686
		private SeekOrigin _origin;
	}
}
