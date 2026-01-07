using System;
using System.Drawing;
using System.Globalization;
using System.Resources;

namespace Janus.Windows.Ribbon
{
	// Token: 0x0200008C RID: 140
	internal class JNSDD
	{
		// Token: 0x06000C73 RID: 3187 RVA: 0x00051F38 File Offset: 0x00050138
		internal JNSDD()
		{
		}

		// Token: 0x06000C74 RID: 3188 RVA: 0x00051F40 File Offset: 0x00050140
		internal static ResourceManager a()
		{
			if (object.ReferenceEquals(JNSDD.a, null))
			{
				ResourceManager resourceManager = new ResourceManager(typeof(ResourceFile));
				JNSDD.a = resourceManager;
			}
			return JNSDD.a;
		}

		// Token: 0x06000C75 RID: 3189 RVA: 0x00051F75 File Offset: 0x00050175
		internal static CultureInfo a()
		{
			return JNSDD.a;
		}

		// Token: 0x06000C76 RID: 3190 RVA: 0x00051F7C File Offset: 0x0005017C
		internal static void a(CultureInfo A_0)
		{
			JNSDD.a = A_0;
		}

		// Token: 0x06000C77 RID: 3191 RVA: 0x00051F84 File Offset: 0x00050184
		internal static Bitmap a()
		{
			object @object = JNSDD.a().GetObject(global::a.a("ᒬᓑᓎᓌᓔ"), JNSDD.a);
			return (Bitmap)@object;
		}

		// Token: 0x06000C78 RID: 3192 RVA: 0x00051FB4 File Offset: 0x000501B4
		internal static Bitmap b()
		{
			object @object = JNSDD.a().GetObject(global::a.a("ᓐᓛᓘᓞᓙᓐᓕᓢᓙᓑ"), JNSDD.a);
			return (Bitmap)@object;
		}

		// Token: 0x06000C79 RID: 3193 RVA: 0x00051FE4 File Offset: 0x000501E4
		internal static Bitmap c()
		{
			object @object = JNSDD.a().GetObject(global::a.a("ᓑᓎᓕᓙ"), JNSDD.a);
			return (Bitmap)@object;
		}

		// Token: 0x0400065A RID: 1626
		private static ResourceManager a;

		// Token: 0x0400065B RID: 1627
		private static CultureInfo a;
	}
}
