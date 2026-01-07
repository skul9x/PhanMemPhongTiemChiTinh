using System;
using System.Drawing;
using System.Globalization;
using System.Resources;

namespace Janus.Windows.ExplorerBar
{
	// Token: 0x02000033 RID: 51
	internal class JNSM
	{
		// Token: 0x060004AC RID: 1196 RVA: 0x0001C32F File Offset: 0x0001A52F
		internal JNSM()
		{
		}

		// Token: 0x060004AD RID: 1197 RVA: 0x0001C338 File Offset: 0x0001A538
		internal static ResourceManager a()
		{
			if (JNSM.a == null)
			{
				ResourceManager resourceManager = new ResourceManager(typeof(ResourceFile));
				JNSM.a = resourceManager;
			}
			return JNSM.a;
		}

		// Token: 0x060004AE RID: 1198 RVA: 0x0001C367 File Offset: 0x0001A567
		internal static CultureInfo a()
		{
			return JNSM.a;
		}

		// Token: 0x060004AF RID: 1199 RVA: 0x0001C36E File Offset: 0x0001A56E
		internal static void a(CultureInfo A_0)
		{
			JNSM.a = A_0;
		}

		// Token: 0x060004B0 RID: 1200 RVA: 0x0001C376 File Offset: 0x0001A576
		internal static Bitmap a()
		{
			return (Bitmap)JNSM.a().GetObject(global::a.a("ᒬᓑᓎᓟᓛᓘᓗᒭᓘᓠᓗ"), JNSM.a);
		}

		// Token: 0x060004B1 RID: 1201 RVA: 0x0001C396 File Offset: 0x0001A596
		internal static Bitmap b()
		{
			return (Bitmap)JNSM.a().GetObject(global::a.a("ᒬᓑᓎᓟᓛᓘᓗᒾᓙ"), JNSM.a);
		}

		// Token: 0x060004B2 RID: 1202 RVA: 0x0001C3B6 File Offset: 0x0001A5B6
		internal static Bitmap c()
		{
			return (Bitmap)JNSM.a().GetObject(global::a.a("ᒬᓕᓘᓜᓎ"), JNSM.a);
		}

		// Token: 0x060004B3 RID: 1203 RVA: 0x0001C3D6 File Offset: 0x0001A5D6
		internal static Bitmap d()
		{
			return (Bitmap)JNSM.a().GetObject(global::a.a("ᒰᓕᓢᓙᓑᒬᓘᓕᓕᓊᓙᓜᓎᓍ"), JNSM.a);
		}

		// Token: 0x060004B4 RID: 1204 RVA: 0x0001C3F6 File Offset: 0x0001A5F6
		internal static Bitmap e()
		{
			return (Bitmap)JNSM.a().GetObject(global::a.a("ᒰᓕᓢᓙᓑᒮᓡᓙᓊᓗᓍᓎᓍ"), JNSM.a);
		}

		// Token: 0x04000249 RID: 585
		private static ResourceManager a;

		// Token: 0x0400024A RID: 586
		private static CultureInfo a;
	}
}
