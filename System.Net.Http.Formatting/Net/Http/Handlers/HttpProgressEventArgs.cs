using System;
using System.ComponentModel;

namespace System.Net.Http.Handlers
{
	/// <summary>Represents the event arguments for the HTTP progress.</summary>
	// Token: 0x0200001A RID: 26
	public class HttpProgressEventArgs : ProgressChangedEventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Net.Http.Handlers.HttpProgressEventArgs" /> class.</summary>
		/// <param name="progressPercentage">The percentage of the progress.</param>
		/// <param name="userToken">The user token.</param>
		/// <param name="bytesTransferred">The number of bytes transferred.</param>
		/// <param name="totalBytes">The total number of bytes transferred.</param>
		// Token: 0x060000A4 RID: 164 RVA: 0x00004818 File Offset: 0x00002A18
		public HttpProgressEventArgs(int progressPercentage, object userToken, int bytesTransferred, long? totalBytes) : base(progressPercentage, userToken)
		{
			this.BytesTransferred = bytesTransferred;
			this.TotalBytes = totalBytes;
		}

		/// <summary>Gets the number of bytes transferred in the HTTP progress.</summary>
		/// <returns>The number of bytes transferred in the HTTP progress.</returns>
		// Token: 0x17000010 RID: 16
		// (get) Token: 0x060000A5 RID: 165 RVA: 0x00004831 File Offset: 0x00002A31
		// (set) Token: 0x060000A6 RID: 166 RVA: 0x00004839 File Offset: 0x00002A39
		public int BytesTransferred { get; private set; }

		/// <summary>Gets the total number of bytes transferred by the HTTP progress.</summary>
		/// <returns>The total number of bytes transferred by the HTTP progress.</returns>
		// Token: 0x17000011 RID: 17
		// (get) Token: 0x060000A7 RID: 167 RVA: 0x00004842 File Offset: 0x00002A42
		// (set) Token: 0x060000A8 RID: 168 RVA: 0x0000484A File Offset: 0x00002A4A
		public long? TotalBytes { get; private set; }
	}
}
