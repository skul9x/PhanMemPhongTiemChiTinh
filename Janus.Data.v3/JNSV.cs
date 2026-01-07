using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Reflection;

namespace Janus.Data
{
	// Token: 0x02000011 RID: 17
	internal class JNSV
	{
		// Token: 0x06000113 RID: 275 RVA: 0x00004F94 File Offset: 0x00003F94
		internal JNSV(IList list, DataSourceManager manager)
		{
			this.a = manager;
			this.a = list;
		}

		// Token: 0x06000114 RID: 276 RVA: 0x00004FAA File Offset: 0x00003FAA
		internal bool a()
		{
			return this.a is DataView;
		}

		// Token: 0x06000115 RID: 277 RVA: 0x00004FBC File Offset: 0x00003FBC
		internal string a(PropertyDescriptor[] A_1)
		{
			if (this.a is ITypedList)
			{
				return ((ITypedList)this.a).GetListName(A_1);
			}
			if (A_1 == null || A_1.Length == 0)
			{
				return this.a.GetType().Name;
			}
			return A_1[A_1.Length - 1].Name;
		}

		// Token: 0x06000116 RID: 278 RVA: 0x00005010 File Offset: 0x00004010
		internal DataTable a(IJanusTable A_1)
		{
			if (A_1.ParentTable == null)
			{
				return this.a(this.a);
			}
			if (A_1.ParentTable != null)
			{
				DataTable a_ = this.a(A_1.ParentTable);
				return this.a(a_, A_1.DataMember);
			}
			return null;
		}

		// Token: 0x06000117 RID: 279 RVA: 0x00005058 File Offset: 0x00004058
		private DataTable a(IList A_1)
		{
			DataTable dataTable = this.a.a(A_1);
			if (dataTable != null)
			{
				return dataTable;
			}
			DataView dataView = A_1 as DataView;
			if (dataView != null)
			{
				return dataView.Table;
			}
			return null;
		}

		// Token: 0x06000118 RID: 280 RVA: 0x0000508C File Offset: 0x0000408C
		private DataTable a(DataTable A_1, string A_2)
		{
			if (A_1 != null && A_1.ChildRelations.Contains(A_2))
			{
				DataRelation dataRelation = A_1.ChildRelations[A_2];
				if (dataRelation != null)
				{
					return dataRelation.ChildTable;
				}
			}
			return null;
		}

		// Token: 0x06000119 RID: 281 RVA: 0x000050C2 File Offset: 0x000040C2
		internal PropertyDescriptorCollection a(PropertyDescriptor[] A_1)
		{
			if (this.a is ITypedList)
			{
				return ((ITypedList)this.a).GetItemProperties(A_1);
			}
			return this.a(this.a, 0, A_1);
		}

		// Token: 0x0600011A RID: 282 RVA: 0x000050F4 File Offset: 0x000040F4
		private PropertyDescriptorCollection a(IList A_1, int A_2, PropertyDescriptor[] A_3)
		{
			if (A_1.Count > 0 && typeof(ICustomTypeDescriptor).IsAssignableFrom(A_1[0].GetType()))
			{
				return this.a(A_1[0], A_2, A_3);
			}
			PropertyDescriptorCollection propertyDescriptorCollection = this.a(A_1.GetType(), A_2, A_3);
			if (propertyDescriptorCollection != null)
			{
				return propertyDescriptorCollection;
			}
			if (A_1.Count > 0)
			{
				return this.a(A_1[0], A_2, A_3);
			}
			return new PropertyDescriptorCollection(new PropertyDescriptor[0]);
		}

		// Token: 0x0600011B RID: 283 RVA: 0x00005170 File Offset: 0x00004170
		private PropertyDescriptorCollection a(Type A_1, int A_2, PropertyDescriptor[] A_3)
		{
			bool flag = false;
			if (A_1.IsGenericType && typeof(IList<>).IsAssignableFrom(A_1.GetGenericTypeDefinition()))
			{
				flag = true;
			}
			if (typeof(IList).IsAssignableFrom(A_1) || flag)
			{
				Type type = null;
				PropertyInfo[] properties = A_1.GetProperties();
				foreach (PropertyInfo propertyInfo in properties)
				{
					ParameterInfo[] indexParameters = propertyInfo.GetIndexParameters();
					if (indexParameters.Length > 0 && propertyInfo.PropertyType != typeof(object))
					{
						type = propertyInfo.PropertyType;
						break;
					}
				}
				if (type == null)
				{
					return null;
				}
				if (A_3 == null || A_2 >= A_3.Length)
				{
					return TypeDescriptor.GetProperties(type, new Attribute[]
					{
						new BrowsableAttribute(true)
					});
				}
				return this.a(type, A_2, A_3);
			}
			else
			{
				if (A_3 == null || A_3.Length <= A_2 || A_3[A_2] == null)
				{
					return new PropertyDescriptorCollection(new PropertyDescriptor[0]);
				}
				PropertyDescriptorCollection properties2 = TypeDescriptor.GetProperties(A_1);
				PropertyDescriptor propertyDescriptor = null;
				if (properties2 != null)
				{
					propertyDescriptor = TypeDescriptor.GetProperties(A_1).Find(A_3[A_2].Name, true);
				}
				if (propertyDescriptor != null)
				{
					return this.a(propertyDescriptor.PropertyType, A_2 + 1, A_3);
				}
				return new PropertyDescriptorCollection(new PropertyDescriptor[0]);
			}
		}

		// Token: 0x0600011C RID: 284 RVA: 0x0000529C File Offset: 0x0000429C
		private PropertyDescriptorCollection a(object A_1, int A_2, PropertyDescriptor[] A_3)
		{
			if (A_3 == null || A_2 >= A_3.Length)
			{
				return TypeDescriptor.GetProperties(A_1, new Attribute[]
				{
					new BrowsableAttribute(true)
				});
			}
			IList list = A_3[A_2].GetValue(A_1) as IList;
			if (list != null)
			{
				return this.a(list, A_2 + 1, A_3);
			}
			return new PropertyDescriptorCollection(new PropertyDescriptor[0]);
		}

		// Token: 0x0400003C RID: 60
		private IList a;

		// Token: 0x0400003D RID: 61
		private DataSourceManager a;
	}
}
