using System;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration
{
	// Token: 0x02000028 RID: 40
	public class FileConfigurationParameter : IConfigurationParameter
	{
		// Token: 0x060000F0 RID: 240 RVA: 0x00003BED File Offset: 0x00002BED
		public FileConfigurationParameter(string fileName)
		{
			this.fileName = fileName;
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x060000F1 RID: 241 RVA: 0x00003BFC File Offset: 0x00002BFC
		public string FileName
		{
			get
			{
				return this.fileName;
			}
		}

		// Token: 0x04000034 RID: 52
		private readonly string fileName;
	}
}
