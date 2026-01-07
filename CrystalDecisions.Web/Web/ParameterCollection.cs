using System;
using System.Collections;

namespace CrystalDecisions.Web
{
	// Token: 0x02000056 RID: 86
	public class ParameterCollection : CollectionBase
	{
		// Token: 0x17000168 RID: 360
		public virtual Parameter this[int index]
		{
			get
			{
				return (Parameter)base.InnerList[index];
			}
			set
			{
				base.InnerList[index] = value;
				this.OnParameterCollectionChanged(EventArgs.Empty);
			}
		}

		// Token: 0x06000576 RID: 1398 RVA: 0x0001F074 File Offset: 0x0001E074
		protected override void OnRemoveComplete(int index, object value)
		{
			base.OnRemoveComplete(index, value);
			this.OnParameterCollectionChanged(EventArgs.Empty);
		}

		// Token: 0x06000577 RID: 1399 RVA: 0x0001F08C File Offset: 0x0001E08C
		protected override void OnClearComplete()
		{
			base.OnClearComplete();
			this.OnParameterCollectionChanged(EventArgs.Empty);
		}

		// Token: 0x06000578 RID: 1400 RVA: 0x0001F0A2 File Offset: 0x0001E0A2
		protected override void OnInsertComplete(int index, object value)
		{
			base.OnInsertComplete(index, value);
			this.OnParameterCollectionChanged(EventArgs.Empty);
		}

		// Token: 0x06000579 RID: 1401 RVA: 0x0001F0BC File Offset: 0x0001E0BC
		public virtual int Add(Parameter parameter)
		{
			int result = base.InnerList.Add(parameter);
			this.OnParameterCollectionChanged(EventArgs.Empty);
			if (parameter != null)
			{
				parameter.ParameterChanged += this.OnParameterChanged;
			}
			return result;
		}

		// Token: 0x1400002A RID: 42
		// (add) Token: 0x0600057A RID: 1402 RVA: 0x0001F106 File Offset: 0x0001E106
		// (remove) Token: 0x0600057B RID: 1403 RVA: 0x0001F11F File Offset: 0x0001E11F
		public virtual event EventHandler ParameterCollectionChanged;

		// Token: 0x0600057C RID: 1404 RVA: 0x0001F138 File Offset: 0x0001E138
		protected virtual void OnParameterCollectionChanged(EventArgs e)
		{
			if (this.ParameterCollectionChanged != null)
			{
				try
				{
					this.ParameterCollectionChanged(this, e);
				}
				catch
				{
				}
			}
		}

		// Token: 0x0600057D RID: 1405 RVA: 0x0001F180 File Offset: 0x0001E180
		protected virtual void OnParameterChanged(object s, EventArgs e)
		{
			this.OnParameterCollectionChanged(EventArgs.Empty);
		}
	}
}
