using System;

namespace Aspose.ReSharperValueAnalysis
{
	// Token: 0x02000008 RID: 8
	[AttributeUsage(AttributeTargets.Constructor | AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
	internal sealed class StringFormatMethodAttribute : Attribute
	{
		// Token: 0x06000008 RID: 8 RVA: 0x00002090 File Offset: 0x00000290
		public StringFormatMethodAttribute(string formatParameterName)
		{
			this.myFormatParameterName = formatParameterName;
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000009 RID: 9 RVA: 0x000020A0 File Offset: 0x000002A0
		public string FormatParameterName
		{
			get
			{
				return this.myFormatParameterName;
			}
		}

		// Token: 0x04000002 RID: 2
		private readonly string myFormatParameterName;
	}
}
