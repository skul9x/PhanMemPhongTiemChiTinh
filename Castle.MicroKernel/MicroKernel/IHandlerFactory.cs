using System;
using Castle.Core;

namespace Castle.MicroKernel
{
	// Token: 0x02000033 RID: 51
	public interface IHandlerFactory
	{
		// Token: 0x060000FA RID: 250
		IHandler Create(ComponentModel model);
	}
}
