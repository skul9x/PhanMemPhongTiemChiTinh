using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace Janus.Windows.ExplorerBar
{
	// Token: 0x0200005C RID: 92
	[DebuggerNonUserCode]
	[CompilerGenerated]
	[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "2.0.0.0")]
	internal class ResourceFile
	{
		// Token: 0x06000586 RID: 1414 RVA: 0x00023191 File Offset: 0x00021391
		internal ResourceFile()
		{
		}

		// Token: 0x06000587 RID: 1415 RVA: 0x0002319C File Offset: 0x0002139C
		internal static ResourceManager a()
		{
			if (object.ReferenceEquals(ResourceFile.a, null))
			{
				ResourceManager resourceManager = new ResourceManager(global::a.a("ᒳᓊᓗᓞᓜᒗᓀᓒᓗᓍᓘᓠᓜᒗᒮᓡᓙᓕᓘᓛᓎᓛᒫᓊᓛᒗᒻᓎᓜᓘᓞᓛᓌᓎᒯᓒᓕᓎ"), typeof(ResourceFile).Assembly);
				ResourceFile.a = resourceManager;
			}
			return ResourceFile.a;
		}

		// Token: 0x06000588 RID: 1416 RVA: 0x000231E0 File Offset: 0x000213E0
		internal static CultureInfo a()
		{
			return ResourceFile.a;
		}

		// Token: 0x06000589 RID: 1417 RVA: 0x000231E7 File Offset: 0x000213E7
		internal static void a(CultureInfo A_0)
		{
			ResourceFile.a = A_0;
		}

		// Token: 0x0600058A RID: 1418 RVA: 0x000231F0 File Offset: 0x000213F0
		internal static Bitmap a()
		{
			object @object = ResourceFile.a().GetObject(global::a.a("ᒬᓑᓎᓟᓛᓘᓗᒭᓘᓠᓗ"), ResourceFile.a);
			return (Bitmap)@object;
		}

		// Token: 0x0600058B RID: 1419 RVA: 0x00023220 File Offset: 0x00021420
		internal static Bitmap b()
		{
			object @object = ResourceFile.a().GetObject(global::a.a("ᒬᓑᓎᓟᓛᓘᓗᒾᓙ"), ResourceFile.a);
			return (Bitmap)@object;
		}

		// Token: 0x0600058C RID: 1420 RVA: 0x00023250 File Offset: 0x00021450
		internal static Bitmap c()
		{
			object @object = ResourceFile.a().GetObject(global::a.a("ᒬᓕᓘᓜᓎ"), ResourceFile.a);
			return (Bitmap)@object;
		}

		// Token: 0x0600058D RID: 1421 RVA: 0x00023280 File Offset: 0x00021480
		internal static Bitmap d()
		{
			object @object = ResourceFile.a().GetObject(global::a.a("ᒰᓕᓢᓙᓑᒬᓘᓕᓕᓊᓙᓜᓎᓍ"), ResourceFile.a);
			return (Bitmap)@object;
		}

		// Token: 0x0600058E RID: 1422 RVA: 0x000232B0 File Offset: 0x000214B0
		internal static Bitmap e()
		{
			object @object = ResourceFile.a().GetObject(global::a.a("ᒰᓕᓢᓙᓑᒮᓡᓙᓊᓗᓍᓎᓍ"), ResourceFile.a);
			return (Bitmap)@object;
		}

		// Token: 0x040002E4 RID: 740
		private static ResourceManager a;

		// Token: 0x040002E5 RID: 741
		private static CultureInfo a;
	}
}
