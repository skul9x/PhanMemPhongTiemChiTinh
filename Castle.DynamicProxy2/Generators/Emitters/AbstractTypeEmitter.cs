using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using Castle.DynamicProxy.Generators.Emitters.SimpleAST;

namespace Castle.DynamicProxy.Generators.Emitters
{
	// Token: 0x02000026 RID: 38
	public abstract class AbstractTypeEmitter
	{
		// Token: 0x0600007F RID: 127 RVA: 0x00002FA8 File Offset: 0x00001FA8
		public AbstractTypeEmitter(TypeBuilder typeBuilder)
		{
			this.typebuilder = typeBuilder;
			this.nested = new NestedClassCollection();
			this.methods = new MethodCollection();
			this.constructors = new ConstructorCollection();
			this.properties = new PropertiesCollection();
			this.events = new EventCollection();
			this.name2GenericType = new Dictionary<string, GenericTypeParameterBuilder>();
		}

		// Token: 0x06000080 RID: 128 RVA: 0x00003004 File Offset: 0x00002004
		public bool IsGenericArgument(string genericArgumentName)
		{
			return this.name2GenericType.ContainsKey(genericArgumentName);
		}

		// Token: 0x06000081 RID: 129 RVA: 0x00003012 File Offset: 0x00002012
		public Type GetGenericArgument(string genericArgumentName)
		{
			return this.name2GenericType[genericArgumentName];
		}

		// Token: 0x06000082 RID: 130 RVA: 0x00003020 File Offset: 0x00002020
		public Type[] GetGenericArgumentsFor(Type genericType)
		{
			ArrayList arrayList = new ArrayList();
			foreach (Type type in genericType.GetGenericArguments())
			{
				if (type.IsGenericParameter)
				{
					arrayList.Add(this.name2GenericType[type.Name]);
				}
				else
				{
					arrayList.Add(type);
				}
			}
			return (Type[])arrayList.ToArray(typeof(Type));
		}

		// Token: 0x06000083 RID: 131 RVA: 0x0000308C File Offset: 0x0000208C
		public Type[] GetGenericArgumentsFor(MethodInfo genericMethod)
		{
			List<Type> list = new List<Type>();
			foreach (Type type in genericMethod.GetGenericArguments())
			{
				list.Add(this.name2GenericType[type.Name]);
			}
			return list.ToArray();
		}

		// Token: 0x06000084 RID: 132 RVA: 0x000030D5 File Offset: 0x000020D5
		public void CreateDefaultConstructor()
		{
			this.constructors.Add(new ConstructorEmitter(this, new ArgumentReference[0]));
		}

		// Token: 0x06000085 RID: 133 RVA: 0x000030F0 File Offset: 0x000020F0
		public ConstructorEmitter CreateConstructor(params ArgumentReference[] arguments)
		{
			ConstructorEmitter constructorEmitter = new ConstructorEmitter(this, arguments);
			this.constructors.Add(constructorEmitter);
			return constructorEmitter;
		}

		// Token: 0x06000086 RID: 134 RVA: 0x00003114 File Offset: 0x00002114
		public ConstructorEmitter CreateTypeConstructor()
		{
			ConstructorEmitter constructorEmitter = new TypeConstructorEmitter(this);
			this.constructors.Add(constructorEmitter);
			return constructorEmitter;
		}

		// Token: 0x06000087 RID: 135 RVA: 0x00003138 File Offset: 0x00002138
		public MethodEmitter CreateMethod(string name, MethodAttributes attributes)
		{
			MethodEmitter methodEmitter = new MethodEmitter(this, name, attributes);
			this.methods.Add(methodEmitter);
			return methodEmitter;
		}

		// Token: 0x06000088 RID: 136 RVA: 0x0000315B File Offset: 0x0000215B
		public MethodEmitter CreateMethod(string name, MethodAttributes attrs, Type returnType)
		{
			return this.CreateMethod(name, attrs, returnType, new Type[0]);
		}

		// Token: 0x06000089 RID: 137 RVA: 0x0000316C File Offset: 0x0000216C
		public MethodEmitter CreateMethod(string name, MethodAttributes attrs, Type returnType, params Type[] argumentTypes)
		{
			MethodEmitter methodEmitter = new MethodEmitter(this, name, attrs, returnType, argumentTypes);
			this.methods.Add(methodEmitter);
			return methodEmitter;
		}

