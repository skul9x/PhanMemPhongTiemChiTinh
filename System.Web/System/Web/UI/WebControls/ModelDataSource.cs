using System;
using System.Collections;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000479 RID: 1145
	public class ModelDataSource : IDataSource, IStateManager
	{
		// Token: 0x06003890 RID: 14480 RVA: 0x000B7EFE File Offset: 0x000B60FE
		public ModelDataSource(Control dataControl)
		{
			if (dataControl == null)
			{
				throw new ArgumentNullException("dataControl");
			}
			this.DataControl = dataControl;
		}

		// Token: 0x06003891 RID: 14481 RVA: 0x000B7F1B File Offset: 0x000B611B
		public void UpdateProperties(string modelTypeName, string selectMethod)
		{
			this.UpdateProperties(modelTypeName, selectMethod, string.Empty, string.Empty, string.Empty, string.Empty);
		}

		// Token: 0x06003892 RID: 14482 RVA: 0x000B7F39 File Offset: 0x000B6139
		public void UpdateProperties(string modelTypeName, string selectMethod, string updateMethod, string insertMethod, string deleteMethod, string dataKeyName)
		{
			this.View.UpdateProperties(modelTypeName, selectMethod, updateMethod, insertMethod, deleteMethod, dataKeyName);
		}

		// Token: 0x1700108E RID: 4238
		// (get) Token: 0x06003893 RID: 14483 RVA: 0x000B7F4F File Offset: 0x000B614F
		// (set) Token: 0x06003894 RID: 14484 RVA: 0x000B7F57 File Offset: 0x000B6157
		public Control DataControl { get; private set; }

		// Token: 0x140000BD RID: 189
		// (add) Token: 0x06003895 RID: 14485 RVA: 0x000B7F60 File Offset: 0x000B6160
		// (remove) Token: 0x06003896 RID: 14486 RVA: 0x000B7F6E File Offset: 0x000B616E
		public event CallingDataMethodsEventHandler CallingDataMethods
		{
			add
			{
				this.View.CallingDataMethods += value;
			}
			remove
			{
				this.View.CallingDataMethods -= value;
			}
		}

		// Token: 0x1700108F RID: 4239
		// (get) Token: 0x06003897 RID: 14487 RVA: 0x000B7F7C File Offset: 0x000B617C
		public virtual ModelDataSourceView View
		{
			get
			{
				if (this._view == null)
				{
					this._view = new ModelDataSourceView(this);
				}
				return this._view;
			}
		}

		// Token: 0x06003898 RID: 14488 RVA: 0x000B7F98 File Offset: 0x000B6198
		protected virtual bool IsTrackingViewState()
		{
			return ((IStateManager)this.View).IsTrackingViewState;
		}

		// Token: 0x06003899 RID: 14489 RVA: 0x000B7FA5 File Offset: 0x000B61A5
		protected virtual void LoadViewState(object savedState)
		{
			((IStateManager)this.View).LoadViewState(savedState);
		}

		// Token: 0x0600389A RID: 14490 RVA: 0x000B7FB3 File Offset: 0x000B61B3
		protected virtual object SaveViewState()
		{
			return ((IStateManager)this.View).SaveViewState();
		}

		// Token: 0x0600389B RID: 14491 RVA: 0x000B7FC0 File Offset: 0x000B61C0
		protected virtual void TrackViewState()
		{
			((IStateManager)this.View).TrackViewState();
		}

		// Token: 0x0600389C RID: 14492 RVA: 0x000B7FCD File Offset: 0x000B61CD
		private DataSourceView GetView(string viewName)
		{
			return this.View;
		}

		// Token: 0x0600389D RID: 14493 RVA: 0x000B7FD5 File Offset: 0x000B61D5
		private ICollection GetViewNames()
		{
			if (this._viewNames == null)
			{
				this._viewNames = new string[]
				{
					"DefaultView"
				};
			}
			return this._viewNames;
		}

		// Token: 0x140000BE RID: 190
		// (add) Token: 0x0600389E RID: 14494 RVA: 0x000B7FF9 File Offset: 0x000B61F9
		// (remove) Token: 0x0600389F RID: 14495 RVA: 0x000B8012 File Offset: 0x000B6212
		event EventHandler DataSourceChanged;

		// Token: 0x060038A0 RID: 14496 RVA: 0x000B802B File Offset: 0x000B622B
		DataSourceView IDataSource.GetView(string viewName)
		{
			return this.GetView(viewName);
		}

		// Token: 0x060038A1 RID: 14497 RVA: 0x000B8034 File Offset: 0x000B6234
		ICollection IDataSource.GetViewNames()
		{
			return this.GetViewNames();
		}

		// Token: 0x17001090 RID: 4240
		// (get) Token: 0x060038A2 RID: 14498 RVA: 0x000B803C File Offset: 0x000B623C
		bool IStateManager.IsTrackingViewState
		{
			get
			{
				return this.IsTrackingViewState();
			}
		}

		// Token: 0x060038A3 RID: 14499 RVA: 0x000B8044 File Offset: 0x000B6244
		void IStateManager.LoadViewState(object savedState)
		{
			this.LoadViewState(savedState);
		}

		// Token: 0x060038A4 RID: 14500 RVA: 0x000B804D File Offset: 0x000B624D
		object IStateManager.SaveViewState()
		{
			return this.SaveViewState();
		}

		// Token: 0x060038A5 RID: 14501 RVA: 0x000B8055 File Offset: 0x000B6255
		void IStateManager.TrackViewState()
		{
			this.TrackViewState();
		}

		// Token: 0x0400228A RID: 8842
		internal const string DefaultViewName = "DefaultView";

		// Token: 0x0400228B RID: 8843
		private ModelDataSourceView _view;

		// Token: 0x0400228C RID: 8844
		private ICollection _viewNames;

		// Token: 0x0400228D RID: 8845
		private EventHandler DataSourceChanged;
	}
}
