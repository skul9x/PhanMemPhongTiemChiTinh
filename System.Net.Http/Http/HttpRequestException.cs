using System;
using System.Runtime.Serialization;

namespace System.Net.Http
{
	/// <summary>A base class for exceptions thrown by the <see cref="T:System.Net.Http.HttpClient" /> and <see cref="T:System.Net.Http.HttpMessageHandler" /> classes.</summary>
	// Token: 0x02000041 RID: 65
	[Serializable]
	public class HttpRequestException : Exception
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Net.Http.HttpRequestException" /> class.</summary>
		// Token: 0x060003B0 RID: 944 RVA: 0x0000EC0E File Offset: 0x0000CE0E
		public HttpRequestException() : this(null, null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Net.Http.HttpRequestException" /> class with a specific message that describes the current exception.</summary>
		/// <param name="message">A message that describes the current exception.</param>
		// Token: 0x060003B1 RID: 945 RVA: 0x0000EC18 File Offset: 0x0000CE18
		public HttpRequestException(string message) : this(message, null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Net.Http.HttpRequestException" /> class with a specific message that describes the current exception and an inner exception.</summary>
		/// <param name="message">A message that describes the current exception.</param>
		/// <param name="inner">The inner exception.</param>
		// Token: 0x060003B2 RID: 946 RVA: 0x0000EC22 File Offset: 0x0000CE22
		public HttpRequestException(string message, Exception inner) : base(message, inner)
		{
			base.SerializeObjectState += HttpRequestException.handleSerialization;
		}

		// Token: 0x060003B3 RID: 947 RVA: 0x0000EC37 File Offset: 0x0000CE37
		private static void HandleSerialization(object exception, SafeSerializationEventArgs eventArgs)
		{
			eventArgs.AddSerializedState(new HttpRequestException.EmptyState());
		}

		// Token: 0x04000115 RID: 277
		private static readonly EventHandler<SafeSerializationEventArgs> handleSerialization = new EventHandler<SafeSerializationEventArgs>(HttpRequestException.HandleSerialization);

		// Token: 0x02000042 RID: 66
		[Serializable]
		private class EmptyState : ISafeSerializationData
		{
			// Token: 0x060003B5 RID: 949 RVA: 0x0000EC58 File Offset: 0x0000CE58
			public void CompleteDeserialization(object deserialized)
			{
				HttpRequestException ex = (HttpRequestException)deserialized;
				ex.SerializeObjectState += HttpRequestException.handleSerialization;
			}
		}
	}
}