		// Token: 0x0600008A RID: 138 RVA: 0x00003194 File Offset: 0x00002194
		public MethodEmitter CreateMethod(string name, Type returnType, params ArgumentReference[] argumentReferences)
		{
			Type[] argumentTypes = ArgumentsUtil.InitializeAndConvert(argumentReferences);
			return this.CreateMethod(name, MethodAttributes.FamANDAssem | MethodAttributes.Family | MethodAttributes.Virtual | MethodAttributes.HideBySig, returnType, argumentTypes);
		}

		// Token: 0x0600008B RID: 139 RVA: 0x000031B8 File Offset: 0x000021B8
		public MethodEmitter CreateMethod(string name, MethodAttributes attrs, Type returnType, params ArgumentReference[] argumentReferences)
		{
			Type[] argumentTypes = ArgumentsUtil.InitializeAndConvert(argumentReferences);
			return this.CreateMethod(name, attrs, returnType, argumentTypes);
		}

		// Token: 0x0600008C RID: 140 RVA: 0x000031D8 File Offset: 0x000021D8
		public FieldReference CreateStaticField(string name, Type fieldType)
		{
			FieldAttributes attributes = FieldAttributes.FamANDAssem | FieldAttributes.Family | FieldAttributes.Static;
			FieldBuilder fieldbuilder = this.typebuilder.DefineField(name, fieldType, attributes);
			return new FieldReference(fieldbuilder);
		}

		// Token: 0x0600008D RID: 141 RVA: 0x000031FD File Offset: 0x000021FD
		public FieldReference CreateField(string name, Type fieldType)
		{
			return this.CreateField(name, fieldType, true);
		}

		// Token: 0x0600008E RID: 142 RVA: 0x00003208 File Offset: 0x00002208
		public FieldReference CreateField(string name, Type fieldType, bool serializable)
		{
			FieldAttributes fieldAttributes = FieldAttributes.Public;
			if (!serializable)
			{
				fieldAttributes |= FieldAttributes.NotSerialized;
			}
			FieldBuilder fieldbuilder = this.typebuilder.DefineField(name, fieldType, fieldAttributes);
			return new FieldReference(fieldbuilder);
		}

		// Token: 0x0600008F RID: 143 RVA: 0x00003238 File Offset: 0x00002238
		public PropertyEmitter CreateProperty(string name, PropertyAttributes attributes, Type propertyType)
		{
			PropertyEmitter propertyEmitter = new PropertyEmitter(this, name, attributes, propertyType);
			this.properties.Add(propertyEmitter);
			return propertyEmitter;
		}

		// Token: 0x06000090 RID: 144 RVA: 0x0000325C File Offset: 0x0000225C
		public EventEmitter CreateEvent(string name, EventAttributes atts, Type type)
		{
			EventEmitter eventEmitter = new EventEmitter(this, name, atts, type);
			this.events.Add(eventEmitter);
			return eventEmitter;
		}

		// Token: 0x06000091 RID: 145 RVA: 0x00003280 File Offset: 0x00002280
		public void DefineCustomAttribute(Attribute attribute)
		{
			CustomAttributeBuilder customAttributeBuilder = CustomAttributeUtil.CreateCustomAttribute(attribute);
			if (customAttributeBuilder == null)
			{
				return;
			}
			this.typebuilder.SetCustomAttribute(customAttributeBuilder);
		}

