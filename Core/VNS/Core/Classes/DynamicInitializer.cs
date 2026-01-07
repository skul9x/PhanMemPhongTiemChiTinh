using System;
using System.Reflection;
using System.Reflection.Emit;
using VNS.Libs;

namespace VNS.Core.Classes
{
	// Token: 0x02000003 RID: 3
	public class DynamicInitializer
	{
		// Token: 0x06000004 RID: 4 RVA: 0x0000217E File Offset: 0x0000037E
		public DynamicInitializer()
		{
			Utility.InitSubSonic(new ConnectionSQL().KhoiTaoKetNoi(), "ORM");
		}

		// Token: 0x06000005 RID: 5 RVA: 0x000021A0 File Offset: 0x000003A0
		public V NewInstance<V>() where V : class
		{
			return this.ObjectGenerator(typeof(V)) as V;
		}

		// Token: 0x06000006 RID: 6 RVA: 0x000021CC File Offset: 0x000003CC
		private object ObjectGenerator(Type type)
		{
			ConstructorInfo constructor = type.GetConstructor(Type.EmptyTypes);
			DynamicMethod dynamicMethod = new DynamicMethod(string.Empty, type, new Type[0], constructor.DeclaringType);
			ILGenerator ilgenerator = dynamicMethod.GetILGenerator();
			ilgenerator.DeclareLocal(constructor.DeclaringType);
			ilgenerator.Emit(OpCodes.Newobj, constructor);
			ilgenerator.Emit(OpCodes.Stloc_0);
			ilgenerator.Emit(OpCodes.Ldloc_0);
			ilgenerator.Emit(OpCodes.Ret);
			Func<object> func = (Func<object>)dynamicMethod.CreateDelegate(typeof(Func<object>));
			return func();
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00002268 File Offset: 0x00000468
		public object NewInstance(Type type)
		{
			return this.ObjectGenerator(type);
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00002284 File Offset: 0x00000484
		public object CreateInstance(Type type, object[] thamso)
		{
			return Activator.CreateInstance(type, thamso);
		}
	}
}
