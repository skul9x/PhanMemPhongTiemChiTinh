using System;
using System.Collections;
using System.Threading;
using Castle.Core;
using Castle.Core.Configuration;

namespace Castle.MicroKernel.SubSystems.Conversion
{
	// Token: 0x0200007E RID: 126
	[Serializable]
	public class DefaultConversionManager : AbstractSubSystem, IConversionManager, ITypeConverter, ISubSystem, ITypeConverterContext
	{
		// Token: 0x0600024B RID: 587 RVA: 0x00008EC7 File Offset: 0x00007EC7
		public DefaultConversionManager()
		{
			this.converters = new ArrayList();
			this.standAloneConverters = new ArrayList();
			this.InitDefaultConverters();
		}

		// Token: 0x0600024C RID: 588 RVA: 0x00008EEC File Offset: 0x00007EEC
		protected virtual void InitDefaultConverters()
		{
			this.Add(new PrimitiveConverter());
			this.Add(new TimeSpanConverter());
			this.Add(new TypeNameConverter());
			this.Add(new EnumConverter());
			this.Add(new ListConverter());
			this.Add(new DictionaryConverter());
			this.Add(new GenericDictionaryConverter());
			this.Add(new GenericListConverter());
			this.Add(new ArrayConverter());
			this.Add(new ComponentConverter());
			this.Add(new AttributeAwareConverter());
		}

		// Token: 0x0600024D RID: 589 RVA: 0x00008F72 File Offset: 0x00007F72
		public void Add(ITypeConverter converter)
		{
			converter.Context = this;
			this.converters.Add(converter);
			if (!(converter is IKernelDependentConverter))
			{
				this.standAloneConverters.Add(converter);
			}
		}

		// Token: 0x0600024E RID: 590 RVA: 0x00008FA0 File Offset: 0x00007FA0
		public bool IsSupportedAndPrimitiveType(Type type)
		{
			foreach (object obj in this.standAloneConverters)
			{
				ITypeConverter typeConverter = (ITypeConverter)obj;
				if (typeConverter.CanHandleType(type))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x0600024F RID: 591 RVA: 0x00009004 File Offset: 0x00008004
		// (set) Token: 0x06000250 RID: 592 RVA: 0x00009007 File Offset: 0x00008007
		public ITypeConverterContext Context
		{
			get
			{
				return this;
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x06000251 RID: 593 RVA: 0x00009010 File Offset: 0x00008010
		public bool CanHandleType(Type type)
		{
			foreach (object obj in this.converters)
			{
				ITypeConverter typeConverter = (ITypeConverter)obj;
				if (typeConverter.CanHandleType(type))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000252 RID: 594 RVA: 0x00009074 File Offset: 0x00008074
		public bool CanHandleType(Type type, IConfiguration configuration)
		{
			foreach (object obj in this.converters)
			{
				ITypeConverter typeConverter = (ITypeConverter)obj;
				if (typeConverter.CanHandleType(type, configuration))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000253 RID: 595 RVA: 0x000090D8 File Offset: 0x000080D8
		public object PerformConversion(string value, Type targetType)
		{
			foreach (object obj in this.converters)
			{
				ITypeConverter typeConverter = (ITypeConverter)obj;
				if (typeConverter.CanHandleType(targetType))
				{
					return typeConverter.PerformConversion(value, targetType);
				}
			}
			string message = string.Format("No converter registered to handle the type {0}", targetType.FullName);
			throw new ConverterException(message);
		}

		// Token: 0x06000254 RID: 596 RVA: 0x0000915C File Offset: 0x0000815C
		public object PerformConversion(IConfiguration configuration, Type targetType)
		{
			foreach (object obj in this.converters)
			{
				ITypeConverter typeConverter = (ITypeConverter)obj;
				if (typeConverter.CanHandleType(targetType, configuration))
				{
					return typeConverter.PerformConversion(configuration, targetType);
				}
			}
			string message = string.Format("No converter registered to handle the type {0}", targetType.FullName);
			throw new ConverterException(message);
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000255 RID: 597 RVA: 0x000091E0 File Offset: 0x000081E0
		IKernel ITypeConverterContext.Kernel
		{
			get
			{
				return base.Kernel;
			}
		}

		// Token: 0x06000256 RID: 598 RVA: 0x000091E8 File Offset: 0x000081E8
		public void PushModel(ComponentModel model)
		{
			this.CurrentStack.Push(model);
		}

		// Token: 0x06000257 RID: 599 RVA: 0x000091F6 File Offset: 0x000081F6
		public void PopModel()
		{
			this.CurrentStack.Pop();
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x06000258 RID: 600 RVA: 0x00009204 File Offset: 0x00008204
		public ComponentModel CurrentModel
		{
			get
			{
				if (this.CurrentStack.Count == 0)
				{
					return null;
				}
				return (ComponentModel)this.CurrentStack.Peek();
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x06000259 RID: 601 RVA: 0x00009225 File Offset: 0x00008225
		public ITypeConverter Composition
		{
			get
			{
				return this;
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x0600025A RID: 602 RVA: 0x00009228 File Offset: 0x00008228
		private Stack CurrentStack
		{
			get
			{
				Stack stack = (Stack)Thread.GetData(DefaultConversionManager.slot);
				if (stack == null)
				{
					stack = new Stack();
					Thread.SetData(DefaultConversionManager.slot, stack);
				}
				return stack;
			}
		}

		// Token: 0x04000083 RID: 131
		private static LocalDataStoreSlot slot = Thread.AllocateDataSlot();

		// Token: 0x04000084 RID: 132
		private IList converters;

		// Token: 0x04000085 RID: 133
		private IList standAloneConverters;
	}
}
