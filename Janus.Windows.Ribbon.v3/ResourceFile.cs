using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace Janus.Windows.Ribbon
{
	// Token: 0x0200008F RID: 143
	[DebuggerNonUserCode]
	[CompilerGenerated]
	[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "2.0.0.0")]
	internal class ResourceFile
	{
		// Token: 0x06000C7E RID: 3198 RVA: 0x0005211A File Offset: 0x0005031A
		internal ResourceFile()
		{
		}

		// Token: 0x06000C7F RID: 3199 RVA: 0x00052124 File Offset: 0x00050324
		internal static ResourceManager a()
		{
			if (object.ReferenceEquals(ResourceFile.a, null))
			{
				ResourceManager resourceManager = new ResourceManager(global::a.a("ᒳᓊᓗᓞᓜᒗᓀᓒᓗᓍᓘᓠᓜᒗᒻᓒᓋᓋᓘᓗᒗᒻᓎᓜᓘᓞᓛᓌᓎᒯᓒᓕᓎ"), typeof(ResourceFile).Assembly);
				ResourceFile.a = resourceManager;
			}
			return ResourceFile.a;
		}

		// Token: 0x06000C80 RID: 3200 RVA: 0x00052168 File Offset: 0x00050368
		internal static CultureInfo a()
		{
			return ResourceFile.a;
		}

		// Token: 0x06000C81 RID: 3201 RVA: 0x0005216F File Offset: 0x0005036F
		internal static void a(CultureInfo A_0)
		{
			ResourceFile.a = A_0;
		}

		// Token: 0x06000C82 RID: 3202 RVA: 0x00052178 File Offset: 0x00050378
		internal static Bitmap a()
		{
			object @object = ResourceFile.a().GetObject(global::a.a("ᒬᓑᓎᓌᓔ"), ResourceFile.a);
			return (Bitmap)@object;
		}

		// Token: 0x06000C83 RID: 3203 RVA: 0x000521A8 File Offset: 0x000503A8
		internal static Bitmap b()
		{
			object @object = ResourceFile.a().GetObject(global::a.a("ᓐᓛᓘᓞᓙᓐᓕᓢᓙᓑ"), ResourceFile.a);
			return (Bitmap)@object;
		}

		// Token: 0x06000C84 RID: 3204 RVA: 0x000521D8 File Offset: 0x000503D8
		internal static Bitmap c()
		{
			object @object = ResourceFile.a().GetObject(global::a.a("ᓑᓎᓕᓙ"), ResourceFile.a);
			return (Bitmap)@object;
		}

		// Token: 0x0400065E RID: 1630
		private static ResourceManager a;

		// Token: 0x0400065F RID: 1631
		private static CultureInfo a;
	}
}
