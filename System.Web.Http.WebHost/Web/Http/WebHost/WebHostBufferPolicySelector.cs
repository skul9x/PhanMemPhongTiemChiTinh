using System;
using System.Net.Http;
using System.Web.Http.Hosting;

namespace System.Web.Http.WebHost
{
	/// <summary>Represents the web host buffer policy selector.</summary>
	// Token: 0x02000010 RID: 16
	public class WebHostBufferPolicySelector : IHostBufferPolicySelector
	{
		/// <summary>Gets a value that indicates whether the host should buffer the entity body of the HTTP request.</summary>
		/// <returns>true if buffering should be used; otherwise a streamed request should be used.</returns>
		/// <param name="hostContext">The host context.</param>
		// Token: 0x0600006F RID: 111 RVA: 0x00003F5B File Offset: 0x0000215B
		public virtual bool UseBufferedInputStream(object hostContext)
		{
			if (hostContext == null)
			{
				throw Error.ArgumentNull("hostContext");
			}
			return true;
		}

		/// <summary>Uses a buffered output stream for the web host.</summary>
		/// <returns>A buffered output stream.</returns>
		/// <param name="response">The response.</param>
		// Token: 0x06000070 RID: 112 RVA: 0x00003F6C File Offset: 0x0000216C
		public virtual bool UseBufferedOutputStream(HttpResponseMessage response)
		{
			if (response == null)
			{
				throw Error.ArgumentNull("response");
			}
			HttpContent content = response.Content;
			if (content != null)
			{
				long? contentLength = content.Headers.ContentLength;
				return (contentLength == null || contentLength.Value < 0L) && !(content is StreamContent) && !(content is PushStreamContent);
			}
			return false;
		}
	}
}
