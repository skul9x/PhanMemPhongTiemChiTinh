using System;
using System.Drawing;
using System.Globalization;
using System.Resources;

namespace Janus.Windows
{
	// Token: 0x0200003B RID: 59
	internal class JNSAC
	{
		// Token: 0x06000CBF RID: 3263 RVA: 0x0004ACE6 File Offset: 0x00048EE6
		internal JNSAC()
		{
		}

		// Token: 0x06000CC0 RID: 3264 RVA: 0x0004ACF0 File Offset: 0x00048EF0
		internal static ResourceManager a()
		{
			if (JNSAC.a == null)
			{
				ResourceManager resourceManager = new ResourceManager(typeof(ResourceFile));
				JNSAC.a = resourceManager;
			}
			return JNSAC.a;
		}

		// Token: 0x06000CC1 RID: 3265 RVA: 0x0004AD1F File Offset: 0x00048F1F
		internal static CultureInfo a()
		{
			return JNSAC.a;
		}

		// Token: 0x06000CC2 RID: 3266 RVA: 0x0004AD26 File Offset: 0x00048F26
		internal static void a(CultureInfo A_0)
		{
			JNSAC.a = A_0;
		}

		// Token: 0x06000CC3 RID: 3267 RVA: 0x0004AD2E File Offset: 0x00048F2E
		internal static Bitmap a()
		{
			return (Bitmap)JNSAC.a().GetObject(global::a.a("ᒪᓌᓝᓒᓟᓎᒯᓒᓕᓎᓜ"), JNSAC.a);
		}

		// Token: 0x06000CC4 RID: 3268 RVA: 0x0004AD4E File Offset: 0x00048F4E
		internal static Bitmap b()
		{
			return (Bitmap)JNSAC.a().GetObject(global::a.a("ᒪᓛᓛᓘᓠᓜᒚ"), JNSAC.a);
		}

		// Token: 0x06000CC5 RID: 3269 RVA: 0x0004AD6E File Offset: 0x00048F6E
		internal static Bitmap c()
		{
			return (Bitmap)JNSAC.a().GetObject(global::a.a("ᒪᓛᓛᓘᓠᓜᒛ"), JNSAC.a);
		}

		// Token: 0x06000CC6 RID: 3270 RVA: 0x0004AD8E File Offset: 0x00048F8E
		internal static Bitmap d()
		{
			return (Bitmap)JNSAC.a().GetObject(global::a.a("ᒪᓛᓛᓘᓠᒽᒫᒵᓘᓠ"), JNSAC.a);
		}

		// Token: 0x06000CC7 RID: 3271 RVA: 0x0004ADAE File Offset: 0x00048FAE
		internal static Bitmap e()
		{
			return (Bitmap)JNSAC.a().GetObject(global::a.a("ᒬᓑᓎᓌᓔ"), JNSAC.a);
		}

		// Token: 0x06000CC8 RID: 3272 RVA: 0x0004ADCE File Offset: 0x00048FCE
		internal static Bitmap f()
		{
			return (Bitmap)JNSAC.a().GetObject(global::a.a("ᒬᓑᓎᓟᓛᓘᓗᒭᓘᓠᓗᓁᒹ"), JNSAC.a);
		}

		// Token: 0x06000CC9 RID: 3273 RVA: 0x0004ADEE File Offset: 0x00048FEE
		internal static Bitmap g()
		{
			return (Bitmap)JNSAC.a().GetObject(global::a.a("ᒬᓑᓎᓟᓛᓘᓗᒸᓞᓝᓕᓘᓘᓔ"), JNSAC.a);
		}

		// Token: 0x06000CCA RID: 3274 RVA: 0x0004AE0E File Offset: 0x0004900E
		internal static Bitmap h()
		{
			return (Bitmap)JNSAC.a().GetObject(global::a.a("ᒬᓑᓎᓟᓛᓘᓗᒻᓒᓐᓑᓝ"), JNSAC.a);
		}

		// Token: 0x06000CCB RID: 3275 RVA: 0x0004AE2E File Offset: 0x0004902E
		internal static Bitmap i()
		{
			return (Bitmap)JNSAC.a().GetObject(global::a.a("ᒬᓕᓘᓜᓎ"), JNSAC.a);
		}

		// Token: 0x06000CCC RID: 3276 RVA: 0x0004AE4E File Offset: 0x0004904E
		internal static Bitmap j()
		{
			return (Bitmap)JNSAC.a().GetObject(global::a.a("ᒬᓘᓙᓢ"), JNSAC.a);
		}

		// Token: 0x06000CCD RID: 3277 RVA: 0x0004AE6E File Offset: 0x0004906E
		internal static Bitmap k()
		{
			return (Bitmap)JNSAC.a().GetObject(global::a.a("ᒬᓞᓝ"), JNSAC.a);
		}

