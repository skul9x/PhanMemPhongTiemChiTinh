using System;
using System.ComponentModel;

namespace CrystalDecisions.ReportAppServer
{
	// Token: 0x0200007D RID: 125
	public class DocumentUriPropertyDescriptor : PropertyDescriptor
	{
		// Token: 0x060004D9 RID: 1241 RVA: 0x00018EEC File Offset: 0x00017EEC
		public DocumentUriPropertyDescriptor(PropertyDescriptor defaultPropDesc) : base(defaultPropDesc.Name, null)
		{
			this.DefaultPropDesc = defaultPropDesc;
		}

		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x060004DA RID: 1242 RVA: 0x00018F10 File Offset: 0x00017F10
		// (set) Token: 0x060004DB RID: 1243 RVA: 0x00018F28 File Offset: 0x00017F28
		public PropertyDescriptor DefaultPropDesc
		{
			get
			{
				return this.m_PropDesc;
			}
			set
			{
				this.m_PropDesc = value;
			}
		}

		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x060004DC RID: 1244 RVA: 0x00018F34 File Offset: 0x00017F34
		public override string Category
		{
			get
			{
				return this.DefaultPropDesc.Category;
			}
		}

		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x060004DD RID: 1245 RVA: 0x00018F54 File Offset: 0x00017F54
		public override Type ComponentType
		{
			get
			{
				return this.DefaultPropDesc.ComponentType;
			}
		}

		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x060004DE RID: 1246 RVA: 0x00018F74 File Offset: 0x00017F74
		public override string Description
		{
			get
			{
				return this.DefaultPropDesc.Description;
			}
		}

		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x060004DF RID: 1247 RVA: 0x00018F94 File Offset: 0x00017F94
		public override bool DesignTimeOnly
		{
			get
			{
				return this.DefaultPropDesc.DesignTimeOnly;
			}
		}

		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x060004E0 RID: 1248 RVA: 0x00018FB4 File Offset: 0x00017FB4
		public override string DisplayName
		{
			get
			{
				return this.DefaultPropDesc.DisplayName;
			}
		}

		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x060004E1 RID: 1249 RVA: 0x00018FD4 File Offset: 0x00017FD4
		public override bool IsBrowsable
		{
			get
			{
				return this.DefaultPropDesc.IsBrowsable;
			}
		}

		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x060004E2 RID: 1250 RVA: 0x00018FF4 File Offset: 0x00017FF4
		public override bool IsLocalizable
		{
			get
			{
				return this.DefaultPropDesc.IsLocalizable;
			}
		}

		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x060004E3 RID: 1251 RVA: 0x00019014 File Offset: 0x00018014
		public override bool IsReadOnly
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170001CA RID: 458
		// (get) Token: 0x060004E4 RID: 1252 RVA: 0x00019028 File Offset: 0x00018028
		public override string Name
		{
			get
			{
				return this.DefaultPropDesc.Name;
			}
		}

		// Token: 0x170001CB RID: 459
		// (get) Token: 0x060004E5 RID: 1253 RVA: 0x00019048 File Offset: 0x00018048
		public override Type PropertyType
		{
			get
			{
				return this.DefaultPropDesc.PropertyType;
			}
		}

		// Token: 0x060004E6 RID: 1254 RVA: 0x00019065 File Offset: 0x00018065
		public override void AddValueChanged(object component, EventHandler handler)
		{
			this.DefaultPropDesc.AddValueChanged(component, handler);
		}

		// Token: 0x060004E7 RID: 1255 RVA: 0x00019078 File Offset: 0x00018078
		public override bool CanResetValue(object component)
		{
			return this.DefaultPropDesc.CanResetValue(component);
		}

		// Token: 0x060004E8 RID: 1256 RVA: 0x00019098 File Offset: 0x00018098
		public override bool Equals(object other)
		{
			bool result;
			if (other is DocumentUriPropertyDescriptor)
			{
				DocumentUriPropertyDescriptor documentUriPropertyDescriptor = (DocumentUriPropertyDescriptor)other;
				result = this.DefaultPropDesc.Equals(documentUriPropertyDescriptor.DefaultPropDesc);
			}
			else
			{
				result = false;
			}
			return result;
		}

		// Token: 0x060004E9 RID: 1257 RVA: 0x000190D8 File Offset: 0x000180D8
		public override PropertyDescriptorCollection GetChildProperties(object instance, Attribute[] filter)
		{
			return this.DefaultPropDesc.GetChildProperties(instance, filter);
		}

		// Token: 0x060004EA RID: 1258 RVA: 0x000190F8 File Offset: 0x000180F8
		public override int GetHashCode()
		{
			return this.DefaultPropDesc.GetHashCode();
		}

		// Token: 0x060004EB RID: 1259 RVA: 0x00019118 File Offset: 0x00018118
		public override object GetValue(object component)
		{
			return this.DefaultPropDesc.GetValue(component);
		}

		// Token: 0x060004EC RID: 1260 RVA: 0x00019136 File Offset: 0x00018136
		public override void RemoveValueChanged(object component, EventHandler handler)
		{
			this.DefaultPropDesc.RemoveValueChanged(component, handler);
		}

		// Token: 0x060004ED RID: 1261 RVA: 0x00019147 File Offset: 0x00018147
		public override void ResetValue(object component)
		{
			this.DefaultPropDesc.ResetValue(component);
		}

		// Token: 0x060004EE RID: 1262 RVA: 0x00019157 File Offset: 0x00018157
		public override void SetValue(object component, object value)
		{
			this.DefaultPropDesc.SetValue(component, value);
		}

		// Token: 0x060004EF RID: 1263 RVA: 0x00019168 File Offset: 0x00018168
		public override bool ShouldSerializeValue(object component)
		{
			return this.DefaultPropDesc.ShouldSerializeValue(component);
		}

		// Token: 0x060004F0 RID: 1264 RVA: 0x00019188 File Offset: 0x00018188
		public override string ToString()
		{
			return this.DefaultPropDesc.ToString();
		}

		// Token: 0x040003FF RID: 1023
		private PropertyDescriptor m_PropDesc = null;
	}
}
