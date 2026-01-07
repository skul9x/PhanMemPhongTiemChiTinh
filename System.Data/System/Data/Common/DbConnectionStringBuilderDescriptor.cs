using System;
using System.ComponentModel;

namespace System.Data.Common
{
	// Token: 0x020002E8 RID: 744
	internal class DbConnectionStringBuilderDescriptor : PropertyDescriptor
	{
		// Token: 0x06002F1E RID: 12062 RVA: 0x0012A1E0 File Offset: 0x001295E0
		internal DbConnectionStringBuilderDescriptor(string propertyName, Type componentType, Type propertyType, bool isReadOnly, Attribute[] attributes) : base(propertyName, attributes)
		{
			this._componentType = componentType;
			this._propertyType = propertyType;
			this._isReadOnly = isReadOnly;
		}

		// Token: 0x170007A8 RID: 1960
		// (get) Token: 0x06002F1F RID: 12063 RVA: 0x0012A20C File Offset: 0x0012960C
		// (set) Token: 0x06002F20 RID: 12064 RVA: 0x0012A220 File Offset: 0x00129620
		internal bool RefreshOnChange
		{
			get
			{
				return this._refreshOnChange;
			}
			set
			{
				this._refreshOnChange = value;
			}
		}

		// Token: 0x170007A9 RID: 1961
		// (get) Token: 0x06002F21 RID: 12065 RVA: 0x0012A234 File Offset: 0x00129634
		public override Type ComponentType
		{
			get
			{
				return this._componentType;
			}
		}

		// Token: 0x170007AA RID: 1962
		// (get) Token: 0x06002F22 RID: 12066 RVA: 0x0012A248 File Offset: 0x00129648
		public override bool IsReadOnly
		{
			get
			{
				return this._isReadOnly;
			}
		}

		// Token: 0x170007AB RID: 1963
		// (get) Token: 0x06002F23 RID: 12067 RVA: 0x0012A25C File Offset: 0x0012965C
		public override Type PropertyType
		{
			get
			{
				return this._propertyType;
			}
		}

		// Token: 0x06002F24 RID: 12068 RVA: 0x0012A270 File Offset: 0x00129670
		public override bool CanResetValue(object component)
		{
			DbConnectionStringBuilder dbConnectionStringBuilder = component as DbConnectionStringBuilder;
			return dbConnectionStringBuilder != null && dbConnectionStringBuilder.ShouldSerialize(this.DisplayName);
		}

		// Token: 0x06002F25 RID: 12069 RVA: 0x0012A298 File Offset: 0x00129698
		public override object GetValue(object component)
		{
			DbConnectionStringBuilder dbConnectionStringBuilder = component as DbConnectionStringBuilder;
			object result;
			if (dbConnectionStringBuilder != null && dbConnectionStringBuilder.TryGetValue(this.DisplayName, out result))
			{
				return result;
			}
			return null;
		}

		// Token: 0x06002F26 RID: 12070 RVA: 0x0012A2C4 File Offset: 0x001296C4
		public override void ResetValue(object component)
		{
			DbConnectionStringBuilder dbConnectionStringBuilder = component as DbConnectionStringBuilder;
			if (dbConnectionStringBuilder != null)
			{
				dbConnectionStringBuilder.Remove(this.DisplayName);
				if (this.RefreshOnChange)
				{
					dbConnectionStringBuilder.ClearPropertyDescriptors();
				}
			}
		}

		// Token: 0x06002F27 RID: 12071 RVA: 0x0012A2F8 File Offset: 0x001296F8
		public override void SetValue(object component, object value)
		{
			DbConnectionStringBuilder dbConnectionStringBuilder = component as DbConnectionStringBuilder;
			if (dbConnectionStringBuilder != null)
			{
				if (typeof(string) == this.PropertyType && string.Empty.Equals(value))
				{
					value = null;
				}
				dbConnectionStringBuilder[this.DisplayName] = value;
				if (this.RefreshOnChange)
				{
					dbConnectionStringBuilder.ClearPropertyDescriptors();
				}
			}
		}

		// Token: 0x06002F28 RID: 12072 RVA: 0x0012A354 File Offset: 0x00129754
		public override bool ShouldSerializeValue(object component)
		{
			DbConnectionStringBuilder dbConnectionStringBuilder = component as DbConnectionStringBuilder;
			return dbConnectionStringBuilder != null && dbConnectionStringBuilder.ShouldSerialize(this.DisplayName);
		}

		// Token: 0x04001CD7 RID: 7383
		private Type _componentType;

		// Token: 0x04001CD8 RID: 7384
		private Type _propertyType;

		// Token: 0x04001CD9 RID: 7385
		private bool _isReadOnly;

		// Token: 0x04001CDA RID: 7386
		private bool _refreshOnChange;
	}
}
