using System;
using System.Configuration;

namespace SubSonic
{
	/// <summary>
	/// Summary for the SubSonicSection class
	/// </summary>
	// Token: 0x02000053 RID: 83
	public class SubSonicSection : ConfigurationSection
	{
		/// <summary>
		/// Gets the providers.
		/// </summary>
		/// <value>The providers.</value>
		// Token: 0x170000EA RID: 234
		// (get) Token: 0x0600040E RID: 1038 RVA: 0x00010FF1 File Offset: 0x0000F1F1
		[ConfigurationProperty("providers")]
		public ProviderSettingsCollection Providers
		{
			get
			{
				return (ProviderSettingsCollection)base["providers"];
			}
		}

		/// <summary>
		/// Gets or sets the default provider.
		/// </summary>
		/// <value>The default provider.</value>
		// Token: 0x170000EB RID: 235
		// (get) Token: 0x0600040F RID: 1039 RVA: 0x00011003 File Offset: 0x0000F203
		// (set) Token: 0x06000410 RID: 1040 RVA: 0x00011015 File Offset: 0x0000F215
		[ConfigurationProperty("defaultProvider", DefaultValue = "SqlDataProvider")]
		public string DefaultProvider
		{
			get
			{
				return (string)base["defaultProvider"];
			}
			set
			{
				base["defaultProvider"] = value;
			}
		}

		/// <summary>
		/// Gets or sets the enable trace.
		/// </summary>
		/// <value>The enable trace.</value>
		// Token: 0x170000EC RID: 236
		// (get) Token: 0x06000411 RID: 1041 RVA: 0x00011023 File Offset: 0x0000F223
		// (set) Token: 0x06000412 RID: 1042 RVA: 0x00011035 File Offset: 0x0000F235
		[ConfigurationProperty("enableTrace", DefaultValue = "false")]
		public string EnableTrace
		{
			get
			{
				return (string)base["enableTrace"];
			}
			set
			{
				base["enableTrace"] = value;
			}
		}

		/// <summary>
		/// Gets or sets the template directory.
		/// </summary>
		/// <value>The template directory.</value>
		// Token: 0x170000ED RID: 237
		// (get) Token: 0x06000413 RID: 1043 RVA: 0x00011043 File Offset: 0x0000F243
		// (set) Token: 0x06000414 RID: 1044 RVA: 0x00011055 File Offset: 0x0000F255
		[ConfigurationProperty("templateDirectory", DefaultValue = "")]
		public string TemplateDirectory
		{
			get
			{
				return (string)base["templateDirectory"];
			}
			set
			{
				base["templateDirectory"] = value;
			}
		}
	}
}
