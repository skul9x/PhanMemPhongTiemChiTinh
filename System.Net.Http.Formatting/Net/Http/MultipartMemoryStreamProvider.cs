using System;
using System.IO;
using System.Net.Http.Headers;
using System.Web.Http;

namespace System.Net.Http
{
	/// <summary>Represents a multipart memory stream provider.</summary>
	// Token: 0x02000067 RID: 103
	public class MultipartMemoryStreamProvider : MultipartStreamProvider
	{
		/// <summary>Returns the <see cref="T:System.IO.Stream" /> for the <see cref="T:System.Net.Http.MultipartMemoryStreamProvider" />.</summary>
		/// <returns>The <see cref="T:System.IO.Stream" /> for the <see cref="T:System.Net.Http.MultipartMemoryStreamProvider" />.</returns>
		/// <param name="parent">A <see cref="T:System.Net.Http.HttpContent" /> object.</param>
		/// <param name="headers">The HTTP content headers.</param>
		// Token: 0x06000309 RID: 777 RVA: 0x0000DE6E File Offset: 0x0000C06E
		public override Stream GetStream(HttpContent parent, HttpContentHeaders headers)
		{
			if (parent == null)
			{
				throw Error.ArgumentNull("parent");
			}
			if (headers == null)
			{
				throw Error.ArgumentNull("headers");
			}
			return new MemoryStream();
		}
	}
}