		// Token: 0x06000CCE RID: 3278 RVA: 0x0004AE8E File Offset: 0x0004908E
		internal static Bitmap l()
		{
			return (Bitmap)JNSAC.a().GetObject(global::a.a("ᒭᓘᓠᓗᒪᓛᓛᓘᓠ"), JNSAC.a);
		}

		// Token: 0x06000CCF RID: 3279 RVA: 0x0004AEAE File Offset: 0x000490AE
		internal static byte[] a()
		{
			return (byte[])JNSAC.a().GetObject(global::a.a("ᒭᓛᓊᓐᒹᓊᓐᓎ"), JNSAC.a);
		}

		// Token: 0x06000CD0 RID: 3280 RVA: 0x0004AECE File Offset: 0x000490CE
		internal static Bitmap m()
		{
			return (Bitmap)JNSAC.a().GetObject(global::a.a("ᒭᓛᓘᓙᒽᓊᓛᓐᓎᓝᒪᓕᓕ"), JNSAC.a);
		}

		// Token: 0x06000CD1 RID: 3281 RVA: 0x0004AEEE File Offset: 0x000490EE
		internal static Bitmap n()
		{
			return (Bitmap)JNSAC.a().GetObject(global::a.a("ᒭᓛᓘᓙᒽᓊᓛᓐᓎᓝᒫᓘᓝᓝᓘᓖ"), JNSAC.a);
		}

		// Token: 0x06000CD2 RID: 3282 RVA: 0x0004AF0E File Offset: 0x0004910E
		internal static Bitmap o()
		{
			return (Bitmap)JNSAC.a().GetObject(global::a.a("ᒭᓛᓘᓙᒽᓊᓛᓐᓎᓝᒵᓎᓏᓝ"), JNSAC.a);
		}

		// Token: 0x06000CD3 RID: 3283 RVA: 0x0004AF2E File Offset: 0x0004912E
		internal static Bitmap p()
		{
			return (Bitmap)JNSAC.a().GetObject(global::a.a("ᒭᓛᓘᓙᒽᓊᓛᓐᓎᓝᒻᓒᓐᓑᓝ"), JNSAC.a);
		}

		// Token: 0x06000CD4 RID: 3284 RVA: 0x0004AF4E File Offset: 0x0004914E
		internal static Bitmap q()
		{
			return (Bitmap)JNSAC.a().GetObject(global::a.a("ᒭᓛᓘᓙᒽᓊᓛᓐᓎᓝᒼᓝᓊᓝᓒᓌ"), JNSAC.a);
		}

		// Token: 0x06000CD5 RID: 3285 RVA: 0x0004AF6E File Offset: 0x0004916E
		internal static Bitmap r()
		{
			return (Bitmap)JNSAC.a().GetObject(global::a.a("ᒭᓛᓘᓙᒽᓊᓛᓐᓎᓝᒽᓘᓙ"), JNSAC.a);
		}

		// Token: 0x06000CD6 RID: 3286 RVA: 0x0004AF8E File Offset: 0x0004918E
		internal static Bitmap s()
		{
			return (Bitmap)JNSAC.a().GetObject(global::a.a("ᒲᓖᓊᓐᓎᒬᓕᓘᓜᓎ"), JNSAC.a);
		}

		// Token: 0x06000CD7 RID: 3287 RVA: 0x0004AFAE File Offset: 0x000491AE
		internal static Bitmap t()
		{
			return (Bitmap)JNSAC.a().GetObject(global::a.a("ᒲᓖᓊᓐᓎᒭᓘᓠᓗᒪᓛᓛᓘᓠ"), JNSAC.a);
		}

		// Token: 0x06000CD8 RID: 3288 RVA: 0x0004AFCE File Offset: 0x000491CE
		internal static Bitmap u()
		{
			return (Bitmap)JNSAC.a().GetObject(global::a.a("ᒲᓖᓊᓐᓎᒸᓏᓏᓒᓌᓎᒹᓒᓗ"), JNSAC.a);
		}

		// Token: 0x06000CD9 RID: 3289 RVA: 0x0004AFEE File Offset: 0x000491EE
		internal static Bitmap v()
		{
			return (Bitmap)JNSAC.a().GetObject(global::a.a("ᒲᓖᓊᓐᓎᒸᓏᓏᓒᓌᓎᒾᓗᓙᓒᓗ"), JNSAC.a);
		}

		// Token: 0x06000CDA RID: 3290 RVA: 0x0004B00E File Offset: 0x0004920E
		internal static Bitmap w()
		{
			return (Bitmap)JNSAC.a().GetObject(global::a.a("ᒲᓖᓊᓐᓎᒹᓒᓗ"), JNSAC.a);
		}

