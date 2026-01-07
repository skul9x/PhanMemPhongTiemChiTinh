using System;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;

// Token: 0x02000001 RID: 1
internal class <Module>
{
	// Token: 0x06000001 RID: 1 RVA: 0x00030048 File Offset: 0x0002DA48
	static <Module>()
	{
		<Module>.\u202A\u200D\u206F\u200F\u202A\u206D\u202E\u200F\u206E\u206E\u200B\u202B\u202E\u206D\u206D\u202B\u200D\u202A\u200E\u202E\u206E\u202C\u200F\u202D\u206F\u200B\u200F\u202D\u206F\u202D\u202C\u206E\u200B\u206A\u202A\u206C\u202D\u206E\u202A\u200D\u202E();
		<Module>.\u206B\u202B\u202B\u206E\u200B\u202E\u202C\u200B\u200D\u206B\u206C\u206F\u206E\u202B\u202B\u202A\u202B\u200F\u200C\u206F\u200C\u202E\u202D\u202A\u202B\u200D\u202D\u206F\u200B\u200D\u202E\u200F\u200D\u202B\u206D\u200E\u206E\u202E\u200B\u206E\u202E();
		<Module>.\u206B\u206C\u202A\u202A\u202D\u206A\u206A\u206C\u202B\u206E\u202B\u206B\u200C\u200E\u202B\u202B\u206B\u202B\u202E\u202B\u202C\u206B\u206E\u202B\u202B\u200B\u202A\u202B\u206C\u202C\u206B\u206E\u206F\u200E\u202E\u206E\u200F\u200F\u206F\u200C\u202E();
		<Module>.\u202C\u206A\u200D\u202E\u200F\u202B\u200B\u200C\u202A\u206D\u200E\u202A\u200B\u206D\u200F\u206E\u206B\u206A\u200B\u202A\u206C\u202B\u206D\u200D\u200C\u206D\u202C\u202D\u206B\u202D\u206B\u206C\u200B\u206D\u206A\u202C\u206A\u206F\u202E\u206B\u202E();
	}

	// Token: 0x06000002 RID: 2 RVA: 0x00003580 File Offset: 0x00001980
	private static void \u202C\u206A\u200D\u202E\u200F\u202B\u200B\u200C\u202A\u206D\u200E\u202A\u200B\u206D\u200F\u206E\u206B\u206A\u200B\u202A\u206C\u202B\u206D\u200D\u200C\u206D\u202C\u202D\u206B\u202D\u206B\u206C\u200B\u206D\u206A\u202C\u206A\u206F\u202E\u206B\u202E()
	{
	}

