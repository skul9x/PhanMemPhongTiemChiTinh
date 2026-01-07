using System;
using System.Runtime.InteropServices;

namespace Microsoft.QualityTools.Testing.Fakes.UnitTestIsolation
{
	// Token: 0x02000105 RID: 261
	// (Invoke) Token: 0x0600039E RID: 926
	internal delegate bool NativeCanDetour([MarshalAs(UnmanagedType.LPStruct)] [In] Guid mvid, int methodDef);
}
