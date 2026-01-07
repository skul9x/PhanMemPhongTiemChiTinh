using System;

namespace SubSonic
{
	/// <summary>
	/// Summary for the SubSonicConfig class
	/// </summary>
	// Token: 0x0200008B RID: 139
	public static class SubSonicConfig
	{
		/// <summary>
		/// Gets the default data provider.
		/// </summary>
		/// <value>The default data provider.</value>
		// Token: 0x17000159 RID: 345
		// (get) Token: 0x060007A8 RID: 1960 RVA: 0x00025040 File Offset: 0x00023240
		public static DataProvider DefaultDataProvider
		{
			get
			{
				return DataService.Provider;
			}
		}

		/// <summary>
		/// Gets or sets the template directory.
		/// </summary>
		/// <value>The template directory.</value>
		// Token: 0x1700015A RID: 346
		// (get) Token: 0x060007A9 RID: 1961 RVA: 0x00025047 File Offset: 0x00023247
		// (set) Token: 0x060007AA RID: 1962 RVA: 0x0002504E File Offset: 0x0002324E
		public static string TemplateDirectory
		{
			get
			{
				return SubSonicConfig.templateDirectory;
			}
			set
			{
				SubSonicConfig.templateDirectory = value;
			}
		}

		// Token: 0x04000362 RID: 866
		private static string templateDirectory = string.Empty;
	}
}
