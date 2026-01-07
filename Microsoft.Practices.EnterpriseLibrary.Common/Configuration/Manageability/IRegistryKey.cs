using System;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability
{
	// Token: 0x0200005A RID: 90
	public interface IRegistryKey : IDisposable
	{
		// Token: 0x06000218 RID: 536
		void Close();

		// Token: 0x06000219 RID: 537
		bool? GetBoolValue(string valueName);

		// Token: 0x0600021A RID: 538
		T? GetEnumValue<T>(string valueName) where T : struct;

		// Token: 0x0600021B RID: 539
		int? GetIntValue(string valueName);

		// Token: 0x0600021C RID: 540
		string GetStringValue(string valueName);

		// Token: 0x0600021D RID: 541
		Type GetTypeValue(string valueName);

		// Token: 0x0600021E RID: 542
		string[] GetValueNames();

		// Token: 0x0600021F RID: 543
		IRegistryKey OpenSubKey(string name);

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x06000220 RID: 544
		bool IsPolicyKey { get; }

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x06000221 RID: 545
		string Name { get; }
	}
}
