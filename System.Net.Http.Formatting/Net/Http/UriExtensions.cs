using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Net.Http.Formatting;
using System.Web.Http;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace System.Net.Http
{
	/// <summary>Contains extension methods to allow strongly typed objects to be read from the query component of <see cref="T:System.Uri" /> instances. </summary>
	// Token: 0x0200006B RID: 107
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static class UriExtensions
	{
		/// <summary>Parses the query portion of the specified URI.</summary>
		/// <returns>A  <see cref="T:System.Collections.Specialized.NameValueCollection" /> that contains the query parameters.</returns>
		/// <param name="address">The URI to parse.</param>
		// Token: 0x0600031B RID: 795 RVA: 0x0000E0A0 File Offset: 0x0000C2A0
		public static NameValueCollection ParseQueryString(this Uri address)
		{
			if (address == null)
			{
				throw Error.ArgumentNull("address");
			}
			return new FormDataCollection(address).ReadAsNameValueCollection();
		}

		/// <summary>Reads HTML form URL encoded data provided in the <see cref="T:System.Uri" /> query component as a <see cref="T:Newtonsoft.Json.Linq.JObject" /> object.</summary>
		/// <returns>true if the query component can be read as <see cref="T:Newtonsoft.Json.Linq.JObject" />; otherwise false.</returns>
		/// <param name="address">The <see cref="T:System.Uri" /> instance from which to read.</param>
		/// <param name="value">An object to be initialized with this instance or null if the conversion cannot be performed.</param>
		// Token: 0x0600031C RID: 796 RVA: 0x0000E0C4 File Offset: 0x0000C2C4
		public static bool TryReadQueryAsJson(this Uri address, out JObject value)
		{
			if (address == null)
			{
				throw Error.ArgumentNull("address");
			}
			IEnumerable<KeyValuePair<string, string>> nameValuePairs = new FormDataCollection(address);
			return FormUrlEncodedJson.TryParse(nameValuePairs, out value);
		}

		/// <summary>Reads HTML form URL encoded data provided in the URI query string as an object of a specified type.</summary>
		/// <returns>true if the query component of the URI can be read as the specified type; otherwise, false.</returns>
		/// <param name="address">The URI to read.</param>
		/// <param name="type">The type of object to read.</param>
		/// <param name="value">When this method returns, contains an object that is initialized from the query component of the URI. This parameter is treated as uninitialized.</param>
		// Token: 0x0600031D RID: 797 RVA: 0x0000E0F4 File Offset: 0x0000C2F4
		public static bool TryReadQueryAs(this Uri address, Type type, out object value)
		{
			if (address == null)
			{
				throw Error.ArgumentNull("address");
			}
			if (type == null)
			{
				throw Error.ArgumentNull("type");
			}
			IEnumerable<KeyValuePair<string, string>> nameValuePairs = new FormDataCollection(address);
			JObject token;
			if (FormUrlEncodedJson.TryParse(nameValuePairs, out token))
			{
				using (JTokenReader jtokenReader = new JTokenReader(token))
				{
					value = new JsonSerializer().Deserialize(jtokenReader, type);
				}
				return true;
			}
			value = null;
			return false;
		}

		/// <summary>Reads HTML form URL encoded data provided in the URI query string as an object of a specified type.</summary>
		/// <returns>true if the query component of the URI can be read as the specified type; otherwise, false.</returns>
		/// <param name="address">The URI to read.</param>
		/// <param name="value">When this method returns, contains an object that is initialized from the query component of the URI. This parameter is treated as uninitialized.</param>
		/// <typeparam name="T">The type of object to read.</typeparam>
		// Token: 0x0600031E RID: 798 RVA: 0x0000E174 File Offset: 0x0000C374
		public static bool TryReadQueryAs<T>(this Uri address, out T value)
		{
			if (address == null)
			{
				throw Error.ArgumentNull("address");
			}
			IEnumerable<KeyValuePair<string, string>> nameValuePairs = new FormDataCollection(address);
			JObject jobject;
			if (FormUrlEncodedJson.TryParse(nameValuePairs, out jobject))
			{
				value = jobject.ToObject<T>();
				return true;
			}
			value = default(T);
			return false;
		}
	}
}
