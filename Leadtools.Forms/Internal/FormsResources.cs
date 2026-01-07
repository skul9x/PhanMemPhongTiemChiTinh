using System;
using System.Resources;
using System.Threading;

namespace Leadtools.Forms.Internal
{
	// Token: 0x0200001D RID: 29
	internal static class FormsResources
	{
		// Token: 0x06000103 RID: 259 RVA: 0x00008100 File Offset: 0x00006300
		private static ResourceManager a()
		{
			int a_ = 6;
			int num = 0;
			for (;;)
			{
				object obj;
				switch (num)
				{
				case 1:
					goto IL_77;
				case 2:
					try
					{
						FormsResources.a = new ResourceManager(<Module>.a("ꋭ闯鏱郳苵韷闹郻跽⻿䐁欃琅攇礉∋䴍缏缑礓礕瘗㐙丛笝匟䴡儣吥䬧伩弫-振䘱䘳張嘷崹伻", a_), typeof(FormsResources).Assembly);
						goto IL_90;
					}
					finally
					{
						Monitor.Exit(obj);
					}
					goto IL_77;
				}
				if (true)
				{
				}
				if (FormsResources.a == null)
				{
					num = 1;
					continue;
				}
				break;
				IL_77:
				Monitor.Enter(obj = FormsResources.a);
				num = 2;
			}
			IL_90:
			return FormsResources.a;
		}

		// Token: 0x06000104 RID: 260 RVA: 0x000081B4 File Offset: 0x000063B4
		public static string GetString(FormsResources.StringName name)
		{
			ResourceManager resourceManager = FormsResources.a();
			return resourceManager.GetString(name.ToString());
		}

		// Token: 0x04000059 RID: 89
		private static ResourceManager a;

		// Token: 0x0400005A RID: 90
		private static object a = new object();

		// Token: 0x0200001E RID: 30
		public enum StringName
		{
			// Token: 0x0400005C RID: 92
			InvalidXmlData,
			// Token: 0x0400005D RID: 93
			MustBeGreaterOrEqualToZero,
			// Token: 0x0400005E RID: 94
			MustBeAValueBetweenXAndY,
			// Token: 0x0400005F RID: 95
			NotXmlDocument,
			// Token: 0x04000060 RID: 96
			NotXmlElement,
			// Token: 0x04000061 RID: 97
			NotXmlNavigator
		}
	}
}
