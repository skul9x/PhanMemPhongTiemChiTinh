using System;
using System.Net;
using System.Net.Http;
using System.Web.Http.Properties;

namespace System.Web.Http
{
	/// <summary> An exception that allows for a given <see cref="T:System.Net.Http.HttpResponseMessage" /> to be returned to the client. </summary>
	// Token: 0x0200003E RID: 62
	public class HttpResponseException : Exception
	{
		/// <summary> Initializes a new instance of the <see cref="T:System.Web.Http.HttpResponseException" /> class. </summary>
		/// <param name="statusCode">The status code of the response.</param>
		// Token: 0x06000173 RID: 371 RVA: 0x00007710 File Offset: 0x00005910
		public HttpResponseException(HttpStatusCode statusCode) : this(new HttpResponseMessage(statusCode))
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Http.HttpResponseException" /> class.</summary>
		/// <param name="response">The HTTP response to return to the client.</param>
		// Token: 0x06000174 RID: 372 RVA: 0x0000771E File Offset: 0x0000591E
		public HttpResponseException(HttpResponseMessage response) : base(SRResources.HttpResponseExceptionMessage)
		{
			if (response == null)
			{
				throw Error.ArgumentNull("response");
			}
			this.Response = response;
		}

		/// <summary>Gets the HTTP response to return to the client.</summary>
		/// <returns>The <see cref="T:System.Net.Http.HttpResponseMessage" /> that represents the HTTP response.</returns>
		// Token: 0x17000043 RID: 67
		// (get) Token: 0x06000175 RID: 373 RVA: 0x00007740 File Offset: 0x00005940
		// (set) Token: 0x06000176 RID: 374 RVA: 0x00007748 File Offset: 0x00005948
		public HttpResponseMessage Response { get; private set; }
	}
}
