using System;
using System.IO;
using System.Net.Http.Formatting;
using System.Net.Http.Headers;
using System.Net.Http.Properties;
using System.Threading.Tasks;
using System.Web.Http;

namespace System.Net.Http
{
	/// <summary> Contains a value as well as an associated <see cref="T:System.Net.Http.Formatting.MediaTypeFormatter" /> that will be used to serialize the value when writing this content. </summary>
	// Token: 0x02000068 RID: 104
	public class ObjectContent : HttpContent
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Net.Http.ObjectContent" /> class.</summary>
		/// <param name="type">The type of object this instance will contain.</param>
		/// <param name="value">The value of the object this instance will contain.</param>
		/// <param name="formatter">The formatter to use when serializing the value.</param>
		// Token: 0x0600030B RID: 779 RVA: 0x0000DE99 File Offset: 0x0000C099
		public ObjectContent(Type type, object value, MediaTypeFormatter formatter) : this(type, value, formatter, null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Net.Http.ObjectContent" /> class.</summary>
		/// <param name="type">The type of object this instance will contain.</param>
		/// <param name="value">The value of the object this instance will contain.</param>
		/// <param name="formatter">The formatter to use when serializing the value.</param>
		/// <param name="mediaType">The authoritative value of the Content-Type header.</param>
		// Token: 0x0600030C RID: 780 RVA: 0x0000DEA5 File Offset: 0x0000C0A5
		public ObjectContent(Type type, object value, MediaTypeFormatter formatter, string mediaType) : this(type, value, formatter, ObjectContent.BuildHeaderValue(mediaType))
		{
		}

		/// <summary> Initializes a new instance of the <see cref="T:System.Net.Http.ObjectContent" /> class. </summary>
		/// <param name="type">The type of object this instance will contain.</param>
		/// <param name="value">The value of the object this instance will contain.</param>
		/// <param name="formatter">The formatter to use when serializing the value.</param>
		/// <param name="mediaType">The authoritative value of the Content-Type header. Can be null, in which case the default content type of the formatter will be used.</param>
		// Token: 0x0600030D RID: 781 RVA: 0x0000DEB8 File Offset: 0x0000C0B8
		public ObjectContent(Type type, object value, MediaTypeFormatter formatter, MediaTypeHeaderValue mediaType)
		{
			if (type == null)
			{
				throw Error.ArgumentNull("type");
			}
			if (formatter == null)
			{
				throw Error.ArgumentNull("formatter");
			}
			if (!formatter.CanWriteType(type))
			{
				throw Error.InvalidOperation(Resources.ObjectContent_FormatterCannotWriteType, new object[]
				{
					formatter.GetType().FullName,
					type.Name
				});
			}
			this._formatter = formatter;
			this.ObjectType = type;
			this.VerifyAndSetObject(value);
			this._formatter.SetDefaultContentHeaders(type, base.Headers, mediaType);
		}

		/// <summary>Gets the type of object managed by this <see cref="T:System.Net.Http.ObjectContent" /> instance.</summary>
		/// <returns>The object type.</returns>
		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x0600030E RID: 782 RVA: 0x0000DF49 File Offset: 0x0000C149
		// (set) Token: 0x0600030F RID: 783 RVA: 0x0000DF51 File Offset: 0x0000C151
		public Type ObjectType { get; private set; }

		/// <summary>Gets the media-type formatter associated with this content instance.</summary>
		/// <returns>The <see cref="T:System.Net.Http.Formatting.MediaTypeFormatter" />.</returns>
		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x06000310 RID: 784 RVA: 0x0000DF5A File Offset: 0x0000C15A
		public MediaTypeFormatter Formatter
		{
			get
			{
				return this._formatter;
			}
		}

		/// <summary>Gets or sets the value of the content.</summary>
		/// <returns>The content value.</returns>
		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x06000311 RID: 785 RVA: 0x0000DF62 File Offset: 0x0000C162
		// (set) Token: 0x06000312 RID: 786 RVA: 0x0000DF6A File Offset: 0x0000C16A
		public object Value
		{
			get
			{
				return this._value;
			}
			set
			{
				this.VerifyAndSetObject(value);
			}
		}

		// Token: 0x06000313 RID: 787 RVA: 0x0000DF73 File Offset: 0x0000C173
		internal static MediaTypeHeaderValue BuildHeaderValue(string mediaType)
		{
			if (mediaType == null)
			{
				return null;
			}
			return new MediaTypeHeaderValue(mediaType);
		}

		/// <summary>Asynchronously serializes the object's content to the given stream.</summary>
		/// <returns>The task object representing the asynchronous operation.</returns>
		/// <param name="stream">The stream to write to.</param>
		/// <param name="context">The associated <see cref="T:System.Net.TransportContext" />.</param>
		// Token: 0x06000314 RID: 788 RVA: 0x0000DF80 File Offset: 0x0000C180
		protected override Task SerializeToStreamAsync(Stream stream, TransportContext context)
		{
			return this._formatter.WriteToStreamAsync(this.ObjectType, this.Value, stream, this, context);
		}

		/// <summary>Computes the length of the stream if possible.</summary>
		/// <returns>true if the length has been computed; otherwise, false.</returns>
		/// <param name="length">Receives the computed length of the stream.</param>
		// Token: 0x06000315 RID: 789 RVA: 0x0000DF9C File Offset: 0x0000C19C
		protected override bool TryComputeLength(out long length)
		{
			length = -1L;
			return false;
		}

		// Token: 0x06000316 RID: 790 RVA: 0x0000DFA3 File Offset: 0x0000C1A3
		private static bool IsTypeNullable(Type type)
		{
			return !type.IsValueType || (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Nullable<>));
		}

		// Token: 0x06000317 RID: 791 RVA: 0x0000DFD0 File Offset: 0x0000C1D0
		private void VerifyAndSetObject(object value)
		{
			if (value == null)
			{
				if (!ObjectContent.IsTypeNullable(this.ObjectType))
				{
					throw Error.InvalidOperation(Resources.CannotUseNullValueType, new object[]
					{
						typeof(ObjectContent).Name,
						this.ObjectType.Name
					});
				}
			}
			else
			{
				Type type = value.GetType();
				if (!this.ObjectType.IsAssignableFrom(type))
				{
					throw Error.Argument("value", Resources.ObjectAndTypeDisagree, new object[]
					{
						type.Name,
						this.ObjectType.Name
					});
				}
			}
			this._value = value;
		}

		// Token: 0x04000170 RID: 368
		private object _value;

		// Token: 0x04000171 RID: 369
		private readonly MediaTypeFormatter _formatter;
	}
}
