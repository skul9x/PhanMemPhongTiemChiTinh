using System;
using System.Globalization;
using System.Runtime.Serialization;
using Microsoft.Practices.ObjectBuilder2.Properties;

namespace Microsoft.Practices.ObjectBuilder2
{
	// Token: 0x02000007 RID: 7
	[Serializable]
	public class DependencyMissingException : Exception
	{
		// Token: 0x06000032 RID: 50 RVA: 0x000024A5 File Offset: 0x000014A5
		public DependencyMissingException()
		{
		}

		// Token: 0x06000033 RID: 51 RVA: 0x000024AD File Offset: 0x000014AD
		public DependencyMissingException(string message) : base(message)
		{
		}

		// Token: 0x06000034 RID: 52 RVA: 0x000024B6 File Offset: 0x000014B6
		public DependencyMissingException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x06000035 RID: 53 RVA: 0x000024C0 File Offset: 0x000014C0
		public DependencyMissingException(object buildKey) : base(string.Format(CultureInfo.CurrentCulture, Resources.MissingDependency, new object[]
		{
			buildKey
		}))
		{
		}

		// Token: 0x06000036 RID: 54 RVA: 0x000024EE File Offset: 0x000014EE
		protected DependencyMissingException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
