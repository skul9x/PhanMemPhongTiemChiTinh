using System;
using System.ComponentModel;
using System.ServiceModel.Security;
using System.Web.Http;

namespace System.Net.Http
{
	/// <summary>Provides extension methods for <see cref="T:System.Net.Http.HttpRequestMessage" />.</summary>
	// Token: 0x0200000E RID: 14
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static class HttpRequestMessageExtensions
	{
		/// <summary>Gets the current <see cref="T:System.ServiceModel.Security.SecurityMessageProperty" /> stored in the request message properties for the given request.</summary>
		/// <returns>The current <see cref="T:System.ServiceModel.Security.SecurityMessageProperty" />.</returns>
		/// <param name="request">The request.</param>
		// Token: 0x06000060 RID: 96 RVA: 0x00003DAB File Offset: 0x00001FAB
		public static SecurityMessageProperty GetSecurityMessageProperty(this HttpRequestMessage request)
		{
			if (request == null)
			{
				throw Error.ArgumentNull("request");
			}
			return request.GetProperty("Security");
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00003DC8 File Offset: 0x00001FC8
		private static T GetProperty<T>(this HttpRequestMessage request, string key)
		{
			T result;
			request.Properties.TryGetValue(key, out result);
			return result;
		}

		// Token: 0x0400000A RID: 10
		private const string SecurityKey = "Security";
	}
}
