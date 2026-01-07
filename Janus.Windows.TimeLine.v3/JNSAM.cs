using System;
using System.Drawing;
using System.Globalization;
using System.Resources;

namespace Janus.Windows.TimeLine
{
	// Token: 0x02000026 RID: 38
	internal class JNSAM
	{
		// Token: 0x0600057D RID: 1405 RVA: 0x00026326 File Offset: 0x00024526
		internal JNSAM()
		{
		}

		// Token: 0x0600057E RID: 1406 RVA: 0x00026330 File Offset: 0x00024530
		internal static ResourceManager a()
		{
			if (object.ReferenceEquals(JNSAM.a, null))
			{
				ResourceManager resourceManager = new ResourceManager(typeof(ResourceFile));
				JNSAM.a = resourceManager;
			}
			return JNSAM.a;
		}

		// Token: 0x0600057F RID: 1407 RVA: 0x00026365 File Offset: 0x00024565
		internal static CultureInfo a()
		{
			return JNSAM.a;
		}

		// Token: 0x06000580 RID: 1408 RVA: 0x0002636C File Offset: 0x0002456C
		internal static void a(CultureInfo A_0)
		{
			JNSAM.a = A_0;
		}

		// Token: 0x06000581 RID: 1409 RVA: 0x00026374 File Offset: 0x00024574
		internal static Bitmap a()
		{
			object @object = JNSAM.a().GetObject(global::a.a("ᓌᓘᓕᓕᓊᓙᓜᓎᓍ"), JNSAM.a);
			return (Bitmap)@object;
		}

		// Token: 0x06000582 RID: 1410 RVA: 0x000263A4 File Offset: 0x000245A4
		internal static Bitmap b()
		{
			object @object = JNSAM.a().GetObject(global::a.a("ᓎᓡᓙᓊᓗᓍᓎᓍ"), JNSAM.a);
			return (Bitmap)@object;
		}

		// Token: 0x06000583 RID: 1411 RVA: 0x000263D4 File Offset: 0x000245D4
		internal static Bitmap c()
		{
			object @object = JNSAM.a().GetObject(global::a.a("ᒵᓎᓏᓝᓁᒹ"), JNSAM.a);
			return (Bitmap)@object;
		}

		// Token: 0x06000584 RID: 1412 RVA: 0x00026404 File Offset: 0x00024604
		internal static Bitmap d()
		{
			object @object = JNSAM.a().GetObject(global::a.a("ᒻᓒᓐᓑᓝᓁᒹ"), JNSAM.a);
			return (Bitmap)@object;
		}

		// Token: 0x04000249 RID: 585
		private static ResourceManager a;

		// Token: 0x0400024A RID: 586
		private static CultureInfo a;
	}
}
