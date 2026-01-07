using System;
using System.Configuration;
using Microsoft.Practices.EnterpriseLibrary.Common.Properties;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration
{
	// Token: 0x0200002B RID: 43
	public class FileConfigurationSourceElement : ConfigurationSourceElement
	{
		// Token: 0x06000109 RID: 265 RVA: 0x00004383 File Offset: 0x00003383
		public FileConfigurationSourceElement() : this(Resources.FileConfigurationSourceName, string.Empty)
		{
		}

		// Token: 0x0600010A RID: 266 RVA: 0x00004395 File Offset: 0x00003395
		public FileConfigurationSourceElement(string name, string filePath) : base(name, typeof(FileConfigurationSource))
		{
			this.FilePath = filePath;
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x0600010B RID: 267 RVA: 0x000043AF File Offset: 0x000033AF
		// (set) Token: 0x0600010C RID: 268 RVA: 0x000043C1 File Offset: 0x000033C1
		[ConfigurationProperty("filePath", IsRequired = true)]
		public string FilePath
		{
			get
			{
				return (string)base["filePath"];
			}
			set
			{
				base["filePath"] = value;
			}
		}

		// Token: 0x0600010D RID: 269 RVA: 0x000043D0 File Offset: 0x000033D0
		public override IConfigurationSource CreateSource()
		{
			return new FileConfigurationSource(this.FilePath);
		}

		// Token: 0x04000038 RID: 56
		private const string filePathProperty = "filePath";
	}
}
