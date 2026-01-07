using System;
using System.IO;
using System.Net.Http;
using System.Net.Http.Formatting;
using System.Threading;
using System.Threading.Tasks;

namespace System.Web.Http.ModelBinding
{
	/// <summary>Represents the <see cref="T:System.Net.Http.Formatting.MediaTypeFormatter" /> class for handling HTML form URL-ended data, also known as application/x-www-form-urlencoded.  </summary>
	// Token: 0x02000041 RID: 65
	public class JQueryMvcFormUrlEncodedFormatter : FormUrlEncodedMediaTypeFormatter
	{
		/// <summary> Determines whether this <see cref="T:System.Web.Http.ModelBinding.JQueryMvcFormUrlEncodedFormatter" /> can read objects of the specified <paramref name="type" />. </summary>
		/// <returns>true if objects of this type can be read; otherwise false.</returns>
		/// <param name="type">The type of object that will be read.</param>
		// Token: 0x0600017A RID: 378 RVA: 0x00007793 File Offset: 0x00005993
		public override bool CanReadType(Type type)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			return true;
		}

		/// <summary>Reads an object of the specified <paramref name="type" /> from the specified stream. This method is called during deserialization.</summary>
		/// <returns>A <see cref="T:System.Threading.Tasks.Task" /> whose result will be the object instance that has been read.</returns>
		/// <param name="type">The type of object to read.</param>
		/// <param name="readStream">The <see cref="T:System.IO.Stream" /> from which to read.</param>
		/// <param name="content">The content being read.</param>
		/// <param name="formatterLogger">The <see cref="T:System.Net.Http.Formatting.IFormatterLogger" /> to log events to.</param>
		// Token: 0x0600017B RID: 379 RVA: 0x00007828 File Offset: 0x00005A28
		public override Task<object> ReadFromStreamAsync(Type type, Stream readStream, HttpContent content, IFormatterLogger formatterLogger)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			if (readStream == null)
			{
				throw new ArgumentNullException("readStream");
			}
			if (base.CanReadType(type))
			{
				return base.ReadFromStreamAsync(type, readStream, content, formatterLogger);
			}
			return base.ReadFromStreamAsync(typeof(FormDataCollection), readStream, content, formatterLogger).Then(delegate(object obj)
			{
				FormDataCollection formData = (FormDataCollection)obj;
				object result;
				try
				{
					result = formData.ReadAs(type, string.Empty, this.RequiredMemberSelector, formatterLogger);
				}
				catch (Exception exception)
				{
					if (formatterLogger == null)
					{
						throw;
					}
					formatterLogger.LogError(string.Empty, exception);
					result = MediaTypeFormatter.GetDefaultValueForType(type);
				}
				return result;
			}, default(CancellationToken), false);
		}
	}
}
