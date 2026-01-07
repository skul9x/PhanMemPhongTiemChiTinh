using System;
using System.Security.Authentication.ExtendedProtection;
using System.Security.Authentication.ExtendedProtection.Configuration;

namespace System.Web.Http.SelfHost.ServiceModel.Channels
{
	// Token: 0x0200002B RID: 43
	internal static class ChannelBindingUtility
	{
		// Token: 0x17000069 RID: 105
		// (get) Token: 0x060001E7 RID: 487 RVA: 0x00007ADD File Offset: 0x00005CDD
		public static ExtendedProtectionPolicy DisabledPolicy
		{
			get
			{
				return ChannelBindingUtility.disabledPolicy;
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x060001E8 RID: 488 RVA: 0x00007AE4 File Offset: 0x00005CE4
		public static ExtendedProtectionPolicy DefaultPolicy
		{
			get
			{
				return ChannelBindingUtility.defaultPolicy;
			}
		}

		// Token: 0x060001E9 RID: 489 RVA: 0x00007AEB File Offset: 0x00005CEB
		public static bool IsDefaultPolicy(ExtendedProtectionPolicy policy)
		{
			return object.ReferenceEquals(policy, ChannelBindingUtility.defaultPolicy);
		}

		// Token: 0x060001EA RID: 490 RVA: 0x00007AF8 File Offset: 0x00005CF8
		public static void InitializeFrom(ExtendedProtectionPolicy source, ExtendedProtectionPolicyElement destination)
		{
			if (!ChannelBindingUtility.IsDefaultPolicy(source))
			{
				destination.PolicyEnforcement = source.PolicyEnforcement;
				destination.ProtectionScenario = source.ProtectionScenario;
				destination.CustomServiceNames.Clear();
				if (source.CustomServiceNames != null)
				{
					foreach (object obj in source.CustomServiceNames)
					{
						string name = (string)obj;
						ServiceNameElement serviceNameElement = new ServiceNameElement();
						serviceNameElement.Name = name;
						destination.CustomServiceNames.Add(serviceNameElement);
					}
				}
			}
		}

		// Token: 0x060001EB RID: 491 RVA: 0x00007B98 File Offset: 0x00005D98
		public static ExtendedProtectionPolicy BuildPolicy(ExtendedProtectionPolicyElement configurationPolicy)
		{
			if (configurationPolicy.ElementInformation.IsPresent)
			{
				return configurationPolicy.BuildPolicy();
			}
			return ChannelBindingUtility.DefaultPolicy;
		}

		// Token: 0x0400008D RID: 141
		private static ExtendedProtectionPolicy disabledPolicy = new ExtendedProtectionPolicy(PolicyEnforcement.Never);

		// Token: 0x0400008E RID: 142
		private static ExtendedProtectionPolicy defaultPolicy = ChannelBindingUtility.disabledPolicy;
	}
}
