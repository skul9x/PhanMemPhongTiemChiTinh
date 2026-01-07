using System;
using System.Runtime.Serialization;

namespace Castle.MicroKernel.Exceptions
{
	// Token: 0x0200000F RID: 15
	[Serializable]
	public class CircularDependencyException : Exception
	{
		// Token: 0x06000043 RID: 67 RVA: 0x00002CDC File Offset: 0x00001CDC
		public CircularDependencyException()
		{
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00002CE4 File Offset: 0x00001CE4
		public CircularDependencyException(string message) : base(message)
		{
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00002CED File Offset: 0x00001CED
		public CircularDependencyException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00002CF7 File Offset: 0x00001CF7
		protected CircularDependencyException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
