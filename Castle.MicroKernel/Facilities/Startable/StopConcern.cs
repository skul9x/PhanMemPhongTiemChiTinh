using System;
using System.Reflection;
using Castle.Core;
using Castle.MicroKernel.LifecycleConcerns;

namespace Castle.Facilities.Startable
{
	// Token: 0x02000029 RID: 41
	public class StopConcern : ILifecycleConcern
	{
		// Token: 0x060000B6 RID: 182 RVA: 0x000046EC File Offset: 0x000036EC
		protected StopConcern()
		{
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x060000B7 RID: 183 RVA: 0x000046F4 File Offset: 0x000036F4
		public static StopConcern Instance
		{
			get
			{
				return StopConcern._instance;
			}
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x000046FC File Offset: 0x000036FC
		public void Apply(ComponentModel model, object component)
		{
			if (component is IStartable)
			{
				(component as IStartable).Stop();
				return;
			}
			if (model.Configuration != null)
			{
				string text = model.Configuration.Attributes["stopMethod"];
				if (text != null)
				{
					MethodInfo method = model.Implementation.GetMethod(text);
					method.Invoke(component, null);
				}
			}
		}

		// Token: 0x04000033 RID: 51
		private static readonly StopConcern _instance = new StopConcern();
	}
}
