using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace Janus.Windows.Common.Properties
{
	// Token: 0x02000028 RID: 40
	[CompilerGenerated]
	[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "2.0.0.0")]
	[DebuggerNonUserCode]
	internal class Resources
	{
		// Token: 0x06000249 RID: 585 RVA: 0x0001AA64 File Offset: 0x00019A64
		internal Resources()
		{
		}

		// Token: 0x0600024A RID: 586 RVA: 0x0001AA6C File Offset: 0x00019A6C
		internal static ResourceManager a()
		{
			if (object.ReferenceEquals(Resources.a, null))
			{
				ResourceManager resourceManager = new ResourceManager(global::a.a("ᒳᓊᓗᓞᓜᒗᓀᓒᓗᓍᓘᓠᓜᒗᒬᓘᓖᓖᓘᓗᒗᒹᓛᓘᓙᓎᓛᓝᓒᓎᓜᒗᒻᓎᓜᓘᓞᓛᓌᓎᓜ"), typeof(Resources).Assembly);
				Resources.a = resourceManager;
			}
			return Resources.a;
		}

		// Token: 0x0600024B RID: 587 RVA: 0x0001AAB0 File Offset: 0x00019AB0
		internal static CultureInfo a()
		{
			return Resources.a;
		}

		// Token: 0x0600024C RID: 588 RVA: 0x0001AAB7 File Offset: 0x00019AB7
		internal static void a(CultureInfo A_0)
		{
			Resources.a = A_0;
		}

		// Token: 0x0400023A RID: 570
		private static ResourceManager a;

		// Token: 0x0400023B RID: 571
		private static CultureInfo a;
	}
}
