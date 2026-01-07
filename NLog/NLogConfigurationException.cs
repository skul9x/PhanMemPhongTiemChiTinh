using System;
using System.Runtime.Serialization;

namespace NLog
{
	/// <summary>
	/// Exception thrown during NLog configuration.
	/// </summary>
	// Token: 0x020000F4 RID: 244
	[Serializable]
	public class NLogConfigurationException : Exception
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.NLogConfigurationException" /> class.
		/// </summary>
		// Token: 0x0600075A RID: 1882 RVA: 0x00014255 File Offset: 0x00012455
		public NLogConfigurationException()
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.NLogConfigurationException" /> class.
		/// </summary>
		/// <param name="message">The message.</param>
		// Token: 0x0600075B RID: 1883 RVA: 0x0001425D File Offset: 0x0001245D
		public NLogConfigurationException(string message) : base(message)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.NLogConfigurationException" /> class.
		/// </summary>
		/// <param name="message">The message.</param>
		/// <param name="innerException">The inner exception.</param>
		// Token: 0x0600075C RID: 1884 RVA: 0x00014266 File Offset: 0x00012466
		public NLogConfigurationException(string message, Exception innerException) : base(message, innerException)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.NLogConfigurationException" /> class.
		/// </summary>
		/// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> that holds the serialized object data about the exception being thrown.</param>
		/// <param name="context">The <see cref="T:System.Runtime.Serialization.StreamingContext" /> that contains contextual information about the source or destination.</param>
		/// <exception cref="T:System.ArgumentNullException">
		/// The <paramref name="info" /> parameter is null.
		/// </exception>
		/// <exception cref="T:System.Runtime.Serialization.SerializationException">
		/// The class name is null or <see cref="P:System.Exception.HResult" /> is zero (0).
		/// </exception>
		// Token: 0x0600075D RID: 1885 RVA: 0x00014270 File Offset: 0x00012470
		protected NLogConfigurationException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