	// Token: 0x06000003 RID: 3 RVA: 0x000036C8 File Offset: 0x00001AC8
	private static void \u200E\u200C\u206F\u206E\u200F\u206D\u200E\u202B\u206B\u202A\u200B\u200E\u200F\u206F\u206A\u202D\u202D\u206E\u206A\u200B\u202B\u206E\u206E\u206C\u206A\u206F\u206D\u200E\u200F\u206B\u200F\u200E\u206A\u206C\u200B\u206A\u206A\u206F\u202B\u202D\u202E(object)
	{
		/*
An exception occurred when decompiling this method (06000003)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Void <Module>::‎‌⁯⁮‏⁭‎‫⁫‪​‎‏⁯⁪‭‭⁮⁪​‫⁮⁮⁬⁪⁯⁭‎‏⁫‏‎⁪⁬​⁪⁪⁯‫‭‮(System.Object)

 ---> System.ArgumentOutOfRangeException: Non-negative number required. (Parameter 'length')
   at System.Array.Copy(Array sourceArray, Int32 sourceIndex, Array destinationArray, Int32 destinationIndex, Int32 length, Boolean reliable)
   at System.Array.Copy(Array sourceArray, Array destinationArray, Int32 length)
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.StackSlot.ModifyStack(StackSlot[] stack, Int32 popCount, Int32 pushCount, ByteCode pushDefinition) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 48
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.StackAnalysis(MethodDef methodDef) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 387
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.Build(MethodDef methodDef, Boolean optimize, DecompilerContext context) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 271
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 112
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
	}

	// Token: 0x06000004 RID: 4
	[DllImport("kernel32.dll", EntryPoint = "VirtualProtect")]
	internal unsafe static extern bool \u206F\u202C\u200D\u200E\u200D\u202D\u202E\u200D\u200B\u202B\u200B\u200E\u206C\u206A\u202C\u200D\u202C\u200D\u202D\u206C\u206D\u202B\u206C\u206A\u202A\u200E\u202A\u200B\u206A\u202C\u202E\u206D\u202B\u206E\u200B\u206C\u200C\u200B\u202E\u202A\u202E(byte*, int, uint, ref uint);

	// Token: 0x06000005 RID: 5 RVA: 0x00003840 File Offset: 0x00001C40
	internal static void \u206B\u206C\u202A\u202A\u202D\u206A\u206A\u206C\u202B\u206E\u202B\u206B\u200C\u200E\u202B\u202B\u206B\u202B\u202E\u202B\u202C\u206B\u206E\u202B\u202B\u200B\u202A\u202B\u206C\u202C\u206B\u206E\u206F\u200E\u202E\u206E\u200F\u200F\u206F\u200C\u202E()
	{
	}

	// Token: 0x06000006 RID: 6 RVA: 0x00004D04 File Offset: 0x00003104
	internal static byte[] \u202E\u206A\u200D\u200F\u206B\u202E\u206E\u202A\u202B\u202D\u206F\u206F\u206C\u202D\u202E\u200B\u200E\u206B\u206E\u206F\u202B\u200F\u202E\u200E\u200C\u200C\u200C\u206C\u202D\u202D\u202E\u202A\u202A\u200C\u200B\u200F\u206B\u202A\u202A\u206F\u202E(byte[])
	{
	}

	// Token: 0x06000007 RID: 7 RVA: 0x00004E44 File Offset: 0x00003244
	internal static void \u206B\u202B\u202B\u206E\u200B\u202E\u202C\u200B\u200D\u206B\u206C\u206F\u206E\u202B\u202B\u202A\u202B\u200F\u200C\u206F\u200C\u202E\u202D\u202A\u202B\u200D\u202D\u206F\u200B\u200D\u202E\u200F\u200D\u202B\u206D\u200E\u206E\u202E\u200B\u206E\u202E()
	{
	}

	// Token: 0x06000008 RID: 8 RVA: 0x00005370 File Offset: 0x00003770
	internal static - \u200B\u200B\u206F\u206A\u202A\u202D\u200F\u200D\u200E\u202E\u200B\u200E\u206B\u202A\u200D\u206B\u202B\u202E\u206B\u202E\u200C\u202D\u206C\u202E\u206F\u202D\u202D\u200E\u206D\u206F\u206E\u202E\u206F\u202E\u202B\u206C\u200E\u202C\u202D\u206A\u202E<->(uint)
	{
	}

	// Token: 0x06000009 RID: 9 RVA: 0x00005644 File Offset: 0x00003A44
	internal static - \u202D\u200E\u202B\u206B\u200D\u202B\u200E\u202E\u206F\u202C\u202E\u202C\u202C\u200E\u200C\u200E\u202A\u202D\u200D\u206B\u202D\u202E\u200B\u202D\u200C\u206B\u202E\u202C\u206D\u202B\u202C\u200F\u200E\u206B\u202A\u206C\u206D\u202B\u206B\u206D\u202E<->(uint)
	{
	}

	// Token: 0x0600000A RID: 10 RVA: 0x0000591C File Offset: 0x00003D1C
	internal static - \u206C\u202A\u206C\u206B\u202E\u206B\u200F\u206B\u200C\u200C\u202C\u200C\u206F\u202B\u200D\u206C\u202D\u200C\u206C\u202E\u206F\u202E\u202D\u200B\u206A\u206E\u206A\u206F\u206E\u206C\u200D\u206C\u202D\u200E\u202C\u200C\u200F\u202A\u206F\u206A\u202E<->(uint)
	{
		/*
An exception occurred when decompiling this method (0600000A)

ICSharpCode.Decompiler.DecompilerException: Error decompiling - <Module>::⁬‪⁬⁫‮⁫‏⁫‌‌‬‌⁯‫‍⁬‭‌⁬‮⁯‮‭​⁪⁮⁪⁯⁮⁬‍⁬‭‎‬‌‏‪⁯⁪‮<->(System.UInt32)

 ---> System.OverflowException: Arithmetic operation resulted in an overflow.
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.StackSlot.ModifyStack(StackSlot[] stack, Int32 popCount, Int32 pushCount, ByteCode pushDefinition) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 47
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.StackAnalysis(MethodDef methodDef) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 387
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.Build(MethodDef methodDef, Boolean optimize, DecompilerContext context) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 271
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 112
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
	}

	// Token: 0x0600000B RID: 11 RVA: 0x00005B98 File Offset: 0x00003F98
	internal static - \u206A\u206A\u202B\u202B\u206C\u206A\u200D\u206C\u206C\u202C\u200E\u202C\u200B\u200D\u202A\u202C\u206B\u206F\u200B\u200E\u200F\u202E\u206C\u206D\u202C\u202E\u200D\u202E\u206A\u206D\u200F\u206C\u200D\u206A\u200B\u202E\u200B\u202D\u200E\u200F\u202E<->(uint)
	{
		/*
An exception occurred when decompiling this method (0600000B)

ICSharpCode.Decompiler.DecompilerException: Error decompiling - <Module>::⁪⁪‫‫⁬⁪‍⁬⁬‬‎‬​‍‪‬⁫⁯​‎‏‮⁬⁭‬‮‍‮⁪⁭‏⁬‍⁪​‮​‭‎‏‮<->(System.UInt32)

 ---> System.OverflowException: Arithmetic operation resulted in an overflow.
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.StackSlot.ModifyStack(StackSlot[] stack, Int32 popCount, Int32 pushCount, ByteCode pushDefinition) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 47
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.StackAnalysis(MethodDef methodDef) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 387
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.Build(MethodDef methodDef, Boolean optimize, DecompilerContext context) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 271
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 112
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
	}

	// Token: 0x0600000C RID: 12 RVA: 0x00005E6C File Offset: 0x0000426C
	internal static - \u202C\u206C\u200C\u206B\u206B\u206D\u202B\u206E\u200F\u206D\u200F\u202A\u200D\u202A\u202C\u200C\u202C\u200C\u202D\u202B\u200B\u202D\u202E\u206A\u206B\u206A\u202B\u206F\u202E\u206E\u206A\u202C\u202A\u200B\u206D\u200C\u202C\u202C\u206E\u202C\u202E<->(uint)
	{
	}

	// Token: 0x0600000D RID: 13
	[DllImport("kernel32.dll", EntryPoint = "VirtualProtect")]
	internal static extern bool \u202E\u200B\u202C\u200C\u206F\u206C\u202E\u206C\u200E\u200D\u206E\u200F\u200D\u202D\u202C\u202A\u202B\u202A\u202B\u206F\u202B\u200E\u200C\u202B\u202D\u206C\u200C\u200C\u202C\u200F\u200B\u200E\u200E\u200B\u202A\u200D\u202E\u200B\u206A\u206E\u202E(IntPtr, uint, uint, ref uint);

	// Token: 0x0600000E RID: 14 RVA: 0x0003006C File Offset: 0x0002DA6C
	internal unsafe static void \u202A\u200D\u206F\u200F\u202A\u206D\u202E\u200F\u206E\u206E\u200B\u202B\u202E\u206D\u206D\u202B\u200D\u202A\u200E\u202E\u206E\u202C\u200F\u202D\u206F\u200B\u200F\u202D\u206F\u202D\u202C\u206E\u200B\u206A\u202A\u206C\u202D\u206E\u202A\u200D\u202E()
	{
		Module module = typeof(<Module>).Module;
		for (;;)
		{
			IL_10:
			uint num = 3206164347U;
			for (;;)
			{
				uint num2;
				bool flag;
				byte* ptr5;
				uint num17;
				uint num18;
				bool flag2;
				switch ((num2 = (num ^ 2772887927U)) % 61U)
				{
				case 0U:
				{
					uint[] array;
					int num3;
					uint num4;
					array[num3] = num4;
					num = 2209529496U;
					continue;
				}
				case 1U:
				{
					uint num4;
					uint num6;
					uint* ptr;
					uint num7;
					uint num8;
					uint num5 = (num6 ^ *(ptr++)) + num7 + num8 * num4;
					num = 2177676700U;
					continue;
				}
				case 2U:
				{
					int num3 = 0;
					num = (num2 * 2449297805U ^ 3153966103U);
					continue;
				}
				case 3U:
				{
					string fullyQualifiedName;
					if (fullyQualifiedName.Length > 0)
					{
						num = (num2 * 538060785U ^ 2942670992U);
						continue;
					}
					flag = false;
					goto IL_798;
				}
				case 4U:
				{
					uint num9;
					num = (((num9 != 64U) ? 1437258697U : 267720662U) ^ num2 * 3723333674U);
					continue;
				}
				case 5U:
				{
					uint[] array2 = new uint[16];
					num = (num2 * 3247456969U ^ 118489022U);
					continue;
				}
				case 6U:
				{
					uint* ptr2;
					uint num10 = ptr2[2] >> 2;
					uint num11 = 0U;
					num = (num2 * 2492300061U ^ 60579718U);
					continue;
				}
				case 7U:
				{
					byte* ptr3;
					ushort num12 = *(ushort*)(ptr3 + 6);
					num = (num2 * 2585133171U ^ 519450284U);
					continue;
				}
				case 8U:
				{
					uint num13;
					num13 += 1U;
					uint num14;
					num14 += 1U;
					num = (num2 * 691089416U ^ 1299189513U);
					continue;
				}
				case 9U:
				{
					uint[] array;
					uint[] array2;
					array[2] = array[2] + array2[2];
					array[3] = (array[3] ^ array2[3]);
					num = (num2 * 834379416U ^ 3951161007U);
					continue;
				}
				case 10U:
				{
					uint* ptr2;
					ptr2 += 8;
					num = 3461904159U;
					continue;
				}
				case 11U:
				{
					byte* ptr3;
					ushort num15 = *(ushort*)(ptr3 + 20);
					num = (num2 * 2285663235U ^ 126197273U);
					continue;
				}
				case 12U:
					num = (num2 * 1226374702U ^ 1328347711U);
					continue;
				case 13U:
					num = (num2 * 3172882704U ^ 3055530043U);
					continue;
				case 14U:
				{
					uint[] array;
					uint[] array2;
					array[15] = (array[15] ^ array2[15]);
					uint num9 = 64U;
					num = (num2 * 1284391316U ^ 2031761814U);
					continue;
				}
				case 15U:
				{
					ushort num12;
					int num16;
					num = ((num16 >= (int)num12) ? 2847278411U : 3573386299U);
					continue;
				}
				case 16U:
				{
					uint[] array;
					uint[] array2;
					array[5] = array[5] + array2[5];
					num = (num2 * 4000459411U ^ 2795785392U);
					continue;
				}
				case 17U:
				{
					uint[] array;
					uint num13;
					uint* ptr4;
					array[(int)((UIntPtr)(num13 & 15U))] = (array[(int)((UIntPtr)(num13 & 15U))] ^ *(ptr4++)) + 1035675673U;
					num = (num2 * 2628105720U ^ 3534973213U);
					continue;
				}
				case 18U:
				{
					uint[] array;
					uint[] array2;
					array[12] = (array[12] ^ array2[12]);
					num = (num2 * 2393424267U ^ 1356131057U);
					continue;
				}
				case 19U:
				{
					byte* ptr3 = ptr5 + *(uint*)(ptr5 + 60);
					num = (num2 * 2739828991U ^ 1132925465U);
					continue;
				}
				case 20U:
					num = (num2 * 3971215582U ^ 4037623191U);
					continue;
				case 21U:
				{
					uint num14;
					num = ((num14 < num17) ? 2591337797U : 2896579859U);
					continue;
				}
				case 22U:
				{
					int num3;
					num3++;
					num = (num2 * 2961811372U ^ 1891996800U);
					continue;
				}
				case 23U:
				{
					uint num7 = 1311439606U;
					uint num8 = 683121075U;
					uint num4 = 3555509714U;
					int num16 = 0;
					num = (num2 * 2064025625U ^ 110555800U);
					continue;
				}
				case 24U:
				{
					byte* ptr3;
					ushort num15;
					uint* ptr2 = (uint*)(ptr3 + 24 + num15);
					uint num6 = 1140674261U;
					num = (num2 * 2008731259U ^ 2715404814U);
					continue;
				}
				case 25U:
				{
					uint[] array;
					uint[] array2;
					array[1] = array[1] * array2[1];
					num = (num2 * 3454263020U ^ 2536099586U);
					continue;
				}
				case 26U:
				{
					uint[] array;
					uint[] array2;
					array[9] = (array[9] ^ array2[9]);
					array[10] = array[10] * array2[10];
					num = (num2 * 2262121113U ^ 3326122708U);
					continue;
				}
				case 27U:
				{
					uint num14 = 0U;
					num = (num2 * 3790938412U ^ 3114680378U);
					continue;
				}
				case 28U:
				{
					uint num8;
					uint num7 = num8;
					uint num4;
					num7 = num4;
					uint num5;
					num4 = num5;
					num = (num2 * 798113386U ^ 2193125248U);
					continue;
				}
				case 29U:
				{
					uint num10;
					uint num11;
					num = ((num11 >= num10) ? 3088346480U : 2323478797U);
					continue;
				}
				case 30U:
				{
					int num3;
					uint num7;
					uint[] array2;
					array2[num3] = num7;
					uint num6 = num7 >> 5 | num7 << 27;
					uint num8;
					num7 = (num8 >> 3 | num8 << 29);
					num = (num2 * 3965825540U ^ 3054477719U);
					continue;
				}
				case 31U:
				{
					string fullyQualifiedName;
					flag = (fullyQualifiedName[0] == '<');
					goto IL_798;
				}
				case 32U:
				{
					uint num7;
					uint num6 = num7;
					num = (num2 * 4280068283U ^ 1406964787U);
					continue;
				}
				case 33U:
				{
					uint* ptr2;
					num18 = *ptr2;
					goto IL_1E8;
				}
				case 34U:
				{
					uint num11;
					num11 += 1U;
					num = (num2 * 358096267U ^ 406353932U);
					continue;
				}
				case 35U:
				{
					uint num4;
					uint num8 = num4 >> 7 | num4 << 25;
					uint num6;
					num4 = (num6 >> 11 | num6 << 21);
					num = (num2 * 1941782032U ^ 3015393767U);
					continue;
				}
				case 36U:
				{
					uint[] array;
					uint[] array2;
					array[14] = array[14] + array2[14];
					num = (num2 * 1618482265U ^ 3197628243U);
					continue;
				}
				case 37U:
				{
					uint* ptr2;
					uint num19 = *(ptr2++) * *(ptr2++);
					num = ((num19 != 2871736027U) ? 3101297970U : 2268877697U);
					continue;
				}
				case 38U:
				{
					uint[] array;
					uint[] array2;
					array[13] = array[13] * array2[13];
					num = (num2 * 2802951324U ^ 194809299U);
					continue;
				}
				case 40U:
				{
					int num3;
					num = ((num3 >= 16) ? 3652268457U : 2180089380U);
					continue;
				}
				case 41U:
				{
					uint[] array;
					uint[] array2;
					array[4] = array[4] * array2[4];
					num = (num2 * 1658599510U ^ 242514409U);
					continue;
				}
				case 42U:
				{
					int num16;
					num16++;
					num = (num2 * 2661460012U ^ 1181866215U);
					continue;
				}
				case 43U:
					goto IL_10;
				case 44U:
					num17 = 0U;
					num = (num2 * 2015766483U ^ 2517127524U);
					continue;
				case 45U:
				{
					uint[] array;
					uint[] array2;
					array[11] = array[11] + array2[11];
					num = (num2 * 190727768U ^ 3080252129U);
					continue;
				}
				case 46U:
				{
					uint num19;
					num = ((num19 == 0U) ? 3088346480U : 2202168474U);
					continue;
				}
				case 47U:
				{
					uint* ptr2;
					uint* ptr4 = (uint*)(ptr5 + (flag2 ? ptr2[3] : ptr2[1]) / 4U);
					num = 2517906963U;
					continue;
				}
				case 48U:
				{
					uint[] array;
					uint[] array2;
					array[7] = array[7] * array2[7];
					array[8] = array[8] + array2[8];
					num = (num2 * 2104249406U ^ 420612360U);
					continue;
				}
				case 49U:
				{
					if (!flag2)
					{
						num = (num2 * 1948005603U ^ 3146252010U);
						continue;
					}
					uint* ptr2;
					num18 = ptr2[2];
					goto IL_1E8;
				}
				case 50U:
					return;
				case 51U:
				{
					uint num9;
					uint* ptr4;
					<Module>.\u202E\u200B\u202C\u200C\u206F\u206C\u202E\u206C\u200E\u200D\u206E\u200F\u200D\u202D\u202C\u202A\u202B\u202A\u202B\u206F\u202B\u200E\u200C\u202B\u202D\u206C\u200C\u200C\u202C\u200F\u200B\u200E\u200E\u200B\u202A\u200D\u202E\u200B\u206A\u206E\u202E((IntPtr)((void*)ptr4), num17 << 2, num9, ref num9);
					num = (num2 * 171627943U ^ 4240932202U);
					continue;
				}
				case 52U:
				{
					string fullyQualifiedName = module.FullyQualifiedName;
					num = (num2 * 4290236966U ^ 1536825539U);
					continue;
				}
				case 53U:
				{
					uint[] array;
					uint[] array2;
					array[0] = (array[0] ^ array2[0]);
					num = (num2 * 855433963U ^ 2475682583U);
					continue;
				}
				case 54U:
				{
					uint[] array;
					uint num13;
					uint* ptr4;
					*ptr4 ^= array[(int)((UIntPtr)(num13 & 15U))];
					num = 3149649783U;
					continue;
				}
				case 55U:
				{
					uint[] array = new uint[16];
					num = (num2 * 2977000298U ^ 1310573924U);
					continue;
				}
				case 56U:
				{
					uint[] array;
					uint[] array2;
					array[6] = (array[6] ^ array2[6]);
					num = (num2 * 2181197737U ^ 684395570U);
					continue;
				}
				case 57U:
					num = (num2 * 4007971017U ^ 1722097170U);
					continue;
				case 58U:
				{
					uint* ptr2;
					uint* ptr = (uint*)(ptr5 + (flag2 ? ptr2[3] : ptr2[1]) / 4U);
					num = 4174965759U;
					continue;
				}
				case 59U:
				{
					uint num13 = 0U;
					num = 3710809700U;
					continue;
				}
				case 60U:
				{
					uint* ptr4 = null;
					num = (num2 * 3365223272U ^ 2563681648U);
					continue;
				}
				}
				goto Block_1;
				IL_1E8:
				num17 = num18 >> 2;
				num = 3088346480U;
				continue;
				IL_798:
				flag2 = flag;
				ptr5 = (byte*)((void*)Marshal.GetHINSTANCE(module));
				num = 3581114563U;
			}
		}
		Block_1:;
	}

	// Token: 0x04000001 RID: 1
	internal static byte[] \u200B\u200D\u200C\u200C\u202C\u206E\u202B\u206F\u202C\u202E\u200F\u200E\u202D\u200B\u200C\u202A\u200C\u202A\u202E\u200B\u200F\u202E\u206D\u206E\u206F\u202D\u206F\u200C\u206C\u206C\u206F\u206C\u206E\u206B\u200E\u202C\u200E\u202C\u202E\u202E\u202E;

	// Token: 0x04000002 RID: 2 RVA: 0x00002000 File Offset: 0x00000400
	internal static <Module>.\u202E\u200D\u200F\u202B\u206C\u200F\u202A\u200F\u200F\u200F\u202B\u200E\u206D\u206C\u206A\u200C\u202C\u202D\u202A\u200F\u206B\u206E\u206E\u200C\u200B\u202C\u206F\u206F\u206D\u206F\u200F\u200D\u200D\u206A\u206B\u202B\u206E\u200C\u202D\u206A\u202E \u202A\u202A\u206C\u206D\u202B\u200F\u202B\u206B\u202B\u206E\u206C\u202D\u200D\u206F\u206C\u202E\u206E\u206A\u206B\u202D\u206D\u200F\u200D\u206A\u206B\u206D\u206A\u206D\u206C\u200F\u200C\u200D\u206E\u206B\u200F\u200E\u206A\u200C\u206A\u206B\u202E;

	// Token: 0x02000002 RID: 2
	internal struct \u202D\u206B\u206C\u202B\u200D\u200B\u206E\u202A\u200F\u200B\u202E\u202E\u206D\u200B\u206A\u200E\u206F\u200E\u206E\u200F\u202B\u206A\u206B\u206E\u200D\u202D\u200B\u206B\u206D\u200C\u200F\u202B\u206D\u206D\u200E\u200B\u202B\u206E\u200B\u202D\u202E
	{
		// Token: 0x0600000F RID: 15 RVA: 0x00006140 File Offset: 0x00004540
		internal void \u202C\u206C\u206C\u200F\u206B\u206F\u206B\u206C\u200C\u202B\u206D\u206C\u206B\u200F\u200C\u200D\u202A\u206C\u200E\u200B\u200F\u206C\u200E\u206A\u200E\u206E\u202E\u206D\u206B\u202E\u206F\u200E\u200E\u200E\u202C\u206F\u200D\u200B\u206E\u202E\u202E()
		{
			/*
An exception occurred when decompiling this method (0600000F)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Void <Module>/‭⁫⁬‫‍​⁮‪‏​‮‮⁭​⁪‎⁯‎⁮‏‫⁪⁫⁮‍‭​⁫⁭‌‏‫⁭⁭‎​‫⁮​‭‮::‬⁬⁬‏⁫⁯⁫⁬‌‫⁭⁬⁫‏‌‍‪⁬‎​‏⁬‎⁪‎⁮‮⁭⁫‮⁯‎‎‎‬⁯‍​⁮‮‮()

 ---> System.OverflowException: Arithmetic operation resulted in an overflow.
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.StackSlot.ModifyStack(StackSlot[] stack, Int32 popCount, Int32 pushCount, ByteCode pushDefinition) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 47
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.StackAnalysis(MethodDef methodDef) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 387
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.Build(MethodDef methodDef, Boolean optimize, DecompilerContext context) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 271
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 112
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00006158 File Offset: 0x00004558
		internal uint \u206C\u200B\u206C\u200B\u200D\u200E\u206C\u206F\u206D\u206B\u206A\u206D\u202B\u202B\u206B\u206D\u200C\u202E\u200F\u206E\u202D\u202D\u206A\u200C\u206A\u206A\u206E\u206E\u206D\u200E\u200F\u200F\u200B\u206A\u200D\u206D\u206D\u206D\u202E\u202A\u202E(<Module>.\u206B\u202A\u202A\u206A\u200C\u200F\u202A\u206C\u200C\u202A\u200B\u200E\u206B\u202B\u202D\u200D\u206A\u202C\u200F\u202C\u202E\u202A\u200C\u206E\u200E\u202C\u202A\u206D\u202E\u200C\u202C\u202B\u206F\u202D\u206D\u200F\u202D\u200C\u200C\u206C\u202E)
		{
		}

		// Token: 0x04000003 RID: 3
		internal uint \u200F\u202D\u200F\u200D\u202E\u200C\u202B\u206C\u206F\u202D\u206C\u202E\u200B\u202E\u202A\u206C\u202A\u206F\u202B\u202E\u200F\u202A\u202B\u202C\u202B\u200B\u202E\u206D\u200B\u206B\u206B\u202C\u200B\u200D\u200B\u202A\u206C\u206E\u200F\u200E\u202E;
	}

	// Token: 0x02000003 RID: 3
	internal struct \u206F\u206C\u206F\u206F\u200E\u202D\u206D\u206A\u202C\u206B\u206E\u202B\u206E\u206E\u200E\u206E\u202A\u200B\u200F\u206C\u206B\u206B\u206B\u206D\u202B\u206F\u206A\u206B\u206B\u200E\u206A\u206C\u200F\u200F\u206B\u200E\u202E\u200D\u200E\u202A\u202E
	{
		// Token: 0x06000011 RID: 17 RVA: 0x0000634C File Offset: 0x0000474C
		internal \u206F\u206C\u206F\u206F\u200E\u202D\u206D\u206A\u202C\u206B\u206E\u202B\u206E\u206E\u200E\u206E\u202A\u200B\u200F\u206C\u206B\u206B\u206B\u206D\u202B\u206F\u206A\u206B\u206B\u200E\u206A\u206C\u200F\u200F\u206B\u200E\u202E\u200D\u200E\u202A\u202E(int)
		{
			/*
An exception occurred when decompiling this method (06000011)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Void <Module>/⁯⁬⁯⁯‎‭⁭⁪‬⁫⁮‫⁮⁮‎⁮‪​‏⁬⁫⁫⁫⁭‫⁯⁪⁫⁫‎⁪⁬‏‏⁫‎‮‍‎‪‮::.ctor(System.Int32)

 ---> System.ArgumentOutOfRangeException: Non-negative number required. (Parameter 'length')
   at System.Array.Copy(Array sourceArray, Int32 sourceIndex, Array destinationArray, Int32 destinationIndex, Int32 length, Boolean reliable)
   at System.Array.Copy(Array sourceArray, Array destinationArray, Int32 length)
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.StackSlot.ModifyStack(StackSlot[] stack, Int32 popCount, Int32 pushCount, ByteCode pushDefinition) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 48
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.StackAnalysis(MethodDef methodDef) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 387
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.Build(MethodDef methodDef, Boolean optimize, DecompilerContext context) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 271
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 112
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00006374 File Offset: 0x00004774
		internal void \u200C\u200F\u200F\u206C\u206D\u200C\u202C\u202E\u202D\u206C\u200E\u206A\u206C\u206B\u200C\u202E\u202C\u200C\u200C\u206B\u200D\u200C\u206D\u202A\u206D\u200F\u202B\u202A\u206F\u206E\u202C\u206C\u206E\u200F\u200C\u206A\u206F\u202C\u200F\u200F\u202E()
		{
		}

		// Token: 0x06000013 RID: 19 RVA: 0x000063FC File Offset: 0x000047FC
		internal uint \u206C\u206C\u200D\u200D\u200B\u202E\u206F\u202E\u206A\u202A\u202E\u200D\u200F\u200E\u202D\u202B\u200D\u202B\u206F\u206B\u200D\u200B\u200B\u200B\u202E\u206A\u206A\u206E\u206B\u206E\u202A\u206E\u202B\u200B\u200D\u206F\u206F\u206C\u206A\u202C\u202E(<Module>.\u206B\u202A\u202A\u206A\u200C\u200F\u202A\u206C\u200C\u202A\u200B\u200E\u206B\u202B\u202D\u200D\u206A\u202C\u200F\u202C\u202E\u202A\u200C\u206E\u200E\u202C\u202A\u206D\u202E\u200C\u202C\u202B\u206F\u202D\u206D\u200F\u202D\u200C\u200C\u206C\u202E)
		{
			/*
An exception occurred when decompiling this method (06000013)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.UInt32 <Module>/⁯⁬⁯⁯‎‭⁭⁪‬⁫⁮‫⁮⁮‎⁮‪​‏⁬⁫⁫⁫⁭‫⁯⁪⁫⁫‎⁪⁬‏‏⁫‎‮‍‎‪‮::⁬⁬‍‍​‮⁯‮⁪‪‮‍‏‎‭‫‍‫⁯⁫‍​​​‮⁪⁪⁮⁫⁮‪⁮‫​‍⁯⁯⁬⁪‬‮(<Module>/⁫‪‪⁪‌‏‪⁬‌‪​‎⁫‫‭‍⁪‬‏‬‮‪‌⁮‎‬‪⁭‮‌‬‫⁯‭⁭‏‭‌‌⁬‮)

 ---> System.OverflowException: Arithmetic operation resulted in an overflow.
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.StackSlot.ModifyStack(StackSlot[] stack, Int32 popCount, Int32 pushCount, ByteCode pushDefinition) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 47
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.StackAnalysis(MethodDef methodDef) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 387
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.Build(MethodDef methodDef, Boolean optimize, DecompilerContext context) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 271
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 112
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
		}

		// Token: 0x06000014 RID: 20 RVA: 0x000064A8 File Offset: 0x000048A8
		internal uint \u200E\u206A\u206F\u202B\u206F\u200E\u200C\u206A\u206A\u202C\u206C\u202D\u202D\u202D\u206D\u202E\u200D\u200D\u202D\u206E\u202B\u206A\u202E\u200D\u206B\u202C\u206F\u200C\u206B\u202D\u200B\u206D\u202D\u206F\u200B\u206D\u200D\u206F\u202A\u200E\u202E(<Module>.\u206B\u202A\u202A\u206A\u200C\u200F\u202A\u206C\u200C\u202A\u200B\u200E\u206B\u202B\u202D\u200D\u206A\u202C\u200F\u202C\u202E\u202A\u200C\u206E\u200E\u202C\u202A\u206D\u202E\u200C\u202C\u202B\u206F\u202D\u206D\u200F\u202D\u200C\u200C\u206C\u202E)
		{
		}

		// Token: 0x06000015 RID: 21 RVA: 0x000065A4 File Offset: 0x000049A4
		internal static uint \u202B\u206F\u200E\u206F\u206C\u206F\u202C\u206D\u200B\u206C\u200C\u202B\u200C\u202D\u206B\u202D\u200B\u200B\u206D\u206F\u206F\u206F\u206D\u200C\u200D\u202E\u202E\u202B\u200C\u206B\u206C\u200D\u202D\u202D\u206A\u206A\u200E\u202E\u206A\u202D\u202E(<Module>.\u202D\u206B\u206C\u202B\u200D\u200B\u206E\u202A\u200F\u200B\u202E\u202E\u206D\u200B\u206A\u200E\u206F\u200E\u206E\u200F\u202B\u206A\u206B\u206E\u200D\u202D\u200B\u206B\u206D\u200C\u200F\u202B\u206D\u206D\u200E\u200B\u202B\u206E\u200B\u202D\u202E[], uint, <Module>.\u206B\u202A\u202A\u206A\u200C\u200F\u202A\u206C\u200C\u202A\u200B\u200E\u206B\u202B\u202D\u200D\u206A\u202C\u200F\u202C\u202E\u202A\u200C\u206E\u200E\u202C\u202A\u206D\u202E\u200C\u202C\u202B\u206F\u202D\u206D\u200F\u202D\u200C\u200C\u206C\u202E, int)
		{
		}

		// Token: 0x04000004 RID: 4
		internal readonly <Module>.\u202D\u206B\u206C\u202B\u200D\u200B\u206E\u202A\u200F\u200B\u202E\u202E\u206D\u200B\u206A\u200E\u206F\u200E\u206E\u200F\u202B\u206A\u206B\u206E\u200D\u202D\u200B\u206B\u206D\u200C\u200F\u202B\u206D\u206D\u200E\u200B\u202B\u206E\u200B\u202D\u202E[] \u200E\u200B\u202D\u202E\u202A\u202E\u206C\u202C\u200F\u200B\u206F\u200B\u202B\u202E\u202D\u202E\u202C\u206A\u206C\u202B\u206E\u200E\u206D\u206E\u206D\u202A\u200E\u200C\u202D\u206C\u202C\u200B\u206D\u206B\u206D\u202D\u202C\u202B\u200C\u202E\u202E;

		// Token: 0x04000005 RID: 5
		internal readonly int \u206C\u206B\u200D\u202D\u206E\u206C\u206B\u206A\u200E\u200D\u202D\u202D\u200D\u206D\u202B\u200C\u206F\u202B\u200E\u202C\u200F\u202B\u200C\u206C\u202A\u206D\u200F\u206E\u202A\u206A\u202C\u200B\u200C\u202C\u202C\u206C\u202D\u200F\u202A\u200F\u202E;
	}

	// Token: 0x02000004 RID: 4
	internal class \u206B\u202A\u202A\u206A\u200C\u200F\u202A\u206C\u200C\u202A\u200B\u200E\u206B\u202B\u202D\u200D\u206A\u202C\u200F\u202C\u202E\u202A\u200C\u206E\u200E\u202C\u202A\u206D\u202E\u200C\u202C\u202B\u206F\u202D\u206D\u200F\u202D\u200C\u200C\u206C\u202E
	{
		// Token: 0x06000016 RID: 22 RVA: 0x000066AC File Offset: 0x00004AAC
		internal void \u200E\u206A\u200F\u202A\u202D\u202A\u200C\u202D\u202A\u200D\u200B\u200C\u200C\u206F\u200E\u206F\u200B\u202B\u206D\u206D\u202A\u206E\u206D\u202E\u206F\u200D\u200B\u206F\u202A\u200B\u206A\u202E\u200F\u202E\u206D\u202E\u206E\u206F\u202C\u206D\u202E(Stream)
		{
		}

		// Token: 0x06000017 RID: 23 RVA: 0x0000675C File Offset: 0x00004B5C
		internal void \u206A\u202B\u200D\u202A\u200F\u202C\u206A\u200C\u206F\u202C\u202E\u200B\u206B\u206B\u202E\u202E\u200E\u206D\u200D\u206C\u200F\u206F\u200F\u202E\u206B\u200B\u202E\u202C\u206A\u202A\u202D\u202A\u200E\u202A\u206C\u200C\u202C\u206E\u200E\u202C\u202E()
		{
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00006770 File Offset: 0x00004B70
		internal void \u206A\u200C\u202C\u200F\u200E\u202E\u206A\u206C\u202C\u200F\u200E\u202C\u206C\u200B\u202C\u202D\u200C\u200E\u200F\u206E\u202E\u200D\u206F\u206D\u206D\u200C\u202D\u202B\u202D\u202D\u206E\u200E\u200B\u202B\u206C\u206D\u200C\u200E\u200B\u202D\u202E()
		{
		}

		// Token: 0x06000019 RID: 25 RVA: 0x0000680C File Offset: 0x00004C0C
		internal uint \u202E\u206B\u200F\u202E\u206D\u202C\u202A\u206C\u202D\u206B\u202A\u200C\u206E\u202A\u206D\u206F\u202B\u206B\u206C\u206D\u200F\u202E\u206B\u206F\u206D\u200D\u200E\u206F\u200F\u206B\u202E\u202E\u202E\u202D\u200B\u202E\u202D\u202D\u206E\u200E\u202E(int)
		{
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00006990 File Offset: 0x00004D90
		internal \u206B\u202A\u202A\u206A\u200C\u200F\u202A\u206C\u200C\u202A\u200B\u200E\u206B\u202B\u202D\u200D\u206A\u202C\u200F\u202C\u202E\u202A\u200C\u206E\u200E\u202C\u202A\u206D\u202E\u200C\u202C\u202B\u206F\u202D\u206D\u200F\u202D\u200C\u200C\u206C\u202E()
		{
			/*
An exception occurred when decompiling this method (0600001A)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Void <Module>/⁫‪‪⁪‌‏‪⁬‌‪​‎⁫‫‭‍⁪‬‏‬‮‪‌⁮‎‬‪⁭‮‌‬‫⁯‭⁭‏‭‌‌⁬‮::.ctor()

 ---> System.ArgumentOutOfRangeException: Non-negative number required. (Parameter 'length')
   at System.Array.Copy(Array sourceArray, Int32 sourceIndex, Array destinationArray, Int32 destinationIndex, Int32 length, Boolean reliable)
   at System.Array.Copy(Array sourceArray, Array destinationArray, Int32 length)
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.StackSlot.ModifyStack(StackSlot[] stack, Int32 popCount, Int32 pushCount, ByteCode pushDefinition) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 48
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.StackAnalysis(MethodDef methodDef) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 387
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.Build(MethodDef methodDef, Boolean optimize, DecompilerContext context) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 271
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 112
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
		}

		// Token: 0x04000006 RID: 6
		internal uint \u202E\u202A\u206A\u202A\u206D\u200B\u202B\u206D\u200E\u200B\u202A\u202E\u202A\u200C\u206E\u202E\u206C\u202C\u206E\u206D\u202C\u200D\u202C\u200C\u200B\u202D\u200C\u202C\u206A\u206C\u202E\u200E\u202D\u202B\u202C\u200D\u206C\u206A\u200F\u202B\u202E;

		// Token: 0x04000007 RID: 7
		internal uint \u202D\u206C\u206A\u200F\u202D\u200B\u202A\u202C\u200F\u206B\u206C\u206E\u206E\u206D\u202E\u200C\u206D\u202D\u206B\u206C\u202D\u202D\u200E\u206F\u200C\u200B\u206E\u202C\u202E\u200E\u206E\u206C\u200E\u200D\u206C\u202B\u206E\u200E\u206D\u200D\u202E;

		// Token: 0x04000008 RID: 8
		internal Stream \u206E\u200E\u202A\u202B\u200E\u202B\u200B\u206A\u202C\u200B\u200C\u200C\u202E\u206B\u206A\u202C\u206C\u202D\u200F\u200E\u202A\u200C\u200B\u202B\u200D\u206F\u206F\u202C\u200D\u200C\u202D\u206A\u202D\u206C\u200D\u202E\u206E\u206E\u202A\u206E\u202E;
	}

	// Token: 0x02000005 RID: 5
	internal class \u200E\u200D\u200F\u206D\u202C\u202B\u202C\u200B\u200E\u200F\u206F\u200D\u206E\u200B\u200D\u206C\u200D\u200B\u202C\u200B\u206F\u202B\u202A\u202D\u202C\u200F\u206D\u202A\u202D\u202E\u206F\u202D\u206D\u206C\u200B\u206B\u206B\u206D\u206D\u200F\u202E
	{
		// Token: 0x0600001B RID: 27 RVA: 0x000069A4 File Offset: 0x00004DA4
		internal \u200E\u200D\u200F\u206D\u202C\u202B\u202C\u200B\u200E\u200F\u206F\u200D\u206E\u200B\u200D\u206C\u200D\u200B\u202C\u200B\u206F\u202B\u202A\u202D\u202C\u200F\u206D\u202A\u202D\u202E\u206F\u202D\u206D\u206C\u200B\u206B\u206B\u206D\u206D\u200F\u202E()
		{
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00006AEC File Offset: 0x00004EEC
		internal void \u200B\u200D\u206D\u206B\u206C\u200F\u200D\u200E\u200E\u200C\u200D\u206F\u206E\u206F\u206F\u202A\u200F\u200E\u206F\u202B\u200C\u206A\u200F\u206B\u200F\u206D\u202A\u202B\u206E\u202A\u206E\u202E\u202E\u202D\u206D\u200D\u200E\u206A\u200D\u202E(uint)
		{
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00006B98 File Offset: 0x00004F98
		internal void \u202E\u206E\u202A\u202B\u202B\u200E\u202A\u202C\u200B\u200E\u200F\u202A\u202D\u202C\u200E\u206C\u202E\u206C\u206E\u202E\u200C\u200D\u200E\u206C\u200C\u206E\u202D\u202A\u202A\u206F\u200E\u202E\u206E\u200F\u206D\u206C\u206E\u206D\u206E\u206A\u202E(int, int)
		{
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00006BB4 File Offset: 0x00004FB4
		internal void \u200C\u206D\u200B\u200F\u202B\u200C\u202B\u202A\u200C\u202D\u206C\u200C\u202E\u206F\u200C\u202B\u206B\u202E\u206B\u206C\u206B\u206B\u200C\u200E\u206D\u200F\u206B\u200C\u200E\u202D\u200B\u206A\u202B\u200B\u202B\u202A\u202B\u206A\u206B\u202E\u202E(int)
		{
			/*
An exception occurred when decompiling this method (0600001E)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Void <Module>/‎‍‏⁭‬‫‬​‎‏⁯‍⁮​‍⁬‍​‬​⁯‫‪‭‬‏⁭‪‭‮⁯‭⁭⁬​⁫⁫⁭⁭‏‮::‌⁭​‏‫‌‫‪‌‭⁬‌‮⁯‌‫⁫‮⁫⁬⁫⁫‌‎⁭‏⁫‌‎‭​⁪‫​‫‪‫⁪⁫‮‮(System.Int32)

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	neg:float64(conv.r.un:float64(ldloc.2())); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00006C1C File Offset: 0x0000501C
		internal void \u202E\u202B\u202B\u206A\u200C\u202D\u200B\u206E\u206B\u202E\u202B\u202E\u202E\u202E\u200D\u202C\u206A\u202B\u206C\u200C\u206F\u202E\u200C\u202D\u206D\u200C\u200D\u206F\u202D\u200D\u202E\u202A\u202B\u200F\u200F\u206F\u202C\u200D\u202A\u202B\u202E(Stream, Stream)
		{
			/*
An exception occurred when decompiling this method (0600001F)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Void <Module>/‎‍‏⁭‬‫‬​‎‏⁯‍⁮​‍⁬‍​‬​⁯‫‪‭‬‏⁭‪‭‮⁯‭⁭⁬​⁫⁫⁭⁭‏‮::‮‫‫⁪‌‭​⁮⁫‮‫‮‮‮‍‬⁪‫⁬‌⁯‮‌‭⁭‌‍⁯‭‍‮‪‫‏‏⁯‬‍‪‫‮(System.IO.Stream,System.IO.Stream)

 ---> System.ArgumentOutOfRangeException: Non-negative number required. (Parameter 'length')
   at System.Array.Copy(Array sourceArray, Int32 sourceIndex, Array destinationArray, Int32 destinationIndex, Int32 length, Boolean reliable)
   at System.Array.Copy(Array sourceArray, Array destinationArray, Int32 length)
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.StackSlot.ModifyStack(StackSlot[] stack, Int32 popCount, Int32 pushCount, ByteCode pushDefinition) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 48
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.StackAnalysis(MethodDef methodDef) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 387
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.Build(MethodDef methodDef, Boolean optimize, DecompilerContext context) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 271
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 112
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00006F3C File Offset: 0x0000533C
		internal void \u202E\u206B\u200D\u202B\u200C\u206A\u202D\u206D\u202C\u200D\u202A\u202E\u206F\u202E\u202B\u202E\u202A\u200B\u206D\u202C\u206C\u206F\u200D\u206C\u200D\u200B\u202D\u206A\u206B\u200F\u202C\u200F\u200D\u206C\u202D\u206A\u206C\u202E\u200C\u206C\u202E(Stream, Stream, long, long)
		{
		}

		// Token: 0x06000021 RID: 33 RVA: 0x0000778C File Offset: 0x00005B8C
		internal void \u200B\u200C\u202D\u206B\u200B\u200B\u206B\u206B\u206D\u202C\u206B\u200D\u200B\u206A\u200C\u202C\u206A\u202B\u202E\u200B\u206C\u206B\u206D\u206E\u202B\u206E\u200F\u206E\u200F\u202D\u202D\u206F\u206C\u202B\u202E\u206F\u206A\u206F\u200D\u206C\u202E(byte[])
		{
			/*
An exception occurred when decompiling this method (06000021)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Void <Module>/‎‍‏⁭‬‫‬​‎‏⁯‍⁮​‍⁬‍​‬​⁯‫‪‭‬‏⁭‪‭‮⁯‭⁭⁬​⁫⁫⁭⁭‏‮::​‌‭⁫​​⁫⁫⁭‬⁫‍​⁪‌‬⁪‫‮​⁬⁫⁭⁮‫⁮‏⁮‏‭‭⁯⁬‫‮⁯⁪⁯‍⁬‮(System.Byte[])

 ---> System.OverflowException: Arithmetic operation resulted in an overflow.
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.StackSlot.ModifyStack(StackSlot[] stack, Int32 popCount, Int32 pushCount, ByteCode pushDefinition) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 47
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.StackAnalysis(MethodDef methodDef) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 387
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.Build(MethodDef methodDef, Boolean optimize, DecompilerContext context) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 271
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 112
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
		}

		// Token: 0x06000022 RID: 34 RVA: 0x000078A0 File Offset: 0x00005CA0
		internal static uint \u200D\u206D\u206F\u206C\u200C\u202A\u202B\u202B\u202B\u202E\u202D\u200F\u206F\u206F\u202E\u200D\u200C\u200E\u202C\u206F\u202B\u206F\u202E\u206A\u206B\u202E\u206D\u200C\u200F\u206F\u202C\u202B\u200B\u200D\u206D\u202A\u200D\u200C\u202D\u202E(uint)
		{
		}

		// Token: 0x04000009 RID: 9
		internal readonly <Module>.\u202D\u206B\u206C\u202B\u200D\u200B\u206E\u202A\u200F\u200B\u202E\u202E\u206D\u200B\u206A\u200E\u206F\u200E\u206E\u200F\u202B\u206A\u206B\u206E\u200D\u202D\u200B\u206B\u206D\u200C\u200F\u202B\u206D\u206D\u200E\u200B\u202B\u206E\u200B\u202D\u202E[] \u200B\u200E\u202E\u200B\u200B\u200E\u206C\u202C\u206C\u200E\u206F\u202E\u202E\u200E\u200F\u200E\u206D\u200E\u206B\u200E\u202B\u202A\u200C\u200C\u206B\u200B\u200C\u202E\u202B\u206E\u202E\u206E\u202E\u206B\u202B\u200F\u202D\u206D\u200B\u206F\u202E;

		// Token: 0x0400000A RID: 10
		internal readonly <Module>.\u202D\u206B\u206C\u202B\u200D\u200B\u206E\u202A\u200F\u200B\u202E\u202E\u206D\u200B\u206A\u200E\u206F\u200E\u206E\u200F\u202B\u206A\u206B\u206E\u200D\u202D\u200B\u206B\u206D\u200C\u200F\u202B\u206D\u206D\u200E\u200B\u202B\u206E\u200B\u202D\u202E[] \u206D\u206F\u206A\u200D\u206F\u202C\u200E\u202A\u206D\u206A\u202B\u202D\u200B\u206C\u200C\u206C\u200C\u202A\u200D\u206A\u206B\u202A\u206D\u202E\u202C\u200D\u206C\u202D\u206D\u202C\u202C\u206C\u206B\u200C\u200E\u206B\u200E\u206C\u200D\u200C\u202E;

		// Token: 0x0400000B RID: 11
		internal readonly <Module>.\u202D\u206B\u206C\u202B\u200D\u200B\u206E\u202A\u200F\u200B\u202E\u202E\u206D\u200B\u206A\u200E\u206F\u200E\u206E\u200F\u202B\u206A\u206B\u206E\u200D\u202D\u200B\u206B\u206D\u200C\u200F\u202B\u206D\u206D\u200E\u200B\u202B\u206E\u200B\u202D\u202E[] \u200C\u206A\u206E\u200F\u200D\u202A\u202B\u206C\u202E\u202A\u200D\u206C\u202B\u200F\u202B\u200C\u200E\u200C\u206F\u200B\u200D\u202E\u206B\u200D\u202E\u206F\u206E\u200B\u206D\u202B\u206F\u206E\u200D\u202D\u206B\u202C\u200C\u206E\u206A\u200E\u202E;

		// Token: 0x0400000C RID: 12
		internal readonly <Module>.\u202D\u206B\u206C\u202B\u200D\u200B\u206E\u202A\u200F\u200B\u202E\u202E\u206D\u200B\u206A\u200E\u206F\u200E\u206E\u200F\u202B\u206A\u206B\u206E\u200D\u202D\u200B\u206B\u206D\u200C\u200F\u202B\u206D\u206D\u200E\u200B\u202B\u206E\u200B\u202D\u202E[] \u206F\u206C\u200F\u200C\u200E\u200C\u206F\u200B\u206B\u200E\u206B\u202B\u206B\u206B\u200B\u206E\u206C\u206A\u202B\u202A\u206A\u202A\u206B\u200F\u206E\u200E\u206E\u206D\u200B\u202A\u206D\u200D\u202D\u206C\u200F\u200F\u200E\u200C\u200C\u200D\u202E;

		// Token: 0x0400000D RID: 13
		internal readonly <Module>.\u202D\u206B\u206C\u202B\u200D\u200B\u206E\u202A\u200F\u200B\u202E\u202E\u206D\u200B\u206A\u200E\u206F\u200E\u206E\u200F\u202B\u206A\u206B\u206E\u200D\u202D\u200B\u206B\u206D\u200C\u200F\u202B\u206D\u206D\u200E\u200B\u202B\u206E\u200B\u202D\u202E[] \u206D\u202D\u206C\u200B\u202E\u202C\u206B\u200E\u206C\u200D\u206C\u202C\u202D\u202A\u206C\u202A\u202E\u206E\u200C\u200F\u200B\u200F\u202E\u206F\u206E\u206C\u206E\u202B\u202E\u200B\u200C\u202A\u202D\u206B\u206B\u206E\u206F\u200B\u206F\u206F\u202E;

		// Token: 0x0400000E RID: 14
		internal readonly <Module>.\u202D\u206B\u206C\u202B\u200D\u200B\u206E\u202A\u200F\u200B\u202E\u202E\u206D\u200B\u206A\u200E\u206F\u200E\u206E\u200F\u202B\u206A\u206B\u206E\u200D\u202D\u200B\u206B\u206D\u200C\u200F\u202B\u206D\u206D\u200E\u200B\u202B\u206E\u200B\u202D\u202E[] \u206B\u206B\u202B\u200C\u200F\u202B\u206C\u206E\u200F\u202A\u206E\u202C\u206B\u206F\u200D\u200B\u206F\u200B\u206B\u206E\u206F\u202C\u200F\u206A\u202E\u206E\u202A\u206F\u206D\u202C\u202C\u206E\u206B\u200F\u202A\u206D\u200E\u206F\u202B\u200F\u202E;

		// Token: 0x0400000F RID: 15
		internal readonly <Module>.\u200E\u200D\u200F\u206D\u202C\u202B\u202C\u200B\u200E\u200F\u206F\u200D\u206E\u200B\u200D\u206C\u200D\u200B\u202C\u200B\u206F\u202B\u202A\u202D\u202C\u200F\u206D\u202A\u202D\u202E\u206F\u202D\u206D\u206C\u200B\u206B\u206B\u206D\u206D\u200F\u202E.\u206B\u200B\u202B\u200C\u200F\u202B\u206B\u202D\u202A\u202E\u206A\u202E\u200C\u206A\u202D\u206F\u200C\u206F\u206B\u200B\u202C\u200F\u206A\u200C\u202E\u200E\u202A\u200D\u206B\u202B\u202B\u206C\u202E\u206F\u200C\u206D\u200D\u206C\u206E\u206D\u202E \u200E\u200C\u206C\u206C\u200E\u202C\u202C\u206D\u200D\u202C\u202B\u206A\u206B\u202A\u200B\u206E\u206C\u206D\u202C\u206D\u206E\u206B\u202D\u206F\u206F\u200C\u200B\u200C\u200E\u202E\u202A\u202B\u202C\u200D\u206F\u202C\u206F\u200E\u206E\u200F\u202E;

		// Token: 0x04000010 RID: 16
		internal readonly <Module>.\u200E\u200D\u200F\u206D\u202C\u202B\u202C\u200B\u200E\u200F\u206F\u200D\u206E\u200B\u200D\u206C\u200D\u200B\u202C\u200B\u206F\u202B\u202A\u202D\u202C\u200F\u206D\u202A\u202D\u202E\u206F\u202D\u206D\u206C\u200B\u206B\u206B\u206D\u206D\u200F\u202E.\u202B\u202C\u202C\u206E\u206F\u206A\u200F\u206B\u200D\u206D\u200F\u200B\u202D\u206F\u200C\u200C\u202A\u206D\u202C\u206F\u206E\u200C\u202C\u202A\u206E\u202E\u202B\u206F\u206C\u200F\u206F\u200D\u200F\u202E\u206D\u202B\u202B\u200D\u200B\u202E\u202E \u202D\u202E\u200D\u202D\u202A\u202C\u202E\u200D\u206F\u202E\u200C\u202A\u200F\u202C\u202D\u200F\u202E\u202A\u202A\u200E\u202E\u202A\u202C\u200B\u200F\u206C\u202E\u202D\u206A\u202A\u202E\u202B\u206F\u206E\u202C\u206C\u202B\u206B\u206F\u202B\u202E;

		// Token: 0x04000011 RID: 17
		internal readonly <Module>.\u200B\u202E\u206D\u200E\u202C\u202A\u206D\u200F\u200E\u206E\u200D\u206E\u200C\u206E\u202A\u202A\u206E\u200D\u202D\u200C\u202E\u202A\u206A\u206B\u202C\u206C\u202C\u202E\u206A\u206C\u206F\u200D\u200B\u202E\u206A\u202C\u206D\u200B\u200B\u202D\u202E \u206E\u202A\u206D\u200B\u200F\u206A\u200E\u206A\u200E\u202D\u206E\u200F\u202B\u200E\u202C\u202C\u200E\u200C\u200B\u200B\u202C\u206A\u202C\u200C\u206A\u202B\u202A\u206F\u202A\u206C\u200C\u200F\u200C\u202D\u206C\u202B\u202B\u200D\u206C\u202A\u202E;

		// Token: 0x04000012 RID: 18
		internal readonly <Module>.\u202D\u206B\u206C\u202B\u200D\u200B\u206E\u202A\u200F\u200B\u202E\u202E\u206D\u200B\u206A\u200E\u206F\u200E\u206E\u200F\u202B\u206A\u206B\u206E\u200D\u202D\u200B\u206B\u206D\u200C\u200F\u202B\u206D\u206D\u200E\u200B\u202B\u206E\u200B\u202D\u202E[] \u206B\u200D\u200E\u200E\u202A\u202B\u206E\u200C\u200B\u200F\u206A\u202B\u200C\u206C\u202C\u200E\u202E\u206E\u202E\u200F\u202A\u200D\u206C\u202D\u206C\u200F\u200F\u202C\u202C\u202E\u200D\u206A\u202E\u202C\u200D\u202A\u206E\u200D\u202C\u206C\u202E;

		// Token: 0x04000013 RID: 19
		internal readonly <Module>.\u206F\u206C\u206F\u206F\u200E\u202D\u206D\u206A\u202C\u206B\u206E\u202B\u206E\u206E\u200E\u206E\u202A\u200B\u200F\u206C\u206B\u206B\u206B\u206D\u202B\u206F\u206A\u206B\u206B\u200E\u206A\u206C\u200F\u200F\u206B\u200E\u202E\u200D\u200E\u202A\u202E[] \u206D\u202E\u206E\u206F\u206A\u202D\u206F\u200F\u206F\u200C\u202C\u202A\u206F\u200B\u200F\u200D\u200C\u206A\u200E\u200E\u202E\u200E\u202C\u200B\u206A\u200C\u206F\u206E\u206C\u206D\u206F\u202C\u206E\u206A\u206B\u202B\u206F\u200C\u206C\u206F\u202E;

		// Token: 0x04000014 RID: 20
		internal readonly <Module>.\u206B\u202A\u202A\u206A\u200C\u200F\u202A\u206C\u200C\u202A\u200B\u200E\u206B\u202B\u202D\u200D\u206A\u202C\u200F\u202C\u202E\u202A\u200C\u206E\u200E\u202C\u202A\u206D\u202E\u200C\u202C\u202B\u206F\u202D\u206D\u200F\u202D\u200C\u200C\u206C\u202E \u206E\u200E\u206B\u206C\u206D\u206D\u200B\u206A\u200E\u202E\u200B\u200F\u200E\u200D\u200C\u200C\u202E\u206D\u200C\u202C\u202C\u202C\u206F\u206C\u206B\u202B\u202B\u206D\u202B\u202E\u206E\u206D\u200D\u202C\u200C\u206F\u202A\u206A\u202C\u200E\u202E;

		// Token: 0x04000015 RID: 21
		internal readonly <Module>.\u200E\u200D\u200F\u206D\u202C\u202B\u202C\u200B\u200E\u200F\u206F\u200D\u206E\u200B\u200D\u206C\u200D\u200B\u202C\u200B\u206F\u202B\u202A\u202D\u202C\u200F\u206D\u202A\u202D\u202E\u206F\u202D\u206D\u206C\u200B\u206B\u206B\u206D\u206D\u200F\u202E.\u206B\u200B\u202B\u200C\u200F\u202B\u206B\u202D\u202A\u202E\u206A\u202E\u200C\u206A\u202D\u206F\u200C\u206F\u206B\u200B\u202C\u200F\u206A\u200C\u202E\u200E\u202A\u200D\u206B\u202B\u202B\u206C\u202E\u206F\u200C\u206D\u200D\u206C\u206E\u206D\u202E \u206E\u202C\u200D\u202D\u206B\u206C\u200C\u206B\u200B\u206D\u200D\u202D\u206F\u202E\u206D\u200C\u200C\u202D\u202E\u202E\u206B\u206C\u202B\u206E\u202C\u200D\u206D\u200E\u202E\u202C\u202B\u200F\u200F\u202B\u206A\u200D\u202E\u202C\u202E\u200D\u202E;

		// Token: 0x04000016 RID: 22
		internal bool \u202E\u202B\u200F\u200F\u202C\u206B\u206B\u206C\u200D\u202E\u206B\u202D\u200B\u200F\u200D\u202D\u202D\u206A\u200F\u200B\u200C\u206F\u206D\u200D\u206A\u206C\u200C\u206C\u206A\u202B\u200B\u200E\u200B\u202C\u202A\u206A\u200C\u200D\u206B\u200D\u202E;

		// Token: 0x04000017 RID: 23
		internal uint \u200E\u206B\u200C\u202D\u200C\u200C\u206B\u202B\u202D\u200F\u206D\u206B\u200C\u206F\u206E\u206C\u202E\u200C\u202A\u202A\u200E\u206D\u206D\u206B\u202C\u206F\u206F\u206E\u200F\u206A\u206D\u206E\u200E\u200D\u202B\u202C\u200D\u206E\u202A\u200E\u202E;

		// Token: 0x04000018 RID: 24
		internal uint \u202C\u206F\u206E\u206B\u200D\u206B\u200C\u202B\u206A\u206D\u206D\u206B\u206E\u206A\u202C\u202A\u200C\u206D\u200C\u200B\u206E\u200B\u206D\u200F\u202A\u206F\u202A\u202A\u206B\u206D\u202B\u202C\u202E\u206F\u200D\u200D\u202C\u206A\u206D\u206E\u202E;

		// Token: 0x04000019 RID: 25
		internal <Module>.\u206F\u206C\u206F\u206F\u200E\u202D\u206D\u206A\u202C\u206B\u206E\u202B\u206E\u206E\u200E\u206E\u202A\u200B\u200F\u206C\u206B\u206B\u206B\u206D\u202B\u206F\u206A\u206B\u206B\u200E\u206A\u206C\u200F\u200F\u206B\u200E\u202E\u200D\u200E\u202A\u202E \u206F\u202E\u202B\u202C\u206B\u202B\u200C\u206F\u202B\u202E\u200D\u202C\u206F\u206D\u202C\u206F\u202D\u202B\u200C\u200E\u206D\u206A\u200B\u200B\u202A\u200C\u200B\u206F\u200E\u206F\u200B\u206B\u206A\u200F\u202D\u200B\u200E\u202E\u200B\u200C\u202E;

		// Token: 0x0400001A RID: 26
		internal uint \u206E\u206A\u206A\u200D\u200E\u200C\u206B\u200B\u200B\u206D\u206A\u202B\u202C\u200E\u206E\u200C\u206E\u202B\u200F\u206B\u206A\u206D\u206B\u206E\u200F\u206A\u200D\u206C\u200E\u200F\u206F\u202E\u200E\u200B\u206C\u202A\u202A\u202C\u206D\u206F\u202E;

		// Token: 0x02000006 RID: 6
		internal class \u206B\u200B\u202B\u200C\u200F\u202B\u206B\u202D\u202A\u202E\u206A\u202E\u200C\u206A\u202D\u206F\u200C\u206F\u206B\u200B\u202C\u200F\u206A\u200C\u202E\u200E\u202A\u200D\u206B\u202B\u202B\u206C\u202E\u206F\u200C\u206D\u200D\u206C\u206E\u206D\u202E
		{
			// Token: 0x06000023 RID: 35 RVA: 0x000078EC File Offset: 0x00005CEC
			internal void \u202E\u200F\u202C\u206C\u206B\u206D\u206A\u202B\u202E\u200B\u206F\u200B\u200C\u206E\u206C\u202E\u200F\u200E\u206C\u200E\u206E\u200E\u206F\u202E\u206A\u206E\u202A\u200E\u200D\u202B\u200D\u206A\u206B\u206D\u200F\u206D\u200B\u202B\u206D\u202C\u202E(uint)
			{
				/*
An exception occurred when decompiling this method (06000023)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Void <Module>/‎‍‏⁭‬‫‬​‎‏⁯‍⁮​‍⁬‍​‬​⁯‫‪‭‬‏⁭‪‭‮⁯‭⁭⁬​⁫⁫⁭⁭‏‮/⁫​‫‌‏‫⁫‭‪‮⁪‮‌⁪‭⁯‌⁯⁫​‬‏⁪‌‮‎‪‍⁫‫‫⁬‮⁯‌⁭‍⁬⁮⁭‮::‮‏‬⁬⁫⁭⁪‫‮​⁯​‌⁮⁬‮‏‎⁬‎⁮‎⁯‮⁪⁮‪‎‍‫‍⁪⁫⁭‏⁭​‫⁭‬‮(System.UInt32)

 ---> System.OverflowException: Arithmetic operation resulted in an overflow.
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.StackSlot.ModifyStack(StackSlot[] stack, Int32 popCount, Int32 pushCount, ByteCode pushDefinition) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 47
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.StackAnalysis(MethodDef methodDef) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 387
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.Build(MethodDef methodDef, Boolean optimize, DecompilerContext context) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 271
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 112
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x06000024 RID: 36 RVA: 0x00007980 File Offset: 0x00005D80
			internal void \u202E\u202C\u202C\u202B\u200B\u202D\u202C\u206C\u200F\u206B\u200C\u202A\u200C\u202B\u202D\u200F\u200D\u200B\u202C\u202B\u202A\u202C\u202A\u206C\u202C\u200C\u200E\u200B\u202B\u200D\u206F\u202C\u200C\u200F\u202E\u200F\u206A\u202B\u202B\u206D\u202E()
			{
				/*
An exception occurred when decompiling this method (06000024)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Void <Module>/‎‍‏⁭‬‫‬​‎‏⁯‍⁮​‍⁬‍​‬​⁯‫‪‭‬‏⁭‪‭‮⁯‭⁭⁬​⁫⁫⁭⁭‏‮/⁫​‫‌‏‫⁫‭‪‮⁪‮‌⁪‭⁯‌⁯⁫​‬‏⁪‌‮‎‪‍⁫‫‫⁬‮⁯‌⁭‍⁬⁮⁭‮::‮‬‬‫​‭‬⁬‏⁫‌‪‌‫‭‏‍​‬‫‪‬‪⁬‬‌‎​‫‍⁯‬‌‏‮‏⁪‫‫⁭‮()

 ---> System.ArgumentNullException: Value cannot be null. (Parameter 'key')
   at System.Collections.Generic.Dictionary`2.FindValue(TKey key)
   at System.Collections.Generic.Dictionary`2.get_Item(TKey key)
   at ICSharpCode.Decompiler.ILAst.GotoRemoval.GetParents(ILNode node)+MoveNext() in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\GotoRemoval.cs:line 178
   at System.Linq.Enumerable.OfTypeIterator[TResult](IEnumerable source)+MoveNext()
   at System.Linq.Enumerable.TryGetFirst[TSource](IEnumerable`1 source, Boolean& found)
   at ICSharpCode.Decompiler.ILAst.GotoRemoval.Enter(ILNode node, HashSet`1 visitedNodes) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\GotoRemoval.cs:line 232
   at ICSharpCode.Decompiler.ILAst.GotoRemoval.TrySimplifyGoto(ILExpression gotoExpr) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\GotoRemoval.cs:line 193
   at ICSharpCode.Decompiler.ILAst.GotoRemoval.RemoveGotosCore(ILBlock method) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\GotoRemoval.cs:line 79
   at ICSharpCode.Decompiler.ILAst.GotoRemoval.RemoveGotos(DecompilerContext context, ILBlock method) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\GotoRemoval.cs:line 51
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 347
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x06000025 RID: 37 RVA: 0x00007A7C File Offset: 0x00005E7C
			internal uint \u202D\u206C\u202B\u206A\u206C\u202D\u202E\u202A\u200D\u202D\u202C\u202E\u202E\u206E\u202E\u202D\u202E\u206D\u200D\u200D\u206B\u202B\u206A\u206E\u202B\u206C\u206F\u202E\u206F\u200D\u202D\u200C\u206E\u202B\u202C\u206D\u200E\u206D\u206F\u206B\u202E(<Module>.\u206B\u202A\u202A\u206A\u200C\u200F\u202A\u206C\u200C\u202A\u200B\u200E\u206B\u202B\u202D\u200D\u206A\u202C\u200F\u202C\u202E\u202A\u200C\u206E\u200E\u202C\u202A\u206D\u202E\u200C\u202C\u202B\u206F\u202D\u206D\u200F\u202D\u200C\u200C\u206C\u202E, uint)
			{
				/*
An exception occurred when decompiling this method (06000025)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.UInt32 <Module>/‎‍‏⁭‬‫‬​‎‏⁯‍⁮​‍⁬‍​‬​⁯‫‪‭‬‏⁭‪‭‮⁯‭⁭⁬​⁫⁫⁭⁭‏‮/⁫​‫‌‏‫⁫‭‪‮⁪‮‌⁪‭⁯‌⁯⁫​‬‏⁪‌‮‎‪‍⁫‫‫⁬‮⁯‌⁭‍⁬⁮⁭‮::‭⁬‫⁪⁬‭‮‪‍‭‬‮‮⁮‮‭‮⁭‍‍⁫‫⁪⁮‫⁬⁯‮⁯‍‭‌⁮‫‬⁭‎⁭⁯⁫‮(<Module>/⁫‪‪⁪‌‏‪⁬‌‪​‎⁫‫‭‍⁪‬‏‬‮‪‌⁮‎‬‪⁭‮‌‬‫⁯‭⁭‏‭‌‌⁬‮,System.UInt32)

 ---> System.OverflowException: Arithmetic operation resulted in an overflow.
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.StackSlot.ModifyStack(StackSlot[] stack, Int32 popCount, Int32 pushCount, ByteCode pushDefinition) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 47
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.StackAnalysis(MethodDef methodDef) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 387
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.Build(MethodDef methodDef, Boolean optimize, DecompilerContext context) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 271
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 112
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x06000026 RID: 38 RVA: 0x00007B68 File Offset: 0x00005F68
			internal \u206B\u200B\u202B\u200C\u200F\u202B\u206B\u202D\u202A\u202E\u206A\u202E\u200C\u206A\u202D\u206F\u200C\u206F\u206B\u200B\u202C\u200F\u206A\u200C\u202E\u200E\u202A\u200D\u206B\u202B\u202B\u206C\u202E\u206F\u200C\u206D\u200D\u206C\u206E\u206D\u202E()
			{
			}

			// Token: 0x0400001B RID: 27
			internal readonly <Module>.\u206F\u206C\u206F\u206F\u200E\u202D\u206D\u206A\u202C\u206B\u206E\u202B\u206E\u206E\u200E\u206E\u202A\u200B\u200F\u206C\u206B\u206B\u206B\u206D\u202B\u206F\u206A\u206B\u206B\u200E\u206A\u206C\u200F\u200F\u206B\u200E\u202E\u200D\u200E\u202A\u202E[] \u206A\u206C\u200E\u202E\u200E\u200F\u206D\u202B\u206D\u206C\u206C\u200C\u202C\u202D\u200C\u200B\u206C\u206E\u202E\u202C\u200C\u206B\u206E\u206A\u200B\u200D\u206E\u206B\u206E\u202C\u202D\u200C\u202D\u200F\u206B\u206E\u206F\u206A\u206B\u200C\u202E;

			// Token: 0x0400001C RID: 28
			internal readonly <Module>.\u206F\u206C\u206F\u206F\u200E\u202D\u206D\u206A\u202C\u206B\u206E\u202B\u206E\u206E\u200E\u206E\u202A\u200B\u200F\u206C\u206B\u206B\u206B\u206D\u202B\u206F\u206A\u206B\u206B\u200E\u206A\u206C\u200F\u200F\u206B\u200E\u202E\u200D\u200E\u202A\u202E[] \u200E\u206C\u206E\u206C\u200F\u202E\u200D\u206A\u206D\u200E\u206A\u206C\u202C\u200C\u202E\u206D\u202A\u200C\u200F\u200E\u202C\u206E\u206C\u200E\u206A\u200D\u200C\u202E\u206B\u206C\u202B\u206C\u206D\u206C\u202C\u200F\u200F\u200F\u206B\u200F\u202E;

			// Token: 0x0400001D RID: 29
			internal <Module>.\u202D\u206B\u206C\u202B\u200D\u200B\u206E\u202A\u200F\u200B\u202E\u202E\u206D\u200B\u206A\u200E\u206F\u200E\u206E\u200F\u202B\u206A\u206B\u206E\u200D\u202D\u200B\u206B\u206D\u200C\u200F\u202B\u206D\u206D\u200E\u200B\u202B\u206E\u200B\u202D\u202E \u202E\u206B\u206F\u200B\u206B\u202B\u206B\u202C\u206E\u206F\u200C\u206A\u200E\u202B\u202A\u206F\u206F\u206D\u200E\u200E\u200E\u202E\u206F\u206F\u200D\u206D\u200B\u206A\u202D\u200B\u202B\u206C\u200F\u200C\u200E\u202C\u206B\u202A\u200B\u202A\u202E;

			// Token: 0x0400001E RID: 30
			internal <Module>.\u202D\u206B\u206C\u202B\u200D\u200B\u206E\u202A\u200F\u200B\u202E\u202E\u206D\u200B\u206A\u200E\u206F\u200E\u206E\u200F\u202B\u206A\u206B\u206E\u200D\u202D\u200B\u206B\u206D\u200C\u200F\u202B\u206D\u206D\u200E\u200B\u202B\u206E\u200B\u202D\u202E \u200C\u200F\u202E\u200C\u200B\u202A\u200C\u202A\u200C\u206B\u202D\u200D\u200D\u202A\u206A\u206C\u206D\u202E\u206E\u206D\u206B\u206C\u202A\u202D\u200D\u200F\u206F\u202D\u202D\u206A\u206B\u200D\u202B\u206B\u202A\u200F\u200F\u200C\u206F\u206C\u202E;

			// Token: 0x0400001F RID: 31
			internal <Module>.\u206F\u206C\u206F\u206F\u200E\u202D\u206D\u206A\u202C\u206B\u206E\u202B\u206E\u206E\u200E\u206E\u202A\u200B\u200F\u206C\u206B\u206B\u206B\u206D\u202B\u206F\u206A\u206B\u206B\u200E\u206A\u206C\u200F\u200F\u206B\u200E\u202E\u200D\u200E\u202A\u202E \u206A\u200B\u200D\u206B\u206C\u200B\u206B\u206D\u206A\u202B\u200D\u202B\u200F\u200E\u200E\u202C\u200C\u202E\u200F\u206A\u202C\u206A\u206D\u200C\u202A\u206D\u206A\u206B\u202D\u200F\u202B\u200C\u202C\u202C\u202A\u206C\u206D\u200B\u206B\u200F\u202E;

			// Token: 0x04000020 RID: 32
			internal uint \u206D\u202C\u206C\u206D\u206C\u206F\u202C\u200E\u200D\u200B\u206D\u206B\u206C\u200F\u206E\u202B\u202C\u206D\u202D\u206B\u206B\u202B\u200E\u200B\u202C\u202C\u200B\u206B\u202C\u202B\u200F\u200B\u202C\u200C\u202B\u202C\u202C\u206D\u202A\u202A\u202E;
		}

		// Token: 0x02000007 RID: 7
		internal class \u202B\u202C\u202C\u206E\u206F\u206A\u200F\u206B\u200D\u206D\u200F\u200B\u202D\u206F\u200C\u200C\u202A\u206D\u202C\u206F\u206E\u200C\u202C\u202A\u206E\u202E\u202B\u206F\u206C\u200F\u206F\u200D\u200F\u202E\u206D\u202B\u202B\u200D\u200B\u202E\u202E
		{
			// Token: 0x06000027 RID: 39 RVA: 0x00007BBC File Offset: 0x00005FBC
			internal void \u206D\u206D\u206E\u200B\u202A\u206F\u200D\u200E\u200E\u200B\u200B\u200C\u200E\u200C\u200E\u206D\u200F\u206E\u200F\u202C\u206B\u206B\u200B\u206C\u200C\u200B\u200D\u202D\u206A\u202A\u206F\u202D\u206F\u206B\u206D\u202C\u200D\u202E\u200D\u200E\u202E(int, int)
			{
				/*
An exception occurred when decompiling this method (06000027)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Void <Module>/‎‍‏⁭‬‫‬​‎‏⁯‍⁮​‍⁬‍​‬​⁯‫‪‭‬‏⁭‪‭‮⁯‭⁭⁬​⁫⁫⁭⁭‏‮/‫‬‬⁮⁯⁪‏⁫‍⁭‏​‭⁯‌‌‪⁭‬⁯⁮‌‬‪⁮‮‫⁯⁬‏⁯‍‏‮⁭‫‫‍​‮‮::⁭⁭⁮​‪⁯‍‎‎​​‌‎‌‎⁭‏⁮‏‬⁫⁫​⁬‌​‍‭⁪‪⁯‭⁯⁫⁭‬‍‮‍‎‮(System.Int32,System.Int32)

 ---> System.OverflowException: Arithmetic operation resulted in an overflow.
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.StackSlot.ModifyStack(StackSlot[] stack, Int32 popCount, Int32 pushCount, ByteCode pushDefinition) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 47
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.StackAnalysis(MethodDef methodDef) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 387
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.Build(MethodDef methodDef, Boolean optimize, DecompilerContext context) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 271
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 112
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x06000028 RID: 40 RVA: 0x00007D40 File Offset: 0x00006140
			internal void \u200F\u200D\u200E\u206C\u200C\u206E\u206D\u200F\u200E\u202E\u206D\u200F\u206A\u202C\u200E\u202C\u202B\u206F\u200C\u206D\u200C\u202B\u202D\u206C\u206C\u200F\u206F\u206A\u202B\u206D\u200D\u206A\u202A\u200D\u206B\u202E\u202A\u206A\u200C\u202A\u202E()
			{
			}

			// Token: 0x06000029 RID: 41 RVA: 0x00007DE0 File Offset: 0x000061E0
			internal uint \u206D\u202C\u202A\u200B\u200D\u206A\u206F\u200D\u202D\u206B\u202C\u206A\u202A\u206B\u202C\u202A\u202B\u200D\u206E\u202B\u202D\u206C\u206D\u200C\u202E\u206D\u206F\u206E\u200F\u206B\u206D\u202D\u200C\u200C\u206C\u202A\u206C\u206A\u200C\u202D\u202E(uint, byte)
			{
			}

			// Token: 0x0600002A RID: 42 RVA: 0x00007E10 File Offset: 0x00006210
			internal byte \u206D\u206D\u206E\u200C\u202B\u206E\u200B\u206F\u202B\u206C\u206E\u200C\u202E\u202B\u206C\u206F\u206A\u200C\u200E\u206E\u202A\u206B\u200D\u206D\u200C\u200B\u200D\u200F\u206D\u206A\u200D\u200B\u206F\u202A\u202B\u200D\u206A\u206B\u202B\u206B\u202E(<Module>.\u206B\u202A\u202A\u206A\u200C\u200F\u202A\u206C\u200C\u202A\u200B\u200E\u206B\u202B\u202D\u200D\u206A\u202C\u200F\u202C\u202E\u202A\u200C\u206E\u200E\u202C\u202A\u206D\u202E\u200C\u202C\u202B\u206F\u202D\u206D\u200F\u202D\u200C\u200C\u206C\u202E, uint, byte)
			{
			}

			// Token: 0x0600002B RID: 43 RVA: 0x00007E38 File Offset: 0x00006238
			internal byte \u206C\u202B\u202E\u206D\u206E\u206A\u200D\u206D\u206C\u200E\u200C\u202C\u202D\u202E\u200B\u206B\u202E\u202D\u202E\u202C\u200C\u202E\u202A\u202A\u202C\u200E\u202A\u206D\u206E\u200C\u206E\u200F\u202D\u206D\u202B\u200E\u202B\u202B\u206D\u200D\u202E(<Module>.\u206B\u202A\u202A\u206A\u200C\u200F\u202A\u206C\u200C\u202A\u200B\u200E\u206B\u202B\u202D\u200D\u206A\u202C\u200F\u202C\u202E\u202A\u200C\u206E\u200E\u202C\u202A\u206D\u202E\u200C\u202C\u202B\u206F\u202D\u206D\u200F\u202D\u200C\u200C\u206C\u202E, uint, byte, byte)
			{
				/*
An exception occurred when decompiling this method (0600002B)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Byte <Module>/‎‍‏⁭‬‫‬​‎‏⁯‍⁮​‍⁬‍​‬​⁯‫‪‭‬‏⁭‪‭‮⁯‭⁭⁬​⁫⁫⁭⁭‏‮/‫‬‬⁮⁯⁪‏⁫‍⁭‏​‭⁯‌‌‪⁭‬⁯⁮‌‬‪⁮‮‫⁯⁬‏⁯‍‏‮⁭‫‫‍​‮‮::⁬‫‮⁭⁮⁪‍⁭⁬‎‌‬‭‮​⁫‮‭‮‬‌‮‪‪‬‎‪⁭⁮‌⁮‏‭⁭‫‎‫‫⁭‍‮(<Module>/⁫‪‪⁪‌‏‪⁬‌‪​‎⁫‫‭‍⁪‬‏‬‮‪‌⁮‎‬‪⁭‮‌‬‫⁯‭⁭‏‭‌‌⁬‮,System.UInt32,System.Byte,System.Byte)

 ---> System.OverflowException: Arithmetic operation resulted in an overflow.
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.StackSlot.ModifyStack(StackSlot[] stack, Int32 popCount, Int32 pushCount, ByteCode pushDefinition) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 47
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.StackAnalysis(MethodDef methodDef) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 387
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.Build(MethodDef methodDef, Boolean optimize, DecompilerContext context) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 271
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 112
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x0600002C RID: 44 RVA: 0x00006990 File Offset: 0x00004D90
			internal \u202B\u202C\u202C\u206E\u206F\u206A\u200F\u206B\u200D\u206D\u200F\u200B\u202D\u206F\u200C\u200C\u202A\u206D\u202C\u206F\u206E\u200C\u202C\u202A\u206E\u202E\u202B\u206F\u206C\u200F\u206F\u200D\u200F\u202E\u206D\u202B\u202B\u200D\u200B\u202E\u202E()
			{
				/*
An exception occurred when decompiling this method (0600002C)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Void <Module>/‎‍‏⁭‬‫‬​‎‏⁯‍⁮​‍⁬‍​‬​⁯‫‪‭‬‏⁭‪‭‮⁯‭⁭⁬​⁫⁫⁭⁭‏‮/‫‬‬⁮⁯⁪‏⁫‍⁭‏​‭⁯‌‌‪⁭‬⁯⁮‌‬‪⁮‮‫⁯⁬‏⁯‍‏‮⁭‫‫‍​‮‮::.ctor()

 ---> System.ArgumentOutOfRangeException: Non-negative number required. (Parameter 'length')
   at System.Array.Copy(Array sourceArray, Int32 sourceIndex, Array destinationArray, Int32 destinationIndex, Int32 length, Boolean reliable)
   at System.Array.Copy(Array sourceArray, Array destinationArray, Int32 length)
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.StackSlot.ModifyStack(StackSlot[] stack, Int32 popCount, Int32 pushCount, ByteCode pushDefinition) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 48
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.StackAnalysis(MethodDef methodDef) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 387
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.Build(MethodDef methodDef, Boolean optimize, DecompilerContext context) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 271
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 112
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x04000021 RID: 33
			internal <Module>.\u200E\u200D\u200F\u206D\u202C\u202B\u202C\u200B\u200E\u200F\u206F\u200D\u206E\u200B\u200D\u206C\u200D\u200B\u202C\u200B\u206F\u202B\u202A\u202D\u202C\u200F\u206D\u202A\u202D\u202E\u206F\u202D\u206D\u206C\u200B\u206B\u206B\u206D\u206D\u200F\u202E.\u202B\u202C\u202C\u206E\u206F\u206A\u200F\u206B\u200D\u206D\u200F\u200B\u202D\u206F\u200C\u200C\u202A\u206D\u202C\u206F\u206E\u200C\u202C\u202A\u206E\u202E\u202B\u206F\u206C\u200F\u206F\u200D\u200F\u202E\u206D\u202B\u202B\u200D\u200B\u202E\u202E.\u202B\u206E\u200F\u206B\u206A\u202C\u202C\u202C\u200E\u202D\u202E\u206E\u200B\u202E\u206A\u202D\u206E\u202B\u206E\u206F\u202C\u206F\u202D\u206E\u202B\u202C\u200F\u206C\u200C\u202C\u202B\u200C\u206A\u200E\u206C\u200C\u202D\u202A\u202B\u200D\u202E[] \u206D\u202B\u202C\u200C\u202A\u200F\u206F\u200F\u206C\u202A\u202A\u206B\u202B\u202A\u202C\u200B\u200F\u200F\u206C\u206A\u206C\u206B\u202A\u200E\u206C\u202D\u202A\u202B\u202D\u202C\u200F\u200D\u206F\u202A\u200B\u202E\u206B\u206B\u206B\u202E\u202E;

			// Token: 0x04000022 RID: 34
			internal int \u206A\u202D\u200B\u206A\u206B\u200B\u206C\u200C\u200D\u200D\u200F\u202B\u202C\u202D\u206F\u200B\u206B\u202B\u206C\u200D\u206A\u202E\u206F\u206E\u206E\u206E\u202C\u200C\u200E\u206E\u202E\u200E\u200E\u202D\u200C\u200E\u202A\u206F\u206D\u206D\u202E;

			// Token: 0x04000023 RID: 35
			internal int \u206F\u206F\u206D\u202D\u200B\u206E\u206D\u200E\u202A\u202A\u200F\u200B\u200C\u200B\u200D\u200B\u200E\u200B\u206C\u202D\u200B\u200C\u200C\u206A\u206A\u206A\u202B\u200F\u206B\u200D\u202B\u206D\u200C\u202B\u206A\u206F\u206C\u200B\u206F\u200D\u202E;

			// Token: 0x04000024 RID: 36
			internal uint \u202C\u200E\u206D\u206F\u200C\u200C\u202C\u206E\u206C\u200E\u202A\u200C\u200F\u202D\u202E\u206E\u202C\u206A\u206E\u200B\u202C\u200C\u200F\u202B\u202C\u200C\u200E\u202E\u200C\u202E\u206F\u206D\u202B\u200D\u200E\u200E\u202A\u200D\u206B\u200E\u202E;

			// Token: 0x02000008 RID: 8
			internal struct \u202B\u206E\u200F\u206B\u206A\u202C\u202C\u202C\u200E\u202D\u202E\u206E\u200B\u202E\u206A\u202D\u206E\u202B\u206E\u206F\u202C\u206F\u202D\u206E\u202B\u202C\u200F\u206C\u200C\u202C\u202B\u200C\u206A\u200E\u206C\u200C\u202D\u202A\u202B\u200D\u202E
			{
				// Token: 0x0600002D RID: 45 RVA: 0x00007E64 File Offset: 0x00006264
				internal void \u200C\u206E\u206D\u202C\u202C\u206B\u206B\u202C\u202A\u206E\u202B\u206B\u200B\u202D\u206D\u200D\u200D\u200E\u202C\u202B\u206F\u206E\u200D\u202D\u206D\u202A\u202A\u206E\u206B\u200B\u206C\u202B\u200C\u206D\u206B\u206B\u206B\u206C\u206A\u202C\u202E()
				{
				}

				// Token: 0x0600002E RID: 46 RVA: 0x00007E84 File Offset: 0x00006284
				internal void \u206E\u206B\u202B\u202A\u206C\u200D\u206F\u202C\u206F\u200E\u200D\u202B\u202E\u206A\u206D\u202B\u206B\u206E\u200C\u206C\u200E\u206D\u200B\u200B\u202C\u206F\u206F\u206D\u206A\u206A\u200F\u202A\u200D\u206B\u202A\u206C\u200B\u206A\u206E\u206F\u202E()
				{
					/*
An exception occurred when decompiling this method (0600002E)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Void <Module>/‎‍‏⁭‬‫‬​‎‏⁯‍⁮​‍⁬‍​‬​⁯‫‪‭‬‏⁭‪‭‮⁯‭⁭⁬​⁫⁫⁭⁭‏‮/‫‬‬⁮⁯⁪‏⁫‍⁭‏​‭⁯‌‌‪⁭‬⁯⁮‌‬‪⁮‮‫⁯⁬‏⁯‍‏‮⁭‫‫‍​‮‮/‫⁮‏⁫⁪‬‬‬‎‭‮⁮​‮⁪‭⁮‫⁮⁯‬⁯‭⁮‫‬‏⁬‌‬‫‌⁪‎⁬‌‭‪‫‍‮::⁮⁫‫‪⁬‍⁯‬⁯‎‍‫‮⁪⁭‫⁫⁮‌⁬‎⁭​​‬⁯⁯⁭⁪⁪‏‪‍⁫‪⁬​⁪⁮⁯‮()

 ---> System.ArgumentOutOfRangeException: Non-negative number required. (Parameter 'length')
   at System.Array.Copy(Array sourceArray, Int32 sourceIndex, Array destinationArray, Int32 destinationIndex, Int32 length, Boolean reliable)
   at System.Array.Copy(Array sourceArray, Array destinationArray, Int32 length)
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.StackSlot.ModifyStack(StackSlot[] stack, Int32 popCount, Int32 pushCount, ByteCode pushDefinition) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 48
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.StackAnalysis(MethodDef methodDef) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 387
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.Build(MethodDef methodDef, Boolean optimize, DecompilerContext context) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 271
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 112
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
				}

				// Token: 0x0600002F RID: 47 RVA: 0x00007F04 File Offset: 0x00006304
				internal byte \u206B\u200C\u200E\u202E\u200F\u206B\u200E\u206C\u206F\u206F\u202E\u202B\u206A\u200D\u206F\u206D\u200E\u202A\u206C\u206B\u200E\u200B\u202D\u206E\u202D\u202A\u206F\u202E\u202D\u200E\u200F\u200E\u202D\u202A\u202B\u206B\u206C\u200D\u202D\u202A\u202E(<Module>.\u206B\u202A\u202A\u206A\u200C\u200F\u202A\u206C\u200C\u202A\u200B\u200E\u206B\u202B\u202D\u200D\u206A\u202C\u200F\u202C\u202E\u202A\u200C\u206E\u200E\u202C\u202A\u206D\u202E\u200C\u202C\u202B\u206F\u202D\u206D\u200F\u202D\u200C\u200C\u206C\u202E)
				{
				}

				// Token: 0x06000030 RID: 48 RVA: 0x00007F7C File Offset: 0x0000637C
				internal byte \u202C\u202E\u202C\u206F\u206D\u202C\u200B\u206C\u202D\u200D\u206B\u206E\u202E\u206D\u202D\u206D\u202B\u200E\u200D\u202A\u202A\u202B\u206C\u206B\u202C\u200C\u200F\u206F\u200F\u206F\u202A\u206C\u206D\u206C\u206E\u202B\u200D\u200E\u206E\u206E\u202E(<Module>.\u206B\u202A\u202A\u206A\u200C\u200F\u202A\u206C\u200C\u202A\u200B\u200E\u206B\u202B\u202D\u200D\u206A\u202C\u200F\u202C\u202E\u202A\u200C\u206E\u200E\u202C\u202A\u206D\u202E\u200C\u202C\u202B\u206F\u202D\u206D\u200F\u202D\u200C\u200C\u206C\u202E, byte)
				{
					/*
An exception occurred when decompiling this method (06000030)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Byte <Module>/‎‍‏⁭‬‫‬​‎‏⁯‍⁮​‍⁬‍​‬​⁯‫‪‭‬‏⁭‪‭‮⁯‭⁭⁬​⁫⁫⁭⁭‏‮/‫‬‬⁮⁯⁪‏⁫‍⁭‏​‭⁯‌‌‪⁭‬⁯⁮‌‬‪⁮‮‫⁯⁬‏⁯‍‏‮⁭‫‫‍​‮‮/‫⁮‏⁫⁪‬‬‬‎‭‮⁮​‮⁪‭⁮‫⁮⁯‬⁯‭⁮‫‬‏⁬‌‬‫‌⁪‎⁬‌‭‪‫‍‮::‬‮‬⁯⁭‬​⁬‭‍⁫⁮‮⁭‭⁭‫‎‍‪‪‫⁬⁫‬‌‏⁯‏⁯‪⁬⁭⁬⁮‫‍‎⁮⁮‮(<Module>/⁫‪‪⁪‌‏‪⁬‌‪​‎⁫‫‭‍⁪‬‏‬‮‪‌⁮‎‬‪⁭‮‌‬‫⁯‭⁭‏‭‌‌⁬‮,System.Byte)

 ---> System.OverflowException: Arithmetic operation resulted in an overflow.
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.StackSlot.ModifyStack(StackSlot[] stack, Int32 popCount, Int32 pushCount, ByteCode pushDefinition) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 47
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.StackAnalysis(MethodDef methodDef) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 387
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.Build(MethodDef methodDef, Boolean optimize, DecompilerContext context) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 271
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 112
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
				}

				// Token: 0x04000025 RID: 37
				internal <Module>.\u202D\u206B\u206C\u202B\u200D\u200B\u206E\u202A\u200F\u200B\u202E\u202E\u206D\u200B\u206A\u200E\u206F\u200E\u206E\u200F\u202B\u206A\u206B\u206E\u200D\u202D\u200B\u206B\u206D\u200C\u200F\u202B\u206D\u206D\u200E\u200B\u202B\u206E\u200B\u202D\u202E[] \u202E\u206F\u200C\u202E\u206E\u206F\u202E\u200B\u202B\u202B\u206D\u200D\u202A\u202B\u202B\u206B\u202D\u202A\u200E\u206A\u206D\u206D\u200E\u200E\u200C\u200E\u206A\u202B\u206A\u206D\u206C\u200B\u206B\u200D\u202E\u206C\u202C\u202C\u206B\u202E\u202E;
			}
		}
	}

	// Token: 0x02000009 RID: 9
	internal class \u200B\u202E\u206D\u200E\u202C\u202A\u206D\u200F\u200E\u206E\u200D\u206E\u200C\u206E\u202A\u202A\u206E\u200D\u202D\u200C\u202E\u202A\u206A\u206B\u202C\u206C\u202C\u202E\u206A\u206C\u206F\u200D\u200B\u202E\u206A\u202C\u206D\u200B\u200B\u202D\u202E
	{
		// Token: 0x06000031 RID: 49 RVA: 0x000080C8 File Offset: 0x000064C8
		internal void \u202B\u200E\u206F\u202C\u206C\u200E\u206D\u206F\u200F\u200D\u202A\u202E\u202D\u200E\u202E\u206A\u202D\u206A\u202D\u206E\u202A\u202A\u206C\u206C\u206E\u206A\u206D\u200C\u206D\u202E\u206D\u202B\u206E\u200F\u202B\u206E\u202D\u206F\u200F\u200F\u202E(uint)
		{
			/*
An exception occurred when decompiling this method (06000031)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Void <Module>/​‮⁭‎‬‪⁭‏‎⁮‍⁮‌⁮‪‪⁮‍‭‌‮‪⁪⁫‬⁬‬‮⁪⁬⁯‍​‮⁪‬⁭​​‭‮::‫‎⁯‬⁬‎⁭⁯‏‍‪‮‭‎‮⁪‭⁪‭⁮‪‪⁬⁬⁮⁪⁭‌⁭‮⁭‫⁮‏‫⁮‭⁯‏‏‮(System.UInt32)

 ---> System.ArgumentOutOfRangeException: Non-negative number required. (Parameter 'length')
   at System.Array.Copy(Array sourceArray, Int32 sourceIndex, Array destinationArray, Int32 destinationIndex, Int32 length, Boolean reliable)
   at System.Array.Copy(Array sourceArray, Array destinationArray, Int32 length)
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.StackSlot.ModifyStack(StackSlot[] stack, Int32 popCount, Int32 pushCount, ByteCode pushDefinition) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 48
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.StackAnalysis(MethodDef methodDef) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 387
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.Build(MethodDef methodDef, Boolean optimize, DecompilerContext context) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 271
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 112
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00008164 File Offset: 0x00006564
		internal void \u206C\u206A\u200F\u202E\u206B\u206C\u202D\u206F\u200E\u202A\u200B\u202C\u206B\u202C\u200D\u206D\u206C\u206C\u202C\u200F\u206F\u200F\u200D\u206E\u202C\u206E\u202A\u206D\u206E\u200E\u202C\u206D\u206A\u202C\u200E\u200D\u202B\u200F\u206A\u206A\u202E(Stream, bool)
		{
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00008208 File Offset: 0x00006608
		internal void \u202D\u206D\u202B\u202B\u206C\u202D\u200E\u202E\u206C\u200E\u206E\u206B\u206C\u206A\u200E\u202D\u202B\u202B\u200F\u206D\u200D\u206B\u206D\u200C\u202A\u202B\u202A\u200E\u206B\u202B\u202B\u202D\u206B\u206C\u200B\u202B\u200D\u200D\u200C\u206B\u202E()
		{
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00008288 File Offset: 0x00006688
		internal void \u200C\u202D\u202E\u200D\u200C\u200F\u200B\u202C\u200C\u202C\u206E\u200C\u202B\u200C\u200C\u200E\u200D\u200E\u202E\u200F\u206D\u202D\u200F\u200C\u200C\u200C\u200B\u206C\u202B\u206C\u202E\u202A\u206B\u206B\u206A\u200B\u200F\u200F\u202A\u202E\u202E()
		{
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00008384 File Offset: 0x00006784
		internal void \u206B\u200B\u202C\u202D\u206E\u202E\u206C\u200C\u206C\u200D\u206A\u206D\u202B\u202A\u202E\u202A\u200F\u200B\u202A\u202B\u202C\u200E\u200D\u200D\u202A\u202D\u200B\u206E\u206A\u200C\u202C\u202D\u200B\u206A\u200F\u206B\u200B\u200B\u202A\u202D\u202E(uint, uint)
		{
		}

		// Token: 0x06000036 RID: 54 RVA: 0x000084E4 File Offset: 0x000068E4
		internal void \u202C\u202B\u202D\u206F\u200C\u200D\u200D\u202A\u206D\u206F\u202B\u206A\u200B\u202E\u206E\u200E\u206E\u200C\u202D\u200D\u200F\u202C\u200B\u206F\u202B\u202E\u200B\u206B\u202A\u202D\u202D\u200F\u206A\u206A\u200F\u200D\u206E\u202E\u202B\u206D\u202E(byte)
		{
			/*
An exception occurred when decompiling this method (06000036)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Void <Module>/​‮⁭‎‬‪⁭‏‎⁮‍⁮‌⁮‪‪⁮‍‭‌‮‪⁪⁫‬⁬‬‮⁪⁬⁯‍​‮⁪‬⁭​​‭‮::‬‫‭⁯‌‍‍‪⁭⁯‫⁪​‮⁮‎⁮‌‭‍‏‬​⁯‫‮​⁫‪‭‭‏⁪⁪‏‍⁮‮‫⁭‮(System.Byte)

 ---> System.ArgumentOutOfRangeException: Non-negative number required. (Parameter 'length')
   at System.Array.Copy(Array sourceArray, Int32 sourceIndex, Array destinationArray, Int32 destinationIndex, Int32 length, Boolean reliable)
   at System.Array.Copy(Array sourceArray, Array destinationArray, Int32 length)
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.StackSlot.ModifyStack(StackSlot[] stack, Int32 popCount, Int32 pushCount, ByteCode pushDefinition) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 48
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.StackAnalysis(MethodDef methodDef) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 387
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.Build(MethodDef methodDef, Boolean optimize, DecompilerContext context) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 271
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 112
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00008550 File Offset: 0x00006950
		internal byte \u206E\u206C\u200E\u206A\u202D\u206D\u206F\u200D\u202C\u200E\u206F\u206D\u206D\u200D\u206E\u206E\u200C\u206B\u206D\u202B\u206F\u206B\u206B\u200C\u202C\u206D\u206D\u206D\u202D\u202D\u200D\u206D\u206D\u206C\u200B\u202B\u202B\u202B\u200F\u206D\u202E(uint)
		{
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00006990 File Offset: 0x00004D90
		internal \u200B\u202E\u206D\u200E\u202C\u202A\u206D\u200F\u200E\u206E\u200D\u206E\u200C\u206E\u202A\u202A\u206E\u200D\u202D\u200C\u202E\u202A\u206A\u206B\u202C\u206C\u202C\u202E\u206A\u206C\u206F\u200D\u200B\u202E\u206A\u202C\u206D\u200B\u200B\u202D\u202E()
		{
			/*
An exception occurred when decompiling this method (06000038)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Void <Module>/​‮⁭‎‬‪⁭‏‎⁮‍⁮‌⁮‪‪⁮‍‭‌‮‪⁪⁫‬⁬‬‮⁪⁬⁯‍​‮⁪‬⁭​​‭‮::.ctor()

 ---> System.ArgumentOutOfRangeException: Non-negative number required. (Parameter 'length')
   at System.Array.Copy(Array sourceArray, Int32 sourceIndex, Array destinationArray, Int32 destinationIndex, Int32 length, Boolean reliable)
   at System.Array.Copy(Array sourceArray, Array destinationArray, Int32 length)
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.StackSlot.ModifyStack(StackSlot[] stack, Int32 popCount, Int32 pushCount, ByteCode pushDefinition) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 48
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.StackAnalysis(MethodDef methodDef) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 387
   at ICSharpCode.Decompiler.ILAst.ILAstBuilder.Build(MethodDef methodDef, Boolean optimize, DecompilerContext context) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstBuilder.cs:line 271
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 112
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
		}

		// Token: 0x04000026 RID: 38
		internal byte[] \u206A\u202C\u202E\u200C\u206A\u200D\u202C\u206F\u202B\u200D\u200B\u202C\u206D\u202A\u200C\u200F\u202E\u202D\u200D\u202A\u206C\u202A\u206C\u206B\u200E\u200B\u202D\u206C\u202A\u202D\u200F\u202C\u200C\u206C\u206B\u206A\u206C\u206B\u202B\u200C\u202E;

		// Token: 0x04000027 RID: 39
		internal uint \u202E\u202B\u206B\u202A\u202B\u206E\u202B\u202B\u202D\u206A\u206F\u202A\u206B\u200C\u206C\u200B\u200C\u200D\u200D\u202D\u200C\u202D\u200F\u202E\u206E\u200E\u202B\u200F\u202B\u206D\u206B\u200F\u200F\u206D\u202D\u200D\u202E\u206B\u202B\u202E;

		// Token: 0x04000028 RID: 40
		internal Stream \u202A\u206B\u206E\u202A\u202B\u202B\u202C\u200C\u200D\u200B\u202A\u200E\u206D\u206E\u200C\u200C\u206D\u202C\u200B\u202B\u202A\u206F\u200B\u200E\u206A\u202C\u202D\u200E\u206C\u200B\u202B\u200F\u202D\u206A\u200F\u202E\u202B\u200F\u206A\u202D\u202E;

		// Token: 0x04000029 RID: 41
		internal uint \u202E\u202C\u202B\u200B\u206F\u206D\u200C\u206C\u206C\u206B\u202A\u200B\u206C\u200E\u206F\u206F\u206A\u200E\u200E\u202D\u200B\u202A\u202C\u206D\u200D\u200F\u200D\u206E\u206C\u206F\u200B\u202A\u206A\u202A\u206D\u206F\u202B\u200D\u200B\u202C\u202E;

		// Token: 0x0400002A RID: 42
		internal uint \u200C\u206D\u206E\u200E\u202B\u206A\u200E\u206B\u200E\u202C\u206F\u200F\u202C\u200B\u200B\u202C\u200D\u200D\u202A\u200C\u200D\u200B\u200E\u206A\u206A\u202B\u206E\u206B\u200F\u206C\u206B\u200C\u200C\u200E\u200D\u200E\u200E\u202B\u200D\u202C\u202E;
	}

	// Token: 0x0200000A RID: 10
	internal struct \u206E\u200F\u206C\u200F\u200B\u206A\u206D\u202D\u206E\u206A\u202C\u202E\u206B\u200C\u202A\u206B\u202B\u200B\u200F\u202A\u200D\u202D\u202A\u200F\u202A\u202B\u206B\u206A\u200B\u200B\u202B\u200E\u202A\u206D\u200C\u202D\u202B\u206C\u206E\u200F\u202E
	{
		// Token: 0x06000039 RID: 57 RVA: 0x000085B4 File Offset: 0x000069B4
		internal void \u200B\u200D\u200E\u202A\u202E\u202A\u200C\u200C\u202E\u202A\u202C\u200B\u202D\u200E\u206F\u206E\u202C\u200E\u202B\u200C\u206F\u206C\u202E\u206D\u202C\u200E\u206C\u200C\u202C\u200E\u202C\u200D\u206F\u202E\u200C\u206E\u206D\u202E\u202C\u202C\u202E()
		{
		}

		// Token: 0x0600003A RID: 58 RVA: 0x000085C8 File Offset: 0x000069C8
		internal void \u202A\u206E\u200B\u206C\u200B\u206E\u206A\u202E\u200F\u202D\u202E\u202C\u206E\u202C\u206F\u202B\u202B\u202B\u202C\u200D\u200E\u206B\u206B\u206C\u200F\u200F\u202D\u206A\u206A\u202D\u200E\u206B\u200C\u206C\u206C\u206C\u202C\u200E\u206A\u206B\u202E()
		{
		}

		// Token: 0x0600003B RID: 59 RVA: 0x0000868C File Offset: 0x00006A8C
		internal void \u202C\u200F\u200D\u202D\u200B\u200C\u200C\u200B\u206C\u202D\u202A\u200E\u202A\u200B\u206E\u206B\u202E\u202A\u206B\u206C\u200C\u200C\u202C\u206A\u206C\u206C\u202B\u200B\u200D\u200E\u202A\u202A\u206C\u206E\u206C\u200E\u200E\u202A\u206F\u202D\u202E()
		{
		}

		// Token: 0x0600003C RID: 60 RVA: 0x000086B0 File Offset: 0x00006AB0
		internal void \u202D\u202D\u206D\u200D\u200F\u202D\u206F\u202C\u206A\u202A\u200D\u202E\u206B\u202B\u200C\u200E\u206D\u206D\u200C\u200B\u202C\u206D\u206B\u206F\u206C\u206C\u200C\u200F\u202A\u202C\u206B\u206E\u202C\u202B\u206A\u200E\u200E\u206F\u202C\u206B\u202E()
		{
		}

		// Token: 0x0600003D RID: 61 RVA: 0x000086D4 File Offset: 0x00006AD4
		internal void \u206E\u202A\u206D\u200F\u206C\u200E\u202D\u202B\u200B\u202C\u202E\u200D\u200B\u206E\u206C\u202C\u202C\u200E\u202C\u200F\u202C\u202A\u200B\u202E\u206F\u200D\u200B\u200E\u206B\u206E\u206A\u200B\u206B\u200F\u200E\u200F\u200B\u206C\u202A\u202E\u202E()
		{
		}

		// Token: 0x0600003E RID: 62 RVA: 0x000086F8 File Offset: 0x00006AF8
		internal bool \u206A\u200D\u206B\u206E\u206F\u202B\u202D\u202C\u206F\u200E\u200B\u202C\u206F\u206E\u200B\u206C\u206E\u206D\u200B\u200D\u202D\u206B\u202C\u206A\u200D\u200F\u200B\u206D\u200F\u200D\u206E\u206C\u200E\u200D\u200C\u200F\u206E\u200E\u200D\u200D\u202E()
		{
		}

		// Token: 0x0400002B RID: 43
		internal uint \u206D\u200B\u206C\u200B\u206E\u200D\u200E\u200D\u206A\u206D\u202D\u202D\u206C\u206D\u200E\u202C\u200F\u206F\u206A\u206F\u206F\u200B\u206E\u202B\u202C\u202D\u202B\u200F\u202D\u206D\u202C\u200C\u202A\u202C\u202E\u202B\u202C\u202E\u200D\u206F\u202E;
	}

	// Token: 0x0200000B RID: 11
	[StructLayout(LayoutKind.Explicit, Size = 5504)]
	internal struct \u202E\u200D\u200F\u202B\u206C\u200F\u202A\u200F\u200F\u200F\u202B\u200E\u206D\u206C\u206A\u200C\u202C\u202D\u202A\u200F\u206B\u206E\u206E\u200C\u200B\u202C\u206F\u206F\u206D\u206F\u200F\u200D\u200D\u206A\u206B\u202B\u206E\u200C\u202D\u206A\u202E
	{
	}
}