		// Token: 0x06000CDB RID: 3291 RVA: 0x0004B02E File Offset: 0x0004922E
		internal static Bitmap x()
		{
			return (Bitmap)JNSAC.a().GetObject(global::a.a("ᒲᓖᓊᓐᓎᒾᓗᓙᓒᓗ"), JNSAC.a);
		}

		// Token: 0x06000CDC RID: 3292 RVA: 0x0004B04E File Offset: 0x0004924E
		internal static Bitmap y()
		{
			return (Bitmap)JNSAC.a().GetObject(global::a.a("ᒶᓒᓗᓒᓖᓒᓣᓎ"), JNSAC.a);
		}

		// Token: 0x06000CDD RID: 3293 RVA: 0x0004B06E File Offset: 0x0004926E
		internal static byte[] b()
		{
			return (byte[])JNSAC.a().GetObject(global::a.a("ᒷᓘᒭᓛᓊᓐᒹᓊᓐᓎ"), JNSAC.a);
		}

		// Token: 0x06000CDE RID: 3294 RVA: 0x0004B08E File Offset: 0x0004928E
		internal static Bitmap z()
		{
			return (Bitmap)JNSAC.a().GetObject(global::a.a("ᒸᓞᓝᒹᓊᓗᓎᓕᒭᓘᓠᓗᒪᓛᓛᓘᓠ"), JNSAC.a);
		}

		// Token: 0x06000CDF RID: 3295 RVA: 0x0004B0AE File Offset: 0x000492AE
		internal static Bitmap A()
		{
			return (Bitmap)JNSAC.a().GetObject(global::a.a("ᒸᓞᓝᒹᓊᓗᓎᓕᒾᓙᒪᓛᓛᓘᓠ"), JNSAC.a);
		}

		// Token: 0x06000CE0 RID: 3296 RVA: 0x0004B0CE File Offset: 0x000492CE
		internal static Bitmap B()
		{
			return (Bitmap)JNSAC.a().GetObject(global::a.a("ᒹᓊᓜᓝᓎ"), JNSAC.a);
		}

		// Token: 0x06000CE1 RID: 3297 RVA: 0x0004B0EE File Offset: 0x000492EE
		internal static Bitmap C()
		{
			return (Bitmap)JNSAC.a().GetObject(global::a.a("ᒻᓎᓜᓝᓘᓛᓎ"), JNSAC.a);
		}

		// Token: 0x06000CE2 RID: 3298 RVA: 0x0004B10E File Offset: 0x0004930E
		internal static byte[] c()
		{
			return (byte[])JNSAC.a().GetObject(global::a.a("ᒽᓘᓘᓕᒫᓊᓛᒭᓛᓊᓐ"), JNSAC.a);
		}

		// Token: 0x06000CE3 RID: 3299 RVA: 0x0004B12E File Offset: 0x0004932E
		internal static byte[] d()
		{
			return (byte[])JNSAC.a().GetObject(global::a.a("ᒽᓘᓘᓕᒫᓊᓛᒲᓗᓟᓊᓕᓒᓍᒭᓛᓊᓐ"), JNSAC.a);
		}

		// Token: 0x06000CE4 RID: 3300 RVA: 0x0004B14E File Offset: 0x0004934E
		internal static byte[] e()
		{
			return (byte[])JNSAC.a().GetObject(global::a.a("ᒽᓘᓘᓕᒫᓊᓛᒶᓘᓟᓎ"), JNSAC.a);
		}

		// Token: 0x06000CE5 RID: 3301 RVA: 0x0004B16E File Offset: 0x0004936E
		internal static Bitmap D()
		{
			return (Bitmap)JNSAC.a().GetObject(global::a.a("ᒽᒽᒯᓘᓗᓝ"), JNSAC.a);
		}

		// Token: 0x06000CE6 RID: 3302 RVA: 0x0004B18E File Offset: 0x0004938E
		internal static Bitmap E()
		{
			return (Bitmap)JNSAC.a().GetObject(global::a.a("ᒾᓗᓍᓘ"), JNSAC.a);
		}

		// Token: 0x06000CE7 RID: 3303 RVA: 0x0004B1AE File Offset: 0x000493AE
		internal static Bitmap F()
		{
			return (Bitmap)JNSAC.a().GetObject(global::a.a("ᒾᓙᒪᓛᓛᓘᓠ"), JNSAC.a);
		}

		// Token: 0x06000CE8 RID: 3304 RVA: 0x0004B1D0 File Offset: 0x000493D0
		internal static Bitmap G()
		{
			object @object = JNSAC.a().GetObject(global::a.a("ᒽᓛᓞᓎᒽᓢᓙᓎᒛᒙᒙᒠ"), JNSAC.a);
			return (Bitmap)@object;
		}

		// Token: 0x040003D2 RID: 978
		private static ResourceManager a;

		// Token: 0x040003D3 RID: 979
		private static CultureInfo a;
	}
}
