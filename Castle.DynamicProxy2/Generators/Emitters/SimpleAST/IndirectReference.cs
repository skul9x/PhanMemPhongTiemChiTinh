using System;
using System.Reflection.Emit;

namespace Castle.DynamicProxy.Generators.Emitters.SimpleAST
{
	// Token: 0x02000014 RID: 20
	public class IndirectReference : TypeReference
	{
		// Token: 0x06000044 RID: 68 RVA: 0x00002808 File Offset: 0x00001808
		public IndirectReference(TypeReference byRefReference) : base(byRefReference, byRefReference.Type.GetElementType())
		{
			if (!byRefReference.Type.IsByRef)
			{
				throw new ArgumentException("Expected an IsByRef reference", "byRefReference");
			}
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00002839 File Offset: 0x00001839
		public static TypeReference WrapIfByRef(TypeReference reference)
		{
			if (!reference.Type.IsByRef)
			{
				return reference;
			}
			return new IndirectReference(reference);
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00002850 File Offset: 0x00001850
		public static TypeReference[] WrapIfByRef(TypeReference[] references)
		{
			TypeReference[] array = new TypeReference[references.Length];
			for (int i = 0; i < references.Length; i++)
			{
				array[i] = IndirectReference.WrapIfByRef(references[i]);
			}
			return array;
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00002880 File Offset: 0x00001880
		public override void LoadReference(ILGenerator gen)
		{
			OpCodeUtil.EmitLoadIndirectOpCodeForType(gen, base.Type);
		}

		// Token: 0x06000048 RID: 72 RVA: 0x0000288E File Offset: 0x0000188E
		public override void StoreReference(ILGenerator gen)
		{
			OpCodeUtil.EmitStoreIndirectOpCodeForType(gen, base.Type);
		}

		// Token: 0x06000049 RID: 73 RVA: 0x0000289C File Offset: 0x0000189C
		public override void LoadAddressOfReference(ILGenerator gen)
		{
		}
	}
}
