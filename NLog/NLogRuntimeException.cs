using System;
using System.Runtime.Serialization;

namespace NLog
{
	/// <summary>
	/// Exception thrown during log event processing.
	/// </summary>
	// Token: 0x020000F5 RID: 245
	[Serializable]
	public class NLogRuntimeException : Exception
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.NLogRuntimeException" /> class.
		/// </summary>
		// Token: 0x0600075E RID: 1886 RVA: 0x0001427A File Offset: 0x0001247A
		public NLogRuntimeException()
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.NLogRuntimeException" /> class.
		/// </summary>
		/// <param name="message">The message.</param>
		// Token: 0x0600075F RID: 1887 RVA: 0x00014282 File Offset: 0x00012482
		public NLogRuntimeException(string message) : base(message)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.NLogRuntimeException" /> class.
		/// </summary>
		/// <param name="message">The message.</param>
		/// <param name="innerException">The inner exception.</param>
		// Token: 0x06000760 RID: 1888 RVA: 0x0001428B File Offset: 0x0001248B
		public NLogRuntimeException(string message, Exception innerException) : base(message, innerException)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.NLogRuntimeException" /> class.
		/// </summary>
		/// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> that holds the serialized object data about the exception being thrown.</param>
		/// <param name="context">The <see cref="T:System.Runtime.Serialization.StreamingContext" /> that contains contextual information about the source or destination.</param>
		/// <exception cref="T:System.ArgumentNullException">
		/// The <paramref name="info" /> parameter is null.
		/// </exception>
		/// <exception cref="T:System.Runtime.Serialization.SerializationException">
		/// The class name is null or <see cref="P:System.Exception.HResult" /> is zero (0).
		/// </exception>
		// Token: 0x06000761 RID: 1889 RVA: 0x00014295 File Offset: 0x00012495
		protected NLogRuntimeException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
