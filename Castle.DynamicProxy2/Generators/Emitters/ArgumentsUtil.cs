using System;
using System.Reflection;
using System.Reflection.Emit;
using Castle.DynamicProxy.Generators.Emitters.SimpleAST;

namespace Castle.DynamicProxy.Generators.Emitters
{
	// Token: 0x02000027 RID: 39
	public abstract class ArgumentsUtil
	{
		// Token: 0x0600009F RID: 159 RVA: 0x00003524 File Offset: 0x00002524
		public static void EmitLoadOwnerAndReference(Reference reference, ILGenerator il)
		{
			if (reference == null)
			{
				return;
			}
			ArgumentsUtil.EmitLoadOwnerAndReference(reference.OwnerReference, il);
			reference.LoadReference(il);
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x00003540 File Offset: 0x00002540
		public static void InitializeArgumentsByPosition(ArgumentReference[] args, bool isStatic)
		{
			int num = isStatic ? 0 : 1;
			for (int i = 0; i < args.Length; i++)
			{
				args[i].Position = i + num;
			}
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x00003570 File Offset: 0x00002570
		public static Type[] InitializeAndConvert(ArgumentReference[] args)
		{
			Type[] array = new Type[args.Length];
			for (int i = 0; i < args.Length; i++)
			{
				args[i].Position = i + 1;
				array[i] = args[i].Type;
			}
			return array;
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x000035AC File Offset: 0x000025AC
		public static ArgumentReference[] ConvertToArgumentReference(Type[] args)
		{
			ArgumentReference[] array = new ArgumentReference[args.Length];
			for (int i = 0; i < args.Length; i++)
			{
				array[i] = new ArgumentReference(args[i]);
			}
			return array;
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x000035DC File Offset: 0x000025DC
		public static ArgumentReference[] ConvertToArgumentReference(ParameterInfo[] args)
		{
			ArgumentReference[] array = new ArgumentReference[args.Length];
			for (int i = 0; i < args.Length; i++)
			{
				array[i] = new ArgumentReference(args[i].ParameterType);
			}
			return array;
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x00003614 File Offset: 0x00002614
		public static Expression[] ConvertArgumentReferenceToExpression(ArgumentReference[] args)
		{
			Expression[] array = new Expression[args.Length];
			for (int i = 0; i < args.Length; i++)
			{
				array[i] = args[i].ToExpression();
			}
			return array;
		}
	}
}
