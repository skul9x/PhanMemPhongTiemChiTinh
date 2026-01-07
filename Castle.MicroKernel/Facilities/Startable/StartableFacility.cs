using System;
using System.Collections;
using Castle.Core;
using Castle.MicroKernel;
using Castle.MicroKernel.Facilities;
using Castle.MicroKernel.SubSystems.Conversion;

namespace Castle.Facilities.Startable
{
	// Token: 0x02000026 RID: 38
	public class StartableFacility : AbstractFacility
	{
		// Token: 0x060000A9 RID: 169 RVA: 0x0000442C File Offset: 0x0000342C
		protected override void Init()
		{
			this.converter = (ITypeConverter)base.Kernel.GetSubSystem(SubSystemConstants.ConversionManagerKey);
			base.Kernel.ComponentModelCreated += this.OnComponentModelCreated;
			base.Kernel.ComponentRegistered += this.OnComponentRegistered;
		}

		// Token: 0x060000AA RID: 170 RVA: 0x00004484 File Offset: 0x00003484
		private void OnComponentModelCreated(ComponentModel model)
		{
			bool flag = this.CheckIfComponentImplementsIStartable(model) || this.HasStartableAttributeSet(model);
			model.ExtendedProperties["startable"] = flag;
			if (flag)
			{
				model.LifecycleSteps.Add(LifecycleStepType.Commission, StartConcern.Instance);
				model.LifecycleSteps.Add(LifecycleStepType.Decommission, StopConcern.Instance);
			}
		}

		// Token: 0x060000AB RID: 171 RVA: 0x000044E0 File Offset: 0x000034E0
		private void OnComponentRegistered(string key, IHandler handler)
		{
			bool flag = (bool)handler.ComponentModel.ExtendedProperties["startable"];
			if (flag)
			{
				if (handler.CurrentState == HandlerState.WaitingDependency)
				{
					this.waitList.Add(handler);
				}
				else
				{
					this.Start(key);
				}
			}
			this.CheckWaitingList();
		}

		// Token: 0x060000AC RID: 172 RVA: 0x00004530 File Offset: 0x00003530
		private void CheckWaitingList()
		{
			IHandler[] array = (IHandler[])this.waitList.ToArray(typeof(IHandler));
			IList list = new ArrayList();
			foreach (IHandler handler in array)
			{
				if (handler.CurrentState == HandlerState.Valid)
				{
					list.Add(handler);
					this.waitList.Remove(handler);
				}
			}
			foreach (object obj in list)
			{
				IHandler handler2 = (IHandler)obj;
				this.Start(handler2.ComponentModel.Name);
			}
		}

		// Token: 0x060000AD RID: 173 RVA: 0x000045F0 File Offset: 0x000035F0
		private void Start(string key)
		{
			object obj = base.Kernel[key];
		}

		// Token: 0x060000AE RID: 174 RVA: 0x000045FF File Offset: 0x000035FF
		private bool CheckIfComponentImplementsIStartable(ComponentModel model)
		{
			return typeof(IStartable).IsAssignableFrom(model.Implementation);
		}

		// Token: 0x060000AF RID: 175 RVA: 0x00004618 File Offset: 0x00003618
		private bool HasStartableAttributeSet(ComponentModel model)
		{
			bool result = false;
			if (model.Configuration != null)
			{
				string text = model.Configuration.Attributes["startable"];
				if (text != null)
				{
					result = (bool)this.converter.PerformConversion(text, typeof(bool));
				}
			}
			return result;
		}

		// Token: 0x04000030 RID: 48
		private ArrayList waitList = new ArrayList();

		// Token: 0x04000031 RID: 49
		private ITypeConverter converter;
	}
}
