using System;

namespace System.Runtime.InteropServices
{
	/// <summary>Indicates how an assembly should be produced.</summary>
	// Token: 0x0200093E RID: 2366
	[Flags]
	[ComVisible(true)]
	[Serializable]
	public enum TypeLibImporterFlags
	{
		/// <summary>No special settings. This is the default.</summary>
		// Token: 0x04002AE2 RID: 10978
		None = 0,
		/// <summary>Generates a primary interop assembly. For more information, see <see cref="T:System.Runtime.InteropServices.PrimaryInteropAssemblyAttribute" />. A keyfile must be specified.</summary>
		// Token: 0x04002AE3 RID: 10979
		PrimaryInteropAssembly = 1,
		/// <summary>Imports all interfaces as interfaces that suppress the common language runtime's stack crawl for <see cref="F:System.Security.Permissions.SecurityPermissionFlag.UnmanagedCode" /> permission. Be sure you understand the responsibilities associated with suppressing this security check. </summary>
		// Token: 0x04002AE4 RID: 10980
		UnsafeInterfaces = 2,
		/// <summary>Imports all SAFEARRAYs as <see cref="T:System.Array" /> instead of typed, single-dimensional, zero-based managed arrays. This option is useful when dealing with multi-dimensional, non-zero-based SAFEARRAYs, which otherwise cannot be accessed unless you edit the resulting assembly by using the ILDASM and ILASM tools.</summary>
		// Token: 0x04002AE5 RID: 10981
		SafeArrayAsSystemArray = 4,
		/// <summary>Transforms [out, retval] parameters of methods on dispatch-only interfaces (dispinterfaces) into return values.</summary>
		// Token: 0x04002AE6 RID: 10982
		TransformDispRetVals = 8,
		/// <summary>Not used.</summary>
		// Token: 0x04002AE7 RID: 10983
		PreventClassMembers = 16,
		/// <summary>Uses serializable classes.</summary>
		// Token: 0x04002AE8 RID: 10984
		SerializableValueClasses = 32,
		/// <summary>Imports a type library for the x86 platform.</summary>
		// Token: 0x04002AE9 RID: 10985
		ImportAsX86 = 256,
		/// <summary>Imports a type library for the x86 64-bit platform.</summary>
		// Token: 0x04002AEA RID: 10986
		ImportAsX64 = 512,
		/// <summary>Imports a type library for the Itanium platform.</summary>
		// Token: 0x04002AEB RID: 10987
		ImportAsItanium = 1024,
		/// <summary>Imports a type library for any platform.</summary>
		// Token: 0x04002AEC RID: 10988
		ImportAsAgnostic = 2048,
		/// <summary>Uses reflection-only loading.</summary>
		// Token: 0x04002AED RID: 10989
		ReflectionOnlyLoading = 4096,
		/// <summary>Prevents inclusion of a version resource in the interop assembly. For more information, see <see cref="M:System.Reflection.Emit.AssemblyBuilder.DefineVersionInfoResource" />.</summary>
		// Token: 0x04002AEE RID: 10990
		NoDefineVersionResource = 8192,
		// Token: 0x04002AEF RID: 10991
		ImportAsArm = 16384
	}
}
