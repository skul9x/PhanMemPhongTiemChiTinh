using System;
using System.Reflection;
using System.Runtime.Serialization;
using Castle.Core.Interceptor;
using Castle.DynamicProxy.Generators;

namespace Castle.DynamicProxy.Serialization
{
	// Token: 0x0200004C RID: 76
	[Serializable]
	public class ProxyObjectReference : IObjectReference, ISerializable, IDeserializationCallback
	{
		// Token: 0x06000198 RID: 408 RVA: 0x00008D96 File Offset: 0x00007D96
		public static void ResetScope()
		{
			ProxyObjectReference._scope = new ModuleScope();
		}

		// Token: 0x06000199 RID: 409 RVA: 0x00008DA4 File Offset: 0x00007DA4
		protected ProxyObjectReference(SerializationInfo info, StreamingContext context)
		{
			this._info = info;
			this._context = context;
			this._baseType = this.DeserializeTypeFromString("__baseType");
			string[] array = (string[])info.GetValue("__interfaces", typeof(string[]));
			this._interfaces = new Type[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				this._interfaces[i] = Type.GetType(array[i]);
			}
			this._proxyGenerationOptions = (ProxyGenerationOptions)info.GetValue("__proxyGenerationOptions", typeof(ProxyGenerationOptions));
			this._proxy = this.RecreateProxy();
		}

		// Token: 0x0600019A RID: 410 RVA: 0x00008E49 File Offset: 0x00007E49
		private Type DeserializeTypeFromString(string key)
		{
			return Type.GetType(this._info.GetString(key), true, false);
		}

		// Token: 0x0600019B RID: 411 RVA: 0x00008E5E File Offset: 0x00007E5E
		protected virtual object RecreateProxy()
		{
			if (this._baseType == typeof(object))
			{
				this._isInterfaceProxy = true;
				return this.RecreateInterfaceProxy();
			}
			this._isInterfaceProxy = false;
			return this.RecreateClassProxy();
		}

		// Token: 0x0600019C RID: 412 RVA: 0x00008E90 File Offset: 0x00007E90
		public object RecreateInterfaceProxy()
		{
			InterfaceGeneratorType @int = (InterfaceGeneratorType)this._info.GetInt32("__interface_generator_type");
			Type theInterface = this.DeserializeTypeFromString("__theInterface");
			Type proxyTargetType = this.DeserializeTypeFromString("__targetFieldType");
			InterfaceProxyWithTargetGenerator interfaceProxyWithTargetGenerator;
			switch (@int)
			{
			case InterfaceGeneratorType.WithTarget:
				interfaceProxyWithTargetGenerator = new InterfaceProxyWithTargetGenerator(ProxyObjectReference._scope, theInterface);
				break;
			case InterfaceGeneratorType.WithoutTarget:
				interfaceProxyWithTargetGenerator = new InterfaceProxyWithoutTargetGenerator(ProxyObjectReference._scope, theInterface);
				break;
			case InterfaceGeneratorType.WithTargetInterface:
				interfaceProxyWithTargetGenerator = new InterfaceProxyWithTargetInterfaceGenerator(ProxyObjectReference._scope, theInterface);
				break;
			default:
				throw new InvalidOperationException(string.Format("Got value {0} for the interface generator type, which is not known for the purpose of serialization.", @int));
			}
			Type type = interfaceProxyWithTargetGenerator.GenerateCode(proxyTargetType, this._interfaces, this._proxyGenerationOptions);
			return FormatterServices.GetSafeUninitializedObject(type);
		}

		// Token: 0x0600019D RID: 413 RVA: 0x00008F3C File Offset: 0x00007F3C
		public object RecreateClassProxy()
		{
			this._delegateToBase = this._info.GetBoolean("__delegateToBase");
			ClassProxyGenerator classProxyGenerator = new ClassProxyGenerator(ProxyObjectReference._scope, this._baseType);
			Type type = classProxyGenerator.GenerateCode(this._interfaces, this._proxyGenerationOptions);
			if (this._delegateToBase)
			{
				return Activator.CreateInstance(type, new object[]
				{
					this._info,
					this._context
				});
			}
			return FormatterServices.GetSafeUninitializedObject(type);
		}

		// Token: 0x0600019E RID: 414 RVA: 0x00008FB7 File Offset: 0x00007FB7
		protected void InvokeCallback(object target)
		{
			if (target is IDeserializationCallback)
			{
				(target as IDeserializationCallback).OnDeserialization(this);
			}
		}

		// Token: 0x0600019F RID: 415 RVA: 0x00008FCD File Offset: 0x00007FCD
		public object GetRealObject(StreamingContext context)
		{
			return this._proxy;
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x00008FD5 File Offset: 0x00007FD5
		public void GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x00008FD8 File Offset: 0x00007FD8
		public void OnDeserialization(object sender)
		{
			IInterceptor[] interceptors = (IInterceptor[])this._info.GetValue("__interceptors", typeof(IInterceptor[]));
			this.SetInterceptors(interceptors);
			if (this._isInterfaceProxy)
			{
				object value = this._info.GetValue("__target", typeof(object));
				this.SetTarget(value);
			}
			else if (!this._delegateToBase)
			{
				object[] data = (object[])this._info.GetValue("__data", typeof(object[]));
				MemberInfo[] serializableMembers = FormatterServices.GetSerializableMembers(this._baseType);
				FormatterServices.PopulateObjectMembers(this._proxy, serializableMembers, data);
			}
			this.InvokeCallback(this._proxy);
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x00009088 File Offset: 0x00008088
		private void SetTarget(object target)
		{
			FieldInfo field = this._proxy.GetType().GetField("__target");
			if (field == null)
			{
				throw new SerializationException("The SerializationInfo specifies an invalid interface proxy type, which has no __target field.");
			}
			field.SetValue(this._proxy, target);
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x000090C8 File Offset: 0x000080C8
		private void SetInterceptors(IInterceptor[] interceptors)
		{
			FieldInfo field = this._proxy.GetType().GetField("__interceptors");
			if (field == null)
			{
				throw new SerializationException("The SerializationInfo specifies an invalid proxy type, which has no __interceptors field.");
			}
			field.SetValue(this._proxy, interceptors);
		}

		// Token: 0x0400008A RID: 138
		private static ModuleScope _scope = new ModuleScope();

		// Token: 0x0400008B RID: 139
		private readonly SerializationInfo _info;

		// Token: 0x0400008C RID: 140
		private readonly StreamingContext _context;

		// Token: 0x0400008D RID: 141
		private readonly Type _baseType;

		// Token: 0x0400008E RID: 142
		private readonly Type[] _interfaces;

		// Token: 0x0400008F RID: 143
		private readonly object _proxy;

		// Token: 0x04000090 RID: 144
		private readonly ProxyGenerationOptions _proxyGenerationOptions;

		// Token: 0x04000091 RID: 145
		private bool _isInterfaceProxy;

		// Token: 0x04000092 RID: 146
		private bool _delegateToBase;
	}
}
