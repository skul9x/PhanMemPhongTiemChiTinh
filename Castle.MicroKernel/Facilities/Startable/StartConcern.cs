using System;
using System.Reflection;
using Castle.Core;
using Castle.MicroKernel.LifecycleConcerns;

namespace Castle.Facilities.Startable
{
	// Token: 0x02000028 RID: 40
	public class StartConcern : ILifecycleConcern
	{
		// Token: 0x060000B2 RID: 178 RVA: 0x00004678 File Offset: 0x00003678
		protected StartConcern()
		{
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x060000B3 RID: 179 RVA: 0x00004680 File Offset: 0x00003680
		public static StartConcern Instance
		{
			get
			{
				return StartConcern._instance;
			}
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x00004688 File Offset: 0x00003688
		public void Apply(ComponentModel model, object component)
		{
			if (component is IStartable)
			{
				(component as IStartable).Start();
				return;
			}
			if (model.Configuration != null)
			{
				string text = model.Configuration.Attributes["startMethod"];
				if (text != null)
				{
					MethodInfo method = model.Implementation.GetMethod(text);
					method.Invoke(component, null);
				}
			}
		}

		// Token: 0x04000032 RID: 50
		private static readonly StartConcern _instance = new StartConcern();
	}
}
