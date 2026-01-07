using System;

namespace System.Web.ModelBinding
{
	// Token: 0x02000683 RID: 1667
	[AttributeUsage(AttributeTargets.Parameter, Inherited = false, AllowMultiple = false)]
	public sealed class RouteDataAttribute : ValueProviderSourceAttribute
	{
		// Token: 0x1700173C RID: 5948
		// (get) Token: 0x060050E4 RID: 20708 RVA: 0x00116D2C File Offset: 0x00114F2C
		// (set) Token: 0x060050E5 RID: 20709 RVA: 0x00116D34 File Offset: 0x00114F34
		public string Key { get; private set; }

		// Token: 0x060050E6 RID: 20710 RVA: 0x00116D3D File Offset: 0x00114F3D
		public RouteDataAttribute() : this(null)
		{
		}

		// Token: 0x060050E7 RID: 20711 RVA: 0x00116D46 File Offset: 0x00114F46
		public RouteDataAttribute(string key)
		{
			this.Key = key;
		}

		// Token: 0x060050E8 RID: 20712 RVA: 0x00116D55 File Offset: 0x00114F55
		public override IValueProvider GetValueProvider(ModelBindingExecutionContext modelBindingExecutionContext)
		{
			if (modelBindingExecutionContext == null)
			{
				throw new ArgumentNullException("modelBindingExecutionContext");
			}
			return new RouteDataValueProvider(modelBindingExecutionContext);
		}

		// Token: 0x060050E9 RID: 20713 RVA: 0x00116D6B File Offset: 0x00114F6B
		public override string GetModelName()
		{
			return this.Key;
		}
	}
}
