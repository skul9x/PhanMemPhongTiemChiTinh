using System;
using System.Net.Http.Formatting;
using System.Net.Http.Headers;

namespace System.Net.Http
{
	/// <summary> Generic form of <see cref="T:System.Net.Http.ObjectContent" />. </summary>
	/// <typeparam name="T">The type of object this  class will contain.</typeparam>
	// Token: 0x02000069 RID: 105
	public class ObjectContent<T> : ObjectContent
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Net.Http.ObjectContent`1" /> class.</summary>
		/// <param name="value">The value of the object this instance will contain.</param>
		/// <param name="formatter">The formatter to use when serializing the value.</param>
		// Token: 0x06000318 RID: 792 RVA: 0x0000E06B File Offset: 0x0000C26B
		public ObjectContent(T value, MediaTypeFormatter formatter) : this(value, formatter, null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Net.Http.ObjectContent`1" /> class.</summary>
		/// <param name="value">The value of the object this instance will contain.</param>
		/// <param name="formatter">The formatter to use when serializing the value.</param>
		/// <param name="mediaType">The authoritative value of the Content-Type header.</param>
		// Token: 0x06000319 RID: 793 RVA: 0x0000E076 File Offset: 0x0000C276
		public ObjectContent(T value, MediaTypeFormatter formatter, string mediaType) : this(value, formatter, ObjectContent.BuildHeaderValue(mediaType))
		{
		}

		/// <summary> Initializes a new instance of the &lt;see cref="T:System.Net.Http.ObjectContent`1" /&gt; class. </summary>
		/// <param name="value">The value of the object this instance will contain.</param>
		/// <param name="formatter">The formatter to use when serializing the value.</param>
		/// <param name="mediaType">The authoritative value of the Content-Type header. Can be null, in which case the default content type of the formatter will be used.</param>
		// Token: 0x0600031A RID: 794 RVA: 0x0000E086 File Offset: 0x0000C286
		public ObjectContent(T value, MediaTypeFormatter formatter, MediaTypeHeaderValue mediaType) : base(typeof(T), value, formatter, mediaType)
		{
		}
	}
}
