using System;
using System.IO;

namespace log4net.ObjectRenderer
{
	// Token: 0x02000086 RID: 134
	public interface IObjectRenderer
	{
		// Token: 0x06000386 RID: 902
		void RenderObject(RendererMap rendererMap, object obj, TextWriter writer);
	}
}
