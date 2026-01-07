using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Net.Http.Formatting;
using System.Net.Http.Headers;
using System.Net.Http.Properties;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http;

namespace System.Net.Http
{
	/// <summary>Specifies extension methods to allow strongly typed objects to be read from HttpContent instances.</summary>
	// Token: 0x0200004A RID: 74
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static class HttpContentExtensions
	{
		/// <summary> Returns a Task that will yield an object of the specified type from the content instance. </summary>
		/// <returns>A Task that will yield an object instance of the specified type.</returns>
		/// <param name="content">The HttpContent instance from which to read.</param>
		/// <param name="type">The type of the object to read.</param>
		// Token: 0x0600025B RID: 603 RVA: 0x0000A345 File Offset: 0x00008545
		public static Task<object> ReadAsAsync(this HttpContent content, Type type)
		{
			return content.ReadAsAsync(type, new MediaTypeFormatterCollection());
		}

		/// <summary> Returns a Task that will yield an object of the specified type from the content instance using one of the provided formatters to deserialize the content. </summary>
		/// <returns>An object instance of the specified type.</returns>
		/// <param name="content">The HttpContent instance from which to read.</param>
		/// <param name="type">The type of the object to read.</param>
		/// <param name="formatters">The collection of MediaTypeFormatter instances to use.</param>
		// Token: 0x0600025C RID: 604 RVA: 0x0000A353 File Offset: 0x00008553
		public static Task<object> ReadAsAsync(this HttpContent content, Type type, IEnumerable<MediaTypeFormatter> formatters)
		{
			return HttpContentExtensions.ReadAsAsync<object>(content, type, formatters, null);
		}

		/// <summary> Returns a Task that will yield an object of the specified type from the content instance using one of the provided formatters to deserialize the content. </summary>
		/// <returns>An object instance of the specified type.</returns>
		/// <param name="content">The HttpContent instance from which to read.</param>
		/// <param name="type">The type of the object to read.</param>
		/// <param name="formatters">The collection of MediaTypeFormatter instances to use.</param>
		/// <param name="formatterLogger">The IFormatterLogger to log events to.</param>
		// Token: 0x0600025D RID: 605 RVA: 0x0000A35E File Offset: 0x0000855E
		public static Task<object> ReadAsAsync(this HttpContent content, Type type, IEnumerable<MediaTypeFormatter> formatters, IFormatterLogger formatterLogger)
		{
			return HttpContentExtensions.ReadAsAsync<object>(content, type, formatters, formatterLogger);
		}

		/// <summary> Returns a Task that will yield an object of the specified type &lt;typeparamref name="T" /&gt; from the content instance. </summary>
		/// <returns>An object instance of the specified type.</returns>
		/// <param name="content">The HttpContent instance from which to read.</param>
		/// <typeparam name="T">The type of the object to read.</typeparam>
		// Token: 0x0600025E RID: 606 RVA: 0x0000A369 File Offset: 0x00008569
		public static Task<T> ReadAsAsync<T>(this HttpContent content)
		{
			return content.ReadAsAsync(new MediaTypeFormatterCollection());
		}

		/// <summary> Returns a Task that will yield an object of the specified type &lt;typeparamref name="T" /&gt; from the content instance. </summary>
		/// <returns>An object instance of the specified type.</returns>
		/// <param name="content">The HttpContent instance from which to read.</param>
		/// <param name="formatters">The collection of MediaTyepFormatter instances to use.</param>
		/// <typeparam name="T">The type of the object to read.</typeparam>
		// Token: 0x0600025F RID: 607 RVA: 0x0000A376 File Offset: 0x00008576
		public static Task<T> ReadAsAsync<T>(this HttpContent content, IEnumerable<MediaTypeFormatter> formatters)
		{
			return HttpContentExtensions.ReadAsAsync<T>(content, typeof(T), formatters, null);
		}

		/// <summary> Returns a Task that will yield an object of the specified type &lt;typeparamref name="T" /&gt; from the content instance. </summary>
		/// <returns>An object instance of the specified type.</returns>
		/// <param name="content">The HttpContent instance from which to read.</param>
		/// <param name="formatters">The collection of MediaTypeFormatter instances to use.</param>
		/// <param name="formatterLogger">The IFormatterLogger to log events to.</param>
		/// <typeparam name="T">The type of the object to read.</typeparam>
		// Token: 0x06000260 RID: 608 RVA: 0x0000A38A File Offset: 0x0000858A
		public static Task<T> ReadAsAsync<T>(this HttpContent content, IEnumerable<MediaTypeFormatter> formatters, IFormatterLogger formatterLogger)
		{
			return HttpContentExtensions.ReadAsAsync<T>(content, typeof(T), formatters, formatterLogger);
		}

		// Token: 0x06000261 RID: 609 RVA: 0x0000A3CC File Offset: 0x000085CC
		private static Task<T> ReadAsAsync<T>(HttpContent content, Type type, IEnumerable<MediaTypeFormatter> formatters, IFormatterLogger formatterLogger)
		{
			if (content == null)
			{
				throw Error.ArgumentNull("content");
			}
			if (type == null)
			{
				throw Error.ArgumentNull("type");
			}
			if (formatters == null)
			{
				throw Error.ArgumentNull("formatters");
			}
			ObjectContent objectContent = content as ObjectContent;
			if (objectContent != null && objectContent.Value != null && type.IsAssignableFrom(objectContent.Value.GetType()))
			{
				return TaskHelpers.FromResult<T>((T)((object)objectContent.Value));
			}
			MediaTypeFormatter formatter = null;
			MediaTypeHeaderValue contentType = content.Headers.ContentType;
			if (contentType == null)
			{
				T result = (T)((object)MediaTypeFormatter.GetDefaultValueForType(type));
				return TaskHelpers.FromResult<T>(result);
			}
			formatter = new MediaTypeFormatterCollection(formatters).FindReader(type, contentType);
			if (formatter == null)
			{
				string text = (contentType != null) ? contentType.MediaType : Resources.UndefinedMediaType;
				throw Error.InvalidOperation(Resources.NoReadSerializerAvailable, new object[]
				{
					type.Name,
					text
				});
			}
			return content.ReadAsStreamAsync().Then((Stream stream) => formatter.ReadFromStreamAsync(type, stream, content, formatterLogger).CastFromObject<T>(), default(CancellationToken), false);
		}
	}
}
