using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace Janus.Windows.TimeLine
{
	// Token: 0x020000C8 RID: 200
	[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "2.0.0.0")]
	[CompilerGenerated]
	[DebuggerNonUserCode]
	internal class ResourceFile
	{
		// Token: 0x06000C30 RID: 3120 RVA: 0x0004930B File Offset: 0x0004750B
		internal ResourceFile()
		{
		}

		// Token: 0x06000C31 RID: 3121 RVA: 0x00049314 File Offset: 0x00047514
		internal static ResourceManager a()
		{
			if (object.ReferenceEquals(ResourceFile.a, null))
			{
				ResourceManager resourceManager = new ResourceManager(global::a.a("ᒳᓊᓗᓞᓜᒗᓀᓒᓗᓍᓘᓠᓜᒗᒽᓒᓖᓎᒵᓒᓗᓎᒗᒻᓎᓜᓘᓞᓛᓌᓎᒯᓒᓕᓎ"), typeof(ResourceFile).Assembly);
				ResourceFile.a = resourceManager;
			}
			return ResourceFile.a;
		}

		// Token: 0x06000C32 RID: 3122 RVA: 0x00049358 File Offset: 0x00047558
		internal static CultureInfo a()
		{
			return ResourceFile.a;
		}

		// Token: 0x06000C33 RID: 3123 RVA: 0x0004935F File Offset: 0x0004755F
		internal static void a(CultureInfo A_0)
		{
			ResourceFile.a = A_0;
		}

		// Token: 0x06000C34 RID: 3124 RVA: 0x00049368 File Offset: 0x00047568
		internal static Bitmap a()
		{
			object @object = ResourceFile.a().GetObject(global::a.a("ᓌᓘᓕᓕᓊᓙᓜᓎᓍ"), ResourceFile.a);
			return (Bitmap)@object;
		}

		// Token: 0x06000C35 RID: 3125 RVA: 0x00049398 File Offset: 0x00047598
		internal static Bitmap b()
		{
			object @object = ResourceFile.a().GetObject(global::a.a("ᓎᓡᓙᓊᓗᓍᓎᓍ"), ResourceFile.a);
			return (Bitmap)@object;
		}

		// Token: 0x06000C36 RID: 3126 RVA: 0x000493C8 File Offset: 0x000475C8
		internal static Bitmap c()
		{
			object @object = ResourceFile.a().GetObject(global::a.a("ᒵᓎᓏᓝᓁᒹ"), ResourceFile.a);
			return (Bitmap)@object;
		}

		// Token: 0x06000C37 RID: 3127 RVA: 0x000493F8 File Offset: 0x000475F8
		internal static Bitmap d()
		{
			object @object = ResourceFile.a().GetObject(global::a.a("ᒻᓒᓐᓑᓝᓁᒹ"), ResourceFile.a);
			return (Bitmap)@object;
		}

		// Token: 0x040005BF RID: 1471
		private static ResourceManager a;

		// Token: 0x040005C0 RID: 1472
		private static CultureInfo a;
	}
}
