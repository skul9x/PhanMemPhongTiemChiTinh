using System;
using System.Runtime.Serialization;

namespace SubSonic
{
	/// <summary>
	///
	/// </summary>
	// Token: 0x02000092 RID: 146
	[Serializable]
	public class SqlQueryException : Exception
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:SubSonic.SqlQueryException" /> class.
		/// </summary>
		// Token: 0x060007E3 RID: 2019 RVA: 0x00025747 File Offset: 0x00023947
		public SqlQueryException()
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:SubSonic.SqlQueryException" /> class.
		/// </summary>
		/// <param name="message">The message.</param>
		// Token: 0x060007E4 RID: 2020 RVA: 0x0002574F File Offset: 0x0002394F
		public SqlQueryException(string message) : base(message)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:SubSonic.SqlQueryException" /> class.
		/// </summary>
		/// <param name="message">The message.</param>
		/// <param name="inner">The inner.</param>
		// Token: 0x060007E5 RID: 2021 RVA: 0x00025758 File Offset: 0x00023958
		public SqlQueryException(string message, Exception inner) : base(message, inner)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:SubSonic.SqlQueryException" /> class.
		/// </summary>
		/// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> that holds the serialized object data about the exception being thrown.</param>
		/// <param name="context">The <see cref="T:System.Runtime.Serialization.StreamingContext" /> that contains contextual information about the source or destination.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="info" /> parameter is null. </exception>
		/// <exception cref="T:System.Runtime.Serialization.SerializationException">The class name is null or <see cref="P:System.Exception.HResult" /> is zero (0). </exception>
		// Token: 0x060007E6 RID: 2022 RVA: 0x00025762 File Offset: 0x00023962
		protected SqlQueryException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
