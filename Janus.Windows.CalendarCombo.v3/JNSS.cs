using System;
using System.Drawing;
using System.Globalization;
using System.Resources;

namespace Janus.Windows.CalendarCombo
{
	// Token: 0x0200002A RID: 42
	internal class JNSS
	{
		// Token: 0x06000378 RID: 888 RVA: 0x000133EB File Offset: 0x000115EB
		internal JNSS()
		{
		}

		// Token: 0x06000379 RID: 889 RVA: 0x000133F4 File Offset: 0x000115F4
		internal static ResourceManager a()
		{
			if (JNSS.a == null)
			{
				ResourceManager resourceManager = new ResourceManager(typeof(ResourceFile));
				JNSS.a = resourceManager;
			}
			return JNSS.a;
		}

		// Token: 0x0600037A RID: 890 RVA: 0x00013423 File Offset: 0x00011623
		internal static CultureInfo a()
		{
			return JNSS.a;
		}

		// Token: 0x0600037B RID: 891 RVA: 0x0001342A File Offset: 0x0001162A
		internal static void a(CultureInfo A_0)
		{
			JNSS.a = A_0;
		}

		// Token: 0x0600037C RID: 892 RVA: 0x00013432 File Offset: 0x00011632
		internal static Bitmap a()
		{
			return (Bitmap)JNSS.a().GetObject(global::a.a("ᒵᓎᓏᓝᓁᒹ"), JNSS.a);
		}

		// Token: 0x0600037D RID: 893 RVA: 0x00013452 File Offset: 0x00011652
		internal static Bitmap b()
		{
			return (Bitmap)JNSS.a().GetObject(global::a.a("ᒻᓒᓐᓑᓝᓁᒹ"), JNSS.a);
		}

		// Token: 0x0400018A RID: 394
		private static ResourceManager a;

		// Token: 0x0400018B RID: 395
		private static CultureInfo a;
	}
}
