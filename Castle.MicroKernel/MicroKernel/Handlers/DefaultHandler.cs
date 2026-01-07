using System;
using System.Collections;
using Castle.Core;

namespace Castle.MicroKernel.Handlers
{
	// Token: 0x02000032 RID: 50
	[Serializable]
	public class DefaultHandler : AbstractHandler
	{
		// Token: 0x060000F6 RID: 246 RVA: 0x00005700 File Offset: 0x00004700
		public DefaultHandler(ComponentModel model) : base(model)
		{
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x0000570C File Offset: 0x0000470C
		public override object Resolve(CreationContext context)
		{
			if (!context.HasAdditionalParameters)
			{
				this.AssertNotWaitingForDependency();
			}
			object result;
			using (context.ResolvingHandler(this))
			{
				result = this.lifestyleManager.Resolve(context);
			}
			return result;
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x0000575C File Offset: 0x0000475C
		public override void Release(object instance)
		{
			this.lifestyleManager.Release(instance);
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x0000576C File Offset: 0x0000476C
		protected void AssertNotWaitingForDependency()
		{
			if (base.CurrentState == HandlerState.WaitingDependency)
			{
				string message = string.Format("Can't create component '{1}' as it has dependencies to be satisfied. {0}", base.ObtainDependencyDetails(new ArrayList()), base.ComponentModel.Name);
				throw new HandlerException(message);
			}
		}
	}
}
