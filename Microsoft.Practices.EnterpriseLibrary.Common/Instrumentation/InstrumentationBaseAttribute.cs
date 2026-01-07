using System;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Instrumentation
{
	// Token: 0x02000006 RID: 6
	public class InstrumentationBaseAttribute : Attribute
	{
		// Token: 0x06000012 RID: 18 RVA: 0x00002355 File Offset: 0x00001355
		protected InstrumentationBaseAttribute(string subjectName)
		{
			if (string.IsNullOrEmpty(subjectName))
			{
				throw new ArgumentException("subjectName");
			}
			this.subjectName = subjectName;
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000013 RID: 19 RVA: 0x00002377 File Offset: 0x00001377
		public string SubjectName
		{
			get
			{
				return this.subjectName;
			}
		}

		// Token: 0x04000009 RID: 9
		private string subjectName;
	}
}