		// Token: 0x06000092 RID: 146 RVA: 0x000032A4 File Offset: 0x000022A4
		public void DefineCustomAttributeFor(FieldReference field, Attribute attribute)
		{
			CustomAttributeBuilder customAttributeBuilder = CustomAttributeUtil.CreateCustomAttribute(attribute);
			if (customAttributeBuilder == null)
			{
				return;
			}
			field.Reference.SetCustomAttribute(customAttributeBuilder);
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000093 RID: 147 RVA: 0x000032C8 File Offset: 0x000022C8
		public ConstructorCollection Constructors
		{
			get
			{
				return this.constructors;
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000094 RID: 148 RVA: 0x000032D0 File Offset: 0x000022D0
		public MethodCollection Methods
		{
			get
			{
				return this.methods;
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000095 RID: 149 RVA: 0x000032D8 File Offset: 0x000022D8
		public PropertiesCollection Properties
		{
			get
			{
				return this.properties;
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000096 RID: 150 RVA: 0x000032E0 File Offset: 0x000022E0
		public EventCollection Events
		{
			get
			{
				return this.events;
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000097 RID: 151 RVA: 0x000032E8 File Offset: 0x000022E8
		public NestedClassCollection Nested
		{
			get
			{
				return this.nested;
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000098 RID: 152 RVA: 0x000032F0 File Offset: 0x000022F0
		public TypeBuilder TypeBuilder
		{
			get
			{
				return this.typebuilder;
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000099 RID: 153 RVA: 0x000032F8 File Offset: 0x000022F8
		internal Type BaseType
		{
			get
			{
				return this.TypeBuilder.BaseType;
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600009A RID: 154 RVA: 0x00003305 File Offset: 0x00002305
		public GenericTypeParameterBuilder[] GenericTypeParams
		{
			get
			{
				return this.genericTypeParams;
			}
		}

		// Token: 0x0600009B RID: 155 RVA: 0x0000330D File Offset: 0x0000230D
		public void SetGenericTypeParameters(GenericTypeParameterBuilder[] genericTypeParameterBuilders)
		{
			this.genericTypeParams = genericTypeParameterBuilders;
		}

		// Token: 0x0600009C RID: 156 RVA: 0x00003316 File Offset: 0x00002316
		public void CreateGenericParameters(Type[] genericArguments)
		{
			if (this.genericTypeParams != null)
			{
				throw new ApplicationException("CreateGenericParameters: cannot invoke me twice");
			}
			this.SetGenericTypeParameters(GenericUtil.DefineGenericArguments(genericArguments, this.typebuilder, this.name2GenericType));
		}

		// Token: 0x0600009D RID: 157 RVA: 0x00003344 File Offset: 0x00002344
		public virtual Type BuildType()
		{
			this.EnsureBuildersAreInAValidState();
			Type result = this.typebuilder.CreateType();
			foreach (object obj in this.nested)
			{
				NestedClassEmitter nestedClassEmitter = (NestedClassEmitter)obj;
				nestedClassEmitter.BuildType();
			}
			return result;
		}

		// Token: 0x0600009E RID: 158 RVA: 0x000033B0 File Offset: 0x000023B0
		protected virtual void EnsureBuildersAreInAValidState()
		{
			if (this.constructors.Count == 0)
			{
				this.CreateDefaultConstructor();
			}
			foreach (object obj in this.properties)
			{
				IMemberEmitter memberEmitter = (IMemberEmitter)obj;
				memberEmitter.EnsureValidCodeBlock();
				memberEmitter.Generate();
			}
			foreach (object obj2 in this.events)
			{
				IMemberEmitter memberEmitter2 = (IMemberEmitter)obj2;
				memberEmitter2.EnsureValidCodeBlock();
				memberEmitter2.Generate();
			}
			foreach (object obj3 in this.constructors)
			{
				IMemberEmitter memberEmitter3 = (IMemberEmitter)obj3;
				memberEmitter3.EnsureValidCodeBlock();
				memberEmitter3.Generate();
			}
			foreach (object obj4 in this.methods)
			{
				IMemberEmitter memberEmitter4 = (IMemberEmitter)obj4;
				memberEmitter4.EnsureValidCodeBlock();
				memberEmitter4.Generate();
			}
		}

		// Token: 0x04000037 RID: 55
		private readonly TypeBuilder typebuilder;

		// Token: 0x04000038 RID: 56
		private readonly ConstructorCollection constructors;

		// Token: 0x04000039 RID: 57
		private readonly MethodCollection methods;

		// Token: 0x0400003A RID: 58
		private readonly PropertiesCollection properties;

		// Token: 0x0400003B RID: 59
		private readonly EventCollection events;

		// Token: 0x0400003C RID: 60
		private readonly NestedClassCollection nested;

		// Token: 0x0400003D RID: 61
		private readonly Dictionary<string, GenericTypeParameterBuilder> name2GenericType;

		// Token: 0x0400003E RID: 62
		private GenericTypeParameterBuilder[] genericTypeParams;
	}
}
