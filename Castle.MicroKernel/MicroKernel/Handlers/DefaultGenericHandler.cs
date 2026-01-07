using System;
using System.Collections.Generic;
using Castle.Core;

namespace Castle.MicroKernel.Handlers
{
	// Token: 0x02000031 RID: 49
	[Serializable]
	public class DefaultGenericHandler : AbstractHandler
	{
		// Token: 0x060000F2 RID: 242 RVA: 0x00005599 File Offset: 0x00004599
		public DefaultGenericHandler(ComponentModel model) : base(model)
		{
			this.type2SubHandler = new Dictionary<Type, IHandler>();
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x000055B0 File Offset: 0x000045B0
		public override object Resolve(CreationContext context)
		{
			Type genericType = base.ComponentModel.Implementation.MakeGenericType(context.GenericArguments);
			IHandler subHandler = this.GetSubHandler(context, genericType);
			object result;
			using (context.ResolvingHandler(this))
			{
				result = subHandler.Resolve(context);
			}
			return result;
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x0000560C File Offset: 0x0000460C
		public override void Release(object instance)
		{
			IHandler subHandler = this.GetSubHandler(CreationContext.Empty, instance.GetType());
			subHandler.Release(instance);
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x00005634 File Offset: 0x00004634
		protected IHandler GetSubHandler(CreationContext context, Type genericType)
		{
			IHandler result;
			lock (this.type2SubHandler)
			{
				IHandler handler;
				if (this.type2SubHandler.ContainsKey(genericType))
				{
					handler = this.type2SubHandler[genericType];
				}
				else
				{
					Type service = base.ComponentModel.Service.MakeGenericType(context.GenericArguments);
					ComponentModel componentModel = base.Kernel.ComponentModelBuilder.BuildModel(base.ComponentModel.Name, service, genericType, null);
					componentModel.ExtendedProperties["skip.registration"] = true;
					base.Kernel.AddCustomComponent(componentModel);
					handler = base.Kernel.HandlerFactory.Create(componentModel);
					this.type2SubHandler[genericType] = handler;
				}
				result = handler;
			}
			return result;
		}

		// Token: 0x04000042 RID: 66
		private readonly IDictionary<Type, IHandler> type2SubHandler;
	}
}
