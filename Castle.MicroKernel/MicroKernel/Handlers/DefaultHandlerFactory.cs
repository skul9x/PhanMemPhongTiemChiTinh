using System;
using Castle.Core;

namespace Castle.MicroKernel.Handlers
{
	// Token: 0x02000034 RID: 52
	[Serializable]
	public class DefaultHandlerFactory : IHandlerFactory
	{
		// Token: 0x060000FB RID: 251 RVA: 0x000057AA File Offset: 0x000047AA
		public DefaultHandlerFactory(IKernel kernel)
		{
			this.kernel = kernel;
		}

		// Token: 0x060000FC RID: 252 RVA: 0x000057BC File Offset: 0x000047BC
		public virtual IHandler Create(ComponentModel model)
		{
			IHandler handler;
			if (model.RequiresGenericArguments)
			{
				handler = new DefaultGenericHandler(model);
			}
			else
			{
				handler = new DefaultHandler(model);
			}
			handler.Init(this.kernel);
			return handler;
		}

		// Token: 0x04000043 RID: 67
		private IKernel kernel;
	}
}
